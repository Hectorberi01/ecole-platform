import { BookCheck, ClipboardList, FileText, Gavel, Landmark, Plus, Receipt, Scale, Scaling, ShieldAlert, Shuffle, Timer, UserPlus, Wallet, Lock, LockOpen, Printer } from 'lucide-react';
import { useNavigate } from 'react-router-dom';
import type { AccueilCaissier, AccueilCenseur, AccueilComptable, AccueilSecretaire } from '../api/types';
import { Barres, Colonnes } from '../components/charts';
import { Confirmation, useOuverture } from '../components/dialogue';
import { notifier } from '../components/toast';
import { actionsCommunication } from '../demo/communication';
import { actionsVieScolaire } from '../demo/vieScolaire';
import { Badge, Bouton, Card, Grille, Liste, PageHeader, StatTile, Tableau } from '../components/ui';
import { LIBELLES_MODE, axeCompact, entier, fcfa, fcfaCompact, montantCompact, pourcent } from '../domain/format';
import { useSession } from '../session/SessionContext';
import { Charge } from './Charge';

export function AccueilCenseur() {
  const { api, ecole } = useSession();
  const naviguer = useNavigate();
  const [relance, ouvrirRelance, fermerRelance] = useOuverture<AccueilCenseur['notesEnRetard']>();
  return (
    <>
      <PageHeader
        titre="Accueil"
        sousTitre={`Censeur · ${ecole?.nom}`}
        actions={
          <Bouton icone={ClipboardList} onClick={() => naviguer('/notes')}>
            Notes et bulletins
          </Bouton>
        }
      />
      <Charge cle={ecole?.id ?? ''} charger={() => api.accueilCenseur(ecole!.id)}>
        {(d: AccueilCenseur, recharger) => (
          <>
            <Grille colonnes={4}>
              <StatTile libelle="Saisie des notes" icone={BookCheck} valeur={pourcent(d.tauxSaisieNotes)} detail="évaluations du trimestre saisies" />
              <StatTile libelle="Saisies en retard" icone={ClipboardList} valeur={entier(d.notesEnRetard.length)} detail="classe × matière" statut={{ ton: 'attention', texte: 'Relancer' }} />
              <StatTile libelle="Sanctions à valider" icone={Gavel} valeur={entier(d.sanctionsAValider.length)} detail="proposées cette semaine" />
              <StatTile libelle="Conseils de classe" icone={Scale} valeur={entier(d.conseilsAVenir.length)} detail="dans les 7 prochains jours" />
            </Grille>
            <div className="grid grid-main">
              <Card
                titre="Saisie des notes en retard"
                action={
                  <Bouton variante="fantome" desactive={d.notesEnRetard.length === 0} onClick={() => ouvrirRelance(d.notesEnRetard)}>
                    Relancer tous
                  </Bouton>
                }
              >
                <Tableau
                  lignes={d.notesEnRetard}
                  colonnes={[
                    { cle: 'classe', libelle: 'Classe', rendu: (l) => <strong>{l.classe}</strong> },
                    { cle: 'matiere', libelle: 'Matière', rendu: (l) => l.matiere },
                    { cle: 'enseignant', libelle: 'Enseignant', rendu: (l) => l.enseignant },
                    {
                      cle: 'retard',
                      libelle: 'Retard',
                      align: 'droite',
                      rendu: (l) => <Badge ton={l.joursRetard >= 5 ? 'critique' : l.joursRetard >= 3 ? 'serieux' : 'attention'}>{`${l.joursRetard} j`}</Badge>,
                    },
                  ]}
                />
              </Card>
              <Card titre="Taux de saisie par niveau" sousTitre="Évaluations saisies, en %">
                <Barres donnees={d.saisieParNiveau} cleX="niveau" libelleX="Niveau" series={[{ cle: 'taux', libelle: 'Saisie' }]} format={(v) => `${v} %`} />
              </Card>
            </div>
            <div className="grid grid-2">
              <Card titre="Sanctions à valider">
                <Liste>
                  {d.sanctionsAValider.map((s) => (
                    <li key={s.id}>
                      <div>
                        <strong>{s.eleve}</strong> <span className="muted">· {s.classe}</span>
                        <div className="small muted">
                          {s.motif} — proposé par {s.proposePar}, le {s.date}
                        </div>
                      </div>
                      <div className="row-actions">
                        <Bouton
                          variante="fantome"
                          onClick={() => {
                            actionsVieScolaire.deciderSanction(s.id, 'rejetee');
                            notifier('Sanction rejetée.');
                            recharger();
                          }}
                        >
                          Rejeter
                        </Bouton>
                        <Bouton
                          variante="primaire"
                          onClick={() => {
                            actionsVieScolaire.deciderSanction(s.id, 'validee');
                            notifier('Sanction validée, parents prévenus.');
                            recharger();
                          }}
                        >
                          Valider
                        </Bouton>
                      </div>
                    </li>
                  ))}
                </Liste>
              </Card>
              <Card titre="Prochains conseils de classe">
                <Liste>
                  {d.conseilsAVenir.map((c) => (
                    <li key={c.classe}>
                      <strong>{c.classe}</strong>
                      <span className="muted">
                        {c.date} · {c.heure}
                      </span>
                    </li>
                  ))}
                </Liste>
              </Card>
            </div>
            {relance && <RelanceSaisie retards={relance} fermer={fermerRelance} />}
          </>
        )}
      </Charge>
    </>
  );
}

/** Un message par enseignant concerné, dans Messages. */
function RelanceSaisie({ retards, fermer }: { retards: AccueilCenseur['notesEnRetard']; fermer: () => void }) {
  const parEnseignant = new Map<string, string[]>();
  for (const r of retards) parEnseignant.set(r.enseignant, [...(parEnseignant.get(r.enseignant) ?? []), `${r.classe} (${r.matiere})`]);
  const n = parEnseignant.size;
  return (
    <Confirmation
      titre="Relancer la saisie des notes ?"
      message={`Un message sera envoyé à ${n} enseignant${n > 1 ? 's' : ''} : ${[...parEnseignant.keys()].join(', ')}.`}
      consequences={['Chaque message liste les classes et matières en retard.', 'Les messages apparaissent dans Messages.']}
      libelleAction="Envoyer les relances"
      fermer={fermer}
      confirmer={() => {
        for (const [enseignant, cases] of parEnseignant) {
          actionsCommunication.nouvelle(enseignant, 'Enseignant', 'Saisie des notes en retard', `Bonjour, la saisie des notes est en retard pour : ${cases.join(', ')}. Merci de la terminer au plus vite.`);
        }
        notifier(`Relance envoyée à ${n} enseignant${n > 1 ? 's' : ''}.`);
      }}
    />
  );
}

export function AccueilSecretaire() {
  const { api, ecole } = useSession();
  const naviguer = useNavigate();
  return (
    <>
      <PageHeader
        titre="Accueil"
        sousTitre={`Secrétariat · ${ecole?.nom}`}
        actions={
          <Bouton variante="primaire" icone={UserPlus} onClick={() => naviguer('/inscriptions/nouvelle')}>
            Nouvelle inscription
          </Bouton>
        }
      />
      <Charge cle={ecole?.id ?? ''} charger={() => api.accueilSecretaire(ecole!.id)}>
        {(d: AccueilSecretaire) => (
          <>
            <Grille colonnes={3}>
              <StatTile libelle="Inscriptions en attente" icone={UserPlus} valeur={entier(d.inscriptionsEnAttente.length)} detail={`${d.inscriptionsEnAttente.filter((i) => i.piecesManquantes.length > 0).length} avec pièces manquantes`} />
              <StatTile libelle="Demandes de documents" icone={FileText} valeur={entier(d.demandesDocuments.length)} detail="à produire" />
              <StatTile libelle="Transferts entrants" icone={Shuffle} valeur={entier(d.transfertsEntrants.length)} detail="élèves venant d’une autre école" />
            </Grille>
            <div className="grid grid-main">
              <Card titre="Inscriptions en attente">
                <Tableau
                  lignes={d.inscriptionsEnAttente}
                  colonnes={[
                    { cle: 'eleve', libelle: 'Élève', rendu: (l) => <strong>{l.eleve}</strong> },
                    { cle: 'classe', libelle: 'Classe demandée', rendu: (l) => l.classe },
                    { cle: 'date', libelle: 'Reçue le', rendu: (l) => l.date },
                    {
                      cle: 'pieces',
                      libelle: 'Dossier',
                      rendu: (l) => (l.piecesManquantes.length === 0 ? <Badge ton="bon">Complet</Badge> : <Badge ton="attention">{`Manque : ${l.piecesManquantes.join(', ')}`}</Badge>),
                    },
                  ]}
                />
              </Card>
              <Card titre="Inscriptions reçues" sousTitre="Par semaine depuis la rentrée">
                <Colonnes donnees={d.inscriptionsParJour} cleX="jour" libelleX="Jour" series={[{ cle: 'nombre', libelle: 'Inscriptions' }]} format={entier} hauteur={220} />
              </Card>
            </div>
            <div className="grid grid-2">
              <Card titre="Demandes de documents">
                <Liste>
                  {d.demandesDocuments.map((doc) => (
                    <li key={doc.id}>
                      <div>
                        <strong>{doc.type}</strong>
                        <div className="small muted">
                          {doc.eleve} · demandé par {doc.demandeur.toLowerCase()} le {doc.date}
                        </div>
                      </div>
                      <Bouton icone={Printer} onClick={() => naviguer(`/documents/${doc.id}`)}>
                        Produire
                      </Bouton>
                    </li>
                  ))}
                </Liste>
              </Card>
              <Card titre="Transferts entrants">
                <Liste>
                  {d.transfertsEntrants.map((t) => (
                    <li key={t.eleve}>
                      <div>
                        <strong>{t.eleve}</strong> <span className="muted">· {t.classe}</span>
                        <div className="small muted">
                          Depuis {t.ecoleOrigine}, le {t.date}
                        </div>
                      </div>
                      {t.statut === 'dossier-recu' ? <Badge ton="bon">Dossier reçu</Badge> : <Badge ton="neutre">Demande envoyée</Badge>}
                    </li>
                  ))}
                </Liste>
              </Card>
            </div>
          </>
        )}
      </Charge>
    </>
  );
}

export function AccueilCaissier() {
  const { api, ecole } = useSession();
  const naviguer = useNavigate();
  return (
    <>
      <PageHeader
        titre="Accueil"
        sousTitre={`Caisse · ${ecole?.nom}`}
        actions={
          <Bouton variante="primaire" icone={Plus} onClick={() => naviguer('/caisse')}>
            Encaisser
          </Bouton>
        }
      />
      <Charge cle={ecole?.id ?? ''} charger={() => api.accueilCaissier(ecole!.id)}>
        {(d: AccueilCaissier) => (
          <>
            <Grille colonnes={4}>
              <StatTile
                libelle="État de la caisse"
                icone={d.caisse.ouverte ? LockOpen : Lock}
                valeur={d.caisse.ouverte ? 'Ouverte' : 'Fermée'}
                detail={d.caisse.ouverte ? `depuis ${d.caisse.ouverteA} · fond ${fcfa(d.caisse.fondInitial)}` : 'Ouvrez la caisse pour encaisser'}
                statut={d.caisse.ouverte ? { ton: 'bon', texte: 'Session en cours' } : { ton: 'neutre', texte: 'Aucune session' }}
              />
              <StatTile libelle="Encaissé aujourd’hui" icone={Landmark} valeur={entier(d.totalDuJour)} unite="FCFA" detail={`${d.encaissements.length} reçus émis`} />
              <StatTile libelle="Espèces attendues en caisse" icone={Wallet} valeur={entier(d.caisse.fondInitial + (d.parMode.find((m) => m.mode === 'especes')?.montant ?? 0))} unite="FCFA" detail="fond initial + espèces" />
              <StatTile libelle="Mobile Money" icone={Receipt} valeur={entier(d.parMode.filter((m) => m.mode.includes('-')).reduce((s, m) => s + m.montant, 0))} unite="FCFA" detail="MTN, Moov, Celtiis" />
            </Grille>
            <div className="grid grid-main">
              <Card
                titre="Encaissements du jour"
                action={
                  <Bouton variante="fantome" onClick={() => naviguer('/journal')}>
                    Journal complet
                  </Bouton>
                }
              >
                <Tableau
                  lignes={d.encaissements}
                  colonnes={[
                    { cle: 'heure', libelle: 'Heure', rendu: (l) => l.heure },
                    { cle: 'recu', libelle: 'Reçu', rendu: (l) => <code>{l.recu}</code> },
                    { cle: 'eleve', libelle: 'Élève', rendu: (l) => <strong>{l.eleve}</strong> },
                    { cle: 'classe', libelle: 'Classe', rendu: (l) => l.classe },
                    { cle: 'mode', libelle: 'Mode', rendu: (l) => LIBELLES_MODE[l.mode] },
                    { cle: 'montant', libelle: 'Montant', align: 'droite', rendu: (l) => fcfa(l.montant) },
                  ]}
                />
              </Card>
              <Card titre="Totaux par mode" sousTitre="Montant encaissé aujourd’hui (FCFA)">
                <Barres
                  donnees={d.parMode.map((m) => ({ mode: LIBELLES_MODE[m.mode], montant: m.montant }))}
                  cleX="mode"
                  libelleX="Mode"
                  series={[{ cle: 'montant', libelle: 'Encaissé' }]}
                  format={fcfa}
                  formatEtiquette={fcfaCompact}
                />
                <div className="card-foot">
                  <Bouton
                    icone={Lock}
                    desactive={!d.caisse.ouverte}
                    titre={d.caisse.ouverte ? undefined : 'La caisse est déjà fermée'}
                    onClick={() => naviguer('/caisse?action=cloturer')}
                  >
                    Clôturer la caisse
                  </Bouton>
                </div>
              </Card>
            </div>
          </>
        )}
      </Charge>
    </>
  );
}

const LIBELLES_PAIE: Record<AccueilComptable['paie']['statut'], string> = {
  'a-preparer': 'À préparer',
  preparee: 'Préparée',
  validee: 'Validée',
  payee: 'Payée',
};

export function AccueilComptable() {
  const { api, ecole } = useSession();
  const naviguer = useNavigate();
  return (
    <>
      <PageHeader
        titre="Accueil"
        sousTitre={`Intendance · ${ecole?.nom}`}
        actions={
          <Bouton variante="primaire" icone={Plus} onClick={() => naviguer('/depenses?action=nouvelle')}>
            Enregistrer une dépense
          </Bouton>
        }
      />
      <Charge cle={ecole?.id ?? ''} charger={() => api.accueilComptable(ecole!.id)}>
        {(d: AccueilComptable) => (
          <>
            <Grille colonnes={5}>
              <StatTile libelle="Dépenses du mois" icone={Receipt} valeur={montantCompact(d.depensesMois)} unite="FCFA" detail="décembre, paie comprise" />
              <StatTile
                libelle={`Paie · ${d.paie.mois}`}
                icone={Wallet}
                valeur={montantCompact(d.paie.masse)} unite="FCFA"
                detail={`${d.paie.bulletins} bulletins`}
                statut={{ ton: d.paie.statut === 'payee' ? 'bon' : 'attention', texte: LIBELLES_PAIE[d.paie.statut] }}
              />
              <StatTile
                libelle="Rapprochement Mobile Money"
                icone={Scaling}
                valeur={`${d.rapprochement.aConfirmer} à confirmer`}
                detail={`Dernier relevé : ${d.rapprochement.dernierReleve}`}
                statut={d.rapprochement.inconnues > 0 ? { ton: 'serieux', texte: `${d.rapprochement.inconnues} transactions inconnues` } : undefined}
              />
              <StatTile libelle="Feuilles d’heures" icone={Timer} valeur={entier(d.feuillesHeuresAValider)} detail="vacataires, à valider" />
              <StatTile libelle="Impayés élèves" icone={ShieldAlert} valeur={montantCompact(d.impayesTotal)} unite="FCFA" detail="échéances échues" />
            </Grille>
            <div className="grid grid-2">
              <Card titre="Dépenses par catégorie" sousTitre="Décembre (FCFA)">
                <Barres donnees={d.depensesParCategorie} cleX="categorie" libelleX="Catégorie" series={[{ cle: 'montant', libelle: 'Montant' }]} format={fcfa} formatEtiquette={fcfaCompact} />
              </Card>
              <Card titre="Dépenses par mois" sousTitre="Année scolaire en cours (FCFA)">
                <Colonnes donnees={d.depensesParMois} cleX="mois" libelleX="Mois" series={[{ cle: 'montant', libelle: 'Dépenses' }]} format={fcfa} formatAxe={axeCompact} hauteur={232} />
              </Card>
            </div>
          </>
        )}
      </Charge>
    </>
  );
}
