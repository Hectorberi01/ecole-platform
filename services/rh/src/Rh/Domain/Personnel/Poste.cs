using BuildingBlocks.Domain;

namespace Rh.Domain.Personnel;

/// <summary>Fonction occupée par l'employé sur une période ; un enseignant peut aussi être surveillant.</summary>
public sealed class Poste : Entity<PosteId>
{
    private Poste(PosteId id, TypePoste type, DateOnly debut)
        : base(id)
    {
        Type = type;
        Debut = debut;
    }

    public TypePoste Type { get; private set; }

    public DateOnly Debut { get; private set; }

    public DateOnly? Fin { get; private set; }

    public bool EstEnCours => Fin is null;

    internal static Poste Creer(TypePoste type, DateOnly debut) => new(PosteId.Nouveau(), type, debut);

    internal void Terminer(DateOnly fin) => Fin = fin;
}
