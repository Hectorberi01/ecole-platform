using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Communication.Domain.Annonces;

/// <summary>Rendez-vous demandé par un parent à un membre du personnel, confirmé ou refusé par ce dernier.</summary>
public sealed class RendezVous : AggregateRoot<RendezVousId>, ITenantOwned
{
#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private RendezVous()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private RendezVous(RendezVousId id, Guid tenantId, Guid demandeur, Guid interlocuteur, Guid? eleve, string objet, CreneauRendezVous creneau)
        : base(id)
    {
        TenantId = tenantId;
        Demandeur = demandeur;
        Interlocuteur = interlocuteur;
        Eleve = eleve;
        Objet = objet;
        Creneau = creneau;
        Statut = StatutRendezVous.Demande;
    }

    public Guid TenantId { get; private set; }

    public Guid Demandeur { get; private set; }

    public Guid Interlocuteur { get; private set; }

    /// <summary>Élève concerné (EleveId de Scolarite), s'il y en a un.</summary>
    public Guid? Eleve { get; private set; }

    public string Objet { get; private set; }

    public CreneauRendezVous Creneau { get; private set; }

    public StatutRendezVous Statut { get; private set; }

    public string? Motif { get; private set; }

    public static Result<RendezVous> Demander(EcoleId ecole, Guid demandeur, Guid interlocuteur, Guid? eleve, string objet, CreneauRendezVous creneau, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(creneau);
        ArgumentNullException.ThrowIfNull(temps);
        if (demandeur == interlocuteur)
        {
            return AnnoncesErrors.MemePersonne;
        }

        if (string.IsNullOrWhiteSpace(objet))
        {
            return AnnoncesErrors.ObjetObligatoire;
        }

        if (creneau.Debut <= temps.GetUtcNow())
        {
            return AnnoncesErrors.CreneauPasse;
        }

        return new RendezVous(RendezVousId.Nouveau(), ecole.Value, demandeur, interlocuteur, eleve, objet.Trim(), creneau);
    }

    public Result Confirmer(TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (Statut != StatutRendezVous.Demande)
        {
            return Result.Failure(AnnoncesErrors.TransitionInterdite(Statut, StatutRendezVous.Confirme));
        }

        if (Creneau.Debut <= temps.GetUtcNow())
        {
            return Result.Failure(AnnoncesErrors.CreneauPasse);
        }

        Statut = StatutRendezVous.Confirme;
        Raise(new RendezVousConfirme(Id, Demandeur, Interlocuteur, Creneau.Debut, temps.GetUtcNow()));
        return Result.Success();
    }

    public Result Refuser(string motif)
    {
        if (Statut != StatutRendezVous.Demande)
        {
            return Result.Failure(AnnoncesErrors.TransitionInterdite(Statut, StatutRendezVous.Refuse));
        }

        Statut = StatutRendezVous.Refuse;
        Motif = string.IsNullOrWhiteSpace(motif) ? null : motif.Trim();
        return Result.Success();
    }

    /// <summary>Par l'une ou l'autre partie, avant le début du créneau.</summary>
    public Result Annuler(TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (Statut is not (StatutRendezVous.Demande or StatutRendezVous.Confirme) || Creneau.Debut <= temps.GetUtcNow())
        {
            return Result.Failure(AnnoncesErrors.TransitionInterdite(Statut, StatutRendezVous.Annule));
        }

        Statut = StatutRendezVous.Annule;
        return Result.Success();
    }
}
