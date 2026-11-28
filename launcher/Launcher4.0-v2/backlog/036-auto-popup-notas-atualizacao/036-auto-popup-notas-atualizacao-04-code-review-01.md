# 036 — Auto-exibição do modal de notas pós-login — Code Review

**Mod:** Launcher4.0-v2  
**Status:** 🟢 Aprovado  
**Data:** 2026-09-28  
**Revisor:** Antigravity  

---

## 1. Escopo das Alterações

1. **`SPT.Launcher.Base/Helpers/UpdateNotesHelper.cs` (novo):**
   - Método puro `ShouldShowAutoUpdateNotes(currentLauncher, lastSeenLauncher, currentServer, lastSeenServer, hasUpdates)`.
   - Comparação imune a variações de maiúsculas/minúsculas e espaços em branco.
   - Proteção de lista vazia: nunca dispara se `hasUpdates == false`.

2. **`SPT.Launcher.Base/Helpers/LauncherSettingsProvider.cs`:**
   - Adicionadas propriedades `LastSeenLauncherVersion` e `LastSeenServerVersion` em `Settings`.
   - Persistência automática em `SPT/user/launcher/config.json`.

3. **`SPT.Launcher/ViewModels/ProfileViewModel.cs`:**
   - Gatilho `_ = CheckAndShowAutoUpdateNotesAsync()` adicionado em `InitializeAsync()`.
   - Delay defensivo de 600ms antes da verificação para garantir renderização e evitar concorrência.
   - Sincronização automática de versões vistas no método `SyncLastSeenVersions()` ao abrir o modal (automática ou manualmente).

4. **`SPT.Launcher.Tests/UpdateNotesHelperTests.cs` (novo):**
   - 6 testes cobrindo primeira execução, versões iguais, bump do launcher, bump do servidor, lista vazia e tolerância a espaços.

5. **`SPT.Launcher/SPT.Launcher.csproj`:**
   - Bump de versão para `2.11.4`.

---

## 2. Checklist de Qualidade

- [x] **Fail-closed:** Sem notas ou com erro de rede, o modal nunca abre e a aplicação não trava.
- [x] **Thread-safety:** Diálogo disparado estritamente dentro de `Dispatcher.UIThread.InvokeAsync`.
- [x] **Idempotência:** Após exibir uma vez, versões iguais nunca disparam novo pop-up.
- [x] **Compatibilidade:** Jogadores existentes recebem os novos campos no `config.json` sem perda de credenciais ou preferências.
