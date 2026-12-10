using BuildingBlocks.Domain;

namespace Communication.Domain.Notifications;

/// <summary>Essai d'envoi sur un canal ; Erreur est le retour du fournisseur en cas d'échec.</summary>
public sealed class TentativeEnvoi : Entity<TentativeEnvoiId>
{
    private TentativeEnvoi(TentativeEnvoiId id, Canal canal, bool reussie, string? erreur, DateTimeOffset tenteeLe)
        : base(id)
    {
        Canal = canal;
        Reussie = reussie;
        Erreur = erreur;
        TenteeLe = tenteeLe;
    }

    public Canal Canal { get; private set; }

    public bool Reussie { get; private set; }

    public string? Erreur { get; private set; }

    public DateTimeOffset TenteeLe { get; private set; }

    internal static TentativeEnvoi Creer(Canal canal, bool reussie, string? erreur, DateTimeOffset tenteeLe) =>
        new(TentativeEnvoiId.Nouveau(), canal, reussie, erreur, tenteeLe);
}
