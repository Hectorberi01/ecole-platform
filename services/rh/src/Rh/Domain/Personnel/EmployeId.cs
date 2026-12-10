namespace Rh.Domain.Personnel;

public readonly record struct EmployeId(Guid Value)
{
    public static EmployeId Nouveau() => new(Guid.CreateVersion7());
}
