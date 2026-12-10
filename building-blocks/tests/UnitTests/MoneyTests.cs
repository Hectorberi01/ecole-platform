using BuildingBlocks.Domain;

namespace BuildingBlocks.UnitTests;

public sealed class MoneyTests
{
    [Fact]
    public void Additionne_deux_montants_de_meme_devise()
    {
        var total = Money.FromXof(25_000) + Money.FromXof(5_000);

        total.ShouldBe(new Money(30_000, "XOF"));
        total.ToString().ShouldBe("30000 XOF");
    }

    [Fact]
    public void Refuse_de_melanger_les_devises()
    {
        Should.Throw<DomainException>(() => Money.FromXof(100) + new Money(1, "EUR"));
    }

    [Fact]
    public void Refuse_une_devise_invalide()
    {
        Should.Throw<DomainException>(() => new Money(1, "FCFA"));
    }
}
