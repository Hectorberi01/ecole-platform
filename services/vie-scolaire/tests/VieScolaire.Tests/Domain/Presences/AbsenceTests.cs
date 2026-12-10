using VieScolaire.Domain.Presences;
using VieScolaire.Tests.Domain.Builders;

namespace VieScolaire.Tests.Domain.Presences;

public sealed class AbsenceTests
{
    [Fact]
    public void Chaque_absent_d_un_appel_valide_devient_une_absence_signalee()
    {
        var absences = Absence.DepuisAppel(SeanceBuilder.AvecAppel(valide: true), Horloge.Au(2026, 10, 5));

        var absence = absences.ShouldHaveSingleItem();
        absence.Eleve.ShouldBe(SeanceBuilder.Koffi);
        absence.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<AbsenceSignalee>().Date.ShouldBe(new DateOnly(2026, 10, 5));
    }

    [Fact]
    public void Un_appel_non_valide_ne_cree_pas_d_absence()
    {
        Absence.DepuisAppel(SeanceBuilder.AvecAppel(valide: false), Horloge.Au(2026, 10, 5)).ShouldBeEmpty();
    }

    [Fact]
    public void Justifier_une_absence_leve_AbsenceJustifiee_une_seule_fois()
    {
        var absence = Absence.DepuisAppel(SeanceBuilder.AvecAppel(valide: true), Horloge.Au(2026, 10, 5)).Single();
        var justificatif = Justificatif.Depuis("Fièvre, certificat joint", "absences/koffi-certificat.pdf").Value;

        absence.Justifier(justificatif, Horloge.Au(2026, 10, 6)).IsSuccess.ShouldBeTrue();

        absence.Statut.ShouldBe(StatutAbsence.Justifiee);
        absence.DomainEvents.OfType<AbsenceJustifiee>().ShouldHaveSingleItem();
        absence.Justifier(justificatif, Horloge.Au(2026, 10, 7)).Error.ShouldBe(PresencesErrors.DejaJustifiee);
    }

    [Fact]
    public void Un_retard_de_plus_de_quatre_heures_est_refuse()
    {
        MinutesRetard.Depuis(241).Error.ShouldBe(PresencesErrors.RetardInvalide);
    }
}
