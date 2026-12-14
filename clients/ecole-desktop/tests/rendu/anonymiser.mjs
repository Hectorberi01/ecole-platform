// Jeu de données des tests de rendu : réponses de la prod locale, anonymisées.
// Usage : node tests/rendu/anonymiser.mjs <dossier des captures> [tests/rendu/donnees]
// Noms et prénoms des personnes, téléphones et e-mails sont remplacés de façon stable (même source, même pseudonyme).
import { createHash } from 'node:crypto';
import { mkdirSync, readdirSync, readFileSync, statSync, writeFileSync } from 'node:fs';
import { join, relative } from 'node:path';

const [source, cible = 'tests/rendu/donnees'] = process.argv.slice(2);
if (!source) {
  console.error('Usage : node tests/rendu/anonymiser.mjs <dossier des captures> [dossier cible]');
  process.exit(1);
}

// Fichiers lus par les tests (les autres captures ne sont pas reprises).
const IGNORES = new Set(['seances-all.json']);
const CHAMPS_NOM = ['demandeur', 'eleve', 'auteur', 'expediteur', 'enseignant', 'tuteur', 'nomComplet'];
const CHAMPS_TEXTE = ['sujet', 'description', 'dernierMessage', 'corps', 'titre', 'texte', 'objet', 'motif'];
const SYLLABES = ['ka', 'lo', 'mi', 'na', 'so', 'tu', 'de', 'vi', 'ba', 'ri', 'ze', 'fo', 'ya', 'gu', 'pe', 'wo', 'ki', 'da', 'me', 'ro'];

// « nom » désigne une personne quand l'objet a des prénoms ou un rôle (sinon : classe, école, grille…).
const estPersonne = (x) => typeof x.prenoms === 'string' || typeof x.role === 'string' || Array.isArray(x.roles);

const empreinte = (texte) => createHash('sha256').update(texte).digest();
const capitaliser = (m) => m.charAt(0).toUpperCase() + m.slice(1);

function pseudonyme(mot) {
  const h = empreinte(mot);
  const longueur = 2 + (h[0] % 2);
  const sortie = Array.from({ length: longueur }, (_, i) => SYLLABES[h[i + 1] % SYLLABES.length]).join('');
  return mot === mot.toUpperCase() ? sortie.toUpperCase() : capitaliser(sortie);
}

function telephone(valeur) {
  const h = empreinte(valeur);
  const chiffres = Array.from({ length: 8 }, (_, i) => h[i] % 10).join('');
  return valeur.startsWith('+') ? `+22901${chiffres}` : `01${chiffres}`;
}

const lire = (dossier) =>
  readdirSync(dossier).flatMap((nom) => {
    const chemin = join(dossier, nom);
    return statSync(chemin).isDirectory() ? lire(chemin) : nom.endsWith('.json') && !IGNORES.has(nom) ? [chemin] : [];
  });

const fichiers = lire(source).map((chemin) => ({ chemin, donnees: JSON.parse(readFileSync(chemin, 'utf8')) }));

// 1. Mots des noms de personnes : objets qui portent « prenoms », et champs de nom complet.
const mots = new Set();
const ajouter = (texte) => String(texte).split(/[\s-]+/).filter((m) => m.length > 1).forEach((m) => mots.add(m));
function collecter(x) {
  if (Array.isArray(x)) return x.forEach(collecter);
  if (!x || typeof x !== 'object') return;
  if (estPersonne(x)) {
    if (typeof x.prenoms === 'string') ajouter(x.prenoms);
    if (typeof x.nom === 'string') ajouter(x.nom);
  }
  for (const champ of CHAMPS_NOM) if (typeof x[champ] === 'string') ajouter(x[champ]);
  Object.values(x).forEach(collecter);
}
fichiers.forEach((f) => collecter(f.donnees));

const remplacer = (texte) => texte.replace(/[\p{L}]+/gu, (m) => (mots.has(m) ? pseudonyme(m) : m));

// 2. Réécriture.
function anonymiser(x, cle) {
  if (Array.isArray(x)) return x.map((y) => anonymiser(y, cle));
  if (x && typeof x === 'object') {
    const personne = estPersonne(x);
    return Object.fromEntries(
      Object.entries(x).map(([k, v]) => {
        if (typeof v !== 'string') return [k, anonymiser(v, k)];
        if (k === 'prenoms' || (k === 'nom' && personne) || CHAMPS_NOM.includes(k) || CHAMPS_TEXTE.includes(k)) return [k, remplacer(v)];
        if (/telephone|numeroPayeur/i.test(k)) return [k, telephone(v)];
        if (/email/i.test(k)) return [k, `${pseudonyme(v).toLowerCase()}@exemple.bj`];
        return [k, v];
      }),
    );
  }
  return x;
}

for (const { chemin, donnees } of fichiers) {
  const sortie = join(cible, relative(source, chemin));
  mkdirSync(join(sortie, '..'), { recursive: true });
  writeFileSync(sortie, JSON.stringify(anonymiser(donnees)));
}
console.log(`${fichiers.length} fichiers anonymisés dans ${cible} (${mots.size} noms remplacés).`);
