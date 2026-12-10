using BuildingBlocks.Domain;
using BuildingBlocks.Testing;
using Plateforme.Application.Abstractions;
using Plateforme.Domain.FacturationSaas;

namespace Plateforme.Tests.Application.Fakes;

public sealed class EffectifsEnMemoire(UniteDeTravailEnMemoire u) : DepotEnMemoire<EffectifFacture, EffectifFactureId>(u), IEffectifFactureRepository
{
    public Task<EffectifFacture?> GetAsync(EcoleId ecole, Guid anneeScolaire, CancellationToken cancellationToken) =>
        Task.FromResult(Ou(e => e.Ecole == ecole && e.AnneeScolaire == anneeScolaire).SingleOrDefault());

    public Task<EffectifFacture?> DernierAsync(EcoleId ecole, CancellationToken cancellationToken) =>
        Task.FromResult(Ou(e => e.Ecole == ecole).MaxBy(e => e.OuvertLe));
}
