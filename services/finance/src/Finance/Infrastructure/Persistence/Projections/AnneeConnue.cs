namespace Finance.Infrastructure.Persistence.Projections;

/// <summary>Débuts des périodes d'une année : base des dates limites des tranches.</summary>
internal sealed class AnneeConnue(Guid id, List<DateOnly> debutsPeriodes)
{
    public Guid Id { get; private set; } = id;

    public List<DateOnly> DebutsPeriodes { get; set; } = debutsPeriodes;
}
