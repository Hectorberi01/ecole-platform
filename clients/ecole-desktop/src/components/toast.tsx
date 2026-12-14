import { CheckCircle2, Info, OctagonAlert } from 'lucide-react';
import { creerStore, useStore } from '../demo/store';

interface Toast {
  id: number;
  message: string;
  ton: 'bon' | 'info' | 'critique';
  sortie?: boolean;
}

const store = creerStore<Toast[]>([]);
let n = 0;

export function notifier(message: string, ton: Toast['ton'] = 'bon') {
  const id = ++n;
  store.modifier((t) => [...t, { id, message, ton }]);
  // Sortie animée (même chemin que l'entrée), puis retrait.
  setTimeout(() => store.modifier((t) => t.map((x) => (x.id === id ? { ...x, sortie: true } : x))), 3500);
  setTimeout(() => store.modifier((t) => t.filter((x) => x.id !== id)), 3700);
}

export function Toasts() {
  const toasts = useStore(store);
  return (
    <div className="toasts" role="status" aria-live="polite">
      {toasts.map((t) => {
        const Icone = t.ton === 'bon' ? CheckCircle2 : t.ton === 'critique' ? OctagonAlert : Info;
        return (
          <div key={t.id} className={`toast toast-${t.ton} ${t.sortie ? 'sortie' : ''}`}>
            <Icone size={16} aria-hidden />
            {t.message}
          </div>
        );
      })}
    </div>
  );
}
