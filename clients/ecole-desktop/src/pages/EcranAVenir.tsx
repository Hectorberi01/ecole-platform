import { useLocation } from 'react-router-dom';
import { Construction } from 'lucide-react';
import { ROLES } from '../domain/roles';
import { useSession } from '../session/SessionContext';
import { PageHeader } from '../components/ui';

export function EcranAVenir() {
  const { role } = useSession();
  const { pathname } = useLocation();
  const item = role ? ROLES[role].menu.find((m) => `/${m.path}` === pathname) : undefined;

  if (!item) {
    return (
      <div className="state">
        <Construction size={22} aria-hidden />
        <span>Cet écran n’est pas accessible avec votre rôle.</span>
      </div>
    );
  }
  return (
    <>
      <PageHeader titre={item.label} />
      <div className="state">
        <Construction size={22} aria-hidden />
        <span>Écran à venir. Seuls les tableaux de bord sont livrés dans cette version.</span>
      </div>
    </>
  );
}
