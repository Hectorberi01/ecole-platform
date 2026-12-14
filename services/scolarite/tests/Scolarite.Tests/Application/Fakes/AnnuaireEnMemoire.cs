using BuildingBlocks.Domain;
using Scolarite.Application.Abstractions;

namespace Scolarite.Tests.Application.Fakes;

/// <summary>Toutes les écoles existent ; celles ajoutées à MemeGroupe sont d'un même groupe.</summary>
public sealed class AnnuaireEnMemoire : IAnnuaireEcoles
{
    public HashSet<EcoleId> MemeGroupe { get; } = [];

    public Task<bool> ExisteAsync(EcoleId ecole, CancellationToken cancellationToken) => Task.FromResult(true);

    public Task<bool> MemeGroupeAsync(EcoleId une, EcoleId autre, CancellationToken cancellationToken) =>
        Task.FromResult(MemeGroupe.Contains(une) && MemeGroupe.Contains(autre));

    public List<EcoleAnnuaire> Ecoles { get; } = [];

    public Task<IReadOnlyList<EcoleAnnuaire>> ToutesAsync(CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<EcoleAnnuaire>>(Ecoles);
}
