using Finance.Domain.Recouvrement;

namespace Finance.Application.Abstractions;

public interface IDossierRelanceRepository
{
    void Add(DossierRelance dossier);

    Task<DossierRelance?> GetAsync(DossierRelanceId id, CancellationToken cancellationToken);

    Task<IReadOnlyList<DossierRelance>> OuvertsAsync(CancellationToken cancellationToken);
}
