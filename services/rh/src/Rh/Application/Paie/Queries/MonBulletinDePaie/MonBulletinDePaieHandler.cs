using System.Globalization;
using BuildingBlocks.Application.Documents;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Rh.Application.Abstractions;
using Rh.Domain.Paie;

namespace Rh.Application.Paie.Queries.MonBulletinDePaie;

internal sealed class MonBulletinDePaieHandler(IEmployeRepository employes, IPeriodeDePaieRepository periodes, IGenerateurPdf pdf, IUtilisateurCourant courant)
    : IQueryHandler<MonBulletinDePaieQuery, Result<Fichier>>
{
    public async Task<Result<Fichier>> Handle(MonBulletinDePaieQuery request, CancellationToken cancellationToken)
    {
        var employe = await employes.DuCompteAsync(courant.RequireId(), cancellationToken);
        var mois = MoisPaie.Depuis(request.Annee, request.Mois);
        var periode = employe is null || mois.IsFailure ? null : await periodes.PourAsync(mois.Value, cancellationToken);
        var bulletin = periode is { Statut: not StatutPaie.Brouillon } ? periode.Bulletins.SingleOrDefault(b => b.Employe == employe!.Id) : null;
        if (bulletin is null)
        {
            return RhErrors.BulletinIntrouvable;
        }

        var modele = new
        {
            Employe = $"{employe!.Prenoms} {employe.Nom}",
            request.Annee,
            request.Mois,
            SalaireBase = bulletin.SalaireBase.Amount,
            Primes = bulletin.Primes.Select(p => new { p.Libelle, Montant = p.Montant.Amount }).ToList(),
            Retenues = bulletin.Retenues.Select(r => new { r.Libelle, Montant = r.Montant.Amount }).ToList(),
            Avances = bulletin.TotalAvances.Amount,
            Brut = bulletin.Brut.Amount,
            Net = bulletin.Net.Amount,
        };
        var contenu = await pdf.GenererAsync(MonBulletinDePaieQuery.Gabarit, modele, cancellationToken);
        return new Fichier(string.Create(CultureInfo.InvariantCulture, $"bulletin-{request.Annee}-{request.Mois:D2}.pdf"), Fichier.Pdf, contenu);
    }
}
