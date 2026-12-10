using BuildingBlocks.Domain;
using Finance.Domain.GrandLivre;
using Finance.Tests.Domain.Builders;

namespace Finance.Tests.Domain.GrandLivre;

public sealed class EcritureComptableTests
{
    private static MouvementComptable Mouvement(string compte, SensEcriture sens, long montant) =>
        new(CompteComptable.Depuis(compte).Value, sens, Money.FromXof(montant));

    private static EcritureComptable Encaissement() =>
        EcritureComptable.Enregistrer(
            Ecoles.LesEtoiles, new DateOnly(2026, 9, 2), "Frais d'inscription", "REC-C1-2026-000154",
            [Mouvement("571", SensEcriture.Debit, 25_000), Mouvement("706", SensEcriture.Credit, 25_000)], Temps.Au(2026, 9, 2)).Value;

    [Fact]
    public void Une_ecriture_equilibree_leve_EcritureEnregistree()
    {
        Encaissement().DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<EcritureEnregistree>().Montant.ShouldBe(Money.FromXof(25_000));
    }

    [Fact]
    public void Une_ecriture_desequilibree_est_refusee()
    {
        EcritureComptable.Enregistrer(
            Ecoles.LesEtoiles, new DateOnly(2026, 9, 2), "Erreur", "X",
            [Mouvement("571", SensEcriture.Debit, 25_000), Mouvement("706", SensEcriture.Credit, 20_000)], Temps.Au(2026, 9, 2)).Error
            .ShouldBe(GrandLivreErrors.Desequilibree);
    }

    [Fact]
    public void Une_ecriture_sans_credit_est_refusee()
    {
        EcritureComptable.Enregistrer(
            Ecoles.LesEtoiles, new DateOnly(2026, 9, 2), "Erreur", "X", [Mouvement("571", SensEcriture.Debit, 25_000)], Temps.Au(2026, 9, 2)).Error
            .ShouldBe(GrandLivreErrors.LignesInsuffisantes);
    }

    [Fact]
    public void La_contre_passation_inverse_les_sens()
    {
        var contrePassation = Encaissement().ContrePasser(new DateOnly(2026, 9, 3), Temps.Au(2026, 9, 3)).Value;

        contrePassation.Lignes.Single(l => l.Compte.Numero == "571").Sens.ShouldBe(SensEcriture.Credit);
        contrePassation.Reference.ShouldBe("REC-C1-2026-000154");
    }

    [Theory]
    [InlineData("0571")]
    [InlineData("5")]
    [InlineData("57A")]
    public void Un_compte_hors_plan_SYSCOHADA_est_refuse(string numero)
    {
        CompteComptable.Depuis(numero).Error.ShouldBe(GrandLivreErrors.CompteInvalide);
    }
}
