using BuildingBlocks.Domain;
using Finance.Domain.Caisse;
using Finance.Tests.Domain.Builders;

namespace Finance.Tests.Domain.Caisse;

public sealed class SessionDeCaisseTests
{
    private static readonly Guid Caissier = Guid.CreateVersion7();

    private static SessionDeCaisse Ouverte(long fond = 10_000)
    {
        var session = SessionDeCaisse.Ouvrir(Ecoles.LesEtoiles, PosteCaisse.Depuis("C1").Value, Caissier, Money.FromXof(fond), false, Temps.Au(2026, 9, 2)).Value;
        session.ClearDomainEvents();
        return session;
    }

    [Fact]
    public void Ouvrir_une_session_leve_CaisseOuverte()
    {
        var session = SessionDeCaisse.Ouvrir(Ecoles.LesEtoiles, PosteCaisse.Depuis("C1").Value, Caissier, Money.FromXof(10_000), false, Temps.Au(2026, 9, 2)).Value;

        session.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<CaisseOuverte>().Poste.ShouldBe("C1");
    }

    [Fact]
    public void Ouvrir_un_poste_deja_ouvert_echoue()
    {
        SessionDeCaisse.Ouvrir(Ecoles.LesEtoiles, PosteCaisse.Depuis("C1").Value, Caissier, Money.FromXof(0), true, Temps.Au(2026, 9, 2)).Error
            .ShouldBe(CaisseErrors.PosteDejaOuvert);
    }

    [Fact]
    public void Le_code_MM_est_reserve_au_mobile_money()
    {
        PosteCaisse.Depuis("mm").Error.ShouldBe(CaisseErrors.PosteInvalide);
    }

    [Fact]
    public void La_cloture_calcule_un_ecart_nul_quand_le_compte_est_juste()
    {
        var session = Ouverte();
        session.EnregistrerEncaissement(Guid.CreateVersion7(), Money.FromXof(25_000), "REC-C1-2026-000001").IsSuccess.ShouldBeTrue();
        session.EnregistrerEncaissement(Guid.CreateVersion7(), Money.FromXof(50_000), "REC-C1-2026-000002").IsSuccess.ShouldBeTrue();

        session.Cloturer(Money.FromXof(85_000), Temps.Au(2026, 9, 2)).IsSuccess.ShouldBeTrue();

        session.Ecart!.EstNul.ShouldBeTrue();
        session.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<CaisseCloturee>().Attendu.ShouldBe(Money.FromXof(85_000));
    }

    [Fact]
    public void La_cloture_signale_un_manquant()
    {
        var session = Ouverte();
        session.EnregistrerEncaissement(Guid.CreateVersion7(), Money.FromXof(25_000), "REC-C1-2026-000001").IsSuccess.ShouldBeTrue();

        session.Cloturer(Money.FromXof(30_000), Temps.Au(2026, 9, 2)).IsSuccess.ShouldBeTrue();

        session.Ecart!.EstUnManquant.ShouldBeTrue();
        session.Ecart.Montant.ShouldBe(Money.FromXof(-5_000));
    }

    [Fact]
    public void Un_encaissement_annule_sort_de_l_attendu()
    {
        var session = Ouverte(0);
        var paiement = Guid.CreateVersion7();
        session.EnregistrerEncaissement(paiement, Money.FromXof(25_000), "REC-C1-2026-000001").IsSuccess.ShouldBeTrue();

        session.AnnulerEncaissement(paiement).IsSuccess.ShouldBeTrue();

        session.Attendu.ShouldBe(Money.FromXof(0));
        session.Encaissements.ShouldHaveSingleItem().EstAnnule.ShouldBeTrue();
    }

    [Fact]
    public void Un_meme_paiement_n_est_encaisse_qu_une_fois()
    {
        var session = Ouverte();
        var paiement = Guid.CreateVersion7();
        session.EnregistrerEncaissement(paiement, Money.FromXof(25_000), "REC-C1-2026-000001").IsSuccess.ShouldBeTrue();

        session.EnregistrerEncaissement(paiement, Money.FromXof(25_000), "REC-C1-2026-000001").Error.ShouldBe(CaisseErrors.EncaissementInvalide);
    }

    [Fact]
    public void Une_session_cloturee_n_encaisse_plus()
    {
        var session = Ouverte();
        session.Cloturer(Money.FromXof(10_000), Temps.Au(2026, 9, 2)).IsSuccess.ShouldBeTrue();

        session.EnregistrerEncaissement(Guid.CreateVersion7(), Money.FromXof(1_000), "REC-C1-2026-000003").Error.ShouldBe(CaisseErrors.SessionCloturee);
        session.Cloturer(Money.FromXof(10_000), Temps.Au(2026, 9, 2)).Error.ShouldBe(CaisseErrors.SessionCloturee);
    }
}
