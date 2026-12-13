import { describe, expect, it } from 'vitest';
import { actionsAdministratif, administratif, carteEleve, verifierCarte } from '../../src/demo/administratif';
import { actionsEnvois, envois, MAX_TENTATIVES } from '../../src/demo/envois';
import { actionsEvaluation, bulletinPublie, erreurBulletinExterne, evaluation } from '../../src/demo/evaluation';
import { actionsPlateforme, erreurOffre, plateforme } from '../../src/demo/plateforme';
import { actionsScolarite, elevesConnusPlateforme, ENFANTS_DEMO, scolarite } from '../../src/demo/scolarite';
import { actionsVieScolaire, vieScolaire } from '../../src/demo/vieScolaire';

const base = { eleveId: ENFANTS_DEMO[1], ecole: 'École primaire Les Colombes', annee: '2024-2025', periode: '3e trimestre' as const, classe: 'CM1 A', moyenne: 14.25, fichier: 'colombes-cm1.pdf' };

describe('bulletins reçus hors plateforme (108, 174)', () => {
  it('refuse une école de la plateforme, un rang incohérent, un doublon, l’absence de scan', () => {
    const ex = evaluation.lire().bulletinsExternes;
    expect(erreurBulletinExterne({ ...base, ecole: 'CEG Godomey' }, ex)).toMatch(/utilise la plateforme/);
    expect(erreurBulletinExterne({ ...base, rang: 40, effectif: 35 }, ex)).toMatch(/rang/);
    expect(erreurBulletinExterne({ ...base, rang: 4 }, ex)).toMatch(/ensemble/);
    expect(erreurBulletinExterne({ ...base, moyenne: 21 }, ex)).toMatch(/entre 0 et 20/);
    expect(erreurBulletinExterne({ ...base, fichier: undefined }, ex)).toMatch(/scan/);
    expect(erreurBulletinExterne({ ...base, eleveId: ENFANTS_DEMO[0], annee: '2025-2026', periode: '1er trimestre' }, ex)).toMatch(/déjà enregistré/);
    expect(erreurBulletinExterne(base, ex)).toBeNull();
  });

  it('enregistre puis retire un bulletin saisi ; un bulletin reçu par transfert reste', () => {
    const id = actionsEvaluation.enregistrerBulletinExterne(base)!;
    expect(evaluation.lire().bulletinsExternes.find((b) => b.id === id)).toMatchObject({ source: 'saisie', saisiLe: '2026-12-10' });
    expect(actionsEvaluation.enregistrerBulletinExterne(base)).toBeNull();
    expect(actionsEvaluation.retirerBulletinExterne(id)).toBe(true);
    const transfert = evaluation.lire().bulletinsExternes.find((b) => b.source === 'transfert')!;
    expect(actionsEvaluation.retirerBulletinExterne(transfert.id)).toBe(false);
  });

  it('la famille ne voit le bulletin de l’année qu’une fois publié', () => {
    expect(bulletinPublie('c15')).toBe(false);
    expect(bulletinPublie('c10')).toBe(true);
    expect(bulletinPublie(null)).toBe(false);
  });
});

describe('dossier élève (164, 165)', () => {
  it('retrouve un élève connu d’une autre école, puis plus une fois repris', () => {
    expect(elevesConnusPlateforme('Hounkpe', 'Sèdjro', '2013-05-12').map((x) => x.identifiant)).toEqual(['EL-4F8T-2KD7']);
    expect(elevesConnusPlateforme('', '', '', 'el-9b2c-7pl4')).toHaveLength(1);
    expect(elevesConnusPlateforme('Hounkpè', 'Sèdjro', '2013-05-13')).toHaveLength(0);
    actionsScolarite.creerEleve({ nom: 'Hounkpè', prenoms: 'Sèdjro Arnaud', sexe: 'M', naissance: '2013-05-12', lieu: 'Cotonou', classeId: null, tuteurs: [], pieces: [], parcours: [] }, 'EL-4F8T-2KD7');
    expect(scolarite.lire().eleves.at(-1)!.identifiant).toBe('EL-4F8T-2KD7');
    expect(elevesConnusPlateforme('Hounkpè', 'Sèdjro', '2013-05-12')).toHaveLength(0);
  });

  it('modifie l’état civil et les tuteurs sous contrôle', () => {
    const e = scolarite.lire().eleves.find((x) => x.tuteurs.length === 1)!;
    expect(actionsScolarite.modifierEtatCivil(e.id, { nom: 'X', prenoms: e.prenoms, sexe: e.sexe, naissance: e.naissance, lieu: e.lieu })).toBe(false);
    expect(actionsScolarite.modifierEtatCivil(e.id, { nom: 'Ahouansou', prenoms: e.prenoms, sexe: e.sexe, naissance: e.naissance, lieu: e.lieu })).toBe(true);
    const apres = scolarite.lire().eleves.find((x) => x.id === e.id)!;
    expect(apres.nom).toBe('Ahouansou');
    expect(apres.modifications?.[0].quoi).toBe('État civil modifié');
    const t = apres.tuteurs[0];
    expect(actionsScolarite.modifierTuteurs(e.id, [{ id: t.id, telephone: '97 12 34', urgence: true }])).toBe(false);
    expect(actionsScolarite.modifierTuteurs(e.id, [{ id: t.id, telephone: t.telephone, urgence: false }])).toBe(false);
    expect(actionsScolarite.detacherTuteur(e.id, t.id)).toBe(false);
  });

  it('détacher le contact d’urgence le passe au tuteur restant', () => {
    const e = scolarite.lire().eleves.find((x) => x.tuteurs.length === 1)!;
    actionsScolarite.ajouterTuteur(e.id, { nom: 'Mère de test', lien: 'Mère', telephone: '+229 01 66 00 11 22', urgence: false });
    const urgent = scolarite.lire().eleves.find((x) => x.id === e.id)!.tuteurs.find((t) => t.urgence)!;
    expect(actionsScolarite.detacherTuteur(e.id, urgent.id)).toBe(true);
    const restants = scolarite.lire().eleves.find((x) => x.id === e.id)!.tuteurs;
    expect(restants).toHaveLength(1);
    expect(restants[0]).toMatchObject({ nom: 'Mère de test', urgence: true });
  });
});

describe('cartes d’élève (180)', () => {
  it('réimprimer crée un nouveau numéro et invalide l’ancien ; révoquer bloque la carte', () => {
    const adm = administratif.lire();
    const classe = Object.keys(adm.cartesEmises)[5];
    const e = scolarite.lire().eleves.find((x) => x.classeId === classe && !adm.cartes[x.id])!;
    const v1 = carteEleve(e.id)!.numero;
    expect(verifierCarte(v1)?.statut).toBe('valide');
    const v2 = actionsAdministratif.reimprimerCarte(e.id, 'Carte perdue')!;
    expect(v2).toBe(`${v1}-V2`);
    expect(verifierCarte(v1)?.statut).toBe('remplacee');
    expect(verifierCarte(v2)?.statut).toBe('valide');
    expect(actionsAdministratif.revoquerCarte(e.id, 'Usage frauduleux')).toBe(true);
    expect(verifierCarte(v2)?.statut).toBe('revoquee');
    expect(actionsAdministratif.revoquerCarte(e.id, 'Encore')).toBe(false);
    expect(verifierCarte(`${v1}-V3`)).toBeNull();
    const sansCarte = scolarite.lire().eleves.find((x) => x.classeId && !adm.cartesEmises[x.classeId])!;
    expect(carteEleve(sansCarte.id)).toBeNull();
  });
});

describe('séance annulée et journal des notifications (171, 178)', () => {
  it('annuler : motif obligatoire, familles prévenues, plus d’appel possible', () => {
    const se = vieScolaire.lire().seances.find((s) => s.appel === 'a-faire')!;
    const avant = envois.lire().envois.length;
    expect(actionsVieScolaire.annulerSeance(se.id, 'Non', 'Direction', '08:00')).toBe(0);
    const n = actionsVieScolaire.annulerSeance(se.id, 'Enseignant malade', 'Direction', '08:00');
    expect(n).toBe(scolarite.lire().eleves.filter((e) => e.classeId === se.classeId && e.tuteurs.length).length);
    expect(envois.lire().envois.length).toBe(avant + n);
    expect(envois.lire().envois[0]).toMatchObject({ objet: 'Séance annulée', statut: 'envoyee', canal: 'sms' });
    expect(actionsVieScolaire.validerAppel(se.id, {}, false)).toBe(false);
    expect(actionsVieScolaire.annulerSeance(se.id, 'Deuxième annulation', 'Direction', '08:05')).toBe(0);
  });

  it('relancer : réussite, ou abandon après la 3e tentative', () => {
    expect(actionsEnvois.relancer('env3')).toBe('echouee');
    expect(actionsEnvois.relancer('env3')).toBe('abandonnee');
    expect(envois.lire().envois.find((x) => x.id === 'env3')!.tentatives).toHaveLength(MAX_TENTATIVES);
    expect(actionsEnvois.relancer('env3')).toBeNull();
    const autre = envois.lire().envois.find((x) => x.statut === 'echouee' && !x.injoignable)!;
    expect(actionsEnvois.relancer(autre.id)).toBe('envoyee');
  });
});

describe('offres SaaS (181)', () => {
  it('contrôle une offre et fige le prix des écoles déjà abonnées', () => {
    const offres = plateforme.lire().offres;
    expect(erreurOffre({ nom: 'Essentiel', prixParEleve: 300, smsParEleve: 2, modules: ['Scolarité'] }, offres)).toMatch(/déjà ce nom/);
    expect(erreurOffre({ nom: 'Primaire', prixParEleve: 310, smsParEleve: 2, modules: ['Scolarité'] }, offres)).toMatch(/pas de 25/);
    expect(erreurOffre({ nom: 'Primaire', prixParEleve: 300, smsParEleve: 2, modules: [] }, offres)).toMatch(/module/);
    const calavi = () => plateforme.lire().ecoles.find((e) => e.id === 'e-calavi')!;
    const etab = offres.find((o) => o.id === 'o-etablissement')!;
    expect(actionsPlateforme.modifierOffre({ ...etab, prixParEleve: 550 })).toBe(true);
    expect(calavi().prixParEleve).toBe(500);
    expect(actionsPlateforme.changerOffre('e-calavi', 'o-pilote')).toBe(false);
    expect(actionsPlateforme.changerOffre('e-calavi', 'o-groupe')).toBe(true);
    expect(calavi()).toMatchObject({ offreId: 'o-groupe', prixParEleve: 450 });
    expect(calavi().historique?.some((h) => h.texte.includes('Groupe scolaire'))).toBe(true);
  });
});
