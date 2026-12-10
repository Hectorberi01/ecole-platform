import type { ReactNode } from 'react';
import { Check } from 'lucide-react';

export function Onglets<T extends string>({ onglets, actif, onChange }: { onglets: Array<{ valeur: T; libelle: string; compteur?: number }>; actif: T; onChange: (v: T) => void }) {
  return (
    <div className="tabs" role="tablist">
      {onglets.map((o) => (
        <button key={o.valeur} role="tab" aria-selected={o.valeur === actif} className={o.valeur === actif ? 'on' : ''} onClick={() => onChange(o.valeur)}>
          {o.libelle}
          {o.compteur !== undefined && <span className="count">{o.compteur}</span>}
        </button>
      ))}
    </div>
  );
}

export function Etapes({ etapes, courante }: { etapes: string[]; courante: number }) {
  return (
    <ol className="stepper">
      {etapes.map((e, i) => (
        <li key={e} className={i < courante ? 'done' : i === courante ? 'current' : ''}>
          <span className="step-dot">{i < courante ? <Check size={14} /> : i + 1}</span>
          <span>{e}</span>
        </li>
      ))}
    </ol>
  );
}

/** Frise verticale ou horizontale d'un cycle de vie (transferts, etc.). */
export function Frise({ etapes, atteinte, annule }: { etapes: Array<{ libelle: string; date?: string; note?: string }>; atteinte: number; annule?: boolean }) {
  return (
    <ol className={`timeline ${annule ? 'cancelled' : ''}`}>
      {etapes.map((e, i) => (
        <li key={e.libelle} className={i <= atteinte ? 'done' : ''}>
          <span className="tl-dot" />
          <div>
            <strong>{e.libelle}</strong>
            {e.date && <span className="muted small"> · {e.date}</span>}
            {e.note && <div className="small muted">{e.note}</div>}
          </div>
        </li>
      ))}
    </ol>
  );
}

export function BarreActions({ children }: { children: ReactNode }) {
  return <div className="toolbar">{children}</div>;
}

export function Jauge({ valeur, max, alerte }: { valeur: number; max: number; alerte?: boolean }) {
  const p = Math.min(100, (valeur / max) * 100);
  return (
    <span className="progress-cell">
      <span className={`progress ${alerte ? 'progress-alert' : ''}`}>
        <span style={{ width: `${p}%` }} />
      </span>
      {valeur}/{max}
    </span>
  );
}
