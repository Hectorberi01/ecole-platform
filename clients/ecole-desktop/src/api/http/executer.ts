import { notifier } from '../../components/toast';
import { ErreurApi } from './erreurs';

/** Écriture sur la passerelle : message de succès, ou message métier renvoyé par le service. */
export async function executer<T>(action: () => Promise<T>, succes?: string): Promise<T | undefined> {
  try {
    const resultat = await action();
    if (succes) notifier(succes);
    return resultat;
  } catch (e) {
    notifier(e instanceof ErreurApi ? e.message : 'Passerelle injoignable : réessayez.', 'critique');
    return undefined;
  }
}
