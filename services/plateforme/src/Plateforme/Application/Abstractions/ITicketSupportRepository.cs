using Plateforme.Domain.Support;

namespace Plateforme.Application.Abstractions;

public interface ITicketSupportRepository
{
    void Add(TicketSupport ticket);

    Task<TicketSupport?> GetAsync(TicketSupportId id, CancellationToken cancellationToken);
}
