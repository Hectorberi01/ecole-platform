import { passerelle } from '../passerelle';
import { evaluation, type BulletinExterne, type PeriodeBulletin } from '../../../demo/evaluation';

const BASE = '/api/evaluation/v1';

interface BulletinExterneApi {
  id: string;
  eleveId: string;
  ecole: string;
  annee: string | null;
  periode: string;
  classe: string | null;
  moyenne: number | null;
  rang: number | null;
  effectif: number | null;
  appreciation: string | null;
  source: 'transfert' | 'saisie';
  scan: boolean;
  enregistreLe: string;
}

type Saisie = Omit<BulletinExterne, 'id' | 'source' | 'saisiLe' | 'saisiPar'>;

const versBulletin = (b: BulletinExterneApi): BulletinExterne => ({
  id: b.id,
  eleveId: b.eleveId,
  annee: b.annee ?? '—',
  periode: b.periode as PeriodeBulletin,
  ecole: b.ecole,
  classe: b.classe ?? '—',
  moyenne: b.moyenne ?? 0,
  rang: b.rang ?? undefined,
  effectif: b.effectif ?? undefined,
  appreciation: b.appreciation ?? undefined,
  source: b.source,
  fichier: b.scan ? 'Scan du bulletin' : undefined,
  saisiLe: b.enregistreLe.slice(0, 10),
  saisiPar: b.source === 'saisie' ? 'Secrétariat' : 'Transfert',
});

const chemin = (eleveId: string) => `${BASE}/eleves/${eleveId}/bulletins-externes`;

/** Bulletins d'écoles précédentes d'un élève : remplace ceux du store pour cet élève. */
export async function chargerBulletinsExternes(eleveId: string) {
  const lus = (await passerelle.get<BulletinExterneApi[]>(chemin(eleveId))).map(versBulletin);
  evaluation.modifier((s) => ({ ...s, bulletinsExternes: [...s.bulletinsExternes.filter((b) => b.eleveId !== eleveId), ...lus] }));
}

export const bulletinsExternesHttp = {
  async enregistrer(b: Saisie, scan: File) {
    const f = new FormData();
    f.append('ecole', b.ecole.trim());
    f.append('annee', b.annee);
    f.append('periode', b.periode);
    f.append('classe', b.classe.trim());
    f.append('moyenne', String(b.moyenne));
    if (b.rang !== undefined) f.append('rang', String(b.rang));
    if (b.effectif !== undefined) f.append('effectif', String(b.effectif));
    if (b.appreciation?.trim()) f.append('appreciation', b.appreciation.trim());
    f.append('scan', scan, scan.name);
    await passerelle.formulaire(chemin(b.eleveId), f);
    await chargerBulletinsExternes(b.eleveId);
  },

  async retirer(b: BulletinExterne) {
    await passerelle.delete(`${chemin(b.eleveId)}/${b.id}`);
    await chargerBulletinsExternes(b.eleveId);
  },

  /** Nom de fichier déduit du type renvoyé (PDF, PNG ou JPG). */
  async scan(b: BulletinExterne): Promise<{ nom: string; blob: Blob }> {
    const blob = await passerelle.fichier(`${chemin(b.eleveId)}/${b.id}/scan`);
    const extension = blob.type === 'image/png' ? 'png' : blob.type === 'image/jpeg' ? 'jpg' : 'pdf';
    return { nom: `bulletin-${b.periode}-${b.annee}.${extension}`.replace(/\s+/g, '-'), blob };
  },
};
