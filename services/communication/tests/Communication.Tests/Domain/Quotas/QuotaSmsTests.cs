using Communication.Domain.Quotas;
using Communication.Tests.Domain.Builders;

namespace Communication.Tests.Domain.Quotas;

public sealed class QuotaSmsTests
{
    [Fact]
    public void Consommer_decompte_les_segments()
    {
        var quota = QuotaSms.Ouvrir(Ecoles.LesEtoiles);
        quota.Crediter(10).IsSuccess.ShouldBeTrue();

        quota.Consommer(3, Temps.Au(2026, 10, 5)).IsSuccess.ShouldBeTrue();

        quota.Solde.Valeur.ShouldBe(7);
        quota.DomainEvents.ShouldBeEmpty();
    }

    [Fact]
    public void Arriver_a_zero_leve_QuotaSmsEpuise()
    {
        var quota = QuotaSms.Ouvrir(Ecoles.LesEtoiles);
        quota.Crediter(2).IsSuccess.ShouldBeTrue();

        quota.Consommer(2, Temps.Au(2026, 10, 5)).IsSuccess.ShouldBeTrue();

        quota.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<QuotaSmsEpuise>();
    }

    [Fact]
    public void Consommer_plus_que_le_solde_echoue()
    {
        var quota = QuotaSms.Ouvrir(Ecoles.LesEtoiles);
        quota.Crediter(1).IsSuccess.ShouldBeTrue();

        quota.Consommer(2, Temps.Au(2026, 10, 5)).Error.ShouldBe(QuotasErrors.QuotaEpuise);

        quota.Solde.Valeur.ShouldBe(1);
    }

    [Fact]
    public void Le_quota_inclus_est_consomme_avant_les_achats_et_l_imputation_est_rendue_en_cas_d_echec()
    {
        var quota = QuotaSms.Ouvrir(Ecoles.LesEtoiles);
        quota.DefinirInclus(3, new DateOnly(2026, 10, 1)).IsSuccess.ShouldBeTrue();
        quota.Crediter(10).IsSuccess.ShouldBeTrue();

        var imputation = quota.Consommer(5, Temps.Au(2026, 10, 5)).Value;

        imputation.ShouldBe(new ImputationSms(3, 2));
        (quota.InclusRestant, quota.Achetes).ShouldBe((0, 8));
        quota.Restituer(imputation);
        (quota.InclusRestant, quota.Achetes).ShouldBe((3, 10));
    }

    [Fact]
    public void Le_quota_inclus_repart_a_son_niveau_une_fois_par_mois_sans_report()
    {
        var quota = QuotaSms.Ouvrir(Ecoles.LesEtoiles);
        quota.DefinirInclus(500, new DateOnly(2026, 10, 3)).IsSuccess.ShouldBeTrue();
        quota.Consommer(120, Temps.Au(2026, 10, 5)).IsSuccess.ShouldBeTrue();

        quota.Renouveler(new DateOnly(2026, 10, 31)).ShouldBeFalse();
        quota.InclusRestant.ShouldBe(380);
        quota.Renouveler(new DateOnly(2026, 11, 1)).ShouldBeTrue();
        quota.Renouveler(new DateOnly(2026, 11, 2)).ShouldBeFalse();
        quota.InclusRestant.ShouldBe(500);
    }

    [Fact]
    public void Crediter_zero_echoue()
    {
        QuotaSms.Ouvrir(Ecoles.LesEtoiles).Crediter(0).Error.ShouldBe(QuotasErrors.QuantiteInvalide);
    }
}
