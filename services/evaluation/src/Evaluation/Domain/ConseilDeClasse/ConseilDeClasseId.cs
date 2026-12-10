namespace Evaluation.Domain.ConseilDeClasse;

public readonly record struct ConseilDeClasseId(Guid Value)
{
    public static ConseilDeClasseId Nouveau() => new(Guid.CreateVersion7());
}
