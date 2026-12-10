using VieScolaire.Domain.EmploiDuTemps;
using VieScolaire.Domain.Presences;

namespace VieScolaire.Tests.Domain.Builders;

public static class SeanceBuilder
{
    public static readonly Guid SixiemeA = Guid.Parse("0193a5b0-7c1e-7a00-8000-0000000000c1");
    public static readonly Guid Enseignant = Guid.Parse("0193a5b0-7c1e-7a00-8000-0000000000b1");
    public static readonly Guid Afiavi = Guid.Parse("0193a5b0-7c1e-7a00-8000-0000000000e1");
    public static readonly Guid Koffi = Guid.Parse("0193a5b0-7c1e-7a00-8000-0000000000e2");
    public static readonly Guid Ines = Guid.Parse("0193a5b0-7c1e-7a00-8000-0000000000e3");

    public static CreneauHoraire HuitNeuf => CreneauHoraire.Depuis(new TimeOnly(8, 0), new TimeOnly(9, 0)).Value;

    public static Seance Prevue() => Seance.Planifier(Ecoles.LesEtoiles, SixiemeA, new DateOnly(2026, 10, 5), HuitNeuf, "maths", Enseignant);

    /// <summary>Afiavi présente, Koffi absent, Inès en retard de 10 minutes.</summary>
    public static Seance AvecAppel(bool valide)
    {
        var seance = Prevue();
        seance.FaireAppel(Enseignant, [(Afiavi, EtatPresence.Present, null), (Koffi, EtatPresence.Absent, null), (Ines, EtatPresence.Retard, 10)], Horloge.Au(2026, 10, 5)).IsSuccess.ShouldBeTrue();
        if (valide)
        {
            seance.ValiderAppel(Horloge.Au(2026, 10, 5)).IsSuccess.ShouldBeTrue();
        }

        seance.ClearDomainEvents();
        return seance;
    }
}
