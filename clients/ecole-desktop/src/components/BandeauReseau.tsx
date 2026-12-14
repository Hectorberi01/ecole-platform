import { useEffect, useRef, useState } from 'react';
import { RotateCw, WifiOff } from 'lucide-react';
import { reseau, verifier } from '../api/http/reseau';
import { useStore } from '../demo/store';
import { notifier } from './toast';

/** Coupure réseau : pastille en bas de la fenêtre, nouvelle tentative automatique ; message au retour. */
export function BandeauReseau() {
  const { joignable, prochaineTentative, retours } = useStore(reseau);
  const [maintenant, setMaintenant] = useState(Date.now());
  const [essai, setEssai] = useState(false);
  const premierRendu = useRef(true);

  useEffect(() => {
    if (joignable) return;
    const id = window.setInterval(() => setMaintenant(Date.now()), 1000);
    return () => window.clearInterval(id);
  }, [joignable]);

  useEffect(() => {
    if (premierRendu.current) {
      premierRendu.current = false;
      return;
    }
    if (retours > 0) notifier('Connexion rétablie : les données sont rechargées.', 'bon');
  }, [retours]);

  if (joignable) return null;
  const secondes = prochaineTentative ? Math.max(0, Math.ceil((prochaineTentative - maintenant) / 1000)) : null;
  return (
    <div className="bandeau-reseau" role="status" aria-live="polite">
      <WifiOff size={16} aria-hidden />
      <span>
        <strong>Pas de connexion au serveur.</strong>{' '}
        <span className="bandeau-reseau-detail">{essai ? 'Vérification…' : secondes !== null ? `Nouvelle tentative dans ${secondes} s.` : 'Nouvelle tentative bientôt.'}</span>
      </span>
      <button
        className="btn btn-fantome"
        disabled={essai}
        onClick={() => {
          setEssai(true);
          void verifier().finally(() => setEssai(false));
        }}
      >
        <RotateCw size={14} aria-hidden className={essai ? 'spin' : undefined} /> Réessayer
      </button>
    </div>
  );
}
