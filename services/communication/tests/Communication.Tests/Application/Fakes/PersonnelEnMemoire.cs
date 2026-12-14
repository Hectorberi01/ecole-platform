using Communication.Application.Abstractions;

namespace Communication.Tests.Application.Fakes;

public sealed class PersonnelEnMemoire : IPersonnelEcole
{
    public HashSet<Guid> Membres { get; } = [];

    public Task<IReadOnlyCollection<Guid>> MembresAsync(CancellationToken cancellationToken) => Task.FromResult<IReadOnlyCollection<Guid>>(Membres);
}
