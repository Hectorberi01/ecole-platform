namespace Evaluation.Domain.ConseilDeClasse;

public readonly record struct DecisionEleveId(Guid Value)
{
    public static DecisionEleveId Nouveau() => new(Guid.CreateVersion7());
}
