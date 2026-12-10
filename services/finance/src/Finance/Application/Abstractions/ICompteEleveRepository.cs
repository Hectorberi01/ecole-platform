using Finance.Domain.Facturation;

namespace Finance.Application.Abstractions;

public interface ICompteEleveRepository
{
    void Add(CompteEleve compte);

    Task<bool> ExistsForEleveAsync(Guid eleveId, CancellationToken cancellationToken);

    Task<CompteEleve?> GetByEleveAsync(Guid eleveId, CancellationToken cancellationToken);
}
