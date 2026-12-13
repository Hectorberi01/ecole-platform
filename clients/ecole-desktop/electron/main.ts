import { app, BrowserWindow, ipcMain, shell } from 'electron';
import { autoUpdater } from 'electron-updater';
import path from 'node:path';

const devServerUrl = process.env.VITE_DEV_SERVER_URL;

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
    if (!url.startsWith('file://')) event.preventDefault();
  });

  if (devServerUrl) {
    void win.loadURL(devServerUrl);
  } else {
    void win.loadFile(path.join(__dirname, '..', 'dist', 'index.html'));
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

app.whenReady().then(() => {
  createWindow();
  verifierMisesAJour();
  app.on('activate', () => {
    if (BrowserWindow.getAllWindows().length === 0) createWindow();
  });
});

app.on('window-all-closed', () => {
  if (process.platform !== 'darwin') app.quit();
});
