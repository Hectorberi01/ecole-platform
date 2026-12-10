using Identite.Domain.Comptes;
using Identite.Domain.Sessions;
using Identite.Tests.Domain.Builders;

namespace Identite.Tests.Domain.Sessions;

public sealed class SessionTests
{
    private static readonly Appareil Telephone = Appareil.Depuis("install-42", "Tecno Spark").Value;

    private static Session Ouverte() => Session.Ouvrir(UtilisateurId.Nouveau(), Hachages.Jeton('1'), Telephone, Temps.Au(2026, 9, 1));

    [Fact]
    public void Renouveler_avec_le_jeton_courant_le_remplace_et_prolonge_la_session()
    {
        var session = Ouverte();
        var temps = Temps.Au(2026, 9, 20);

        session.Renouveler(Hachages.Jeton('1'), Hachages.Jeton('2'), temps).IsSuccess.ShouldBeTrue();

        session.Jeton.ShouldBe(Hachages.Jeton('2'));
        session.ExpireLe.ShouldBe(temps.GetUtcNow().AddDays(30));
    }

    [Fact]
    public void Reutiliser_un_ancien_jeton_revoque_la_session()
    {
        var session = Ouverte();
        session.Renouveler(Hachages.Jeton('1'), Hachages.Jeton('2'), Temps.Au(2026, 9, 2)).IsSuccess.ShouldBeTrue();

        session.Renouveler(Hachages.Jeton('1'), Hachages.Jeton('3'), Temps.Au(2026, 9, 3)).Error.ShouldBe(SessionsErrors.JetonReutilise);

        session.Statut.ShouldBe(StatutSession.Revoquee);
        session.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<SessionRevoquee>();
    }

    [Fact]
    public void Renouveler_apres_30_jours_sans_utilisation_echoue()
    {
        var session = Ouverte();

        session.Renouveler(Hachages.Jeton('1'), Hachages.Jeton('2'), Temps.Au(2026, 10, 2)).Error.ShouldBe(SessionsErrors.SessionExpiree);

        session.Statut.ShouldBe(StatutSession.Expiree);
    }

    [Fact]
    public void Revoquer_une_session_deja_revoquee_echoue()
    {
        var session = Ouverte();
        session.Revoquer(Temps.Au(2026, 9, 2)).IsSuccess.ShouldBeTrue();

        session.Revoquer(Temps.Au(2026, 9, 3)).Error.ShouldBe(SessionsErrors.SessionInactive);
        session.Renouveler(Hachages.Jeton('1'), Hachages.Jeton('2'), Temps.Au(2026, 9, 3)).Error.ShouldBe(SessionsErrors.SessionInactive);
    }

    [Fact]
    public void Un_appareil_sans_identifiant_est_refuse()
    {
        Appareil.Depuis(" ", "Tecno").Error.ShouldBe(SessionsErrors.AppareilInvalide);
    }
}
