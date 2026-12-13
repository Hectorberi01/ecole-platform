import { useState } from 'react';
import { Download, RotateCw } from 'lucide-react';
import { PanneauLateral, useOuverture } from '../../components/dialogue';
import { telechargerCsv } from '../../components/export';
import { TableauDonnees } from '../../components/tableau';
import { notifier } from '../../components/toast';
import { Badge, Bouton, Card, Grille, Infos, PageHeader, Segmente, StatTile, Tableau, type Ton } from '../../components/ui';
import { dateCourte } from '../../domain/format';
import { actionsEnvois, derniereTentative, envois, LIBELLE_CANAL, MAX_TENTATIVES, OBJETS_ENVOI, type Canal, type Envoi, type StatutEnvoi } from '../../demo/envois';
import { useStore } from '../../demo/store';

export const STATUT_ENVOI: Record<StatutEnvoi, { ton: Ton; libelle: string }> = {
  envoyee: { ton: 'bon', libelle: 'Envoyée' },
  echouee: { ton: 'attention', libelle: 'Échouée' },
  abandonnee: { ton: 'critique', libelle: 'Abandonnée' },
};

// 178. Journal des notifications envoyées
export function JournalNotificationsPage() {
  const etat = useStore(envois);
  const [detail, ouvrirDetail, fermerDetail] = useOuverture<string>();
  const [periode, setPeriode] = useState<'jour' | 'tout'>('tout');
  const liste = etat.envois.filter((e) => periode === 'tout' || derniereTentative(e).date === '2026-12-10');
  const compte = (s: StatutEnvoi) => liste.filter((e) => e.statut === s).length;
  const ouvert = etat.envois.find((e) => e.id === detail);
  const relancer = (e: Envoi) => {
    const statut = actionsEnvois.relancer(e.id);
    if (statut === 'envoyee') notifier(`Relance réussie : ${LIBELLE_CANAL[e.canal]} remis à ${e.destinataire}.`);
    else if (statut === 'abandonnee') notifier(`Échec de la ${MAX_TENTATIVES}e tentative : envoi abandonné. Joignez la famille autrement.`, 'critique');
    else notifier('Nouvel échec : vous pouvez relancer encore.', 'critique');
  };
  return (
    <>
      <PageHeader
        titre="Journal des notifications"
        sousTitre="SMS, notifications et e-mails envoyés par l’école"
        actions={
          <Bouton
            icone={Download}
            onClick={() =>
              telechargerCsv('journal-notifications.csv', [
                ['Date', 'Heure', 'Canal', 'Objet', 'Destinataire', 'Contact', 'Tentatives', 'Statut', 'Dernière erreur'],
                ...liste.map((e) => {
                  const t = derniereTentative(e);
                  return [t.date, t.heure, LIBELLE_CANAL[e.canal], e.objet, e.destinataire, e.contact, e.tentatives.length, STATUT_ENVOI[e.statut].libelle, e.tentatives.filter((x) => !x.ok).at(-1)?.detail ?? ''];
                }),
              ])
            }
          >
            Exporter
          </Bouton>
        }
      />
      <div className="toolbar mb">
        <Segmente
          libelle="Période"
          valeur={periode}
          onChange={setPeriode}
          options={[
            { valeur: 'jour', libelle: 'Aujourd’hui' },
            { valeur: 'tout', libelle: '7 derniers jours' },
          ]}
        />
      </div>
      <Grille colonnes={4}>
        <StatTile libelle="Envois" valeur={String(liste.length)} />
        <StatTile libelle="Envoyées" valeur={String(compte('envoyee'))} detail={`${liste.length ? Math.round((compte('envoyee') / liste.length) * 100) : 0} % de réussite`} />
        <StatTile libelle="Échouées" valeur={String(compte('echouee'))} statut={compte('echouee') ? { ton: 'attention', texte: 'À relancer' } : undefined} />
        <StatTile libelle="Abandonnées" valeur={String(compte('abandonnee'))} statut={compte('abandonnee') ? { ton: 'critique', texte: 'Joindre autrement' } : undefined} />
      </Grille>
      <Card className="mt">
        <TableauDonnees
          lignes={liste}
          cle={(e) => e.id}
          recherche={(e) => `${e.destinataire} ${e.contact} ${e.objet}`}
          filtres={[
            { libelle: 'Statut', options: (Object.keys(STATUT_ENVOI) as StatutEnvoi[]).map((v) => ({ valeur: v, libelle: STATUT_ENVOI[v].libelle })), garde: (e, v) => e.statut === v },
            { libelle: 'Canal', options: (Object.keys(LIBELLE_CANAL) as Canal[]).map((v) => ({ valeur: v, libelle: LIBELLE_CANAL[v] })), garde: (e, v) => e.canal === v },
            { libelle: 'Objet', options: OBJETS_ENVOI.map((v) => ({ valeur: v, libelle: v })), garde: (e, v) => e.objet === v },
          ]}
          onLigne={(e) => ouvrirDetail(e.id)}
          parPage={15}
          vide="Aucun envoi sur cette période."
          colonnes={[
            {
              cle: 'd',
              libelle: 'Date',
              rendu: (e) => (
                <span className="nowrap">
                  {dateCourte(derniereTentative(e).date)} {derniereTentative(e).heure}
                </span>
              ),
            },
            { cle: 'c', libelle: 'Canal', rendu: (e) => LIBELLE_CANAL[e.canal] },
            { cle: 'o', libelle: 'Objet', rendu: (e) => e.objet },
            { cle: 'de', libelle: 'Destinataire', rendu: (e) => <strong>{e.destinataire}</strong> },
            { cle: 'co', libelle: 'Contact', rendu: (e) => <span className="small nowrap">{e.contact}</span> },
            { cle: 't', libelle: 'Tentatives', align: 'droite', rendu: (e) => `${e.tentatives.length} / ${MAX_TENTATIVES}` },
            { cle: 's', libelle: 'Statut', rendu: (e) => <Badge ton={STATUT_ENVOI[e.statut].ton}>{STATUT_ENVOI[e.statut].libelle}</Badge> },
            {
              cle: 'a',
              libelle: '',
              align: 'droite',
              rendu: (e) =>
                e.statut === 'echouee' ? (
                  <Bouton variante="fantome" icone={RotateCw} titre={`Relancer l’envoi à ${e.destinataire}`} onClick={() => relancer(e)}>
                    Relancer
                  </Bouton>
                ) : null,
            },
          ]}
        />
      </Card>
      {ouvert && (
        <PanneauLateral
          titre={`${ouvert.objet} — ${ouvert.destinataire}`}
          fermer={fermerDetail}
          actions={
            ouvert.statut === 'echouee' ? (
              <Bouton variante="primaire" icone={RotateCw} onClick={() => relancer(ouvert)}>
                Relancer
              </Bouton>
            ) : undefined
          }
        >
          <Infos
            lignes={[
              ['Canal', LIBELLE_CANAL[ouvert.canal]],
              ['Contact', ouvert.contact],
              ['Statut', <Badge key="s" ton={STATUT_ENVOI[ouvert.statut].ton}>{STATUT_ENVOI[ouvert.statut].libelle}</Badge>],
              ['Message', ouvert.texte],
            ]}
          />
          <h3 className="small-title mt">Tentatives</h3>
          <Tableau
            lignes={ouvert.tentatives.map((t, i) => ({ ...t, n: i + 1 }))}
            colonnes={[
              { cle: 'n', libelle: 'N°', rendu: (t) => t.n },
              { cle: 'd', libelle: 'Date', rendu: (t) => `${dateCourte(t.date)} ${t.heure}` },
              { cle: 'r', libelle: 'Résultat', rendu: (t) => (t.ok ? <Badge ton="bon">Remis</Badge> : <Badge ton="attention">Échec</Badge>) },
              { cle: 'e', libelle: 'Détail', rendu: (t) => t.detail ?? '—' },
            ]}
          />
          {ouvert.statut === 'abandonnee' && <p className="callout callout-critique mt">Envoi abandonné après {MAX_TENTATIVES} tentatives. Vérifiez le contact dans le dossier de l’élève ou joignez la famille par téléphone.</p>}
        </PanneauLateral>
      )}
    </>
  );
}
