using BuildingBlocks.Domain;

namespace Evaluation.Domain.Notes;

/// <summary>Note d'un élève (EleveId de Scolarite) ; Note nulle = absent. Chaque changement est tracé.</summary>
public sealed class NoteEleve : Entity<Guid>
{
    private readonly List<TraceModification> _traces = [];

#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private NoteEleve()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private NoteEleve(Guid eleve, Note? note)
        : base(eleve)
    {
        Note = note;
        Etat = EtatNote.Saisie;
    }

    public Note? Note { get; private set; }

    public bool EstAbsent => Note is null;

    public EtatNote Etat { get; private set; }

    public IReadOnlyCollection<TraceModification> Traces => _traces.AsReadOnly();

    internal static NoteEleve Creer(Guid eleve, Note? note) => new(eleve, note);

    internal void Changer(Note? note, Guid auteur, DateTimeOffset quand)
    {
        if (note == Note)
        {
            return;
        }

        _traces.Add(new TraceModification(auteur, quand, Note?.Valeur, note?.Valeur));
        Note = note;
    }

    internal void Publier() => Etat = EtatNote.Publiee;

    internal void Verrouiller() => Etat = EtatNote.Verrouillee;
}
