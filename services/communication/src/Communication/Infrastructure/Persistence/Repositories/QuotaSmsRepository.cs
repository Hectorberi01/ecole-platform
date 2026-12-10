using Communication.Application.Abstractions;
using Communication.Domain.Quotas;
using Microsoft.EntityFrameworkCore;

namespace Communication.Infrastructure.Persistence.Repositories;

internal sealed class QuotaSmsRepository(CommunicationDbContext db) : IQuotaSmsRepository
{
    public void Add(QuotaSms quota) => db.Set<QuotaSms>().Add(quota);

    // Filtre tenant global : un seul quota par école.
    public Task<QuotaSms?> DeLEcoleAsync(CancellationToken cancellationToken) => db.Set<QuotaSms>().SingleOrDefaultAsync(cancellationToken);
}
