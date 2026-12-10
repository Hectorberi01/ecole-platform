using Administratif.Domain.Archives;

namespace Administratif.Application.Abstractions;

public interface IArchiveRepository
{
    void Add(DossierArchive dossier);

    Task<DossierArchive?> DeLEleveAsync(Guid eleve, CancellationToken cancellationToken);
}
