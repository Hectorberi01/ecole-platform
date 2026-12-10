using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Scolarite.Domain.Mobilite;

/// <summary>Raison d'un report de libération, visible du parent. AUCUN chiffre : on ne communique jamais de montant.</summary>
public sealed class MotifReport : ValueObject
{
    public const int LongueurMaximale = 300;

    private MotifReport(string texte) => Texte = texte;

    public string Texte { get; }

    public static Result<MotifReport> Depuis(string texte)
    {
        var motif = (texte ?? string.Empty).Trim();
        if (motif.Length is < 5 or > LongueurMaximale)
        {
            return TransfertErrors.MotifReportInvalide;
        }

        return motif.Any(char.IsDigit) ? TransfertErrors.MotifReportAvecMontant : new MotifReport(motif);
    }

    public override string ToString() => Texte;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Texte;
    }
}
