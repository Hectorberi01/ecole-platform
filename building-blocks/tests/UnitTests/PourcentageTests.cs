using BuildingBlocks.Domain;

namespace BuildingBlocks.UnitTests;

public sealed class PourcentageTests
{
    [Theory]
    [InlineData(-1)]
    [InlineData(100.01)]
    [InlineData(12.345)]
    public void Un_pourcentage_hors_de_0_a_100_ou_trop_precis_est_refuse(decimal valeur)
    {
        Pourcentage.Depuis(valeur).Error.ShouldBe(Pourcentage.HorsLimites);
    }

    [Fact]
    public void Appliquer_un_pourcentage_arrondit_au_franc_inferieur()
    {
        Pourcentage.Depuis(12.5m).Value.Appliquer(Money.FromXof(25_005)).ShouldBe(Money.FromXof(3_125));
    }

    [Fact]
    public void Deux_pourcentages_de_meme_valeur_sont_egaux()
    {
        Pourcentage.Depuis(10m).Value.ShouldBe(Pourcentage.Depuis(10.00m).Value);
    }
}
