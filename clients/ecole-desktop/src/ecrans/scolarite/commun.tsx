import type { ReactNode } from 'react';
import { useLocation, useNavigate } from 'react-router-dom';
import { MODE_DEMO } from '../../api/client';
import { usePhotoServeur } from '../../api/http/photos';
import { Onglets } from '../../components/navigation';
import type { Ton } from '../../components/ui';
import { ETAPES_TRANSFERT, nomComplet, type Eleve, type StatutInscription, type Transfert } from '../../demo/scolarite';

/** Onglets qui naviguent entre des routes sœurs. */
export function OngletsRoutes({ onglets }: { onglets: Array<{ chemin: string; libelle: string }> }) {
  const { pathname } = useLocation();
  const naviguer = useNavigate();
  const actif = [...onglets].sort((a, b) => b.chemin.length - a.chemin.length).find((o) => pathname.startsWith(o.chemin))?.chemin ?? onglets[0].chemin;
  return <Onglets onglets={onglets.map((o) => ({ valeur: o.chemin, libelle: o.libelle }))} actif={actif} onChange={(c) => naviguer(c)} />;
}

export const STATUT_INSCRIPTION: Record<StatutInscription, { ton: Ton; libelle: string }> = {
  demandee: { ton: 'attention', libelle: 'Demandée — place réservée' },
  validee: { ton: 'bon', libelle: 'Validée' },
  annulee: { ton: 'critique', libelle: 'Annulée' },
  transferee: { ton: 'neutre', libelle: 'Transférée' },
};

export const TYPE_INSCRIPTION = { nouvelle: 'Nouvelle', reinscription: 'Réinscription', transfert: 'Transfert' } as const;

export function Initiales({ nom, grand }: { nom: string; grand?: boolean }) {
  const lettres = nom
    .split(/\s+/)
    .filter(Boolean)
    .slice(0, 2)
    .map((p) => p[0])
    .join('')
    .toUpperCase();
  return (
    <span className={`avatar ${grand ? 'avatar-xl' : 'avatar-sm'}`} aria-hidden>
      {lettres}
    </span>
  );
}

export function statutTransfert(t: Transfert): { ton: Ton; libelle: string } {
  if (t.annule) return { ton: 'critique', libelle: 'Annulé' };
  if (t.differe) return { ton: 'serieux', libelle: 'Différé' };
  if (t.etape === 6) return { ton: 'bon', libelle: 'Accueilli' };
  if (t.etape === 5) return { ton: 'bon', libelle: 'Transféré' };
  if (t.etape === 0) return { ton: 'attention', libelle: 'Consentement du parent attendu' };
  return { ton: t.etape >= 2 ? 'info' : 'attention', libelle: ETAPES_TRANSFERT[t.etape] };
}

/** Photo d'identité de l'élève (démo : data URL ; http : image du serveur), ou ses initiales. */
export function PhotoEleve({ eleve, petite }: { eleve: Eleve; petite?: boolean }) {
  const serveur = usePhotoServeur(eleve.id, MODE_DEMO ? undefined : eleve.photoVersion);
  const src = MODE_DEMO ? eleve.photo : serveur;
  return src ? (
    <img className={`avatar ${petite ? 'avatar-sm' : 'avatar-xl'} photo`} src={src} alt={`Photo de ${eleve.prenoms} ${eleve.nom}`} />
  ) : (
    <Initiales nom={`${eleve.prenoms} ${eleve.nom}`} grand={!petite} />
  );
}

/** Cellule de liste : petite photo puis nom de l'élève (ou le contenu donné). */
export function CelluleEleve({ eleve, children }: { eleve: Eleve | undefined; children?: ReactNode }) {
  if (!eleve) return <strong>{children ?? '—'}</strong>;
  return (
    <span className="cell-person">
      <PhotoEleve eleve={eleve} petite />
      {children ?? <strong>{nomComplet(eleve)}</strong>}
    </span>
  );
}
