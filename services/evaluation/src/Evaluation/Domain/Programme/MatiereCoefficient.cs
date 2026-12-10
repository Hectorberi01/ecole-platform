using BuildingBlocks.Domain;

namespace Evaluation.Domain.Programme;

public sealed class MatiereCoefficient : Entity<MatiereCoefficientId>
{
#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private MatiereCoefficient()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private MatiereCoefficient(MatiereCoefficientId id, CodeMatiere code, string libelle, Coefficient coefficient)
        : base(id)
    {
        Code = code;
        Libelle = libelle;
        Coefficient = coefficient;
    }

    public CodeMatiere Code { get; private set; }

    public string Libelle { get; private set; }

    public Coefficient Coefficient { get; private set; }

    internal static MatiereCoefficient Creer(CodeMatiere code, string libelle, Coefficient coefficient) =>
        new(MatiereCoefficientId.Nouveau(), code, libelle.Trim(), coefficient);

    internal void Changer(Coefficient coefficient) => Coefficient = coefficient;
}
