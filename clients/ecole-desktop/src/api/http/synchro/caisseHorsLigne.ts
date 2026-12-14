import { finance, type Imputation, type Recu, type Tranche } from '../../../demo/finance';
import { creerStore } from '../../../demo/store';
import { auth } from '../authentification';
import { ErreurApi } from '../erreurs';
import { passerelle } from '../passerelle';
import { estErreurReseau } from '../reseau';

/** Encaissement en espèces saisi sans connexion, rejoué avec la même clé d'idempotence. */
export interface EncaissementEnAttente {
  cle: string;
  saisieLe: string;
  ecoleId: string;
  utilisateurId: string;
  caissier: string;
  eleveId: string;
  echeancierId: string;
  montant: number;
  numeroProvisoire: string;
  erreur?: string;
}

interface EtatFile {
  attente: EncaissementEnAttente[];
  /** Numéro provisoire vers numéro définitif, pour la session en cours. */
  remplaces: Record<string, string>;
  enCours: boolean;
}

const CLE = 'ecole.caisse.attente';
const CLE_COMPTEUR = 'ecole.caisse.provisoire';

function lireStockage(): EncaissementEnAttente[] {
  try {
    const v = localStorage.getItem(CLE);
    return v ? (JSON.parse(v) as EncaissementEnAttente[]) : [];
  } catch {
    return [];
  }
}

export const fileCaisse = creerStore<EtatFile>({ attente: lireStockage(), remplaces: {}, enCours: false });

// La file survit à la fermeture de l'application.
let ecrit = JSON.stringify(fileCaisse.lire().attente);
fileCaisse.abonner(() => {
  const v = JSON.stringify(fileCaisse.lire().attente);
  if (v === ecrit) return;
  ecrit = v;
  try {
    localStorage.setItem(CLE, v);
  } catch {
    // Stockage plein ou indisponible : la file reste en mémoire.
  }
});

/** Encaissements de l'utilisateur connecté, dans l'école courante : seul lui peut les rejouer (sa session de caisse). */
export function enAttenteDuCaissier(etat: EtatFile = fileCaisse.lire()) {
  const utilisateur = auth.identifiant()?.id;
  const ecole = auth.session()?.ecoleId;
  return etat.attente.filter((a) => a.utilisateurId === utilisateur && a.ecoleId === ecole);
}

const deux = (n: number) => String(n).padStart(2, '0');

let compteur = (() => {
  try {
    return Number(localStorage.getItem(CLE_COMPTEUR) ?? '0') || 0;
  } catch {
    return 0;
  }
})();

function prochainNumero(poste: string) {
  compteur += 1;
  try {
    localStorage.setItem(CLE_COMPTEUR, String(compteur));
  } catch {
    // Sans stockage, le compteur reste en mémoire.
  }
  return `PROV-${poste}-${String(compteur).padStart(6, '0')}`;
}

/** Impute un montant aux tranches ouvertes, de la plus ancienne à la plus récente (comme le serveur). */
export function imputer(tranches: Tranche[], montant: number): { tranches: Tranche[]; imputations: Imputation[] } {
  let reste = montant;
  const imputations: Imputation[] = [];
  const ordre = tranches.map((t, i) => ({ t, i })).sort((a, b) => a.t.echeance.localeCompare(b.t.echeance) || a.i - b.i);
  const resultat = [...tranches];
  for (const { t, i } of ordre) {
    if (reste <= 0) break;
    if (t.statut === 'payee' || t.statut === 'annulee') continue;
    const part = Math.min(reste, t.montant - t.paye);
    if (part <= 0) continue;
    reste -= part;
    const paye = t.paye + part;
    resultat[i] = { ...t, paye, statut: paye >= t.montant ? 'payee' : t.statut };
    imputations.push({ tranche: t.libelle, montant: part });
  }
  return { tranches: resultat, imputations };
}

/** Recalcule les reçus provisoires et les soldes par-dessus les données du serveur. */
export function appliquerAttente() {
  const ecole = auth.session()?.ecoleId;
  const attente = fileCaisse.lire().attente.filter((a) => a.ecoleId === ecole);
  finance.modifier((f) => {
    const echeancesApi = { ...f.echeancesBase };
    const provisoires: Recu[] = [];
    for (const a of attente) {
      const { tranches, imputations } = imputer(echeancesApi[a.eleveId] ?? [], a.montant);
      echeancesApi[a.eleveId] = tranches;
      const saisie = new Date(a.saisieLe);
      provisoires.unshift({
        numero: a.numeroProvisoire,
        date: `${saisie.getFullYear()}-${deux(saisie.getMonth() + 1)}-${deux(saisie.getDate())}`,
        heure: `${deux(saisie.getHours())}:${deux(saisie.getMinutes())}`,
        eleveId: a.eleveId,
        montant: a.montant,
        mode: 'especes',
        imputations,
        caissier: a.caissier,
        provisoire: true,
      });
    }
    return { ...f, echeancesApi, recus: [...provisoires, ...f.recus.filter((r) => !r.provisoire)] };
  });
}

/** Met un encaissement en file et émet son reçu provisoire ; renvoie le numéro provisoire. */
export function mettreEnAttente(e: { cle: string; saisieLe: string; eleveId: string; echeancierId: string; montant: number; poste: string }) {
  const id = auth.identifiant();
  const numeroProvisoire = prochainNumero(e.poste);
  const item: EncaissementEnAttente = {
    cle: e.cle,
    saisieLe: e.saisieLe,
    ecoleId: auth.session()?.ecoleId ?? '',
    utilisateurId: id?.id ?? '',
    caissier: id?.nom || 'Caisse',
    eleveId: e.eleveId,
    echeancierId: e.echeancierId,
    montant: e.montant,
    numeroProvisoire,
  };
  fileCaisse.modifier((s) => ({ ...s, attente: [...s.attente, item] }));
  appliquerAttente();
  return numeroProvisoire;
}

/** Abandon (l'argent est rendu à la famille) : le reçu provisoire disparaît. */
export function abandonner(cle: string) {
  fileCaisse.modifier((s) => ({ ...s, attente: s.attente.filter((a) => a.cle !== cle) }));
  appliquerAttente();
}

export interface BilanRejeu {
  reussis: Array<{ provisoire: string; definitif: string }>;
  echecs: number;
  horsLigne: boolean;
}

/**
 * Rejoue la file dans l'ordre de saisie, avec la clé d'idempotence d'origine : un encaissement déjà reçu par le serveur
 * (réponse perdue pendant la coupure) n'est pas compté deux fois. S'arrête à la première coupure.
 */
export async function rejouer(): Promise<BilanRejeu> {
  const bilan: BilanRejeu = { reussis: [], echecs: 0, horsLigne: false };
  if (fileCaisse.lire().enCours) return bilan;
  fileCaisse.modifier((s) => ({ ...s, enCours: true }));
  try {
    for (const a of enAttenteDuCaissier()) {
      try {
        const recu = await passerelle.post<{ numeroRecu: string }>(
          '/api/finance/v1/encaissements/especes',
          { saisieLe: a.saisieLe, echeancierId: a.echeancierId, montant: a.montant },
          { cleIdempotence: a.cle },
        );
        fileCaisse.modifier((s) => ({ ...s, attente: s.attente.filter((x) => x.cle !== a.cle), remplaces: { ...s.remplaces, [a.numeroProvisoire]: recu.numeroRecu } }));
        bilan.reussis.push({ provisoire: a.numeroProvisoire, definitif: recu.numeroRecu });
      } catch (e) {
        if (estErreurReseau(e)) {
          bilan.horsLigne = true;
          break;
        }
        const erreur = e instanceof ErreurApi ? e.message : 'Erreur inattendue du serveur.';
        fileCaisse.modifier((s) => ({ ...s, attente: s.attente.map((x) => (x.cle === a.cle ? { ...x, erreur } : x)) }));
        bilan.echecs++;
      }
    }
  } finally {
    fileCaisse.modifier((s) => ({ ...s, enCours: false }));
  }
  return bilan;
}
