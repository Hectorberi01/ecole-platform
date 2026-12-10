namespace Communication.Infrastructure.Persistence.Annuaire;

/// <summary>Rôle de direction (fondateur, directeur) d'un compte dans l'école (tenant_id caché, RLS ; identite.utilisateur.v1).</summary>
internal sealed class MembreDirection(Guid attribution, Guid utilisateur, string role)
{
    public Guid Attribution { get; private set; } = attribution;

    public Guid Utilisateur { get; private set; } = utilisateur;

    public string Role { get; private set; } = role;
}
