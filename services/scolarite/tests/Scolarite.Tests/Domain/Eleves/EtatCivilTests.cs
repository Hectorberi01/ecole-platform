using Scolarite.Domain.Eleves;

namespace Scolarite.Tests.Domain.Eleves;

public sealed class EtatCivilTests
{
    [Fact]
    public void Le_nom_est_mis_en_majuscules_et_les_espaces_retires()
    {
        var etatCivil = EtatCivil.Creer("  Houngbédji ", " Afiavi ", Sexe.Feminin, new DateOnly(2014, 3, 12), "  ").Value;

        etatCivil.Nom.ShouldBe("HOUNGBÉDJI");
        etatCivil.Prenoms.ShouldBe("Afiavi");
        etatCivil.LieuNaissance.ShouldBeNull();
    }

    [Fact]
    public void Un_etat_civil_sans_nom_est_refuse()
    {
        EtatCivil.Creer("", "Afiavi", Sexe.Feminin, new DateOnly(2014, 3, 12)).Error.ShouldBe(EleveErrors.NomObligatoire);
    }

    [Fact]
    public void Un_etat_civil_sans_prenoms_est_refuse()
    {
        EtatCivil.Creer("Houngbédji", " ", Sexe.Feminin, new DateOnly(2014, 3, 12)).Error.ShouldBe(EleveErrors.PrenomsObligatoires);
    }

    [Fact]
    public void L_age_tient_compte_de_l_anniversaire()
    {
        var etatCivil = EtatCivil.Creer("Houngbédji", "Afiavi", Sexe.Feminin, new DateOnly(2014, 3, 12)).Value;

        etatCivil.AgeAu(new DateOnly(2026, 3, 11)).ShouldBe(11);
        etatCivil.AgeAu(new DateOnly(2026, 3, 12)).ShouldBe(12);
    }
}
