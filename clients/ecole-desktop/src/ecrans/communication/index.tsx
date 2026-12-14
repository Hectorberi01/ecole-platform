import { JournalNotificationsPage } from './journal';
import { useEffect, useRef, useState } from 'react';
import { CalendarClock, Megaphone, MessageSquarePlus, Paperclip, Pencil, Send, Smartphone } from 'lucide-react';
import { Dialogue, useOuverture } from '../../components/dialogue';
import { Case, Champ, Choix, Formulaire, Texte, Zone } from '../../components/formulaire';
import { Onglets } from '../../components/navigation';
import { notifier } from '../../components/toast';
import { Badge, Bouton, Card, PageHeader, Tableau, Vide, type Ton } from '../../components/ui';
import { dateCourte } from '../../domain/format';
import { actionsCommunication, communication, VARIABLES, type Annonce, type Conversation, type Modele, type RendezVous } from '../../demo/communication';
import { scolarite } from '../../demo/scolarite';
import { useStore } from '../../demo/store';
import { useSession } from '../../session/SessionContext';
import type { Route } from '../registre';
import { Initiales } from '../scolarite/commun';
import { MODE_DEMO } from '../../api/client';
import { executer, reussir } from '../../api/http/executer';
import { communicationHttp, type Interlocuteur } from '../../api/http/synchro/communication';

// 138-140. Conversations
function Conversations() {
  const com = useStore(communication);
  const [actif, setActif] = useState(com.conversations[0]?.id ?? '');
  const [nouvelle, ouvrirNouvelle, fermerNouvelle] = useOuverture();
  const conv = com.conversations.find((c) => c.id === actif);
  return (
    <div className="messenger">
      <Card className="conv-list">
        <div className="section-head">
          <h3>Conversations</h3>
          <Bouton variante="fantome" icone={MessageSquarePlus} onClick={() => ouvrirNouvelle(true)}>
            Nouvelle
          </Bouton>
        </div>
        <ul className="list">
          {com.conversations.map((c) => (
            <li
              key={c.id}
              className={`conv-item ${c.id === actif ? 'selected' : ''}`}
              onClick={() => {
                setActif(c.id);
                actionsCommunication.lire(c.id);
              }}
            >
              <span className="cell-person">
                <Initiales nom={c.avec} />
                <span>
                  <strong className={c.nonLus ? '' : 'normal'}>{c.avec}</strong>
                  <div className="small muted clamp">{c.messages.at(-1)?.texte}</div>
                </span>
              </span>
              {c.nonLus > 0 && <span className="unread">{c.nonLus}</span>}
            </li>
          ))}
        </ul>
      </Card>
      <Card className="conv-thread">{conv ? <Fil conv={conv} /> : <Vide icone={MessageSquarePlus} titre="Aucune conversation" />}</Card>
      {nouvelle && (
        <NouvelleConversation
          fermer={fermerNouvelle}
          ouverte={(id) => {
            setActif(id);
            fermerNouvelle();
          }}
        />
      )}
    </div>
  );
}

function Fil({ conv }: { conv: Conversation }) {
  const [texte, setTexte] = useState('');
  const [piece, setPiece] = useState<string | null>(null);
  const bas = useRef<HTMLDivElement>(null);
  // Bloc obligatoire : scrollIntoView renvoie une promesse dans les Chromium récents, qu'un effet ne doit pas retourner.
  useEffect(() => {
    bas.current?.scrollIntoView({ block: 'end' });
  }, [conv.messages.length]);
  const envoyer = () => {
    if (!texte.trim() && !piece) return;
    if (!MODE_DEMO) {
      void reussir(() => communicationHttp.envoyer(conv.id, texte.trim())).then((ok) => {
        if (!ok) return;
        setTexte('');
        setPiece(null);
      });
      return;
    }
    actionsCommunication.envoyer(conv.id, texte.trim(), piece ?? undefined);
    setTexte('');
    setPiece(null);
  };
  return (
    <div className="thread">
      <div className="thread-head">
        <strong>{conv.avec}</strong>
        <span className="small muted">
          {conv.role} · {conv.sujet}
        </span>
      </div>
      <div className="thread-body">
        {conv.messages.map((m, i) => (
          <div key={i} className={`bubble ${m.de === 'moi' ? 'mine' : ''}`}>
            {m.texte}
            {m.piece && (
              <span className="bubble-file">
                <Paperclip size={13} /> {m.piece}
              </span>
            )}
            <span className="bubble-time">{m.heure}</span>
          </div>
        ))}
        <div ref={bas} />
      </div>
      <div className="composer">
        <label className="icon-btn" title="Joindre un fichier">
          <Paperclip size={16} />
          <input type="file" hidden onChange={(e) => setPiece(e.target.files?.[0]?.name ?? null)} />
        </label>
        {piece && <span className="chip">{piece}</span>}
        <input
          className="input"
          value={texte}
          placeholder="Écrire un message…"
          aria-label="Message"
          onChange={(e) => setTexte(e.target.value)}
          onKeyDown={(e) => e.key === 'Enter' && envoyer()}
        />
        <Bouton variante="primaire" icone={Send} onClick={envoyer}>
          Envoyer
        </Bouton>
      </div>
    </div>
  );
}

const ROLES_PERSONNEL: Record<string, string> = { directeur: 'Direction', censeur: 'Censeur', secretaire: 'Secrétariat', surveillant: 'Surveillance', enseignant: 'Enseignant' };

/** Mode http : parents retrouvés par le nom de l'enfant (Communication), personnel de l'école (Identité). */
function NouvelleConversationHttp({ fermer, ouverte }: { fermer: () => void; ouverte: (id: string) => void }) {
  const { role } = useSession();
  const famille = role === 'parent';
  const [type, setType] = useState<'parent' | 'personnel'>(famille ? 'personnel' : 'parent');
  const [q, setQ] = useState('');
  const [dest, setDest] = useState<{ id: string; nom: string; role: string } | null>(null);
  const [sujet, setSujet] = useState('');
  const [texte, setTexte] = useState('');
  const [personnel, setPersonnel] = useState<Interlocuteur[]>([]);
  const [parents, setParents] = useState<Array<{ id: string; nom: string; role: string }>>([]);
  useEffect(() => {
    void communicationHttp.interlocuteurs().then(setPersonnel, () => setPersonnel([]));
  }, []);
  useEffect(() => {
    if (type !== 'parent' || q.trim().length < 2) return setParents([]);
    const t = setTimeout(() => {
      void communicationHttp.rechercherParents(q.trim()).then(
        (l) => setParents(l.map((p) => ({ id: p.utilisateurId, nom: p.nom, role: `Parent de ${p.eleve}` }))),
        () => setParents([]),
      );
    }, 250);
    return () => clearTimeout(t);
  }, [q, type]);
  const suggestions =
    type === 'parent'
      ? parents
      : personnel
          .filter((p) => q.trim().length < 2 || p.nom.toLowerCase().includes(q.toLowerCase()) || (ROLES_PERSONNEL[p.role] ?? '').toLowerCase().includes(q.toLowerCase()))
          .slice(0, 8)
          .map((p) => ({ id: p.id, nom: p.nom, role: ROLES_PERSONNEL[p.role] ?? p.role }));
  return (
    <Dialogue
      titre="Nouvelle conversation"
      fermer={fermer}
      actions={
        <>
          <Bouton onClick={fermer}>Annuler</Bouton>
          <Bouton
            variante="primaire"
            desactive={!dest || !texte.trim()}
            onClick={() =>
              void executer(() => communicationHttp.nouvelleConversation(dest!.id, sujet.trim() || 'Sans objet', texte.trim()), 'Message envoyé.').then((id) => {
                if (typeof id === 'string') ouverte(id);
              })
            }
          >
            Envoyer
          </Bouton>
        </>
      }
    >
      {!famille && (
        <div className="radio-list radio-row">
          {(['parent', 'personnel'] as const).map((t) => (
            <label key={t} className={`radio-card ${type === t ? 'on' : ''}`}>
              <input
                type="radio"
                checked={type === t}
                onChange={() => {
                  setType(t);
                  setDest(null);
                }}
              />
              <strong>{t === 'parent' ? 'Parent d’un élève' : 'Personnel de l’école'}</strong>
            </label>
          ))}
        </div>
      )}
      <Champ libelle="Destinataire">
        {dest ? (
          <div className="readonly-field">
            {dest.nom} · {dest.role}{' '}
            <button className="link" onClick={() => setDest(null)}>
              changer
            </button>
          </div>
        ) : (
          <>
            <Texte valeur={q} onChange={setQ} placeholder={type === 'parent' ? 'Nom de l’élève' : 'Nom ou fonction'} />
            <div className="suggestions">
              {suggestions.map((s) => (
                <button key={s.id + s.role} onClick={() => setDest(s)}>
                  {s.nom} · {s.role}
                </button>
              ))}
            </div>
          </>
        )}
      </Champ>
      <Champ libelle="Objet">
        <Texte valeur={sujet} onChange={setSujet} />
      </Champ>
      <Champ libelle="Message">
        <Zone valeur={texte} onChange={setTexte} />
      </Champ>
    </Dialogue>
  );
}

function NouvelleConversation({ fermer, ouverte }: { fermer: () => void; ouverte: (id: string) => void }) {
  if (!MODE_DEMO) return <NouvelleConversationHttp fermer={fermer} ouverte={ouverte} />;
  return <NouvelleConversationDemo fermer={fermer} ouverte={ouverte} />;
}

function NouvelleConversationDemo({ fermer, ouverte }: { fermer: () => void; ouverte: (id: string) => void }) {
  const sco = scolarite.lire();
  const [type, setType] = useState<'parent' | 'personnel'>('parent');
  const [q, setQ] = useState('');
  const [dest, setDest] = useState<{ nom: string; role: string } | null>(null);
  const [sujet, setSujet] = useState('');
  const [texte, setTexte] = useState('');
  const suggestions =
    q.trim().length < 2
      ? []
      : type === 'parent'
        ? sco.eleves
            .filter((e) => `${e.nom} ${e.prenoms}`.toLowerCase().includes(q.toLowerCase()))
            .slice(0, 5)
            .map((e) => ({ nom: e.tuteurs[0]?.nom ?? `Parent de ${e.prenoms}`, role: `Parent de ${e.prenoms} ${e.nom} (${sco.classes.find((c) => c.id === e.classeId)?.nom})` }))
        : ['Direction', 'Secrétariat', 'Censeur', 'Comptable', 'Caisse'].filter((x) => x.toLowerCase().includes(q.toLowerCase())).map((x) => ({ nom: x, role: 'Personnel de l’école' }));
  return (
    <Dialogue
      titre="Nouvelle conversation"
      fermer={fermer}
      actions={
        <>
          <Bouton onClick={fermer}>Annuler</Bouton>
          <Bouton
            variante="primaire"
            desactive={!dest || !texte.trim()}
            onClick={() => {
              ouverte(actionsCommunication.nouvelle(dest!.nom, dest!.role, sujet || 'Sans objet', texte.trim()));
            }}
          >
            Envoyer
          </Bouton>
        </>
      }
    >
      <div className="radio-list radio-row">
        {(['parent', 'personnel'] as const).map((t) => (
          <label key={t} className={`radio-card ${type === t ? 'on' : ''}`}>
            <input type="radio" checked={type === t} onChange={() => setType(t)} />
            <strong>{t === 'parent' ? 'Parent d’un élève' : 'Personnel de l’école'}</strong>
          </label>
        ))}
      </div>
      <Champ libelle="Destinataire">
        {dest ? (
          <div className="readonly-field">
            {dest.nom} · {dest.role}{' '}
            <button className="link" onClick={() => setDest(null)}>
              changer
            </button>
          </div>
        ) : (
          <>
            <Texte valeur={q} onChange={setQ} placeholder={type === 'parent' ? 'Nom de l’élève' : 'Direction, secrétariat…'} />
            <div className="suggestions">
              {suggestions.map((s) => (
                <button key={s.role + s.nom} onClick={() => setDest(s)}>
                  {s.nom} · {s.role}
                </button>
              ))}
            </div>
          </>
        )}
      </Champ>
      <Champ libelle="Objet">
        <Texte valeur={sujet} onChange={setSujet} />
      </Champ>
      <Champ libelle="Message">
        <Zone valeur={texte} onChange={setTexte} />
      </Champ>
    </Dialogue>
  );
}

// 141-142. Annonces
function Annonces({ peutPublier }: { peutPublier: boolean }) {
  const com = useStore(communication);
  const [redaction, ouvrirRedaction, fermerRedaction] = useOuverture();
  return (
    <>
      {peutPublier && (
        <div className="toolbar mb">
          <Bouton variante="primaire" icone={Megaphone} onClick={() => ouvrirRedaction(true)}>
            Rédiger une annonce
          </Bouton>
        </div>
      )}
      <div className="stack">
        {com.annonces.map((a) => (
          <Card key={a.id} titre={a.titre} sousTitre={`${a.auteur} · ${dateCourte(a.date)}`} action={<Badge ton="info">{a.public === 'Une classe' ? `Classe ${a.classe}` : a.public}</Badge>}>
            <p className="m0">{a.texte}</p>
          </Card>
        ))}
      </div>
      {redaction && <RedigerAnnonce fermer={fermerRedaction} />}
    </>
  );
}

function RedigerAnnonce({ fermer }: { fermer: () => void }) {
  const { role } = useSession();
  const [a, setA] = useState<Omit<Annonce, 'id' | 'date' | 'auteur'>>({ titre: '', texte: '', public: 'Toute l’école' });
  return (
    <Dialogue
      titre="Rédiger une annonce"
      fermer={fermer}
      actions={
        <>
          <Bouton onClick={fermer}>Annuler</Bouton>
          <Bouton
            variante="primaire"
            desactive={!a.titre.trim() || !a.texte.trim() || (a.public === 'Une classe' && !a.classe)}
            onClick={() => {
              if (!MODE_DEMO) return void reussir(() => communicationHttp.publierAnnonce({ ...a, auteur: '' }), 'Annonce publiée.').then((ok) => ok && fermer());
              actionsCommunication.publierAnnonce({ ...a, auteur: role === 'fondateur' ? 'Le fondateur' : role === 'censeur' ? 'Le censeur' : 'La direction' });
              notifier('Annonce publiée.');
              fermer();
            }}
          >
            Publier
          </Bouton>
        </>
      }
    >
      <Formulaire>
        <Champ libelle="Titre" large>
          <Texte valeur={a.titre} onChange={(titre) => setA({ ...a, titre })} />
        </Champ>
        <Champ libelle="Public">
          <Choix valeur={a.public} onChange={(p) => setA({ ...a, public: p })} options={(['Toute l’école', 'Une classe', 'Le personnel'] as const).map((p) => ({ valeur: p, libelle: p }))} />
        </Champ>
        {a.public === 'Une classe' && (
          <Champ libelle="Classe">
            <Choix valeur={a.classe ?? ''} onChange={(classe) => setA({ ...a, classe })} vide="Choisir…" options={scolarite.lire().classes.map((c) => ({ valeur: c.nom, libelle: c.nom }))} />
          </Champ>
        )}
        <Champ libelle="Texte" large>
          <Zone valeur={a.texte} onChange={(texte) => setA({ ...a, texte })} lignes={5} />
        </Champ>
      </Formulaire>
    </Dialogue>
  );
}

const STATUT_RDV: Record<RendezVous['statut'], { ton: Ton; libelle: string }> = {
  demande: { ton: 'attention', libelle: 'Demandé' },
  accepte: { ton: 'bon', libelle: 'Accepté' },
  refuse: { ton: 'neutre', libelle: 'Refusé' },
};

// 143-145. Rendez-vous
function RendezVousVue() {
  const com = useStore(communication);
  const [reponse, ouvrirReponse, fermerReponse] = useOuverture<RendezVous>();
  const [demande, ouvrirDemande, fermerDemande] = useOuverture();
  return (
    <Card>
      <div className="toolbar mb">
        <Bouton icone={CalendarClock} onClick={() => ouvrirDemande(true)}>
          Demander un rendez-vous
        </Bouton>
      </div>
      <Tableau
        lignes={com.rendezVous}
        colonnes={[
          { cle: 'd', libelle: 'Demandeur', rendu: (r) => <strong>{r.demandeur}</strong> },
          { cle: 'o', libelle: 'Objet', rendu: (r) => r.objet },
          { cle: 'c', libelle: 'Créneau', rendu: (r) => r.choisi ?? r.creneaux.join(' ou ') },
          { cle: 's', libelle: 'Statut', rendu: (r) => <Badge ton={STATUT_RDV[r.statut].ton}>{STATUT_RDV[r.statut].libelle + (r.motifRefus ? ` — ${r.motifRefus}` : '')}</Badge> },
          {
            cle: 'a',
            libelle: '',
            align: 'droite',
            rendu: (r) =>
              r.statut === 'demande' && (
                <Bouton variante="fantome" onClick={() => ouvrirReponse(r)}>
                  Répondre
                </Bouton>
              ),
          },
        ]}
      />
      {reponse && <RepondreRdv r={reponse} fermer={fermerReponse} />}
      {demande && <DemanderRdv fermer={fermerDemande} />}
    </Card>
  );
}

function RepondreRdv({ r, fermer }: { r: RendezVous; fermer: () => void }) {
  const [accepte, setAccepte] = useState(true);
  const [creneau, setCreneau] = useState(r.creneaux[0]);
  const [motif, setMotif] = useState('');
  return (
    <Dialogue
      titre="Répondre au rendez-vous"
      fermer={fermer}
      actions={
        <>
          <Bouton onClick={fermer}>Annuler</Bouton>
          <Bouton
            variante={accepte ? 'primaire' : 'danger'}
            desactive={!accepte && motif.trim().length < 3}
            onClick={() => {
              if (!MODE_DEMO) return void reussir(() => communicationHttp.repondreRdv(r.id, accepte, accepte ? creneau : motif), accepte ? `Rendez-vous confirmé : ${creneau}.` : 'Rendez-vous refusé.').then((ok) => ok && fermer());
              actionsCommunication.repondreRdv(r.id, accepte, accepte ? creneau : motif);
              notifier(accepte ? `Rendez-vous confirmé : ${creneau}.` : 'Rendez-vous refusé.');
              fermer();
            }}
          >
            {accepte ? 'Accepter' : 'Refuser'}
          </Bouton>
        </>
      }
    >
      <p>
        <strong>{r.demandeur}</strong> — {r.objet}
      </p>
      <div className="radio-list radio-row">
        <label className={`radio-card ${accepte ? 'on' : ''}`}>
          <input type="radio" checked={accepte} onChange={() => setAccepte(true)} />
          <strong>Accepter</strong>
        </label>
        <label className={`radio-card ${!accepte ? 'on' : ''}`}>
          <input type="radio" checked={!accepte} onChange={() => setAccepte(false)} />
          <strong>Refuser</strong>
        </label>
      </div>
      {accepte ? (
        <Champ libelle="Créneau retenu">
          <Choix valeur={creneau} onChange={setCreneau} options={r.creneaux.map((c) => ({ valeur: c, libelle: c }))} />
        </Champ>
      ) : (
        <Champ libelle="Motif du refus (obligatoire)">
          <Zone valeur={motif} onChange={setMotif} />
        </Champ>
      )}
    </Dialogue>
  );
}

const LIBELLES_ROLE: Record<string, string> = { directeur: 'Direction', censeur: 'Censeur', secretaire: 'Secrétariat', surveillant: 'Surveillance', enseignant: 'Enseignant' };

function DemanderRdv({ fermer }: { fermer: () => void }) {
  const [avec, setAvec] = useState('');
  const [objet, setObjet] = useState('');
  const [creneaux, setCreneaux] = useState(['2026-12-14T16:00', '2026-12-15T17:00']);
  // Mode http : interlocuteurs lus sur le serveur, un seul créneau, enfant concerné.
  const [personnel, setPersonnel] = useState<Interlocuteur[]>([]);
  const enfants = useStore(scolarite).eleves;
  const [eleve, setEleve] = useState('');
  useEffect(() => {
    if (!MODE_DEMO) void communicationHttp.interlocuteurs().then(setPersonnel, () => setPersonnel([]));
  }, []);
  if (!MODE_DEMO)
    return (
      <Dialogue
        titre="Demander un rendez-vous"
        fermer={fermer}
        actions={
          <>
            <Bouton onClick={fermer}>Annuler</Bouton>
            <Bouton
              variante="primaire"
              desactive={!avec || !objet.trim() || !creneaux[0]}
              onClick={() => void reussir(() => communicationHttp.demanderRdv(avec, objet.trim(), creneaux[0], eleve || undefined), 'Demande de rendez-vous envoyée.').then((ok) => ok && fermer())}
            >
              Envoyer
            </Bouton>
          </>
        }
      >
        <Champ libelle="Interlocuteur">
          <Choix valeur={avec} onChange={setAvec} options={[{ valeur: '', libelle: personnel.length ? 'Choisir…' : 'Chargement…' }, ...personnel.map((p) => ({ valeur: p.id, libelle: `${p.nom} — ${LIBELLES_ROLE[p.role] ?? p.role}` }))]} />
        </Champ>
        {enfants.length > 0 && (
          <Champ libelle="Enfant concerné">
            <Choix valeur={eleve} onChange={setEleve} options={[{ valeur: '', libelle: 'Aucun en particulier' }, ...enfants.map((e) => ({ valeur: e.id, libelle: `${e.prenoms} ${e.nom}` }))]} />
          </Champ>
        )}
        <Champ libelle="Motif">
          <Texte valeur={objet} onChange={setObjet} />
        </Champ>
        <Champ libelle="Créneau souhaité">
          <input className="input" type="datetime-local" value={creneaux[0]} onChange={(e) => setCreneaux([e.target.value])} />
        </Champ>
      </Dialogue>
    );
  return (
    <Dialogue
      titre="Demander un rendez-vous"
      fermer={fermer}
      actions={
        <>
          <Bouton onClick={fermer}>Annuler</Bouton>
          <Bouton
            variante="primaire"
            desactive={!avec.trim() || !objet.trim()}
            onClick={() => {
              actionsCommunication.demanderRdv({ demandeur: `Moi → ${avec}`, objet, creneaux: creneaux.filter(Boolean).map((c) => `${dateCourte(c)} · ${c.slice(11)}`) });
              notifier('Demande de rendez-vous envoyée.');
              fermer();
            }}
          >
            Envoyer
          </Bouton>
        </>
      }
    >
      <Champ libelle="Interlocuteur">
        <Texte valeur={avec} onChange={setAvec} placeholder="Parent, enseignant, direction…" />
      </Champ>
      <Champ libelle="Motif">
        <Texte valeur={objet} onChange={setObjet} />
      </Champ>
      {creneaux.map((c, i) => (
        <Champ key={i} libelle={`Créneau proposé ${i + 1}`}>
          <input className="input" type="datetime-local" value={c} onChange={(e) => setCreneaux(creneaux.map((x, j) => (j === i ? e.target.value : x)))} />
        </Champ>
      ))}
    </Dialogue>
  );
}

// 146. Envoyer une notification
function EnvoyerNotification() {
  const com = useStore(communication);
  const [dest, setDest] = useState('Tous les parents');
  const [modeleId, setModeleId] = useState(com.modeles[0]?.id ?? '');
  const [canaux, setCanaux] = useState({ push: true, sms: true, email: false });
  const modele = com.modeles.find((m) => m.id === modeleId) ?? com.modeles[0];
  const apercu = (modele?.texte ?? '').replace('{école}', 'CS Les Lauriers').replace('{élève}', 'Ulrich Tossou').replace('{classe}', '3e A').replace('{montant}', '45 000 FCFA').replace('{date}', '10/12/2026');
  const nb = dest === 'Tous les parents' ? 612 : dest === 'Parents d’une classe' ? 46 : dest === 'Parents en retard de paiement' ? 87 : 31;
  return (
    <div className="grid grid-main">
      <Card titre="Envoyer une notification">
        <Formulaire>
          <Champ libelle="Destinataires">
            <Choix valeur={dest} onChange={setDest} options={['Tous les parents', 'Parents d’une classe', 'Parents en retard de paiement', 'Tout le personnel'].map((d) => ({ valeur: d, libelle: d }))} />
          </Champ>
          <Champ libelle="Modèle">
            <Choix valeur={modeleId} onChange={setModeleId} options={com.modeles.map((m) => ({ valeur: m.id, libelle: `${m.evenement} (${m.langue})` }))} />
          </Champ>
        </Formulaire>
        <h3 className="small-title mt">Canaux</h3>
        <div className="toolbar">
          <Case coche={canaux.push} onChange={(push) => setCanaux({ ...canaux, push })}>
            Notification dans l’application
          </Case>
          <Case coche={canaux.sms} onChange={(sms) => setCanaux({ ...canaux, sms })}>
            SMS
          </Case>
          <Case coche={canaux.email} onChange={(email) => setCanaux({ ...canaux, email })}>
            E-mail
          </Case>
        </div>
        {!MODE_DEMO && (
          <p className="callout callout-info mt">
            L’envoi groupé n’est pas encore proposé par le serveur. Les notifications partent automatiquement à chaque événement (paiement, absence, notes…) avec les modèles de l’onglet « Modèles de messages ».
          </p>
        )}
        <div className="wizard-actions">
          <Bouton variante="primaire" icone={Send} desactive={!MODE_DEMO || !modele || (!canaux.push && !canaux.sms && !canaux.email)} onClick={() => notifier(`Notification envoyée à ${nb} destinataires${canaux.sms ? ` (${nb} SMS décomptés du quota)` : ''}.`)}>
            Envoyer à {nb} destinataires
          </Bouton>
        </div>
      </Card>
      <Card titre="Aperçu SMS">
        <div className="sms-preview">
          <Smartphone size={18} aria-hidden />
          <p>{apercu}</p>
        </div>
        <p className="small muted">
          {apercu.length} caractères · {Math.ceil(apercu.length / 160)} SMS par destinataire
        </p>
      </Card>
    </div>
  );
}

// 147-148. Modèles de messages
function Modeles() {
  const com = useStore(communication);
  const [edition, ouvrirEdition, fermerEdition] = useOuverture<Modele>();
  return (
    <Card>
      <Tableau
        lignes={com.modeles}
        colonnes={[
          { cle: 'e', libelle: 'Événement', rendu: (m) => <strong>{m.evenement}</strong> },
          { cle: 'l', libelle: 'Langue', rendu: (m) => m.langue },
          { cle: 't', libelle: 'Texte', rendu: (m) => <span className="clamp">{m.texte}</span> },
          {
            cle: 'a',
            libelle: '',
            align: 'droite',
            rendu: (m) => (
              <Bouton variante="fantome" icone={Pencil} onClick={() => ouvrirEdition(m)}>
                Modifier
              </Bouton>
            ),
          },
        ]}
      />
      {edition && <EditerModele m={edition} fermer={fermerEdition} />}
    </Card>
  );
}

function EditerModele({ m, fermer }: { m: Modele; fermer: () => void }) {
  const [texte, setTexte] = useState(m.texte);
  const ref = useRef<HTMLTextAreaElement>(null);
  const inserer = (v: string) => {
    const el = ref.current;
    const pos = el?.selectionStart ?? texte.length;
    setTexte(texte.slice(0, pos) + v + texte.slice(pos));
  };
  const longueur = texte.replace(/\{[^}]+\}/g, 'XXXXXXXXXXXX').length;
  return (
    <Dialogue
      titre={`Modèle « ${m.evenement} » (${m.langue})`}
      fermer={fermer}
      large
      actions={
        <>
          <Bouton onClick={fermer}>Annuler</Bouton>
          <Bouton
            variante="primaire"
            onClick={() => {
              if (!MODE_DEMO) return void reussir(() => communicationHttp.enregistrerModele({ ...m, texte }), 'Modèle enregistré.').then((ok) => ok && fermer());
              actionsCommunication.enregistrerModele({ ...m, texte });
              notifier('Modèle enregistré.');
              fermer();
            }}
          >
            Enregistrer
          </Bouton>
        </>
      }
    >
      <div className="toolbar">
        <span className="small muted">Insérer :</span>
        {VARIABLES.map((v) => (
          <button key={v} className="chip" onClick={() => inserer(v)}>
            {v}
          </button>
        ))}
      </div>
      <textarea ref={ref} className="input" rows={5} value={texte} onChange={(e) => setTexte(e.target.value)} />
      <p className={`small ${longueur > 160 ? 'text-critical' : 'muted'}`}>
        Environ {longueur} caractères une fois les variables remplacées · {Math.ceil(longueur / 160)} SMS
      </p>
    </Dialogue>
  );
}

export function MessagesPage() {
  const { role } = useSession();
  const com = useStore(communication);
  const direction = role === 'fondateur' || role === 'directeur';
  const publie = direction || role === 'censeur';
  const [onglet, setOnglet] = useState<'conv' | 'annonces' | 'rdv' | 'notif' | 'modeles'>('conv');
  return (
    <>
      <PageHeader titre="Messages" />
      <Onglets
        actif={onglet}
        onChange={setOnglet}
        onglets={[
          { valeur: 'conv', libelle: 'Conversations', compteur: com.conversations.reduce((s, c) => s + c.nonLus, 0) || undefined },
          { valeur: 'annonces', libelle: 'Annonces' },
          ...(role !== 'caissier' && role !== 'comptable' && role !== 'admin-plateforme' ? [{ valeur: 'rdv' as const, libelle: 'Rendez-vous', compteur: com.rendezVous.filter((r) => r.statut === 'demande').length }] : []),
          ...(direction
            ? [
                { valeur: 'notif' as const, libelle: 'Envoyer une notification' },
                { valeur: 'modeles' as const, libelle: 'Modèles de messages' },
              ]
            : []),
        ]}
      />
      {onglet === 'conv' && <Conversations />}
      {onglet === 'annonces' && <Annonces peutPublier={publie} />}
      {onglet === 'rdv' && <RendezVousVue />}
      {onglet === 'notif' && <EnvoyerNotification />}
      {onglet === 'modeles' && <Modeles />}
    </>
  );
}

export function AnnoncesPage() {
  return (
    <>
      <PageHeader titre="Annonces" />
      <Annonces peutPublier />
    </>
  );
}

export const ROUTES_COMMUNICATION: Route[] = [
  { chemin: 'messages', element: <MessagesPage /> },
  { chemin: 'annonces', element: <AnnoncesPage /> },
  { chemin: 'journal-notifications', element: <JournalNotificationsPage /> },
];
