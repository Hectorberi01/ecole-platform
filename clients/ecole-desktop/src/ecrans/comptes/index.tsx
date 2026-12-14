import { useMemo, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { Copy, KeyRound, MessageSquareText, ShieldCheck, ShieldOff, UserPlus, Users } from 'lucide-react';
import { MODE_DEMO } from '../../api/client';
import { reussir } from '../../api/http/executer';
import { comptesHttp } from '../../api/http/synchro/comptes';
import { Confirmation, Dialogue, PanneauLateral, useOuverture } from '../../components/dialogue';
import { Champ, Choix, Formulaire, Texte } from '../../components/formulaire';
import { TableauDonnees } from '../../components/tableau';
import { notifier } from '../../components/toast';
import { Badge, Bouton, Card, Infos, PageHeader, type Ton } from '../../components/ui';
import { dateCourte } from '../../domain/format';
import { ORDRE_ROLES, ROLES, type Role } from '../../domain/roles';
import { actionsComptes, compteParTelephone, comptesStore, creerCompte, PLATEFORME_ID, rolesDans, type Compte } from '../../demo/comptes';
import { plateforme } from '../../demo/plateforme';
import { classeDe, nomComplet, scolarite } from '../../demo/scolarite';
import { useStore } from '../../demo/store';
import { useSession } from '../../session/SessionContext';
import type { Route } from '../registre';
import { EnteteParametres } from '../scolarite/parametres';

export const STATUT_COMPTE: Record<Compte['statut'], { ton: Ton; libelle: string }> = {
  actif: { ton: 'bon', libelle: 'Actif' },
  invite: { ton: 'info', libelle: 'Invité — jamais connecté' },
  bloque: { ton: 'critique', libelle: 'Bloqué' },
  desactive: { ton: 'neutre', libelle: 'Désactivé' },
};

const ROLES_ECOLE: Role[] = ORDRE_ROLES.filter((r) => r !== 'admin-plateforme');

/** Rôles qu'un responsable d'école peut donner : le fondateur et le directeur ne sont attribués que par le fondateur. */
export function rolesAttribuables(createur: Role | null, ecoleId: string): Role[] {
  if (ecoleId === PLATEFORME_ID) return ['admin-plateforme'];
  if (createur === 'admin-plateforme' || createur === 'fondateur') return ROLES_ECOLE;
  if (createur === 'directeur') return ROLES_ECOLE.filter((r) => r !== 'fondateur' && r !== 'directeur');
  return [];
}

function useNomEcole() {
  const { ecoles } = useStore(plateforme);
  return (id: string) => (id === PLATEFORME_ID ? 'Plateforme' : (ecoles.find((e) => e.id === id)?.nom ?? id));
}

/** Choix d'élèves (parent : ses enfants, élève : sa fiche). */
function ChoixEleves({ choisis, setChoisis, max }: { choisis: string[]; setChoisis: (v: string[]) => void; max?: number }) {
  const sco = useStore(scolarite);
  const [q, setQ] = useState('');
  const res = q.trim().length >= 2 ? sco.eleves.filter((e) => `${e.nom} ${e.prenoms} ${e.matricule}`.toLowerCase().includes(q.toLowerCase()) && !choisis.includes(e.id)).slice(0, 6) : [];
  const plein = max !== undefined && choisis.length >= max;
  return (
    <>
      {!plein && (
        <>
          <Texte valeur={q} onChange={setQ} placeholder="Nom ou matricule de l’élève" />
          <div className="suggestions">
            {res.map((e) => (
              <button
                key={e.id}
                type="button"
                onClick={() => {
                  setChoisis([...choisis, e.id]);
                  setQ('');
                }}
              >
                {nomComplet(e)} · {classeDe(sco, e.classeId)?.nom ?? 'sans classe'} · {e.matricule}
              </button>
            ))}
          </div>
        </>
      )}
      <div className="cell-badges">
        {choisis.map((id) => {
          const e = sco.eleves.find((x) => x.id === id);
          return (
            <button key={id} type="button" className="chip" onClick={() => setChoisis(choisis.filter((x) => x !== id))}>
              {e ? nomComplet(e) : id} ✕
            </button>
          );
        })}
      </div>
    </>
  );
}

interface Resultat {
  nom: string;
  identifiant: string;
  existant: boolean;
  motDePasse?: string;
  sms: boolean;
}

/** Création d'un compte : par la plateforme (toute école) ou par le responsable de l'école courante. */
export function CreerComptePage({ mode }: { mode: 'plateforme' | 'ecole' }) {
  const naviguer = useNavigate();
  const { role, ecole, compte: auteur } = useSession();
  const { ecoles } = useStore(plateforme);
  const retour = mode === 'plateforme' ? '/comptes' : '/parametres/utilisateurs';
  const [f, setF] = useState({ nom: '', telephone: '+229 01 ', email: '', ecoleId: mode === 'ecole' ? (ecole?.id ?? '') : '', roles: [] as Role[], eleves: [] as string[], envoi: 'sms' as 'sms' | 'provisoire' });
  const [resultat, setResultat] = useState<Resultat | null>(null);
  // Mode http : comptes du personnel seulement (parents et élèves : à l'inscription, depuis la fiche élève).
  const autorises = f.ecoleId ? rolesAttribuables(role, f.ecoleId).filter((r) => MODE_DEMO || (r !== 'parent' && r !== 'eleve')) : [];
  const envoi = MODE_DEMO ? f.envoi : 'provisoire';
  const existant = compteParTelephone(f.telephone);
  const parent = f.roles.includes('parent');
  const eleve = f.roles.includes('eleve');
  const telOk = f.telephone.replace(/\D/g, '').length >= 11;
  const emailOk = !f.email || /^[^@\s]+@[^@\s]+\.[^@\s]+$/.test(f.email);
  const erreurs = [
    !existant && f.nom.trim().length < 3 && 'Nom complet obligatoire.',
    !telOk && 'Téléphone incomplet (+229 et 10 chiffres).',
    !emailOk && 'E-mail invalide.',
    !f.ecoleId && 'Choisissez l’école.',
    f.roles.length === 0 && 'Choisissez au moins un rôle.',
    parent && f.eleves.length === 0 && 'Un parent doit être rattaché à au moins un enfant.',
    eleve && f.eleves.length !== 1 && 'Un compte élève est rattaché à une seule fiche élève.',
    parent && eleve && 'Un même compte ne peut pas être parent et élève.',
    envoi === 'provisoire' && !f.email && !existant && 'Le mot de passe provisoire demande une adresse e-mail (identifiant de connexion).',
  ].filter(Boolean) as string[];

  const basculerRole = (r: Role) => setF({ ...f, roles: f.roles.includes(r) ? f.roles.filter((x) => x !== r) : [...f.roles, r] });

  const creer = () => {
    if (!MODE_DEMO) {
      void reussir(async () => {
        const motDePasse = await comptesHttp.creer(f.ecoleId, { nom: f.nom, email: f.email, telephone: f.telephone, roles: f.roles }, existant);
        setResultat({ nom: existant?.nom ?? f.nom.trim(), identifiant: existant?.email ?? f.email.trim(), existant: !!existant, motDePasse, sms: false });
      });
      return;
    }
    const poste = f.roles.map((r) => ROLES[r].libelle).join(', ');
    const res = creerCompte({ nom: f.nom, telephone: f.telephone, email: f.email, poste, ecoleId: f.ecoleId, roles: f.roles, eleves: parent || eleve ? f.eleves : undefined, envoi: f.envoi, creePar: auteur?.nom ?? 'Plateforme' });
    setResultat({ nom: res.compte.nom, identifiant: res.compte.email ?? res.compte.telephone, existant: res.existant, motDePasse: res.motDePasse, sms: f.envoi === 'sms' || res.existant });
  };

  return (
    <>
      <PageHeader titre="Créer un compte" sousTitre={mode === 'ecole' ? ecole?.nom : 'Plateforme École — toutes les écoles clientes'} retour={retour} />
      <div className="grid grid-main">
        <Card titre="Identité">
          <Formulaire>
            <Champ libelle="Téléphone" aide="Identifiant de connexion par code SMS">
              <Texte type="tel" valeur={f.telephone} onChange={(telephone) => setF({ ...f, telephone })} />
            </Champ>
            <Champ libelle="E-mail (facultatif)" erreur={!emailOk ? 'E-mail invalide.' : undefined}>
              <Texte type="email" valeur={f.email} onChange={(email) => setF({ ...f, email })} placeholder="prenom.nom@ecole.bj" />
            </Champ>
            <Champ libelle="Nom complet" large>
              <Texte valeur={existant ? existant.nom : f.nom} onChange={(nom) => setF({ ...f, nom })} placeholder="Afiavi Dossou" />
            </Champ>
          </Formulaire>
          {existant && (
            <p className="callout callout-info mt">
              Ce numéro a déjà un compte : <strong>{existant.nom}</strong>. Les rôles choisis seront ajoutés à ce compte, sans en créer un second.
            </p>
          )}
        </Card>
        <Card titre="Accès">
          <div className="radio-list">
            {MODE_DEMO && (
            <label className={`radio-card ${f.envoi === 'sms' ? 'on' : ''}`}>
              <input type="radio" checked={f.envoi === 'sms'} onChange={() => setF({ ...f, envoi: 'sms' })} />
              <strong>Invitation par SMS</strong>
              <span className="small muted">La personne se connecte avec son numéro et un code reçu par SMS.</span>
            </label>
            )}
            <label className={`radio-card ${envoi === 'provisoire' ? 'on' : ''}`}>
              <input type="radio" checked={envoi === 'provisoire'} onChange={() => setF({ ...f, envoi: 'provisoire' })} />
              <strong>Mot de passe provisoire</strong>
              <span className="small muted">Affiché une seule fois, à changer à la première connexion par e-mail.</span>
            </label>
          </div>
        </Card>
      </div>
      <Card titre="École et rôles" className="mt">
        {mode === 'plateforme' && (
          <Formulaire>
            <Champ libelle="École">
              <Choix
                valeur={f.ecoleId}
                onChange={(ecoleId) => setF({ ...f, ecoleId, roles: [], eleves: [] })}
                vide="Choisir…"
                options={[{ valeur: PLATEFORME_ID, libelle: 'Plateforme (administrateur)' }, ...ecoles.filter((e) => e.statut !== 'resiliee').map((e) => ({ valeur: e.id, libelle: `${e.nom} — ${e.ville}` }))]}
              />
            </Champ>
          </Formulaire>
        )}
        {f.ecoleId ? (
          <div className="role-grid mt">
            {autorises.map((r) => (
              <label key={r} className={`radio-card ${f.roles.includes(r) ? 'on' : ''}`}>
                <input type="checkbox" checked={f.roles.includes(r)} onChange={() => basculerRole(r)} />
                <strong>{ROLES[r].libelle}</strong>
                <span className="small muted">{ROLES[r].menu.slice(1, 4).map((m) => m.label).join(', ') || 'Tableau de bord'}</span>
              </label>
            ))}
          </div>
        ) : (
          <p className="muted mt">Choisissez d’abord l’école.</p>
        )}
        {mode === 'ecole' && role === 'directeur' && <p className="small muted mt">Seul le fondateur peut créer un compte Fondateur ou Directeur.</p>}
        {!MODE_DEMO && <p className="small muted mt">Les comptes Parent et Élève se créent à l’inscription, depuis la fiche de l’élève.</p>}
        {(parent || eleve) && (
          <div className="mt">
            <Champ libelle={parent ? 'Enfants rattachés' : 'Fiche élève'} aide={parent ? 'Le parent verra les notes, absences et paiements de ces enfants.' : 'L’élève verra ses notes, devoirs et son emploi du temps.'}>
              <ChoixEleves choisis={f.eleves} setChoisis={(eleves) => setF({ ...f, eleves })} max={eleve ? 1 : undefined} />
            </Champ>
          </div>
        )}
      </Card>
      <div className="wizard-actions">
        {erreurs.length > 0 && <span className="small muted">{erreurs[0]}</span>}
        <Bouton onClick={() => naviguer(retour)}>Annuler</Bouton>
        <Bouton variante="primaire" icone={UserPlus} desactive={erreurs.length > 0} onClick={creer}>
          {existant ? 'Ajouter les rôles' : 'Créer le compte'}
        </Bouton>
      </div>
      {resultat && (
        <Dialogue
          titre={resultat.existant ? 'Rôles ajoutés' : 'Compte créé'}
          fermer={() => naviguer(retour)}
          actions={
            <Bouton variante="primaire" onClick={() => naviguer(retour)}>
              Terminer
            </Bouton>
          }
        >
          <Infos
            lignes={[
              ['Utilisateur', resultat.nom],
              ['Identifiant', resultat.identifiant],
            ]}
          />
          {resultat.motDePasse ? (
            <div className="secret">
              <span className="small muted">Mot de passe provisoire (affiché une seule fois)</span>
              <div className="secret-value">
                <code>{resultat.motDePasse}</code>
                <button
                  className="icon-btn"
                  aria-label="Copier le mot de passe"
                  onClick={() => {
                    void navigator.clipboard?.writeText(resultat.motDePasse!);
                    notifier('Mot de passe copié.', 'info');
                  }}
                >
                  <Copy size={16} />
                </button>
              </div>
            </div>
          ) : (
            <p className="callout callout-info">
              <MessageSquareText size={14} aria-hidden /> {resultat.existant ? 'La personne est prévenue par SMS de ses nouveaux accès.' : 'Invitation envoyée par SMS : la personne se connecte avec son numéro et le code reçu.'}
            </p>
          )}
        </Dialogue>
      )}
    </>
  );
}

/** Détail d'un compte : rôles par école et actions de sécurité. */
function DetailCompte({ c, ecoleId, fermer }: { c: Compte; ecoleId?: string; fermer: () => void }) {
  const { role, compte: moi } = useSession();
  const nomEcole = useNomEcole();
  const [attribuer, ouvrirAttribuer, fermerAttribuer] = useOuverture<string>();
  const [retrait, ouvrirRetrait, fermerRetrait] = useOuverture<{ ecoleId: string; role: Role }>();
  const [mdp, setMdp] = useState<string | null>(null);
  const [desactivation, ouvrirDesactivation, fermerDesactivation] = useOuverture();
  const rattachements = ecoleId ? c.rattachements.filter((r) => r.ecoleId === ecoleId) : c.rattachements;
  const moiMeme = moi?.id === c.id;
  const sco = scolarite.lire();
  return (
    <PanneauLateral
      titre={c.nom}
      fermer={fermer}
      actions={
        <>
          {c.statut === 'bloque' && (
            <Bouton
              variante="primaire"
              icone={ShieldCheck}
              onClick={() => {
                if (!MODE_DEMO && ecoleId) return void reussir(() => comptesHttp.debloquer(ecoleId, c.id), `${c.nom} est débloqué.`);
                actionsComptes.debloquer(c.id);
                notifier(`${c.nom} est débloqué.`);
              }}
            >
              Débloquer
            </Bouton>
          )}
          {c.email && (MODE_DEMO || (ecoleId && !moiMeme)) && (
            <Bouton
              icone={KeyRound}
              onClick={() => {
                if (!MODE_DEMO && ecoleId) return void reussir(async () => setMdp(await comptesHttp.reinitialiser(ecoleId, c.id)), 'Mot de passe réinitialisé, sessions fermées.');
                setMdp(actionsComptes.reinitialiserMotDePasse(c.id));
              }}
            >
              Réinitialiser le mot de passe
            </Bouton>
          )}
          {(MODE_DEMO || ecoleId) &&
            !moiMeme &&
            (c.statut === 'desactive' ? (
              <Bouton
                onClick={() => {
                  if (!MODE_DEMO && ecoleId) return void reussir(() => comptesHttp.reactiver(ecoleId, c.id), 'Compte réactivé.');
                  actionsComptes.reactiver(c.id);
                  notifier('Compte réactivé.');
                }}
              >
                Réactiver
              </Bouton>
            ) : (
              <Bouton variante="danger" icone={ShieldOff} onClick={() => ouvrirDesactivation(true)}>
                Désactiver
              </Bouton>
            ))}
        </>
      }
    >
      <Infos
        lignes={[
          ['Téléphone', c.telephone],
          ['E-mail', c.email ?? '—'],
          ['Statut', <Badge ton={STATUT_COMPTE[c.statut].ton}>{STATUT_COMPTE[c.statut].libelle}</Badge>],
          ...(c.creeLe ? [['Créé', `${dateCourte(c.creeLe)} par ${c.creePar}`] as [string, string]] : []),
        ]}
      />
      {c.statut === 'bloque' && <p className="callout callout-critique">Compte bloqué après 3 codes erronés. Le débloquer permet une nouvelle connexion.</p>}
      {mdp && (
        <div className="secret">
          <span className="small muted">Nouveau mot de passe provisoire (affiché une seule fois)</span>
          <div className="secret-value">
            <code>{mdp}</code>
          </div>
        </div>
      )}
      {rattachements.map((r) => (
        <div key={r.ecoleId}>
          <div className="section-head">
            <h3>{ecoleId ? 'Rôles' : nomEcole(r.ecoleId)}</h3>
            {rolesAttribuables(role, r.ecoleId).some((x) => !r.roles.includes(x)) && (
              <Bouton variante="fantome" onClick={() => ouvrirAttribuer(r.ecoleId)}>
                Attribuer un rôle
              </Bouton>
            )}
          </div>
          <ul className="list">
            {r.roles.map((x) => (
              <li key={x}>
                <span>{ROLES[x].libelle}</span>
                {rolesAttribuables(role, r.ecoleId).includes(x) && !(moiMeme && x === role) && (
                  <Bouton variante="fantome" onClick={() => ouvrirRetrait({ ecoleId: r.ecoleId, role: x })}>
                    Retirer
                  </Bouton>
                )}
              </li>
            ))}
          </ul>
          {r.eleves && r.eleves.length > 0 && (
            <p className="small muted">
              {r.roles.includes('eleve') ? 'Fiche' : 'Enfants'} : {r.eleves.map((id) => { const e = sco.eleves.find((x) => x.id === id); return e ? nomComplet(e) : id; }).join(', ')}
            </p>
          )}
        </div>
      ))}
      {attribuer && <AttribuerRole c={c} ecoleId={attribuer} fermer={fermerAttribuer} />}
      {retrait && (
        <Confirmation
          titre="Retirer le rôle"
          message={`${c.nom} perdra l’accès aux écrans « ${ROLES[retrait.role].libelle} » dans ${nomEcole(retrait.ecoleId)}.`}
          libelleAction="Retirer"
          danger
          fermer={fermerRetrait}
          confirmer={() => {
            if (!MODE_DEMO) return void reussir(() => comptesHttp.retirerRole(retrait.ecoleId, c.id, retrait.role), 'Rôle retiré.');
            actionsComptes.retirerRole(c.id, retrait.ecoleId, retrait.role);
            notifier('Rôle retiré.');
          }}
        />
      )}
      {desactivation && (
        <Confirmation
          titre={`Désactiver le compte de ${c.nom}`}
          message="La personne ne pourra plus se connecter. Ses données et son historique sont conservés."
          libelleAction="Désactiver"
          danger
          fermer={fermerDesactivation}
          confirmer={() => {
            if (!MODE_DEMO && ecoleId) return void reussir(() => comptesHttp.desactiver(ecoleId, c.id), 'Compte désactivé, sessions fermées.');
            actionsComptes.desactiver(c.id);
            notifier('Compte désactivé.');
          }}
        />
      )}
    </PanneauLateral>
  );
}

function AttribuerRole({ c, ecoleId, fermer }: { c: Compte; ecoleId: string; fermer: () => void }) {
  const { role } = useSession();
  const disponibles = rolesAttribuables(role, ecoleId).filter((r) => !rolesDans(c, ecoleId).includes(r) && r !== 'parent' && r !== 'eleve');
  const [choix, setChoix] = useState<Role | ''>(disponibles[0] ?? '');
  return (
    <Dialogue
      titre="Attribuer un rôle"
      fermer={fermer}
      actions={
        <>
          <Bouton onClick={fermer}>Annuler</Bouton>
          <Bouton
            variante="primaire"
            desactive={!choix}
            onClick={() => {
              if (!MODE_DEMO)
                return void reussir(() => comptesHttp.attribuerRole(ecoleId, c.id, choix as Role), `Rôle ${ROLES[choix as Role].libelle} attribué à ${c.nom}.`).then((ok) => ok && fermer());
              actionsComptes.attribuerRole(c.id, ecoleId, choix as Role);
              notifier(`Rôle ${ROLES[choix as Role].libelle} attribué à ${c.nom}.`);
              fermer();
            }}
          >
            Attribuer
          </Bouton>
        </>
      }
    >
      <div className="radio-list">
        {disponibles.map((r) => (
          <label key={r} className={`radio-card ${choix === r ? 'on' : ''}`}>
            <input type="radio" name="role" checked={choix === r} onChange={() => setChoix(r)} />
            <strong>{ROLES[r].libelle}</strong>
          </label>
        ))}
      </div>
      <p className="small muted">Les rôles Parent et Élève se donnent à la création du compte, avec les fiches élèves concernées.</p>
    </Dialogue>
  );
}

// Comptes de toutes les écoles (administrateur de la plateforme)
export function ComptesPlateformePage() {
  const { comptes } = useStore(comptesStore);
  const { ecoles } = useStore(plateforme);
  const nomEcole = useNomEcole();
  const naviguer = useNavigate();
  const [detail, ouvrirDetail, fermerDetail] = useOuverture<string>();
  const c = comptes.find((x) => x.id === detail);
  return (
    <>
      <PageHeader
        titre="Comptes"
        sousTitre={`${comptes.length} comptes · toutes les écoles`}
        actions={
          <Bouton variante="primaire" icone={UserPlus} onClick={() => naviguer('/comptes/nouveau')}>
            Créer un compte
          </Bouton>
        }
      />
      <Card>
        <TableauDonnees
          lignes={comptes}
          cle={(x) => x.id}
          recherche={(x) => `${x.nom} ${x.telephone} ${x.email ?? ''}`}
          placeholder="Nom, téléphone ou e-mail"
          filtres={[
            { libelle: 'École', options: [{ valeur: PLATEFORME_ID, libelle: 'Plateforme' }, ...ecoles.map((e) => ({ valeur: e.id, libelle: e.nom }))], garde: (x, v) => x.rattachements.some((r) => r.ecoleId === v) },
            { libelle: 'Rôle', options: ORDRE_ROLES.map((r) => ({ valeur: r, libelle: ROLES[r].libelle })), garde: (x, v) => x.rattachements.some((r) => r.roles.includes(v as Role)) },
            { libelle: 'Statut', options: Object.entries(STATUT_COMPTE).map(([v, s]) => ({ valeur: v, libelle: s.libelle })), garde: (x, v) => x.statut === v },
          ]}
          parPage={12}
          onLigne={(x) => ouvrirDetail(x.id)}
          colonnes={[
            { cle: 'n', libelle: 'Nom', rendu: (x) => <strong>{x.nom}</strong> },
            { cle: 'i', libelle: 'Identifiants', rendu: (x) => <span className="small">{x.telephone}{x.email && <><br />{x.email}</>}</span> },
            {
              cle: 'r',
              libelle: 'Écoles et rôles',
              rendu: (x) => (
                <span className="small">
                  {x.rattachements.slice(0, 2).map((r) => (
                    <div key={r.ecoleId}>
                      {nomEcole(r.ecoleId)} : {r.roles.length > 3 ? `${r.roles.length} rôles` : r.roles.map((y) => ROLES[y].libelle).join(', ')}
                    </div>
                  ))}
                  {x.rattachements.length > 2 && <div className="muted">+ {x.rattachements.length - 2} autre(s)</div>}
                </span>
              ),
            },
            { cle: 's', libelle: 'Statut', rendu: (x) => <Badge ton={STATUT_COMPTE[x.statut].ton}>{STATUT_COMPTE[x.statut].libelle}</Badge> },
            { cle: 'c', libelle: 'Créé le', rendu: (x) => dateCourte(x.creeLe) },
          ]}
        />
      </Card>
      {c && <DetailCompte c={c} fermer={fermerDetail} />}
    </>
  );
}

// Utilisateurs de l'école courante (fondateur, directeur)
export function UtilisateursEcolePage() {
  const { comptes } = useStore(comptesStore);
  const { ecole } = useSession();
  const naviguer = useNavigate();
  const [detail, ouvrirDetail, fermerDetail] = useOuverture<string>();
  const ecoleId = ecole?.id ?? '';
  const lignes = useMemo(() => comptes.filter((x) => x.id !== 'c-demo' && x.rattachements.some((r) => r.ecoleId === ecoleId)), [comptes, ecoleId]);
  const c = comptes.find((x) => x.id === detail);
  return (
    <>
      <EnteteParametres
        titre="Utilisateurs de l’école"
        actions={
          <Bouton variante="primaire" icone={UserPlus} onClick={() => naviguer('/parametres/utilisateurs/nouveau')}>
            Créer un compte
          </Bouton>
        }
      />
      <Card>
        <TableauDonnees
          lignes={lignes}
          cle={(x) => x.id}
          recherche={(x) => `${x.nom} ${x.telephone} ${x.poste}`}
          placeholder="Nom, téléphone ou poste"
          filtres={[
            { libelle: 'Rôle', options: ROLES_ECOLE.map((r) => ({ valeur: r, libelle: ROLES[r].libelle })), garde: (x, v) => rolesDans(x, ecoleId).includes(v as Role) },
            { libelle: 'Statut', options: Object.entries(STATUT_COMPTE).map(([v, s]) => ({ valeur: v, libelle: s.libelle })), garde: (x, v) => x.statut === v },
          ]}
          vide="Aucun compte dans cette école."
          onLigne={(x) => ouvrirDetail(x.id)}
          colonnes={[
            { cle: 'nom', libelle: 'Nom', rendu: (x) => <strong>{x.nom}</strong> },
            { cle: 'tel', libelle: 'Téléphone', rendu: (x) => x.telephone },
            { cle: 'roles', libelle: 'Rôles', rendu: (x) => rolesDans(x, ecoleId).map((r) => ROLES[r].libelle).join(', ') },
            { cle: 'statut', libelle: 'Statut', rendu: (x) => <Badge ton={STATUT_COMPTE[x.statut].ton}>{STATUT_COMPTE[x.statut].libelle}</Badge> },
            { cle: 'cree', libelle: 'Créé par', rendu: (x) => <span className="small muted">{x.creePar}</span> },
          ]}
        />
      </Card>
      {lignes.length === 0 && (
        <p className="small muted mt">
          <Users size={14} aria-hidden /> Créez les comptes du personnel, des parents et des élèves : chacun se connecte ensuite avec son numéro de téléphone.
        </p>
      )}
      {c && <DetailCompte c={c} ecoleId={ecoleId} fermer={fermerDetail} />}
    </>
  );
}

export const ROUTES_COMPTES: Route[] = [
  { chemin: 'comptes', element: <ComptesPlateformePage /> },
  { chemin: 'comptes/nouveau', element: <CreerComptePage mode="plateforme" /> },
  { chemin: 'parametres/utilisateurs', element: <UtilisateursEcolePage /> },
  { chemin: 'parametres/utilisateurs/nouveau', element: <CreerComptePage mode="ecole" /> },
];
