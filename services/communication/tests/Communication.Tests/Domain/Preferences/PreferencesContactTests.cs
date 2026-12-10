using Communication.Domain.Modeles;
using Communication.Domain.Notifications;
using Communication.Domain.Preferences;
using Communication.Tests.Domain.Builders;

namespace Communication.Tests.Domain.Preferences;

public sealed class PreferencesContactTests
{
    private static PreferencesContact Nouvelles() => PreferencesContact.Creer(Ecoles.LesEtoiles, Guid.CreateVersion7(), Langue.Francais);

    [Fact]
    public void Se_desinscrire_d_un_evenement_sur_un_canal_leve_PreferencesModifiees()
    {
        var preferences = Nouvelles();

        preferences.SeDesinscrire(Canal.Sms, EvenementDeclencheur.AnnoncePubliee, Temps.Au(2026, 9, 1)).IsSuccess.ShouldBeTrue();

        preferences.Accepte(Canal.Sms, EvenementDeclencheur.AnnoncePubliee).ShouldBeFalse();
        preferences.Accepte(Canal.Sms, EvenementDeclencheur.AbsenceSignalee).ShouldBeTrue();
        preferences.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<PreferencesModifiees>();
    }

    [Fact]
    public void Le_code_de_connexion_passe_meme_apres_une_desinscription_generale()
    {
        var preferences = Nouvelles();
        preferences.SeDesinscrire(Canal.Sms, null, Temps.Au(2026, 9, 1)).IsSuccess.ShouldBeTrue();

        preferences.Accepte(Canal.Sms, EvenementDeclencheur.CodeOtp).ShouldBeTrue();
        preferences.SeDesinscrire(Canal.Push, EvenementDeclencheur.CodeOtp, Temps.Au(2026, 9, 1)).Error.ShouldBe(PreferencesErrors.EvenementObligatoire);
    }

    [Fact]
    public void Se_desinscrire_deux_fois_echoue()
    {
        var preferences = Nouvelles();
        preferences.SeDesinscrire(Canal.Sms, null, Temps.Au(2026, 9, 1)).IsSuccess.ShouldBeTrue();

        preferences.SeDesinscrire(Canal.Sms, EvenementDeclencheur.PaiementRecu, Temps.Au(2026, 9, 1)).Error.ShouldBe(PreferencesErrors.DejaDesinscrit);
    }

    [Fact]
    public void Se_reinscrire_retablit_le_canal()
    {
        var preferences = Nouvelles();
        preferences.SeDesinscrire(Canal.Sms, null, Temps.Au(2026, 9, 1)).IsSuccess.ShouldBeTrue();

        preferences.SeReinscrire(Canal.Sms, null, Temps.Au(2026, 9, 2)).IsSuccess.ShouldBeTrue();

        preferences.Accepte(Canal.Sms, EvenementDeclencheur.PaiementRecu).ShouldBeTrue();
        preferences.SeReinscrire(Canal.Sms, null, Temps.Au(2026, 9, 2)).Error.ShouldBe(PreferencesErrors.PasDesinscrit);
    }
}
