import { useEffect, useState } from 'react';
import { passerelle } from './passerelle';

// Une image par élève et par version, gardée pour la session (adresse blob: réutilisée par toutes les listes).
const cache = new Map<string, Promise<string | null>>();

function photo(eleveId: string, version: string) {
  const cle = `${eleveId}:${version}`;
  let promesse = cache.get(cle);
  if (!promesse) {
    promesse = passerelle
      .fichier(`/api/scolarite/v1/eleves/${eleveId}/photo`)
      .then((blob) => (blob.type.startsWith('image/') ? URL.createObjectURL(blob) : null))
      .catch(() => null);
    cache.set(cle, promesse);
  }
  return promesse;
}

/** Adresse affichable de la photo d'un élève sur le serveur, nulle tant qu'elle n'est pas chargée ou s'il n'en a pas. */
export function usePhotoServeur(eleveId: string, version: string | undefined) {
  const [url, setUrl] = useState<string | null>(null);
  useEffect(() => {
    if (!version) return setUrl(null);
    let actif = true;
    void photo(eleveId, version).then((u) => actif && setUrl(u));
    return () => {
      actif = false;
    };
  }, [eleveId, version]);
  return url;
}
