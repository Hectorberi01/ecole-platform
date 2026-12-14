import { useRef, type ReactNode } from 'react';
import type { LucideIcon } from 'lucide-react';
import { Bouton } from './ui';

export function Champ({ libelle, aide, erreur, children, large }: { libelle: string; aide?: string; erreur?: string; children: ReactNode; large?: boolean }) {
  return (
    <label className={`field ${large ? 'field-wide' : ''}`}>
      <span className="field-label">{libelle}</span>
      {children}
      {erreur ? <span className="field-error">{erreur}</span> : aide ? <span className="field-hint">{aide}</span> : null}
    </label>
  );
}

export function Texte({
  valeur,
  onChange,
  placeholder,
  type = 'text',
  desactive,
}: {
  valeur: string;
  onChange: (v: string) => void;
  placeholder?: string;
  type?: 'text' | 'email' | 'tel' | 'date' | 'time' | 'password';
  desactive?: boolean;
}) {
  return <input className="input" type={type} value={valeur} placeholder={placeholder} disabled={desactive} onChange={(e) => onChange(e.target.value)} />;
}

export function Nombre({ valeur, onChange, min, max, etape }: { valeur: number | ''; onChange: (v: number | '') => void; min?: number; max?: number; etape?: number }) {
  return (
    <input
      className="input num-input"
      type="number"
      value={valeur}
      min={min}
      max={max}
      step={etape}
      onChange={(e) => onChange(e.target.value === '' ? '' : Number(e.target.value))}
    />
  );
}

export function Choix<T extends string>({
  valeur,
  onChange,
  options,
  vide,
  desactive,
}: {
  valeur: T | '';
  onChange: (v: T) => void;
  options: Array<{ valeur: T; libelle: string }>;
  vide?: string;
  desactive?: boolean;
}) {
  return (
    <select className="input" value={valeur} disabled={desactive} onChange={(e) => onChange(e.target.value as T)}>
      {vide !== undefined && <option value="">{vide}</option>}
      {options.map((o) => (
        <option key={o.valeur} value={o.valeur}>
          {o.libelle}
        </option>
      ))}
    </select>
  );
}

export function Zone({ valeur, onChange, lignes = 3, placeholder }: { valeur: string; onChange: (v: string) => void; lignes?: number; placeholder?: string }) {
  return <textarea className="input" rows={lignes} value={valeur} placeholder={placeholder} onChange={(e) => onChange(e.target.value)} />;
}

export function Case({ coche, onChange, children }: { coche: boolean; onChange: (v: boolean) => void; children: ReactNode }) {
  return (
    <label className="check">
      <input type="checkbox" checked={coche} onChange={(e) => onChange(e.target.checked)} />
      <span>{children}</span>
    </label>
  );
}

export function Interrupteur({ actif, onChange, libelle }: { actif: boolean; onChange: (v: boolean) => void; libelle: string }) {
  return (
    <button type="button" role="switch" aria-checked={actif} aria-label={libelle} className={`switch ${actif ? 'on' : ''}`} onClick={() => onChange(!actif)}>
      <span />
    </button>
  );
}

export function Formulaire({ children, colonnes = 2 }: { children: ReactNode; colonnes?: 1 | 2 | 3 }) {
  return <div className={`form form-${colonnes}`}>{children}</div>;
}

/** Zone de dépôt de fichier (démo : le fichier n'est pas lu). */
export function Depot({
  fichier,
  onChange,
  onFichier,
  accepte,
  texte,
}: {
  fichier: string | null;
  onChange: (nom: string | null) => void;
  /** Le fichier lui-même, pour l'envoyer au serveur. */
  onFichier?: (f: File | null) => void;
  accepte?: string;
  texte: string;
}) {
  return (
    <label className={`dropzone ${fichier ? 'filled' : ''}`}>
      <input
        type="file"
        accept={accepte}
        onChange={(e) => {
          onChange(e.target.files?.[0]?.name ?? null);
          onFichier?.(e.target.files?.[0] ?? null);
        }}
      />
      {fichier ? <strong>{fichier}</strong> : <span>{texte}</span>}
      <span className="small muted">{fichier ? 'Cliquer pour remplacer' : 'Glisser-déposer ou cliquer pour choisir'}</span>
    </label>
  );
}

/** Bouton qui ouvre le sélecteur de fichiers du système. */
export function BoutonFichier({ accepte, onFichier, icone, variante, children }: { accepte?: string; onFichier: (f: File) => void; icone?: LucideIcon; variante?: 'primaire' | 'secondaire' | 'fantome'; children: ReactNode }) {
  const ref = useRef<HTMLInputElement>(null);
  return (
    <>
      <input
        ref={ref}
        type="file"
        accept={accepte}
        hidden
        onChange={(e) => {
          const f = e.target.files?.[0];
          if (f) onFichier(f);
          e.target.value = '';
        }}
      />
      <Bouton icone={icone} variante={variante} onClick={() => ref.current?.click()}>
        {children}
      </Bouton>
    </>
  );
}
