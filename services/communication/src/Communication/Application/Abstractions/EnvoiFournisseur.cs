namespace Communication.Application.Abstractions;

public sealed record EnvoiFournisseur(bool Reussi, string? Erreur = null)
{
    public static EnvoiFournisseur Ok { get; } = new(true);
}
