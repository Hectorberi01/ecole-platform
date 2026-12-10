using VieScolaire.Domain.Discipline;
using VieScolaire.Tests.Domain.Builders;

namespace VieScolaire.Tests.Domain.Discipline;

public sealed class DisciplineTests
{
    private static readonly Guid Surveillant = Guid.CreateVersion7();
    private static readonly Guid Directeur = Guid.CreateVersion7();

    private static Incident Bagarre(int gravite) =>
        Incident.Signaler(Ecoles.LesEtoiles, new DateOnly(2026, 10, 5), "Bagarre dans la cour", Gravite.Depuis(gravite).Value, [SeanceBuilder.Koffi], Surveillant, Horloge.Au(2026, 10, 5)).Value;

    [Fact]
    public void Signaler_un_incident_leve_IncidentSignale()
    {
        Bagarre(2).DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<IncidentSignale>().Gravite.ShouldBe(2);
    }

    [Fact]
    public void Un_incident_sans_eleve_est_refuse()
    {
        Incident.Signaler(Ecoles.LesEtoiles, new DateOnly(2026, 10, 5), "Vitre cassée", Gravite.Depuis(1).Value, [], Surveillant, Horloge.Au(2026, 10, 5)).Error
            .ShouldBe(DisciplineErrors.SansEleve);
    }

    [Fact]
    public void Une_retenue_a_une_duree_en_heures()
    {
        Sanction.Prononcer(Ecoles.LesEtoiles, SeanceBuilder.Koffi, null, TypeSanction.Retenue, null, new DateOnly(2026, 10, 7), Directeur, Horloge.Au(2026, 10, 5)).Error
            .ShouldBe(DisciplineErrors.DureeIncoherente);
        Sanction.Prononcer(Ecoles.LesEtoiles, SeanceBuilder.Koffi, null, TypeSanction.Retenue, DureeSanction.Depuis(2).Value, new DateOnly(2026, 10, 7), Directeur, Horloge.Au(2026, 10, 5))
            .Value.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<SanctionPrononcee>();
    }

    [Fact]
    public void Une_exclusion_exige_un_incident_grave()
    {
        Sanction.Prononcer(Ecoles.LesEtoiles, SeanceBuilder.Koffi, Bagarre(2), TypeSanction.ExclusionTemporaire, DureeSanction.Depuis(3).Value, new DateOnly(2026, 10, 7), Directeur, Horloge.Au(2026, 10, 5)).Error
            .ShouldBe(DisciplineErrors.ExclusionSansIncidentGrave);
        Sanction.Prononcer(Ecoles.LesEtoiles, SeanceBuilder.Koffi, Bagarre(3), TypeSanction.ExclusionTemporaire, DureeSanction.Depuis(3).Value, new DateOnly(2026, 10, 7), Directeur, Horloge.Au(2026, 10, 5))
            .IsSuccess.ShouldBeTrue();
    }

    [Fact]
    public void On_ne_sanctionne_pas_un_eleve_absent_de_l_incident()
    {
        Sanction.Prononcer(Ecoles.LesEtoiles, SeanceBuilder.Afiavi, Bagarre(3), TypeSanction.Avertissement, null, new DateOnly(2026, 10, 7), Directeur, Horloge.Au(2026, 10, 5)).Error
            .ShouldBe(DisciplineErrors.EleveNonImplique);
    }

    [Fact]
    public void Une_sanction_executee_ne_s_annule_plus()
    {
        var sanction = Sanction.Prononcer(Ecoles.LesEtoiles, SeanceBuilder.Koffi, null, TypeSanction.Avertissement, null, new DateOnly(2026, 10, 7), Directeur, Horloge.Au(2026, 10, 5)).Value;
        sanction.Executer().IsSuccess.ShouldBeTrue();

        sanction.Annuler("Erreur").Error.ShouldBe(DisciplineErrors.TransitionInterdite(StatutSanction.Executee, StatutSanction.Annulee));
    }
}
