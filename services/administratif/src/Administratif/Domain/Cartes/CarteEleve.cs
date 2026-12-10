using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Administratif.Domain.Cartes;

/// <summary>Carte d'élève d'une année avec QR (AD-01) ; seule la dernière version imprimée est valide.</summary>
public sealed class CarteEleve : AggregateRoot<CarteEleveId>, ITenantOwned
{
#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private CarteEleve()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private CarteEleve(CarteEleveId id, Guid tenantId, Guid eleve, Guid anneeScolaire, string photo)
        : base(id)
    {
        TenantId = tenantId;
        Eleve = eleve;
        AnneeScolaire = anneeScolaire;
        Photo = photo;
        Edition = VersionCarte.Premiere;
        Jeton = JetonQr.Generer();
        Statut = StatutCarte.Active;
    }

    public Guid TenantId { get; private set; }

    public Guid Eleve { get; private set; }

    public Guid AnneeScolaire { get; private set; }

    /// <summary>Clé de la photo de l'élève au moment de l'impression.</summary>
    public string Photo { get; private set; }

    /// <summary>Édition de la carte (1 à l'émission, +1 à chaque réédition), distincte de la version technique.</summary>
    public VersionCarte Edition { get; private set; }

    public JetonQr Jeton { get; private set; }

    public StatutCarte Statut { get; private set; }

    public static Result<CarteEleve> Emettre(EcoleId ecole, Guid eleve, Guid anneeScolaire, string photo, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (string.IsNullOrWhiteSpace(photo))
        {
            return CartesErrors.PhotoManquante;
        }

        var carte = new CarteEleve(CarteEleveId.Nouveau(), ecole.Value, eleve, anneeScolaire, photo.Trim());
        carte.Raise(new CarteEleveEmise(carte.Id, eleve, anneeScolaire, carte.Edition.Numero, temps.GetUtcNow()));
        return carte;
    }

    /// <summary>Carte perdue ou abîmée : nouvelle version, nouveau QR ; l'ancien QR ne passe plus.</summary>
    public Result Reemettre(string photo, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (Statut == StatutCarte.Revoquee)
        {
            return Result.Failure(CartesErrors.CarteRevoquee);
        }

        if (string.IsNullOrWhiteSpace(photo))
        {
            return Result.Failure(CartesErrors.PhotoManquante);
        }

        Photo = photo.Trim();
        Edition = Edition.Suivante();
        Jeton = JetonQr.Generer();
        Raise(new CarteEleveEmise(Id, Eleve, AnneeScolaire, Edition.Numero, temps.GetUtcNow()));
        return Result.Success();
    }

    /// <summary>Départ de l'élève : la carte ne vaut plus.</summary>
    public Result Revoquer()
    {
        if (Statut == StatutCarte.Revoquee)
        {
            return Result.Failure(CartesErrors.CarteRevoquee);
        }

        Statut = StatutCarte.Revoquee;
        return Result.Success();
    }

    public bool EstValide(string jeton) => Statut == StatutCarte.Active && Jeton.Correspond(jeton);
}
