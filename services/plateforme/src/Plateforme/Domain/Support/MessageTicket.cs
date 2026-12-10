using BuildingBlocks.Domain;

namespace Plateforme.Domain.Support;

public sealed class MessageTicket : Entity<MessageTicketId>
{
    private MessageTicket(MessageTicketId id, Guid auteur, bool deLEquipeSupport, string texte, DateTimeOffset ecritLe)
        : base(id)
    {
        Auteur = auteur;
        DeLEquipeSupport = deLEquipeSupport;
        Texte = texte;
        EcritLe = ecritLe;
    }

    /// <summary>Identifiant de l'utilisateur (service Identite).</summary>
    public Guid Auteur { get; private set; }

    public bool DeLEquipeSupport { get; private set; }

    public string Texte { get; private set; }

    public DateTimeOffset EcritLe { get; private set; }

    internal static MessageTicket Creer(Guid auteur, bool deLEquipeSupport, string texte, DateTimeOffset ecritLe) =>
        new(MessageTicketId.Nouveau(), auteur, deLEquipeSupport, texte.Trim(), ecritLe);
}
