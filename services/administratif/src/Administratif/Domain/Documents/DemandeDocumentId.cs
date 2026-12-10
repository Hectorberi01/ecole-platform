namespace Administratif.Domain.Documents;

public readonly record struct DemandeDocumentId(Guid Value)
{
    public static DemandeDocumentId Nouveau() => new(Guid.CreateVersion7());
}
