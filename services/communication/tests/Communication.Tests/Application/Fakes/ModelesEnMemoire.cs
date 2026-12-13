using BuildingBlocks.Testing;
using Communication.Application.Abstractions;
using Communication.Domain.Modeles;

namespace Communication.Tests.Application.Fakes;

public sealed class ModelesEnMemoire(UniteDeTravailEnMemoire u) : DepotEnMemoire<ModeleMessage, ModeleMessageId>(u), IModeleMessageRepository
{
    public Task<ModeleMessage?> PourAsync(EvenementDeclencheur evenement, Langue langue, CancellationToken cancellationToken) =>
        Task.FromResult(Ou(m => m.Evenement == evenement && m.Langue == langue).SingleOrDefault());

    public Task<IReadOnlyList<ModeleMessage>> DeLEcoleAsync(CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<ModeleMessage>>(Tous.ToList());
}
