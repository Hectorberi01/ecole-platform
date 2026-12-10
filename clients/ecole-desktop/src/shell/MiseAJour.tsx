import { useEffect, useState } from 'react';
import { Download } from 'lucide-react';

/** Bandeau affiché quand une nouvelle version a été téléchargée (app installée uniquement). */
export function MiseAJour() {
  const [version, setVersion] = useState<string | null>(null);
  useEffect(() => {
    window.ecole?.surMiseAJourPrete((info) => setVersion(info.version));
  }, []);
  if (!version) return null;
  return (
    <div className="update-bar" role="status">
      <Download size={16} aria-hidden />
      La version {version} est prête.
      <button className="btn btn-primaire" onClick={() => void window.ecole?.installerMiseAJour()}>
        Redémarrer pour mettre à jour
      </button>
      <button className="btn btn-fantome" onClick={() => setVersion(null)}>
        Plus tard
      </button>
    </div>
  );
}
