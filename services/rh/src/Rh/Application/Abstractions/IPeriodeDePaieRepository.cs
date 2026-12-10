using Rh.Domain.Paie;

namespace Rh.Application.Abstractions;

public interface IPeriodeDePaieRepository
{
    void Add(PeriodeDePaie periode);

    Task<PeriodeDePaie?> PourAsync(MoisPaie mois, CancellationToken cancellationToken);
}
