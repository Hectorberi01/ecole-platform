using Finance.Domain.Facturation;

namespace Finance.Application.Abstractions;

public interface IEcheancierRepository
{
    void Add(Echeancier echeancier);

    Task<Echeancier?> GetAsync(EcheancierId id, CancellationToken cancellationToken);

    Task<Echeancier?> DeLInscriptionAsync(Guid inscription, CancellationToken cancellationToken);

    Task<IReadOnlyList<Echeancier>> DeLEleveAsync(Guid eleve, CancellationToken cancellationToken);

    /// <summary>Échéanciers ayant au moins une échéance à venir dont la date est passée.</summary>
    Task<IReadOnlyList<Echeancier>> AvecEcheancesDepasseesAsync(DateOnly aujourdhui, CancellationToken cancellationToken);

    /// <summary>Échéanciers ayant au moins une échéance en retard.</summary>
    Task<IReadOnlyList<Echeancier>> AvecRetardsAsync(CancellationToken cancellationToken);
}
