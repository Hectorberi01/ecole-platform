using BuildingBlocks.Domain;
using Scolarite.Domain.Familles;

namespace Scolarite.Domain.Eleves;

/// <summary>Tuteur rattaché à l'élève, identifié par son TuteurId. Un seul contact principal par élève.</summary>
public sealed class LienTuteur : Entity<TuteurId>
{
    private LienTuteur(TuteurId id, LienFamilial lien)
        : base(id) => Lien = lien;

    public LienFamilial Lien { get; private set; }

    public bool EstContactPrincipal { get; private set; }

    internal static LienTuteur Creer(TuteurId tuteur, LienFamilial lien) => new(tuteur, lien);

    internal void DevenirContactPrincipal() => EstContactPrincipal = true;

    internal void CesserDEtreContactPrincipal() => EstContactPrincipal = false;
}
