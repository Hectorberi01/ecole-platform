import type { ReactNode } from 'react';
import { QRCodeSVG } from 'qrcode.react';
import { GraduationCap } from 'lucide-react';
import { identite } from '../demo/identite';
import { useStore } from '../demo/store';

/** Aperçu d'un document imprimable (reçu, bulletin, certificat…), format A4 ou A5. */
export function Feuille({ children, format = 'a4' }: { children: ReactNode; format?: 'a4' | 'a5' | 'carte' }) {
  return (
    <div className="paper-wrap">
      <div className={`paper paper-${format}`}>{children}</div>
    </div>
  );
}

export function EnteteEcole({ ecole, sousTitre }: { ecole: string; sousTitre?: string }) {
  const { logo } = useStore(identite).parametres;
  return (
    <div className="paper-head">
      <span className="paper-logo">{logo ? <img src={logo} alt="" /> : <GraduationCap size={22} aria-hidden />}</span>
      <div>
        <strong>{ecole}</strong>
        <div className="small">BP 2045 Abomey-Calavi · +229 01 21 36 45 80</div>
        {sousTitre && <div className="small">{sousTitre}</div>}
      </div>
    </div>
  );
}

export function QrVerification({ valeur, taille = 84 }: { valeur: string; taille?: number }) {
  return (
    <div className="qr">
      <QRCodeSVG value={`https://ecole.hbatechettrade.com/verifier/${valeur}`} size={taille} level="M" bgColor="#ffffff" fgColor="#111111" />
      <span className="small">Vérifier : {valeur}</span>
    </div>
  );
}
