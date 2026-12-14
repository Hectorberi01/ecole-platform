import { useMemo, useRef, useState } from 'react';
import { Link, useNavigate, useParams } from 'react-router-dom';
import { BadgeCheck, CloudOff, FilePlus2, FileText, Gavel, Pencil, PenLine, Printer, Save, SearchX, Send, Sparkles } from 'lucide-react';
import { Barres } from '../../components/charts';
import { Confirmation, Dialogue, PanneauLateral, useOuverture } from '../../components/dialogue';
import { EnteteEcole, Feuille, QrVerification } from '../../components/document';
import { Champ, Choix, Formulaire, Nombre, Texte, Zone } from '../../components/formulaire';
import { Onglets } from '../../components/navigation';
import { TableauDonnees } from '../../components/tableau';
import { notifier } from '../../components/toast';
import { Badge, Bouton, Card, Grille, PageHeader, StatTile, Tableau, Vide, type Colonne, type Ton } from '../../components/ui';
import { dateCourte } from '../../domain/format';
import {
  actionsEvaluation,
  appreciationGenerale,
  appreciationMatiere,
  LONGUEUR_APPRECIATION,
  classement,
  decisionProposee,
  distinctionSuggeree,
  evaluation,
  LIBELLE_TYPE,
  moyenneGenerale,
  moyenneMatiere,
  planDe,
  tauxSaisie,
  type Decision,
  type Distinction,
  type Sanction,
  type Evaluation,
  type Note,
  type PlanEvaluation,
  type StatutBulletins,
  type TypeEval,
} from '../../demo/evaluation';
import { employeParId, MOI_ENSEIGNANT, MATIERES_SECONDAIRE, rh } from '../../demo/rh';
import { classeDe, nomComplet, scolarite, type Classe, type Eleve } from '../../demo/scolarite';
import { useStore } from '../../demo/store';
import { useSession } from '../../session/SessionContext';
import type { Route } from '../registre';
import { MODE_DEMO } from '../../api/client';
import { executer, reussir } from '../../api/http/executer';
import { evaluationHttp, finDAnnee } from '../../api/http/synchro/evaluation';
import { CelluleEleve } from '../scolarite/commun';

const fmt = (n: number | null | undefined) => (n === null || n === undefined ? '—' : n.toFixed(2).replace('.', ','));
const fmtNote = (n: Note) => (n === null ? '—' : n === 'abs' ? 'Abs.' : String(n).replace('.', ','));
export const SECONDAIRE = ['6e', '5e', '4e', '3e', '2nde', '1ère', 'Tle'];

// 96. Mes évaluations (enseignant)
function MesEvaluations() {
  const ev = useStore(evaluation);
  const sco = useStore(scolarite);
  const naviguer = useNavigate();
  const [creation, ouvrirCreation, fermerCreation] = useOuverture();
  const miennes = ev.evaluations.filter((e) => e.enseignantId === MOI_ENSEIGNANT).sort((a, b) => b.date.localeCompare(a.date));
  return (
    <>
      <PageHeader
        titre="Mes évaluations"
        sousTitre="1er trimestre 2026-2027"
        actions={
          <Bouton variante="primaire" icone={FilePlus2} onClick={() => ouvrirCreation(true)}>
            Créer une évaluation
          </Bouton>
        }
      />
      <Card>
        <TableauDonnees
          lignes={miennes}
          cle={(e) => e.id}
          filtres={[
            { libelle: 'Classe', options: [...new Set(miennes.map((e) => e.classeId))].map((id) => ({ valeur: id, libelle: classeDe(sco, id)?.nom ?? id })), garde: (e, v) => e.classeId === v },
            { libelle: 'Statut', options: [{ valeur: 'brouillon', libelle: 'Brouillon' }, { valeur: 'publiee', libelle: 'Publiée' }], garde: (e, v) => e.statut === v },
          ]}
          onLigne={(e) => naviguer(`/notes/${e.id}`)}
          colonnes={[
            { cle: 'd', libelle: 'Date', rendu: (e) => dateCourte(e.date) },
            { cle: 'c', libelle: 'Classe', rendu: (e) => <strong>{classeDe(sco, e.classeId)?.nom}</strong> },
            { cle: 'm', libelle: 'Matière', rendu: (e) => e.matiere },
            { cle: 'i', libelle: 'Évaluation', rendu: (e) => `${e.intitule} · ${LIBELLE_TYPE[e.type]}` },
            {
              cle: 's',
              libelle: 'Saisie',
              align: 'droite',
              rendu: (e) => {
                const n = Object.values(e.notes);
                return `${n.filter((x) => x !== null).length}/${n.length}`;
              },
            },
            { cle: 'st', libelle: 'Statut', rendu: (e) => (e.statut === 'publiee' ? <Badge ton="bon">Publiée</Badge> : <Badge ton="attention">Brouillon</Badge>) },
          ]}
        />
      </Card>
      {creation && <CreerEvaluation fermer={fermerCreation} />}
    </>
  );
}

// 97. Créer une évaluation
function CreerEvaluation({ fermer }: { fermer: () => void }) {
  const naviguer = useNavigate();
  const { affectations } = rh.lire();
  const sco = scolarite.lire();
  const couples = Object.entries(affectations).flatMap(([classeId, m]) =>
    Object.entries(m)
      .filter(([, e]) => e === MOI_ENSEIGNANT)
      .map(([matiere]) => ({ classeId, matiere })),
  );
  const [couple, setCouple] = useState(`${couples[0]?.classeId}|${couples[0]?.matiere}`);
  const [type, setType] = useState<TypeEval>('interrogation');
  const [intitule, setIntitule] = useState('Interrogation n°4');
  const [date, setDate] = useState('2026-12-15');
  const [bareme, setBareme] = useState<number | ''>(20);
  return (
    <Dialogue
      titre="Créer une évaluation"
      fermer={fermer}
      actions={
        <>
          <Bouton onClick={fermer}>Annuler</Bouton>
          <Bouton
            variante="primaire"
            desactive={!intitule.trim() || !bareme}
            onClick={() => {
              const [classeId, matiere] = couple.split('|');
              if (!MODE_DEMO) {
                void executer(() => evaluationHttp.creerEvaluation({ classeId, matiere, type, intitule, date, bareme: bareme as number, enseignantId: MOI_ENSEIGNANT }), 'Évaluation créée.').then((cree) => {
                  if (!cree) return;
                  fermer();
                  naviguer(`/notes/${cree}`);
                });
                return;
              }
              const id = actionsEvaluation.creerEvaluation({ classeId, matiere, type, intitule, date, bareme: bareme as number, enseignantId: MOI_ENSEIGNANT });
              notifier('Évaluation créée.');
              fermer();
              naviguer(`/notes/${id}`);
            }}
          >
            Créer et saisir les notes
          </Bouton>
        </>
      }
    >
      <Formulaire>
        <Champ libelle="Classe et matière" large>
          <Choix valeur={couple} onChange={setCouple} options={couples.map((c) => ({ valeur: `${c.classeId}|${c.matiere}`, libelle: `${classeDe(sco, c.classeId)?.nom} — ${c.matiere}` }))} />
        </Champ>
        <Champ libelle="Type">
          <Choix valeur={type} onChange={setType} options={(Object.keys(LIBELLE_TYPE) as TypeEval[]).map((t) => ({ valeur: t, libelle: LIBELLE_TYPE[t] }))} />
        </Champ>
        <Champ libelle="Intitulé">
          <Texte valeur={intitule} onChange={setIntitule} />
        </Champ>
        <Champ libelle="Date">
          <Texte type="date" valeur={date} onChange={setDate} />
        </Champ>
        <Champ libelle="Barème (sur)">
          <Nombre valeur={bareme} onChange={setBareme} min={1} max={100} />
        </Champ>
      </Formulaire>
    </Dialogue>
  );
}

// 98-100. Saisie des notes, publication, demande de modification
export function SaisieNotesPage() {
  const { id } = useParams();
  const ev = useStore(evaluation);
  const sco = useStore(scolarite);
  const e = ev.evaluations.find((x) => x.id === id);
  const [notes, setNotes] = useState<Record<string, Note>>(e?.notes ?? {});
  const [enregistre, setEnregistre] = useState(true);
  // Texte tapé, conservé tel quel pendant la saisie (« 15, » avant « 15,5 »).
  const [brut, setBrut] = useState<Record<string, string>>({});
  const [publication, ouvrirPublication, fermerPublication] = useOuverture();
  const [modif, ouvrirModif, fermerModif] = useOuverture<Eleve>();
  const refs = useRef<Array<HTMLInputElement | null>>([]);
  if (!e) return <Vide icone={SearchX} titre="Évaluation introuvable" />;
  const eleves = sco.eleves.filter((x) => x.classeId === e.classeId).sort((a, b) => a.nom.localeCompare(b.nom));
  const publiee = e.statut === 'publiee';
  const saisies = Object.values(notes).filter((n) => n !== null).length;
  const valeurs = Object.values(notes).filter((n): n is number => typeof n === 'number');
  const maj = (eleveId: string, v: Note) => {
    setNotes({ ...notes, [eleveId]: v });
    setEnregistre(false);
  };
  const deplacer = (i: number, delta: number) => refs.current[i + delta]?.focus();
  return (
    <>
      <PageHeader
        titre={`${e.intitule} — ${classeDe(sco, e.classeId)?.nom}`}
        sousTitre={`${e.matiere} · ${LIBELLE_TYPE[e.type]} · ${dateCourte(e.date)} · sur ${e.bareme}`}
        retour="/notes"
        actions={
          publiee ? (
            <Badge ton="bon">Publiée — une note ne se modifie que sur demande</Badge>
          ) : (
            <>
              <Bouton
                icone={Save}
                desactive={enregistre}
                onClick={() => {
                  if (!MODE_DEMO) return void reussir(() => evaluationHttp.saisirNotes(e.id, notes), 'Notes enregistrées.').then((ok) => ok && setEnregistre(true));
                  actionsEvaluation.saisirNotes(e.id, notes);
                  setEnregistre(true);
                  notifier('Notes enregistrées.');
                }}
              >
                Enregistrer
              </Bouton>
              <Bouton variante="primaire" icone={Send} desactive={saisies < eleves.length} titre={saisies < eleves.length ? 'Toutes les notes doivent être saisies' : undefined} onClick={() => ouvrirPublication(true)}>
                Publier
              </Bouton>
            </>
          )
        }
      />
      <Grille colonnes={4}>
        <StatTile libelle="Saisies" valeur={`${saisies} / ${eleves.length}`} />
        <StatTile libelle="Moyenne" valeur={valeurs.length ? fmt(valeurs.reduce((s, n) => s + n, 0) / valeurs.length) : '—'} />
        <StatTile libelle="Plus haute / basse" valeur={valeurs.length ? `${fmtNote(Math.max(...valeurs))} / ${fmtNote(Math.min(...valeurs))}` : '—'} />
        <StatTile libelle="Enregistrement" valeur={enregistre ? 'À jour' : 'Non enregistré'} detail={<span className="cell-person"><CloudOff size={14} /> Fonctionne hors ligne, synchronisé au retour du réseau</span>} />
      </Grille>
      <Card className="mt">
        <p className="small muted">Entrée ou ↓ : élève suivant · ↑ : précédent · « a » : absent.</p>
        <table className="notes-grid">
          <thead>
            <tr>
              <th>#</th>
              <th>Élève</th>
              <th className="num">Note / {e.bareme}</th>
              <th>Absent</th>
              {publiee && <th />}
            </tr>
          </thead>
          <tbody>
            {eleves.map((el, i) => {
              const n = notes[el.id] ?? null;
              const invalide = typeof n === 'number' && (n < 0 || n > e.bareme);
              return (
                <tr key={el.id}>
                  <td className="muted">{i + 1}</td>
                  <td>
                    <CelluleEleve eleve={el}>
                      <span>
                        <strong>{el.nom}</strong> {el.prenoms}
                      </span>
                    </CelluleEleve>
                  </td>
                  <td className="num">
                    <input
                      ref={(x) => {
                        refs.current[i] = x;
                      }}
                      className={`input note-input ${invalide ? 'invalid' : ''}`}
                      inputMode="decimal"
                      disabled={publiee || n === 'abs'}
                      value={brut[el.id] ?? (n === null || n === 'abs' ? '' : String(n).replace('.', ','))}
                      aria-label={`Note de ${nomComplet(el)}`}
                      onKeyDown={(k) => {
                        if (k.key === 'Enter' || k.key === 'ArrowDown') {
                          k.preventDefault();
                          deplacer(i, 1);
                        } else if (k.key === 'ArrowUp') {
                          k.preventDefault();
                          deplacer(i, -1);
                        } else if (k.key.toLowerCase() === 'a') {
                          k.preventDefault();
                          setBrut({ ...brut, [el.id]: '' });
                          maj(el.id, 'abs');
                          deplacer(i, 1);
                        }
                      }}
                      onChange={(x) => {
                        const texte = x.target.value.replace('.', ',');
                        if (!/^\d{0,3}(,\d{0,2})?$/.test(texte.trim())) return;
                        setBrut({ ...brut, [el.id]: texte });
                        const t = texte.replace(',', '.').trim();
                        maj(el.id, t === '' ? null : Number(t));
                      }}
                    />
                  </td>
                  <td>
                    <input
                      type="checkbox"
                      disabled={publiee}
                      checked={n === 'abs'}
                      aria-label="Absent"
                      onChange={(x) => {
                        setBrut({ ...brut, [el.id]: '' });
                        maj(el.id, x.target.checked ? 'abs' : null);
                      }}
                    />
                  </td>
                  {publiee && (
                    <td className="num">
                      <Bouton variante="fantome" icone={Pencil} onClick={() => ouvrirModif(el)}>
                        Demander une modification
                      </Bouton>
                    </td>
                  )}
                </tr>
              );
            })}
          </tbody>
        </table>
      </Card>
      {publication && (
        <Confirmation
          titre="Publier les notes"
          message="Les parents et les élèves seront prévenus. Une note publiée ne peut ensuite être modifiée que sur demande approuvée par le censeur."
          libelleAction="Publier"
          fermer={fermerPublication}
          confirmer={() => {
            if (!MODE_DEMO) {
              void reussir(async () => {
                await evaluationHttp.saisirNotes(e.id, notes);
                await evaluationHttp.publier(e.id);
              }, 'Notes publiées, les parents sont prévenus.');
              return;
            }
            actionsEvaluation.saisirNotes(e.id, notes);
            actionsEvaluation.publier(e.id);
            notifier('Notes publiées, les parents sont prévenus.');
          }}
        />
      )}
      {modif && <DemanderModification e={e} eleve={modif} fermer={fermerModif} />}
    </>
  );
}

function DemanderModification({ e, eleve, fermer }: { e: Evaluation; eleve: Eleve; fermer: () => void }) {
  const [nouvelle, setNouvelle] = useState<number | ''>('');
  const [motif, setMotif] = useState('');
  return (
    <Dialogue
      titre={`Modifier la note de ${nomComplet(eleve)}`}
      fermer={fermer}
      actions={
        <>
          <Bouton onClick={fermer}>Annuler</Bouton>
          <Bouton
            variante="primaire"
            desactive={nouvelle === '' || motif.trim().length < 5}
            onClick={() => {
              if (!MODE_DEMO) {
                const demande = { evaluationId: e.id, eleveId: eleve.id, ancienne: e.notes[eleve.id], nouvelle: nouvelle as number, motif, demandeur: '' };
                return void reussir(() => evaluationHttp.demanderModification(demande), 'Demande envoyée au censeur.').then((ok) => ok && fermer());
              }
              actionsEvaluation.demanderModification({ evaluationId: e.id, eleveId: eleve.id, ancienne: e.notes[eleve.id], nouvelle: nouvelle as number, motif, demandeur: employeParId(MOI_ENSEIGNANT)!.nom });
              notifier('Demande envoyée au censeur.');
              fermer();
            }}
          >
            Envoyer la demande
          </Bouton>
        </>
      }
    >
      <Formulaire>
        <Champ libelle="Note actuelle">
          <div className="readonly-field">{fmtNote(e.notes[eleve.id])}</div>
        </Champ>
        <Champ libelle={`Nouvelle note (sur ${e.bareme})`}>
          <Nombre valeur={nouvelle} onChange={setNouvelle} min={0} max={e.bareme} etape={0.25} />
        </Champ>
        <Champ libelle="Motif" large>
          <Zone valeur={motif} onChange={setMotif} />
        </Champ>
      </Formulaire>
    </Dialogue>
  );
}

// 102. Suivi de la saisie des notes
function SuiviSaisie() {
  const ev = useStore(evaluation);
  const sco = useStore(scolarite);
  const classes = sco.classes.filter((c) => SECONDAIRE.includes(c.niveau));
  return (
    <Card>
      <p className="small muted">Pourcentage de notes saisies sur les évaluations du trimestre. En rouge : évaluation datant de plus de 3 jours non saisie.</p>
      <div className="table-wrap">
        <table className="matrix">
          <thead>
            <tr>
              <th>Classe</th>
              {MATIERES_SECONDAIRE.map((m) => (
                <th key={m} className="num">
                  {m}
                </th>
              ))}
            </tr>
          </thead>
          <tbody>
            {classes.map((c) => (
              <tr key={c.id}>
                <td>
                  <strong>{c.nom}</strong>
                </td>
                {MATIERES_SECONDAIRE.map((m) => {
                  const t = tauxSaisie(c.id, m, ev);
                  return (
                    <td key={m} className={`num ${t.enRetard ? 'cell-late' : ''}`}>
                      {t.taux} %{t.enRetard && <span className="sr-only"> en retard</span>}
                    </td>
                  );
                })}
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </Card>
  );
}

// 101. Modifications de notes à approuver
function ModificationsAApprouver() {
  const ev = useStore(evaluation);
  const sco = useStore(scolarite);
  return (
    <Card>
      <Tableau
        lignes={ev.demandes}
        vide="Aucune demande."
        colonnes={[
          {
            cle: 'e',
            libelle: 'Élève',
            rendu: (d) => {
              return <CelluleEleve eleve={sco.eleves.find((x) => x.id === d.eleveId)} />;
            },
          },
          {
            cle: 'ev',
            libelle: 'Évaluation',
            rendu: (d) => {
              const e = ev.evaluations.find((x) => x.id === d.evaluationId)!;
              return `${classeDe(sco, e.classeId)?.nom} · ${e.matiere} · ${e.intitule}`;
            },
          },
          { cle: 'n', libelle: 'Note', rendu: (d) => `${fmtNote(d.ancienne)} → ${fmtNote(d.nouvelle)}` },
          { cle: 'm', libelle: 'Motif', rendu: (d) => d.motif },
          { cle: 'p', libelle: 'Demandé par', rendu: (d) => d.demandeur },
          {
            cle: 'a',
            libelle: '',
            align: 'droite',
            rendu: (d) =>
              d.statut === 'demandee' ? (
                <span className="row-actions">
                  <Bouton
                    variante="fantome"
                    onClick={() => {
                      if (!MODE_DEMO) return void executer(() => evaluationHttp.deciderModification(d.id, 'refusee'), 'Modification refusée.');
                      actionsEvaluation.deciderModification(d.id, 'refusee');
                      notifier('Modification refusée.');
                    }}
                  >
                    Refuser
                  </Bouton>
                  <Bouton
                    variante="primaire"
                    onClick={() => {
                      if (!MODE_DEMO) return void executer(() => evaluationHttp.deciderModification(d.id, 'approuvee'), 'Note modifiée.');
                      actionsEvaluation.deciderModification(d.id, 'approuvee');
                      notifier('Note modifiée.');
                    }}
                  >
                    Approuver
                  </Bouton>
                </span>
              ) : d.statut === 'approuvee' ? (
                <Badge ton="bon">Approuvée</Badge>
              ) : (
                <Badge ton="critique">Refusée</Badge>
              ),
          },
        ]}
      />
    </Card>
  );
}

export const STATUT_BULLETINS: Record<StatutBulletins, { ton: Ton; libelle: string }> = {
  'non-genere': { ton: 'neutre', libelle: 'Non générés' },
  genere: { ton: 'attention', libelle: 'Générés' },
  valide: { ton: 'info', libelle: 'Validés' },
  publie: { ton: 'bon', libelle: 'Publiés' },
};

function BulletinsClasses() {
  const ev = useStore(evaluation);
  const sco = useStore(scolarite);
  const naviguer = useNavigate();
  const classes = sco.classes.filter((c) => SECONDAIRE.includes(c.niveau));
  return (
    <Card>
      <TableauDonnees
        lignes={classes}
        cle={(c) => c.id}
        onLigne={(c) => naviguer(`/notes/bulletins/${c.id}`)}
        parPage={15}
        colonnes={[
          { cle: 'c', libelle: 'Classe', rendu: (c) => <strong>{c.nom}</strong> },
          { cle: 'e', libelle: 'Élèves', align: 'droite', rendu: (c) => sco.eleves.filter((e) => e.classeId === c.id).length },
          { cle: 's', libelle: 'Bulletins du 1er trimestre', rendu: (c) => <Badge ton={STATUT_BULLETINS[ev.bulletins[c.id] ?? 'non-genere'].ton}>{STATUT_BULLETINS[ev.bulletins[c.id] ?? 'non-genere'].libelle}</Badge> },
        ]}
      />
    </Card>
  );
}

// 95. Plan d'évaluation d'un niveau
function PlanEvaluationVue() {
  const ev = useStore(evaluation);
  // Mode http : les plans d'évaluation ne sont pas encore chargés.
  if (ev.plans.length === 0) return <Card titre="Plan d’évaluation"><p className="muted">Aucun plan d’évaluation pour l’instant.</p></Card>;
  return <PlanEvaluationNiveaux />;
}

function PlanEvaluationNiveaux() {
  const ev = useStore(evaluation);
  const [niveau, setNiveau] = useState(ev.plans[0].niveau);
  const source = ev.plans.find((p) => p.niveau === niveau)!;
  const [plan, setPlan] = useState<PlanEvaluation>(source);
  const total = plan.poids.interrogation + plan.poids.devoir + plan.poids.composition;
  return (
    <Card
      titre="Plan d’évaluation"
      action={
        <Choix
          valeur={niveau}
          onChange={(n) => {
            setNiveau(n);
            setPlan(ev.plans.find((p) => p.niveau === n)!);
          }}
          options={ev.plans.map((p) => ({ valeur: p.niveau, libelle: p.niveau }))}
        />
      }
    >
      <div className="grid grid-2">
        <div>
          <h3 className="small-title">Matières et coefficients</h3>
          <table>
            <tbody>
              {plan.matieres.map((m, i) => (
                <tr key={m.matiere}>
                  <td>{m.matiere}</td>
                  <td className="num">
                    <Nombre valeur={m.coefficient} min={1} max={8} onChange={(v) => setPlan({ ...plan, matieres: plan.matieres.map((x, j) => (j === i ? { ...x, coefficient: Number(v) || 1 } : x)) })} />
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
        <div>
          <h3 className="small-title">Poids des types d’évaluation</h3>
          <table>
            <tbody>
              {(Object.keys(LIBELLE_TYPE) as TypeEval[]).map((t) => (
                <tr key={t}>
                  <td>{LIBELLE_TYPE[t]}</td>
                  <td className="num">
                    <Nombre valeur={plan.poids[t]} min={0} max={100} onChange={(v) => setPlan({ ...plan, poids: { ...plan.poids, [t]: Number(v) || 0 } })} /> %
                  </td>
                </tr>
              ))}
              <tr>
                <td>
                  <strong>Total</strong>
                </td>
                <td className="num">{total === 100 ? <Badge ton="bon">100 %</Badge> : <Badge ton="critique">{`${total} % — doit faire 100 %`}</Badge>}</td>
              </tr>
            </tbody>
          </table>
        </div>
      </div>
      <div className="wizard-actions">
        <Bouton
          variante="primaire"
          icone={Save}
          desactive={total !== 100}
          onClick={() => {
            if (!MODE_DEMO) return void executer(() => evaluationHttp.enregistrerPlan(plan), `Plan d’évaluation ${niveau} enregistré.`);
            actionsEvaluation.enregistrerPlan(plan);
            notifier(`Plan d’évaluation ${niveau} enregistré.`);
          }}
        >
          Enregistrer
        </Bouton>
      </div>
    </Card>
  );
}

function NotesDirection() {
  const ev = useStore(evaluation);
  const [onglet, setOnglet] = useState<'suivi' | 'modifs' | 'bulletins' | 'plan'>('suivi');
  return (
    <>
      <PageHeader titre="Notes et bulletins" sousTitre="1er trimestre 2026-2027" />
      <Onglets
        actif={onglet}
        onChange={setOnglet}
        onglets={[
          { valeur: 'suivi', libelle: 'Suivi de la saisie' },
          { valeur: 'modifs', libelle: 'Modifications à approuver', compteur: ev.demandes.filter((d) => d.statut === 'demandee').length },
          { valeur: 'bulletins', libelle: 'Bulletins' },
          { valeur: 'plan', libelle: 'Plan d’évaluation' },
        ]}
      />
      {onglet === 'suivi' && <SuiviSaisie />}
      {onglet === 'modifs' && <ModificationsAApprouver />}
      {onglet === 'bulletins' && <BulletinsClasses />}
      {onglet === 'plan' && <PlanEvaluationVue />}
    </>
  );
}

export function NotesPage() {
  const { role } = useSession();
  return role === 'enseignant' ? <MesEvaluations /> : <NotesDirection />;
}

// 103, 105. Bulletins d'une classe
export function BulletinsClassePage() {
  const { classeId } = useParams();
  const ev = useStore(evaluation);
  const sco = useStore(scolarite);
  const [etape, ouvrirEtape, fermerEtape] = useOuverture<'valide' | 'publie'>();
  const classe = classeDe(sco, classeId ?? null);
  const lignes = useMemo(() => (classe ? classement(classe.id, ev) : []), [classe, ev]);
  if (!classe) return <Vide icone={SearchX} titre="Classe introuvable" />;
  const statut = ev.bulletins[classe.id] ?? 'non-genere';
  return (
    <>
      <PageHeader
        titre={`Bulletins — ${classe.nom}`}
        sousTitre="1er trimestre 2026-2027"
        retour="/notes"
        actions={
          <>
            <Badge ton={STATUT_BULLETINS[statut].ton}>{STATUT_BULLETINS[statut].libelle}</Badge>
            {statut === 'non-genere' || statut === 'genere' ? (
              <Bouton
                icone={Sparkles}
                onClick={() => {
                  if (!MODE_DEMO) return void executer(() => evaluationHttp.changerBulletins(classe.id, 'genere'), 'Bulletins générés.');
                  actionsEvaluation.changerBulletins(classe.id, 'genere');
                  notifier(`${lignes.length} bulletins générés.`);
                }}
              >
                {statut === 'genere' ? 'Régénérer' : 'Générer'}
              </Bouton>
            ) : null}
            {statut === 'genere' && (
              <Bouton variante="primaire" icone={BadgeCheck} onClick={() => ouvrirEtape('valide')}>
                Valider
              </Bouton>
            )}
            {statut === 'valide' && (
              <Bouton variante="primaire" icone={Send} onClick={() => ouvrirEtape('publie')}>
                Publier
              </Bouton>
            )}
          </>
        }
      />
      {statut === 'non-genere' ? (
        <Vide icone={FileText} titre="Bulletins non générés" texte="Générez les bulletins une fois toutes les notes du trimestre publiées." />
      ) : (
        <Card>
          <TableauDonnees
            lignes={lignes}
            cle={(l) => l.eleve.id}
            recherche={(l) => nomComplet(l.eleve)}
            parPage={15}
            colonnes={[
              { cle: 'r', libelle: 'Rang', align: 'droite', rendu: (l) => `${l.rang}${l.rang === 1 ? 'er' : 'e'}` },
              { cle: 'e', libelle: 'Élève', rendu: (l) => <CelluleEleve eleve={l.eleve} /> },
              { cle: 'm', libelle: 'Moyenne générale', align: 'droite', rendu: (l) => fmt(l.moyenne) },
              { cle: 'a', libelle: 'Appréciation', rendu: (l) => appreciationGenerale(l.eleve.id, l.moyenne, ev) },
              { cle: 'o', libelle: '', align: 'droite', rendu: (l) => <Link to={`/notes/bulletins/${classe.id}/${l.eleve.id}`}>Aperçu</Link> },
            ]}
          />
        </Card>
      )}
      {etape && (
        <Confirmation
          titre={etape === 'valide' ? 'Valider les bulletins' : 'Publier les bulletins'}
          message={
            etape === 'valide'
              ? 'Étape 1 sur 2 : les bulletins sont figés. Plus aucune note du trimestre ne pourra être modifiée.'
              : 'Étape 2 sur 2 : les bulletins seront visibles des parents et des élèves, qui recevront une notification.'
          }
          libelleAction={etape === 'valide' ? 'Valider' : 'Publier'}
          fermer={fermerEtape}
          confirmer={() => {
            if (!MODE_DEMO) return void executer(() => evaluationHttp.changerBulletins(classe.id, etape), etape === 'valide' ? 'Bulletins validés.' : 'Bulletins publiés.');
            actionsEvaluation.changerBulletins(classe.id, etape);
            notifier(etape === 'valide' ? 'Bulletins validés.' : 'Bulletins publiés.');
          }}
        />
      )}
    </>
  );
}

/** Bulletin du 1er trimestre, tel qu'imprimé et vu par la famille. */
export function DocumentBulletin({ classe, eleve }: { classe: Classe; eleve: Eleve }) {
  const ev = useStore(evaluation);
  const plan = planDe(classe.niveau, ev);
  const rangs = classement(classe.id, ev);
  // Famille en mode http : seules ses notes sont lisibles, la moyenne et le rang viennent du serveur.
  const serveur = ev.bulletinsServeur[eleve.id];
  const moi = serveur ? { moyenne: serveur.moyenne, rang: serveur.rang ?? 0 } : rangs.find((r) => r.eleve.id === eleve.id);
  if (!plan || !moi) return null;
  const effectif = serveur?.effectif ?? rangs.length;
  const moyennesClasse = serveur ? [] : rangs.map((r) => r.moyenne).filter((m): m is number => m !== null);
  return (
  <Feuille>
    <EnteteEcole ecole="Complexe scolaire Les Lauriers — Abomey-Calavi" sousTitre="Année scolaire 2026-2027" />
    <h3>BULLETIN DE NOTES — 1ER TRIMESTRE</h3>
    <table>
      <tbody>
        <tr>
          <th>Élève</th>
          <td>{nomComplet(eleve)}</td>
          <th>Matricule</th>
          <td>{eleve.matricule}</td>
        </tr>
        <tr>
          <th>Classe</th>
          <td>{classe.nom}</td>
          <th>Effectif</th>
          <td>{effectif}</td>
        </tr>
      </tbody>
    </table>
    <table className="mt">
      <thead>
        <tr>
          <th>Matière</th>
          <th className="num">Coef.</th>
          <th className="num">Moyenne</th>
          <th className="num">Moy. × coef.</th>
          <th>Appréciation</th>
        </tr>
      </thead>
      <tbody>
        {plan.matieres.map((m) => {
          const moy = moyenneMatiere(eleve.id, classe.id, m.matiere, ev);
          return (
            <tr key={m.matiere}>
              <td>{m.matiere}</td>
              <td className="num">{m.coefficient}</td>
              <td className="num">{fmt(moy)}</td>
              <td className="num">{moy === null ? '—' : fmt(moy * m.coefficient)}</td>
              <td>{appreciationMatiere(eleve.id, m.matiere, moy, ev)}</td>
            </tr>
          );
        })}
      </tbody>
    </table>
    <table className="mt">
      <tbody>
        <tr>
          <th>Moyenne générale</th>
          <td>
            <strong>{fmt(moi.moyenne)} / 20</strong>
          </td>
          <th>Rang</th>
          <td>
            <strong>
              {moi.rang}
              {moi.rang === 1 ? 'er' : 'e'} / {effectif}
            </strong>
          </td>
        </tr>
        <tr>
          <th>Plus forte moyenne</th>
          <td>{moyennesClasse.length ? fmt(Math.max(...moyennesClasse)) : '—'}</td>
          <th>Plus faible moyenne</th>
          <td>{moyennesClasse.length ? fmt(Math.min(...moyennesClasse)) : '—'}</td>
        </tr>
        <tr>
          <th>Appréciation du conseil</th>
          <td colSpan={3}>{serveur?.appreciation ?? appreciationGenerale(eleve.id, moi.moyenne, ev)}</td>
        </tr>
      </tbody>
    </table>
    <div className="paper-foot">
      <div className="small">
        Le directeur
        <br />
        Signature et cachet
      </div>
      <QrVerification valeur={`BUL-2026-T1-${eleve.matricule}`} />
    </div>
  </Feuille>
  );
}

// 104. Aperçu d'un bulletin
export function BulletinElevePage() {
  const { classeId, eleveId } = useParams();
  const ev = useStore(evaluation);
  const sco = useStore(scolarite);
  const [appreciations, ouvrirAppreciations, fermerAppreciations] = useOuverture();
  const classe = classeDe(sco, classeId ?? null);
  const eleve = sco.eleves.find((e) => e.id === eleveId);
  if (!classe || !eleve) return <Vide icone={SearchX} titre="Bulletin introuvable" />;
  const plan = planDe(classe.niveau, ev);
  if (!plan) return <Vide icone={SearchX} titre="Aucun plan d’évaluation pour ce niveau" />;
  const rangs = classement(classe.id, ev);
  const moi = rangs.find((r) => r.eleve.id === eleve.id);
  if (!moi) return <Vide icone={SearchX} titre="Cet élève n’est pas dans cette classe" />;
  const statut = ev.bulletins[classe.id] ?? 'non-genere';
  return (
    <>
      <PageHeader
        titre={`Bulletin de ${nomComplet(eleve)}`}
        sousTitre={`${classe.nom} · 1er trimestre`}
        retour={`/notes/bulletins/${classe.id}`}
        actions={
          <>
            {statut === 'genere' && (
              <Bouton icone={PenLine} onClick={() => ouvrirAppreciations(true)}>
                Appréciations
              </Bouton>
            )}
            <Bouton variante="primaire" icone={Printer} onClick={() => window.print()}>
              Imprimer
            </Bouton>
          </>
        }
      />
      {statut === 'genere' ? (
        <p className="callout callout-info">Bulletin en brouillon : les appréciations restent modifiables jusqu’à la validation.</p>
      ) : statut === 'valide' || statut === 'publie' ? (
        <p className="callout">Bulletins {statut === 'valide' ? 'validés' : 'publiés'} : appréciations figées.</p>
      ) : null}
      <DocumentBulletin classe={classe} eleve={eleve} />
      {appreciations && <SaisieAppreciations classeId={classe.id} eleve={eleve} moyenne={moi.moyenne} matieres={plan.matieres.map((m) => ({ matiere: m.matiere, moyenne: moyenneMatiere(eleve.id, classe.id, m.matiere, ev) }))} fermer={fermerAppreciations} />}
    </>
  );
}

// 173. Appréciations du bulletin
function SaisieAppreciations({ classeId, eleve, moyenne, matieres, fermer }: { classeId: string; eleve: Eleve; moyenne: number | null; matieres: Array<{ matiere: string; moyenne: number | null }>; fermer: () => void }) {
  const ev = evaluation.lire();
  const [generale, setGenerale] = useState(appreciationGenerale(eleve.id, moyenne, ev));
  const [parMatiere, setParMatiere] = useState<Record<string, string>>(Object.fromEntries(matieres.map((m) => [m.matiere, appreciationMatiere(eleve.id, m.matiere, m.moyenne, ev)])));
  const trop = generale.length > LONGUEUR_APPRECIATION.generale || Object.values(parMatiere).some((t) => t.length > LONGUEUR_APPRECIATION.matiere);
  return (
    <PanneauLateral
      titre={`Appréciations — ${nomComplet(eleve)}`}
      fermer={fermer}
      actions={
        <>
          <Bouton onClick={fermer}>Annuler</Bouton>
          <Bouton
            variante="primaire"
            icone={Save}
            desactive={trop}
            onClick={() => {
              if (!MODE_DEMO) return void reussir(() => evaluationHttp.ecrireAppreciations(eleve.id, { generale, matieres: parMatiere }), 'Appréciations enregistrées.').then((ok) => ok && fermer());
              actionsEvaluation.ecrireAppreciations(classeId, eleve.id, { generale, matieres: parMatiere });
              notifier('Appréciations enregistrées.');
              fermer();
            }}
          >
            Enregistrer
          </Bouton>
        </>
      }
    >
      <p className="muted small">Proposées d’après la moyenne ; videz un champ pour revenir à la proposition.</p>
      {matieres.map((m) => (
        <Champ
          key={m.matiere}
          libelle={`${m.matiere} — ${fmt(m.moyenne)}`}
          erreur={parMatiere[m.matiere].length > LONGUEUR_APPRECIATION.matiere ? `${LONGUEUR_APPRECIATION.matiere} caractères au plus.` : undefined}
        >
          <Texte valeur={parMatiere[m.matiere]} onChange={(v) => setParMatiere({ ...parMatiere, [m.matiere]: v })} />
        </Champ>
      ))}
      <Champ
        libelle={`Appréciation générale (conseil) — ${fmt(moyenne)}`}
        erreur={generale.length > LONGUEUR_APPRECIATION.generale ? `${LONGUEUR_APPRECIATION.generale} caractères au plus.` : undefined}
        aide={`${generale.length} / ${LONGUEUR_APPRECIATION.generale}`}
      >
        <Zone valeur={generale} onChange={setGenerale} />
      </Champ>
    </PanneauLateral>
  );
}

const DECISIONS: Record<Decision, { ton: Ton; libelle: string }> = {
  passage: { ton: 'bon', libelle: 'Passage' },
  'passage-conditionnel': { ton: 'attention', libelle: 'Passage conditionnel' },
  redoublement: { ton: 'serieux', libelle: 'Redoublement' },
  exclusion: { ton: 'critique', libelle: 'Exclusion' },
};

const DISTINCTIONS: Record<Distinction, string> = { felicitations: 'Félicitations', encouragements: 'Encouragements', 'tableau-honneur': 'Tableau d’honneur' };
const SANCTIONS: Record<Sanction, string> = { avertissement: 'Avertissement', blame: 'Blâme' };

// 106. Conseils de classe
export function ConseilsPage() {
  const ev = useStore(evaluation);
  const sco = useStore(scolarite);
  const naviguer = useNavigate();
  const classes = sco.classes.filter((c) => SECONDAIRE.includes(c.niveau));
  return (
    <>
      <PageHeader
        titre="Conseils de classe"
        sousTitre="1er trimestre 2026-2027"
        actions={
          <Bouton icone={Gavel} onClick={() => naviguer('/conseils/reinscriptions')}>
            Réinscriptions proposées
          </Bouton>
        }
      />
      <Card>
        <TableauDonnees
          lignes={classes}
          cle={(c) => c.id}
          onLigne={(c) => naviguer(`/conseils/${c.id}`)}
          parPage={15}
          colonnes={[
            { cle: 'c', libelle: 'Classe', rendu: (c) => <strong>{c.nom}</strong> },
            { cle: 'b', libelle: 'Bulletins', rendu: (c) => <Badge ton={STATUT_BULLETINS[ev.bulletins[c.id] ?? 'non-genere'].ton}>{STATUT_BULLETINS[ev.bulletins[c.id] ?? 'non-genere'].libelle}</Badge> },
            { cle: 's', libelle: 'Conseil', rendu: (c) => (ev.conseilsClos.includes(c.id) ? <Badge ton="bon">Clôturé</Badge> : <Badge ton="neutre">À tenir</Badge>) },
          ]}
        />
      </Card>
    </>
  );
}

export function ConseilClassePage() {
  const { classeId } = useParams();
  const ev = useStore(evaluation);
  const sco = useStore(scolarite);
  const [cloture, ouvrirCloture, fermerCloture] = useOuverture();
  const classe = classeDe(sco, classeId ?? null);
  const lignes = useMemo(() => (classe ? classement(classe.id, ev) : []), [classe, ev]);
  if (!classe) return <Vide icone={SearchX} titre="Classe introuvable" />;
  const clos = ev.conseilsClos.includes(classe.id);
  // Passage, redoublement et exclusion : conseil de la dernière période seulement.
  const orientation = MODE_DEMO || finDAnnee();
  const distinguer = (eleveId: string, d: Distinction | null) =>
    MODE_DEMO ? actionsEvaluation.distinguer(eleveId, d) : void executer(() => evaluationHttp.decisionDePeriode(classe.id, eleveId, 'Distinction', d));
  const sanctionner = (eleveId: string, x: Sanction | null) =>
    MODE_DEMO ? actionsEvaluation.sanctionner(eleveId, x) : void executer(() => evaluationHttp.decisionDePeriode(classe.id, eleveId, 'Sanction', x));
  const moyennes = lignes.map((l) => l.moyenne).filter((m): m is number => m !== null);
  const repartition = [
    { tranche: '< 8', n: moyennes.filter((m) => m < 8).length },
    { tranche: '8 – 10', n: moyennes.filter((m) => m >= 8 && m < 10).length },
    { tranche: '10 – 12', n: moyennes.filter((m) => m >= 10 && m < 12).length },
    { tranche: '12 – 14', n: moyennes.filter((m) => m >= 12 && m < 14).length },
    { tranche: '≥ 14', n: moyennes.filter((m) => m >= 14).length },
  ];
  return (
    <>
      <PageHeader
        titre={`Conseil de classe — ${classe.nom}`}
        sousTitre="1er trimestre"
        retour="/conseils"
        actions={
          clos ? (
            <Badge ton="bon">Conseil clôturé</Badge>
          ) : (
            <Bouton variante="primaire" icone={Gavel} onClick={() => ouvrirCloture(true)}>
              Clôturer le conseil
            </Bouton>
          )
        }
      />
      <div className="grid grid-main">
        <Card titre="Décisions">
          <Tableau
            lignes={lignes}
            colonnes={(
              [
                { cle: 'r', libelle: 'Rang', align: 'droite', rendu: (l) => l.rang },
                { cle: 'e', libelle: 'Élève', rendu: (l) => <CelluleEleve eleve={l.eleve} /> },
                { cle: 'm', libelle: 'Moyenne', align: 'droite', rendu: (l) => fmt(l.moyenne) },
                {
                  cle: 'x',
                  libelle: 'Distinction',
                  rendu: (l) => {
                    const d = ev.distinctions[l.eleve.id];
                    const suggeree = distinctionSuggeree(l.moyenne);
                    if (clos) return d ? <Badge ton="bon">{DISTINCTIONS[d]}</Badge> : '—';
                    return (
                      <span className="cell-person">
                        <select className="input input-cell" value={d ?? ''} aria-label={`Distinction de ${nomComplet(l.eleve)}`} onChange={(e) => distinguer(l.eleve.id, (e.target.value || null) as Distinction | null)}>
                          <option value="">Aucune</option>
                          {(Object.keys(DISTINCTIONS) as Distinction[]).map((k) => (
                            <option key={k} value={k}>
                              {DISTINCTIONS[k]}
                            </option>
                          ))}
                        </select>
                        {!d && suggeree && <span className="small muted">suggérée : {DISTINCTIONS[suggeree]}</span>}
                      </span>
                    );
                  },
                },
                {
                  cle: 's',
                  libelle: 'Sanction',
                  rendu: (l) => {
                    const x = ev.sanctions[l.eleve.id];
                    if (clos) return x ? <Badge ton="critique">{SANCTIONS[x]}</Badge> : '—';
                    return (
                      <select className="input input-cell" value={x ?? ''} aria-label={`Sanction de ${nomComplet(l.eleve)}`} onChange={(e) => sanctionner(l.eleve.id, (e.target.value || null) as Sanction | null)}>
                        <option value="">Aucune</option>
                        {(Object.keys(SANCTIONS) as Sanction[]).map((k) => (
                          <option key={k} value={k}>
                            {SANCTIONS[k]}
                          </option>
                        ))}
                      </select>
                    );
                  },
                },
                {
                  cle: 'd',
                  libelle: 'Orientation',
                  rendu: (l) => {
                    const d = ev.decisions[l.eleve.id] ?? decisionProposee(l.moyenne);
                    return clos ? (
                      <Badge ton={DECISIONS[d].ton}>{DECISIONS[d].libelle}</Badge>
                    ) : (
                      <select className="input input-cell" value={d} aria-label="Décision" onChange={(e) => (MODE_DEMO ? actionsEvaluation.decider(l.eleve.id, e.target.value as Decision) : void executer(() => evaluationHttp.decider(classe.id, l.eleve.id, e.target.value as Decision)))}>
                        {(Object.keys(DECISIONS) as Decision[]).map((k) => (
                          <option key={k} value={k}>
                            {DECISIONS[k].libelle}
                          </option>
                        ))}
                      </select>
                    );
                  },
                },
              ] as Array<Colonne<(typeof lignes)[number]>>
            ).filter((c) => orientation || c.cle !== 'd')}
          />
        </Card>
        <Card titre="Répartition des moyennes" sousTitre="Nombre d’élèves">
          <Barres donnees={repartition} cleX="tranche" libelleX="Moyenne" series={[{ cle: 'n', libelle: 'Élèves' }]} format={(v) => String(v)} largeurAxe={72} />
          <p className="small muted mt">Moyenne de la classe : {fmt(moyennes.reduce((s, m) => s + m, 0) / (moyennes.length || 1))}</p>
        </Card>
      </div>
      {cloture && (
        <Confirmation
          titre="Clôturer le conseil de classe"
          message={
            orientation
              ? 'Les décisions seront enregistrées et proposées en réinscription au secrétariat.'
              : 'Distinctions et sanctions seront enregistrées au dossier des élèves ; elles ne se modifient plus ensuite.'
          }
          libelleAction="Clôturer"
          fermer={fermerCloture}
          confirmer={() => {
            if (!MODE_DEMO)
              return void reussir(async () => {
                if (orientation) for (const l of lignes) if (!ev.decisions[l.eleve.id]) await evaluationHttp.decider(classe.id, l.eleve.id, decisionProposee(l.moyenne));
                await evaluationHttp.cloturerConseil(classe.id);
              }, 'Conseil clôturé.');
            lignes.forEach((l) => !ev.decisions[l.eleve.id] && actionsEvaluation.decider(l.eleve.id, decisionProposee(l.moyenne)));
            actionsEvaluation.cloturerConseil(classe.id);
            notifier('Conseil clôturé.');
          }}
        />
      )}
    </>
  );
}

// Onglet « Notes » de la fiche élève
export function NotesEleve({ eleve }: { eleve: Eleve }) {
  const ev = useStore(evaluation);
  const sco = useStore(scolarite);
  const classe = classeDe(sco, eleve.classeId);
  if (!classe || !SECONDAIRE.includes(classe.niveau)) return <p className="empty">Notes disponibles pour le collège et le lycée dans cette démo.</p>;
  const plan = planDe(classe.niveau, ev);
  if (!plan) return <p className="empty">Aucune note pour l’instant.</p>;
  return (
    <>
      <p>
        Moyenne générale : <strong>{fmt(moyenneGenerale(eleve.id, classe.id, ev))} / 20</strong>
      </p>
      <Tableau
        lignes={plan.matieres}
        colonnes={[
          { cle: 'm', libelle: 'Matière', rendu: (m) => m.matiere },
          { cle: 'c', libelle: 'Coef.', align: 'droite', rendu: (m) => m.coefficient },
          { cle: 'moy', libelle: 'Moyenne', align: 'droite', rendu: (m) => fmt(moyenneMatiere(eleve.id, classe.id, m.matiere, ev)) },
          {
            cle: 'n',
            libelle: 'Dernières notes',
            rendu: (m) =>
              ev.evaluations
                .filter((e) => e.classeId === classe.id && e.matiere === m.matiere && e.statut === 'publiee')
                .map((e) => fmtNote(e.notes[eleve.id]))
                .join(' · '),
          },
        ]}
      />
    </>
  );
}

export const ROUTES_EVALUATION: Route[] = [
  { chemin: 'notes', element: <NotesPage /> },
  { chemin: 'notes/bulletins/:classeId', element: <BulletinsClassePage /> },
  { chemin: 'notes/bulletins/:classeId/:eleveId', element: <BulletinElevePage /> },
  { chemin: 'notes/:id', element: <SaisieNotesPage /> },
  { chemin: 'conseils', element: <ConseilsPage /> },
  { chemin: 'conseils/:classeId', element: <ConseilClassePage /> },
];
