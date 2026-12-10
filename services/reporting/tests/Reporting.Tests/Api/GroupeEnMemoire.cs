using BuildingBlocks.Domain;
using Reporting.Application.Abstractions;

namespace Reporting.Tests.Api;

/// <summary>Groupe scolaire fixé par le test.</summary>
public sealed class GroupeEnMemoire : IAnnuaireGroupes
{
    public HashSet<Guid> Ecoles { get; } = [];

    public Task<IReadOnlyList<EcoleId>> EcolesDuGroupeAsync(EcoleId ecole, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<EcoleId>>(Ecoles.Contains(ecole.Value) ? Ecoles.Select(e => new EcoleId(e)).ToList() : [ecole]);
}
