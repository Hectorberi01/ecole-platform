using BuildingBlocks.Domain;
using Finance.Domain.Facturation;
using Finance.Domain.Tarification;
using Finance.Tests.Domain.Builders;

namespace Finance.Tests.Domain.Facturation;

public sealed class ReductionApresCoupTests
{
    [Fact]
    public void La_reduction_part_de_la_derniere_echeance_ouverte_et_garde_le_deja_paye()
    {
        var echeancier = EcheancierBuilder.PourUnAine();
        var premiere = echeancier.Echeances.Single(e => e.Libelle == "Scolarité (1/3)");
        echeancier.Imputer(premiere.Id, Money.FromXof(50_000), Temps.Au(2026, 9, 20));

        echeancier.AccorderReduction(TypeFrais.Scolarite, Money.FromXof(60_000), "Bourse de la mairie", Temps.Au(2026, 10, 1)).IsSuccess.ShouldBeTrue();

        echeancier.Echeances.Where(e => e.Type == TypeFrais.Scolarite).Select(e => e.Montant.Amount).ShouldBe([50_000, 40_000, 0]);
        echeancier.Echeances.Last().Statut.ShouldBe(StatutEcheance.Payee);
        echeancier.TotalDu.Montant.ShouldBe(Money.FromXof(65_000));
        echeancier.DomainEvents.OfType<ReductionAccordee>().ShouldHaveSingleItem().Motif.ShouldBe("Bourse de la mairie");
    }

    [Fact]
    public void La_reduction_ne_depasse_pas_le_reste_du_ni_ne_vient_sans_motif()
    {
        var echeancier = EcheancierBuilder.PourUnAine();

        echeancier.AccorderReduction(TypeFrais.Scolarite, Money.FromXof(150_001), "Bourse", Temps.Au(2026, 10, 1)).Error.ShouldBe(FacturationErrors.ReductionInvalide);
        echeancier.AccorderReduction(TypeFrais.Scolarite, Money.FromXof(10_000), " ", Temps.Au(2026, 10, 1)).Error.ShouldBe(FacturationErrors.MotifObligatoire);
    }
}
