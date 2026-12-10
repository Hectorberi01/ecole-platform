using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Plateforme.Domain.Support;

/// <summary>Demande d'aide d'une école : la réponse du support le prend en charge, une réponse de l'école le rouvre.</summary>
public sealed class TicketSupport : AggregateRoot<TicketSupportId>
{
    private readonly List<MessageTicket> _messages = [];

    private TicketSupport(TicketSupportId id, EcoleId ecole, string sujet, DateTimeOffset ouvertLe)
        : base(id)
    {
        Ecole = ecole;
        Sujet = sujet;
        OuvertLe = ouvertLe;
        Statut = StatutTicket.Ouvert;
    }

    public EcoleId Ecole { get; private set; }

    public string Sujet { get; private set; }

    public StatutTicket Statut { get; private set; }

    public DateTimeOffset OuvertLe { get; private set; }

    public IReadOnlyCollection<MessageTicket> Messages => _messages.AsReadOnly();

    public static Result<TicketSupport> Ouvrir(EcoleId ecole, Guid auteur, string sujet, string message, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (string.IsNullOrWhiteSpace(sujet) || sujet.Trim().Length > 150)
        {
            return SupportErrors.SujetObligatoire;
        }

        if (string.IsNullOrWhiteSpace(message))
        {
            return SupportErrors.MessageVide;
        }

        var maintenant = temps.GetUtcNow();
        var ticket = new TicketSupport(TicketSupportId.Nouveau(), ecole, sujet.Trim(), maintenant);
        ticket._messages.Add(MessageTicket.Creer(auteur, false, message, maintenant));
        return ticket;
    }

    public Result Repondre(Guid auteur, bool deLEquipeSupport, string texte, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (Statut == StatutTicket.Ferme)
        {
            return Result.Failure(SupportErrors.TicketFerme);
        }

        if (string.IsNullOrWhiteSpace(texte))
        {
            return Result.Failure(SupportErrors.MessageVide);
        }

        _messages.Add(MessageTicket.Creer(auteur, deLEquipeSupport, texte, temps.GetUtcNow()));
        if (deLEquipeSupport ? Statut == StatutTicket.Ouvert : Statut == StatutTicket.Resolu)
        {
            Statut = StatutTicket.EnCours;
        }

        return Result.Success();
    }

    public Result Resoudre()
    {
        if (Statut is not (StatutTicket.Ouvert or StatutTicket.EnCours))
        {
            return Result.Failure(SupportErrors.TransitionInterdite(Statut, StatutTicket.Resolu));
        }

        Statut = StatutTicket.Resolu;
        return Result.Success();
    }

    public Result Fermer()
    {
        if (Statut != StatutTicket.Resolu)
        {
            return Result.Failure(SupportErrors.TransitionInterdite(Statut, StatutTicket.Ferme));
        }

        Statut = StatutTicket.Ferme;
        return Result.Success();
    }
}
