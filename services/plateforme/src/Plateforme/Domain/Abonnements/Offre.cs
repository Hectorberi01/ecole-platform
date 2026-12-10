using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Plateforme.Domain.Abonnements;

/// <summary>Offre commerciale de HBA (ex. Essentiel, Premium). Retirée, elle n'accepte plus de souscription.</summary>
public sealed class Offre : AggregateRoot<OffreId>
{
#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private Offre()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private Offre(OffreId id, string nom, PrixParEleve prix, QuotaSmsInclus quotaSms)
        : base(id)
    {
        Nom = nom;
        Prix = prix;
        QuotaSms = quotaSms;
        EstProposee = true;
    }

    public string Nom { get; private set; }

    public PrixParEleve Prix { get; private set; }

    public QuotaSmsInclus QuotaSms { get; private set; }

    public bool EstProposee { get; private set; }

    public static Result<Offre> Creer(string nom, PrixParEleve prix, QuotaSmsInclus quotaSms)
    {
        ArgumentNullException.ThrowIfNull(prix);
        ArgumentNullException.ThrowIfNull(quotaSms);
        if (string.IsNullOrWhiteSpace(nom) || nom.Trim().Length > 60)
        {
            return AbonnementsErrors.NomOffreInvalide;
        }

        return new Offre(OffreId.Nouveau(), nom.Trim(), prix, quotaSms);
    }

    /// <summary>Le nouveau prix vaut pour les souscriptions et renouvellements suivants, pas pour les abonnements en cours.</summary>
    public void ChangerPrix(PrixParEleve prix)
    {
        ArgumentNullException.ThrowIfNull(prix);
        Prix = prix;
    }

    public void Retirer() => EstProposee = false;
}
