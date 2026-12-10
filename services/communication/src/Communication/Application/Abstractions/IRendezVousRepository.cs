using Communication.Domain.Annonces;

namespace Communication.Application.Abstractions;

public interface IRendezVousRepository
{
    void Add(RendezVous rendezVous);

    Task<RendezVous?> GetAsync(RendezVousId id, CancellationToken cancellationToken);
}
