using Scolarite.Domain.Eleves;

namespace Scolarite.Domain.Familles;

/// <summary>Service de domaine : deux élèves sont frères et sœurs s'ils partagent un père, une mère ou un tuteur légal.</summary>
public static class DetecteurFratrie
{
    public static IReadOnlyCollection<EleveId> FratrieDe(Eleve eleve, IEnumerable<Eleve> elevesDeLEcole)
    {
        ArgumentNullException.ThrowIfNull(eleve);
        ArgumentNullException.ThrowIfNull(elevesDeLEcole);
        var parents = TuteursParentaux(eleve).ToHashSet();
        if (parents.Count == 0)
        {
            return [];
        }

        return elevesDeLEcole
            .Where(autre => autre.Id != eleve.Id && autre.TenantId == eleve.TenantId)
            .Where(autre => TuteursParentaux(autre).Any(parents.Contains))
            .Select(autre => autre.Id)
            .ToList();
    }

    private static IEnumerable<TuteurId> TuteursParentaux(Eleve eleve) =>
        eleve.Tuteurs.Where(t => t.Lien.EstParental()).Select(t => t.Id);
}
