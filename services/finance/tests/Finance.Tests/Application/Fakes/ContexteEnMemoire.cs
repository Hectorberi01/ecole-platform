using Finance.Application.Abstractions;
using Finance.Domain.Tarification;

namespace Finance.Tests.Application.Fakes;

/// <summary>Toute classe est de niveau Sixieme ; élève aîné ; trois tranches.</summary>
public sealed class ContexteEnMemoire : IContexteScolaire
{
    public static readonly DateOnly[] Tranches = [new(2026, 9, 30), new(2027, 1, 15), new(2027, 4, 15)];

    public Task<(string Niveau, SituationEleve Situation)?> PourAsync(Guid eleve, Guid classe, CancellationToken cancellationToken) =>
        Task.FromResult<(string, SituationEleve)?>(("Sixieme", new SituationEleve(1, false, false, [])));

    public Task<IReadOnlyList<DateOnly>> DatesTranchesAsync(Guid anneeScolaire, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<DateOnly>>(Tranches);
}
