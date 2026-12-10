using Finance.Domain.Tarification;

namespace Finance.Application.Abstractions;

/// <summary>Données de Scolarite utiles à la facturation (copie locale des événements).</summary>
public interface IContexteScolaire
{
    /// <summary>Niveau de la classe (ex. Sixieme) et situation de l'élève (rang dans la fratrie, enfant du personnel, boursier).</summary>
    Task<(string Niveau, SituationEleve Situation)?> PourAsync(Guid eleve, Guid classe, CancellationToken cancellationToken);

    /// <summary>Dates limites des tranches de l'année, dans l'ordre.</summary>
    Task<IReadOnlyList<DateOnly>> DatesTranchesAsync(Guid anneeScolaire, CancellationToken cancellationToken);
}
