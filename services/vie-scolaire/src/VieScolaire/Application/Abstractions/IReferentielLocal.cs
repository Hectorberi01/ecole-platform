namespace VieScolaire.Application.Abstractions;

/// <summary>Lecture des copies locales : affectations (compte et employé de l'enseignant) et listes d'appel par classe.</summary>
public interface IReferentielLocal
{
    Task<Guid?> ClasseDeLEleveAsync(Guid eleve, CancellationToken cancellationToken);

    /// <summary>Employé (Rh) lié au compte de l'enseignant, pour compter ses heures.</summary>
    Task<Guid?> EmployeDuCompteAsync(Guid utilisateur, CancellationToken cancellationToken);
}
