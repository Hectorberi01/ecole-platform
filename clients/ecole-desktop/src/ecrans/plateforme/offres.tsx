import { useState } from 'react';
import { Archive, ArchiveRestore, PencilLine, Plus } from 'lucide-react';
import { Dialogue, useOuverture } from '../../components/dialogue';
import { Case, Champ, Formulaire, Nombre, Texte } from '../../components/formulaire';
import { notifier } from '../../components/toast';
import { Badge, Bouton, Card, PageHeader, Tableau } from '../../components/ui';
import { entier, fcfa } from '../../domain/format';
import { actionsPlateforme, erreurOffre, MODULES_OFFRE, plateforme, type EcoleCliente, type ModuleOffre, type Offre } from '../../demo/plateforme';
import { useStore } from '../../demo/store';

const abonnees = (o: Offre, ecoles: EcoleCliente[]) => ecoles.filter((e) => e.offreId === o.id && e.statut !== 'resiliee' && e.statut !== 'prospect');

// 181. Offres SaaS (admin plateforme)
export function OffresPage() {
  const pf = useStore(plateforme);
  const [edition, ouvrirEdition, fermerEdition] = useOuverture<Offre | 'nouvelle'>();
  return (
    <>
      <PageHeader
        titre="Offres"
        sousTitre="Prix par élève et par mois, SMS inclus, modules"
        actions={
          <Bouton variante="primaire" icone={Plus} onClick={() => ouvrirEdition('nouvelle')}>
            Nouvelle offre
          </Bouton>
        }
      />
      <Card>
        <Tableau
          lignes={pf.offres}
          colonnes={[
            {
              cle: 'n',
              libelle: 'Offre',
              rendu: (o) => (
                <>
                  <strong>{o.nom}</strong> {o.statut === 'archivee' && <Badge ton="neutre">Archivée</Badge>}
                </>
              ),
            },
            { cle: 'p', libelle: 'Prix par élève', align: 'droite', rendu: (o) => fcfa(o.prixParEleve) },
            { cle: 's', libelle: 'SMS inclus', align: 'droite', rendu: (o) => `${o.smsParEleve} / élève` },
            { cle: 'm', libelle: 'Modules', rendu: (o) => <span className="small">{o.modules.length === MODULES_OFFRE.length ? 'Tous les modules' : o.modules.join(', ')}</span> },
            {
              cle: 'e',
              libelle: 'Écoles',
              align: 'droite',
              rendu: (o) => {
                const liste = abonnees(o, pf.ecoles);
                const autrePrix = liste.filter((e) => e.prixParEleve !== o.prixParEleve).length;
                return (
                  <span>
                    {entier(liste.length)}
                    {autrePrix > 0 && <span className="small muted"> (dont {autrePrix} à un autre prix)</span>}
                  </span>
                );
              },
            },
            {
              cle: 'a',
              libelle: '',
              align: 'droite',
              rendu: (o) => (
                <span className="row-actions">
                  <Bouton variante="fantome" icone={PencilLine} onClick={() => ouvrirEdition(o)}>
                    Modifier
                  </Bouton>
                  <Bouton
                    variante="fantome"
                    icone={o.statut === 'active' ? Archive : ArchiveRestore}
                    onClick={() => {
                      actionsPlateforme.archiverOffre(o.id, o.statut === 'active');
                      notifier(o.statut === 'active' ? `Offre « ${o.nom} » archivée : elle n’est plus proposée.` : `Offre « ${o.nom} » de nouveau proposée.`);
                    }}
                  >
                    {o.statut === 'active' ? 'Archiver' : 'Réactiver'}
                  </Bouton>
                </span>
              ),
            },
          ]}
        />
        <p className="small muted mt">Le prix est figé à la souscription : changer le prix d’une offre ne modifie pas celui des écoles déjà abonnées. Une offre archivée reste valable pour les écoles qui l’ont.</p>
      </Card>
      {edition && <EditionOffre offre={edition === 'nouvelle' ? null : edition} fermer={fermerEdition} />}
    </>
  );
}

function EditionOffre({ offre, fermer }: { offre: Offre | null; fermer: () => void }) {
  const pf = useStore(plateforme);
  const [f, setF] = useState({
    nom: offre?.nom ?? '',
    prixParEleve: (offre?.prixParEleve ?? '') as number | '',
    smsParEleve: (offre?.smsParEleve ?? 3) as number | '',
    modules: offre?.modules ?? (['Scolarité', 'Finance et caisse', 'Notes et bulletins'] as ModuleOffre[]),
  });
  const [tente, setTente] = useState(false);
  const saisie = { id: offre?.id, nom: f.nom, prixParEleve: typeof f.prixParEleve === 'number' ? f.prixParEleve : NaN, smsParEleve: typeof f.smsParEleve === 'number' ? f.smsParEleve : NaN, modules: f.modules };
  const erreur = erreurOffre(saisie, pf.offres);
  const concernees = offre ? abonnees(offre, pf.ecoles).length : 0;
  return (
    <Dialogue
      titre={offre ? `Modifier l’offre « ${offre.nom} »` : 'Nouvelle offre'}
      fermer={fermer}
      large
      actions={
        <>
          <Bouton onClick={fermer}>Annuler</Bouton>
          <Bouton
            variante="primaire"
            onClick={() => {
              setTente(true);
              if (erreur) return;
              if (offre) actionsPlateforme.modifierOffre({ ...saisie, id: offre.id });
              else actionsPlateforme.creerOffre(saisie);
              notifier(offre ? 'Offre mise à jour.' : 'Offre créée.');
              fermer();
            }}
          >
            {offre ? 'Enregistrer' : 'Créer l’offre'}
          </Bouton>
        </>
      }
    >
      <Formulaire colonnes={3}>
        <Champ libelle="Nom">
          <Texte valeur={f.nom} onChange={(nom) => setF({ ...f, nom })} placeholder="Primaire" />
        </Champ>
        <Champ libelle="Prix par élève et par mois (FCFA)">
          <Nombre valeur={f.prixParEleve} onChange={(prixParEleve) => setF({ ...f, prixParEleve })} min={100} max={5000} etape={25} />
        </Champ>
        <Champ libelle="SMS inclus par élève et par mois">
          <Nombre valeur={f.smsParEleve} onChange={(smsParEleve) => setF({ ...f, smsParEleve })} min={0} max={50} />
        </Champ>
      </Formulaire>
      <h3 className="small-title">Modules</h3>
      <div className="grille-cases">
        {MODULES_OFFRE.map((m) => (
          <Case key={m} coche={f.modules.includes(m)} onChange={(v) => setF({ ...f, modules: v ? MODULES_OFFRE.filter((x) => x === m || f.modules.includes(x)) : f.modules.filter((x) => x !== m) })}>
            {m}
          </Case>
        ))}
      </div>
      {offre && typeof f.prixParEleve === 'number' && f.prixParEleve !== offre.prixParEleve && concernees > 0 && (
        <p className="callout callout-info">Les {concernees} école(s) abonnée(s) gardent leur prix actuel ; le nouveau prix vaut pour les prochaines souscriptions.</p>
      )}
      {tente && erreur && <p className="callout callout-critique">{erreur}</p>}
    </Dialogue>
  );
}
