# Domaine Communication

Code : `services/communication/src/Communication/Domain/`. Tests : `services/communication/tests/Communication.Tests/Domain/`. Événements publiés : `services/communication/src/Contracts/V1/`.

Exigences couvertes : CO-01 (push avec repli sur SMS), CO-02 (modèles par événement et par langue), CO-03 (décompte des crédits SMS), CO-04 (messagerie, annonces, rendez-vous ; WhatsApp prévu dans l'énumération `Canal` mais jamais choisi).

Tous les agrégats appartiennent à une école (`ITenantOwned`).

## Glossaire

| Terme | Définition |
|---|---|
| Notification | Message à remettre à un destinataire, sur un ou plusieurs canaux successifs. |
| Canal | Push, SMS, e-mail ; WhatsApp au lot suivant. |
| Tentative d'envoi | Essai sur un canal, réussi ou non (erreur du fournisseur). |
| Modèle de message | Texte type d'une école pour un événement et une langue, avec des variables `{{nom}}`. |
| Segment SMS | Unité facturée : 160 caractères GSM-7 (153 si plusieurs), 70 en Unicode (67 si plusieurs). |
| Préférences | Langue et canaux refusés par un utilisateur. |
| Conversation | Échange parent ↔ école entre participants. |
| Annonce | Information publiée à toute l'école, à des classes, aux parents ou au personnel. |
| Quota SMS | Segments que l'école peut encore envoyer. |

## Agrégats et invariants

### Notifications

**Notification** (`NotificationId`), entité **TentativeEnvoi**, VO `Destinataire`, `VariablesMessage`
- Destinataire joignable par au moins un moyen (application, téléphone, e-mail) ; contenu non vide.
- Un succès la clôt (Envoyee) ; un échec la laisse en attente pour un repli ; 4 tentatives au plus, puis Echouee.
- Une notification traitée ne change plus.

Service de domaine **SelecteurCanal** : Push, puis SMS, puis e-mail ; saute un canal déjà en échec, non joignable, refusé dans les préférences, ou le SMS sans quota. Ne propose rien quand tout est épuisé : la notification est alors abandonnée.

### Modeles

**ModeleMessage** (`ModeleMessageId`), VO `ContenuModele`, `NombreSegmentsSms`
- Contenu de 1 à 1000 caractères ; variables `{{minuscules_chiffres_}}` bien formées.
- Rendre exige une valeur pour chaque variable ; chaque modification change la version.
- Les accents courants (é, è, à, ù, É, Ç) restent en GSM-7 ; ê, ç, emoji passent en Unicode.

### Preferences

**PreferencesContact** (`PreferencesContactId`), entité **Desinscription**
- Désinscription par canal, pour un événement ou pour tous ; pas de doublon.
- Le code de connexion (OTP) passe toujours.

### Messagerie

**Conversation** (`ConversationId`), entités **Participant** et **Message**
- Au moins deux participants ; seuls eux écrivent ; message de 1 à 2000 caractères.
- Statut de lecture par participant ; l'auteur a lu son propre message.

### Annonces

**Annonce** (`AnnonceId`), VO `CibleAnnonce`
- Titre de 3 à 120 caractères ; une cible « Classes » liste au moins une classe, les autres aucune ; publiée, l'annonce ne change plus.

**RendezVous** (`RendezVousId`), VO `CreneauRendezVous`
- 10 à 120 minutes ; créneau futur ; pas avec soi-même ; annulable avant le début.

### Quotas

**QuotaSms** (`QuotaSmsId`), VO `SoldeSms`
- Le solde ne devient jamais négatif ; `QuotaSmsEpuise` à zéro ou sur un envoi refusé.

## Machines à états

```mermaid
stateDiagram-v2
    direction LR
    state "Notification" as N {
        [*] --> EnAttente : Creer
        EnAttente --> EnAttente : EnregistrerEchec (repli)
        EnAttente --> Envoyee : EnregistrerSucces
        EnAttente --> Echouee : 4e échec / Abandonner
    }
    state "RendezVous" as R {
        [*] --> Demande : Demander
        Demande --> Confirme : Confirmer
        Demande --> Refuse : Refuser
        Demande --> Annule : Annuler (avant le début)
        Confirme --> Annule : Annuler (avant le début)
    }
```

## Événements

| Agrégat | Événements (domaine et contrat V1) | Topic |
|---|---|---|
| Notification | `NotificationEnvoyee` (avec segments SMS), `NotificationEchouee` | `communication.notification.v1` |
| ModeleMessage | `ModeleMessageModifie` | `communication.modele-message.v1` |
| PreferencesContact | `PreferencesModifiees` | `communication.preferences.v1` |
| Conversation | `MessageEnvoye` | `communication.conversation.v1` |
| Annonce | `AnnoncePubliee` | `communication.annonce.v1` |
| RendezVous | `RendezVousConfirme` | `communication.rendez-vous.v1` |
| QuotaSms | `QuotaSmsEpuise` | `communication.quota-sms.v1` |

Les contrats ne portent ni texte de message, ni téléphone.

## Hypothèses

- Le quota est crédité à la réception de `CreditsSmsAchetes` (Plateforme) ; le décompte se fait à l'envoi d'un SMS.
- Les OTP d'Identite passent par Communication (événement `CodeOtp`), sans désinscription possible.
- La langue d'un message suit les préférences du destinataire ; à défaut, le français.

## Questions ouvertes

- Faut-il un repli WhatsApp avant le SMS au lot suivant (moins cher) ?
- Combien de tentatives par canal (aujourd'hui 4 au total) et quel délai entre deux ?
- Les messages de la messagerie doivent-ils être modérés ou archivés pour la direction ?
