using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Scolarite.Domain.Mobilite;

/// <summary>Contenu du dossier envoyé à la nouvelle école ; l'état civil est toujours inclus.</summary>
public sealed class DossierTransfert : ValueObject
{
    private DossierTransfert(IReadOnlyCollection<ElementDossier> elements) => Elements = elements;

    public IReadOnlyCollection<ElementDossier> Elements { get; }

    public static Result<DossierTransfert> Composer(IEnumerable<ElementDossier> elements)
    {
        ArgumentNullException.ThrowIfNull(elements);
        var ensemble = elements.Distinct().Order().ToList();
        return ensemble.Contains(ElementDossier.EtatCivil) ? new DossierTransfert(ensemble) : TransfertErrors.DossierSansEtatCivil;
    }

    protected override IEnumerable<object?> GetEqualityComponents() => Elements.Cast<object?>();
}
