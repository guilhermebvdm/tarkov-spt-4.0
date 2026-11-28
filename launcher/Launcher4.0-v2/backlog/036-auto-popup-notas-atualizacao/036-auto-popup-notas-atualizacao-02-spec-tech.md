# 036 — Auto-exibição do modal de notas pós-login — Spec Técnica

**Mod:** Launcher4.0-v2  
**Status:** 🔵 Em andamento (Spec Técnica)  
**Data:** 2026-09-28  
**Alvo:** `SPT.Launcher.Base/Helpers/LauncherSettingsProvider.cs`, `SPT.Launcher/ViewModels/ProfileViewModel.cs`, `SPT.Launcher.csproj`  

---

## 1. Arquitetura e Contratos

### 1.1 Persistência em `Settings` (`LauncherSettingsProvider.cs`)
Adição de duas propriedades serializáveis no schema de configuração:

```csharp
public class Settings : NotifyPropertyChangedBase
{
    // ...
    public string LastSeenLauncherVersion { get; set; } = string.Empty;
    public string LastSeenServerVersion { get; set; } = string.Empty;
}
```

- Salvas no arquivo local `SPT/user/launcher/config.json`.
- Valores iniciais vazios (`string.Empty`), permitindo que a primeira execução após a feature mostre as notas caso haja atualizações cadastradas.

---

### 1.2 Gatilho em `ProfileViewModel.cs`

No método de inicialização/ativação do `ProfileViewModel` (após login):
1. Captura da versão atual do Launcher (`LauncherUpdateHelper.CurrentVersion`).
2. Captura da versão atual do Servidor (`ServerVersion` obtido via `ServerManager.TrlServerVersion`).
3. Verificação:
   ```csharp
   string currentLauncher = LauncherUpdateHelper.CurrentVersion;
   string currentServer = ServerVersion ?? string.Empty;
   var settings = LauncherSettingsProvider.Instance;

   bool isNewLauncher = !string.IsNullOrEmpty(currentLauncher) && !string.Equals(currentLauncher, settings.LastSeenLauncherVersion, StringComparison.OrdinalIgnoreCase);
   bool isNewServer = !string.IsNullOrEmpty(currentServer) && !string.Equals(currentServer, settings.LastSeenServerVersion, StringComparison.OrdinalIgnoreCase);

   if (isNewLauncher || isNewServer)
   {
       // Busca as notas para verificar se há algo a exibir
       var updatesResponse = await Task.Run(() => ServerManager.GetServerUpdates());
       if (updatesResponse?.Updates != null && updatesResponse.Updates.Count > 0)
       {
           // Atualiza as flags persistidas
           settings.LastSeenLauncherVersion = currentLauncher;
           settings.LastSeenServerVersion = currentServer;
           settings.SaveSettings();

           // Exibe o diálogo na UI thread
           var dialogVm = new UpdateNotesDialogViewModel(updatesResponse.Updates);
           await DialogManager.ShowDialogAsync(dialogVm);
       }
   }
   ```

4. **Sincronização ao abrir manualmente:**
   Se o usuário clicar no botão manual "VER ATUALIZAÇÕES", o comando `OpenUpdateNotesCommand` também atualiza `LastSeenLauncherVersion` e `LastSeenServerVersion` e salva, garantindo que o pop-up automático não dispare novamente mais tarde se ele já viu as notas pelo botão.

---

### 1.3 Bump de Versão para Release

No arquivo `SPT.Launcher.csproj`:
- `<Version>2.11.4</Version>`
- `<AssemblyVersion>2.11.4.0</AssemblyVersion>`
- `<FileVersion>2.11.4.0</FileVersion>`
- `<InformationalVersion>2.11.4</InformationalVersion>`
- Assinatura via `sign-launcher.ps1` gerando `TarkovRedLine.exe.sig` válido.
