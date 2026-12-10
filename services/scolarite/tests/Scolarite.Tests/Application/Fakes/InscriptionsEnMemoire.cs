using BuildingBlocks.Testing;
using Scolarite.Application.Abstractions;
using Scolarite.Domain.Eleves;
using Scolarite.Domain.Inscriptions;
using Scolarite.Domain.Referentiel;

namespace Scolarite.Tests.Application.Fakes;

public sealed class InscriptionsEnMemoire(UniteDeTravailEnMemoire u) : DepotEnMemoire<Inscription, InscriptionId>(u), IInscriptionRepository
{
    public Task<IReadOnlyList<Inscription>> DeLEleveAsync(EleveId eleve, CancellationToken cancellationToken) =>
        Task.FromResult(Ou(i => i.EleveId == eleve));

    public Task<int> EffectifEnCoursAsync(ClasseId classe, CancellationToken cancellationToken) =>
        Task.FromResult(Tous.Count(i => i.ClasseId == classe && i.EstEnCours));

    public Task<IReadOnlyList<EleveId>> ElevesFacturablesAsync(AnneeScolaireId annee, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<EleveId>>(Ou(i => i.AnneeScolaireId == annee && i.ValideeLe != null && i.Statut != StatutInscription.Transferee)
            .Select(i => i.EleveId).Distinct().ToList());

    public Task<IReadOnlyList<EleveId>> ElevesTransferesAsync(AnneeScolaireId annee, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<EleveId>>(Ou(i => i.AnneeScolaireId == annee && i.Statut == StatutInscription.Transferee)
            .Select(i => i.EleveId).Distinct().ToList());
}
