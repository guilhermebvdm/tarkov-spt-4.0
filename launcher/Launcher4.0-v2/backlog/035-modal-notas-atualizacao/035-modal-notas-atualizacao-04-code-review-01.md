# 035 — Botão "Ver atualização" na sessão VERSÃO + modal de notas · Code Review 01

**Mod:** Launcher4.0-v2 / TarkovRedLine.Server  
**Data:** 2026-09-27  
**Escopo revisado:**
- `mods/TarkovRedLine4.0/Server/TarkovRedLine.Server/Controllers/ServerVersionController.cs`
- `mods/TarkovRedLine4.0/Server/TarkovRedLine.Server/Controllers/ModUpdater.cs`
- `launcher/Launcher4.0-v2/project/SPT.Launcher.Base/Helpers/UpdateNotesParser.cs`
- `launcher/Launcher4.0-v2/project/SPT.Launcher.Base/Controllers/RequestHandler.cs`
- `launcher/Launcher4.0-v2/project/SPT.Launcher.Base/Controllers/ServerManager.cs`
- `launcher/Launcher4.0-v2/project/SPT.Launcher.Base/Helpers/LocalizationProvider.cs`
- `launcher/Launcher4.0-v2/project/SPT.Launcher/SPT_Data/Launcher/Locales/Portuguese.json`
- `launcher/Launcher4.0-v2/project/SPT.Launcher/SPT_Data/Launcher/Locales/English.json`
- `launcher/Launcher4.0-v2/project/SPT.Launcher/ViewModels/Dialogs/UpdateNotesDialogViewModel.cs`
- `launcher/Launcher4.0-v2/project/SPT.Launcher/Views/Dialogs/UpdateNotesDialogView.axaml`
- `launcher/Launcher4.0-v2/project/SPT.Launcher/Views/Dialogs/UpdateNotesDialogView.axaml.cs`
- `launcher/Launcher4.0-v2/project/SPT.Launcher/ViewModels/ProfileViewModel.cs`
- `launcher/Launcher4.0-v2/project/SPT.Launcher/Views/ProfileView.axaml`
- `launcher/Launcher4.0-v2/project/SPT.Launcher.Tests/UpdateNotesParserTests.cs`

---

## 1. Verificação de Portões de Compilação e Testes

- **`TarkovRedLine.Server.csproj` (Release):** ✅ 0 erros.
- **`Launcher.sln` (Release):** ✅ 0 erros.
- **`SPT.Launcher.Tests.csproj` (Release):** ✅ 322 testes aprovados (0 falhas).

---

## 2. Análise por Categoria

| Categoria | Avaliação | Detalhe |
|---|---|---|
| **Correção Funcional** | ✅ Conforme | Todos os 11 critérios de aceite atendidos: botão no painel VERSÃO, modal TRL, ordenação decrescente e os 5 tipos de linha (`**`, `*`, `+`, `-`, texto comum). |
| **Robustez & Resiliência** | ✅ Conforme | `GetServerUpdates()` com tratamento de exceção; offline não quebra nem trava UI; chamada assíncrona desacoplada da thread principal. |
| **Retrocompatibilidade** | ✅ Conforme | `ServerVersionController` aceita tanto `server-version.json` quanto `server-version.txt` (JSON ou texto simples); `ModUpdater` recebe a string de versão pura. |
| **Design System TRL** | ✅ Conforme | Diálogo usa `TrlDialogChrome` com header 34px e botão `✕`; badges com `CornerRadius="0"`; cores semânticas `TrlSuccessBrush` e `TrlDangerBrush`. |
| **Internacionalização** | ✅ Conforme | Todas as novas strings adicionadas em `Portuguese.json`, `English.json` e `LocalizationProvider.cs`. |

---

## 3. Conclusão

Nenhum bloqueador ou advertência impeditiva encontrada. Código aprovado para consolidação.
