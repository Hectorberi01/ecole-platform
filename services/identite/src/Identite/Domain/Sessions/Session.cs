using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Identite.Domain.Comptes;

namespace Identite.Domain.Sessions;

/// <summary>Session d'un appareil : jeton de rafraîchissement à usage unique (rotation), 30 jours glissants.</summary>
public sealed class Session : AggregateRoot<SessionId>
{
    public static readonly TimeSpan Duree = TimeSpan.FromDays(30);

#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private Session()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private Session(SessionId id, UtilisateurId utilisateur, RefreshTokenHache jeton, Appareil appareil, DateTimeOffset ouverteLe)
        : base(id)
    {
        Utilisateur = utilisateur;
        Jeton = jeton;
        Appareil = appareil;
        OuverteLe = ouverteLe;
        DerniereUtilisationLe = ouverteLe;
        ExpireLe = ouverteLe + Duree;
        Statut = StatutSession.Active;
    }

    public UtilisateurId Utilisateur { get; private set; }

    public RefreshTokenHache Jeton { get; private set; }

    public Appareil Appareil { get; private set; }

    public StatutSession Statut { get; private set; }

    public DateTimeOffset OuverteLe { get; private set; }

    public DateTimeOffset DerniereUtilisationLe { get; private set; }

    public DateTimeOffset ExpireLe { get; private set; }

    public static Session Ouvrir(UtilisateurId utilisateur, RefreshTokenHache jeton, Appareil appareil, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(jeton);
        ArgumentNullException.ThrowIfNull(appareil);
        ArgumentNullException.ThrowIfNull(temps);
        return new Session(SessionId.Nouveau(), utilisateur, jeton, appareil, temps.GetUtcNow());
    }

    /// <summary>Un jeton déjà remplacé qui revient signale un vol : la session est révoquée.</summary>
    public Result Renouveler(RefreshTokenHache presente, RefreshTokenHache nouveau, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(presente);
        ArgumentNullException.ThrowIfNull(nouveau);
        ArgumentNullException.ThrowIfNull(temps);
        if (Statut != StatutSession.Active)
        {
            return Result.Failure(SessionsErrors.SessionInactive);
        }

        var maintenant = temps.GetUtcNow();
        if (maintenant > ExpireLe)
        {
            Statut = StatutSession.Expiree;
            return Result.Failure(SessionsErrors.SessionExpiree);
        }

        if (!Jeton.Correspond(presente))
        {
            Revoquer(maintenant);
            return Result.Failure(SessionsErrors.JetonReutilise);
        }

        Jeton = nouveau;
        DerniereUtilisationLe = maintenant;
        ExpireLe = maintenant + Duree;
        return Result.Success();
    }

    public Result Revoquer(TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (Statut != StatutSession.Active)
        {
            return Result.Failure(SessionsErrors.SessionInactive);
        }

        Revoquer(temps.GetUtcNow());
        return Result.Success();
    }

    private void Revoquer(DateTimeOffset maintenant)
    {
        Statut = StatutSession.Revoquee;
        Raise(new SessionRevoquee(Id, Utilisateur, maintenant));
    }
}
