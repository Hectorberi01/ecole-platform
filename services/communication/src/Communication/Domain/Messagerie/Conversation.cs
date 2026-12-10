using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Communication.Domain.Messagerie;

/// <summary>Échange parent ↔ école (CO-04) : seuls les participants écrivent ; l'auteur a lu son propre message.</summary>
public sealed class Conversation : AggregateRoot<ConversationId>, ITenantOwned
{
    private readonly List<Participant> _participants = [];
    private readonly List<Message> _messages = [];

    private Conversation(ConversationId id, Guid tenantId, string sujet)
        : base(id)
    {
        TenantId = tenantId;
        Sujet = sujet;
    }

    public Guid TenantId { get; private set; }

    public string Sujet { get; private set; }

    public IReadOnlyCollection<Participant> Participants => _participants.AsReadOnly();

    public IReadOnlyCollection<Message> Messages => _messages.AsReadOnly();

    public static Result<Conversation> Ouvrir(EcoleId ecole, string sujet, Guid initiateur, IReadOnlyCollection<Guid> destinataires, string premierMessage, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(destinataires);
        ArgumentNullException.ThrowIfNull(temps);
        if (string.IsNullOrWhiteSpace(sujet) || sujet.Trim().Length > 150)
        {
            return MessagerieErrors.SujetObligatoire;
        }

        var personnes = destinataires.Append(initiateur).Where(p => p != Guid.Empty).Distinct().ToList();
        if (personnes.Count < 2)
        {
            return MessagerieErrors.ParticipantsInsuffisants;
        }

        var maintenant = temps.GetUtcNow();
        var conversation = new Conversation(ConversationId.Nouveau(), ecole.Value, sujet.Trim());
        conversation._participants.AddRange(personnes.Select(p => Participant.Creer(p, maintenant)));
        var envoi = conversation.Envoyer(initiateur, premierMessage, temps);
        return envoi.IsFailure ? envoi.Error : conversation;
    }

    public Result<MessageId> Envoyer(Guid auteur, string texte, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        var participant = _participants.SingleOrDefault(p => p.Id == auteur);
        if (participant is null)
        {
            return MessagerieErrors.PasParticipant;
        }

        if (string.IsNullOrWhiteSpace(texte) || texte.Trim().Length > Message.LongueurMaximale)
        {
            return MessagerieErrors.TexteInvalide;
        }

        var message = Message.Creer(auteur, texte, temps.GetUtcNow());
        _messages.Add(message);
        participant.Lire(message.EnvoyeLe);
        Raise(new MessageEnvoye(Id, message.Id, auteur, message.EnvoyeLe));
        return message.Id;
    }

    public Result MarquerLu(Guid utilisateur, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        var participant = _participants.SingleOrDefault(p => p.Id == utilisateur);
        if (participant is null)
        {
            return Result.Failure(MessagerieErrors.PasParticipant);
        }

        participant.Lire(temps.GetUtcNow());
        return Result.Success();
    }

    public Result AjouterParticipant(Guid utilisateur, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (_participants.Any(p => p.Id == utilisateur))
        {
            return Result.Failure(MessagerieErrors.DejaParticipant);
        }

        _participants.Add(Participant.Creer(utilisateur, temps.GetUtcNow()));
        return Result.Success();
    }

    public StatutLecture StatutPour(MessageId message, Guid utilisateur)
    {
        var participant = _participants.SingleOrDefault(p => p.Id == utilisateur)
            ?? throw new ArgumentException("Cette personne ne participe pas à la conversation.", nameof(utilisateur));
        var envoye = _messages.Single(m => m.Id == message);
        return participant.ALu(envoye) ? StatutLecture.Lu : StatutLecture.NonLu;
    }

    public int NonLusPour(Guid utilisateur)
    {
        var participant = _participants.SingleOrDefault(p => p.Id == utilisateur);
        return participant is null ? 0 : _messages.Count(m => !participant.ALu(m));
    }
}
