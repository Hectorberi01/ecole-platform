namespace Identite.Domain.Comptes;

public readonly record struct UtilisateurId(Guid Value)
{
    public static UtilisateurId Nouveau() => new(Guid.CreateVersion7());
}
