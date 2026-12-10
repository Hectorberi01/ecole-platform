using BuildingBlocks.Domain;

namespace Communication.Domain.Messagerie;

public sealed class Message : Entity<MessageId>
{
    public const int LongueurMaximale = 2000;

    private Message(MessageId id, Guid auteur, string texte, DateTimeOffset envoyeLe)
        : base(id)
    {
        Auteur = auteur;
        Texte = texte;
        EnvoyeLe = envoyeLe;
    }

    public Guid Auteur { get; private set; }

    public string Texte { get; private set; }

    public DateTimeOffset EnvoyeLe { get; private set; }

    internal static Message Creer(Guid auteur, string texte, DateTimeOffset envoyeLe) => new(MessageId.Nouveau(), auteur, texte.Trim(), envoyeLe);
}
