import { useMemo, useState, type ReactNode } from 'react';
import { ChevronLeft, ChevronRight, Search } from 'lucide-react';
import type { Colonne } from './ui';

export interface Filtre<T> {
  libelle: string;
  options: Array<{ valeur: string; libelle: string }>;
  garde: (ligne: T, valeur: string) => boolean;
}

/** Tableau avec recherche, filtres, pagination et sélection facultative. */
export function TableauDonnees<T>({
  lignes,
  colonnes,
  cle,
  recherche,
  placeholder = 'Rechercher…',
  filtres = [],
  parPage = 10,
  onLigne,
  selection,
  actionsSelection,
  vide = 'Aucun résultat.',
  outils,
}: {
  lignes: T[];
  colonnes: Colonne<T>[];
  cle: (l: T) => string;
  recherche?: (l: T) => string;
  placeholder?: string;
  filtres?: Filtre<T>[];
  parPage?: number;
  onLigne?: (l: T) => void;
  selection?: { choisis: Set<string>; changer: (s: Set<string>) => void };
  actionsSelection?: ReactNode;
  vide?: string;
  outils?: ReactNode;
}) {
  const [texte, setTexte] = useState('');
  const [valeurs, setValeurs] = useState<string[]>(filtres.map(() => ''));
  const [page, setPage] = useState(0);

  const filtrees = useMemo(() => {
    const t = texte.trim().toLowerCase();
    return lignes.filter(
      (l) => (!t || !recherche || recherche(l).toLowerCase().includes(t)) && filtres.every((f, i) => !valeurs[i] || f.garde(l, valeurs[i])),
    );
  }, [lignes, texte, valeurs, filtres, recherche]);

  const pages = Math.max(1, Math.ceil(filtrees.length / parPage));
  const p = Math.min(page, pages - 1);
  const visibles = filtrees.slice(p * parPage, (p + 1) * parPage);
  const tousCoches = selection && visibles.length > 0 && visibles.every((l) => selection.choisis.has(cle(l)));

  const basculer = (id: string) => {
    if (!selection) return;
    const s = new Set(selection.choisis);
    if (s.has(id)) s.delete(id);
    else s.add(id);
    selection.changer(s);
  };

  return (
    <div className="data-table">
      <div className="toolbar">
        {recherche && (
          <div className="search">
            <Search size={16} aria-hidden />
            <input
              value={texte}
              placeholder={placeholder}
              aria-label="Rechercher"
              onChange={(e) => {
                setTexte(e.target.value);
                setPage(0);
              }}
            />
          </div>
        )}
        {filtres.map((f, i) => (
          <select
            key={f.libelle}
            className="input input-inline"
            aria-label={f.libelle}
            value={valeurs[i]}
            onChange={(e) => {
              const v = [...valeurs];
              v[i] = e.target.value;
              setValeurs(v);
              setPage(0);
            }}
          >
            <option value="">{f.libelle} : tous</option>
            {f.options.map((o) => (
              <option key={o.valeur} value={o.valeur}>
                {o.libelle}
              </option>
            ))}
          </select>
        ))}
        <div className="toolbar-end">{outils}</div>
      </div>
      {selection && selection.choisis.size > 0 && (
        <div className="selection-bar">
          <strong>{selection.choisis.size} sélectionné(s)</strong>
          {actionsSelection}
          <button className="btn btn-fantome" onClick={() => selection.changer(new Set())}>
            Désélectionner
          </button>
        </div>
      )}
      {filtrees.length === 0 ? (
        <p className="empty">{vide}</p>
      ) : (
        <div className="table-wrap">
          <table>
            <thead>
              <tr>
                {selection && (
                  <th className="col-check">
                    <input
                      type="checkbox"
                      aria-label="Tout sélectionner"
                      checked={!!tousCoches}
                      onChange={() => {
                        const s = new Set(selection.choisis);
                        visibles.forEach((l) => (tousCoches ? s.delete(cle(l)) : s.add(cle(l))));
                        selection.changer(s);
                      }}
                    />
                  </th>
                )}
                {colonnes.map((c) => (
                  <th key={c.cle} className={c.align === 'droite' ? 'num' : undefined}>
                    {c.libelle}
                  </th>
                ))}
              </tr>
            </thead>
            <tbody>
              {visibles.map((l) => (
                <tr key={cle(l)} className={onLigne ? 'clickable' : undefined} onClick={onLigne ? () => onLigne(l) : undefined}>
                  {selection && (
                    <td className="col-check" onClick={(e) => e.stopPropagation()}>
                      <input type="checkbox" aria-label="Sélectionner" checked={selection.choisis.has(cle(l))} onChange={() => basculer(cle(l))} />
                    </td>
                  )}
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
      )}
      {filtrees.length > parPage && (
        <div className="pager">
          <span className="muted small">
            {p * parPage + 1}–{Math.min((p + 1) * parPage, filtrees.length)} sur {filtrees.length}
          </span>
          <button className="icon-btn" disabled={p === 0} onClick={() => setPage(p - 1)} aria-label="Page précédente">
            <ChevronLeft size={16} />
          </button>
          <button className="icon-btn" disabled={p >= pages - 1} onClick={() => setPage(p + 1)} aria-label="Page suivante">
            <ChevronRight size={16} />
          </button>
        </div>
      )}
    </div>
  );
}
