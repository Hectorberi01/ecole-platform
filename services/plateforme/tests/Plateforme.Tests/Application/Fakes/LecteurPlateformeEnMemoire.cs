using BuildingBlocks.Application.Lecture;
using BuildingBlocks.Domain;
using BuildingBlocks.Testing;
using Plateforme.Application.Abonnements.Queries.ListerOffres;
using Plateforme.Application.Abstractions;
using Plateforme.Application.EcolesClientes.Queries.ListerEcolesClientes;
using Plateforme.Application.FacturationSaas.Queries.ObtenirConsommation;
using Plateforme.Domain.EcolesClientes;

namespace Plateforme.Tests.Application.Fakes;

/// <summary>Même résultat que les requêtes SQL, calculé sur les agrégats en mémoire.</summary>
public sealed class LecteurPlateformeEnMemoire(
    EcolesClientesEnMemoire ecoles,
    AbonnementsEnMemoire abonnements,
    OffresEnMemoire offres,
    EffectifsEnMemoire effectifs,
    PortefeuillesEnMemoire portefeuilles,
    FacturesEnMemoire factures) : ILecteurPlateforme
{
    public Task<Page<EcoleClienteDto>> EcolesClientesAsync(StatutEcoleCliente? statut, string? recherche, Pagination pagination, CancellationToken cancellationToken) =>
        Task.FromResult(ecoles.Tous
            .Where(e => statut is null || e.Statut == statut)
            .Where(e => recherche is null || e.Nom.Contains(recherche, StringComparison.OrdinalIgnoreCase))
            .OrderBy(e => e.Nom, StringComparer.Ordinal)
            .Select(e =>
            {
                var abonnement = abonnements.Tous.SingleOrDefault(a => a.Ecole == e.Id);
                var offre = abonnement is null ? null : offres.Tous.Single(o => o.Id == abonnement.Offre).Nom;
                var eleves = effectifs.Tous.Where(f => f.Ecole == e.Id).MaxBy(f => f.OuvertLe)?.Nombre ?? 0;
                return new EcoleClienteDto(e.Id.Value, e.Nom, e.Ville.Nom, e.Ville.Pays, e.Statut.ToString(), e.FinEssai, offre, eleves);
            })
            .Paginer(pagination));

    public Task<ConsommationDto> ConsommationAsync(Guid ecole, DateOnly mois, CancellationToken cancellationToken)
    {
        var id = new EcoleId(ecole);
        var abonnement = abonnements.Tous.SingleOrDefault(a => a.Ecole == id);
        var portefeuille = portefeuilles.Tous.SingleOrDefault(p => p.Ecole == id);
        var smsDuMois = portefeuille?.Debits.Where(d => d.DebiteLe.Year == mois.Year && d.DebiteLe.Month == mois.Month).Sum(d => d.Credits) ?? 0;
        return Task.FromResult(new ConsommationDto(
            ecole,
            ecoles.Tous.Single(e => e.Id == id).Statut.ToString(),
            abonnement is null ? null : offres.Tous.Single(o => o.Id == abonnement.Offre).Nom,
            abonnement is null ? null : offres.Tous.Single(o => o.Id == abonnement.Offre).Prix.Montant.Amount,
            abonnement?.Periode.Debut,
            abonnement?.Periode.Fin,
            effectifs.Tous.Where(f => f.Ecole == id).MaxBy(f => f.OuvertLe)?.Nombre ?? 0,
            portefeuille?.Solde.Valeur ?? 0,
            smsDuMois,
            factures.Tous.Where(f => f.Ecole == id).Sum(f => f.ResteDu.Amount)));
    }

    public Task<IReadOnlyList<OffreDto>> OffresAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<OffreDto>>(offres.Tous
            .OrderBy(o => o.Nom, StringComparer.Ordinal)
            .Select(o => new OffreDto(o.Id.Value, o.Nom, o.Prix.Montant.Amount, o.Prix.Montant.Currency, o.QuotaSms.ParMois, o.EstProposee))
            .ToList());
}
