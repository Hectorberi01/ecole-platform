using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Scolarite.Application.Abstractions;
using Scolarite.Domain.Eleves;
using Scolarite.Domain.Familles;
using Scolarite.Domain.Mobilite;

namespace Scolarite.Application.Eleves;

/// <summary>Élève créé dans l'école : identité plateforme (nouvelle ou reprise), matricule, arrivée. Doublons possibles signalés, pas bloquants.</summary>
internal sealed class CreationEleve(IEleveRepository eleves, IIdentiteEleveRepository identites, IMatriculeGenerator matricules, TimeProvider temps)
{
    public async Task<Result<EleveCreeDto>> CreerAsync(
        EcoleId ecole, EtatCivil etatCivil, Telephone? telephoneTuteur, IdentiteEleve? identiteExistante, CancellationToken cancellationToken)
    {
        var cree = await CreerEleveAsync(
            ecole, 
            etatCivil, 
            telephoneTuteur, 
            identiteExistante, 
            cancellationToken);

        return cree.IsSuccess ? cree.Value.Dto : cree.Error;
    }

    public async Task<Result<(Eleve Eleve, EleveCreeDto Dto)>> CreerEleveAsync(
        EcoleId ecole, EtatCivil etatCivil, Telephone? telephoneTuteur, IdentiteEleve? identiteExistante, CancellationToken cancellationToken)
    {
        var maintenant = temps.GetUtcNow();
        IReadOnlyList<string> doublons = [];
        var identite = identiteExistante;
        if (identite is null)
        {
            var empreinte = telephoneTuteur is null
                ? null
                : EmpreinteDedoublonnage.Calculer(etatCivil.Nom, etatCivil.Prenoms, etatCivil.DateNaissance, telephoneTuteur);
            if (empreinte is not null)
            {
                doublons = (await identites.ParEmpreinteAsync(empreinte, cancellationToken)).Select(i => i.Identifiant.Valeur).ToList();
            }

            identite = IdentiteEleve.Creer(IdentifiantElevePlateforme.Generer(), empreinte, temps);
            identites.Add(identite);
        }

        var matricule = await matricules.NextAsync(ecole, maintenant.Year, cancellationToken);
        var eleve = Eleve.Creer(ecole, identite.Id, matricule, etatCivil, temps);
        if (eleve.IsFailure)
        {
            return eleve.Error;
        }

        var arrivee = identite.EnregistrerArrivee(ecole, eleve.Value.Id, DateOnly.FromDateTime(maintenant.UtcDateTime));
        if (arrivee.IsFailure)
        {
            return arrivee.Error;
        }

        eleves.Add(eleve.Value);
        return (eleve.Value, new EleveCreeDto(eleve.Value.Id.Value, matricule.Value, identite.Identifiant.Valeur, doublons));
    }
}
