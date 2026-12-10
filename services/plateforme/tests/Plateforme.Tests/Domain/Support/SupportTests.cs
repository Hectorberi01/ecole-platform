using Plateforme.Domain.Support;
using Plateforme.Tests.Domain.Builders;

namespace Plateforme.Tests.Domain.Support;

public sealed class SupportTests
{
    private static readonly Guid Directeur = Guid.CreateVersion7();
    private static readonly Guid Agent = Guid.CreateVersion7();

    private static TicketSupport Ouvert() =>
        TicketSupport.Ouvrir(Ecoles.LesEtoiles, Directeur, "Bulletins incomplets", "Les rangs n'apparaissent pas.", Temps.Au(2026, 12, 1)).Value;

    [Fact]
    public void La_reponse_du_support_prend_le_ticket_en_charge()
    {
        var ticket = Ouvert();

        ticket.Repondre(Agent, true, "Nous regardons.", Temps.Au(2026, 12, 1)).IsSuccess.ShouldBeTrue();

        ticket.Statut.ShouldBe(StatutTicket.EnCours);
        ticket.Messages.Count.ShouldBe(2);
    }

    [Fact]
    public void Une_reponse_de_l_ecole_rouvre_un_ticket_resolu()
    {
        var ticket = Ouvert();
        ticket.Resoudre().IsSuccess.ShouldBeTrue();

        ticket.Repondre(Directeur, false, "Toujours pas.", Temps.Au(2026, 12, 2)).IsSuccess.ShouldBeTrue();

        ticket.Statut.ShouldBe(StatutTicket.EnCours);
    }

    [Fact]
    public void Un_ticket_ferme_ne_recoit_plus_de_message()
    {
        var ticket = Ouvert();
        ticket.Resoudre().IsSuccess.ShouldBeTrue();
        ticket.Fermer().IsSuccess.ShouldBeTrue();

        ticket.Repondre(Directeur, false, "Encore moi", Temps.Au(2026, 12, 3)).Error.ShouldBe(SupportErrors.TicketFerme);
    }

    [Fact]
    public void Fermer_un_ticket_non_resolu_echoue()
    {
        Ouvert().Fermer().Error.ShouldBe(SupportErrors.TransitionInterdite(StatutTicket.Ouvert, StatutTicket.Ferme));
    }

    [Fact]
    public void Ouvrir_un_ticket_sans_sujet_echoue()
    {
        TicketSupport.Ouvrir(Ecoles.LesEtoiles, Directeur, " ", "Message", Temps.Au(2026, 12, 1)).Error.ShouldBe(SupportErrors.SujetObligatoire);
    }

    [Fact]
    public void Un_acces_d_assistance_n_autorise_que_pendant_sa_fenetre()
    {
        var debut = Temps.Au(2026, 12, 1).GetUtcNow();
        var acces = AccesAssistance.Accorder(
            Ecoles.LesEtoiles, Agent, null, MotifAcces.Depuis("Vérifier le calcul des rangs").Value, FenetreAcces.Depuis(debut, TimeSpan.FromHours(2)).Value, Temps.Au(2026, 12, 1));

        acces.AutoriseAu(debut.AddHours(1)).ShouldBeTrue();
        acces.AutoriseAu(debut.AddHours(3)).ShouldBeFalse();
        acces.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<AccesAssistanceAccorde>();
    }

    [Fact]
    public void Un_acces_revoque_n_autorise_plus_rien()
    {
        var debut = Temps.Au(2026, 12, 1).GetUtcNow();
        var acces = AccesAssistance.Accorder(
            Ecoles.LesEtoiles, Agent, null, MotifAcces.Depuis("Vérifier le calcul des rangs").Value, FenetreAcces.Depuis(debut, TimeSpan.FromHours(2)).Value, Temps.Au(2026, 12, 1));

        acces.Revoquer(Temps.Au(2026, 12, 1)).IsSuccess.ShouldBeTrue();

        acces.AutoriseAu(debut.AddMinutes(30)).ShouldBeFalse();
        acces.Revoquer(Temps.Au(2026, 12, 1)).Error.ShouldBe(SupportErrors.AccesDejaRevoque);
    }

    [Fact]
    public void Une_fenetre_de_plus_de_24_heures_est_refusee()
    {
        FenetreAcces.Depuis(DateTimeOffset.UnixEpoch, TimeSpan.FromHours(25)).Error.ShouldBe(SupportErrors.FenetreInvalide);
    }

    [Fact]
    public void Un_motif_trop_court_est_refuse()
    {
        MotifAcces.Depuis("Bug").Error.ShouldBe(SupportErrors.MotifInvalide);
    }
}
