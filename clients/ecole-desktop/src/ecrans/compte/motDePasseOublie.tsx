import { useEffect, useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { ArrowLeft, GraduationCap, MailCheck } from 'lucide-react';
import { MODE_DEMO } from '../../api/client';
import { auth } from '../../api/http/authentification';
import { ErreurApi } from '../../api/http/erreurs';
import { Champ, MotDePasse, Texte } from '../../components/formulaire';
import { notifier } from '../../components/toast';
import { actionsComptes, compteParEmail } from '../../demo/comptes';

const LONGUEUR_MINIMALE = 12;
const DELAI_RENVOI = 30;

/** Démonstration : pas de serveur, le code est toujours 123456. */
const demo = {
  demander: async (email: string) => ({ demandeId: compteParEmail(email)?.id ?? 'inconnu' }),
  async choisir(demandeId: string, code: string, motDePasse: string) {
    if (code !== '123456' || demandeId === 'inconnu') throw new ErreurApi(400, 'Le code est incorrect.');
    actionsComptes.changerMotDePasse(demandeId, motDePasse);
  },
};
const service = MODE_DEMO ? demo : { demander: auth.demanderReinitialisation, choisir: auth.choisirNouveauMotDePasse };

const message = (e: unknown) => (e instanceof ErreurApi ? e.message : 'Une erreur est survenue : réessayez.');

/** Mot de passe oublié (personnel) : un code par e-mail, puis un nouveau mot de passe. */
export function MotDePasseOubliePage() {
  const naviguer = useNavigate();
  const [etape, setEtape] = useState<'email' | 'code'>('email');
  const [email, setEmail] = useState('');
  const [demande, setDemande] = useState('');
  const [code, setCode] = useState('');
  const [mdp, setMdp] = useState('');
  const [confirmation, setConfirmation] = useState('');
  const [erreur, setErreur] = useState('');
  const [enCours, setEnCours] = useState(false);
  const [attente, setAttente] = useState(0);

  useEffect(() => {
    if (attente <= 0) return;
    const id = window.setTimeout(() => setAttente(attente - 1), 1000);
    return () => window.clearTimeout(id);
  }, [attente]);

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

  const envoyerCode = () =>
    executer(async () => {
      setDemande((await service.demander(email.trim())).demandeId);
      setCode('');
      setAttente(DELAI_RENVOI);
      setEtape('code');
    });

  const emailValide = /^[^@\s]+@[^@\s]+\.[^@\s]+$/.test(email.trim());
  const tropCourt = mdp.length > 0 && mdp.length < LONGUEUR_MINIMALE;
  const different = confirmation.length > 0 && confirmation !== mdp;
  const pret = code.length === 6 && mdp.length >= LONGUEUR_MINIMALE && confirmation === mdp;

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
              <span className="muted small">Mot de passe oublié</span>
            </div>
          </div>

          {etape === 'email' ? (
            <form
              className="stack"
              onSubmit={(e) => {
                e.preventDefault();
                void envoyerCode();
              }}
            >
              <p className="m0 muted">Saisissez l’adresse e-mail de votre compte : nous vous envoyons un code pour choisir un nouveau mot de passe.</p>
              <Champ libelle="E-mail" erreur={erreur || undefined}>
                <Texte type="email" valeur={email} onChange={setEmail} placeholder="prenom.nom@ecole.bj" />
              </Champ>
              <button className="btn btn-primaire btn-block" disabled={!emailValide || enCours}>
                Recevoir un code
              </button>
              <p className="small muted m0">Parents et élèves : connectez-vous avec votre numéro de téléphone, sans mot de passe.</p>
            </form>
          ) : (
            <form
              className="stack"
              onSubmit={(e) => {
                e.preventDefault();
                void executer(async () => {
                  await service.choisir(demande, code, mdp);
                  notifier('Mot de passe changé : connectez-vous avec le nouveau.');
                  naviguer('/connexion', { state: { email: email.trim() } });
                });
              }}
            >
              <div className="callout callout-info m0">
                <MailCheck size={16} aria-hidden /> Si un compte existe pour <strong>{email.trim()}</strong>, un code à 6 chiffres vient de lui être envoyé. Il expire dans 15 minutes.
                {MODE_DEMO && <span className="small"> Démonstration : le code est 123456.</span>}
              </div>
              <Champ libelle="Code reçu par e-mail">
                <input
                  className="input otp"
                  inputMode="numeric"
                  autoComplete="one-time-code"
                  maxLength={6}
                  value={code}
                  onChange={(e) => setCode(e.target.value.replace(/\D/g, ''))}
                  autoFocus
                  aria-label="Code reçu par e-mail"
                />
              </Champ>
              <Champ libelle="Nouveau mot de passe" aide={`${LONGUEUR_MINIMALE} caractères au moins`} erreur={tropCourt ? `${LONGUEUR_MINIMALE} caractères au moins.` : undefined}>
                <MotDePasse nouveau valeur={mdp} onChange={setMdp} />
              </Champ>
              <Champ libelle="Confirmer le mot de passe" erreur={different ? 'Les deux mots de passe sont différents.' : erreur || undefined}>
                <MotDePasse nouveau valeur={confirmation} onChange={setConfirmation} />
              </Champ>
              <button className="btn btn-primaire btn-block" disabled={!pret || enCours}>
                Changer le mot de passe
              </button>
              <div className="login-links">
                <button type="button" className="link small" onClick={() => setEtape('email')}>
                  Changer d’adresse
                </button>
                <button type="button" className="link small" disabled={attente > 0 || enCours} onClick={() => void envoyerCode()}>
                  {attente > 0 ? `Renvoyer le code (${attente} s)` : 'Renvoyer le code'}
                </button>
              </div>
            </form>
          )}

          <div className="login-foot">
            <Link className="link small" to="/connexion">
              <ArrowLeft size={14} aria-hidden /> Retour à la connexion
            </Link>
          </div>
        </div>
      </div>
    </div>
  );
}
