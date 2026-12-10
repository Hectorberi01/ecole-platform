namespace Scolarite.Domain.Referentiel;

public static class TypePeriodeExtensions
{
    public static int NombreDePeriodes(this TypePeriode type) => type switch
    {
        TypePeriode.Trimestre => 3,
        TypePeriode.Semestre => 2,
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Type de période inconnu."),
    };
}
