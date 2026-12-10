namespace Evaluation.Domain.Programme;

public readonly record struct MatiereCoefficientId(Guid Value)
{
    public static MatiereCoefficientId Nouveau() => new(Guid.CreateVersion7());
}
