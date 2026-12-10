namespace Scolarite.Domain.Referentiel;

public static class NiveauExtensions
{
    public static Cycle Cycle(this Niveau niveau) => niveau switch
    {
        Niveau.Maternelle1 or Niveau.Maternelle2 => Referentiel.Cycle.Maternel,
        >= Niveau.CI and <= Niveau.CM2 => Referentiel.Cycle.Primaire,
        >= Niveau.Sixieme and <= Niveau.Troisieme => Referentiel.Cycle.PremierCycle,
        >= Niveau.Seconde and <= Niveau.Terminale => Referentiel.Cycle.SecondCycle,
        _ => throw new ArgumentOutOfRangeException(nameof(niveau), niveau, "Niveau inconnu."),
    };

    /// <summary>Seul le second cycle (2nde, 1ère, Tle) est organisé en séries.</summary>
    public static bool ExigeUneSerie(this Niveau niveau) => niveau.Cycle() == Referentiel.Cycle.SecondCycle;
}
