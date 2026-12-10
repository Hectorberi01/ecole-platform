using Administratif.Application.Abstractions;
using Administratif.Domain.Archives;
using BuildingBlocks.Testing;

namespace Administratif.Tests.Application;

public sealed class ArchivesEnMemoire(UniteDeTravailEnMemoire u) : DepotEnMemoire<DossierArchive, DossierArchiveId>(u), IArchiveRepository
{
    public Task<DossierArchive?> DeLEleveAsync(Guid eleve, CancellationToken cancellationToken) => Task.FromResult(Ou(d => d.Eleve == eleve).SingleOrDefault());
}
