using BuildingBlocks.Domain;

namespace Scolarite.Domain.Referentiel;

/// <summary>Libellé d'une année scolaire : année de début et année de fin (ex. 2026-2027).</summary>
public sealed class LibelleAnnee : ValueObject
{
    private LibelleAnnee(int anneeDebut) => AnneeDebut = anneeDebut;

    public int AnneeDebut { get; }

    public string Valeur => $"{AnneeDebut}-{AnneeDebut + 1}";

    public static LibelleAnnee Commencant(int anneeDebut) => new(anneeDebut);

    public override string ToString() => Valeur;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return AnneeDebut;
    }
}
