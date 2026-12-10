using VieScolaire.Domain.EmploiDuTemps;
using VieScolaire.Tests.Domain.Builders;
using Edt = VieScolaire.Domain.EmploiDuTemps.EmploiDuTemps;

namespace VieScolaire.Tests.Domain.EmploiDuTemps;

public sealed class EmploiDuTempsTests
{
    private static readonly Guid Annee = Guid.CreateVersion7();
    private static readonly Salle Salle12 = Salle.Depuis("Salle 12").Value;

    private static Edt De(Guid classe) => Edt.Creer(Ecoles.LesEtoiles, classe, Annee);

    [Theory]
    [InlineData(8, 0, 8, 10)]
    [InlineData(9, 0, 8, 0)]
    [InlineData(5, 0, 6, 0)]
    public void Un_creneau_trop_court_inverse_ou_hors_horaires_est_refuse(int h1, int m1, int h2, int m2)
    {
        CreneauHoraire.Depuis(new TimeOnly(h1, m1), new TimeOnly(h2, m2)).Error.ShouldBe(EmploiDuTempsErrors.CreneauInvalide);
    }

    [Fact]
    public void Deux_cours_de_la_meme_classe_ne_se_chevauchent_pas()
    {
        var edt = De(SeanceBuilder.SixiemeA);
        edt.AjouterCreneau(JourSemaine.Lundi, SeanceBuilder.HuitNeuf, "MATHS", SeanceBuilder.Enseignant, Salle12).IsSuccess.ShouldBeTrue();

        edt.AjouterCreneau(JourSemaine.Lundi, CreneauHoraire.Depuis(new TimeOnly(8, 30), new TimeOnly(9, 30)).Value, "SVT", Guid.CreateVersion7(), null).Error
            .ShouldBe(EmploiDuTempsErrors.ChevauchementDansLaClasse);
        edt.AjouterCreneau(JourSemaine.Lundi, CreneauHoraire.Depuis(new TimeOnly(9, 0), new TimeOnly(10, 0)).Value, "SVT", Guid.CreateVersion7(), null).IsSuccess.ShouldBeTrue();
    }

    [Fact]
    public void Un_enseignant_reserve_dans_deux_classes_au_meme_moment_est_un_conflit()
    {
        var sixiemeA = De(SeanceBuilder.SixiemeA);
        sixiemeA.AjouterCreneau(JourSemaine.Lundi, SeanceBuilder.HuitNeuf, "MATHS", SeanceBuilder.Enseignant, null).IsSuccess.ShouldBeTrue();
        var sixiemeB = De(Guid.CreateVersion7());
        sixiemeB.AjouterCreneau(JourSemaine.Lundi, SeanceBuilder.HuitNeuf, "MATHS", SeanceBuilder.Enseignant, null).IsSuccess.ShouldBeTrue();

        DetecteurConflits.Detecter(sixiemeB, [sixiemeA]).ShouldHaveSingleItem().Ressource.ShouldBe("Enseignant");
        sixiemeB.Publier([sixiemeA], Horloge.Au(2026, 9, 1)).Error.ShouldBe(EmploiDuTempsErrors.ConflitsAResoudre);
    }

    [Fact]
    public void Une_salle_reservee_deux_fois_est_un_conflit_quelle_que_soit_la_casse()
    {
        var sixiemeA = De(SeanceBuilder.SixiemeA);
        sixiemeA.AjouterCreneau(JourSemaine.Mardi, SeanceBuilder.HuitNeuf, "MATHS", Guid.CreateVersion7(), Salle12).IsSuccess.ShouldBeTrue();
        var sixiemeB = De(Guid.CreateVersion7());
        sixiemeB.AjouterCreneau(JourSemaine.Mardi, SeanceBuilder.HuitNeuf, "SVT", Guid.CreateVersion7(), Salle.Depuis("salle  12").Value).IsSuccess.ShouldBeTrue();

        DetecteurConflits.Detecter(sixiemeB, [sixiemeA]).ShouldHaveSingleItem().Ressource.ShouldStartWith("Salle");
    }

    [Fact]
    public void Publier_sans_conflit_leve_EmploiDuTempsPublie()
    {
        var sixiemeA = De(SeanceBuilder.SixiemeA);
        sixiemeA.AjouterCreneau(JourSemaine.Lundi, SeanceBuilder.HuitNeuf, "MATHS", SeanceBuilder.Enseignant, Salle12).IsSuccess.ShouldBeTrue();
        var sixiemeB = De(Guid.CreateVersion7());
        sixiemeB.AjouterCreneau(JourSemaine.Mardi, SeanceBuilder.HuitNeuf, "MATHS", SeanceBuilder.Enseignant, Salle12).IsSuccess.ShouldBeTrue();

        sixiemeB.Publier([sixiemeA], Horloge.Au(2026, 9, 1)).IsSuccess.ShouldBeTrue();

        sixiemeB.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<EmploiDuTempsPublie>();
    }

    [Fact]
    public void Un_emploi_du_temps_vide_ne_se_publie_pas()
    {
        De(SeanceBuilder.SixiemeA).Publier([], Horloge.Au(2026, 9, 1)).Error.ShouldBe(EmploiDuTempsErrors.Vide);
    }
}
