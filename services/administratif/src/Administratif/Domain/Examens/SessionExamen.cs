using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Administratif.Domain.Examens;

/// <summary>Session d'un examen national pour l'école (AD-02) : candidatures jusqu'à la date limite, puis liste close et transmise.</summary>
public sealed class SessionExamen : AggregateRoot<SessionExamenId>, ITenantOwned
{
#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private SessionExamen()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private SessionExamen(SessionExamenId id, Guid tenantId, TypeExamen type, int annee, DateLimiteInscription dateLimite)
        : base(id)
    {
        TenantId = tenantId;
        Type = type;
        Annee = annee;
        DateLimite = dateLimite;
    }

    public Guid TenantId { get; private set; }

    public TypeExamen Type { get; private set; }

    public int Annee { get; private set; }

    public DateLimiteInscription DateLimite { get; private set; }

    public bool ListeClose { get; private set; }

    public static SessionExamen Ouvrir(EcoleId ecole, TypeExamen type, int annee, DateLimiteInscription dateLimite)
    {
        ArgumentNullException.ThrowIfNull(dateLimite);
        return new SessionExamen(SessionExamenId.Nouveau(), ecole.Value, type, annee, dateLimite);
    }

    public bool AccepteDesCandidatures(TimeProvider temps) => !ListeClose && !DateLimite.EstDepassee(temps);

    /// <summary>Les candidatures déposées deviennent inscrites ; la liste ne bouge plus.</summary>
    public Result CloreLaListe(IReadOnlyCollection<Candidature> candidatures, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(candidatures);
        ArgumentNullException.ThrowIfNull(temps);
        if (ListeClose)
        {
            return Result.Failure(ExamensErrors.InscriptionsCloses);
        }

        if (candidatures.Any(c => c.Session != Id))
        {
            return Result.Failure(ExamensErrors.AutreSession);
        }

        var retenues = candidatures.Where(c => c.Statut == StatutCandidature.Deposee).ToList();
        if (retenues.Count == 0)
        {
            return Result.Failure(ExamensErrors.ListeVide);
        }

        retenues.ForEach(c => c.Inscrire());
        ListeClose = true;
        Raise(new CandidatsInscrits(Id, Type, Annee, retenues.Count, temps.GetUtcNow()));
        return Result.Success();
    }
}
