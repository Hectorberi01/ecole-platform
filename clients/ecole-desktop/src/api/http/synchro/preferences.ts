import { passerelle } from '../passerelle';
import { identite, type Notification } from '../../../demo/identite';

const BASE = '/api/communication/v1/moi/preferences';

type Canal = 'push' | 'sms' | 'email';

interface PreferencesApi {
  langue: 'Francais' | 'Anglais' | 'Fon' | 'Yoruba';
  desinscriptions: Array<{ canal: 'Push' | 'Sms' | 'Email' | 'WhatsApp'; evenement: string | null }>;
}

const EVENEMENTS: Record<Notification['type'], string> = {
  absence: 'AbsenceSignalee',
  note: 'NotesPubliees',
  bulletin: 'BulletinPublie',
  echeance: 'EcheanceProche',
  paiement: 'PaiementRecu',
  transfert: 'EtapeTransfert',
};
const CANAUX: Record<Canal, 'Push' | 'Sms' | 'Email'> = { push: 'Push', sms: 'Sms', email: 'Email' };
const LANGUES: Record<string, PreferencesApi['langue']> = { fr: 'Francais', en: 'Anglais', fon: 'Fon' };
const LANGUE_DE: Record<PreferencesApi['langue'], string> = { Francais: 'fr', Anglais: 'en', Fon: 'fon', Yoruba: 'fr' };

/** Langue et canaux de l'utilisateur connecté : un canal est actif sauf désinscription (pour l'événement ou pour tous). */
export async function chargerPreferences() {
  const p = await passerelle.get<PreferencesApi>(BASE);
  const actif = (t: Notification['type'], c: Canal) => !p.desinscriptions.some((d) => d.canal === CANAUX[c] && (d.evenement === null || d.evenement === EVENEMENTS[t]));
  const canaux = Object.fromEntries(
    (Object.keys(EVENEMENTS) as Notification['type'][]).map((t) => [t, { push: actif(t, 'push'), sms: actif(t, 'sms'), email: actif(t, 'email') }]),
  ) as Record<Notification['type'], Record<Canal, boolean>>;
  identite.modifier((s) => ({ ...s, preferences: { langue: LANGUE_DE[p.langue], canaux } }));
}

export const preferencesHttp = {
  async changerLangue(langue: string) {
    await passerelle.put(BASE, { langue: LANGUES[langue] ?? 'Francais', choix: [] });
    await chargerPreferences();
  },

  /** Inverse l'état affiché du canal pour cet événement. */
  async basculerCanal(type: Notification['type'], canal: Canal) {
    const { langue, canaux } = identite.lire().preferences;
    await passerelle.put(BASE, { langue: LANGUES[langue] ?? 'Francais', choix: [{ canal: CANAUX[canal], evenement: EVENEMENTS[type], accepte: !canaux[type][canal] }] });
    await chargerPreferences();
  },
};
