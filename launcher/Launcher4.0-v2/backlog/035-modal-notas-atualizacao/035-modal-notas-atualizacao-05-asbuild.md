# 035 — Botão "VER ATUALIZAÇÕES" na sessão VERSÃO + modal de notas — As-Built

**Mod:** Launcher4.0-v2 / TarkovRedLine.Server  
**Status:** 🟢 Entregue (Código)  
**Data:** 2026-09-27  

---

## 1. O que foi entregue

1. **Servidor (`TarkovRedLine.Server`):**
   - [`ServerVersionController.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TarkovRedLine4.0/Server/TarkovRedLine.Server/Controllers/ServerVersionController.cs):
     - Suporte nativo a `Launcher-Updater/server-version.json` (preferencial) e `Launcher-Updater/server-version.txt`.
     - Parser inteligente que extrai o campo `"version"` e o histórico `"updates"`.
     - Endpoints `GET /redline/server/version` e `GET /redline/server/updates`.
   - [`ModUpdater.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TarkovRedLine4.0/Server/TarkovRedLine.Server/Controllers/ModUpdater.cs):
     - Unificação da leitura da versão via `ServerVersionController.GetServerVersionInfo().Version`.

2. **Launcher Base (`SPT.Launcher.Base`):**
   - [`RequestHandler.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/launcher/Launcher4.0-v2/project/SPT.Launcher.Base/Controllers/RequestHandler.cs): novo método `RequestTrlServerUpdates()`.
   - [`ServerManager.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/launcher/Launcher4.0-v2/project/SPT.Launcher.Base/Controllers/ServerManager.cs): DTOs `TrlUpdateReleaseDto`, `TrlServerUpdatesResponse` e método `GetServerUpdates()`.
   - [`UpdateNotesParser.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/launcher/Launcher4.0-v2/project/SPT.Launcher.Base/Helpers/UpdateNotesParser.cs): motor de parsing das linhas formatadas (`**`, `*`, `+`, `-`, texto corrido).
   - [`LocalizationProvider.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/launcher/Launcher4.0-v2/project/SPT.Launcher.Base/Helpers/LocalizationProvider.cs): propriedades de tradução do modal.

3. **Launcher UI (`SPT.Launcher`):**
   - [`UpdateNotesDialogViewModel.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/launcher/Launcher4.0-v2/project/SPT.Launcher/ViewModels/Dialogs/UpdateNotesDialogViewModel.cs): ViewModel do modal.
   - [`UpdateNotesDialogView.axaml`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/launcher/Launcher4.0-v2/project/SPT.Launcher/Views/Dialogs/UpdateNotesDialogView.axaml): View Avalonia com `TrlDialogChrome`, `ScrollViewer` e itens formatados em branco com badges táticas verde (`+`) e vermelha (`-`).
   - [`ProfileViewModel.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/launcher/Launcher4.0-v2/project/SPT.Launcher/ViewModels/ProfileViewModel.cs): comando `OpenUpdateNotesCommand` com tratamento defensivo.
   - [`ProfileView.axaml`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/launcher/Launcher4.0-v2/project/SPT.Launcher/Views/ProfileView.axaml): botão "VER ATUALIZAÇÕES" no painel VERSÃO estilizado com a classe `.primary sm` (fundo bege tan `TrlAccentBrush`, cantos chanfrados táticos e hover iluminado em `TrlAccentStrongBrush`, mantendo consistência com o botão JOGAR).
   - Locales em `Portuguese.json` ("VER ATUALIZAÇÕES") e `English.json` ("VIEW UPDATES").

4. **Testes Unitários:**
   - [`UpdateNotesParserTests.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/launcher/Launcher4.0-v2/project/SPT.Launcher.Tests/UpdateNotesParserTests.cs): 8 testes cobrindo títulos, tópicos, adições, remoções, comentários, textos normais, blocos multilinhas e lista vazia.

---

## 2. Como Operar no Servidor

Crie ou edite o arquivo em `Launcher-Updater/server-version.json`:

```json
{
  "version": "1.0.1",
  "updates": [
    {
      "version": "1.0.1",
      "date": "27/09/2026",
      "notes": [
        "**Atualização do Servidor & Launcher**",
        "* Melhorias na performance e estabilidade",
        "+ Adicionado botão de ver atualizações",
        "- Removidos arquivos obsoletos",
        "Bom jogo a todos!"
      ]
    }
  ]
}
```
O launcher lerá a versão `"1.0.1"` e o modal exibirá as notas formatadas.
