import { useCallback, useEffect, useRef, useState, type AnimationEvent, type ReactNode } from 'react';
import { createPortal } from 'react-dom';
import { X } from 'lucide-react';
import { FermetureDialogue, useFermetureAnimee } from './fermeture';
import { Champ, Zone } from './formulaire';

/**
 * Fermeture animée : la surface repart par le chemin d'arrivée, puis fermer() est appelé.
 * Une seconde demande pendant la sortie ferme tout de suite.
 */
function useSortie(fermer: () => void) {
  const [sortant, setSortant] = useState(false);
  const fini = useRef(false);
  const terminer = useCallback(() => {
    if (fini.current) return;
    fini.current = true;
    fermer();
  }, [fermer]);
  const demander = useCallback(() => {
    if (sortant) return terminer();
    setSortant(true);
    // Filet de sécurité si l'animation ne se termine pas (onglet masqué, rendu sans CSS).
    window.setTimeout(terminer, 320);
  }, [sortant, terminer]);
  // Fin de la sortie de la surface (dialogue ou panneau), pas du voile.
  const finAnimation = (e: AnimationEvent) => {
    if (sortant && e.target !== e.currentTarget && e.animationName.endsWith('-sortie')) terminer();
  };
  return { sortant, demander, finAnimation };
}

function BoutonAnnuler({ fermer }: { fermer: () => void }) {
  const fermerAnime = useFermetureAnimee(fermer);
  return (
    <button className="btn btn-secondaire" onClick={fermerAnime}>
      Annuler
    </button>
  );
}

function useEchap(fermer: () => void) {
  useEffect(() => {
    const f = (e: KeyboardEvent) => e.key === 'Escape' && fermer();
    window.addEventListener('keydown', f);
    return () => window.removeEventListener('keydown', f);
  }, [fermer]);
}

export function Dialogue({
  titre,
  fermer,
  children,
  actions,
  large,
}: {
  titre: string;
  fermer: () => void;
  children: ReactNode;
  actions?: ReactNode;
  large?: boolean;
}) {
  const { sortant, demander, finAnimation } = useSortie(fermer);
  useEchap(demander);
  const ref = useRef<HTMLDivElement>(null);
  useEffect(() => {
    ref.current?.focus();
  }, []);
  return createPortal(
    <div className={`overlay ${sortant ? 'sortie' : ''}`} onMouseDown={(e) => e.target === e.currentTarget && demander()} onAnimationEnd={finAnimation}>
      <div className={`dialog ${large ? 'dialog-lg' : ''}`} role="dialog" aria-modal aria-label={titre} tabIndex={-1} ref={ref}>
        <div className="dialog-head">
          <h2>{titre}</h2>
          <button className="icon-btn" onClick={demander} aria-label="Fermer">
            <X size={18} />
          </button>
        </div>
        <FermetureDialogue.Provider value={{ fermer, demander }}>
          <div className="dialog-body">{children}</div>
          {actions && <div className="dialog-actions">{actions}</div>}
        </FermetureDialogue.Provider>
      </div>
    </div>,
    document.body,
  );
}

/** Confirmation d'une action irréversible ; motif obligatoire si demandé. */
export function Confirmation({
  titre,
  message,
  consequences,
  motif,
  validerMotif,
  libelleAction,
  danger,
  fermer,
  confirmer,
}: {
  titre: string;
  message?: ReactNode;
  consequences?: string[];
  motif?: 'obligatoire' | 'facultatif';
  /** Règle métier sur le motif : message d'erreur, ou null s'il est valable. */
  validerMotif?: (motif: string) => string | null;
  libelleAction: string;
  danger?: boolean;
  fermer: () => void;
  confirmer: (motif: string) => void;
}) {
  const [texte, setTexte] = useState('');
  const erreur = validerMotif && texte.trim() ? validerMotif(texte) : null;
  const bloque = (motif === 'obligatoire' && texte.trim().length < 3) || !!erreur || (!!validerMotif && motif === 'obligatoire' && !texte.trim());
  return (
    <Dialogue
      titre={titre}
      fermer={fermer}
      actions={
        <>
          <BoutonAnnuler fermer={fermer} />
          <button
            className={`btn ${danger ? 'btn-danger' : 'btn-primaire'}`}
            disabled={bloque}
            onClick={() => {
              confirmer(texte.trim());
              fermer();
            }}
          >
            {libelleAction}
          </button>
        </>
      }
    >
      {message && <p>{message}</p>}
      {consequences && consequences.length > 0 && (
        <ul className="consequences">
          {consequences.map((c) => (
            <li key={c}>{c}</li>
          ))}
        </ul>
      )}
      {motif && (
        <Champ libelle={motif === 'obligatoire' ? 'Motif (obligatoire)' : 'Motif'} erreur={erreur ?? undefined}>
          <Zone valeur={texte} onChange={setTexte} />
        </Champ>
      )}
    </Dialogue>
  );
}

export function PanneauLateral({ titre, fermer, children, actions }: { titre: string; fermer: () => void; children: ReactNode; actions?: ReactNode }) {
  const { sortant, demander, finAnimation } = useSortie(fermer);
  useEchap(demander);
  return createPortal(
    <div className={`overlay overlay-side ${sortant ? 'sortie' : ''}`} onMouseDown={(e) => e.target === e.currentTarget && demander()} onAnimationEnd={finAnimation}>
      <aside className="side-panel" role="dialog" aria-modal aria-label={titre}>
        <div className="dialog-head">
          <h2>{titre}</h2>
          <button className="icon-btn" onClick={demander} aria-label="Fermer">
            <X size={18} />
          </button>
        </div>
        <FermetureDialogue.Provider value={{ fermer, demander }}>
          <div className="side-body">{children}</div>
          {actions && <div className="dialog-actions">{actions}</div>}
        </FermetureDialogue.Provider>
      </aside>
    </div>,
    document.body,
  );
}

/** Ouvre/ferme un dialogue : const [d, ouvrir, fermer] = useOuverture<T>(). */
export function useOuverture<T = true>(initiale: T | null = null) {
  const [valeur, setValeur] = useState<T | null>(initiale);
  return [valeur, (v: T) => setValeur(v), () => setValeur(null)] as const;
}
