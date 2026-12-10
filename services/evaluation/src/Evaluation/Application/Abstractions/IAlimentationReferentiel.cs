namespace Evaluation.Application.Abstractions;

/// <summary>Alimentation des copies locales par les événements de Scolarite et Rh (handlers d'intégration, avec l'inbox).</summary>
public interface IAlimentationReferentiel
{
    Task EnregistrerClasseAsync(Guid classe, Guid anneeScolaire, string niveau, string? serie, CancellationToken cancellationToken);

    Task InscrireAsync(Guid classe, Guid eleve, CancellationToken cancellationToken);

    Task AffecterAsync(Guid affectation, Guid? utilisateur, Guid classe, string matiere, CancellationToken cancellationToken);

    Task RetirerAffectationAsync(Guid affectation, CancellationToken cancellationToken);

    Task EnregistrerDepartAsync(Guid demandeTransfert, Guid ecoleOrigine, Guid eleveOrigine, CancellationToken cancellationToken);
}
