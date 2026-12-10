namespace Scolarite.Contracts.V1;

/// <summary>Valeurs de l'en-tête event-type ; event-version vaut Version pour tous les événements V1.</summary>
public static class ScolariteTypesEvenements
{
    public const int Version = 1;

    public const string EleveCree = "scolarite.eleve-cree";
    public const string EtatCivilCorrige = "scolarite.etat-civil-corrige";
    public const string TuteurRattache = "scolarite.tuteur-rattache";
    public const string TuteurDetache = "scolarite.tuteur-detache";
    public const string InscriptionDemandee = "scolarite.inscription-demandee";
    public const string EleveInscrit = "scolarite.eleve-inscrit";
    public const string EleveReinscrit = "scolarite.eleve-reinscrit";
    public const string InscriptionAnnulee = "scolarite.inscription-annulee";
    public const string InscriptionTransferee = "scolarite.inscription-transferee";
    public const string EleveChangeDeClasse = "scolarite.eleve-change-de-classe";
    public const string ClasseCreee = "scolarite.classe-creee";
    public const string ClasseFermee = "scolarite.classe-fermee";
    public const string AnneeScolaireOuverte = "scolarite.annee-scolaire-ouverte";
    public const string AnneeScolaireCloturee = "scolarite.annee-scolaire-cloturee";
    public const string TransfertDemande = "scolarite.transfert-demande";
    public const string TransfertConsenti = "scolarite.transfert-consenti";
    public const string TransfertAccepte = "scolarite.transfert-accepte";
    public const string TransfertDiffere = "scolarite.transfert-differe";
    public const string EleveLibere = "scolarite.eleve-libere";
    public const string DossierTransfere = "scolarite.dossier-transfere";
    public const string EleveTransfere = "scolarite.eleve-transfere";
    public const string EleveAccueilliParTransfert = "scolarite.eleve-accueilli-par-transfert";
    public const string TransfertAnnule = "scolarite.transfert-annule";
    public const string EffectifConstate = "scolarite.effectif-constate";
}
