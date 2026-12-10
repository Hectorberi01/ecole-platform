using Identite.Domain.Tenants;
using Identite.Tests.Domain.Builders;

namespace Identite.Tests.Domain.Tenants;

public sealed class EcoleTests
{
    private static Ecole NouvelleEcole()
    {
        var ecole = Ecole.Creer(Ecoles.LesEtoiles, NomEcole.Depuis("Complexe scolaire Les Étoiles").Value, null, ParametresEcole.ParDefaut, Temps.Au(2026, 8, 1));
        ecole.ClearDomainEvents();
        return ecole;
    }

    [Fact]
    public void Creer_une_ecole_dans_un_groupe_leve_EcoleCreee()
    {
        var groupe = GroupeScolaire.Creer(NomEcole.Depuis("Groupe Les Étoiles").Value, Temps.Au(2026, 8, 1));

        var ecole = Ecole.Creer(Ecoles.LesEtoiles, NomEcole.Depuis("Les Étoiles  Calavi").Value, groupe.Id, ParametresEcole.ParDefaut, Temps.Au(2026, 8, 1));

        ecole.EstActive.ShouldBeTrue();
        ecole.Nom.Valeur.ShouldBe("Les Étoiles Calavi");
        var evenement = ecole.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<EcoleCreee>();
        evenement.GroupeScolaireId.ShouldBe(groupe.Id);
        evenement.TypePeriode.ShouldBe(TypePeriode.Trimestre);
    }

    [Theory]
    [InlineData("")]
    [InlineData("AB")]
    public void Un_nom_d_ecole_trop_court_est_refuse(string nom)
    {
        NomEcole.Depuis(nom).Error.ShouldBe(TenantsErrors.NomInvalide);
    }

    [Fact]
    public void Les_parametres_par_defaut_sont_trimestres_note_sur_20_en_XOF()
    {
        ParametresEcole.ParDefaut.TypePeriode.ShouldBe(TypePeriode.Trimestre);
        ParametresEcole.ParDefaut.Bareme.ShouldBe(20);
        ParametresEcole.ParDefaut.Devise.ShouldBe("XOF");
    }

    [Theory]
    [InlineData(15)]
    [InlineData(0)]
    public void Un_bareme_autre_que_10_20_ou_100_est_refuse(int bareme)
    {
        ParametresEcole.Creer(TypePeriode.Trimestre, bareme, "XOF").Error.ShouldBe(TenantsErrors.BaremeInvalide);
    }

    [Theory]
    [InlineData("FCFA")]
    [InlineData("X1F")]
    public void Une_devise_qui_n_est_pas_un_code_ISO_est_refusee(string devise)
    {
        ParametresEcole.Creer(TypePeriode.Trimestre, 20, devise).Error.ShouldBe(TenantsErrors.DeviseInvalide);
    }

    [Fact]
    public void Un_logo_dont_la_cle_remonte_l_arborescence_est_refuse()
    {
        ParametresEcole.Creer(TypePeriode.Trimestre, 20, "XOF", "../logo.png").Error.ShouldBe(TenantsErrors.LogoInvalide);
    }

    [Fact]
    public void Modifier_les_parametres_leve_ParametresEcoleModifies()
    {
        var ecole = NouvelleEcole();
        var semestres = ParametresEcole.Creer(TypePeriode.Semestre, 20, "xof", "ecoles/logo.png").Value;

        ecole.ModifierParametres(semestres, Temps.Au(2026, 8, 2)).IsSuccess.ShouldBeTrue();

        ecole.Parametres.Devise.ShouldBe("XOF");
        ecole.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<ParametresEcoleModifies>().TypePeriode.ShouldBe(TypePeriode.Semestre);
    }

    [Fact]
    public void Modifier_avec_les_memes_parametres_ne_leve_rien()
    {
        var ecole = NouvelleEcole();

        ecole.ModifierParametres(ParametresEcole.ParDefaut, Temps.Au(2026, 8, 2)).IsSuccess.ShouldBeTrue();

        ecole.DomainEvents.ShouldBeEmpty();
    }

    [Fact]
    public void Modifier_les_parametres_d_une_ecole_suspendue_echoue()
    {
        var ecole = NouvelleEcole();
        ecole.Suspendre("Abonnement impayé", Temps.Au(2026, 10, 1)).IsSuccess.ShouldBeTrue();

        ecole.ModifierParametres(ParametresEcole.Creer(TypePeriode.Semestre, 20, "XOF").Value, Temps.Au(2026, 10, 2)).Error
            .ShouldBe(TenantsErrors.EcoleSuspendue);
    }

    [Fact]
    public void Suspendre_puis_reactiver_une_ecole_leve_les_deux_evenements()
    {
        var ecole = NouvelleEcole();

        ecole.Suspendre("Abonnement impayé", Temps.Au(2026, 10, 1)).IsSuccess.ShouldBeTrue();
        ecole.MotifSuspension.ShouldBe("Abonnement impayé");
        ecole.Reactiver(Temps.Au(2026, 10, 5)).IsSuccess.ShouldBeTrue();

        ecole.EstActive.ShouldBeTrue();
        ecole.DomainEvents.Select(e => e.GetType()).ShouldBe([typeof(EcoleSuspendue), typeof(EcoleReactivee)]);
    }

    [Fact]
    public void Suspendre_sans_motif_echoue()
    {
        NouvelleEcole().Suspendre(" ", Temps.Au(2026, 10, 1)).Error.ShouldBe(TenantsErrors.MotifObligatoire);
    }

    [Fact]
    public void Reactiver_une_ecole_active_echoue()
    {
        NouvelleEcole().Reactiver(Temps.Au(2026, 10, 1)).Error.ShouldBe(TenantsErrors.TransitionInterdite(StatutEcole.Active, StatutEcole.Active));
    }
}
