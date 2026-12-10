namespace Evaluation.Domain.Notes;

public readonly record struct DemandeModificationNoteId(Guid Value)
{
    public static DemandeModificationNoteId Nouveau() => new(Guid.CreateVersion7());
}
