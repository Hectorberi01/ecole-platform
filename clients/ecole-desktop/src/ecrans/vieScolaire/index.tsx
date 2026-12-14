import { useMemo, useState } from 'react';
import { useNavigate, useParams, useSearchParams } from 'react-router-dom';
import { BookOpen, CalendarCog, CalendarOff, CheckCheck, CheckCircle2, CloudOff, XCircle, Eye, FileImage, PhoneCall, Plus, SearchX, Send, ShieldAlert, Trash2 } from 'lucide-react';
import { Confirmation, Dialogue, PanneauLateral, useOuverture } from '../../components/dialogue';
import { Champ, Choix, Depot, Formulaire, Nombre, Texte, Zone } from '../../components/formulaire';
import { Onglets } from '../../components/navigation';
import { TableauDonnees } from '../../components/tableau';
import { notifier } from '../../components/toast';
import { Badge, Bouton, Card, Grille, Infos, Liste, PageHeader, StatTile, Tableau, Vide, type Ton } from '../../components/ui';
import { AUJOURDHUI, dateCourte } from '../../domain/format';
import { employeParId, MATIERES_SECONDAIRE, MOI_ENSEIGNANT, rh } from '../../demo/rh';
import { classeDe, ENFANTS_DEMO, nomComplet, scolarite, type Eleve } from '../../demo/scolarite';
import { useStore } from '../../demo/store';
import {
  actionsVieScolaire,
  conflits,
  CRENEAUX,
  JOURS,
  SALLES,
  vieScolaire,
  type Absence,
  type Cours,
  type Incident,
  type Presence,
  type Sanction,
  type Seance,
} from '../../demo/vieScolaire';
import { useSession } from '../../session/SessionContext';
import type { Route } from '../registre';
import { MODE_DEMO } from '../../api/client';
import { executer, reussir } from '../../api/http/executer';
import { vieScolaireHttp } from '../../api/http/synchro/vieScolaire';
import { CelluleEleve } from '../scolarite/commun';

const SECONDAIRE = ['6e', '5e', '4e', '3e', '2nde', '1ère', 'Tle'];
const eleveDe = (id: string) => scolarite.lire().eleves.find((x) => x.id === id);
const nomEleve = (id: string) => {
  const e = scolarite.lire().eleves.find((x) => x.id === id);
  return e ? nomComplet(e) : id;
};

// 109, 112. Grille de la semaine (lecture ou édition)
function GrilleSemaine({ cours, editable, enConflit, libelle, onSupprimer }: { cours: Cours[]; editable: boolean; enConflit: Set<string>; libelle: (c: Cours) => string; onSupprimer?: (c: Cours) => void }) {
  const [survol, setSurvol] = useState<string | null>(null);
  return (
    <div className="table-wrap">
      <table className="timetable">
        <thead>
          <tr>
            <th />
            {JOURS.map((j) => (
              <th key={j}>{j}</th>
            ))}
          </tr>
        </thead>
        <tbody>
          {CRENEAUX.map((h) => (
            <tr key={h}>
              <th className="tt-hour">{h}</th>
              {JOURS.map((_, j) => {
                const ici = cours.filter((c) => c.jour === j && c.debut === h);
                const cle = `${j}-${h}`;
                return (
                  <td
                    key={j}
                    className={`tt-cell ${survol === cle ? 'tt-over' : ''}`}
                    onDragOver={
                      editable
                        ? (e) => {
                            e.preventDefault();
                            setSurvol(cle);
                          }
                        : undefined
                    }
                    onDragLeave={editable ? () => setSurvol(null) : undefined}
                    onDrop={
                      editable
                        ? (e) => {
                            e.preventDefault();
                            setSurvol(null);
                            const id = e.dataTransfer.getData('text/plain');
                            if (id) actionsVieScolaire.deplacerCours(id, j, h);
                          }
                        : undefined
                    }
                  >
                    {ici.map((c) => (
                      <div
                        key={c.id}
                        className={`tt-course ${enConflit.has(c.id) ? 'tt-conflict' : ''}`}
                        draggable={editable}
                        onDragStart={(e) => e.dataTransfer.setData('text/plain', c.id)}
                        title={enConflit.has(c.id) ? 'Conflit : enseignant ou salle déjà pris sur ce créneau' : undefined}
                      >
                        <strong>{c.matiere}</strong>
                        <span>{libelle(c)}</span>
                        {editable && onSupprimer && (
                          <button className="tt-del" aria-label="Retirer le cours" onClick={() => onSupprimer(c)}>
                            <Trash2 size={12} />
                          </button>
                        )}
                      </div>
                    ))}
                  </td>
                );
              })}
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}

export function EmploiDuTempsPage() {
  const { role } = useSession();
  return role === 'censeur' || role === 'directeur' ? <EditeurEmploiDuTemps editable={role === 'censeur'} /> : <MonEmploiDuTemps />;
}

function MonEmploiDuTemps() {
  const vs = useStore(vieScolaire);
  const sco = useStore(scolarite);
  const { role } = useSession();
  const [classeId, setClasseId] = useState(role === 'parent' || role === 'eleve' ? (ENFANTS_DEMO.map((id) => sco.eleves.find((e) => e.id === id)?.classeId)[0] ?? 'c15') : 'c15');
  const parEnseignant = role === 'enseignant';
  const famille = role === 'parent' || role === 'eleve';
  const cours = parEnseignant ? vs.cours.filter((c) => c.enseignantId === MOI_ENSEIGNANT) : vs.cours.filter((c) => c.classeId === classeId);
  return (
    <>
      <PageHeader
        titre="Emploi du temps"
        sousTitre={parEnseignant ? `${employeParId(MOI_ENSEIGNANT)?.nom} · ${cours.length} h par semaine` : famille ? `Classe de ${classeDe(sco, classeId)?.nom}` : 'Semaine type'}
        actions={
          !parEnseignant &&
          !famille && <Choix valeur={classeId} onChange={setClasseId} options={sco.classes.filter((c) => SECONDAIRE.includes(c.niveau)).map((c) => ({ valeur: c.id, libelle: c.nom }))} />
        }
      />
      <Card>
        <GrilleSemaine cours={cours} editable={false} enConflit={new Set()} libelle={(c) => (parEnseignant ? `${classeDe(sco, c.classeId)?.nom} · ${c.salle}` : `${employeParId(c.enseignantId ?? '')?.nom ?? '—'} · ${c.salle}`)} />
      </Card>
    </>
  );
}

function EditeurEmploiDuTemps({ editable }: { editable: boolean }) {
  const vs = useStore(vieScolaire);
  const sco = useStore(scolarite);
  const [classeId, setClasseId] = useState('c14');
  const [ajout, ouvrirAjout, fermerAjout] = useOuverture();
  const [generation, ouvrirGeneration, fermerGeneration] = useOuverture();
  const enConflit = useMemo(() => conflits(vs), [vs]);
  const cours = vs.cours.filter((c) => c.classeId === classeId);
  const conflitsClasse = cours.filter((c) => enConflit.has(c.id)).length;
  return (
    <>
      <PageHeader
        titre="Emploi du temps"
        sousTitre={editable ? 'Glissez-déposez un cours pour le déplacer' : 'Consultation'}
        actions={
          <>
            <Choix valeur={classeId} onChange={setClasseId} options={sco.classes.filter((c) => SECONDAIRE.includes(c.niveau)).map((c) => ({ valeur: c.id, libelle: c.nom }))} />
            {editable && (
              <>
                <Bouton icone={Plus} onClick={() => ouvrirAjout(true)}>
                  Ajouter un créneau
                </Bouton>
                <Bouton icone={CalendarCog} onClick={() => ouvrirGeneration(true)}>
                  Générer les séances
                </Bouton>
                <Bouton
                  variante="primaire"
                  icone={Send}
                  desactive={conflitsClasse > 0}
                  titre={conflitsClasse > 0 ? 'Résolvez les conflits avant de publier' : undefined}
                  onClick={() => {
                    if (!MODE_DEMO) return void executer(() => vieScolaireHttp.publier(classeId), `Emploi du temps de ${classeDe(sco, classeId)?.nom} publié.`);
                    actionsVieScolaire.publier(classeId);
                    notifier(`Emploi du temps de ${classeDe(sco, classeId)?.nom} publié.`);
                  }}
                >
                  Publier
                </Bouton>
              </>
            )}
          </>
        }
      />
      {conflitsClasse > 0 ? (
        <p className="callout callout-critique">
          {conflitsClasse} cours en conflit (en rouge) : un enseignant ou une salle est déjà occupé sur le même créneau. Déplacez-les pour pouvoir publier.
        </p>
      ) : vs.publie[classeId] ? (
        <p className="callout callout-info">Emploi du temps publié : visible des élèves, des parents et des enseignants.</p>
      ) : null}
      <Card>
        <GrilleSemaine
          cours={cours}
          editable={editable}
          enConflit={enConflit}
          libelle={(c) => `${employeParId(c.enseignantId ?? '')?.nom ?? 'Sans enseignant'} · ${c.salle}`}
          onSupprimer={(c) => {
            actionsVieScolaire.supprimerCours(c.id);
            notifier('Cours retiré.');
          }}
        />
      </Card>
      {ajout && <AjouterCreneau classeId={classeId} fermer={fermerAjout} />}
      {generation && <GenererSeances fermer={fermerGeneration} />}
    </>
  );
}

// 110. Ajouter un créneau
function AjouterCreneau({ classeId, fermer }: { classeId: string; fermer: () => void }) {
  const { employes, affectations } = rh.lire();
  const [c, setC] = useState({ jour: 0, debut: '07:30', matiere: 'Mathématiques', enseignantId: affectations[classeId]?.Mathématiques ?? '', salle: 'B08' });
  return (
    <Dialogue
      titre="Ajouter un créneau"
      fermer={fermer}
      actions={
        <>
          <Bouton onClick={fermer}>Annuler</Bouton>
          <Bouton
            variante="primaire"
            onClick={() => {
              actionsVieScolaire.ajouterCours({ classeId, jour: c.jour, debut: c.debut, duree: 1, matiere: c.matiere, enseignantId: c.enseignantId || null, salle: c.salle });
              notifier('Créneau ajouté.');
              fermer();
            }}
          >
            Ajouter
          </Bouton>
        </>
      }
    >
      <Formulaire>
        <Champ libelle="Jour">
          <Choix valeur={String(c.jour)} onChange={(v) => setC({ ...c, jour: Number(v) })} options={JOURS.map((j, i) => ({ valeur: String(i), libelle: j }))} />
        </Champ>
        <Champ libelle="Heure">
          <Choix valeur={c.debut} onChange={(debut) => setC({ ...c, debut })} options={CRENEAUX.map((h) => ({ valeur: h, libelle: h }))} />
        </Champ>
        <Champ libelle="Matière">
          <Choix valeur={c.matiere} onChange={(matiere) => setC({ ...c, matiere, enseignantId: affectations[classeId]?.[matiere] ?? '' })} options={MATIERES_SECONDAIRE.map((m) => ({ valeur: m, libelle: m }))} />
        </Champ>
        <Champ libelle="Enseignant" aide="Pré-rempli depuis les affectations">
          <Choix valeur={c.enseignantId} onChange={(enseignantId) => setC({ ...c, enseignantId })} vide="—" options={employes.filter((e) => e.poste === 'Enseignant' && e.statut === 'actif').map((e) => ({ valeur: e.id, libelle: e.nom }))} />
        </Champ>
        <Champ libelle="Salle">
          <Choix valeur={c.salle} onChange={(salle) => setC({ ...c, salle })} options={SALLES.map((s) => ({ valeur: s, libelle: s }))} />
        </Champ>
      </Formulaire>
    </Dialogue>
  );
}

// 111. Générer les séances de la semaine
function GenererSeances({ fermer }: { fermer: () => void }) {
  const [lundi, setLundi] = useState('2026-12-14');
  const n = vieScolaire.lire().cours.length;
  return (
    <Dialogue
      titre="Générer les séances de la semaine"
      fermer={fermer}
      actions={
        <>
          <Bouton onClick={fermer}>Annuler</Bouton>
          <Bouton
            variante="primaire"
            desactive={new Date(lundi).getDay() !== 1}
            onClick={() => {
              if (!MODE_DEMO)
                return void executer(async () => {
                  const crees = await vieScolaireHttp.genererSeances(lundi);
                  notifier(crees ? `${crees} séance(s) générée(s) pour la semaine du ${dateCourte(lundi)}.` : 'Séances déjà planifiées pour cette semaine.');
                  fermer();
                });
              actionsVieScolaire.genererSeances(lundi);
              notifier(`${n} séances générées pour la semaine du ${dateCourte(lundi)}.`);
              fermer();
            }}
          >
            Générer
          </Bouton>
        </>
      }
    >
      <Champ libelle="Semaine du lundi" erreur={new Date(lundi).getDay() !== 1 ? 'Choisissez un lundi.' : undefined}>
        <Texte type="date" valeur={lundi} onChange={setLundi} />
      </Champ>
      <p className="muted">
        {n} séances seront créées à partir des emplois du temps publiés. Les enseignants pourront y faire l’appel et remplir le cahier de textes.
      </p>
    </Dialogue>
  );
}

// 113. Séances du jour
export function SeancesDuJourPage() {
  const vs = useStore(vieScolaire);
  const sco = useStore(scolarite);
  const { role } = useSession();
  const naviguer = useNavigate();
  const [annulation, ouvrirAnnulation, fermerAnnulation] = useOuverture<Seance>();
  const seances = (role === 'enseignant' ? vs.seances.filter((s) => s.enseignantId === MOI_ENSEIGNANT) : vs.seances).sort((a, b) => a.debut.localeCompare(b.debut));
  return (
    <>
      <PageHeader titre="Appel" sousTitre={`Séances du jeudi ${dateCourte(AUJOURDHUI)}`} />
      <Card>
        <TableauDonnees
          lignes={seances}
          cle={(s) => s.id}
          recherche={role === 'enseignant' ? undefined : (s) => `${classeDe(sco, s.classeId)?.nom} ${s.matiere}`}
          filtres={[
            {
              libelle: 'Appel',
              options: [
                { valeur: 'a-faire', libelle: 'À faire' },
                { valeur: 'fait', libelle: 'Fait' },
                { valeur: 'annulee', libelle: 'Séance annulée' },
              ],
              garde: (s, v) => (v === 'annulee' ? !!s.annulation : !s.annulation && s.appel === v),
            },
          ]}
          onLigne={(s) => naviguer(`/appel/${s.id}`)}
          parPage={12}
          colonnes={[
            { cle: 'h', libelle: 'Horaire', rendu: (s) => <strong>{`${s.debut} – ${s.fin}`}</strong> },
            { cle: 'c', libelle: 'Classe', rendu: (s) => classeDe(sco, s.classeId)?.nom },
            { cle: 'm', libelle: 'Matière', rendu: (s) => s.matiere },
            { cle: 'e', libelle: 'Enseignant', rendu: (s) => employeParId(s.enseignantId ?? '')?.nom ?? '—' },
            { cle: 'sa', libelle: 'Salle', rendu: (s) => s.salle },
            {
              cle: 'a',
              libelle: 'Appel',
              rendu: (s) => (s.annulation ? <Badge ton="neutre">Séance annulée</Badge> : s.appel === 'fait' ? <Badge ton="bon">Fait</Badge> : <Badge ton="attention">À faire</Badge>),
            },
            ...(role === 'enseignant'
              ? []
              : [
                  {
                    cle: 'x',
                    libelle: '',
                    align: 'droite' as const,
                    rendu: (s: Seance) =>
                      !s.annulation && s.appel === 'a-faire' ? (
                        <Bouton variante="fantome" icone={CalendarOff} onClick={() => ouvrirAnnulation(s)}>
                          Annuler
                        </Bouton>
                      ) : null,
                  },
                ]),
          ]}
        />
      </Card>
      {annulation && <AnnulerSeance seance={annulation} fermer={fermerAnnulation} />}
    </>
  );
}

// 171. Annuler une séance : motif obligatoire, familles prévenues, pas d'appel
function AnnulerSeance({ seance, fermer }: { seance: Seance; fermer: () => void }) {
  const sco = scolarite.lire();
  const { role } = useSession();
  const nb = sco.eleves.filter((e) => e.classeId === seance.classeId).length;
  return (
    <Confirmation
      titre={`Annuler la séance de ${seance.matiere} (${classeDe(sco, seance.classeId)?.nom}, ${seance.debut}) ?`}
      message="Aucun appel ne pourra être fait pour cette séance."
      consequences={[`Les familles des ${nb} élèves de la classe sont prévenues par SMS, avec le motif.`, 'La séance reste visible, marquée « Séance annulée ».']}
      motif="obligatoire"
      validerMotif={(m) => (m.trim().length < 5 ? 'Motif trop court (5 caractères au moins).' : null)}
      libelleAction="Annuler la séance"
      danger
      fermer={fermer}
      confirmer={(motif) => {
        if (!MODE_DEMO) return void reussir(() => vieScolaireHttp.annulerSeance(seance.id, motif), 'Séance annulée, les familles sont prévenues.');
        const n = actionsVieScolaire.annulerSeance(seance.id, motif, role === 'surveillant' ? 'Surveillant général' : 'Direction', heureCourante());
        notifier(`Séance annulée, ${n} famille(s) prévenue(s) par SMS.`);
      }}
    />
  );
}

const heureCourante = () => {
  const d = new Date();
  return `${String(d.getHours()).padStart(2, '0')}:${String(d.getMinutes()).padStart(2, '0')}`;
};

// 114. Feuille d'appel
export function FeuilleAppelPage() {
  const { id } = useParams();
  const vs = useStore(vieScolaire);
  const sco = useStore(scolarite);
  const naviguer = useNavigate();
  const seance = vs.seances.find((s) => s.id === id);
  const eleves = seance ? sco.eleves.filter((e) => e.classeId === seance.classeId).sort((a, b) => a.nom.localeCompare(b.nom)) : [];
  const [presences, setPresences] = useState<Record<string, { statut: Presence; minutes?: number }>>(() => vs.appels[id ?? ''] ?? {});
  const [horsLigne, setHorsLigne] = useState(false);
  const { role } = useSession();
  const [annulation, ouvrirAnnulation, fermerAnnulation] = useOuverture<Seance>();
  if (!seance) return <Vide icone={SearchX} titre="Séance introuvable" />;
  const annulee = !!seance.annulation;
  const fait = seance.appel === 'fait' || annulee;
  const complet = eleves.every((e) => presences[e.id]);
  const compte = (s: Presence) => Object.values(presences).filter((p) => p.statut === s).length;
  const marquer = (eleveId: string, statut: Presence) => setPresences({ ...presences, [eleveId]: { statut, minutes: statut === 'retard' ? (presences[eleveId]?.minutes ?? 10) : undefined } });
  return (
    <>
      <PageHeader
        titre={`Appel — ${classeDe(sco, seance.classeId)?.nom}`}
        sousTitre={`${seance.matiere} · ${seance.debut} – ${seance.fin} · salle ${seance.salle}`}
        retour="/appel"
        actions={
          <>
            {!fait && role !== 'enseignant' && (
              <Bouton variante="fantome" icone={CalendarOff} onClick={() => ouvrirAnnulation(seance)}>
                Annuler la séance
              </Bouton>
            )}
            {!fait && (
              <label className="check">
                <input type="checkbox" checked={horsLigne} onChange={(e) => setHorsLigne(e.target.checked)} /> Simuler hors ligne
              </label>
            )}
            {!fait && (
              <Bouton icone={CheckCheck} onClick={() => setPresences(Object.fromEntries(eleves.map((e) => [e.id, { statut: 'present' as Presence }])))}>
                Tous présents
              </Bouton>
            )}
            <Bouton
              variante="primaire"
              desactive={!complet || fait}
              onClick={() => {
                if (!MODE_DEMO) {
                  void reussir(() => vieScolaireHttp.validerAppel(seance.id, presences), `Appel validé : ${compte('absent')} absent(s), parents prévenus.`).then((ok) => ok && naviguer('/appel'));
                  return;
                }
                actionsVieScolaire.validerAppel(seance.id, presences, horsLigne);
                notifier(horsLigne ? 'Appel enregistré hors ligne : envoi au retour du réseau.' : `Appel validé : ${compte('absent')} absent(s), parents prévenus par SMS.`, horsLigne ? 'info' : 'bon');
                naviguer('/appel');
              }}
            >
              {annulee ? 'Pas d’appel' : fait ? 'Appel validé' : 'Valider l’appel'}
            </Bouton>
          </>
        }
      />
      {seance.annulation && (
        <p className="callout">
          Séance annulée par {seance.annulation.par} à {seance.annulation.heure} : {seance.annulation.motif}. Pas d’appel pour cette séance.
        </p>
      )}
      {annulation && <AnnulerSeance seance={annulation} fermer={fermerAnnulation} />}
      {horsLigne && (
        <p className="callout callout-attention">
          <CloudOff size={16} aria-hidden /> Hors ligne — l’appel sera enregistré sur ce poste puis synchronisé.
        </p>
      )}
      <Grille colonnes={4}>
        <StatTile libelle="Élèves" valeur={String(eleves.length)} />
        <StatTile libelle="Présents" valeur={String(compte('present'))} />
        <StatTile libelle="Absents" valeur={String(compte('absent'))} />
        <StatTile libelle="Retards" valeur={String(compte('retard'))} />
      </Grille>
      <Card className="mt">
        <ul className="list roll">
          {eleves.map((e) => {
            const p = presences[e.id];
            return (
              <li key={e.id}>
                <CelluleEleve eleve={e}>
                  <span>
                    <strong>{e.nom}</strong> {e.prenoms}
                  </span>
                </CelluleEleve>
                <span className="roll-actions">
                  {p?.statut === 'retard' && (
                    <span className="cell-person small">
                      <Nombre valeur={p.minutes ?? 10} min={1} max={120} onChange={(v) => setPresences({ ...presences, [e.id]: { statut: 'retard', minutes: Number(v) || 1 } })} /> min
                    </span>
                  )}
                  {(['present', 'absent', 'retard'] as Presence[]).map((s) => (
                    <button key={s} disabled={fait} className={`roll-btn roll-${s} ${p?.statut === s ? 'on' : ''}`} aria-pressed={p?.statut === s} onClick={() => marquer(e.id, s)}>
                      {s === 'present' ? 'Présent' : s === 'absent' ? 'Absent' : 'Retard'}
                    </button>
                  ))}
                </span>
              </li>
            );
          })}
        </ul>
      </Card>
    </>
  );
}

const JUSTIF: Record<Absence['justification'], { ton: Ton; libelle: string }> = {
  'non-justifiee': { ton: 'critique', libelle: 'Non justifiée' },
  justificatif: { ton: 'attention', libelle: 'Justificatif envoyé' },
  acceptee: { ton: 'bon', libelle: 'Acceptée' },
  refusee: { ton: 'neutre', libelle: 'Refusée' },
};

// 115. Absents du jour
function AbsentsDuJour() {
  const vs = useStore(vieScolaire);
  const sco = useStore(scolarite);
  const lignes = vs.absences.filter((a) => a.date === AUJOURDHUI);
  return (
    <Card>
      <TableauDonnees
        lignes={lignes}
        cle={(a) => a.id}
        recherche={(a) => nomEleve(a.eleveId)}
        filtres={[{ libelle: 'Classe', options: sco.classes.map((c) => ({ valeur: c.id, libelle: c.nom })), garde: (a, v) => sco.eleves.find((e) => e.id === a.eleveId)?.classeId === v }]}
        vide="Aucun absent aujourd’hui."
        colonnes={[
          { cle: 'e', libelle: 'Élève', rendu: (a) => <CelluleEleve eleve={eleveDe(a.eleveId)} /> },
          { cle: 'c', libelle: 'Classe', rendu: (a) => classeDe(sco, sco.eleves.find((e) => e.id === a.eleveId)?.classeId ?? null)?.nom },
          { cle: 's', libelle: 'Séance', rendu: (a) => a.seance },
          { cle: 'j', libelle: 'Justification', rendu: (a) => <Badge ton={JUSTIF[a.justification].ton}>{JUSTIF[a.justification].libelle}</Badge> },
          {
            cle: 'p',
            libelle: 'Parent',
            rendu: (a) =>
              a.parentPrevenu ? (
                <Badge ton="bon">Prévenu</Badge>
              ) : (
                <Bouton
                  variante="fantome"
                  icone={PhoneCall}
                  onClick={() => {
                    actionsVieScolaire.prevenirParent(a.id);
                    notifier('SMS envoyé au parent.');
                  }}
                >
                  Prévenir
                </Bouton>
              ),
          },
        ]}
      />
    </Card>
  );
}

// 118. Justificatifs à traiter
function Justificatifs() {
  const vs = useStore(vieScolaire);
  const [refus, ouvrirRefus, fermerRefus] = useOuverture<string>();
  const [apercu, ouvrirApercu, fermerApercu] = useOuverture<Absence>();
  const lignes = vs.absences.filter((a) => a.justification === 'justificatif');
  return (
    <Card>
      <Tableau
        lignes={lignes}
        vide="Aucun justificatif en attente."
        colonnes={[
          { cle: 'e', libelle: 'Élève', rendu: (a) => <CelluleEleve eleve={eleveDe(a.eleveId)} /> },
          { cle: 'd', libelle: 'Absence du', rendu: (a) => dateCourte(a.date) },
          { cle: 'm', libelle: 'Motif', rendu: (a) => a.motif },
          {
            cle: 'p',
            libelle: 'Pièce',
            rendu: (a) => (
              <Bouton variante="fantome" icone={Eye} onClick={() => ouvrirApercu(a)}>
                Voir
              </Bouton>
            ),
          },
          {
            cle: 'a',
            libelle: '',
            align: 'droite',
            rendu: (a) => (
              <span className="row-actions">
                <Bouton variante="fantome" onClick={() => ouvrirRefus(a.id)}>
                  Refuser
                </Bouton>
                <Bouton
                  variante="primaire"
                  onClick={() => {
                    if (!MODE_DEMO) return void executer(() => vieScolaireHttp.traiterJustificatif(a.id, true), 'Absence justifiée.');
                    actionsVieScolaire.traiterJustificatif(a.id, true);
                    notifier('Absence justifiée.');
                  }}
                >
                  Accepter
                </Bouton>
              </span>
            ),
          },
        ]}
      />
      {apercu && (
        <Dialogue titre={`Justificatif — ${nomEleve(apercu.eleveId)}`} fermer={fermerApercu}>
          <div className="piece-preview">
            <FileImage size={40} aria-hidden />
            <strong>{apercu.piece}</strong>
            <span className="muted small">Photo envoyée par le parent depuis l’application</span>
          </div>
          <p>Motif déclaré : {apercu.motif}</p>
        </Dialogue>
      )}
      {refus && (
        <Confirmation
          titre="Refuser le justificatif"
          message="Le motif est envoyé au parent."
          motif="obligatoire"
          libelleAction="Refuser"
          danger
          fermer={fermerRefus}
          confirmer={(m) => {
            if (!MODE_DEMO) return void executer(() => vieScolaireHttp.traiterJustificatif(refus, false, m), 'Justificatif refusé.');
            actionsVieScolaire.traiterJustificatif(refus, false, m);
            notifier('Justificatif refusé.');
          }}
        />
      )}
    </Card>
  );
}

const GRAVITE: Record<Incident['gravite'], { ton: Ton; libelle: string }> = {
  mineur: { ton: 'attention', libelle: 'Mineur' },
  moyen: { ton: 'serieux', libelle: 'Moyen' },
  grave: { ton: 'critique', libelle: 'Grave' },
};

// 120. Incidents (+ 119 signaler, 121 proposer une sanction)
function IncidentsVue() {
  const vs = useStore(vieScolaire);
  const [params] = useSearchParams();
  const [signalement, ouvrirSignalement, fermerSignalement] = useOuverture(params.get('action') === 'signaler' ? true : null);
  const [sanction, ouvrirSanction, fermerSanction] = useOuverture<Incident>();
  return (
    <Card>
      <TableauDonnees
        lignes={vs.incidents}
        cle={(i) => i.id}
        recherche={(i) => `${i.description} ${i.eleves.map(nomEleve).join(' ')}`}
        filtres={[{ libelle: 'Gravité', options: (Object.keys(GRAVITE) as Incident['gravite'][]).map((g) => ({ valeur: g, libelle: GRAVITE[g].libelle })), garde: (i, v) => i.gravite === v }]}
        outils={
          <Bouton variante="primaire" icone={ShieldAlert} onClick={() => ouvrirSignalement(true)}>
            Signaler un incident
          </Bouton>
        }
        colonnes={[
          { cle: 'd', libelle: 'Date', rendu: (i) => dateCourte(i.date) },
          { cle: 'e', libelle: 'Élève(s)', rendu: (i) => <strong>{i.eleves.map(nomEleve).join(', ')}</strong> },
          { cle: 'l', libelle: 'Lieu', rendu: (i) => i.lieu },
          { cle: 'desc', libelle: 'Description', rendu: (i) => i.description },
          { cle: 'g', libelle: 'Gravité', rendu: (i) => <Badge ton={GRAVITE[i.gravite].ton}>{GRAVITE[i.gravite].libelle}</Badge> },
          {
            cle: 's',
            libelle: '',
            align: 'droite',
            rendu: (i) =>
              vs.sanctions.some((s) => s.incidentId === i.id) ? (
                <Badge ton="info">Sanction proposée</Badge>
              ) : (
                <Bouton variante="fantome" onClick={() => ouvrirSanction(i)}>
                  Proposer une sanction
                </Bouton>
              ),
          },
        ]}
      />
      {signalement && <SignalerIncident fermer={fermerSignalement} />}
      {sanction && <ProposerSanction incident={sanction} fermer={fermerSanction} />}
    </Card>
  );
}

function ChoixEleves({ choisis, setChoisis }: { choisis: string[]; setChoisis: (v: string[]) => void }) {
  const [q, setQ] = useState('');
  const sco = scolarite.lire();
  const res = q.trim().length >= 2 ? sco.eleves.filter((e) => `${e.nom} ${e.prenoms}`.toLowerCase().includes(q.toLowerCase()) && !choisis.includes(e.id)).slice(0, 5) : [];
  return (
    <>
      <Texte valeur={q} onChange={setQ} placeholder="Nom de l’élève" />
      <div className="suggestions">
        {res.map((e: Eleve) => (
          <button
            key={e.id}
            onClick={() => {
              setChoisis([...choisis, e.id]);
              setQ('');
            }}
          >
            {nomComplet(e)} · {classeDe(sco, e.classeId)?.nom}
          </button>
        ))}
      </div>
      <div className="cell-badges">
        {choisis.map((id) => (
          <button key={id} className="chip" onClick={() => setChoisis(choisis.filter((x) => x !== id))}>
            {nomEleve(id)} ✕
          </button>
        ))}
      </div>
    </>
  );
}

// 119
function SignalerIncident({ fermer }: { fermer: () => void }) {
  const [i, setI] = useState({ eleves: [] as string[], date: AUJOURDHUI, lieu: 'Cour de récréation', description: '', gravite: 'mineur' as Incident['gravite'] });
  return (
    <Dialogue
      titre="Signaler un incident"
      fermer={fermer}
      actions={
        <>
          <Bouton onClick={fermer}>Annuler</Bouton>
          <Bouton
            variante="primaire"
            desactive={i.eleves.length === 0 || i.description.trim().length < 5}
            onClick={() => {
              if (!MODE_DEMO) return void reussir(() => vieScolaireHttp.signalerIncident({ ...i, declarant: '' }), 'Incident enregistré.').then((ok) => ok && fermer());
              actionsVieScolaire.signalerIncident({ ...i, declarant: 'Pacôme Adjaho (surveillant)' });
              notifier('Incident enregistré.');
              fermer();
            }}
          >
            Signaler
          </Bouton>
        </>
      }
    >
      <Champ libelle="Élève(s) concerné(s)">
        <ChoixEleves choisis={i.eleves} setChoisis={(eleves) => setI({ ...i, eleves })} />
      </Champ>
      <Formulaire>
        <Champ libelle="Date">
          <Texte type="date" valeur={i.date} onChange={(date) => setI({ ...i, date })} />
        </Champ>
        <Champ libelle="Lieu">
          <Texte valeur={i.lieu} onChange={(lieu) => setI({ ...i, lieu })} />
        </Champ>
        <Champ libelle="Gravité">
          <Choix valeur={i.gravite} onChange={(gravite) => setI({ ...i, gravite })} options={(Object.keys(GRAVITE) as Incident['gravite'][]).map((g) => ({ valeur: g, libelle: GRAVITE[g].libelle }))} />
        </Champ>
        <Champ libelle="Description" large>
          <Zone valeur={i.description} onChange={(description) => setI({ ...i, description })} />
        </Champ>
      </Formulaire>
    </Dialogue>
  );
}

// 121
function ProposerSanction({ incident, fermer }: { incident?: Incident; fermer: () => void }) {
  const [s, setS] = useState({ eleveId: incident?.eleves[0] ?? '', type: 'Avertissement' as Sanction['type'], duree: '', motif: incident?.description ?? '' });
  return (
    <Dialogue
      titre="Proposer une sanction"
      fermer={fermer}
      actions={
        <>
          <Bouton onClick={fermer}>Annuler</Bouton>
          <Bouton
            variante="primaire"
            desactive={!s.eleveId || s.motif.trim().length < 3}
            onClick={() => {
              if (!MODE_DEMO) {
                const sanction = { ...s, duree: s.duree || undefined, incidentId: incident?.id, proposePar: '', date: AUJOURDHUI };
                return void reussir(() => vieScolaireHttp.proposerSanction(sanction), 'Sanction proposée à la direction.').then((ok) => ok && fermer());
              }
              actionsVieScolaire.proposerSanction({ ...s, duree: s.duree || undefined, incidentId: incident?.id, proposePar: 'Surveillant général', date: AUJOURDHUI });
              notifier('Sanction proposée à la direction.');
              fermer();
            }}
          >
            Proposer
          </Bouton>
        </>
      }
    >
      <Formulaire>
        <Champ libelle="Élève" large>
          <Choix valeur={s.eleveId} onChange={(eleveId) => setS({ ...s, eleveId })} vide="Choisir…" options={(incident?.eleves ?? []).map((id) => ({ valeur: id, libelle: nomEleve(id) }))} />
        </Champ>
        <Champ libelle="Type">
          <Choix valeur={s.type} onChange={(type) => setS({ ...s, type })} options={(['Avertissement', 'Blâme', 'Retenue', 'Exclusion temporaire'] as const).map((t) => ({ valeur: t, libelle: t }))} />
        </Champ>
        <Champ libelle="Durée">
          <Texte valeur={s.duree} onChange={(duree) => setS({ ...s, duree })} placeholder="2 jours, 2 heures…" />
        </Champ>
        <Champ libelle="Motif" large>
          <Zone valeur={s.motif} onChange={(motif) => setS({ ...s, motif })} />
        </Champ>
      </Formulaire>
      {incident && <p className="small muted">Lien vers l’incident du {dateCourte(incident.date)} ({incident.lieu}).</p>}
    </Dialogue>
  );
}

// 122, 172. Sanctions : validation, puis exécution ou annulation
export const STATUT_SANCTION: Record<Sanction['statut'], { ton: Ton; libelle: string }> = {
  proposee: { ton: 'attention', libelle: 'Proposée' },
  validee: { ton: 'critique', libelle: 'Prononcée' },
  executee: { ton: 'bon', libelle: 'Exécutée' },
  annulee: { ton: 'neutre', libelle: 'Annulée' },
  rejetee: { ton: 'neutre', libelle: 'Rejetée' },
};

function SanctionsAValider() {
  const vs = useStore(vieScolaire);
  const [detail, ouvrirDetail, fermerDetail] = useOuverture<string>();
  const sanction = vs.sanctions.find((x) => x.id === detail);
  return (
    <Card>
      <p className="callout callout-info">Les parents sont prévenus quand une sanction est prononcée, puis si elle est annulée.</p>
      <TableauDonnees
        lignes={vs.sanctions}
        cle={(s) => s.id}
        recherche={(s) => nomEleve(s.eleveId)}
        filtres={[{ libelle: 'Statut', options: Object.entries(STATUT_SANCTION).map(([v, x]) => ({ valeur: v, libelle: x.libelle })), garde: (s, v) => s.statut === v }]}
        onLigne={(s) => ouvrirDetail(s.id)}
        colonnes={[
          { cle: 'e', libelle: 'Élève', rendu: (s) => <CelluleEleve eleve={eleveDe(s.eleveId)} /> },
          { cle: 't', libelle: 'Sanction', rendu: (s) => `${s.type}${s.duree ? ` · ${s.duree}` : ''}` },
          { cle: 'm', libelle: 'Motif', rendu: (s) => s.motif },
          { cle: 'p', libelle: 'Proposée par', rendu: (s) => `${s.proposePar}, le ${dateCourte(s.date)}` },
          {
            cle: 'a',
            libelle: 'Statut',
            align: 'droite',
            rendu: (s) =>
              s.statut === 'proposee' ? (
                <span className="row-actions">
                  <Bouton
                    variante="fantome"
                    onClick={() => {
                      if (!MODE_DEMO) return void executer(() => vieScolaireHttp.deciderSanction(s.id, 'rejetee'), 'Sanction rejetée.');
                      actionsVieScolaire.deciderSanction(s.id, 'rejetee');
                      notifier('Sanction rejetée.');
                    }}
                  >
                    Rejeter
                  </Bouton>
                  <Bouton
                    variante="primaire"
                    onClick={() => {
                      if (!MODE_DEMO) return void executer(() => vieScolaireHttp.deciderSanction(s.id, 'validee'), 'Sanction prononcée, parents prévenus.');
                      actionsVieScolaire.deciderSanction(s.id, 'validee');
                      notifier('Sanction prononcée, parents prévenus.');
                    }}
                  >
                    Valider
                  </Bouton>
                </span>
              ) : (
                <Badge ton={STATUT_SANCTION[s.statut].ton}>{STATUT_SANCTION[s.statut].libelle}</Badge>
              ),
          },
        ]}
      />
      {sanction && <DetailSanction s={sanction} fermer={fermerDetail} />}
    </Card>
  );
}

function DetailSanction({ s, fermer }: { s: Sanction; fermer: () => void }) {
  const vs = useStore(vieScolaire);
  const sco = useStore(scolarite);
  const [annulation, ouvrirAnnulation, fermerAnnulation] = useOuverture();
  const [execution, ouvrirExecution, fermerExecution] = useOuverture();
  const eleve = sco.eleves.find((e) => e.id === s.eleveId);
  const incident = vs.incidents.find((i) => i.id === s.incidentId);
  const statut = STATUT_SANCTION[s.statut];
  return (
    <PanneauLateral
      titre={`${s.type} — ${nomEleve(s.eleveId)}`}
      fermer={fermer}
      actions={
        s.statut === 'validee' && (
          <>
            <Bouton variante="fantome" icone={XCircle} onClick={() => ouvrirAnnulation(true)}>
              Annuler
            </Bouton>
            <Bouton variante="primaire" icone={CheckCircle2} onClick={() => ouvrirExecution(true)}>
              Marquer exécutée
            </Bouton>
          </>
        )
      }
    >
      <Infos
        lignes={[
          ['Statut', <Badge key="s" ton={statut.ton}>{statut.libelle}</Badge>],
          ['Élève', `${nomEleve(s.eleveId)}${eleve ? ` · ${classeDe(sco, eleve.classeId)?.nom ?? ''}` : ''}`],
          ['Sanction', `${s.type}${s.duree ? ` · ${s.duree}` : ''}`],
          ['Motif', s.motif],
          ['Proposée par', `${s.proposePar}, le ${dateCourte(s.date)}`],
          ...(s.executeeLe ? [['Exécutée le', dateCourte(s.executeeLe)] as [string, string]] : []),
          ...(s.annulation ? [['Annulée le', `${dateCourte(s.annulation.date)} : ${s.annulation.motif}`] as [string, string]] : []),
        ]}
      />
      {incident && (
        <>
          <h3 className="small-title mt">Incident lié</h3>
          <p className="m0">
            {dateCourte(incident.date)} · {incident.lieu}
          </p>
          <p className="muted small">{incident.description}</p>
        </>
      )}
      {s.statut === 'proposee' && <p className="callout callout-info mt">En attente de la décision de la direction.</p>}
      {execution && (
        <Confirmation
          titre="Marquer la sanction exécutée ?"
          message={`${s.type}${s.duree ? ` (${s.duree})` : ''} de ${nomEleve(s.eleveId)}, exécutée le ${dateCourte(AUJOURDHUI)}.`}
          libelleAction="Marquer exécutée"
          fermer={fermerExecution}
          confirmer={() => {
            actionsVieScolaire.executerSanction(s.id);
            notifier('Sanction marquée exécutée.');
          }}
        />
      )}
      {annulation && (
        <Confirmation
          titre="Annuler la sanction ?"
          message="La sanction est retirée du dossier de l’élève ; les parents sont prévenus de l’annulation."
          motif="obligatoire"
          libelleAction="Annuler la sanction"
          danger
          fermer={fermerAnnulation}
          confirmer={(m) => {
            actionsVieScolaire.annulerSanction(s.id, m);
            notifier('Sanction annulée, parents prévenus.', 'info');
          }}
        />
      )}
    </PanneauLateral>
  );
}

export function AbsencesPage() {
  const vs = useStore(vieScolaire);
  const [onglet, setOnglet] = useState<'jour' | 'justif'>('jour');
  return (
    <>
      <PageHeader titre="Absences" sousTitre={`Jeudi ${dateCourte(AUJOURDHUI)}`} />
      <Onglets
        actif={onglet}
        onChange={setOnglet}
        onglets={[
          { valeur: 'jour', libelle: 'Absents du jour', compteur: vs.absences.filter((a) => a.date === AUJOURDHUI).length },
          { valeur: 'justif', libelle: 'Justificatifs à traiter', compteur: vs.absences.filter((a) => a.justification === 'justificatif').length },
        ]}
      />
      {onglet === 'jour' ? <AbsentsDuJour /> : <Justificatifs />}
    </>
  );
}

export function IncidentsPage() {
  return (
    <>
      <PageHeader titre="Incidents" />
      <IncidentsVue />
    </>
  );
}

export function VieScolairePage() {
  const vs = useStore(vieScolaire);
  const [onglet, setOnglet] = useState<'jour' | 'justif' | 'incidents' | 'sanctions'>('jour');
  return (
    <>
      <PageHeader titre="Vie scolaire" />
      <Onglets
        actif={onglet}
        onChange={setOnglet}
        onglets={[
          { valeur: 'jour', libelle: 'Absents du jour' },
          { valeur: 'justif', libelle: 'Justificatifs', compteur: vs.absences.filter((a) => a.justification === 'justificatif').length },
          { valeur: 'incidents', libelle: 'Incidents' },
          { valeur: 'sanctions', libelle: 'Sanctions', compteur: vs.sanctions.filter((s) => s.statut === 'proposee').length },
        ]}
      />
      {onglet === 'jour' && <AbsentsDuJour />}
      {onglet === 'justif' && <Justificatifs />}
      {onglet === 'incidents' && <IncidentsVue />}
      {onglet === 'sanctions' && <SanctionsAValider />}
    </>
  );
}

// 123. Cahier de textes
export function CahierPage() {
  const vs = useStore(vieScolaire);
  const sco = useStore(scolarite);
  const [params] = useSearchParams();
  const miennes = vs.seances.filter((s) => s.enseignantId === MOI_ENSEIGNANT);
  const passees: Seance[] = [
    { id: 'se-4b-0912', date: '2026-12-09', coursId: '', classeId: 'c14', matiere: 'Mathématiques', enseignantId: MOI_ENSEIGNANT, debut: '10:30', fin: '11:30', salle: 'B08', appel: 'fait' },
    { id: 'se-tld-0812', date: '2026-12-08', coursId: '', classeId: 'c20', matiere: 'Mathématiques', enseignantId: MOI_ENSEIGNANT, debut: '15:00', fin: '17:00', salle: 'A03', appel: 'fait' },
    ...miennes,
  ];
  const [seance, ouvrirSeance, fermerSeance] = useOuverture<Seance>(passees.find((s) => s.id === params.get('seance')) ?? null);
  return (
    <>
      <PageHeader titre="Cahier de textes" />
      <Card>
        <Liste>
          {passees.map((s) => {
            const entree = vs.cahier.find((c) => c.seanceId === s.id);
            return (
              <li key={s.id}>
                <div>
                  <strong>
                    {classeDe(sco, s.classeId)?.nom} · {s.matiere}
                  </strong>
                  <div className="small muted">
                    {dateCourte(s.date)} · {s.debut} – {s.fin}
                    {entree && ` · ${entree.contenu.slice(0, 60)}${entree.devoir ? ' · devoir donné' : ''}`}
                  </div>
                </div>
                {entree ? (
                  <Bouton variante="fantome" onClick={() => ouvrirSeance(s)}>
                    Modifier
                  </Bouton>
                ) : (
                  <Bouton icone={BookOpen} onClick={() => ouvrirSeance(s)}>
                    Remplir
                  </Bouton>
                )}
              </li>
            );
          })}
        </Liste>
      </Card>
      {seance && <RemplirCahier seance={seance} fermer={fermerSeance} />}
    </>
  );
}

function RemplirCahier({ seance, fermer }: { seance: Seance; fermer: () => void }) {
  const existante = vieScolaire.lire().cahier.find((c) => c.seanceId === seance.id);
  const [contenu, setContenu] = useState(existante?.contenu ?? '');
  const [devoir, setDevoir] = useState(!!existante?.devoir);
  const [enonce, setEnonce] = useState(existante?.devoir?.enonce ?? '');
  const [pour, setPour] = useState(existante?.devoir?.pour ?? '2026-12-15');
  const [piece, setPiece] = useState<string | null>(existante?.devoir?.piece ?? null);
  return (
    <Dialogue
      titre={`Cahier de textes — ${classeDe(scolarite.lire(), seance.classeId)?.nom}, ${dateCourte(seance.date)}`}
      fermer={fermer}
      large
      actions={
        <>
          <Bouton onClick={fermer}>Annuler</Bouton>
          <Bouton
            variante="primaire"
            desactive={contenu.trim().length < 5 || (devoir && enonce.trim().length < 3)}
            onClick={() => {
              if (!MODE_DEMO)
                return void reussir(
                  () => vieScolaireHttp.remplirCahier(seance.id, contenu, devoir ? { enonce, pour } : undefined),
                  devoir ? 'Cahier rempli, devoir visible des élèves et des parents.' : 'Cahier de textes rempli.',
                ).then((ok) => ok && fermer());
              actionsVieScolaire.remplirCahier({ seanceId: seance.id, contenu, devoir: devoir ? { enonce, pour, piece: piece ?? undefined } : undefined });
              notifier(devoir ? 'Cahier rempli, devoir visible des élèves et des parents.' : 'Cahier de textes rempli.');
              fermer();
            }}
          >
            Enregistrer
          </Bouton>
        </>
      }
    >
      <Champ libelle="Contenu du cours">
        <Zone valeur={contenu} onChange={setContenu} lignes={4} placeholder="Chapitre 4 : équations du second degré — discriminant, exemples." />
      </Champ>
      <label className="check">
        <input type="checkbox" checked={devoir} onChange={(e) => setDevoir(e.target.checked)} /> Donner un devoir
      </label>
      {devoir && (
        <Formulaire>
          <Champ libelle="Énoncé" large>
            <Zone valeur={enonce} onChange={setEnonce} />
          </Champ>
          <Champ libelle="À rendre le">
            <Texte type="date" valeur={pour} onChange={setPour} />
          </Champ>
          <Champ libelle="Pièce jointe">
            <Depot fichier={piece} onChange={setPiece} texte="Fiche d’exercices (PDF)" />
          </Champ>
        </Formulaire>
      )}
    </Dialogue>
  );
}

// Onglet « Absences et discipline » de la fiche élève
export function AbsencesEleve({ eleve }: { eleve: Eleve }) {
  const vs = useStore(vieScolaire);
  const absences = vs.absences.filter((a) => a.eleveId === eleve.id);
  const sanctions = vs.sanctions.filter((s) => s.eleveId === eleve.id);
  return (
    <>
      <h3 className="small-title">Absences</h3>
      <Tableau
        lignes={absences}
        vide="Aucune absence."
        colonnes={[
          { cle: 'd', libelle: 'Date', rendu: (a) => dateCourte(a.date) },
          { cle: 's', libelle: 'Séance', rendu: (a) => a.seance },
          { cle: 'j', libelle: 'Justification', rendu: (a) => <Badge ton={JUSTIF[a.justification].ton}>{JUSTIF[a.justification].libelle}</Badge> },
        ]}
      />
      <h3 className="small-title mt">Sanctions</h3>
      <Tableau
        lignes={sanctions}
        vide="Aucune sanction."
        colonnes={[
          { cle: 't', libelle: 'Sanction', rendu: (s) => s.type },
          { cle: 'm', libelle: 'Motif', rendu: (s) => s.motif },
          { cle: 's', libelle: 'Statut', rendu: (s) => <Badge ton={STATUT_SANCTION[s.statut].ton}>{STATUT_SANCTION[s.statut].libelle}</Badge> },
        ]}
      />
    </>
  );
}

export const ROUTES_VIE_SCOLAIRE: Route[] = [
  { chemin: 'emploi-du-temps', element: <EmploiDuTempsPage /> },
  { chemin: 'appel', element: <SeancesDuJourPage /> },
  { chemin: 'appel/:id', element: <FeuilleAppelPage /> },
  { chemin: 'absences', element: <AbsencesPage /> },
  { chemin: 'incidents', element: <IncidentsPage /> },
  { chemin: 'vie-scolaire', element: <VieScolairePage /> },
  { chemin: 'cahier', element: <CahierPage /> },
];

