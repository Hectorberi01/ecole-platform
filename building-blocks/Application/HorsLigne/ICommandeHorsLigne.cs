namespace BuildingBlocks.Application.HorsLigne;

/// <summary>Commande saisie hors ligne (appel, notes, encaissement) : rejouée, elle ne s'applique qu'une fois.</summary>
public interface ICommandeHorsLigne
{
    /// <summary>Identifiant unique attribué par l'application à la saisie.</summary>
    Guid IdentifiantClient { get; }

    /// <summary>Moment de la saisie sur l'appareil.</summary>
    DateTimeOffset SaisieLe { get; }
}
