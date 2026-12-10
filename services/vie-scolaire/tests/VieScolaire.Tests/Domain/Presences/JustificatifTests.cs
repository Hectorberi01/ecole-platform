using VieScolaire.Domain.Presences;
using VieScolaire.Tests.Domain.Builders;

namespace VieScolaire.Tests.Domain.Presences;

public sealed class JustificatifTests
{
    private static Absence UneAbsence()
    {
        var absence = Absence.DepuisAppel(SeanceBuilder.AvecAppel(valide: true), Horloge.Au(2026, 10, 5)).First();
        absence.ClearDomainEvents();
        return absence;
    }

    [Fact]
    public void Un_justificatif_depose_puis_accepte_justifie_l_absence()
    {
        var absence = UneAbsence();

        absence.DeposerJustificatif(Justificatif.Depuis("Consultation médicale").Value).IsSuccess.ShouldBeTrue();
        absence.AccepterJustificatif(Horloge.Au(2026, 10, 6)).IsSuccess.ShouldBeTrue();

        absence.Statut.ShouldBe(StatutAbsence.Justifiee);
        absence.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<AbsenceJustifiee>();
    }

    [Fact]
    public void Un_justificatif_refuse_porte_un_motif_et_un_autre_peut_etre_depose()
    {
        var absence = UneAbsence();
        absence.DeposerJustificatif(Justificatif.Depuis("Panne de réveil").Value);

        absence.RefuserJustificatif("").Error.ShouldBe(PresencesErrors.MotifRefusObligatoire);
        absence.RefuserJustificatif("Motif non recevable").IsSuccess.ShouldBeTrue();
        absence.Statut.ShouldBe(StatutAbsence.JustificatifRefuse);

        absence.DeposerJustificatif(Justificatif.Depuis("Certificat médical", "pieces/certificat.pdf").Value).IsSuccess.ShouldBeTrue();
        absence.MotifRefus.ShouldBeNull();
        absence.DeposerJustificatif(Justificatif.Depuis("Doublon").Value).Error.ShouldBe(PresencesErrors.JustificatifNonAttendu);
    }

    [Fact]
    public void Sans_justificatif_depose_rien_a_accepter()
    {
        UneAbsence().AccepterJustificatif(Horloge.Au(2026, 10, 6)).Error.ShouldBe(PresencesErrors.AucunJustificatifDepose);
    }
}
