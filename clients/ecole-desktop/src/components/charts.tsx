import { useState, type ReactNode } from 'react';
import {
  Bar,
  BarChart,
  CartesianGrid,
  LabelList,
  Line,
  LineChart,
  ResponsiveContainer,
  Tooltip,
  XAxis,
  YAxis,
  type TooltipContentProps,
} from 'recharts';
import type { NameType, ValueType } from 'recharts/types/component/DefaultTooltipContent';
import { BarChart3, Table2 } from 'lucide-react';
import { useTheme } from '../session/Theme';
import { Tableau } from './ui';

// Règles : barres <= 24 px à bout arrondi, lignes 2 px, grille horizontale fine,
// légende dès 2 séries, infobulle au survol, vue tableau toujours disponible.

export interface Serie {
  cle: string;
  libelle: string;
}

type Ligne = Record<string, string | number>;

interface BaseProps {
  donnees: Ligne[];
  cleX: string;
  libelleX: string;
  series: Serie[];
  format: (v: number) => string;
  formatAxe?: (v: number) => string;
  hauteur?: number;
}

type ProprietesInfobulle = Pick<TooltipContentProps<ValueType, NameType>, 'active' | 'payload' | 'label'> & { format: (v: number) => string };

function Infobulle({ active, payload, label, format }: ProprietesInfobulle) {
  if (!active || !payload?.length) return null;
  return (
    <div className="tooltip">
      <div className="tooltip-title">{label}</div>
      {payload.map((p) => (
        <div key={String(p.dataKey)} className="tooltip-row">
          <span className="key" style={{ background: p.color }} />
          <span>{p.name}</span>
          <strong>{format(Number(p.value))}</strong>
        </div>
      ))}
    </div>
  );
}

function Legende({ series, couleurs }: { series: Serie[]; couleurs: readonly string[] }) {
  if (series.length < 2) return null;
  return (
    <div className="legend">
      {series.map((s, i) => (
        <span key={s.cle}>
          <span className="key" style={{ background: couleurs[i] }} />
          {s.libelle}
        </span>
      ))}
    </div>
  );
}

/** Bascule graphique / tableau : l'identité et les valeurs ne passent jamais par la couleur seule. */
function AvecTableau({ props, children }: { props: BaseProps; children: ReactNode }) {
  const [tableau, setTableau] = useState(false);
  const colonnes = [
    { cle: props.cleX, libelle: props.libelleX, rendu: (l: Ligne) => l[props.cleX] },
    ...props.series.map((s) => ({ cle: s.cle, libelle: s.libelle, align: 'droite' as const, rendu: (l: Ligne) => props.format(Number(l[s.cle])) })),
  ];
  return (
    <div className="chart">
      <button className="chart-toggle" onClick={() => setTableau((t) => !t)} aria-label={tableau ? 'Voir le graphique' : 'Voir le tableau'} title={tableau ? 'Graphique' : 'Tableau'}>
        {tableau ? <BarChart3 size={15} /> : <Table2 size={15} />}
      </button>
      {tableau ? <Tableau colonnes={colonnes} lignes={props.donnees} /> : children}
    </div>
  );
}

export function Colonnes(props: BaseProps) {
  const { couleurs } = useTheme();
  const { donnees, cleX, series, format, formatAxe = format, hauteur = 260 } = props;
  return (
    <AvecTableau props={props}>
      <Legende series={series} couleurs={couleurs.serie} />
      <ResponsiveContainer width="100%" height={hauteur}>
        <BarChart data={donnees} margin={{ top: 8, right: 8, left: 0, bottom: 0 }} barGap={2} barCategoryGap="28%">
          <CartesianGrid vertical={false} stroke={couleurs.grille} />
          <XAxis dataKey={cleX} tickLine={false} axisLine={{ stroke: couleurs.axe }} tick={{ fill: couleurs.texteSecondaire, fontSize: 12 }} />
          <YAxis tickFormatter={formatAxe} tickLine={false} axisLine={false} width={56} tick={{ fill: couleurs.texteSecondaire, fontSize: 12 }} />
          <Tooltip cursor={{ fill: couleurs.grille, opacity: 0.5 }} content={(p) => <Infobulle {...p} format={format} />} />
          {series.map((s, i) => (
            <Bar key={s.cle} dataKey={s.cle} name={s.libelle} fill={couleurs.serie[i]} maxBarSize={24} radius={[4, 4, 0, 0]} isAnimationActive={false} />
          ))}
        </BarChart>
      </ResponsiveContainer>
    </AvecTableau>
  );
}

/** Barres horizontales, une série, valeur au bout de chaque barre. */
export function Barres(props: BaseProps & { formatEtiquette?: (v: number) => string; largeurAxe?: number }) {
  const { couleurs } = useTheme();
  const { donnees, cleX, series, format, formatEtiquette = format } = props;
  const serie = series[0];
  const hauteur = props.hauteur ?? Math.max(160, donnees.length * 36 + 16);
  return (
    <AvecTableau props={props}>
      <ResponsiveContainer width="100%" height={hauteur}>
        <BarChart data={donnees} layout="vertical" margin={{ top: 4, right: 96, left: 0, bottom: 4 }} barCategoryGap="30%">
          <CartesianGrid horizontal={false} stroke={couleurs.grille} />
          <XAxis type="number" hide />
          <YAxis type="category" dataKey={cleX} tickLine={false} axisLine={{ stroke: couleurs.axe }} width={props.largeurAxe ?? 120} tick={{ fill: couleurs.texte, fontSize: 12 }} />
          <Tooltip cursor={{ fill: couleurs.grille, opacity: 0.5 }} content={(p) => <Infobulle {...p} format={format} />} />
          <Bar dataKey={serie.cle} name={serie.libelle} fill={couleurs.serie[0]} maxBarSize={20} radius={[0, 4, 4, 0]} isAnimationActive={false}>
            <LabelList dataKey={serie.cle} position="right" formatter={(v) => formatEtiquette(Number(v))} fill={couleurs.texteSecondaire} fontSize={12} />
          </Bar>
        </BarChart>
      </ResponsiveContainer>
    </AvecTableau>
  );
}

export function Courbe(props: BaseProps & { domaine?: [number, number] }) {
  const { couleurs } = useTheme();
  const { donnees, cleX, series, format, formatAxe = format, hauteur = 240, domaine } = props;
  const dernier = donnees.length - 1;
  return (
    <AvecTableau props={props}>
      <Legende series={series} couleurs={couleurs.serie} />
      <ResponsiveContainer width="100%" height={hauteur}>
        <LineChart data={donnees} margin={{ top: 12, right: 16, left: 0, bottom: 0 }}>
          <CartesianGrid vertical={false} stroke={couleurs.grille} />
          <XAxis dataKey={cleX} tickLine={false} axisLine={{ stroke: couleurs.axe }} tick={{ fill: couleurs.texteSecondaire, fontSize: 12 }} />
          <YAxis tickFormatter={formatAxe} domain={domaine ?? ['auto', 'auto']} tickLine={false} axisLine={false} width={56} tick={{ fill: couleurs.texteSecondaire, fontSize: 12 }} />
          <Tooltip cursor={{ stroke: couleurs.axe }} content={(p) => <Infobulle {...p} format={format} />} />
          {series.map((s, i) => (
            <Line
              key={s.cle}
              dataKey={s.cle}
              name={s.libelle}
              stroke={couleurs.serie[i]}
              strokeWidth={2}
              strokeLinecap="round"
              strokeLinejoin="round"
              isAnimationActive={false}
              dot={(d: { cx?: number; cy?: number; index?: number }) =>
                d.index === dernier ? (
                  <circle key={d.index} cx={d.cx} cy={d.cy} r={4.5} fill={couleurs.serie[i]} stroke={couleurs.surface} strokeWidth={2} />
                ) : (
                  <g key={d.index} />
                )
              }
              activeDot={{ r: 5, stroke: couleurs.surface, strokeWidth: 2 }}
            />
          ))}
        </LineChart>
      </ResponsiveContainer>
    </AvecTableau>
  );
}
