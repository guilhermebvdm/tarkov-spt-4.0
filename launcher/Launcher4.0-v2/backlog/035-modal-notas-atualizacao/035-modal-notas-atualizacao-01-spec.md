# 035 — Botão "Ver atualização" na sessão VERSÃO + modal de notas (changelog)

**Mod:** Launcher4.0-v2 / TarkovRedLine.Server  
**Status:** Backlog (Spec Funcional)  
**Criado:** 2026-09-27  

## Visão geral

Adicionar um botão com o nome **"Ver atualização"** dentro do painel **VERSÃO** na tela principal do launcher (`ProfileView`). Ao clicar neste botão, o usuário visualiza um modal (estilo TRL via `TrlDialogChrome`) contendo as notas de atualizações do servidor e launcher em ordem decrescente (novidades no topo, mais antigas abaixo).

O conteúdo das notas de atualização e a versão do servidor são configurados a partir de um arquivo no servidor (`server-version.json` / `server-version.txt` na pasta `Launcher-Updater/`), mantendo a compatibilidade com a verificação de versão atual.

---

## Análise de estado atual: `server-version.txt`

Atualmente, o arquivo `server-version.txt` é utilizado em dois pontos centrais do servidor e consumido pelo launcher:

1. **Localização no servidor:**
   - Pasta `Launcher-Updater/` (resolvida dinamicamente via `LauncherUpdaterController.GetUpdaterBasePath()`).
   - Arquivo: `Launcher-Updater/server-version.txt`.

2. **No Servidor C# (`TarkovRedLine.Server`):**
   - [`ServerVersionController.cs:33-40`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TarkovRedLine4.0/Server/TarkovRedLine.Server/Controllers/ServerVersionController.cs#L33-L40):
     - Lê o arquivo com `File.ReadAllText(versionFilePath).Trim()`.
     - Responde ao endpoint `GET /redline/server/version` com `{ "version": "<conteúdo>" }`.
   - [`ModUpdater.cs:62-67`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TarkovRedLine4.0/Server/TarkovRedLine.Server/Controllers/ModUpdater.cs#L62-L67):
     - Lê o mesmo arquivo via `File.ReadAllText(path).Trim()` para preencher o campo de versão nos manifestos e no endpoint `GET /launcher/mods/version`.
     - Fallback se ausente: `0.10.0-beta`.

3. **No Launcher (`SPT.Launcher.Base` e `SPT.Launcher`):**
   - [`RequestHandler.cs:125-128`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/launcher/Launcher4.0-v2/project/SPT.Launcher.Base/Controllers/RequestHandler.cs#L125-L128):
     - `RequestTrlServerVersion()` envia `GET /redline/server/version`.
   - [`ServerManager.cs:31-47`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/launcher/Launcher4.0-v2/project/SPT.Launcher.Base/Controllers/ServerManager.cs#L31-L47):
     - Desserializa a resposta `{ "version": "..." }` para `TrlServerVersionResponse` e define `ServerManager.TrlServerVersion`.
   - [`ProfileViewModel.cs:75, 318`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/launcher/Launcher4.0-v2/project/SPT.Launcher/ViewModels/ProfileViewModel.cs#L75):
     - Expõe a propriedade `ServerVersion` vinculada à UI.
   - [`ProfileView.axaml:129-141`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/launcher/Launcher4.0-v2/project/SPT.Launcher/Views/ProfileView.axaml#L129-L141):
     - Exibe o painel de "VERSÃO" com `version_server_label` ("Servidor: X") e `version_launcher_label` ("Launcher: Y").

> **Atenção:** Se o arquivo `server-version.txt` for simplesmente substituído por um JSON cru sem atualizar os controladores, `ReadAllText` lerá o texto JSON completo como o número de versão, quebrando a exibição no launcher e o manifesto de mods. Portanto, o servidor deve suportar JSON de forma estruturada e inteligente.

---

## Formato proposto dos dados (JSON unificado)

Para facilitar a manutenção pelo operador do servidor, propõe-se que o arquivo de versão aceite formato JSON (com prioridade para `server-version.json`, mantendo `server-version.txt` com fallback):

```json
{
  "version": "1.0.0",
  "updates": [
    {
      "version": "1.0.0",
      "date": "2026-09-27",
      "notes": [
        "**Atualização do Servidor & Launcher v1.0.0**",
        "* Melhorias na estabilidade da conexão e sync",
        "+ Adicionado botão de ver atualizações no launcher",
        "+ Adicionado novo sistema de notas formatadas",
        "- Removidos arquivos de cache obsoletos",
        "Aproveite a nova versão e reporte problemas no canal de suporte."
      ]
    },
    {
      "version": "0.9.5-beta",
      "date": "2026-09-15",
      "notes": [
        "**Patch 0.9.5-beta**",
        "+ Nova rota de balanceamento",
        "- Corrigido bug de desmaio em raid"
      ]
    }
  ]
}
```

*Nota:* O parser aceitará tanto array de linhas `notes: string[]` quanto bloco de texto `text: string` com quebras `\n`.

---

## Regras de Formatação Visual das Linhas no Modal

Todo o texto no modal deve ser na **cor branca** (`#FFFFFF` / `TrlFgOnDanger` / tema TRL), seguindo a sintaxe de prefixo por linha:

| Prefixo da linha | Tipo de elemento | Renderização visual |
|---|---|---|
| `**` | Título | Fonte maior (`TrlTextMd` ou `TrlTextSm`), em negrito (`FontWeight="Bold"`), cor branca. |
| `*` | Tópico (bullet) | Marcador de tópico (`•`), com leve recuo à esquerda, texto branco. |
| `+` | Adicionado | Ícone `+` em **verde** (`TrlSuccessBrush` `#9AD27A`) precedendo o texto branco. |
| `-` | Removido | Ícone `-` em **vermelho** (`TrlDangerBrush` `#D27A7A`), precedendo o texto branco. |
| *(sem símbolo)* | Texto normal | Texto padrão, cor branca, alinhado à esquerda. |

---

## Critérios de Aceite

- [ ] **CA-035.1 (Botão na seção VERSÃO):** No painel "VERSÃO" do [`ProfileView.axaml`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/launcher/Launcher4.0-v2/project/SPT.Launcher/Views/ProfileView.axaml#L129-L141), deve existir um botão com o texto "Ver atualização" (localizado via `LocalizationProvider` com fallback para "Ver atualização").
- [ ] **CA-035.2 (Abertura do Modal):** Ao clicar no botão "Ver atualização", abre-se um modal via `DialogHost` utilizando o padrão `TrlDialogChrome` (com título "Notas de Atualização" e botão de fechar `✕`).
- [ ] **CA-035.3 (Ordem decrescente):** As atualizações devem ser exibidas em ordem estritamente decrescente: as novidades mais recentes no topo do modal e as mais antigas abaixo.
- [ ] **CA-035.4 (Formatação de Título `**`):** Linhas iniciadas com `**` são renderizadas em destaque, com fonte maior e em negrito.
- [ ] **CA-035.5 (Formatação de Tópico `*`):** Linhas iniciadas com `*` são renderizadas com marcador de tópico / bullet.
- [ ] **CA-035.6 (Formatação de Adicionado `+`):** Linhas iniciadas com `+` exibem um ícone `+` na cor verde à esquerda do texto.
- [ ] **CA-035.7 (Formatação de Removido `-`):** Linhas iniciadas com `-` exibem um ícone `-` na cor vermelha à esquerda do texto.
- [ ] **CA-035.8 (Formatação de Texto Normal):** Linhas sem símbolos no início são renderizadas como texto corrido na cor branca.
- [ ] **CA-035.9 (Compatibilidade do Servidor com a Versão):** O servidor deve continuar servindo a string de versão correta (ex.: `"1.0.0"`) para o endpoint `GET /redline/server/version` e nos manifestos (`ModUpdater.cs`), independentemente de o arquivo ser JSON estruturado ou texto simples legado.
- [ ] **CA-035.10 (Endpoint de Atualizações):** O servidor deve expor as notas de atualização (via `GET /redline/server/updates` ou em conjunto no `GET /redline/server/version`).
- [ ] **CA-035.11 (Resiliência Offline / Falha):** Se o servidor estiver offline, o arquivo não existir ou o JSON estiver corrompido, o modal não quebra: exibe uma mensagem amigável (ex.: "Nenhuma nota de atualização disponível").

---

## Corner Cases

- [ ] **CC-1 (Arquivo legado em texto puro):** Se `server-version.txt` contiver apenas uma linha `1.0.0` (sem JSON), o servidor extrai `1.0.0` como versão e o modal exibe aviso de que não há notas cadastradas.
- [ ] **CC-2 (JSON malformado):** Se o operador cometer erro de sintaxe no JSON, o servidor deve capturar a exceção e fazer fallback gracioso (logando warning), sem derrubar a API nem travar o launcher.
- [ ] **CC-3 (Linha em branco entre tópicos):** Linhas vazias devem gerar espaçamento suave sem renderizar ícones órfãos.
- [ ] **CC-4 (Prefixo com espaços):** Linhas com espaços antes do símbolo (ex: `  + Adicionado`) devem ter o trim inicial considerado para identificação do símbolo.
- [ ] **CC-5 (Modal com muitas versões - Rolagem):** Se houver muitas notas de atualizações, o conteúdo interno do modal deve possuir scroll (`ScrollViewer`) com altura máxima limitada, sem estourar a tela do launcher.
- [ ] **CC-6 (Mudança de idioma):** Os títulos e rótulos fixos do modal e botão devem estar em `Portuguese.json` e `English.json`.

---

## Fora de escopo

- Edição de notas de atualização pela interface gráfica do launcher (as notas são de autoria do operador via JSON no servidor).
- Sistema de push notification automático na inicialização do jogo (apenas consulta sob demanda pelo botão).
