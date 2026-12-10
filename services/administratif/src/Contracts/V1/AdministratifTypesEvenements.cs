namespace Administratif.Contracts.V1;

/// <summary>Valeurs de l'en-tête event-type ; event-version vaut Version pour tous les événements V1.</summary>
public static class AdministratifTypesEvenements
{
    public const int Version = 1;

    public const string DocumentDelivre = "administratif.document-delivre";
    public const string DocumentAnnule = "administratif.document-annule";
    public const string CarteEleveEmise = "administratif.carte-eleve-emise";
    public const string CandidatsInscrits = "administratif.candidats-inscrits";
    public const string ResultatExamenEnregistre = "administratif.resultat-examen-enregistre";
    public const string DossierArchiveMisAJour = "administratif.dossier-archive-mis-a-jour";
}
