namespace Communication.Domain.Modeles;

/// <summary>Événement métier qui déclenche un message ; un modèle par événement et par langue (CO-02).</summary>
public enum EvenementDeclencheur
{
    CodeOtp,
    EleveInscrit,
    AbsenceSignalee,
    RetardSignale,
    NotesPubliees,
    BulletinPublie,
    PaiementRecu,
    EcheanceProche,
    EcheanceEnRetard,
    EtapeTransfert,
    AnnoncePubliee,
    RendezVousConfirme,
    SanctionPrononcee,
    PaiementEchoue,
    CreditsSmsBas,
    FactureSaasEmise,
    FactureSaasEnRetard,
    BudgetDepasse,
    AccesAssistanceAccorde,
    ReinitialisationMotDePasse,
    RelanceImpaye,
}
