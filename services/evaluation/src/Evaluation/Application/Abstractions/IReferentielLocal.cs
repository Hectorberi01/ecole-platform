namespace Evaluation.Application.Abstractions;

/// <summary>Lecture des copies locales alimentées par Scolarite et Rh : classes, élèves inscrits, affectations, transferts.</summary>
public interface IReferentielLocal
{
    Task<ClasseLocale?> ClasseAsync(Guid classe, CancellationToken cancellationToken);

    Task<IReadOnlyList<Guid>> ElevesAsync(Guid classe, CancellationToken cancellationToken);

    Task<bool> EstAffecteAsync(Guid utilisateur, Guid classe, string matiere, CancellationToken cancellationToken);

    Task<(Guid Ecole, Guid Eleve)?> OrigineDuTransfertAsync(Guid demandeTransfert, CancellationToken cancellationToken);
}
