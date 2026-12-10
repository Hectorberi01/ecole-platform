using BuildingBlocks.Domain;
using Communication.Domain.Modeles;
using Communication.Domain.Notifications;

namespace Communication.Domain.Preferences;

/// <summary>Refus d'un canal, pour un événement précis ou pour tous (Evenement nul).</summary>
public sealed class Desinscription : Entity<DesinscriptionId>
{
    private Desinscription(DesinscriptionId id, Canal canal, EvenementDeclencheur? evenement, DateTimeOffset desinscritLe)
        : base(id)
    {
        Canal = canal;
        Evenement = evenement;
        DesinscritLe = desinscritLe;
    }

    public Canal Canal { get; private set; }

    public EvenementDeclencheur? Evenement { get; private set; }

    public DateTimeOffset DesinscritLe { get; private set; }

    public bool Couvre(Canal canal, EvenementDeclencheur evenement) => Canal == canal && (Evenement is null || Evenement == evenement);

    internal static Desinscription Creer(Canal canal, EvenementDeclencheur? evenement, DateTimeOffset desinscritLe) =>
        new(DesinscriptionId.Nouveau(), canal, evenement, desinscritLe);
}
