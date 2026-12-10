using Plateforme.Domain.EcolesClientes;
using Plateforme.Tests.Domain.Builders;

namespace Plateforme.Tests.Domain.EcolesClientes;

public sealed class EcoleClienteTests
{
    private static readonly Ville Calavi = Ville.Depuis("Abomey-Calavi", "bj").Value;

    private static EcoleCliente Prospect() =>
        EcoleCliente.Creer("Les  Étoiles", Calavi, "Hector Adjakpa", "Fondateur", "+229 01 97 00 00 01", Temps.Au(2026, 8, 1)).Value;

    private static EcoleCliente Provisionnee()
    {
        var ecole = Prospect();
        ecole.Activer(Temps.Au(2026, 8, 1));
        ecole.ClearDomainEvents();
        return ecole;
    }

    [Fact]
    public void Un_prospect_n_existe_pas_encore_dans_les_services()
    {
        var ecole = Prospect();

        ecole.Statut.ShouldBe(StatutEcoleCliente.Prospect);
        ecole.Nom.ShouldBe("Les Étoiles");
        ecole.Contacts.ShouldHaveSingleItem();
        ecole.DomainEvents.ShouldBeEmpty();
    }

    [Fact]
    public void L_essai_provisionne_l_ecole_avec_son_identifiant()
    {
        var ecole = Prospect();

        ecole.DemarrerEssai(30, Temps.Au(2026, 8, 1)).IsSuccess.ShouldBeTrue();

        ecole.Statut.ShouldBe(StatutEcoleCliente.EnEssai);
        ecole.FinEssai.ShouldBe(new DateOnly(2026, 8, 31));
        var evenement = ecole.DomainEvents.OfType<EcoleProvisionnee>().ShouldHaveSingleItem();
        evenement.EcoleId.ShouldBe(ecole.Id);
        evenement.Pays.ShouldBe("BJ");
        ecole.EssaiExpire(new DateOnly(2026, 9, 1)).ShouldBeTrue();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(61)]
    public void La_duree_d_essai_est_bornee(int jours)
    {
        Prospect().DemarrerEssai(jours, Temps.Au(2026, 8, 1)).Error.ShouldBe(EcolesClientesErrors.DureeEssaiInvalide);
    }

    [Fact]
    public void Activer_apres_l_essai_ne_provisionne_pas_une_seconde_fois()
    {
        var ecole = Prospect();
        ecole.DemarrerEssai(30, Temps.Au(2026, 8, 1));

        ecole.Activer(Temps.Au(2026, 8, 20)).IsSuccess.ShouldBeTrue();

        ecole.Statut.ShouldBe(StatutEcoleCliente.Active);
        ecole.FinEssai.ShouldBeNull();
        ecole.DomainEvents.OfType<EcoleProvisionnee>().ShouldHaveSingleItem();
        ecole.DemarrerEssai(30, Temps.Au(2026, 8, 21)).IsFailure.ShouldBeTrue();
    }

    [Fact]
    public void Activer_un_prospect_le_provisionne()
    {
        var ecole = Prospect();

        ecole.Activer(Temps.Au(2026, 8, 1)).IsSuccess.ShouldBeTrue();

        ecole.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<EcoleProvisionnee>();
    }

    [Fact]
    public void Un_essai_termine_sans_abonnement_se_suspend()
    {
        var ecole = Prospect();
        ecole.DemarrerEssai(30, Temps.Au(2026, 8, 1));

        ecole.Suspendre("Essai terminé", Temps.Au(2026, 9, 1)).IsSuccess.ShouldBeTrue();
        ecole.Reactiver(Temps.Au(2026, 9, 2)).IsSuccess.ShouldBeTrue();
        ecole.Statut.ShouldBe(StatutEcoleCliente.Active);
    }

    [Fact]
    public void Une_ville_hors_UEMOA_est_refusee()
    {
        Ville.Depuis("Accra", "GH").Error.ShouldBe(EcolesClientesErrors.PaysHorsUemoa);
    }

    [Fact]
    public void Creer_sans_contact_joignable_echoue()
    {
        EcoleCliente.Creer("Les Étoiles", Calavi, "Hector", "Fondateur", "123", Temps.Au(2026, 8, 1)).Error.ShouldBe(EcolesClientesErrors.ContactInvalide);
    }

    [Fact]
    public void Le_dernier_contact_ne_se_retire_pas()
    {
        var ecole = Provisionnee();

        ecole.RetirerContact(ecole.Contacts.Single().Id).Error.ShouldBe(EcolesClientesErrors.DernierContact);
    }

    [Fact]
    public void Retirer_un_contact_quand_il_en_reste_un_autre_reussit()
    {
        var ecole = Provisionnee();
        var comptable = ecole.AjouterContact("Awa Sossou", "Comptable", "0196000002").Value;

        ecole.RetirerContact(comptable).IsSuccess.ShouldBeTrue();

        ecole.Contacts.Count.ShouldBe(1);
    }

    [Fact]
    public void Suspendre_puis_reactiver_leve_les_deux_evenements()
    {
        var ecole = Provisionnee();

        ecole.Suspendre("Facture impayée", Temps.Au(2026, 11, 1)).IsSuccess.ShouldBeTrue();
        ecole.Reactiver(Temps.Au(2026, 11, 3)).IsSuccess.ShouldBeTrue();

        ecole.DomainEvents.Select(e => e.GetType()).ShouldBe([typeof(EcoleSuspendue), typeof(EcoleReactivee)]);
    }

    [Fact]
    public void Suspendre_sans_motif_echoue()
    {
        Provisionnee().Suspendre("", Temps.Au(2026, 11, 1)).Error.ShouldBe(EcolesClientesErrors.MotifObligatoire);
    }

    [Fact]
    public void Une_ecole_resiliee_ne_se_reactive_pas()
    {
        var ecole = Provisionnee();
        ecole.Resilier("Fin de contrat", Temps.Au(2027, 8, 1)).IsSuccess.ShouldBeTrue();

        ecole.Reactiver(Temps.Au(2027, 8, 2)).Error
            .ShouldBe(EcolesClientesErrors.TransitionInterdite(StatutEcoleCliente.Resiliee, StatutEcoleCliente.Active));
        ecole.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<EcoleResiliee>();
    }
}
