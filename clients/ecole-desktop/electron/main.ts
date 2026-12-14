import { app, BrowserWindow, ipcMain, nativeTheme, net, protocol, shell } from 'electron';
import { autoUpdater } from 'electron-updater';
import path from 'node:path';
import { pathToFileURL } from 'node:url';

const devServerUrl = process.env.VITE_DEV_SERVER_URL;

// App packagée servie sur ecole://app : origine stable, à autoriser dans le CORS de la gateway (Gateway:OriginesAutorisees).
const ORIGINE = 'ecole://app';
protocol.registerSchemesAsPrivileged([{ scheme: 'ecole', privileges: { standard: true, secure: true, supportFetchAPI: true } }]);

function servirApplication(): void {
  const racine = path.join(__dirname, '..', 'dist');
  protocol.handle('ecole', (requete) => {
    const chemin = decodeURIComponent(new URL(requete.url).pathname);
    const fichier = path.normalize(path.join(racine, chemin === '/' ? 'index.html' : chemin));
    if (!fichier.startsWith(racine + path.sep)) return new Response('Interdit', { status: 403 });
    return net.fetch(pathToFileURL(fichier).toString());
  });
}

// User-Agent en ASCII : Kestrel rejette les en-têtes non ASCII (le productName contient « É » et « — »).
app.userAgentFallback = app.userAgentFallback.replace(/\S*[^\x00-\x7F]\S*/g, `EcoleDesktop/${app.getVersion()}`);
let fenetre: BrowserWindow | null = null;

// Une seule instance : un second lancement ramène la fenêtre existante.
if (!app.requestSingleInstanceLock()) app.quit();
app.on('second-instance', () => {
  if (!fenetre) return;
  if (fenetre.isMinimized()) fenetre.restore();
  fenetre.focus();
});

function createWindow(): void {
  const win = new BrowserWindow({
    width: 1440,
    height: 900,
    minWidth: 1100,
    minHeight: 700,
    title: 'École',
    icon: path.join(__dirname, '..', 'build', 'icon.png'),
    backgroundColor: '#f9f9f9',
    show: false,
    // macOS : barre de titre intégrée et matériau natif sous la barre latérale (le renderer pose la classe .mac).
    ...(process.platform === 'darwin'
      ? {
          titleBarStyle: 'hiddenInset' as const,
          trafficLightPosition: { x: 18, y: 18 },
          vibrancy: 'sidebar' as const,
          visualEffectState: 'followWindow' as const,
          backgroundColor: '#00000000',
        }
      : {}),
    webPreferences: {
      preload: path.join(__dirname, 'preload.js'),
      contextIsolation: true,
      nodeIntegration: false,
      sandbox: true,
    },
  });
  fenetre = win;

  win.once('ready-to-show', () => win.show());

  // Liens externes : navigateur du système, jamais dans l'app.
  win.webContents.setWindowOpenHandler(({ url }) => {
    if (url.startsWith('https://')) void shell.openExternal(url);
    return { action: 'deny' };
  });
  win.webContents.on('will-navigate', (event, url) => {
    if (devServerUrl && url.startsWith(devServerUrl)) return;
    if (!url.startsWith(`${ORIGINE}/`)) event.preventDefault();
  });

  if (devServerUrl) {
    void win.loadURL(devServerUrl);
  } else {
    void win.loadURL(`${ORIGINE}/index.html`);
  }
}

// Mises à jour : téléchargées en arrière-plan, installées quand l'utilisateur le décide.
function verifierMisesAJour(): void {
  if (!app.isPackaged) return;
  autoUpdater.autoDownload = true;
  autoUpdater.autoInstallOnAppQuit = true;
  autoUpdater.on('update-downloaded', (info) => fenetre?.webContents.send('maj:prete', { version: info.version }));
  autoUpdater.on('error', (e) => console.error('Mise à jour impossible :', e.message));
  void autoUpdater.checkForUpdates();
  setInterval(() => void autoUpdater.checkForUpdates(), 4 * 3600_000);
}

ipcMain.handle('app:info', () => ({
  version: app.getVersion(),
  platform: process.platform,
}));
ipcMain.handle('maj:installer', () => autoUpdater.quitAndInstall());
// Thème de l'app imposé aux matériaux natifs (barre latérale), sinon ils suivent le système.
ipcMain.on('theme:definir', (_e, theme: unknown) => {
  if (theme === 'light' || theme === 'dark') nativeTheme.themeSource = theme;
});

app.whenReady().then(() => {
  servirApplication();
  createWindow();
  verifierMisesAJour();
  app.on('activate', () => {
    if (BrowserWindow.getAllWindows().length === 0) createWindow();
  });
});

app.on('window-all-closed', () => {
  if (process.platform !== 'darwin') app.quit();
});
