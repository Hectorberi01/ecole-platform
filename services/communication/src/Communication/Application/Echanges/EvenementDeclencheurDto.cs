namespace Communication.Application.Echanges;

/// <summary>Valeurs de EvenementDeclencheur acceptées par l'API. Traduites vers le domaine par <see cref="ConversionsEchanges"/> : renommer une valeur du domaine ne change pas le contrat HTTP.</summary>
public enum EvenementDeclencheurDto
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
