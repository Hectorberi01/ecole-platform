using BuildingBlocks.Domain;

namespace Evaluation.Domain.BulletinsExternes;

public sealed class LigneBulletinRecu : Entity<LigneBulletinRecuId>
{
    private LigneBulletinRecu(LigneBulletinRecuId id, string matiere, int? coefficient, decimal moyenne)
        : base(id)
    {
        Matiere = matiere;
        Coefficient = coefficient;
        Moyenne = moyenne;
    }

    public string Matiere { get; private set; }

    public int? Coefficient { get; private set; }

    public decimal Moyenne { get; private set; }

    internal static LigneBulletinRecu Creer(string matiere, int? coefficient, decimal moyenne) =>
        new(LigneBulletinRecuId.Nouveau(), matiere.Trim(), coefficient, moyenne);
}
