using BuildingBlocks.Domain;

namespace Plateforme.Domain.FacturationSaas;

/// <summary>Élèves inscrits dans une école pour une année scolaire : base de la facture annuelle. Un élève ne compte qu'une fois.</summary>
public sealed class EffectifFacture : AggregateRoot<EffectifFactureId>
{
    private readonly List<Guid> _eleves = [];
    private readonly List<Guid> _retires = [];

    private EffectifFacture(EffectifFactureId id, EcoleId ecole, Guid anneeScolaire, DateTimeOffset ouvertLe)
        : base(id)
    {
        Ecole = ecole;
        AnneeScolaire = anneeScolaire;
        OuvertLe = ouvertLe;
    }

    public EcoleId Ecole { get; private set; }

    public Guid AnneeScolaire { get; private set; }

    public DateTimeOffset OuvertLe { get; private set; }

    public IReadOnlyCollection<Guid> Eleves => _eleves.AsReadOnly();

    /// <summary>Élèves retirés par transfert : le rapprochement ne les rajoute pas.</summary>
    public IReadOnlyCollection<Guid> Retires => _retires.AsReadOnly();

    public int Nombre => _eleves.Count;

    public static EffectifFacture Ouvrir(EcoleId ecole, Guid anneeScolaire, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        return new EffectifFacture(EffectifFactureId.Nouveau(), ecole, anneeScolaire, temps.GetUtcNow());
    }

    /// <summary>Faux si l'élève était déjà compté.</summary>
    public bool Ajouter(Guid eleve)
    {
        if (_eleves.Contains(eleve))
        {
            return false;
        }

        _eleves.Add(eleve);
        _retires.Remove(eleve);
        return true;
    }

    /// <summary>Élève parti par transfert avant la facture : facturé à l'école qui l'accueille.</summary>
    public bool Retirer(Guid eleve)
    {
        if (!_retires.Contains(eleve))
        {
            _retires.Add(eleve);
        }

        return _eleves.Remove(eleve);
    }

    /// <summary>
    /// Aligne l'effectif sur l'instantané de Scolarité : ajoute les facturables manquants (EleveInscrit perdu),
    /// retire les transférés encore comptés (EleveTransfere perdu). Ne retire jamais un élève absent de l'instantané :
    /// il peut avoir été inscrit après celui-ci ; il est seulement compté comme inexpliqué.
    /// </summary>
    public Rapprochement Rapprocher(IReadOnlyCollection<Guid> facturables, IReadOnlyCollection<Guid> transferes)
    {
        ArgumentNullException.ThrowIfNull(facturables);
        ArgumentNullException.ThrowIfNull(transferes);

        var ajoutes = 0;
        foreach (var eleve in facturables.Where(e => !_eleves.Contains(e) && !_retires.Contains(e)).ToList())
        {
            _eleves.Add(eleve);
            ajoutes++;
        }

        var retires = transferes.Count(Retirer);
        var attendus = facturables.ToHashSet();
        return new Rapprochement(ajoutes, retires, _eleves.Count(e => !attendus.Contains(e)));
    }
}
