using BuildingBlocks.Domain;

namespace Scolarite.Infrastructure.Persistence.Annuaire;

/// <summary>Copie locale d'une école d'Identité (pour les transferts entre écoles).</summary>
internal sealed class EcoleConnue
{
    public EcoleConnue(EcoleId id, Guid? groupe, string nom)
    {
        Id = id;
        Groupe = groupe;
        Nom = nom;
    }

    public EcoleId Id { get; private set; }

    public Guid? Groupe { get; private set; }

    public string Nom { get; private set; }
}
