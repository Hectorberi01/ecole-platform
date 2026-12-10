namespace Finance.Domain.Depenses;

public readonly record struct BudgetId(Guid Value)
{
    public static BudgetId Nouveau() => new(Guid.CreateVersion7());
}
