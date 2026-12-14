import { useState } from 'react';
import { Link, useLocation, useNavigate } from 'react-router-dom';
import { GraduationCap } from 'lucide-react';
import { auth, BASE_URL, type Contexte } from '../../api/http/authentification';
import { ErreurApi } from '../../api/http/erreurs';
import { passerelle } from '../../api/http/passerelle';
import { Champ, MotDePasse, Texte } from '../../components/formulaire';
import { Onglets } from '../../components/navigation';
import { ROLES, type Role } from '../../domain/roles';
import { useSession } from '../../session/SessionContext';

type Etape = 'saisie' | 'otp' | 'choix';

const message = (e: unknown) =>
  e instanceof ErreurApi ? e.message : `Passerelle injoignable (${BASE_URL || window.location.origin}) : ${e instanceof Error ? e.message : String(e)}`;
const estRole = (r: string): r is Role => r in ROLES;

/** Connexion réelle (mode http) : e-mail et mot de passe pour le personnel, téléphone et code SMS pour les familles. */
export function ConnexionHttp() {
  const naviguer = useNavigate();
  const { choisir } = useSession();
  const [mode, setMode] = useState<'email' | 'telephone'>('email');
  const [etape, setEtape] = useState<Etape>('saisie');
  // Retour de « mot de passe oublié » : l'adresse est déjà saisie.
  const depuis = useLocation().state as { email?: string } | null;
  const [email, setEmail] = useState(depuis?.email ?? '');
  const [mdp, setMdp] = useState('');
  const [tel, setTel] = useState('+229 01 ');
  const [code, setCode] = useState('');
  const [demande, setDemande] = useState<string | null>(null);
  const [choix, setChoix] = useState<Array<{ ecoleId: string; ecole: string; roles: Role[] }>>([]);
  const [erreur, setErreur] = useState('');
  const [enCours, setEnCours] = useState(false);

  const executer = async (action: () => Promise<void>) => {
    setErreur('');
    setEnCours(true);
    try {
      await action();
    } catch (e) {
      setErreur(message(e));
    } finally {
      setEnCours(false);
    }
  };

  // Après authentification : entrée directe s'il n'y a qu'un choix, sinon l'école et le rôle.
  const entrer = async () => {
    const contextes = await passerelle.get<Contexte[]>('/api/identite/v1/moi/contextes');
    const ecoles = contextes.filter((c) => c.ecoleActive).map((c) => ({ ecoleId: c.ecoleId, ecole: c.ecole, roles: c.roles.filter(estRole) }));
    if (auth.session()?.roles.includes('admin-plateforme')) ecoles.unshift({ ecoleId: 'plateforme', ecole: 'Plateforme École', roles: ['admin-plateforme'] });
    const possibles = ecoles.flatMap((e) => e.roles.map((role) => ({ ecoleId: e.ecoleId, role })));
    if (possibles.length === 0) throw new ErreurApi(403, 'Aucun rôle actif : contactez votre école.');
    if (possibles.length === 1) {
      await choisir(possibles[0].ecoleId, possibles[0].role);
      naviguer('/');
    } else {
      setChoix(ecoles);
      setEtape('choix');
    }
  };

  return (
    <div className="login">
      <div className="login-layout">
        <div className="login-card">
          <div className="brand">
            <span className="brand-mark">
              <GraduationCap size={20} aria-hidden />
            </span>
            <div>
              <strong>École</strong>
              <span className="muted small">Connexion</span>
            </div>
          </div>

          {etape === 'saisie' && (
            <>
              <Onglets
                actif={mode}
                onChange={(m) => {
                  setMode(m);
                  setErreur('');
                }}
                onglets={[
                  { valeur: 'email', libelle: 'E-mail' },
                  { valeur: 'telephone', libelle: 'Téléphone' },
                ]}
              />
              {mode === 'email' ? (
                <form
                  className="stack"
                  onSubmit={(e) => {
                    e.preventDefault();
                    void executer(async () => {
                      await auth.connexionEmail(email.trim(), mdp);
                      await entrer();
                    });
                  }}
                >
                  <Champ libelle="E-mail">
                    <Texte type="email" valeur={email} onChange={setEmail} placeholder="prenom.nom@ecole.bj" />
                  </Champ>
                  <Champ libelle="Mot de passe" erreur={erreur || undefined}>
                    <MotDePasse valeur={mdp} onChange={setMdp} />
                  </Champ>
                  <button className="btn btn-primaire btn-block" disabled={!email || !mdp || enCours}>
                    Se connecter
                  </button>
<Link className="link small lien-oubli" to="/mot-de-passe-oublie">
                    Mot de passe oublié ?
                  </Link>
                </form>
              ) : (
                <form
                  className="stack"
                  onSubmit={(e) => {
                    e.preventDefault();
                    void executer(async () => {
                      setDemande((await auth.demanderOtp(tel)).demandeId);
                      setEtape('otp');
                    });
                  }}
                >
                  <Champ libelle="Numéro de téléphone" aide="Un code à 6 chiffres vous sera envoyé par SMS" erreur={erreur || undefined}>
                    <Texte type="tel" valeur={tel} onChange={setTel} />
                  </Champ>
                  <button className="btn btn-primaire btn-block" disabled={tel.replace(/\D/g, '').length < 11 || enCours}>
                    Recevoir le code
                  </button>
                </form>
              )}
            </>
          )}

          {etape === 'otp' && demande && (
            <form
              className="stack"
              onSubmit={(e) => {
                e.preventDefault();
                void executer(async () => {
                  await auth.verifierOtp(demande, code);
                  await entrer();
                });
              }}
            >
              <p className="m0">
                Code envoyé au <strong>{tel}</strong>.
              </p>
              <Champ libelle="Code reçu par SMS" erreur={erreur || undefined}>
                <input className="input otp" inputMode="numeric" maxLength={6} value={code} onChange={(e) => setCode(e.target.value.replace(/\D/g, ''))} autoFocus aria-label="Code reçu par SMS" />
              </Champ>
              <button className="btn btn-primaire btn-block" disabled={code.length !== 6 || enCours}>
                Valider
              </button>
              <button type="button" className="link small" onClick={() => setEtape('saisie')}>
                Changer de numéro
              </button>
            </form>
          )}

          {etape === 'choix' && (
            <>
              <p className="m0">
                Bonjour <strong>{auth.identifiant()?.nom}</strong>, choisissez l’école et le rôle.
              </p>
              {erreur && <p className="text-critical small m0">{erreur}</p>}
              <div className="stack school-list">
                {choix.map((c) => (
                  <div key={c.ecoleId} className="school-card">
                    <strong>{c.ecole}</strong>
                    <div className="cell-badges">
                      {c.roles.map((role) => (
                        <button
                          key={role}
                          className="chip"
                          disabled={enCours}
                          onClick={() =>
                            void executer(async () => {
                              await choisir(c.ecoleId, role);
                              naviguer('/');
                            })
                          }
                        >
                          {ROLES[role].libelle}
                        </button>
                      ))}
                    </div>
                  </div>
                ))}
              </div>
            </>
          )}
        </div>
      </div>
    </div>
  );
}
