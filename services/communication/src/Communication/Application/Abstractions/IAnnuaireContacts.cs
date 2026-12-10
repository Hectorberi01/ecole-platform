namespace Communication.Application.Abstractions;

/// <summary>Coordonnées des utilisateurs et parents de l'école courante (copie locale alimentée par Identite et Scolarite).</summary>
public interface IAnnuaireContacts
{
    Task<Contact?> ContactAsync(Guid utilisateur, CancellationToken cancellationToken);

    Task<IReadOnlyList<Contact>> ParentsDeLEleveAsync(Guid eleve, CancellationToken cancellationToken);

    Task<IReadOnlyList<Contact>> ParentsDeLaClasseAsync(Guid classe, CancellationToken cancellationToken);

    /// <summary>Fondateurs et directeurs de l'école courante (rôles reçus d'Identite).</summary>
    Task<IReadOnlyList<Contact>> DirectionAsync(CancellationToken cancellationToken);

    /// <summary>Prénom et nom affichés dans les messages aux parents.</summary>
    Task<string?> NomEleveAsync(Guid eleve, CancellationToken cancellationToken);
}
