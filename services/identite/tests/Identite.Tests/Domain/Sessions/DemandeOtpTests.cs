using Identite.Domain.Comptes;
using Identite.Domain.Sessions;
using Identite.Tests.Domain.Builders;

namespace Identite.Tests.Domain.Sessions;

public sealed class DemandeOtpTests
{
    private static readonly Telephone Numero = Telephone.Depuis("0197000001").Value;

    private static DemandeOtp Demande() => DemandeOtp.Demander(Numero, Hachages.Code('1'), 0, Temps.Au(2026, 9, 1)).Value;

    [Fact]
    public void Demander_un_code_leve_OtpDemande_sans_le_numero()
    {
        var demande = Demande();

        demande.ExpireLe.ShouldBe(demande.DemandeeLe.AddMinutes(5));
        demande.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<OtpDemande>().DemandeOtpId.ShouldBe(demande.Id);
    }

    [Fact]
    public void Une_quatrieme_demande_dans_le_quart_d_heure_est_refusee()
    {
        DemandeOtp.Demander(Numero, Hachages.Code('1'), 3, Temps.Au(2026, 9, 1)).Error.ShouldBe(SessionsErrors.TropDeDemandes);
    }

    [Fact]
    public void Le_bon_code_valide_la_demande_une_seule_fois()
    {
        var demande = Demande();

        demande.Verifier(Hachages.Code('1'), Temps.Au(2026, 9, 1)).IsSuccess.ShouldBeTrue();

        demande.Statut.ShouldBe(StatutDemandeOtp.Validee);
        demande.Verifier(Hachages.Code('1'), Temps.Au(2026, 9, 1)).Error.ShouldBe(SessionsErrors.OtpDejaUtilise);
    }

    [Fact]
    public void Trois_codes_faux_bloquent_la_demande()
    {
        var demande = Demande();

        demande.Verifier(Hachages.Code('2'), Temps.Au(2026, 9, 1)).Error.ShouldBe(SessionsErrors.OtpIncorrect);
        demande.Verifier(Hachages.Code('2'), Temps.Au(2026, 9, 1)).Error.ShouldBe(SessionsErrors.OtpIncorrect);
        demande.Verifier(Hachages.Code('2'), Temps.Au(2026, 9, 1)).Error.ShouldBe(SessionsErrors.OtpBloque);

        demande.Verifier(Hachages.Code('1'), Temps.Au(2026, 9, 1)).Error.ShouldBe(SessionsErrors.OtpBloque);
    }

    [Fact]
    public void Un_code_verifie_apres_cinq_minutes_a_expire()
    {
        var demande = Demande();
        var plusTard = Temps.Au(2026, 9, 1);
        plusTard.Advance(TimeSpan.FromMinutes(6));

        demande.Verifier(Hachages.Code('1'), plusTard).Error.ShouldBe(SessionsErrors.OtpExpire);
    }

    [Fact]
    public void Une_empreinte_qui_n_est_pas_un_SHA256_est_refusee()
    {
        CodeOtpHache.Depuis("123456").Error.ShouldBe(SessionsErrors.HacheInvalide);
    }
}
