import { creerStore, nouvelId } from './store';

export interface Message {
  de: 'moi' | 'autre';
  texte: string;
  heure: string;
  piece?: string;
}

export interface Conversation {
  id: string;
  avec: string;
  role: string;
  sujet: string;
  messages: Message[];
  nonLus: number;
}

export interface Annonce {
  id: string;
  titre: string;
  texte: string;
  public: 'Toute l’école' | 'Une classe' | 'Le personnel';
  classe?: string;
  auteur: string;
  date: string;
}

export interface RendezVous {
  id: string;
  demandeur: string;
  objet: string;
  creneaux: string[];
  choisi?: string;
  statut: 'demande' | 'accepte' | 'refuse';
  motifRefus?: string;
}

export interface Modele {
  id: string;
  evenement: string;
  langue: 'Français' | 'Fon' | 'Anglais';
  texte: string;
}

export const VARIABLES = ['{élève}', '{classe}', '{montant}', '{date}', '{école}'];

export const communication = creerStore({
  conversations: [
    {
      id: 'cv1',
      avec: 'Hermann Djossou',
      role: 'Parent de Christelle Djossou (4e A)',
      sujet: 'Arrivée de Christelle',
      nonLus: 2,
      messages: [
        { de: 'autre', texte: 'Bonjour, Christelle commence lundi. Faut-il acheter la tenue avant ?', heure: '09/12 18:04' },
        { de: 'moi', texte: 'Bonjour M. Djossou, oui, la tenue est disponible à l’économat (15 000 FCFA).', heure: '09/12 18:30' },
        { de: 'autre', texte: 'Merci. Et les manuels de 4e ?', heure: '10/12 07:12' },
        { de: 'autre', texte: 'J’ai aussi envoyé le bulletin de l’ancienne école.', heure: '10/12 07:13', piece: 'bulletin-ceg-godomey.pdf' },
      ],
    },
    {
      id: 'cv2',
      avec: 'Afiavi Dossou',
      role: 'Enseignante · SVT',
      sujet: 'Sortie pédagogique',
      nonLus: 0,
      messages: [
        { de: 'autre', texte: 'Pouvons-nous valider la sortie au jardin botanique pour la Tle D ?', heure: '08/12 11:20' },
        { de: 'moi', texte: 'Oui, envoyez la liste des accompagnateurs.', heure: '08/12 12:02' },
      ],
    },
    {
      id: 'cv3',
      avec: 'Grâce Akakpo',
      role: 'Parent de Grâce Akakpo (CM2 B)',
      sujet: 'Paiement Mobile Money',
      nonLus: 1,
      messages: [{ de: 'autre', texte: 'J’ai payé ce matin par MoMo, le reçu est bien arrivé. Merci.', heure: '10/12 09:30' }],
    },
  ] as Conversation[],
  annonces: [
    { id: 'an1', titre: 'Fêtes de fin d’année', texte: 'Les cours s’arrêtent le vendredi 18 décembre à 12 h. Reprise le lundi 4 janvier 2027.', public: 'Toute l’école', auteur: 'La direction', date: '2026-12-08' },
    { id: 'an2', titre: 'Conseils de classe du 1er trimestre', texte: 'Les conseils se tiennent du 14 au 17 décembre. Présence des professeurs principaux obligatoire.', public: 'Le personnel', auteur: 'Le censeur', date: '2026-12-07' },
    { id: 'an3', titre: 'Sortie pédagogique — Tle D', texte: 'Visite du jardin botanique de Porto-Novo le 16 décembre. Autorisation parentale à rendre avant le 14.', public: 'Une classe', classe: 'Tle D', auteur: 'Afiavi Dossou', date: '2026-12-05' },
  ] as Annonce[],
  rendezVous: [
    { id: 'rv1', demandeur: 'Hermann Djossou (parent de Christelle, 4e A)', objet: 'Intégration après transfert', creneaux: ['Lun. 14/12 · 16:00', 'Mar. 15/12 · 17:00'], statut: 'demande' },
    { id: 'rv2', demandeur: 'Mariette Bello (parent de Rachidatou, 3e A)', objet: 'Résultats en mathématiques', creneaux: ['Ven. 11/12 · 15:30', 'Lun. 14/12 · 12:00'], statut: 'demande' },
    { id: 'rv3', demandeur: 'Fiacre Tossou (parent d’Ulrich, 3e A)', objet: 'Orientation après le BEPC', creneaux: ['Jeu. 03/12 · 16:00'], choisi: 'Jeu. 03/12 · 16:00', statut: 'accepte' },
  ] as RendezVous[],
  modeles: [
    { id: 'mo1', evenement: 'Absence', langue: 'Français', texte: '{école} : {élève} ({classe}) est absent(e) ce {date}. Merci de justifier l’absence dans l’application.' },
    { id: 'mo2', evenement: 'Absence', langue: 'Fon', texte: '{école} : {élève} ({classe}) ma wá azɔmɛ ɖò {date}.' },
    { id: 'mo3', evenement: 'Retard de paiement', langue: 'Français', texte: '{école} : une échéance de {montant} pour {élève} est en retard depuis le {date}. Payez par MoMo, Moov ou à la caisse.' },
    { id: 'mo4', evenement: 'Bulletin publié', langue: 'Français', texte: '{école} : le bulletin du trimestre de {élève} est disponible dans l’application.' },
    { id: 'mo5', evenement: 'Paiement reçu', langue: 'Français', texte: '{école} : paiement de {montant} reçu pour {élève}. Merci.' },
    { id: 'mo6', evenement: 'Bulletin publié', langue: 'Anglais', texte: '{école}: {élève}’s term report is now available in the app.' },
  ] as Modele[],
});

const heure = () => {
  const d = new Date();
  return `10/12 ${String(d.getHours()).padStart(2, '0')}:${String(d.getMinutes()).padStart(2, '0')}`;
};

export const actionsCommunication = {
  envoyer(id: string, texte: string, piece?: string) {
    communication.modifier((s) => ({ ...s, conversations: s.conversations.map((c) => (c.id === id ? { ...c, messages: [...c.messages, { de: 'moi', texte, heure: heure(), piece }] } : c)) }));
  },
  lire(id: string) {
    communication.modifier((s) => ({ ...s, conversations: s.conversations.map((c) => (c.id === id ? { ...c, nonLus: 0 } : c)) }));
  },
  nouvelle(avec: string, role: string, sujet: string, texte: string) {
    const id = nouvelId('cv');
    communication.modifier((s) => ({ ...s, conversations: [{ id, avec, role, sujet, nonLus: 0, messages: [{ de: 'moi', texte, heure: heure() }] }, ...s.conversations] }));
    return id;
  },
  publierAnnonce(a: Omit<Annonce, 'id' | 'date'>) {
    communication.modifier((s) => ({ ...s, annonces: [{ ...a, id: nouvelId('an'), date: '2026-12-10' }, ...s.annonces] }));
  },
  repondreRdv(id: string, accepte: boolean, valeur: string) {
    communication.modifier((s) => ({
      ...s,
      rendezVous: s.rendezVous.map((r) => (r.id === id ? (accepte ? { ...r, statut: 'accepte', choisi: valeur } : { ...r, statut: 'refuse', motifRefus: valeur }) : r)),
    }));
  },
  demanderRdv(r: Omit<RendezVous, 'id' | 'statut'>) {
    communication.modifier((s) => ({ ...s, rendezVous: [{ ...r, id: nouvelId('rv'), statut: 'demande' }, ...s.rendezVous] }));
  },
  enregistrerModele(m: Modele) {
    communication.modifier((s) => ({ ...s, modeles: s.modeles.some((x) => x.id === m.id) ? s.modeles.map((x) => (x.id === m.id ? m : x)) : [...s.modeles, m] }));
  },
};
