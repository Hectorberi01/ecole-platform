using Scolarite.Domain.Referentiel;

namespace Scolarite.Tests.Domain.Referentiel;

public sealed class NiveauTests
{
    [Theory]
    [InlineData(Niveau.Maternelle2, Cycle.Maternel)]
    [InlineData(Niveau.CI, Cycle.Primaire)]
    [InlineData(Niveau.CM2, Cycle.Primaire)]
    [InlineData(Niveau.Sixieme, Cycle.PremierCycle)]
    [InlineData(Niveau.Troisieme, Cycle.PremierCycle)]
    [InlineData(Niveau.Seconde, Cycle.SecondCycle)]
    [InlineData(Niveau.Terminale, Cycle.SecondCycle)]
    public void Chaque_niveau_appartient_a_un_cycle(Niveau niveau, Cycle attendu)
    {
        niveau.Cycle().ShouldBe(attendu);
    }

    [Fact]
    public void Seul_le_second_cycle_exige_une_serie()
    {
        Enum.GetValues<Niveau>().Where(n => n.ExigeUneSerie()).ShouldBe([Niveau.Seconde, Niveau.Premiere, Niveau.Terminale]);
    }
}
