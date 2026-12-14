import { passerelle } from '../passerelle';
import { communication, type Annonce, type Conversation, type Modele, type RendezVous } from '../../../demo/communication';
import { scolarite } from '../../../demo/scolarite';

const BASE = '/api/communication/v1';

interface ModeleApi {
  evenement: string;
  langue: 'Francais' | 'Anglais' | 'Fon' | 'Yoruba';
  texte: string;
  personnalise: boolean;
}

const EVENEMENTS: Record<string, string> = {
  EleveInscrit: 'Élève inscrit',
  AbsenceSignalee: 'Absence signalée',
  RetardSignale: 'Retard signalé',
  NotesPubliees: 'Notes publiées',
  BulletinPublie: 'Bulletin publié',
  PaiementRecu: 'Paiement reçu',
  EcheanceProche: 'Échéance proche',
  EcheanceEnRetard: 'Échéance en retard',
  EtapeTransfert: 'Étape de transfert',
  AnnoncePubliee: 'Annonce publiée',
  RendezVousConfirme: 'Rendez-vous confirmé',
  SanctionPrononcee: 'Sanction prononcée',
  PaiementEchoue: 'Paiement échoué',
  CreditsSmsBas: 'Crédits SMS bas',
  FactureSaasEmise: 'Facture plateforme émise',
  FactureSaasEnRetard: 'Facture plateforme en retard',
  BudgetDepasse: 'Budget dépassé',
  AccesAssistanceAccorde: 'Accès assistance accordé',
  RelanceImpaye: 'Relance d’impayé',
};
const LANGUES: Record<string, Modele['langue']> = { Francais: 'Français', Anglais: 'Anglais', Fon: 'Fon' };
const LANGUES_API: Record<Modele['langue'], string> = { Français: 'Francais', Anglais: 'Anglais', Fon: 'Fon' };

/** Variables : {{eleve}} côté serveur, {élève} dans l'éditeur du client. */
const versClient = (texte: string) => texte.replace(/\{\{eleve\}\}/g, '{élève}').replace(/\{\{ecole\}\}/g, '{école}').replace(/\{\{(\w+)\}\}/g, '{$1}');
const versServeur = (texte: string) => texte.replace(/\{élève\}/g, '{{eleve}}').replace(/\{école\}/g, '{{ecole}}').replace(/\{(\w+)\}/g, '{{$1}}');

/** Identifiant « Evenement|Langue » : l'événement API sert à l'enregistrement. */
export async function chargerModeles() {
  const modeles = await passerelle.get<ModeleApi[]>(`${BASE}/modeles`);
  communication.modifier((s) => ({
    ...s,
    modeles: modeles
      .filter((m) => m.langue in LANGUES)
      .map((m) => ({ id: `${m.evenement}|${m.langue}`, evenement: EVENEMENTS[m.evenement] ?? m.evenement, langue: LANGUES[m.langue], texte: versClient(m.texte) })),
  }));
}

interface ConversationApi {
  id: string;
  sujet: string;
  dernierMessage: string;
  dernierMessageLe: string;
  nonLus: number;
}

interface AnnonceApi {
  id: string;
  titre: string;
  corps: string;
  cible: 'Ecole' | 'Classes' | 'Parents' | 'Personnel';
  classes: string[];
  publieeLe: string;
}

interface RendezVousApi {
  id: string;
  demandeur: string | null;
  eleve: string | null;
  objet: string;
  debut: string;
  statut: 'Demande' | 'Confirme' | 'Refuse' | 'Annule';
  motif: string | null;
}

const PUBLICS: Record<AnnonceApi['cible'], Annonce['public']> = { Ecole: 'Toute l’école', Classes: 'Une classe', Parents: 'Toute l’école', Personnel: 'Le personnel' };
const CIBLES: Record<Annonce['public'], string> = { 'Toute l’école': 'Ecole', 'Une classe': 'Classes', 'Le personnel': 'Personnel' };
const JOURS = ['Dim.', 'Lun.', 'Mar.', 'Mer.', 'Jeu.', 'Ven.', 'Sam.'];
const deux = (n: number) => String(n).padStart(2, '0');
/** « Lun. 14/12 · 16:00 », comme les créneaux de l'écran. */
const creneau = (iso: string) => {
  const d = new Date(iso);
  return `${JOURS[d.getDay()]} ${deux(d.getDate())}/${deux(d.getMonth() + 1)} · ${deux(d.getHours())}:${deux(d.getMinutes())}`;
};

/** Mes conversations : le serveur donne le dernier message de chacune. */
async function chargerConversations() {
  const { elements } = await passerelle.page<ConversationApi>(`${BASE}/conversations?taille=100`);
  const conversations: Conversation[] = elements.map((c) => {
    const d = new Date(c.dernierMessageLe);
    return { id: c.id, avec: c.sujet, role: '', sujet: c.sujet, nonLus: c.nonLus, messages: [{ de: 'autre', texte: c.dernierMessage, heure: `${deux(d.getDate())}/${deux(d.getMonth() + 1)} ${deux(d.getHours())}:${deux(d.getMinutes())}` }] };
  });
  communication.modifier((s) => ({ ...s, conversations }));
}

async function chargerAnnonces() {
  const annonces = await passerelle.get<AnnonceApi[]>(`${BASE}/annonces`);
  const classes = scolarite.lire().classes;
  communication.modifier((s) => ({
    ...s,
    annonces: annonces.map((a) => ({
      id: a.id,
      titre: a.titre,
      texte: a.corps,
      public: PUBLICS[a.cible],
      ...(a.classes[0] ? { classe: classes.find((c) => c.id === a.classes[0])?.nom ?? '' } : {}),
      auteur: 'La direction',
      date: a.publieeLe.slice(0, 10),
    })),
  }));
}

async function chargerRendezVous() {
  const rdv = await passerelle.get<RendezVousApi[]>(`${BASE}/rendez-vous`);
  communication.modifier((s) => ({
    ...s,
    rendezVous: rdv
      .filter((r) => r.statut !== 'Annule')
      .map((r): RendezVous => ({
        id: r.id,
        demandeur: `${r.demandeur ?? 'Parent'}${r.eleve ? ` (parent de ${r.eleve})` : ''}`,
        objet: r.objet,
        creneaux: [creneau(r.debut)],
        ...(r.statut === 'Confirme' ? { choisi: creneau(r.debut) } : {}),
        statut: r.statut === 'Demande' ? 'demande' : r.statut === 'Confirme' ? 'accepte' : 'refuse',
        ...(r.motif ? { motifRefus: r.motif } : {}),
      })),
  }));
}

/** Parent : ses propres demandes seulement (filtrées par le serveur). */
const RENDEZ_VOUS = new Set(['fondateur', 'directeur', 'censeur', 'secretaire', 'parent']);
/** Familles : annonces de l'école, des parents et des classes de leurs élèves. */
const ANNONCES = new Set(['fondateur', 'directeur', 'censeur', 'secretaire', 'intendant', 'caissier', 'comptable', 'enseignant', 'surveillant', 'parent', 'eleve']);

/** Lectures autorisées par rôle (requêtes Communication). */
export async function chargerCommunication(role: string) {
  await Promise.all([
    role === 'fondateur' || role === 'directeur' ? chargerModeles() : null,
    ANNONCES.has(role) ? chargerAnnonces() : null,
    RENDEZ_VOUS.has(role) ? chargerRendezVous() : null,
    role !== 'caissier' ? chargerConversations() : null,
  ]);
}

/** Personnel qu'un parent peut rencontrer (Identité). */
export interface Interlocuteur {
  id: string;
  nom: string;
  role: string;
}

export const communicationHttp = {
  interlocuteurs: () => passerelle.get<Interlocuteur[]>('/api/identite/v1/utilisateurs/interlocuteurs'),

  /** Parents avec compte, par le nom de leur enfant (personnel de l'école). */
  rechercherParents: (q: string) =>
    passerelle.get<Array<{ utilisateurId: string; nom: string; eleveId: string; eleve: string }>>(`${BASE}/conversations/parents?q=${encodeURIComponent(q)}`),

  /** Nouvelle conversation avec un destinataire ; renvoie son identifiant. */
  async nouvelleConversation(destinataire: string, sujet: string, texte: string) {
    const id = await passerelle.post<string>(`${BASE}/conversations`, { sujet, destinataires: [destinataire], texte });
    await chargerConversations();
    return id;
  },

  /** Le serveur retient un seul créneau ; durée d'un entretien : 30 minutes. */
  async demanderRdv(interlocuteur: string, objet: string, debut: string, eleve?: string) {
    await passerelle.post(`${BASE}/rendez-vous`, { interlocuteur, objet, debut: new Date(debut).toISOString(), duree: '00:30:00', eleve: eleve ?? null });
    await chargerRendezVous();
  },

  async envoyer(id: string, texte: string) {
    await passerelle.post(`${BASE}/conversations/${id}/messages`, { texte });
    await chargerConversations();
  },

  /** Réservé au directeur et au censeur (PublierAnnonceCommand). */
  async publierAnnonce(a: Omit<Annonce, 'id' | 'date'>) {
    const classe = a.public === 'Une classe' ? scolarite.lire().classes.find((c) => c.nom === a.classe)?.id : undefined;
    await passerelle.post(`${BASE}/annonces`, { titre: a.titre, corps: a.texte, cible: CIBLES[a.public], classes: classe ? [classe] : null });
    await chargerAnnonces();
  },

  async repondreRdv(id: string, accepte: boolean, valeur: string) {
    await passerelle.post(`${BASE}/rendez-vous/${id}/reponse`, { accepte, motif: accepte ? null : valeur });
    await chargerRendezVous();
  },

  /** Réservé au directeur (ModifierModeleMessageCommand). */
  async enregistrerModele(m: Modele) {
    const evenement = m.id.split('|')[0];
    await passerelle.put(`${BASE}/modeles/${evenement}`, { langue: LANGUES_API[m.langue], contenu: versServeur(m.texte) });
    await chargerModeles();
  },
};
