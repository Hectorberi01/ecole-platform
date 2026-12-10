using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Scolarite.Domain.Familles;
using Scolarite.Domain.Mobilite;

namespace Scolarite.Domain.Eleves;

/// <summary>Dossier d'un élève dans une école : état civil, photo, pièces jointes et tuteurs.</summary>
/// <remarks>Le parcours entre écoles est porté par IdentiteEleve (identifiant plateforme), pas par ce dossier.</remarks>
public sealed class Eleve : AggregateRoot<EleveId>, ITenantOwned
{
    public const int AgeMinimal = 2;
    public const int AgeMaximal = 30;
    public const int PiecesMaximum = 20;
    public const int TuteursMaximum = 4;

    private readonly List<PieceDossier> _pieces = [];
    private readonly List<LienTuteur> _tuteurs = [];

    /// <summary>EtatCivil est renseigné par la fabrique ou par la persistance (type possédé).</summary>
    private Eleve(EleveId id, Guid tenantId, IdentiteEleveId identiteEleveId, Matricule matricule, DateTimeOffset creeLe)
        : base(id)
    {
        TenantId = tenantId;
        IdentiteEleveId = identiteEleveId;
        Matricule = matricule;
        CreeLe = creeLe;
        EtatCivil = null!;
    }

    public Guid TenantId { get; private set; }

    /// <summary>Identité plateforme de l'élève (SC-07), partagée par toutes ses écoles.</summary>
    public IdentiteEleveId IdentiteEleveId { get; private set; }

    public Matricule Matricule { get; private set; }

    public EtatCivil EtatCivil { get; private set; }

    public PhotoRef? Photo { get; private set; }

    public DateTimeOffset CreeLe { get; private set; }

    /// <summary>Décision du conseil de fin d'année (passage ou redoublement) : réinscription à proposer.</summary>
    public PropositionReinscription? Reinscription { get; private set; }

    public IReadOnlyCollection<PieceDossier> Pieces => _pieces.AsReadOnly();

    public IReadOnlyCollection<LienTuteur> Tuteurs => _tuteurs.AsReadOnly();

    public LienTuteur? ContactPrincipal => _tuteurs.SingleOrDefault(t => t.EstContactPrincipal);

    public static Result<Eleve> Creer(EcoleId ecole, IdentiteEleveId identite, Matricule matricule, EtatCivil etatCivil, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(matricule);
        ArgumentNullException.ThrowIfNull(etatCivil);
        ArgumentNullException.ThrowIfNull(temps);
        var maintenant = temps.GetUtcNow();
        if (!AgeAdmis(etatCivil, maintenant))
        {
            return EleveErrors.AgeHorsLimites;
        }

        var eleve = new Eleve(
            EleveId.Nouveau(),
            ecole.Value,
            identite,
            matricule,
            maintenant)
        {
            EtatCivil = etatCivil,
        };

        eleve.Raise(
            new EleveCree(
                eleve.Id,
                eleve.TenantId,
                identite,
                matricule.Value,
                etatCivil.Nom,
                etatCivil.Prenoms,
                maintenant));

        return eleve;
    }

    public Result CorrigerEtatCivil(EtatCivil corrige, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(corrige);
        ArgumentNullException.ThrowIfNull(temps);
        var maintenant = temps.GetUtcNow();
        if (!AgeAdmis(corrige, maintenant))
        {
            return Result.Failure(EleveErrors.AgeHorsLimites);
        }

        if (corrige == EtatCivil)
        {
            return Result.Success();
        }

        EtatCivil = corrige;
        Raise(new EtatCivilCorrige(Id, corrige.Nom, corrige.Prenoms, maintenant));
        return Result.Success();
    }

    public void ProposerReinscription(bool redouble, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        Reinscription = new PropositionReinscription(redouble, temps.GetUtcNow());
    }

    public void ChangerPhoto(PhotoRef photo)
    {
        ArgumentNullException.ThrowIfNull(photo);
        Photo = photo;
    }

    public void RetirerPhoto() => Photo = null;

    public Result<PieceDossierId> AjouterPiece(string libelle, string fichier, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);

        if (string.IsNullOrWhiteSpace(libelle) || libelle.Trim().Length > PieceDossier.LongueurMaximaleLibelle)
        {
            return EleveErrors.LibellePieceInvalide;
        }

        if (!PhotoRef.EstCleValide(fichier))
        {
            return EleveErrors.ReferenceFichierInvalide;
        }

        if (_pieces.Count >= PiecesMaximum)
        {
            return EleveErrors.TropDePieces;
        }

        var piece = PieceDossier.Creer(libelle, fichier, temps.GetUtcNow());
        _pieces.Add(piece);
        return piece.Id;
    }

    public Result RetirerPiece(PieceDossierId piece)
    {
        var existante = _pieces.SingleOrDefault(p => p.Id == piece);
        if (existante is null)
        {
            return Result.Failure(EleveErrors.PieceIntrouvable);
        }

        _pieces.Remove(existante);
        return Result.Success();
    }

    /// <summary>Le premier tuteur rattaché devient le contact principal.</summary>
    public Result RattacherTuteur(TuteurId tuteur, LienFamilial lien, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (_tuteurs.Any(t => t.Id == tuteur))
        {
            return Result.Failure(EleveErrors.TuteurDejaRattache);
        }

        if (_tuteurs.Count >= TuteursMaximum)
        {
            return Result.Failure(EleveErrors.TropDeTuteurs);
        }

        var nouveau = LienTuteur.Creer(tuteur, lien);
        if (_tuteurs.Count == 0)
        {
            nouveau.DevenirContactPrincipal();
        }

        _tuteurs.Add(nouveau);
        Raise(new TuteurRattache(Id, tuteur, lien, temps.GetUtcNow()));
        return Result.Success();
    }

    /// <summary>Le contact principal ne se détache que s'il est le dernier tuteur.</summary>
    public Result DetacherTuteur(TuteurId tuteur, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        var lien = _tuteurs.SingleOrDefault(t => t.Id == tuteur);
        if (lien is null)
        {
            return Result.Failure(EleveErrors.TuteurNonRattache);
        }

        if (lien.EstContactPrincipal && _tuteurs.Count > 1)
        {
            return Result.Failure(EleveErrors.ContactPrincipalNonDetachable);
        }

        _tuteurs.Remove(lien);
        Raise(new TuteurDetache(Id, tuteur, temps.GetUtcNow()));
        return Result.Success();
    }

    public Result DesignerContactPrincipal(TuteurId tuteur)
    {
        var lien = _tuteurs.SingleOrDefault(t => t.Id == tuteur);
        if (lien is null)
        {
            return Result.Failure(EleveErrors.TuteurNonRattache);
        }

        ContactPrincipal?.CesserDEtreContactPrincipal();
        lien.DevenirContactPrincipal();
        return Result.Success();
    }

    private static bool AgeAdmis(EtatCivil etatCivil, DateTimeOffset maintenant) =>
        etatCivil.AgeAu(DateOnly.FromDateTime(maintenant.UtcDateTime)) is >= AgeMinimal and <= AgeMaximal;
}
