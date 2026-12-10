using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Evaluation.Domain.Programme;

namespace Evaluation.Domain.Notes;

/// <summary>Interrogation, devoir ou composition d'une classe dans une matière (EV-02) ; seul l'enseignant affecté saisit.</summary>
public sealed class Evaluation : AggregateRoot<EvaluationId>, ITenantOwned
{
    private readonly List<NoteEleve> _notes = [];

#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private Evaluation()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private Evaluation(
        EvaluationId id, Guid tenantId, Guid classe, CodeMatiere matiere, Guid periode, TypeEvaluation type, DateOnly date, Bareme bareme, Guid enseignant)
        : base(id)
    {
        TenantId = tenantId;
        Classe = classe;
        Matiere = matiere;
        Periode = periode;
        Type = type;
        Date = date;
        Bareme = bareme;
        Enseignant = enseignant;
    }

    public Guid TenantId { get; private set; }

    public Guid Classe { get; private set; }

    public CodeMatiere Matiere { get; private set; }

    /// <summary>PeriodeId (trimestre ou semestre) de Scolarite.</summary>
    public Guid Periode { get; private set; }

    public TypeEvaluation Type { get; private set; }

    public DateOnly Date { get; private set; }

    public Bareme Bareme { get; private set; }

    /// <summary>UtilisateurId de l'enseignant.</summary>
    public Guid Enseignant { get; private set; }

    public bool EstPubliee { get; private set; }

    public bool EstVerrouillee { get; private set; }

    public IReadOnlyCollection<NoteEleve> Notes => _notes.AsReadOnly();

    /// <summary>enseignantAffecte : l'enseignant est affecté à cette classe et cette matière (affectations reçues de RH).</summary>
    public static Result<Evaluation> Planifier(
        EcoleId ecole, Guid classe, CodeMatiere matiere, Guid periode, TypeEvaluation type, DateOnly date, Bareme bareme, Guid enseignant, bool enseignantAffecte)
    {
        ArgumentNullException.ThrowIfNull(matiere);
        ArgumentNullException.ThrowIfNull(bareme);
        if (!enseignantAffecte)
        {
            return NotesErrors.EnseignantNonAffecte;
        }

        return new Evaluation(EvaluationId.Nouveau(), ecole.Value, classe, matiere, periode, type, date, bareme, enseignant);
    }

    /// <summary>Saisie ou correction par l'enseignant, y compris synchronisée après une saisie hors ligne. Valeur nulle : élève absent.</summary>
    public Result SaisirNotes(Guid auteur, IReadOnlyCollection<(Guid Eleve, decimal? Valeur)> saisies, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(saisies);
        ArgumentNullException.ThrowIfNull(temps);
        if (auteur != Enseignant)
        {
            return Result.Failure(NotesErrors.PasLAuteur);
        }

        if (EstVerrouillee)
        {
            return Result.Failure(NotesErrors.NotesVerrouillees);
        }

        if (saisies.Count == 0)
        {
            return Result.Failure(NotesErrors.SaisieVide);
        }

        if (saisies.Select(s => s.Eleve).Distinct().Count() != saisies.Count)
        {
            return Result.Failure(NotesErrors.EleveEnDouble);
        }

        var notes = new List<(Guid Eleve, Note? Note)>();
        foreach (var (eleve, valeur) in saisies)
        {
            if (valeur is null)
            {
                notes.Add((eleve, null));
                continue;
            }

            var note = Note.Sur(Bareme, valeur.Value);
            if (note.IsFailure)
            {
                return Result.Failure(note.Error);
            }

            notes.Add((eleve, note.Value));
        }

        var maintenant = temps.GetUtcNow();
        foreach (var (eleve, note) in notes)
        {
            var existante = _notes.SingleOrDefault(n => n.Id == eleve);
            if (existante is null)
            {
                var nouvelle = NoteEleve.Creer(eleve, note);
                if (EstPubliee)
                {
                    nouvelle.Publier();
                }

                _notes.Add(nouvelle);
            }
            else
            {
                existante.Changer(note, auteur, maintenant);
            }
        }

        Raise(new NotesSaisies(Id, Classe, Matiere.Valeur, Periode, notes.Count, maintenant));
        return Result.Success();
    }

    /// <summary>Rend les notes visibles des parents (notification le jour même).</summary>
    public Result Publier(TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (EstPubliee)
        {
            return Result.Failure(NotesErrors.DejaPubliee);
        }

        if (_notes.Count == 0)
        {
            return Result.Failure(NotesErrors.AucuneNote);
        }

        EstPubliee = true;
        _notes.ForEach(n => n.Publier());
        Raise(new NotesPubliees(Id, Classe, Matiere.Valeur, Periode, Type, temps.GetUtcNow()));
        return Result.Success();
    }

    /// <summary>Le bulletin de la période est validé : plus aucune saisie directe.</summary>
    public void Verrouiller()
    {
        EstVerrouillee = true;
        _notes.ForEach(n => n.Verrouiller());
    }

    /// <summary>Applique une modification approuvée par le censeur, tracée au nom du demandeur.</summary>
    public Result AppliquerModification(DemandeModificationNote demande, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(demande);
        ArgumentNullException.ThrowIfNull(temps);
        if (demande.Evaluation != Id)
        {
            return Result.Failure(NotesErrors.AutreEvaluation);
        }

        if (demande.Statut != StatutDemandeModification.Approuvee)
        {
            return Result.Failure(NotesErrors.TransitionInterdite(demande.Statut, StatutDemandeModification.Approuvee));
        }

        var note = _notes.SingleOrDefault(n => n.Id == demande.Eleve);
        if (note is null)
        {
            return Result.Failure(NotesErrors.EleveSansNote);
        }

        note.Changer(demande.Nouvelle, demande.Demandeur, temps.GetUtcNow());
        return Result.Success();
    }
}
