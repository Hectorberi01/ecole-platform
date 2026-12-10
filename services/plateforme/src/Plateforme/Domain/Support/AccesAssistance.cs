using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Plateforme.Domain.Support;

/// <summary>Accès temporaire d'un agent HBA aux données d'une école, avec un motif ; révocable à tout moment.</summary>
public sealed class AccesAssistance : AggregateRoot<AccesAssistanceId>
{
#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private AccesAssistance()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private AccesAssistance(AccesAssistanceId id, EcoleId ecole, Guid agent, TicketSupportId? ticket, MotifAcces motif, FenetreAcces fenetre)
        : base(id)
    {
        Ecole = ecole;
        Agent = agent;
        Ticket = ticket;
        Motif = motif;
        Fenetre = fenetre;
        Statut = StatutAcces.Accorde;
    }

    public EcoleId Ecole { get; private set; }

    /// <summary>Utilisateur HBA (rôle administrateur plateforme).</summary>
    public Guid Agent { get; private set; }

    public TicketSupportId? Ticket { get; private set; }

    public MotifAcces Motif { get; private set; }

    public FenetreAcces Fenetre { get; private set; }

    public StatutAcces Statut { get; private set; }

    public static AccesAssistance Accorder(EcoleId ecole, Guid agent, TicketSupportId? ticket, MotifAcces motif, FenetreAcces fenetre, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(motif);
        ArgumentNullException.ThrowIfNull(fenetre);
        ArgumentNullException.ThrowIfNull(temps);
        var acces = new AccesAssistance(AccesAssistanceId.Nouveau(), ecole, agent, ticket, motif, fenetre);
        acces.Raise(new AccesAssistanceAccorde(acces.Id, ecole, agent, fenetre.Debut, fenetre.Fin, temps.GetUtcNow()));
        return acces;
    }

    public bool AutoriseAu(DateTimeOffset instant) => Statut == StatutAcces.Accorde && Fenetre.Contient(instant);

    public Result Revoquer(TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (Statut == StatutAcces.Revoque)
        {
            return Result.Failure(SupportErrors.AccesDejaRevoque);
        }

        Statut = StatutAcces.Revoque;
        Raise(new AccesAssistanceRevoque(Id, Ecole, temps.GetUtcNow()));
        return Result.Success();
    }
}
