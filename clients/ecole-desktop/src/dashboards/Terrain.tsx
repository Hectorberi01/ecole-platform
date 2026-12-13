import { BookOpen, CalendarClock, ClipboardCheck, ClipboardList, FileWarning, MessageSquare, PhoneCall, ShieldAlert, Timer, UserRound, UserX, Wallet } from 'lucide-react';
import { useNavigate } from 'react-router-dom';
import type { AccueilEleve, AccueilEnseignant, AccueilParent, AccueilSurveillant } from '../api/types';
import { Barres, Colonnes } from '../components/charts';
import { Confirmation, useOuverture } from '../components/dialogue';
import { notifier } from '../components/toast';
import { actionsVieScolaire } from '../demo/vieScolaire';
import { Badge, Bouton, Card, Grille, Liste, PageHeader, StatTile, Tableau } from '../components/ui';
import { entier, fcfa, note } from '../domain/format';
import { useSession } from '../session/SessionContext';
import { Charge } from './Charge';

const aujourdhui = () => {
  const texte = new Intl.DateTimeFormat('fr-FR', { weekday: 'long', day: 'numeric', month: 'long' }).format(new Date());
  return texte[0].toUpperCase() + texte.slice(1);
};

export function AccueilEnseignant() {
  const { api, ecole } = useSession();
  const naviguer = useNavigate();
  return (
    <>
      <PageHeader titre="Accueil" sousTitre={`${aujourdhui()} · ${ecole?.nom}`} />
      <Charge cle={ecole?.id ?? ''} charger={() => api.accueilEnseignant(ecole!.id)}>
        {(d: AccueilEnseignant) => (
          <>
            <Grille colonnes={4}>
              <StatTile libelle="Séances aujourd’hui" icone={CalendarClock} valeur={entier(d.seancesDuJour.length)} detail={`${d.seancesDuJour.filter((s) => !s.appelFait && !s.annulee).length} appels à faire`} />
              <StatTile libelle="Notes à saisir" icone={ClipboardList} valeur={entier(d.notesASaisir.reduce((s, n) => s + (n.total - n.saisies), 0))} detail="notes manquantes" />
              <StatTile libelle="Cahier de textes" icone={BookOpen} valeur={entier(d.cahierDeTextes.length)} detail="séances à compléter" />
              <StatTile libelle="Mes heures" icone={Timer} valeur={`${d.heuresMois} h`} detail="effectuées ce mois" />
            </Grille>
            <Card titre="Séances du jour">
              <Liste>
                {d.seancesDuJour.map((s) => (
                  <li key={s.seanceId}>
                    <div className="seance">
                      <span className="seance-time">
                        {s.debut}
                        <span className="muted small">{s.fin}</span>
                      </span>
                      <div>
                        <strong>
                          {s.classe} · {s.matiere}
                        </strong>
                        <div className="small muted">Salle {s.salle}</div>
                      </div>
                    </div>
                    {s.annulee ? <Badge ton="neutre">Séance annulée</Badge> : s.appelFait ? <Badge ton="bon">Appel fait</Badge> : <Bouton variante="primaire" icone={ClipboardCheck} onClick={() => naviguer(`/appel/${s.seanceId}`)}>Faire l’appel</Bouton>}
                  </li>
                ))}
              </Liste>
            </Card>
            <div className="grid grid-2">
              <Card titre="Notes à saisir">
                <Tableau
                  lignes={d.notesASaisir}
                  colonnes={[
                    { cle: 'classe', libelle: 'Classe', rendu: (l) => <strong>{l.classe}</strong> },
                    { cle: 'evaluation', libelle: 'Évaluation', rendu: (l) => l.evaluation },
                    { cle: 'limite', libelle: 'Avant le', rendu: (l) => l.dateLimite },
                    {
                      cle: 'avancement',
                      libelle: 'Saisies',
                      align: 'droite',
                      rendu: (l) => (
                        <span className="progress-cell">
                          <span className="progress">
                            <span style={{ width: `${(l.saisies / l.total) * 100}%` }} />
                          </span>
                          {l.saisies}/{l.total}
                        </span>
                      ),
                    },
                  ]}
                />
              </Card>
              <Card titre="Cahier de textes à compléter">
                <Liste>
                  {d.cahierDeTextes.map((c, i) => (
                    <li key={`${c.classe}-${c.date}-${i}`}>
                      <div>
                        <strong>{c.classe}</strong> <span className="muted">· {c.matiere}</span>
                        <div className="small muted">Séance du {c.date}</div>
                      </div>
                      <Bouton onClick={() => naviguer(`/cahier?seance=${c.seanceId}`)}>Compléter</Bouton>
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

const GRAVITE = { mineur: 'attention', moyen: 'serieux', grave: 'critique' } as const;

export function AccueilSurveillant() {
  const { api, ecole } = useSession();
  const naviguer = useNavigate();
  const [refus, ouvrirRefus, fermerRefus] = useOuverture<{ absenceId: string; eleve: string }>();
  return (
    <>
      <PageHeader
        titre="Accueil"
        sousTitre={`Vie scolaire · ${ecole?.nom}`}
        actions={
          <Bouton variante="primaire" icone={ShieldAlert} onClick={() => naviguer('/incidents?action=signaler')}>
            Signaler un incident
          </Bouton>
        }
      />
      <Charge cle={ecole?.id ?? ''} charger={() => api.accueilSurveillant(ecole!.id)}>
        {(d: AccueilSurveillant, recharger) => (
          <>
            <Grille colonnes={3}>
              <StatTile libelle="Absents aujourd’hui" icone={UserX} valeur={entier(d.absentsDuJour.length)} detail={`${d.absentsDuJour.filter((a) => !a.parentPrevenu).length} parents à prévenir`} />
              <StatTile libelle="Justificatifs à traiter" icone={FileWarning} valeur={entier(d.justificatifsATraiter.length)} />
              <StatTile libelle="Incidents cette semaine" icone={ShieldAlert} valeur={entier(d.incidents.length)} detail={`${d.incidents.filter((i) => i.gravite === 'grave').length} grave`} />
            </Grille>
            <div className="grid grid-main">
              <Card titre="Absents du jour">
                <Tableau
                  lignes={d.absentsDuJour}
                  colonnes={[
                    { cle: 'eleve', libelle: 'Élève', rendu: (l) => <strong>{l.eleve}</strong> },
                    { cle: 'classe', libelle: 'Classe', rendu: (l) => l.classe },
                    { cle: 'depuis', libelle: 'Depuis', rendu: (l) => l.depuis },
                    {
                      cle: 'parent',
                      libelle: 'Parent',
                      rendu: (l) => (l.parentPrevenu ? <Badge ton="bon">Prévenu</Badge> : (
                          <Bouton
                            variante="fantome"
                            icone={PhoneCall}
                            onClick={() => {
                              actionsVieScolaire.prevenirParent(l.absenceId);
                              notifier('SMS envoyé au parent.');
                              recharger();
                            }}
                          >
                            Prévenir
                          </Bouton>
                        )),
                    },
                  ]}
                />
              </Card>
              <Card titre="Absences par jour" sousTitre="Semaine en cours">
                <Colonnes donnees={d.absencesParJour} cleX="jour" libelleX="Jour" series={[{ cle: 'absences', libelle: 'Absences' }]} format={entier} hauteur={220} />
              </Card>
            </div>
            <div className="grid grid-2">
              <Card titre="Justificatifs à traiter">
                <Liste>
                  {d.justificatifsATraiter.map((j) => (
                    <li key={j.absenceId}>
                      <div>
                        <strong>{j.eleve}</strong> <span className="muted">· {j.classe}</span>
                        <div className="small muted">
                          {j.motif} — absence du {j.date}
                        </div>
                      </div>
                      <div className="row-actions">
                        <Bouton variante="fantome" onClick={() => ouvrirRefus({ absenceId: j.absenceId, eleve: j.eleve })}>
                          Refuser
                        </Bouton>
                        <Bouton
                          variante="primaire"
                          onClick={() => {
                            actionsVieScolaire.traiterJustificatif(j.absenceId, true);
                            notifier('Justificatif accepté.');
                            recharger();
                          }}
                        >
                          Accepter
                        </Bouton>
                      </div>
                    </li>
                  ))}
                </Liste>
              </Card>
              <Card titre="Derniers incidents">
                <Liste>
                  {d.incidents.map((i) => (
                    <li key={i.date + i.eleve}>
                      <div>
                        <strong>{i.nature}</strong>
                        <div className="small muted">
                          {i.eleve} · {i.classe} · {i.date}
                        </div>
                      </div>
                      <Badge ton={GRAVITE[i.gravite]}>{i.gravite[0].toUpperCase() + i.gravite.slice(1)}</Badge>
                    </li>
                  ))}
                </Liste>
              </Card>
            </div>
            {refus && (
              <Confirmation
                titre={`Refuser le justificatif de ${refus.eleve}`}
                message="Le motif est envoyé au parent."
                motif="obligatoire"
                libelleAction="Refuser"
                danger
                fermer={fermerRefus}
                confirmer={(motif) => {
                  actionsVieScolaire.traiterJustificatif(refus.absenceId, false, motif);
                  notifier('Justificatif refusé, parent prévenu.');
                  recharger();
                }}
              />
            )}
          </>
        )}
      </Charge>
    </>
  );
}

export function AccueilParent() {
  const { api } = useSession();
  const naviguer = useNavigate();
  return (
    <>
      <PageHeader titre="Accueil" sousTitre="Mes enfants" />
      <Charge cle="parent" charger={() => api.accueilParent()}>
        {(d: AccueilParent) => (
          <>
            <div className="grid grid-3">
              {d.enfants.map((e) => (
                <Card key={e.nom} className={e.lectureSeule ? 'readonly' : ''}>
                  {e.lectureSeule && <div className="banner">Historique en lecture seule · enfant transféré</div>}
                  <div className="child">
                    <span className="avatar avatar-lg" aria-hidden>
                      {e.nom
                        .split(' ')
                        .map((p) => p[0])
                        .join('')}
                    </span>
                    <div>
                      <strong>{e.nom}</strong>
                      <div className="small muted">
                        {e.classe} · {e.ecole}
                      </div>
                    </div>
                  </div>
                  <dl className="facts">
                    <div>
                      <dt>Moyenne</dt>
                      <dd>{e.moyenne === null ? '—' : note(e.moyenne)}</dd>
                    </div>
                    <div>
                      <dt>Absences ce mois</dt>
                      <dd>{e.absencesMois}</dd>
                    </div>
                    <div>
                      <dt>Reste à payer</dt>
                      <dd>{e.soldeAPayer === 0 ? <Badge ton="bon">À jour</Badge> : fcfa(e.soldeAPayer)}</dd>
                    </div>
                  </dl>
                  {e.prochaineEcheance && <p className="small muted">Prochaine échéance : {e.prochaineEcheance}</p>}
                  {!e.lectureSeule && (
                    <div className="row-actions">
                      {e.soldeAPayer > 0 && (
                        <Bouton variante="primaire" icone={Wallet} onClick={() => naviguer(`/paiements?payer=${e.eleveId}`)}>
                          Payer
                        </Bouton>
                      )}
                      <Bouton icone={ClipboardList} onClick={() => naviguer(`/notes?enfant=${e.eleveId}`)}>
                        Notes
                      </Bouton>
                      {e.eleveId && (
                        <Bouton icone={UserRound} onClick={() => naviguer(`/enfants/${e.eleveId}`)}>
                          Fiche
                        </Bouton>
                      )}
                      <Bouton variante="fantome" icone={MessageSquare} onClick={() => naviguer('/messages')}>
                        Messages
                      </Bouton>
                    </div>
                  )}
                </Card>
              ))}
            </div>
            <Card titre="Dernières notes">
              <Tableau
                lignes={d.dernieresNotes}
                colonnes={[
                  { cle: 'date', libelle: 'Date', rendu: (l) => l.date },
                  { cle: 'enfant', libelle: 'Enfant', rendu: (l) => l.enfant },
                  { cle: 'matiere', libelle: 'Matière', rendu: (l) => l.matiere },
                  { cle: 'note', libelle: 'Note', align: 'droite', rendu: (l) => <strong>{note(l.note, l.sur)}</strong> },
                ]}
              />
            </Card>
          </>
        )}
      </Charge>
    </>
  );
}

export function AccueilEleve() {
  const { api } = useSession();
  return (
    <>
      <PageHeader titre="Accueil" sousTitre="Bonjour !" />
      <Charge cle="eleve" charger={() => api.accueilEleve()}>
        {(d: AccueilEleve) => (
          <>
            <Grille colonnes={3}>
              <StatTile libelle="Prochain cours" icone={CalendarClock} valeur={`${d.prochainCours.debut} · ${d.prochainCours.matiere}`} detail={`${d.prochainCours.salle} · ${d.prochainCours.enseignant}`} />
              <StatTile libelle="Moyenne générale" icone={ClipboardList} valeur={note(d.moyenneGenerale)} detail={`Rang ${d.rang}`} />
              <StatTile libelle="Devoirs à faire" icone={BookOpen} valeur={entier(d.devoirs.length)} detail="cette semaine" />
            </Grille>
            <div className="grid grid-main">
              <Card titre="Moyennes par matière" sousTitre="Trimestre en cours, sur 20">
                <Barres donnees={d.moyennesParMatiere} cleX="matiere" libelleX="Matière" series={[{ cle: 'moyenne', libelle: 'Moyenne' }]} format={(v) => note(v)} formatEtiquette={(v) => String(v).replace('.', ',')} />
              </Card>
              <Card titre="Devoirs à faire">
                <Liste>
                  {d.devoirs.map((dv) => (
                    <li key={dv.intitule}>
                      <div>
                        <strong>{dv.matiere}</strong>
                        <div className="small muted">{dv.intitule}</div>
                      </div>
                      <span className="muted small">{dv.pour}</span>
                    </li>
                  ))}
                </Liste>
              </Card>
            </div>
            <Card titre="Dernières notes">
              <Tableau
                lignes={d.dernieresNotes}
                colonnes={[
                  { cle: 'date', libelle: 'Date', rendu: (l) => l.date },
                  { cle: 'matiere', libelle: 'Matière', rendu: (l) => l.matiere },
                  { cle: 'note', libelle: 'Note', align: 'droite', rendu: (l) => <strong>{note(l.note, l.sur)}</strong> },
                ]}
              />
            </Card>
          </>
        )}
      </Charge>
    </>
  );
}
