import { contextBridge, ipcRenderer } from 'electron';

// Seule surface exposée au renderer.
contextBridge.exposeInMainWorld('ecole', {
  appInfo: (): Promise<{ version: string; platform: string }> => ipcRenderer.invoke('app:info'),
  surMiseAJourPrete: (rappel: (info: { version: string }) => void) => {
    ipcRenderer.on('maj:prete', (_e, info: { version: string }) => rappel(info));
  },
  installerMiseAJour: (): Promise<void> => ipcRenderer.invoke('maj:installer'),
});
