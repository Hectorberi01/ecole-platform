using BuildingBlocks.Domain;
using Finance.Domain.Facturation;
using Finance.Domain.Recouvrement;
using Finance.Tests.Domain.Builders;
using Microsoft.Extensions.Time.Testing;

namespace Finance.Tests.Domain.Recouvrement;

public sealed class DossierRelanceTests
{
    private static readonly Money Reste = Money.FromXof(50_000);
    private static readonly DateOnly Depuis = new(2026, 10, 15);
    private static readonly Guid Agent = Guid.CreateVersion7();

    private readonly FakeTimeProvider _temps = Temps.Au(2026, 11, 1);

    [Fact]
    public void A_l_ouverture_le_sms_du_retard_est_deja_parti()
    {
        var dossier = Ouvrir();

        dossier.Palier.ShouldBe(PalierRelance.Rappel);
        dossier.Actions.ShouldHaveSingleItem().Type.ShouldBe(TypeActionRelance.SmsAutomatique);
    }

    [Fact]
    public void Les_paliers_montent_aux_jours_7_15_et_30()
    {
        var dossier = Ouvrir();

        Jour(6, dossier);
        dossier.Palier.ShouldBe(PalierRelance.Rappel);
        Jour(7, dossier);
        dossier.Palier.ShouldBe(PalierRelance.Relance);
        dossier.DomainEvents.OfType<RelanceEnvoyee>().ShouldHaveSingleItem().Manuelle.ShouldBeFalse();
        Jour(15, dossier);
        dossier.Palier.ShouldBe(PalierRelance.Appel);
        Jour(30, dossier);
        dossier.Palier.ShouldBe(PalierRelance.MiseEnDemeure);
        dossier.Actions.Count(a => a.Type == TypeActionRelance.SmsAutomatique).ShouldBe(2);
    }

    [Fact]
    public void Un_seul_palier_par_jour_meme_en_retard_de_suivi()
    {
        var dossier = Ouvrir();

        Jour(40, dossier);
        dossier.Palier.ShouldBe(PalierRelance.Relance);
        Jour(41, dossier);
        dossier.Palier.ShouldBe(PalierRelance.Appel);
    }

    [Fact]
    public void Le_dossier_se_clot_quand_le_retard_est_paye()
    {
        var dossier = Ouvrir();

        _temps.Advance(TimeSpan.FromDays(3));
        dossier.Suivre(Money.Zero(), Depuis, DelaisRelance.Defaut, _temps).ShouldBeTrue();

        dossier.EstOuvert.ShouldBeFalse();
        dossier.NoterCourrier(Agent, _temps).Error.ShouldBe(RecouvrementErrors.DossierClos);
    }

    [Fact]
    public void Une_promesse_suspend_les_paliers_jusqu_a_sa_date()
    {
        var dossier = Ouvrir();
        Jour(7, dossier);
        Jour(15, dossier);

        dossier.NoterAppel(ResultatAppel.Joint, "Paiera à la fin du mois", new DateOnly(2026, 11, 30), Agent, _temps).IsSuccess.ShouldBeTrue();
        Jour(29, dossier);
        dossier.Palier.ShouldBe(PalierRelance.Appel);

        Jour(31, dossier);
        dossier.PromesseJusquau.ShouldBeNull();
        dossier.Palier.ShouldBe(PalierRelance.MiseEnDemeure);
    }

    [Theory]
    [InlineData(ResultatAppel.PasDeReponse, 10)]
    [InlineData(ResultatAppel.Joint, 0)]
    [InlineData(ResultatAppel.Joint, 61)]
    public void Une_promesse_suit_un_appel_abouti_dans_les_60_jours(ResultatAppel resultat, int dans)
    {
        var dossier = Ouvrir();

        dossier.NoterAppel(resultat, null, new DateOnly(2026, 11, 1).AddDays(dans), Agent, _temps).Error.ShouldBe(RecouvrementErrors.PromesseInvalide);
    }

    [Fact]
    public void La_mise_en_demeure_attend_son_palier()
    {
        var dossier = Ouvrir();

        dossier.NoterCourrier(Agent, _temps).Error.ShouldBe(RecouvrementErrors.CourrierPremature);
        foreach (var jour in new[] { 7, 15, 30 })
        {
            Jour(jour, dossier);
        }

        dossier.NoterCourrier(Agent, _temps).IsSuccess.ShouldBeTrue();
    }

    [Fact]
    public void Pas_deux_sms_en_moins_de_48_heures()
    {
        var dossier = Ouvrir();

        dossier.EnvoyerSms(Reste, Agent, _temps).Error.ShouldBe(RecouvrementErrors.SmsTropRapproche);
        _temps.Advance(TimeSpan.FromDays(2));
        dossier.EnvoyerSms(Reste, Agent, _temps).IsSuccess.ShouldBeTrue();
        dossier.DomainEvents.OfType<RelanceEnvoyee>().ShouldHaveSingleItem().Manuelle.ShouldBeTrue();
    }

    private DossierRelance Ouvrir() => DossierRelance.Ouvrir(Ecoles.LesEtoiles, new EcheancierId(Guid.CreateVersion7()), EcheancierBuilder.Eleve, Depuis, _temps);

    /// <summary>Avance l'horloge au jour n après l'ouverture (1er novembre) et lance le suivi quotidien.</summary>
    private void Jour(int n, DossierRelance dossier)
    {
        _temps.SetUtcNow(new DateTimeOffset(2026, 11, 1, 8, 0, 0, TimeSpan.Zero).AddDays(n));
        dossier.Suivre(Reste, Depuis, DelaisRelance.Defaut, _temps);
    }
}
