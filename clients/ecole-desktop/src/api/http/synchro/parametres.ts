import { passerelle } from '../passerelle';
import { identite, type ParametresEcole } from '../../../demo/identite';
import { scolarite, type Periode } from '../../../demo/scolarite';
import { versAnnee, type AnneeApi } from './scolarite';

interface ParametresApi {
  nom: string;
  typePeriode: 'Trimestre' | 'Semestre';
  bareme: number;
  devise: string;
  logo: string | null;
  adresse: string | null;
  telephone: string | null;
  email: string | null;
}

/** Barème, devise et logo : gardés tels que le serveur les connaît, renvoyés à l'enregistrement. */
let serveur: ParametresApi | null = null;

/** Image du logo par clé de stockage (adresse blob: gardée pour la session). */
const logos = new Map<string, Promise<string | undefined>>();
function logo(cle: string) {
  if (!logos.has(cle))
    logos.set(
      cle,
      passerelle
        .fichier('/api/identite/v1/logo-ecole')
        .then((b) => (b.type.startsWith('image/') ? URL.createObjectURL(b) : undefined))
        .catch(() => undefined),
    );
  return logos.get(cle)!;
}

/** Nom, coordonnées, découpage et logo de l'école (fondateur, directeur). */
export async function chargerParametres() {
  serveur = await passerelle.get<ParametresApi>('/api/identite/v1/parametres-ecole');
  const lus = serveur;
  const image = lus.logo ? await logo(lus.logo) : undefined;
  identite.modifier((s) => ({
    ...s,
    parametres: {
      ...s.parametres,
      nom: lus.nom,
      adresse: lus.adresse ?? '',
      telephone: lus.telephone ?? '',
      email: lus.email ?? '',
      logo: image,
      decoupage: lus.typePeriode === 'Semestre' ? 'semestres' : 'trimestres',
    },
  }));
}

async function rechargerAnnees() {
  const annees = (await passerelle.get<AnneeApi[]>('/api/scolarite/v1/annees-scolaires')).map(versAnnee);
  scolarite.modifier((s) => ({ ...s, annees }));
}

export const parametresHttp = {
  /** Découpage, coordonnées et, s'il a changé, le logo. Le nom vient de la plateforme. */
  async enregistrer(p: ParametresEcole, nouveauLogo?: File | null) {
    if (!serveur) await chargerParametres();
    const s = serveur!;
    await passerelle.put('/api/identite/v1/parametres-ecole', { typePeriode: p.decoupage === 'semestres' ? 'Semestre' : 'Trimestre', bareme: s.bareme, devise: s.devise, logo: s.logo });
    await passerelle.put('/api/identite/v1/coordonnees-ecole', { adresse: p.adresse || null, telephone: p.telephone || null, email: p.email || null });
    if (nouveauLogo) {
      const corps = new FormData();
      corps.append('logo', nouveauLogo);
      await passerelle.put('/api/identite/v1/logo-ecole', corps);
    }
    await chargerParametres();
  },

  /** Crée et ouvre l'année : le serveur refuse si une autre année est ouverte. */
  async ouvrirAnnee(debut: string, fin: string, periodes: Periode[]) {
    await passerelle.post('/api/scolarite/v1/annees-scolaires', {
      debut,
      fin,
      typePeriode: periodes.length === 2 ? 'Semestre' : 'Trimestre',
      periodes: periodes.map((x) => ({ debut: x.debut, fin: x.fin })),
    });
    await rechargerAnnees();
  },

  async cloturerAnnee(id: string) {
    await passerelle.post(`/api/scolarite/v1/annees-scolaires/${id}/cloture`);
    await rechargerAnnees();
  },
};
