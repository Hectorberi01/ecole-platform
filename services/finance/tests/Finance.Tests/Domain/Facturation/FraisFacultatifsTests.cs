using BuildingBlocks.Domain;
using Finance.Domain.Facturation;
using Finance.Domain.Tarification;
using Finance.Tests.Domain.Builders;

namespace Finance.Tests.Domain.Facturation;

public sealed class FraisFacultatifsTests
{
    private static readonly TypeFrais[] Facultatifs = [TypeFrais.Cantine];

    private static IReadOnlyList<FraisNet> Cantine() =>
        CalculateurReductions.Calculer(GrilleBuilder.Sixieme(), GrilleBuilder.Aine with { FraisFacultatifsChoisis = [TypeFrais.Cantine] })
            .Where(f => f.Type == TypeFrais.Cantine)
            .ToList();

    [Fact]
    public void La_cantine_choisie_en_cours_d_annee_est_facturee_sans_echeance_passee()
    {
        var echeancier = EcheancierBuilder.PourUnAine();

        echeancier.ChangerFraisFacultatifs(Facultatifs, Cantine(), GrilleBuilder.DatesTranches, Temps.Au(2026, 11, 2)).IsSuccess.ShouldBeTrue();

        var cantine = echeancier.Echeances.Where(e => e.Type == TypeFrais.Cantine).ToList();
        cantine.Select(e => e.Montant.Amount).ShouldBe([15_000, 15_000, 15_000]);
        cantine[0].DateLimite.ShouldBe(new DateOnly(2026, 11, 2));
        echeancier.DomainEvents.OfType<FraisAjoutes>().ShouldHaveSingleItem().Montant.ShouldBe(Money.FromXof(45_000));

        // Rien de nouveau si elle est déjà facturée.
        echeancier.ChangerFraisFacultatifs(Facultatifs, Cantine(), GrilleBuilder.DatesTranches, Temps.Au(2026, 11, 3)).IsSuccess.ShouldBeTrue();
        echeancier.Echeances.Count(e => e.Type == TypeFrais.Cantine).ShouldBe(3);
    }

    [Fact]
    public void La_cantine_retiree_annule_le_reste_et_garde_le_deja_paye()
    {
        var echeancier = EcheancierBuilder.PourUnAine();
        echeancier.ChangerFraisFacultatifs(Facultatifs, Cantine(), GrilleBuilder.DatesTranches, Temps.Au(2026, 9, 1));
        var premiere = echeancier.Echeances.First(e => e.Type == TypeFrais.Cantine);
        echeancier.Imputer(premiere.Id, Money.FromXof(15_000), Temps.Au(2026, 9, 20));

        echeancier.ChangerFraisFacultatifs(Facultatifs, [], GrilleBuilder.DatesTranches, Temps.Au(2026, 10, 1)).IsSuccess.ShouldBeTrue();

        echeancier.Echeances.Where(e => e.Type == TypeFrais.Cantine).Select(e => e.Statut).ShouldBe([StatutEcheance.Payee, StatutEcheance.Annulee, StatutEcheance.Annulee]);
        echeancier.DomainEvents.OfType<EcheancesAnnulees>().ShouldHaveSingleItem().MontantAnnule.ShouldBe(Money.FromXof(30_000));
    }

    [Fact]
    public void Un_frais_obligatoire_ne_se_choisit_pas()
    {
        var echeancier = EcheancierBuilder.PourUnAine();
        var scolarite = CalculateurReductions.Calculer(GrilleBuilder.Sixieme(), GrilleBuilder.Aine).Where(f => f.Type == TypeFrais.Scolarite).ToList();

        echeancier.ChangerFraisFacultatifs(Facultatifs, scolarite, GrilleBuilder.DatesTranches, Temps.Au(2026, 10, 1)).Error.ShouldBe(FacturationErrors.FraisFacultatifInvalide);
    }
}
