using BuildingBlocks.Domain;

namespace Scolarite.Domain.Referentiel;

/// <summary>Trimestre ou semestre d'une année scolaire. Modifiée uniquement par AnneeScolaire.</summary>
public sealed class Periode : Entity<PeriodeId>
{
    private Periode(PeriodeId id, TypePeriode type, int numero, DateOnly debut, DateOnly fin)
        : base(id)
    {
        Type = type;
        Numero = numero;
        Debut = debut;
        Fin = fin;
    }

    public TypePeriode Type { get; private set; }

    public int Numero { get; private set; }

    public DateOnly Debut { get; private set; }

    public DateOnly Fin { get; private set; }

    public string Libelle => $"{Type} {Numero}";

    public bool Contient(DateOnly date) => date >= Debut && date <= Fin;

    internal static Periode Creer(TypePeriode type, int numero, PlagePeriode plage) => new(PeriodeId.Nouveau(), type, numero, plage.Debut, plage.Fin);
}
