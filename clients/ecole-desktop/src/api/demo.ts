import type { EcoleApi } from './client';
import { AUJOURDHUI, dateCourte } from '../domain/format';
import { administratif } from '../demo/administratif';
import { classement, evaluation, moyenneGenerale, moyenneMatiere, planDe, tauxSaisie } from '../demo/evaluation';
import { CATEGORIES_DEPENSES, echeancier, finance, impayesParClasse, soldeEleve } from '../demo/finance';
import { montantFacture, plateforme, resteDu, statutFacture } from '../demo/plateforme';
import { employeParId, heuresParSemaine, masse, MATIERES_SECONDAIRE, MOI_ENSEIGNANT, rh, type PeriodePaie } from '../demo/rh';
import { ENFANTS_DEMO, nomComplet, scolarite, type Niveau } from '../demo/scolarite';
import { DEVOIRS_DEMO, vieScolaire } from '../demo/vieScolaire';

const MODE_DEMO = (import.meta.env.VITE_API_MODE ?? 'demo') === 'demo';
const debutDuMois = AUJOURDHUI.slice(0, 8) + '01';
/** Index du jour dans l'emploi du temps (lundi = 0). */
const jourDuJour = () => (new Date().getDay() + 6) % 7;
import type {
  AccueilCaissier,
  AccueilCenseur,
  AccueilComptable,
  AccueilEleve,
  AccueilEnseignant,
  AccueilParent,
  AccueilSecretaire,
  AccueilSurveillant,
  ComparaisonEcoles,
  EcoleResume,
  EnfantResume,
  IndicateursEcole,
  Periode,
  Utilisateur,
  VueAdminPlateforme,
} from './types';

// Données fictives d'un groupe scolaire béninois, stables d'un lancement à l'autre.

const GROUPE = 'Groupe scolaire Les Lauriers';

export const ECOLES: EcoleResume[] = [
  { id: 'e-calavi', nom: 'CS Les Lauriers Calavi', ville: 'Abomey-Calavi', groupe: GROUPE },
  { id: 'e-cotonou', nom: 'CS Les Lauriers Cotonou', ville: 'Cotonou', groupe: GROUPE },
  { id: 'e-porto', nom: 'CS Les Lauriers Porto-Novo', ville: 'Porto-Novo', groupe: GROUPE },
];

const MOIS = ['Sept.', 'Oct.', 'Nov.', 'Déc.'];
const SECONDAIRE: Niveau[] = ['6e', '5e', '4e', '3e', '2nde', '1ère', 'Tle'];

interface Profil {
  effectifParNiveau: number[];
  attenduParMois: number[];
  tauxParMois: number[];
  masseMensuelle: number;
  assiduite: number;
  reussite: number;
  moyenne: number;
  impayes: Array<[string, number, number]>;
}

const GROUPES_NIVEAUX: Array<[string, Niveau[]]> = [
  ['Maternelle', ['Maternelle']],
  ['CI–CP', ['CI', 'CP']],
  ['CE1–CE2', ['CE1', 'CE2']],
  ['CM1–CM2', ['CM1', 'CM2']],
  ['6e–5e', ['6e', '5e']],
  ['4e–3e', ['4e', '3e']],
  ['2nde–Tle', ['2nde', '1ère', 'Tle']],
];

// Les deux autres écoles du groupe n'ont pas d'écrans détaillés : profils fixes.
const PROFILS: Record<string, Profil> = {
  'e-cotonou': {
    effectifParNiveau: [120, 141, 150, 147, 168, 155, 131],
    attenduParMois: [84_500_000, 30_100_000, 0, 0],
    tauxParMois: [0.93, 0.78, 0, 0],
    masseMensuelle: 21_300_000,
    assiduite: 95.6,
    reussite: 86.1,
    moyenne: 12.9,
    impayes: [
      ['Tle C', 10, 2_150_000],
      ['3e B', 12, 1_980_000],
      ['1re D', 8, 1_520_000],
      ['CM1 A', 10, 1_150_000],
      ['6e C', 7, 980_000],
      ['CP B', 6, 600_000],
    ],
  },
  'e-porto': {
    effectifParNiveau: [58, 71, 77, 80, 92, 84, 61],
    attenduParMois: [36_800_000, 13_200_000, 0, 0],
    tauxParMois: [0.86, 0.69, 0, 0],
    masseMensuelle: 9_400_000,
    assiduite: 91.8,
    reussite: 74.3,
    moyenne: 11.7,
    impayes: [
      ['3e A', 13, 2_080_000],
      ['CM2 A', 15, 1_650_000],
      ['Tle D', 7, 1_365_000],
      ['4e B', 9, 1_170_000],
      ['CE1 A', 10, 900_000],
      ['2nde A', 5, 750_000],
    ],
  },
};

// Taux en pourcentage à une décimale, arrondi au plus proche (règle de Reporting).
const taux = (part: number, total: number) => (total === 0 ? 0 : Math.round((part / total) * 1000) / 10);
const NB_MOIS: Record<Periode, number> = { mois: 1, trimestre: 3, annee: 4 };
const FIN_MOIS = ['2026-09-30', '2026-10-31', '2026-11-30', AUJOURDHUI];
const cumul = (l: number[]) => l.map((_, i) => l.slice(0, i + 1).reduce((s, x) => s + x, 0));

// Recouvrement « à date » : échéances échues au jour J et ce qui en est payé. Le filtre de période porte sur la masse salariale et l'assiduité.
function indicateursProfil(ecoleId: string, periode: Periode): IndicateursEcole {
  const p = PROFILS[ecoleId];
  const encaisseParMois = p.attenduParMois.map((a, i) => Math.round((a * p.tauxParMois[i]) / 1000) * 1000);
  const attendu = p.attenduParMois.reduce((s, x) => s + x, 0);
  const encaisse = encaisseParMois.reduce((s, x) => s + x, 0);
  const impayesParClasse = p.impayes.map(([classe, eleves, montant]) => ({ classe, eleves, montant }));
  const attenduCumul = cumul(p.attenduParMois);
  const encaisseCumul = cumul(encaisseParMois);
  return {
    periode,
    attendu,
    encaisse,
    tauxRecouvrement: taux(encaisse, attendu),
    impayesTotal: impayesParClasse.reduce((s, c) => s + c.montant, 0),
    impayesParClasse,
    effectif: p.effectifParNiveau.reduce((s, n) => s + n, 0),
    effectifParNiveau: GROUPES_NIVEAUX.map(([niveau], i) => ({ niveau, effectif: p.effectifParNiveau[i] })),
    masseSalariale: p.masseMensuelle * NB_MOIS[periode],
    ratioMasseSalarialeRecettes: taux(p.masseMensuelle * 4, encaisse),
    tauxAssiduite: p.assiduite,
    tauxReussite: p.reussite,
    moyenneGenerale: p.moyenne,
    recouvrementParMois: MOIS.map((mois, i) => ({ mois, attendu: attenduCumul[i], encaisse: encaisseCumul[i] })),
  };
}

/** École de Calavi : indicateurs calculés sur les données des écrans (élèves, échéanciers, paie, absences, notes). */
function indicateursCalavi(periode: Periode): IndicateursEcole {
  const sco = scolarite.lire();
  const fin = finance.lire();
  const inscrits = sco.eleves.filter((e) => e.classeId);
  const niveauDe = (classeId: string | null) => sco.classes.find((c) => c.id === classeId)?.niveau;

  // Échéances échues à la fin de chaque mois ; les paiements sont imputés dans l'ordre des échéances.
  const attenduMois = [0, 0, 0, 0];
  const encaisseMois = [0, 0, 0, 0];
  for (const e of inscrits) {
    const tranches = echeancier(e.id, fin);
    const paye = tranches.reduce((s, t) => s + t.paye, 0);
    FIN_MOIS.forEach((finMois, m) => {
      const du = tranches.filter((t) => t.echeance <= finMois).reduce((s, t) => s + t.montant, 0);
      attenduMois[m] += du;
      encaisseMois[m] += Math.min(du, paye);
    });
  }
  const attendu = attenduMois[3];
  const encaisse = encaisseMois[3];

  const impayes = impayesParClasse(fin);
  const periodesPaie = rh.lire().periodes;
  const masseDe = (mois: string) => {
    const p = periodesPaie.find((x) => x.mois === mois);
    return p ? masse(p) : 0;
  };
  const moisPeriode = { mois: ['2026-12'], trimestre: ['2026-10', '2026-11', '2026-12'], annee: ['2026-09', '2026-10', '2026-11', '2026-12'] }[periode];
  const masseSalariale = moisPeriode.reduce((s, m) => s + masseDe(m), 0);
  const masseAnnee = ['2026-09', '2026-10', '2026-11', '2026-12'].reduce((s, m) => s + masseDe(m), 0);

  // Assiduité : demi-journées d'absence sur les demi-journées attendues de la période.
  const debut = { mois: '2026-11-11', trimestre: '2026-09-14', annee: '2026-09-14' }[periode];
  const jours = { mois: 22, trimestre: 62, annee: 62 }[periode];
  const absences = vieScolaire.lire().absences.filter((a) => a.date >= debut).length;
  const tauxAssiduite = Math.round((1 - absences / (inscrits.length * jours * 2)) * 1000) / 10;

  // Moyennes et réussite : collège et lycée (seuls niveaux notés dans la démo).
  const ev = evaluation.lire();
  const moyennes = sco.classes.flatMap((c) => classement(c.id, ev).map((l) => l.moyenne)).filter((m): m is number => m !== null);
  const moyenneGenerale = moyennes.length ? Math.round((moyennes.reduce((s, m) => s + m, 0) / moyennes.length) * 10) / 10 : 0;

  return {
    periode,
    attendu,
    encaisse,
    tauxRecouvrement: taux(encaisse, attendu),
    impayesTotal: impayes.reduce((s, l) => s + l.montant, 0),
    impayesParClasse: impayes.map((l) => ({ classe: l.classe.nom, eleves: l.enRetard.length, montant: l.montant })),
    effectif: inscrits.length,
    effectifParNiveau: GROUPES_NIVEAUX.map(([niveau, liste]) => ({ niveau, effectif: inscrits.filter((e) => liste.includes(niveauDe(e.classeId)!)).length })),
    masseSalariale,
    ratioMasseSalarialeRecettes: taux(masseAnnee, encaisse),
    tauxAssiduite,
    tauxReussite: taux(moyennes.filter((m) => m >= 10).length, moyennes.length),
    moyenneGenerale,
    recouvrementParMois: MOIS.map((mois, i) => ({ mois, attendu: attenduMois[i], encaisse: encaisseMois[i] })),
  };
}

function indicateursEcole(ecoleId: string, periode: Periode): IndicateursEcole {
  if (ecoleId === 'e-calavi') return indicateursCalavi(periode);
  // Écoles hors du groupe Les Lauriers : pas de données de démo propres, profil de Porto-Novo.
  return indicateursProfil(PROFILS[ecoleId] ? ecoleId : 'e-porto', periode);
}

// Consolidation du groupe : on additionne, puis on recalcule les taux sur les totaux.
function consolider(ecoleIds: string[], periode: Periode): IndicateursEcole {
  const parts = ecoleIds.map((id) => indicateursEcole(id, periode));
  if (parts.length === 1) return parts[0];
  const somme = (f: (i: IndicateursEcole) => number) => parts.reduce((s, i) => s + f(i), 0);
  const effectif = somme((i) => i.effectif);
  const moyennePonderee = (f: (i: IndicateursEcole) => number) =>
    Math.round((parts.reduce((s, i) => s + f(i) * i.effectif, 0) / effectif) * 10) / 10;
  const encaisse = somme((i) => i.encaisse);
  const attendu = somme((i) => i.attendu);
  const masseTotale = somme((i) => i.masseSalariale);
  const masseAnnee = somme((i) => (i.ratioMasseSalarialeRecettes * i.encaisse) / 100);
  return {
    periode,
    encaisse,
    attendu,
    tauxRecouvrement: taux(encaisse, attendu),
    impayesTotal: somme((i) => i.impayesTotal),
    impayesParClasse: parts
      .flatMap((i, k) => i.impayesParClasse.map((c) => ({ ...c, classe: `${c.classe} · ${ECOLES.find((e) => e.id === ecoleIds[k])?.ville}` })))
      .sort((a, b) => b.montant - a.montant)
      .slice(0, 8),
    effectif,
    effectifParNiveau: GROUPES_NIVEAUX.map(([niveau], n) => ({ niveau, effectif: parts.reduce((s, i) => s + i.effectifParNiveau[n].effectif, 0) })),
    masseSalariale: masseTotale,
    ratioMasseSalarialeRecettes: taux(masseAnnee, encaisse),
    tauxAssiduite: moyennePonderee((i) => i.tauxAssiduite),
    tauxReussite: moyennePonderee((i) => i.tauxReussite),
    moyenneGenerale: moyennePonderee((i) => i.moyenneGenerale),
    recouvrementParMois: MOIS.map((mois, m) => ({
      mois,
      attendu: parts.reduce((s, i) => s + i.recouvrementParMois[m].attendu, 0),
      encaisse: parts.reduce((s, i) => s + i.recouvrementParMois[m].encaisse, 0),
    })),
  };
}

const attendre = <T,>(valeur: T): Promise<T> => new Promise((r) => setTimeout(() => r(valeur), 180));

export class DemoApi implements EcoleApi {
  moi(): Promise<Utilisateur> {
    return attendre({
      nom: 'Compte de démonstration',
      rattachements: ECOLES.map((ecole) => ({
        ecole,
        roles: ['fondateur', 'directeur', 'censeur', 'secretaire', 'caissier', 'comptable', 'enseignant', 'surveillant', 'parent', 'eleve', 'admin-plateforme'],
      })),
    });
  }

  tableauDeBord(ecoleIds: string[], periode: Periode) {
    return attendre(consolider(ecoleIds, periode));
  }

  comparaisonEcoles(periode: Periode): Promise<ComparaisonEcoles> {
    return attendre({ periode, ecoles: ECOLES.map((ecole) => ({ ecole, indicateurs: indicateursEcole(ecole.id, periode) })) });
  }

  accueilCenseur(): Promise<AccueilCenseur> {
    const sco = scolarite.lire();
    const ev = evaluation.lire();
    const vs = vieScolaire.lire();
    const secondaire = sco.classes.filter((c) => SECONDAIRE.includes(c.niveau));
    const cases = secondaire.flatMap((c) => MATIERES_SECONDAIRE.map((m) => ({ classe: c, matiere: m, ...tauxSaisie(c.id, m, ev) })));
    const enRetard = cases.filter((x) => x.enRetard);
    const nomEleve = (id: string) => {
      const e = sco.eleves.find((x) => x.id === id);
      return e ? { nom: nomComplet(e), classe: sco.classes.find((c) => c.id === e.classeId)?.nom ?? '' } : { nom: id, classe: '' };
    };
    return attendre({
      tauxSaisieNotes: Math.round(cases.reduce((s, x) => s + x.taux, 0) / cases.length * 10) / 10,
      notesEnRetard: enRetard.map((x) => {
        const evalEnRetard = ev.evaluations.find((e) => e.classeId === x.classe.id && e.matiere === x.matiere && Object.values(e.notes).some((n) => n === null))!;
        return {
          classe: x.classe.nom,
          matiere: x.matiere,
          enseignant: employeParId(evalEnRetard.enseignantId)?.nom ?? '—',
          joursRetard: Math.max(1, Math.round((Date.parse(AUJOURDHUI) - Date.parse(evalEnRetard.date)) / 86_400_000) - 3),
        };
      }),
      sanctionsAValider: vs.sanctions
        .filter((x) => x.statut === 'proposee')
        .map((x) => ({ id: x.id, eleve: nomEleve(x.eleveId).nom, classe: nomEleve(x.eleveId).classe, motif: x.motif, proposePar: x.proposePar, date: dateCourte(x.date).slice(0, 5) })),
      conseilsAVenir: secondaire
        .filter((c) => !ev.conseilsClos.includes(c.id))
        .slice(0, 4)
        .map((c, i) => ({ classe: c.nom, date: ['Lun. 14/12', 'Lun. 14/12', 'Mar. 15/12', 'Jeu. 17/12'][i], heure: ['15:00', '16:30', '15:00', '15:00'][i] })),
      saisieParNiveau: SECONDAIRE.map((niveau) => {
        const l = cases.filter((x) => x.classe.niveau === niveau);
        return { niveau, taux: l.length ? Math.round(l.reduce((s, x) => s + x.taux, 0) / l.length) : 0 };
      }).filter((x) => x.taux > 0),
    });
  }

  accueilSecretaire(): Promise<AccueilSecretaire> {
    const sco = scolarite.lire();
    const adm = administratif.lire();
    const eleve = (id: string) => sco.eleves.find((e) => e.id === id)!;
    const PIECES = ['Acte de naissance', 'Photo', 'Certificat de scolarité'];
    // Inscriptions reçues par semaine depuis la rentrée (lundi 14/09).
    const semaines = Array.from({ length: 13 }, (_, i) => new Date(Date.UTC(2026, 8, 14 + i * 7)));
    return attendre({
      inscriptionsEnAttente: sco.inscriptions
        .filter((i) => i.statut === 'demandee')
        .map((i) => ({ eleve: nomComplet(eleve(i.eleveId)), classe: sco.classes.find((c) => c.id === i.classeId)?.nom ?? '', date: dateCourte(i.date).slice(0, 5), piecesManquantes: PIECES.filter((p) => !eleve(i.eleveId).pieces.includes(p)) })),
      demandesDocuments: adm.demandes
        .filter((d) => d.statut === 'demandee')
        .map((d) => ({ id: d.id, type: d.type, eleve: nomComplet(eleve(d.eleveId)), demandeur: d.demandeur, date: dateCourte(d.date).slice(0, 5) })),
      transfertsEntrants: sco.transferts
        .filter((t) => t.sens === 'entrant' && t.etape < 6 && !t.annule)
        .map((t) => ({ eleve: t.eleveNom, ecoleOrigine: t.ecoleAutre, classe: t.classeSouhaitee, date: dateCourte(t.date).slice(0, 5), statut: t.etape >= 4 ? 'dossier-recu' : 'demande' })),
      inscriptionsParJour: semaines.map((d) => {
        const debut = d.toISOString().slice(0, 10);
        const fin = new Date(d.getTime() + 7 * 86_400_000).toISOString().slice(0, 10);
        return { jour: dateCourte(debut).slice(0, 5), nombre: sco.inscriptions.filter((i) => i.date >= debut && i.date < fin).length };
      }),
    });
  }

  accueilCaissier(): Promise<AccueilCaissier> {
    const fin = finance.lire();
    const sco = scolarite.lire();
    const duJour = fin.recus.filter((r) => r.date === AUJOURDHUI && !r.annule);
    const modes = ['especes', 'mtn-momo', 'moov-money', 'celtiis-cash'] as const;
    return attendre({
      caisse: { ouverte: fin.caisse.ouverte, ouverteA: fin.caisse.ouverteA, fondInitial: fin.caisse.fond },
      totalDuJour: duJour.reduce((s, r) => s + r.montant, 0),
      parMode: modes.map((mode) => {
        const l = duJour.filter((r) => r.mode === mode);
        return { mode, nombre: l.length, montant: l.reduce((s, r) => s + r.montant, 0) };
      }),
      encaissements: duJour.map((r) => {
        const e = sco.eleves.find((x) => x.id === r.eleveId)!;
        return { heure: r.heure, recu: r.numero, eleve: nomComplet(e), classe: sco.classes.find((c) => c.id === e.classeId)?.nom ?? '', montant: r.montant, mode: r.mode };
      }),
    });
  }

  accueilComptable(): Promise<AccueilComptable> {
    const fin = finance.lire();
    const r = rh.lire();
    const horsPaie = fin.depenses.filter((d) => !d.origine);
    const masseDe = (mois: string) => {
      const p = r.periodes.find((x) => x.mois === mois);
      return p ? masse(p) : 0;
    };
    const decembre = horsPaie.filter((d) => d.date.startsWith('2026-12'));
    const parCategorie = [
      { categorie: 'Salaires (paie)', montant: masseDe('2026-12') },
      ...CATEGORIES_DEPENSES.filter((c) => c !== 'Salaires (paie)').map((categorie) => ({ categorie, montant: decembre.filter((d) => d.categorie === categorie).reduce((s, d) => s + d.montant, 0) })),
    ].filter((c) => c.montant > 0);
    // Mode http : la paie du mois peut ne pas encore exister.
    const paie = r.periodes.find((p) => p.mois === '2026-12') ?? ({ id: '2026-12', mois: '2026-12', libelle: 'Décembre 2026', statut: 'a-preparer', bulletins: [] } satisfies PeriodePaie);
    return attendre({
      depensesMois: parCategorie.reduce((s, c) => s + c.montant, 0),
      depensesParCategorie: parCategorie,
      depensesParMois: (['09', '10', '11', '12'] as const).map((m, i) => ({
        mois: MOIS[i],
        montant: horsPaie.filter((d) => d.date.startsWith(`2026-${m}`)).reduce((s, d) => s + d.montant, 0) + masseDe(`2026-${m}`),
      })),
      paie: { mois: paie.libelle, statut: paie.statut, masse: masse(paie), bulletins: paie.bulletins.length },
      rapprochement: { aConfirmer: fin.recus.filter((x) => x.mode !== 'especes' && !x.annule).length, inconnues: 3, dernierReleve: '08/12 · MTN MoMo' },
      impayesTotal: impayesParClasse(fin).reduce((s, l) => s + l.montant, 0),
      feuillesHeuresAValider: r.feuilles.filter((f) => f.statut === 'a-valider').length,
    });
  }

  accueilEnseignant(): Promise<AccueilEnseignant> {
    const sco = scolarite.lire();
    const ev = evaluation.lire();
    const vs = vieScolaire.lire();
    const classe = (id: string) => sco.classes.find((c) => c.id === id)?.nom ?? '';
    const seances = vs.seances.filter((s) => s.enseignantId === MOI_ENSEIGNANT).sort((a, b) => a.debut.localeCompare(b.debut));
    // Séances consécutives de la même classe regroupées (07:30–09:30).
    const groupees: AccueilEnseignant['seancesDuJour'] = [];
    for (const s of seances) {
      const prec = groupees.at(-1);
      if (prec && !s.annulation && !prec.annulee && prec.classe === classe(s.classeId) && prec.fin === s.debut) {
        prec.fin = s.fin;
        prec.appelFait = prec.appelFait && s.appel === 'fait';
      } else groupees.push({ seanceId: s.id, debut: s.debut, fin: s.fin, classe: classe(s.classeId), matiere: s.matiere, salle: s.salle, appelFait: s.appel === 'fait', annulee: !!s.annulation });
    }
    const aCompleter = ['se-4b-0912', 'se-tld-0812', ...seances.filter((s) => s.appel === 'fait').map((s) => s.id)].filter((id) => !vs.cahier.some((c) => c.seanceId === id));
    return attendre({
      seancesDuJour: groupees,
      notesASaisir: ev.evaluations
        .filter((e) => e.enseignantId === MOI_ENSEIGNANT && e.statut === 'brouillon')
        .map((e) => {
          const n = Object.values(e.notes);
          const limite = new Date(Date.parse(e.date) + 7 * 86_400_000).toISOString().slice(0, 10);
          return { classe: classe(e.classeId), evaluation: e.intitule, dateLimite: dateCourte(limite).slice(0, 5), saisies: n.filter((x) => x !== null).length, total: n.length };
        }),
      cahierDeTextes: aCompleter
        .map((id) => {
        const s = seances.find((x) => x.id === id);
        return s
          ? { seanceId: id, classe: classe(s.classeId), date: dateCourte(s.date).slice(0, 5), matiere: s.matiere }
          : id === 'se-4b-0912'
            ? { seanceId: id, classe: '4e B', date: '09/12', matiere: 'Mathématiques' }
            : { seanceId: id, classe: 'Tle D', date: '08/12', matiere: 'Mathématiques' };
        })
        .filter((c, i, l) => l.findIndex((x) => x.classe === c.classe && x.date === c.date) === i),
      heuresMois: heuresParSemaine(MOI_ENSEIGNANT)
        .filter((h) => h.semaine.endsWith('/12'))
        .reduce((s, h) => s + h.heures, 0) + seances.filter((s) => s.appel === 'fait').length,
    });
  }

  accueilSurveillant(): Promise<AccueilSurveillant> {
    const sco = scolarite.lire();
    const vs = vieScolaire.lire();
    const eleve = (id: string) => sco.eleves.find((e) => e.id === id)!;
    const classe = (id: string) => sco.classes.find((c) => c.id === eleve(id).classeId)?.nom ?? '';
    const JOURS_SEMAINE: Array<[string, string]> = [
      ['2026-12-07', 'Lun. 07'],
      ['2026-12-08', 'Mar. 08'],
      ['2026-12-09', 'Mer. 09'],
      ['2026-12-10', 'Jeu. 10'],
    ];
    return attendre({
      absentsDuJour: vs.absences
        .filter((a) => a.date === AUJOURDHUI)
        .map((a) => ({ absenceId: a.id, eleve: nomComplet(eleve(a.eleveId)), classe: classe(a.eleveId), depuis: dateCourte(a.date).slice(0, 5), parentPrevenu: a.parentPrevenu })),
      justificatifsATraiter: vs.absences
        .filter((a) => a.justification === 'justificatif')
        .map((a) => ({ absenceId: a.id, eleve: nomComplet(eleve(a.eleveId)), classe: classe(a.eleveId), date: dateCourte(a.date).slice(0, 5), motif: a.motif ?? '' })),
      incidents: vs.incidents
        .filter((i) => i.date >= '2026-12-07')
        .map((i) => ({ date: dateCourte(i.date).slice(0, 5), eleve: i.eleves.map((id) => nomComplet(eleve(id))).join(', '), classe: classe(i.eleves[0]), nature: i.description, gravite: i.gravite })),
      absencesParJour: JOURS_SEMAINE.map(([d, jour]) => ({ jour, absences: vs.absences.filter((a) => a.date === d).length })),
    });
  }

  accueilParent(): Promise<AccueilParent> {
    const sco = scolarite.lire();
    const ev = evaluation.lire();
    const vs = vieScolaire.lire();
    const fin = finance.lire();
    const presents = ENFANTS_DEMO.map((id) => sco.eleves.find((x) => x.id === id)).filter((e) => e !== undefined);
    const enfants: EnfantResume[] = presents.map((e) => {
      const id = e.id;
      const prochaine = echeancier(id, fin).find((t) => t.statut !== 'payee');
      return {
        eleveId: id,
        nom: nomComplet(e),
        classe: sco.classes.find((c) => c.id === e.classeId)?.nom ?? '',
        ecole: 'CS Les Lauriers Calavi',
        moyenne: e.classeId ? moyenneGenerale(id, e.classeId, ev) : null,
        absencesMois: vs.absences.filter((a) => a.eleveId === id && a.date >= debutDuMois).length,
        soldeAPayer: soldeEleve(id, fin).reste,
        prochaineEcheance: prochaine ? dateCourte(prochaine.echeance) : undefined,
        lectureSeule: false,
      };
    });
    // Enfant transféré : historique conservé de l'ancienne école, en lecture seule.
    if (MODE_DEMO) enfants.push({ nom: 'Élie Tossou', classe: 'CE1', ecole: 'CS La Rosée (ancienne école)', moyenne: 12.1, absencesMois: 0, soldeAPayer: 0, lectureSeule: true });
    const notes = ev.evaluations
      .filter((e) => e.statut === 'publiee')
      .flatMap((e) => presents.filter((x) => typeof e.notes[x.id] === 'number').map(({ id, prenoms }) => ({ enfant: prenoms, matiere: e.matiere, note: e.notes[id] as number, sur: e.bareme, date: e.date })))
      .sort((a, b) => b.date.localeCompare(a.date))
      .slice(0, 5)
      .map((n) => ({ ...n, date: dateCourte(n.date).slice(0, 5) }));
    return attendre({ enfants, dernieresNotes: notes });
  }

  accueilEleve(): Promise<AccueilEleve> {
    const sco = scolarite.lire();
    const ev = evaluation.lire();
    const vs = vieScolaire.lire();
    const moi = sco.eleves.find((e) => e.id === ENFANTS_DEMO[0]);
    const classeId = moi?.classeId ?? '';
    const niveau = sco.classes.find((c) => c.id === classeId)?.niveau;
    const plan = niveau ? planDe(niveau, ev) : undefined;
    // Mode http : rang et moyenne du bulletin publié (les notes des camarades ne sont pas lisibles).
    const serveur = moi ? ev.bulletinsServeur[moi.id] : undefined;
    const rang = classement(classeId, ev);
    const maLigne = serveur ? { moyenne: serveur.moyenne, rang: serveur.rang ?? 0 } : (rang.find((l) => l.eleve.id === moi?.id) ?? { moyenne: null, rang: 0 });
    const effectif = serveur?.effectif ?? rang.length;
    const idMoi = moi?.id ?? '';
    const maintenant = `${String(new Date().getHours()).padStart(2, '0')}:${String(new Date().getMinutes()).padStart(2, '0')}`;
    const coursDuJour = vs.cours.filter((c) => c.classeId === classeId && c.jour === (MODE_DEMO ? 3 : jourDuJour())).sort((a, b) => a.debut.localeCompare(b.debut));
    const prochain = coursDuJour.find((c) => c.debut > maintenant) ?? coursDuJour[0];
    const ABREGES: Record<string, string> = { Mathématiques: 'Maths', 'Physique-Chimie': 'PCT', 'Histoire-Géographie': 'Hist.-Géo.' };
    return attendre({
      prochainCours: prochain
        ? { matiere: prochain.matiere, debut: prochain.debut, salle: prochain.salle, enseignant: employeParId(prochain.enseignantId ?? '')?.nom ?? '—' }
        : { matiere: '—', debut: '—', salle: '—', enseignant: '—' },
      devoirs: DEVOIRS_DEMO.map((d) => ({ matiere: d.matiere, intitule: d.intitule, pour: dateCourte(d.pour).slice(0, 5) })),
      dernieresNotes: ev.evaluations
        .filter((e) => e.classeId === classeId && e.statut === 'publiee' && typeof e.notes[idMoi] === 'number')
        .sort((a, b) => b.date.localeCompare(a.date))
        .slice(0, 4)
        .map((e) => ({ matiere: e.matiere, note: e.notes[idMoi] as number, sur: e.bareme, date: dateCourte(e.date).slice(0, 5) })),
      moyennesParMatiere: (plan?.matieres ?? []).map((m) => ({ matiere: ABREGES[m.matiere] ?? m.matiere, moyenne: moyenneMatiere(idMoi, classeId, m.matiere, ev) ?? 0 })),
      moyenneGenerale: maLigne.moyenne ?? 0,
      rang: maLigne.rang ? `${maLigne.rang}${maLigne.rang === 1 ? 'er' : 'e'} / ${effectif}` : '—',
    });
  }

  vueAdminPlateforme(): Promise<VueAdminPlateforme> {
    const pf = plateforme.lire();
    const statuts = ['prospect', 'essai', 'active', 'suspendue', 'resiliee'] as const;
    const emises = pf.factures.filter((f) => f.etat === 'emise');
    const montant = montantFacture;
    const enRetard = emises.filter((f) => statutFacture(f) === 'en-retard');
    const nom = (id: string) => pf.ecoles.find((e) => e.id === id)?.nom ?? id;
    return attendre({
      ecolesParStatut: statuts.map((statut) => ({ statut, nombre: pf.ecoles.filter((e) => e.statut === statut).length })),
      elevesFactures: pf.ecoles.filter((e) => e.statut === 'active').reduce((s, e) => s + e.eleves, 0),
      factureMois: emises.filter((f) => f.periode === 'Décembre 2026').reduce((s, f) => s + montant(f), 0),
      facturesEnRetard: { nombre: enRetard.length, montant: enRetard.reduce((s, f) => s + resteDu(f), 0) },
      ticketsOuverts: pf.tickets
        .filter((t) => t.statut === 'ouvert' || t.statut === 'pris-en-charge')
        .map((t) => ({ id: t.id, numero: t.numero, ecole: nom(t.ecoleId), sujet: t.sujet, priorite: t.priorite, depuis: t.ouvertLe === AUJOURDHUI ? 'aujourd’hui' : `${Math.round((Date.parse(AUJOURDHUI) - Date.parse(t.ouvertLe)) / 86_400_000)} j` })),
      essaisFinissant: pf.ecoles.filter((e) => e.statut === 'essai').map((e) => ({ ecoleId: e.id, ecole: e.nom, ville: e.ville, finLe: e.finAbonnement ? dateCourte(e.finAbonnement).slice(0, 5) : '—' })),
      factureParMois: [
        { mois: 'Juil.', montant: 1_215_000 },
        { mois: 'Août', montant: 1_215_000 },
        { mois: 'Sept.', montant: 1_780_000 },
        { mois: 'Oct.', montant: 1_810_000 },
        ...(['Novembre 2026', 'Décembre 2026'] as const).map((periode, i) => ({ mois: ['Nov.', 'Déc.'][i], montant: emises.filter((f) => f.periode === periode).reduce((s, f) => s + montant(f), 0) })),
      ],
    });
  }
}
