// Générateur pseudo-aléatoire à graine fixe : les données de démo sont identiques à chaque lancement.
export function generateur(graine: number) {
  let s = graine >>> 0;
  const suivant = () => {
    s = (s + 0x6d2b79f5) >>> 0;
    let t = s;
    t = Math.imul(t ^ (t >>> 15), t | 1);
    t ^= t + Math.imul(t ^ (t >>> 7), t | 61);
    return ((t ^ (t >>> 14)) >>> 0) / 4294967296;
  };
  return {
    nombre: suivant,
    entier: (min: number, max: number) => min + Math.floor(suivant() * (max - min + 1)),
    choisir: <T,>(liste: readonly T[]) => liste[Math.floor(suivant() * liste.length)],
    vrai: (proba: number) => suivant() < proba,
  };
}

export const NOMS = [
  'Houénou', 'Dossou', 'Agbo', 'Ahouansou', 'Hounkpatin', 'Adjovi', 'Gbaguidi', 'Tossou', 'Akakpo', 'Amoussou',
  'Dansou', 'Soumanou', 'Houngbo', 'Bello', 'Zinsou', 'Kpadonou', 'Djossou', 'Yessoufou', 'Gnonlonfoun', 'Hounsou',
  'Ahouandjinou', 'Sossou', 'Agossou', 'Assogba', 'Kiki', 'Adjaho', 'Fagla', 'Codjia', 'Lokossou', 'Azonhiho',
] as const;

export const PRENOMS_G = [
  'Koffi', 'Rodrigue', 'Ulrich', 'Brice', 'Sènan', 'Moïse', 'Jean-Eudes', 'Mahugnon', 'Élie', 'Gildas',
  'Romaric', 'Fiacre', 'Hermann', 'Landry', 'Arnaud', 'Pacôme', 'Dossa', 'Kévin', 'Wilfried', 'Christian',
] as const;

export const PRENOMS_F = [
  'Afiavi', 'Grâce', 'Rachidatou', 'Fifamè', 'Aïcha', 'Christelle', 'Esther', 'Sèna', 'Mariette', 'Prisca',
  'Nadège', 'Bénédicta', 'Carine', 'Larissa', 'Yolande', 'Aurore', 'Mirabelle', 'Gisèle', 'Sandrine', 'Edwige',
] as const;

export function telephone(r: ReturnType<typeof generateur>) {
  const d = () => String(r.entier(10, 99));
  return `+229 01 ${r.choisir(['97', '96', '66', '61', '90', '94'])} ${d()} ${d()} ${d()}`;
}
