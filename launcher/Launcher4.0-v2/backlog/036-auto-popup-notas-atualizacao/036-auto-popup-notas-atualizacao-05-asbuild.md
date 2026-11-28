# 036 — Auto-exibição do modal de notas pós-login — As-Built

**Mod:** Launcher4.0-v2  
**Status:** 🟢 Entregue  
**Data:** 2026-09-28  
**Versão:** 2.11.4  

---

## 1. O que foi entregue

1. **Persistência de Versões Vistas:**
   - Adicionadas propriedades `LastSeenLauncherVersion` e `LastSeenServerVersion` em [`LauncherSettingsProvider.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/launcher/Launcher4.0-v2/project/SPT.Launcher.Base/Helpers/LauncherSettingsProvider.cs), armazenadas em `SPT/user/launcher/config.json`.

2. **Lógica Pura de Comparação:**
   - Criada a classe [`UpdateNotesHelper.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/launcher/Launcher4.0-v2/project/SPT.Launcher.Base/Helpers/UpdateNotesHelper.cs) com o método `ShouldShowAutoUpdateNotes`.

3. **Gatilho Pós-Login no Launcher:**
   - Em [`ProfileViewModel.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/launcher/Launcher4.0-v2/project/SPT.Launcher/ViewModels/ProfileViewModel.cs), o método `CheckAndShowAutoUpdateNotesAsync` é chamado em segundo plano após o login.
   - Se houver versão mais recente do Launcher ou do Servidor em relação ao que foi visto antes, e o servidor contiver notas no `server-version.json`, o modal é exibido automaticamente.
   - As versões visualizadas são salvas em disco para não reabrir em logins futuros.
   - Sincronização manual via `OpenUpdateNotesCommand` também marca as versões como vistas.

4. **Cobertura de Testes Unitários:**
   - Criado [`UpdateNotesHelperTests.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/launcher/Launcher4.0-v2/project/SPT.Launcher.Tests/UpdateNotesHelperTests.cs) com 6 novos testes cobrindo todos os cenários.

5. **Bump de Versão para 2.11.4:**
   - Configurado em [`SPT.Launcher.csproj`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/launcher/Launcher4.0-v2/project/SPT.Launcher/SPT.Launcher.csproj).
   - Binário compilado e assinado via RSA com `sign-launcher.ps1`.
