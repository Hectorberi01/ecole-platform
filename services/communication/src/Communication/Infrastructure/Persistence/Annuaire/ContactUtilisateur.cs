namespace Communication.Infrastructure.Persistence.Annuaire;

/// <summary>Coordonnées d'un compte (identite.utilisateur.v1) : toutes écoles, hors RLS.</summary>
internal sealed class ContactUtilisateur(Guid id, string? telephone, string? email)
{
    public Guid Id { get; private set; } = id;

    public string? Telephone { get; set; } = telephone;

    public string? Email { get; set; } = email;
}
