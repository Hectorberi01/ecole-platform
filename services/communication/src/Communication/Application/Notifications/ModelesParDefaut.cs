using Communication.Domain.Modeles;

namespace Communication.Application.Notifications;

/// <summary>Textes utilisés quand l'école n'a pas personnalisé le modèle (français).</summary>
public static class ModelesParDefaut
{
    public static string Pour(EvenementDeclencheur evenement) => evenement switch
    {
        EvenementDeclencheur.CodeOtp => "Votre code de connexion : {{code}}. Il expire dans 5 minutes. Ne le communiquez à personne.",
        EvenementDeclencheur.EleveInscrit => "{{eleve}} est inscrit(e). Bienvenue !",
        EvenementDeclencheur.AbsenceSignalee => "{{eleve}} est absent(e) le {{date}}. Merci de justifier l'absence dans l'application.",
        EvenementDeclencheur.RetardSignale => "{{eleve}} est arrivé(e) en retard le {{date}}.",
        EvenementDeclencheur.NotesPubliees => "Nouvelles notes de {{matiere}} disponibles pour {{eleve}}.",
        EvenementDeclencheur.BulletinPublie => "Le bulletin de {{eleve}} est disponible dans l'application.",
        EvenementDeclencheur.PaiementRecu => "Paiement de {{montant}} reçu pour {{eleve}}. Reçu n° {{recu}}.",
        EvenementDeclencheur.EcheanceProche => "Échéance de {{montant}} pour {{eleve}} le {{date}}.",
        EvenementDeclencheur.EcheanceEnRetard => "Échéance de {{eleve}} en retard : reste {{montant}} depuis le {{date}}.",
        EvenementDeclencheur.RelanceImpaye => "Rappel : la scolarité de {{eleve}} reste impayée ({{montant}} depuis le {{date}}). Merci de régler à la caisse ou par Mobile Money.",
        EvenementDeclencheur.EtapeTransfert => "Transfert de {{eleve}} : {{etape}}.",
        EvenementDeclencheur.AnnoncePubliee => "Nouvelle annonce de l'école : {{titre}}.",
        EvenementDeclencheur.RendezVousConfirme => "Rendez-vous confirmé le {{date}}.",
        EvenementDeclencheur.SanctionPrononcee => "Une sanction ({{sanction}}) a été prononcée pour {{eleve}} à partir du {{date}}. Détails dans l'application.",
        EvenementDeclencheur.PaiementEchoue => "Le paiement Mobile Money pour {{eleve}} n'a pas abouti ({{raison}}). Vous pouvez réessayer depuis l'application.",
        EvenementDeclencheur.CreditsSmsBas => "Crédits SMS de l'école presque épuisés : il en reste {{solde}}. Rechargez-les depuis l'espace direction.",
        EvenementDeclencheur.FactureSaasEmise => "Facture {{numero}} de la plateforme : {{montant}}, à régler avant le {{date}}.",
        EvenementDeclencheur.FactureSaasEnRetard => "Facture de la plateforme en retard : reste {{montant}}. Réglez-la pour éviter la suspension du service.",
        EvenementDeclencheur.BudgetDepasse => "Budget « {{categorie}} » dépassé : {{consomme}} engagés pour un plafond de {{plafond}}.",
        EvenementDeclencheur.ReinitialisationMotDePasse => "Code pour choisir un nouveau mot de passe : {{code}}. Il expire dans 15 minutes. Si vous n'avez rien demandé, ignorez ce message.",
        EvenementDeclencheur.AccesAssistanceAccorde => "Le support de la plateforme a un accès temporaire aux données de l'école, jusqu'au {{fin}}, pour traiter votre demande.",
        _ => throw new ArgumentOutOfRangeException(nameof(evenement), evenement, null),
    };
}
