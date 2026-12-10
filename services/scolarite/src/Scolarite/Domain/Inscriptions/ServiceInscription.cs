using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Scolarite.Domain.Eleves;
using Scolarite.Domain.Referentiel;

namespace Scolarite.Domain.Inscriptions;

/// <summary>Service de domaine : règles d'inscription qui croisent élève, année scolaire, classe et effectif.</summary>
public static class ServiceInscription
{
    /// <summary>
    /// Le type est déduit : réinscription si l'élève a déjà été inscrit une autre année dans l'école, transfert s'il arrive d'une autre école.
    /// inscriptionsDeLEleve : toutes ses inscriptions dans l'école. effectifEnCours : inscriptions demandées ou validées dans la classe.
    /// </summary>
    public static Result<Inscription> Demander(
        Eleve eleve,
        AnneeScolaire annee,
        Classe classe,
        IReadOnlyCollection<Inscription> inscriptionsDeLEleve,
        int effectifEnCours,
        bool arriveParTransfert,
        TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(eleve);
        ArgumentNullException.ThrowIfNull(annee);
        ArgumentNullException.ThrowIfNull(classe);
        ArgumentNullException.ThrowIfNull(inscriptionsDeLEleve);
        if (eleve.TenantId != annee.TenantId || eleve.TenantId != classe.TenantId)
        {
            throw new ArgumentException("L'élève, l'année et la classe doivent appartenir à la même école.");
        }

        if (inscriptionsDeLEleve.Any(i => i.EleveId != eleve.Id))
        {
            throw new ArgumentException("Les inscriptions fournies doivent être celles de l'élève.", nameof(inscriptionsDeLEleve));
        }

        var verification = VerifierPlace(annee, classe, effectifEnCours);
        if (verification.IsFailure)
        {
            return verification.Error;
        }

        if (inscriptionsDeLEleve.Any(i => i.AnneeScolaireId == annee.Id && i.EstEnCours))
        {
            return InscriptionErrors.DejaInscritCetteAnnee;
        }

        var dejaScolarise = inscriptionsDeLEleve.Any(i => i.AnneeScolaireId != annee.Id && i.Statut is StatutInscription.Validee or StatutInscription.Transferee);
        if (arriveParTransfert && dejaScolarise)
        {
            return InscriptionErrors.TransfertDUnEleveDeLEcole;
        }

        var type = arriveParTransfert ? TypeInscription.Transfert : dejaScolarise ? TypeInscription.Reinscription : TypeInscription.Nouvelle;
        return Inscription.Demander(new EcoleId(eleve.TenantId), eleve.Id, annee.Id, classe.Id, type, temps);
    }

    /// <summary>effectifEnCours : inscriptions demandées ou validées dans la nouvelle classe.</summary>
    public static Result ChangerDeClasse(Inscription inscription, AnneeScolaire annee, Classe nouvelleClasse, int effectifEnCours, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(inscription);
        ArgumentNullException.ThrowIfNull(annee);
        ArgumentNullException.ThrowIfNull(nouvelleClasse);
        if (annee.Id != inscription.AnneeScolaireId)
        {
            throw new ArgumentException("L'année doit être celle de l'inscription.", nameof(annee));
        }

        var verification = VerifierPlace(annee, nouvelleClasse, effectifEnCours);
        return verification.IsFailure ? verification : inscription.ChangerDeClasse(nouvelleClasse.Id, temps);
    }

    private static Result VerifierPlace(AnneeScolaire annee, Classe classe, int effectifEnCours)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(effectifEnCours);
        if (annee.Statut == StatutAnnee.Cloturee)
        {
            return Result.Failure(InscriptionErrors.AnneeCloturee);
        }

        if (classe.AnneeScolaireId != annee.Id)
        {
            return Result.Failure(InscriptionErrors.ClasseHorsAnnee);
        }

        if (!classe.EstOuverte)
        {
            return Result.Failure(InscriptionErrors.ClasseFermee);
        }

        return classe.PlacesDisponibles(effectifEnCours) == 0 ? Result.Failure(InscriptionErrors.ClassePleine) : Result.Success();
    }
}
