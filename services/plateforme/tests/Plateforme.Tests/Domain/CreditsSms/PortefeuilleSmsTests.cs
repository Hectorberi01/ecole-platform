using BuildingBlocks.Domain;
using Plateforme.Domain.CreditsSms;
using Plateforme.Tests.Domain.Builders;

namespace Plateforme.Tests.Domain.CreditsSms;

public sealed class PortefeuilleSmsTests
{
    private static PortefeuilleSms AvecCredits(int credits)
    {
        var portefeuille = PortefeuilleSms.Ouvrir(Ecoles.LesEtoiles, SeuilAlerte.Depuis(100).Value);
        portefeuille.Acheter(credits, Money.FromXof(credits * 20), Temps.Au(2026, 9, 1)).IsSuccess.ShouldBeTrue();
        portefeuille.ClearDomainEvents();
        return portefeuille;
    }

    [Fact]
    public void Acheter_un_pack_credite_le_solde_et_leve_CreditsSmsAchetes()
    {
        var portefeuille = PortefeuilleSms.Ouvrir(Ecoles.LesEtoiles, SeuilAlerte.ParDefaut);

        portefeuille.Acheter(1_000, Money.FromXof(20_000), Temps.Au(2026, 9, 1)).IsSuccess.ShouldBeTrue();

        portefeuille.Solde.Valeur.ShouldBe(1_000);
        portefeuille.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<CreditsSmsAchetes>().Solde.ShouldBe(1_000);
    }

    [Fact]
    public void Acheter_zero_credit_echoue()
    {
        PortefeuilleSms.Ouvrir(Ecoles.LesEtoiles, SeuilAlerte.ParDefaut).Acheter(0, Money.FromXof(0), Temps.Au(2026, 9, 1)).Error
            .ShouldBe(CreditsSmsErrors.QuantiteInvalide);
    }

    [Fact]
    public void Debiter_plus_que_le_solde_echoue()
    {
        AvecCredits(2).Debiter(3, Guid.CreateVersion7(), Temps.Au(2026, 9, 2)).Error.ShouldBe(CreditsSmsErrors.SoldeInsuffisant);
    }

    [Fact]
    public void Un_meme_envoi_n_est_debite_qu_une_fois()
    {
        var portefeuille = AvecCredits(500);
        var notification = Guid.CreateVersion7();

        portefeuille.Debiter(2, notification, Temps.Au(2026, 9, 2)).IsSuccess.ShouldBeTrue();
        portefeuille.Debiter(2, notification, Temps.Au(2026, 9, 2)).IsSuccess.ShouldBeTrue();

        portefeuille.Solde.Valeur.ShouldBe(498);
    }

    [Fact]
    public void Passer_sous_le_seuil_leve_l_alerte_une_seule_fois()
    {
        var portefeuille = AvecCredits(102);

        portefeuille.Debiter(2, Guid.CreateVersion7(), Temps.Au(2026, 9, 2)).IsSuccess.ShouldBeTrue();
        portefeuille.Debiter(1, Guid.CreateVersion7(), Temps.Au(2026, 9, 2)).IsSuccess.ShouldBeTrue();

        portefeuille.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<SeuilCreditsSmsAtteint>().Solde.ShouldBe(100);
    }
}
