using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Administratif.Domain.Examens;

/// <summary>Candidature d'un élève à un examen : déposée avant la date limite, inscrite à la clôture de la liste, puis admise ou ajournée.</summary>
public sealed class Candidature : AggregateRoot<CandidatureId>, ITenantOwned
{
#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private Candidature()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private Candidature(CandidatureId id, Guid tenantId, SessionExamenId session, Guid eleve, string? serie)
        : base(id)
    {
        TenantId = tenantId;
        Session = session;
        Eleve = eleve;
        Serie = serie;
        Statut = StatutCandidature.Deposee;
    }

    public Guid TenantId { get; private set; }

    public SessionExamenId Session { get; private set; }

    public Guid Eleve { get; private set; }

    public string? Serie { get; private set; }

    public StatutCandidature Statut { get; private set; }

    public Resultat? Resultat { get; private set; }

    /// <summary>niveau : niveau Scolarite de l'élève (CM2, Troisieme, Terminale).</summary>
    public static Result<Candidature> Deposer(SessionExamen session, Guid eleve, string niveau, string? serie, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(temps);
        if (!session.AccepteDesCandidatures(temps))
        {
            return ExamensErrors.InscriptionsCloses;
        }

        var niveauAttendu = session.Type switch
        {
            TypeExamen.Cep => "CM2",
            TypeExamen.Bepc => "Troisieme",
            _ => "Terminale",
        };
        if (!string.Equals(niveau?.Trim(), niveauAttendu, StringComparison.OrdinalIgnoreCase))
        {
            return ExamensErrors.NiveauIncompatible;
        }

        if ((session.Type == TypeExamen.Bac) == string.IsNullOrWhiteSpace(serie))
        {
            return ExamensErrors.SerieRequise;
        }

        return new Candidature(CandidatureId.Nouveau(), session.TenantId, session.Id, eleve, serie?.Trim().ToUpperInvariant());
    }

    public Result Retirer()
    {
        if (Statut != StatutCandidature.Deposee)
        {
            return Result.Failure(ExamensErrors.TransitionInterdite(Statut, StatutCandidature.Retiree));
        }

        Statut = StatutCandidature.Retiree;
        return Result.Success();
    }

    public Result EnregistrerResultat(decimal moyenne, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (Statut != StatutCandidature.Inscrite)
        {
            return Result.Failure(ExamensErrors.TransitionInterdite(Statut, StatutCandidature.Admise));
        }

        if (moyenne is < 0 or > 20)
        {
            return Result.Failure(ExamensErrors.MoyenneInvalide);
        }

        Resultat = Resultat.Creer(moyenne, temps.GetUtcNow());
        Statut = Resultat.Admis ? StatutCandidature.Admise : StatutCandidature.Ajournee;
        Raise(new ResultatExamenEnregistre(Id, Session, Eleve, Resultat.Admis, Resultat.Mention?.Libelle, Resultat.EnregistreLe));
        return Result.Success();
    }

    internal void Inscrire() => Statut = StatutCandidature.Inscrite;
}
