using BuildingBlocks.Application.Concurrence;
using BuildingBlocks.Domain;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace BuildingBlocks.Persistence;

/// <summary>
/// If-Match vérifié dès le chargement de l'agrégat de la ressource {id} : 409 avant toute règle métier.
/// Singleton (EF l'exige pour un intercepteur de matérialisation) : la version attendue est lue sur le DbContext.
/// </summary>
public sealed class VersionAuChargementInterceptor : IMaterializationInterceptor
{
    public static readonly VersionAuChargementInterceptor Instance = new();

    private VersionAuChargementInterceptor()
    {
    }

    public object InitializedInstance(MaterializationInterceptionData materializationData, object entity)
    {
        if (entity is IHasDomainEvents
            && materializationData.Context is EcoleDbContext { VersionAttendue: { } attendue }
            && materializationData.EntityType.FindProperty(ConcurrenceInterceptor.Colonne) is not null)
        {
            CibleDeVersion.VerifierAuChargement(attendue, entity, materializationData.GetPropertyValue<ulong>(ConcurrenceInterceptor.Colonne));
        }

        return entity;
    }
}
