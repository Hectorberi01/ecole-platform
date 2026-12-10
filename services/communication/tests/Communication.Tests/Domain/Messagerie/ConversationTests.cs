using Communication.Domain.Messagerie;
using Communication.Tests.Domain.Builders;

namespace Communication.Tests.Domain.Messagerie;

public sealed class ConversationTests
{
    private static readonly Guid Parent = Guid.CreateVersion7();
    private static readonly Guid Directeur = Guid.CreateVersion7();

    private static Conversation Ouverte() =>
        Conversation.Ouvrir(Ecoles.LesEtoiles, "Absence de jeudi", Parent, [Directeur], "Bonjour, Afiavi était malade.", Temps.Au(2026, 10, 5)).Value;

    [Fact]
    public void Ouvrir_une_conversation_envoie_le_premier_message()
    {
        var conversation = Ouverte();

        conversation.Participants.Count.ShouldBe(2);
        conversation.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<MessageEnvoye>().Auteur.ShouldBe(Parent);
    }

    [Fact]
    public void Ouvrir_une_conversation_avec_soi_meme_echoue()
    {
        Conversation.Ouvrir(Ecoles.LesEtoiles, "Test", Parent, [Parent], "Bonjour", Temps.Au(2026, 10, 5)).Error
            .ShouldBe(MessagerieErrors.ParticipantsInsuffisants);
    }

    [Fact]
    public void Un_message_est_non_lu_pour_l_autre_participant_jusqu_a_sa_lecture()
    {
        var conversation = Ouverte();
        var message = conversation.Messages.Single().Id;

        conversation.StatutPour(message, Directeur).ShouldBe(StatutLecture.NonLu);
        conversation.StatutPour(message, Parent).ShouldBe(StatutLecture.Lu);
        conversation.MarquerLu(Directeur, Temps.Au(2026, 10, 6)).IsSuccess.ShouldBeTrue();
        conversation.StatutPour(message, Directeur).ShouldBe(StatutLecture.Lu);
        conversation.NonLusPour(Directeur).ShouldBe(0);
    }

    [Fact]
    public void Un_non_participant_n_ecrit_pas()
    {
        Ouverte().Envoyer(Guid.CreateVersion7(), "Je m'invite", Temps.Au(2026, 10, 5)).Error.ShouldBe(MessagerieErrors.PasParticipant);
    }

    [Fact]
    public void Un_message_trop_long_est_refuse()
    {
        Ouverte().Envoyer(Directeur, new string('a', Message.LongueurMaximale + 1), Temps.Au(2026, 10, 5)).Error.ShouldBe(MessagerieErrors.TexteInvalide);
    }
}
