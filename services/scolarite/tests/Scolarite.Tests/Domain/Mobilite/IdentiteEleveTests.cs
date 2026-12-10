using Scolarite.Domain.Eleves;
using Scolarite.Domain.Mobilite;
using Scolarite.Tests.Domain.Builders;

namespace Scolarite.Tests.Domain.Mobilite;

public sealed class IdentiteEleveTests
{
    private static IdentiteEleve NouvelleIdentite() => IdentiteEleve.Creer(IdentifiantElevePlateforme.Generer(), null, Temps.Au(2026, 9, 1));

    [Fact]
    public void L_identifiant_genere_a_la_forme_EL_XXXX_XXXX()
    {
        var identifiant = IdentifiantElevePlateforme.Generer();

        identifiant.Valeur.ShouldMatch("^EL-[0-9A-HJKMNP-TV-Z]{4}-[0-9A-HJKMNP-TV-Z]{4}$");
        IdentifiantElevePlateforme.Depuis(identifiant.Valeur.ToLowerInvariant()).Value.ShouldBe(identifiant);
    }

    [Theory]
    [InlineData("EL-ABCD")]
    [InlineData("EL-ABCD-EFGI")]
    [InlineData("XX-ABCD-EFGH")]
    public void Un_identifiant_mal_forme_est_refuse(string valeur)
    {
        IdentifiantElevePlateforme.Depuis(valeur).Error.ShouldBe(IdentiteEleveErrors.IdentifiantInvalide);
    }

    [Fact]
    public void La_premiere_arrivee_fait_de_l_ecole_l_ecole_actuelle()
    {
        var identite = NouvelleIdentite();
        var eleve = EleveId.Nouveau();

        identite.EnregistrerArrivee(Ecoles.LesEtoiles, eleve, new DateOnly(2026, 9, 1)).IsSuccess.ShouldBeTrue();

        identite.EcoleActuelle!.Ecole.ShouldBe(Ecoles.LesEtoiles);
        identite.EcoleActuelle.Eleve.ShouldBe(eleve);
    }

    [Fact]
    public void Arriver_dans_une_ecole_sans_avoir_quitte_la_precedente_echoue()
    {
        var identite = NouvelleIdentite();
        identite.EnregistrerArrivee(Ecoles.LesEtoiles, EleveId.Nouveau(), new DateOnly(2026, 9, 1)).IsSuccess.ShouldBeTrue();

        identite.EnregistrerArrivee(Ecoles.Autre, EleveId.Nouveau(), new DateOnly(2027, 1, 5)).Error.ShouldBe(IdentiteEleveErrors.DejaScolarise);
    }

    [Fact]
    public void Revenir_dans_l_ecole_d_origine_garde_la_meme_identite_et_l_historique()
    {
        var identite = NouvelleIdentite();
        identite.EnregistrerArrivee(Ecoles.LesEtoiles, EleveId.Nouveau(), new DateOnly(2026, 9, 1)).IsSuccess.ShouldBeTrue();
        identite.EnregistrerDepart(Ecoles.LesEtoiles, new DateOnly(2027, 1, 4)).IsSuccess.ShouldBeTrue();
        identite.EnregistrerArrivee(Ecoles.Autre, EleveId.Nouveau(), new DateOnly(2027, 1, 5)).IsSuccess.ShouldBeTrue();
        identite.EnregistrerDepart(Ecoles.Autre, new DateOnly(2027, 7, 9)).IsSuccess.ShouldBeTrue();

        identite.EnregistrerArrivee(Ecoles.LesEtoiles, EleveId.Nouveau(), new DateOnly(2027, 9, 13)).IsSuccess.ShouldBeTrue();

        identite.Ecoles.Count.ShouldBe(3);
        identite.EcoleActuelle!.Ecole.ShouldBe(Ecoles.LesEtoiles);
    }

    [Fact]
    public void Enregistrer_le_depart_d_une_ecole_qui_n_est_pas_l_ecole_actuelle_echoue()
    {
        var identite = NouvelleIdentite();
        identite.EnregistrerArrivee(Ecoles.LesEtoiles, EleveId.Nouveau(), new DateOnly(2026, 9, 1)).IsSuccess.ShouldBeTrue();

        identite.EnregistrerDepart(Ecoles.Autre, new DateOnly(2027, 1, 4)).Error.ShouldBe(IdentiteEleveErrors.EcoleNonEnCours);
    }

    [Fact]
    public void Un_depart_avant_l_arrivee_est_refuse()
    {
        var identite = NouvelleIdentite();
        identite.EnregistrerArrivee(Ecoles.LesEtoiles, EleveId.Nouveau(), new DateOnly(2026, 9, 1)).IsSuccess.ShouldBeTrue();

        identite.EnregistrerDepart(Ecoles.LesEtoiles, new DateOnly(2026, 8, 1)).Error.ShouldBe(IdentiteEleveErrors.DateIncoherente);
    }
}
