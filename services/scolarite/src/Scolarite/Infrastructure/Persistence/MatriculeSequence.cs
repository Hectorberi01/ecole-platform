using BuildingBlocks.Domain;

namespace Scolarite.Infrastructure.Persistence;

/// <summary>Dernier numéro de matricule attribué par école et par année.</summary>
internal sealed class MatriculeSequence : ITenantOwned
{
    public Guid TenantId { get; private set; }

    public int Annee { get; private set; }

    public int Dernier { get; private set; }
}
