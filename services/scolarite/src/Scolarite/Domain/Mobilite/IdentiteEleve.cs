using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Scolarite.Domain.Eleves;

namespace Scolarite.Domain.Mobilite;

/// <summary>Identité de l'élève à l'échelle de la plateforme (PAS un tenant) : identifiant commun et parcours dans les écoles.</summary>
/// <remarks>Chaque école garde son propre dossier Eleve et son matricule ; l'historique d'une école quittée reste en lecture seule.</remarks>
public sealed class IdentiteEleve : AggregateRoot<IdentiteEleveId>
{
    private readonly List<EcoleFrequentee> _ecoles = [];
    private readonly List<EmpreinteDedoublonnage> _empreintes = [];

    private IdentiteEleve(IdentiteEleveId id, IdentifiantElevePlateforme identifiant, DateTimeOffset creeeLe)
        : base(id)
    {
        Identifiant = identifiant;
        CreeeLe = creeeLe;
    }

    public IdentifiantElevePlateforme Identifiant { get; private set; }

    public DateTimeOffset CreeeLe { get; private set; }

    public IReadOnlyCollection<EcoleFrequentee> Ecoles => _ecoles.AsReadOnly();

    public IReadOnlyCollection<EmpreinteDedoublonnage> Empreintes => _empreintes.AsReadOnly();

    public EcoleFrequentee? EcoleActuelle => _ecoles.SingleOrDefault(e => e.EstEnCours);

    /// <summary>Nouvel élève sur la plateforme. La première école est enregistrée ensuite par EnregistrerArrivee, une fois le dossier Eleve créé.</summary>
    public static IdentiteEleve Creer(IdentifiantElevePlateforme identifiant, EmpreinteDedoublonnage? empreinte, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(identifiant);
        ArgumentNullException.ThrowIfNull(temps);
        var identite = new IdentiteEleve(IdentiteEleveId.Nouveau(), identifiant, temps.GetUtcNow());
        if (empreinte is not null)
        {
            identite._empreintes.Add(empreinte);
        }

        return identite;
    }

    public void AjouterEmpreinte(EmpreinteDedoublonnage empreinte)
    {
        ArgumentNullException.ThrowIfNull(empreinte);
        if (!_empreintes.Contains(empreinte))
        {
            _empreintes.Add(empreinte);
        }
    }

    public Result EnregistrerDepart(EcoleId ecole, DateOnly depart)
    {
        var actuelle = EcoleActuelle;
        if (actuelle is null || actuelle.Ecole != ecole)
        {
            return Result.Failure(IdentiteEleveErrors.EcoleNonEnCours);
        }

        if (depart < actuelle.Arrivee)
        {
            return Result.Failure(IdentiteEleveErrors.DateIncoherente);
        }

        actuelle.Terminer(depart);
        return Result.Success();
    }

    /// <summary>Arrivée dans une nouvelle école, ou retour dans une école déjà fréquentée : même identité, historique conservé.</summary>
    public Result EnregistrerArrivee(EcoleId ecole, EleveId eleve, DateOnly arrivee)
    {
        if (EcoleActuelle is not null)
        {
            return Result.Failure(IdentiteEleveErrors.DejaScolarise);
        }

        if (_ecoles.Any(e => e.Depart > arrivee))
        {
            return Result.Failure(IdentiteEleveErrors.DateIncoherente);
        }

        _ecoles.Add(EcoleFrequentee.Commencer(ecole, eleve, arrivee));
        return Result.Success();
    }
}
