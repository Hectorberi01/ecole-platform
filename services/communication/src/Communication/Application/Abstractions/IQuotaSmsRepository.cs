using Communication.Domain.Quotas;

namespace Communication.Application.Abstractions;

public interface IQuotaSmsRepository
{
    void Add(QuotaSms quota);

    Task<QuotaSms?> DeLEcoleAsync(CancellationToken cancellationToken);
}
