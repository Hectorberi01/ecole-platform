namespace Scolarite.Domain.Mobilite;

/// <summary>Service de domaine : identités déjà connues pour une empreinte (élève venu d'une école hors plateforme).</summary>
public static class DetecteurDoublon
{
    public static IReadOnlyCollection<IdentiteEleve> Candidats(EmpreinteDedoublonnage empreinte, IEnumerable<IdentiteEleve> identites)
    {
        ArgumentNullException.ThrowIfNull(empreinte);
        ArgumentNullException.ThrowIfNull(identites);
        return identites.Where(i => i.Empreintes.Contains(empreinte)).ToList();
    }
}
