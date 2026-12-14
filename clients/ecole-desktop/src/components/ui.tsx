import type { ReactNode } from 'react';
import { Link } from 'react-router-dom';
import { AlertTriangle, ArrowLeft, CheckCircle2, CircleDot, Info, Loader2, OctagonAlert, RotateCw, WifiOff, type LucideIcon } from 'lucide-react';
import { useFermetureAnimee } from './fermeture';

export function PageHeader({ titre, sousTitre, actions, retour }: { titre: string; sousTitre?: ReactNode; actions?: ReactNode; retour?: string }) {
  return (
    <header className="page-header">
      <div>
        {retour && (
          <Link to={retour} className="back-link">
            <ArrowLeft size={14} aria-hidden /> Retour
          </Link>
        )}
        <h1>{titre}</h1>
        {sousTitre && <p className="muted">{sousTitre}</p>}
      </div>
      {actions && <div className="page-actions">{actions}</div>}
    </header>
  );
}

export function Card({
  titre,
  sousTitre,
  action,
  children,
  className = '',
}: {
  titre?: string;
  sousTitre?: string;
  action?: ReactNode;
  children: ReactNode;
  className?: string;
}) {
  return (
    <section className={`card ${className}`}>
      {(titre || action) && (
        <div className="card-head">
          <div>
            {titre && <h2>{titre}</h2>}
            {sousTitre && <p className="muted small">{sousTitre}</p>}
          </div>
          {action}
        </div>
      )}
      {children}
    </section>
  );
}

export function StatTile({
  libelle,
  valeur,
  unite,
  detail,
  icone: Icone,
  statut,
}: {
  libelle: string;
  valeur: string;
  unite?: string;
  detail?: ReactNode;
  icone?: LucideIcon;
  statut?: { ton: Ton; texte: string };
}) {
  return (
    <div className="stat">
      <div className="stat-label">
        {Icone && <Icone size={16} aria-hidden />}
        <span>{libelle}</span>
      </div>
      <div className="stat-value">
        {valeur}
        {unite && <span className="stat-unit">{unite}</span>}
      </div>
      {detail && <div className="stat-detail muted small">{detail}</div>}
      {statut && <Badge ton={statut.ton}>{statut.texte}</Badge>}
    </div>
  );
}

export type Ton = 'bon' | 'attention' | 'serieux' | 'critique' | 'neutre' | 'info';

const ICONES_TON: Record<Ton, LucideIcon> = {
  bon: CheckCircle2,
  attention: AlertTriangle,
  serieux: AlertTriangle,
  critique: OctagonAlert,
  neutre: CircleDot,
  info: Info,
};

/** Statut toujours accompagné d'une icône et d'un libellé, jamais la couleur seule. */
export function Badge({ ton, children }: { ton: Ton; children: ReactNode }) {
  const Icone = ICONES_TON[ton];
  return (
    <span className={`badge badge-${ton}`}>
      <Icone size={13} aria-hidden />
      {children}
    </span>
  );
}

export interface Colonne<T> {
  cle: string;
  libelle: string;
  align?: 'gauche' | 'droite';
  rendu: (ligne: T) => ReactNode;
}

export function Tableau<T>({ colonnes, lignes, vide = 'Rien à afficher.' }: { colonnes: Colonne<T>[]; lignes: T[]; vide?: string }) {
  if (lignes.length === 0) return <p className="empty">{vide}</p>;
  return (
    <div className="table-wrap">
      <table>
        <thead>
          <tr>
            {colonnes.map((c) => (
              <th key={c.cle} className={c.align === 'droite' ? 'num' : undefined}>
                {c.libelle}
              </th>
            ))}
          </tr>
        </thead>
        <tbody>
          {lignes.map((l, i) => (
            <tr key={i}>
              {colonnes.map((c) => (
                <td key={c.cle} className={c.align === 'droite' ? 'num' : undefined}>
                  {c.rendu(l)}
                </td>
              ))}
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}

export function Liste({ children }: { children: ReactNode }) {
  return <ul className="list">{children}</ul>;
}

export function Segmente<T extends string>({
  options,
  valeur,
  onChange,
  libelle,
}: {
  options: Array<{ valeur: T; libelle: string }>;
  valeur: T;
  onChange: (v: T) => void;
  libelle: string;
}) {
  return (
    <div className="segmented" role="radiogroup" aria-label={libelle}>
      {options.map((o) => (
        <button key={o.valeur} role="radio" aria-checked={o.valeur === valeur} className={o.valeur === valeur ? 'on' : ''} onClick={() => onChange(o.valeur)}>
          {o.libelle}
        </button>
      ))}
    </div>
  );
}

export function Bouton({
  children,
  variante = 'secondaire',
  icone: Icone,
  onClick,
  desactive,
  titre,
}: {
  children: ReactNode;
  variante?: 'primaire' | 'secondaire' | 'fantome' | 'danger';
  icone?: LucideIcon;
  onClick?: () => void;
  desactive?: boolean;
  titre?: string;
}) {
  // Dans un dialogue, « Annuler » ou « Fermer » passe par la sortie animée.
  const action = useFermetureAnimee(onClick);
  return (
    <button
      className={`btn btn-${variante}`}
      disabled={desactive}
      title={titre}
      aria-label={children === '' || children === undefined ? titre : undefined}
      onClick={(e) => {
        e.stopPropagation();
        action?.();
      }}
    >
      {Icone && <Icone size={16} aria-hidden />}
      {children}
    </button>
  );
}

export function Chargement() {
  return (
    <div className="state">
      <Loader2 className="spin" size={22} aria-hidden />
      <span>Chargement…</span>
    </div>
  );
}

/** Écran en erreur ; hors ligne : explication, rechargement automatique au retour de la connexion, et bouton Réessayer. */
export function Erreur({ message, horsLigne, reessayer }: { message: string; horsLigne?: boolean; reessayer?: () => void }) {
  if (horsLigne)
    return (
      <div className="state state-hors-ligne" role="alert">
        <WifiOff size={28} aria-hidden />
        <strong>Pas de connexion au serveur</strong>
        <span className="muted small">L’écran se rechargera tout seul dès que la connexion reviendra.</span>
        {reessayer && (
          <button className="btn" onClick={reessayer}>
            <RotateCw size={16} aria-hidden /> Réessayer maintenant
          </button>
        )}
      </div>
    );
  return (
    <div className="state state-error" role="alert">
      <OctagonAlert size={22} aria-hidden />
      <div>
        <strong>Impossible d’afficher cet écran.</strong>
        <div className="muted small">{message}</div>
      </div>
      {reessayer && (
        <button className="btn" onClick={reessayer}>
          <RotateCw size={16} aria-hidden /> Réessayer
        </button>
      )}
    </div>
  );
}

export function Grille({ colonnes, children }: { colonnes: 2 | 3 | 4 | 5 | 6; children: ReactNode }) {
  return <div className={`grid grid-${colonnes}`}>{children}</div>;
}

export function Vide({ icone: Icone, titre, texte, action }: { icone: LucideIcon; titre: string; texte?: string; action?: ReactNode }) {
  return (
    <div className="empty-state">
      <Icone size={28} aria-hidden />
      <strong>{titre}</strong>
      {texte && <p className="muted">{texte}</p>}
      {action}
    </div>
  );
}

/** Paire libellé / valeur pour les fiches. */
export function Infos({ lignes }: { lignes: Array<[string, ReactNode]> }) {
  return (
    <dl className="infos">
      {lignes.map(([l, v]) => (
        <div key={l}>
          <dt>{l}</dt>
          <dd>{v}</dd>
        </div>
      ))}
    </dl>
  );
}
