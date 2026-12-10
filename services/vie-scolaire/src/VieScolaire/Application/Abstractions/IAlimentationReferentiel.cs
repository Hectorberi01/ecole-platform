namespace VieScolaire.Application.Abstractions;

/// <summary>Alimentation des copies locales par les événements de Scolarite et Rh (handlers d'intégration, avec l'inbox).</summary>
public interface IAlimentationReferentiel
{
    Task AffecterAsync(Guid affectation, Guid employe, Guid? utilisateur, Guid classe, string matiere, CancellationToken cancellationToken);

    Task RetirerAffectationAsync(Guid affectation, CancellationToken cancellationToken);

    Task InscrireAsync(Guid classe, Guid eleve, CancellationToken cancellationToken);

    Task RetirerEleveAsync(Guid eleve, CancellationToken cancellationToken);
}
