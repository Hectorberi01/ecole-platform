import { notifier } from '../../components/toast';
import { ErreurApi } from './erreurs';
import { estErreurReseau } from './reseau';

/** Écriture sur la passerelle : message de succès, ou message métier renvoyé par le service. */
export async function executer<T>(action: () => Promise<T>, succes?: string): Promise<T | undefined> {
  try {
    const resultat = await action();
    if (succes) notifier(succes);
    return resultat;
  } catch (e) {
    notifier(
      estErreurReseau(e) ? 'Pas de connexion au serveur : rien n’a été enregistré. Réessayez quand la connexion revient.' : e instanceof ErreurApi ? e.message : 'Passerelle injoignable : réessayez.',
      'critique',
    );
    return undefined;
  }
}

/** Comme executer, pour une action sans résultat : vrai si elle a réussi (on ferme alors le formulaire). */
export async function reussir(action: () => Promise<unknown>, succes?: string): Promise<boolean> {
  return (await executer(async () => (await action(), true), succes)) === true;
}
