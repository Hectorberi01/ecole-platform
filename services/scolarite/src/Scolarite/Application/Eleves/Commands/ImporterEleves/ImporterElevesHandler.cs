using System.Globalization;
using BuildingBlocks.Application.Documents;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Scolarite.Application.Abstractions;
using Scolarite.Domain.Eleves;
using Scolarite.Domain.Familles;

namespace Scolarite.Application.Eleves.Commands.ImporterEleves;

internal sealed class ImporterElevesHandler(IStockageFichiers stockage, ILecteurExcel lecteur, CreationEleve creation, IUtilisateurCourant courant)
    : ICommandHandler<ImporterElevesCommand, Result<RapportImport>>
{
    private static readonly string[] FormatsDate = ["dd/MM/yyyy", "d/M/yyyy", "yyyy-MM-dd"];

    public async Task<Result<RapportImport>> Handle(ImporterElevesCommand request, CancellationToken cancellationToken)
    {
        var ecole = new EcoleId(courant.RequireEcoleId());
        var id = Guid.CreateVersion7();
        var dossier = RapportsImport.Dossier(ecole.Value, id);
        await stockage.EnregistrerAsync($"{dossier}/eleves.xlsx", request.Contenu, Fichier.Excel, cancellationToken);
        await using var fichier = await stockage.OuvrirAsync($"{dossier}/eleves.xlsx", cancellationToken);
        if (fichier is null)
        {
            return ScolariteErrors.FichierIntrouvable;
        }

        var crees = new List<EleveCreeDto>();
        var erreurs = new List<LigneEnErreur>();
        var lignes = await lecteur.LireAsync(fichier, cancellationToken);
        for (var i = 0; i < lignes.Count; i++)
        {
            var numero = i + 2;
            var resultat = await ImporterAsync(ecole, lignes[i], cancellationToken);
            if (resultat.IsSuccess)
            {
                crees.Add(resultat.Value);
            }
            else
            {
                erreurs.Add(new LigneEnErreur(numero, resultat.Error.Message));
            }
        }

        var rapport = new RapportImport(id, crees.Count, crees, erreurs);
        await RapportsImport.EnregistrerAsync(stockage, ecole.Value, rapport, cancellationToken);
        return rapport;
    }

    private async Task<Result<EleveCreeDto>> ImporterAsync(EcoleId ecole, IReadOnlyDictionary<string, string> ligne, CancellationToken cancellationToken)
    {
        string Colonne(string nom) => ligne.TryGetValue(nom, out var valeur) ? valeur.Trim() : string.Empty;

        Sexe? sexe = Colonne("Sexe").ToUpperInvariant() switch
        {
            "M" => Sexe.Masculin,
            "F" => Sexe.Feminin,
            _ => null,
        };
        if (sexe is null)
        {
            return Error.Validation("import.sexe-invalide", "Sexe attendu : M ou F.");
        }

        if (!DateOnly.TryParseExact(Colonne("DateNaissance"), FormatsDate, CultureInfo.InvariantCulture, DateTimeStyles.None, out var naissance))
        {
            return Error.Validation("import.date-invalide", "Date de naissance attendue au format jj/mm/aaaa.");
        }

        var lieu = Colonne("LieuNaissance");
        var etatCivil = EtatCivil.Creer(Colonne("Nom"), Colonne("Prenoms"), sexe.Value, naissance, lieu.Length == 0 ? null : lieu);
        if (etatCivil.IsFailure)
        {
            return etatCivil.Error;
        }

        Telephone? telephone = null;
        if (Colonne("TelephoneTuteur") is { Length: > 0 } saisie)
        {
            var lu = Telephone.Depuis(saisie);
            if (lu.IsFailure)
            {
                return lu.Error;
            }

            telephone = lu.Value;
        }

        return await creation.CreerAsync(ecole, etatCivil.Value, telephone, null, cancellationToken);
    }
}
