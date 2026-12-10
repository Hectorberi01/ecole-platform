namespace BuildingBlocks.Application.Securite;

/// <summary>Auteur de la requête : un utilisateur connecté (rôles dans l'école courante) ou le système (message Kafka, tâche planifiée).</summary>
public interface IUtilisateurCourant
{
    /// <summary>UtilisateurId (claim sub) ; nul pour le système ou un appel anonyme.</summary>
    Guid? Id { get; }

    /// <summary>École du contexte (tenant) ; nulle hors contexte d'école.</summary>
    Guid? EcoleId { get; }

    bool EstSysteme { get; }

    IReadOnlyCollection<string> Roles { get; }

    /// <summary>Élèves visibles par un parent (ses enfants) ou un élève (lui-même), d'après le jeton. Null : portée non fournie (doublures de test).</summary>
    IReadOnlyCollection<Guid>? ElevesAccessibles => null;

    bool EstAuthentifie => Id is not null;

    bool A(string role) => Roles.Contains(role, StringComparer.Ordinal);

    bool AUnDe(IEnumerable<string> roles) => roles.Any(A);

    Guid RequireId() => Id ?? throw new AccesRefuseException("Utilisateur non authentifié.", authentifie: false);

    Guid RequireEcoleId() => EcoleId ?? throw new EcoleRequiseException();
}
