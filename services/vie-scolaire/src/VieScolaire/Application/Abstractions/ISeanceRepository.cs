using VieScolaire.Domain.EmploiDuTemps;

namespace VieScolaire.Application.Abstractions;

public interface ISeanceRepository
{
    void Add(Seance seance);

    Task<Seance?> GetAsync(SeanceId id, CancellationToken cancellationToken);

    Task<bool> ExisteAsync(Guid classe, DateOnly date, TimeOnly debut, CancellationToken cancellationToken);
}
