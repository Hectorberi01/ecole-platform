# Communication — couche Application

## Commandes

| Cas d'usage | Qui | Notes |
|---|---|---|
| EnvoyerNotification | fondateur, directeur, système | Modèle de l'école (langue du destinataire, puis français) ou modèle par défaut. Canal : push, SMS (si quota), e-mail ; un canal en échec passe au suivant ; sinon abandon. |
| ModifierModeleMessage | fondateur, directeur | Crée ou modifie le texte d'un événement pour une langue. |
| ModifierPreferences | tout utilisateur connecté | Langue ; désinscription ou réinscription par canal et événement. |
| EnvoyerMessage | personnel, parent | Ouvre une conversation ou y répond. Destinataires de l'école seulement : un parent écrit au personnel (liste lue chez Identité), le personnel au personnel et aux parents des élèves. |
| PublierAnnonce | fondateur, directeur, censeur | Rédigée et publiée d'un coup. |
| DemanderRendezVous / RepondreRendezVous | personnel, parent / l'interlocuteur | Motif obligatoire pour un refus. |
| CrediterQuotaSms (interne) | CreditsSmsAchetes, AbonnementActive | |

## Requêtes

MesConversations (non lus compris), MesNotifications : utilisateur connecté, paginées.

## Événements entrants

| Événement | Effet |
|---|---|
| OtpDemande | SMS au numéro, hors quota de l'école. |
| AbsenceSignalee, SanctionPrononcee, BulletinPublie, EcheanceEnRetard, PaiementRecu, EleveTransfere | Une notification par parent de l'élève. |
| NotesPubliees | Une notification par parent de la classe. |
| CreditsSmsAchetes, AbonnementActive | Quota SMS crédité. |

## Ports

Dépôts (`IModeleMessageRepository`, `INotificationRepository`, `IPreferencesRepository`, `IQuotaSmsRepository`, `IConversationRepository`, `IAnnonceRepository`, `IRendezVousRepository`), `IAnnuaireContacts`, `IFournisseurSms`, `IFournisseurWhatsApp`, `IFournisseurPush`, `IFournisseurEmail` (tous `IFournisseurCanal`), `ILecteurCommunication`.

## Hypothèses et questions ouvertes

- L'envoi se fait dans la commande ; à terme, un envoi différé (file) évitera d'attendre le fournisseur dans la transaction.
- Le contenu d'un OTP est conservé dans la notification : à masquer ou purger rapidement.
- WhatsApp n'est pas encore dans l'ordre des canaux du domaine.
- Le quota inclus est crédité à l'activation ; le rechargement mensuel reste à planifier.
- Les étapes de transfert autres qu'`EleveTransfere` ne portent pas l'élève : les contrats devront l'ajouter pour prévenir les parents.
- `IAnnuaireContacts` : copie locale (comptes d'Identite, liens parent-élève de Scolarite) à construire dans l'infrastructure.
