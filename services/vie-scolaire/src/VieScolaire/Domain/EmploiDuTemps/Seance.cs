using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using VieScolaire.Domain.Presences;

namespace VieScolaire.Domain.EmploiDuTemps;

/// <summary>Cours daté d'une classe ; porte l'appel (VS-01, possible hors ligne). Effectuée, elle compte pour la paie des vacataires.</summary>
public sealed class Seance : AggregateRoot<SeanceId>, ITenantOwned
{
#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private Seance()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private Seance(SeanceId id, Guid tenantId, Guid classe, DateOnly date, CreneauHoraire horaire, string matiere, Guid enseignant)
        : base(id)
    {
        TenantId = tenantId;
        Classe = classe;
        Date = date;
        Horaire = horaire;
        Matiere = matiere;
        Enseignant = enseignant;
        Statut = StatutSeance.Prevue;
    }

    public Guid TenantId { get; private set; }

    public Guid Classe { get; private set; }

    public DateOnly Date { get; private set; }

    public CreneauHoraire Horaire { get; private set; }

    public string Matiere { get; private set; }

    public Guid Enseignant { get; private set; }

    public StatutSeance Statut { get; private set; }

    public string? MotifAnnulation { get; private set; }

    public Appel? Appel { get; private set; }

    public static Seance Planifier(EcoleId ecole, Guid classe, DateOnly date, CreneauHoraire horaire, string matiere, Guid enseignant)
    {
        ArgumentNullException.ThrowIfNull(horaire);
        ArgumentException.ThrowIfNullOrWhiteSpace(matiere);
        return new Seance(SeanceId.Nouveau(), ecole.Value, classe, date, horaire, matiere.Trim().ToUpperInvariant(), enseignant);
    }

    /// <summary>Remplace l'appel précédent tant qu'il n'est pas validé (synchronisation hors ligne : la dernière version l'emporte).</summary>
    public Result FaireAppel(Guid auteur, IReadOnlyCollection<(Guid Eleve, EtatPresence Etat, int? MinutesRetard)> presences, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(presences);
        ArgumentNullException.ThrowIfNull(temps);
        if (Statut == StatutSeance.Annulee)
        {
            return Result.Failure(PresencesErrors.SeanceAnnulee);
        }

        if (Appel?.EstValide == true)
        {
            return Result.Failure(PresencesErrors.AppelValide);
        }

        if (presences.Count == 0)
        {
            return Result.Failure(PresencesErrors.AppelVide);
        }

        if (presences.Select(p => p.Eleve).Distinct().Count() != presences.Count)
        {
            return Result.Failure(PresencesErrors.EleveEnDouble);
        }

        var lignes = new List<PresenceEleve>();
        foreach (var (eleve, etat, minutes) in presences)
        {
            if ((etat == EtatPresence.Retard) != (minutes is not null))
            {
                return Result.Failure(PresencesErrors.RetardSansMinutes);
            }

            MinutesRetard? retard = null;
            if (minutes is not null)
            {
                var valeur = MinutesRetard.Depuis(minutes.Value);
                if (valeur.IsFailure)
                {
                    return Result.Failure(valeur.Error);
                }

                retard = valeur.Value;
            }

            lignes.Add(PresenceEleve.Creer(eleve, etat, retard));
        }

        Appel = Appel.Creer(auteur, temps.GetUtcNow(), lignes);
        return Result.Success();
    }

    /// <summary>
    /// Retard signalé par le surveillant. Avant validation : l'appel est corrigé (auteur conservé).
    /// Après validation : un absent passe en retard (RetardSignale) ; l'Application retire alors son Absence.
    /// </summary>
    public Result SignalerRetard(Guid eleve, int minutes, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (Appel is null)
        {
            return Result.Failure(PresencesErrors.PasDAppel);
        }

        var ligne = Appel.Presences.SingleOrDefault(p => p.Id == eleve);
        if (ligne is null)
        {
            return Result.Failure(PresencesErrors.EleveHorsAppel);
        }

        if (!Appel.EstValide)
        {
            var lignes = Appel.Presences.Select(p => p.Id == eleve ? (p.Id, EtatPresence.Retard, (int?)minutes) : (p.Id, p.Etat, p.Retard?.Valeur)).ToList();
            return FaireAppel(Appel.Auteur, lignes, temps);
        }

        if (ligne.Etat == EtatPresence.Present)
        {
            return Result.Failure(PresencesErrors.RetardSurPresent);
        }

        var retard = MinutesRetard.Depuis(minutes);
        if (retard.IsFailure)
        {
            return Result.Failure(retard.Error);
        }

        ligne.MarquerRetard(retard.Value);
        Raise(new RetardSignale(Id, eleve, Classe, retard.Value.Valeur, temps.GetUtcNow()));
        return Result.Success();
    }

    /// <summary>Fige l'appel ; les absents deviennent des Absence (Absence.DepuisAppel), les retards sont signalés.</summary>
    public Result ValiderAppel(TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (Appel is null)
        {
            return Result.Failure(PresencesErrors.PasDAppel);
        }

        if (Appel.EstValide)
        {
            return Result.Failure(PresencesErrors.AppelValide);
        }

        var maintenant = temps.GetUtcNow();
        Appel.Valider(maintenant);
        var presences = Appel.Presences;
        Raise(new AppelValide(
            Id,
            Classe,
            Date,
            presences.Count(p => p.Etat == EtatPresence.Present),
            presences.Count(p => p.Etat == EtatPresence.Absent),
            presences.Count(p => p.Etat == EtatPresence.Retard),
            maintenant));
        foreach (var retard in presences.Where(p => p.Etat == EtatPresence.Retard))
        {
            Raise(new RetardSignale(Id, retard.Id, Classe, retard.Retard!.Valeur, maintenant));
        }

        return Result.Success();
    }

    public Result Effectuer(TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (Statut != StatutSeance.Prevue)
        {
            return Result.Failure(EmploiDuTempsErrors.TransitionInterdite(Statut, StatutSeance.Effectuee));
        }

        if (Appel?.EstValide != true)
        {
            return Result.Failure(EmploiDuTempsErrors.AppelNonValide);
        }

        Statut = StatutSeance.Effectuee;
        Raise(new SeanceEffectuee(Id, Classe, Enseignant, Matiere, Date, Horaire.DureeMinutes, temps.GetUtcNow()));
        return Result.Success();
    }

    public Result Annuler(string motif, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (Statut != StatutSeance.Prevue)
        {
            return Result.Failure(EmploiDuTempsErrors.TransitionInterdite(Statut, StatutSeance.Annulee));
        }

        if (string.IsNullOrWhiteSpace(motif))
        {
            return Result.Failure(EmploiDuTempsErrors.MotifObligatoire);
        }

        Statut = StatutSeance.Annulee;
        MotifAnnulation = motif.Trim();
        Raise(new SeanceAnnulee(Id, Classe, Date, temps.GetUtcNow()));
        return Result.Success();
    }
}
