import { useLocation, useNavigate } from 'react-router-dom';
import { Home, MapPinOff } from 'lucide-react';
import { Bouton, Vide } from '../components/ui';

/** Adresse inconnue dans l'application. */
export function PageIntrouvable() {
  const { pathname } = useLocation();
  const naviguer = useNavigate();
  return (
    <Vide
      icone={MapPinOff}
      titre="Page introuvable"
      texte={`L’adresse « ${pathname} » ne correspond à aucun écran. Le lien est peut-être ancien ou mal recopié.`}
      action={
        <Bouton variante="primaire" icone={Home} onClick={() => naviguer('/')}>
          Retour à l’accueil
        </Bouton>
      }
    />
  );
}
