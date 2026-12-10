using BuildingBlocks.Domain;
using BuildingBlocks.Testing;
using Evaluation.Application.Abstractions;
using Evaluation.Domain.Bulletins;

namespace Evaluation.Tests.Application.Fakes;

public sealed class BulletinsEnMemoire(UniteDeTravailEnMemoire uniteDeTravail) : DepotEnMemoire<Bulletin, BulletinId>(uniteDeTravail), IBulletinRepository
{
    public Task<Bulletin?> DeLEleveAsync(Guid eleve, Guid periode, CancellationToken cancellationToken) =>
        Task.FromResult(Ou(b => b.Eleve == eleve && b.Periode == periode).SingleOrDefault());

    public Task<IReadOnlyList<Bulletin>> DeLaClasseAsync(Guid classe, Guid periode, CancellationToken cancellationToken) =>
        Task.FromResult(Ou(b => b.Classe == classe && b.Periode == periode));

    public Task<IReadOnlyList<Bulletin>> PubliesDeAsync(EcoleId ecole, Guid eleve, CancellationToken cancellationToken) =>
        Task.FromResult(Ou(b => b.TenantId == ecole.Value && b.Eleve == eleve && b.Statut == StatutBulletin.Publie));
}
