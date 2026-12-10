using BuildingBlocks.Domain;

namespace Evaluation.Domain.ConseilDeClasse;

public sealed class DecisionEleve : Entity<DecisionEleveId>
{
    private DecisionEleve(DecisionEleveId id, Guid eleve, TypeDecision type, string? commentaire)
        : base(id)
    {
        Eleve = eleve;
        Type = type;
        Commentaire = commentaire;
    }

    public Guid Eleve { get; private set; }

    public TypeDecision Type { get; private set; }

    public string? Commentaire { get; private set; }

    /// <summary>Distinction, sanction ou orientation : un élève a au plus une décision par catégorie.</summary>
    public int Categorie => Categoriser(Type);

    internal static int Categoriser(TypeDecision type) => type switch
    {
        TypeDecision.Felicitations or TypeDecision.Encouragements or TypeDecision.TableauDHonneur => 1,
        TypeDecision.Avertissement or TypeDecision.Blame => 2,
        _ => 3,
    };

    internal static DecisionEleve Creer(Guid eleve, TypeDecision type, string? commentaire) =>
        new(DecisionEleveId.Nouveau(), eleve, type, string.IsNullOrWhiteSpace(commentaire) ? null : commentaire.Trim());
}
