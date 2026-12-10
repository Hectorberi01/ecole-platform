using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Evaluation.Domain.Calcul;

/// <summary>Arrondi des moyennes propre à chaque école (EV-03).</summary>
public sealed class RegleArrondi : ValueObject
{
    private RegleArrondi(int decimales, ModeArrondi mode)
    {
        Decimales = decimales;
        Mode = mode;
    }

    /// <summary>Deux décimales, au plus proche : 12,345 → 12,35.</summary>
    public static RegleArrondi ParDefaut { get; } = new(2, ModeArrondi.AuPlusProche);

    public int Decimales { get; }

    public ModeArrondi Mode { get; }

    public static Result<RegleArrondi> Depuis(int decimales, ModeArrondi mode) =>
        decimales is >= 0 and <= 2 ? new RegleArrondi(decimales, mode) : CalculErrors.RegleInvalide;

    public decimal Arrondir(decimal valeur)
    {
        var facteur = Decimales switch { 0 => 1m, 1 => 10m, _ => 100m };
        return Mode switch
        {
            ModeArrondi.Inferieur => decimal.Floor(valeur * facteur) / facteur,
            ModeArrondi.Superieur => decimal.Ceiling(valeur * facteur) / facteur,
            _ => decimal.Round(valeur, Decimales, MidpointRounding.AwayFromZero),
        };
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Decimales;
        yield return Mode;
    }
}
