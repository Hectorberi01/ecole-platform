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
}

/** Barème, devise et logo : gardés tels que le serveur les connaît, renvoyés à l'enregistrement. */
let serveur: ParametresApi | null = null;

/** Nom et découpage de l'école (fondateur, directeur). */
export async function chargerParametres() {
  serveur = await passerelle.get<ParametresApi>('/api/identite/v1/parametres-ecole');
  const lus = serveur;
  identite.modifier((s) => ({ ...s, parametres: { ...s.parametres, nom: lus.nom, decoupage: lus.typePeriode === 'Semestre' ? 'semestres' : 'trimestres' } }));
}

async function rechargerAnnees() {
  const annees = (await passerelle.get<AnneeApi[]>('/api/scolarite/v1/annees-scolaires')).map(versAnnee);
  scolarite.modifier((s) => ({ ...s, annees }));
}

export const parametresHttp = {
  /** Seul le découpage est enregistré par le serveur. */
  async enregistrer(p: ParametresEcole) {
    if (!serveur) await chargerParametres();
    const s = serveur!;
    await passerelle.put('/api/identite/v1/parametres-ecole', { typePeriode: p.decoupage === 'semestres' ? 'Semestre' : 'Trimestre', bareme: s.bareme, devise: s.devise, logo: s.logo });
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
