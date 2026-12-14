import { createContext, useContext } from 'react';

/** Dialogue ou panneau englobant : sa fonction fermer() et sa fermeture animée. */
export const FermetureDialogue = createContext<{ fermer: () => void; demander: () => void } | null>(null);

/** Remplace fermer() par la fermeture animée quand le clic vise le dialogue englobant. */
export function useFermetureAnimee(onClick?: () => void) {
  const dialogue = useContext(FermetureDialogue);
  return dialogue && onClick === dialogue.fermer ? dialogue.demander : onClick;
}
