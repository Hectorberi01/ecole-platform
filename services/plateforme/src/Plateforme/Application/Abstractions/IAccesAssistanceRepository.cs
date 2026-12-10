using Plateforme.Domain.Support;

namespace Plateforme.Application.Abstractions;

public interface IAccesAssistanceRepository
{
    void Add(AccesAssistance acces);

    Task<AccesAssistance?> GetAsync(AccesAssistanceId id, CancellationToken cancellationToken);
}
