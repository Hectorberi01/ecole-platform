using Identite.Domain.Comptes;
using Identite.Tests.Domain.Builders;

namespace Identite.Tests.Domain.Comptes;

public sealed class UtilisateurTests
{
    [Theory]
    [InlineData("01 97 00 00 01", "+2290197000001")]
    [InlineData("97000001", "+2290197000001")]
    [InlineData("+33 6 12 34 56 78", "+33612345678")]
    public void Un_numero_est_normalise_au_format_international(string saisie, string attendu)
    {
        Telephone.Depuis(saisie).Value.Numero.ShouldBe(attendu);
    }

    [Theory]
    [InlineData("")]
    [InlineData("12345")]
    public void Un_numero_invalide_est_refuse(string saisie)
    {
        Telephone.Depuis(saisie).Error.ShouldBe(ComptesErrors.TelephoneInvalide);
    }

    [Theory]
    [InlineData("Awa@LesEtoiles.bj ", "awa@lesetoiles.bj")]
    [InlineData("a.b@c.d.bj", "a.b@c.d.bj")]
    public void Une_adresse_email_est_mise_en_minuscules(string saisie, string attendu)
    {
        Email.Depuis(saisie).Value.Valeur.ShouldBe(attendu);
    }

    [Theory]
    [InlineData("awa")]
    [InlineData("awa@bj")]
    [InlineData("@lesetoiles.bj")]
    [InlineData("awa@@lesetoiles.bj")]
    [InlineData("awa sossou@lesetoiles.bj")]
    public void Une_adresse_email_mal_formee_est_refusee(string saisie)
    {
        Email.Depuis(saisie).Error.ShouldBe(ComptesErrors.EmailInvalide);
    }

    [Fact]
    public void Un_mot_de_passe_trop_court_pour_etre_un_hachage_est_refuse()
    {
        MotDePasseHache.Depuis("motdepasse").Error.ShouldBe(ComptesErrors.MotDePasseHacheInvalide);
    }

    [Fact]
    public void Creer_un_parent_le_connecte_par_OTP_et_leve_UtilisateurCree()
    {
        var parent = Utilisateur.CreerAvecTelephone(NomAffiche.Depuis("Koffi").Value, Telephone.Depuis("0197000001").Value, Temps.Au(2026, 9, 1));

        parent.ModeConnexion.ShouldBe(ModeConnexion.TelephoneOtp);
        parent.MotDePasse.ShouldBeNull();
        parent.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<UtilisateurCree>().ModeConnexion.ShouldBe(ModeConnexion.TelephoneOtp);
    }

    [Fact]
    public void Changer_le_mot_de_passe_d_un_compte_OTP_echoue()
    {
        UtilisateurBuilder.Parent().ChangerMotDePasse(UtilisateurBuilder.Hache).Error.ShouldBe(ComptesErrors.PasDeMotDePasse);
    }

    [Fact]
    public void Changer_le_mot_de_passe_du_personnel_reussit()
    {
        var personnel = UtilisateurBuilder.Personnel();
        var nouveau = MotDePasseHache.Depuis(new string('b', 60)).Value;

        personnel.ChangerMotDePasse(nouveau).IsSuccess.ShouldBeTrue();

        personnel.MotDePasse.ShouldBe(nouveau);
    }

    [Fact]
    public void Bloquer_puis_debloquer_un_utilisateur_leve_les_deux_evenements()
    {
        var utilisateur = UtilisateurBuilder.Parent();

        utilisateur.Bloquer("Usurpation signalée", Temps.Au(2026, 9, 2)).IsSuccess.ShouldBeTrue();
        utilisateur.Debloquer(Temps.Au(2026, 9, 3)).IsSuccess.ShouldBeTrue();

        utilisateur.Statut.ShouldBe(StatutUtilisateur.Actif);
        utilisateur.DomainEvents.Select(e => e.GetType()).ShouldBe([typeof(UtilisateurBloque), typeof(UtilisateurDebloque)]);
    }

    [Fact]
    public void Bloquer_sans_motif_echoue()
    {
        UtilisateurBuilder.Parent().Bloquer("", Temps.Au(2026, 9, 2)).Error.ShouldBe(ComptesErrors.MotifObligatoire);
    }

    [Fact]
    public void Debloquer_un_utilisateur_actif_echoue()
    {
        UtilisateurBuilder.Parent().Debloquer(Temps.Au(2026, 9, 2)).Error
            .ShouldBe(ComptesErrors.TransitionInterdite(StatutUtilisateur.Actif, StatutUtilisateur.Actif));
    }
}
