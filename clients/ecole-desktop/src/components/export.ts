// Téléchargement de fichiers produits dans l'app (CSV lisible par Excel en français).

export type Cellule = string | number | null | undefined;

const echapper = (v: Cellule) => {
  const s = v === null || v === undefined ? '' : typeof v === 'number' ? String(v).replace('.', ',') : v;
  return /[;"\r\n]/.test(s) ? `"${s.replace(/"/g, '""')}"` : s;
};

/** Séparateur « ; » et BOM UTF-8 : Excel (réglages français) ouvre le fichier avec les accents. */
export function texteCsv(lignes: Cellule[][]) {
  return '﻿' + lignes.map((l) => l.map(echapper).join(';')).join('\r\n');
}

export function telecharger(nom: string, contenu: Blob) {
  const url = URL.createObjectURL(contenu);
  const a = document.createElement('a');
  a.href = url;
  a.download = nom;
  document.body.appendChild(a);
  a.click();
  a.remove();
  setTimeout(() => URL.revokeObjectURL(url), 1000);
}

export function telechargerCsv(nom: string, lignes: Cellule[][]) {
  telecharger(nom, new Blob([texteCsv(lignes)], { type: 'text/csv;charset=utf-8' }));
}

/** Lit un fichier choisi par l'utilisateur en data URL (aperçu d'image ou de PDF). */
export function lireFichier(fichier: File): Promise<string> {
  return new Promise((ok, ko) => {
    const r = new FileReader();
    r.onload = () => ok(String(r.result));
    r.onerror = () => ko(r.error);
    r.readAsDataURL(fichier);
  });
}

/** Data URL → Blob, sans fetch (la CSP n'autorise pas data: en connexion). */
export function blobDepuisDataUrl(dataUrl: string) {
  const [entete, donnees] = dataUrl.split(',', 2);
  const type = /data:([^;]+)/.exec(entete)?.[1] ?? 'application/octet-stream';
  const binaire = atob(donnees);
  const octets = new Uint8Array(binaire.length);
  for (let i = 0; i < binaire.length; i++) octets[i] = binaire.charCodeAt(i);
  return new Blob([octets], { type });
}
