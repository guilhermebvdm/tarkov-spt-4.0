# 035 — Botão "Ver atualização" na sessão VERSÃO + modal de notas · Review Técnica 01

**Mod:** Launcher4.0-v2 / TarkovRedLine.Server  
**Spec técnica revisada:** [035-modal-notas-atualizacao-02-spec-tech.md](035-modal-notas-atualizacao-02-spec-tech.md)  
**Data:** 2026-09-27  

> Análise crítica da spec técnica com verificação de compatibilidade, robustez de UI (Avalonia/DialogHost), contratos HTTP e retrocompatibilidade com o servidor.

---

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 2 · 🟢 Menores: 2 · ✅ Resolvidos: 4 · Total: 4

---

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| PA-01-01 | A — Integridade de Dados | 🟡 | Centralização obrigatória da leitura de versão entre `ServerVersionController` e `ModUpdater` | ✅ Resolvido |
| PA-01-02 | B — Robustez de UI | 🟡 | Dispatch de UI no `ShowDialog` e layout responsivo de rolagem no `TrlDialogChrome` | ✅ Resolvido |
| PA-01-03 | C — Parser / Edge Case | 🟢 | Suporte a markdown fechado (`**Título**`) e tratamento de linhas em branco | ✅ Resolvido |
| PA-01-04 | C — Ordenação | 🟢 | Garantia de ordem decrescente (mais recente no topo) mesmo com JSON arbitrário | ✅ Resolvido |

---

## Pontos e Resoluções

### PA-01-01 · A — Integridade de Dados · 🟡 Importante ✅ Resolvido

**Problema:**  
[`ModUpdater.cs:65`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TarkovRedLine4.0/Server/TarkovRedLine.Server/Controllers/ModUpdater.cs#L65) possui seu próprio método privado `GetServerVersionString()` que lê `server-version.txt` diretamente via `ReadAllText().Trim()`. Se o operador salvar o arquivo em formato JSON, `ModUpdater` injetará todo o texto do JSON no manifesto de mods e no endpoint `/launcher/mods/version`.

**Resolução:**  
Tornar o helper de leitura de versão em `ServerVersionController` estático e compartilhado (`internal static ServerVersionInfo GetServerVersionInfo()`). Fazer `ModUpdater.GetServerVersionString()` consumir exclusivamente `ServerVersionController.GetServerVersionInfo().Version`. Se o arquivo for JSON, extrai apenas o campo `version`. Se for texto puro, extrai a primeira linha não-vazia.

---

### PA-01-02 · B — Robustez de UI · 🟡 Importante ✅ Resolvido

**Problema:**  
O comando de abrir o modal em [`ProfileViewModel.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/launcher/Launcher4.0-v2/project/SPT.Launcher/ViewModels/ProfileViewModel.cs) pode executar após um await assíncrono em background thread (fetch HTTP do `RequestHandler`). Chamar `DialogHost.Show` fora da UI thread em Avalonia pode causar exceção de cross-thread.

**Resolução:**  
Garantir o uso de `Dispatcher.UIThread.InvokeAsync` ou assegurar que a chamada a `ShowDialog` ocorra sincronizada no thread de UI via `RxApp.MainThreadScheduler`. Além disso, configurar `MaxHeight="560"` e `ScrollViewer` no diálogo com largura de 520px para não estourar em resoluções menores do launcher (1024x768).

---

### PA-01-03 · C — Parser / Edge Case · 🟢 Menor ✅ Resolvido

**Problema:**  
Linhas iniciadas com `**` podem ser escritas como `**Título da Atualização**` ou `**Título da Atualização`. Se apenas o prefixo for verificado, os `**` finais ficariam visíveis. Além disso, linhas vazias consecutivas poderiam gerar altura desproporcional.

**Resolução:**  
No parser de linha:
- Se iniciar com `**`: fazer `TrimStart('*').TrimEnd('*').Trim()`.
- Se iniciar com `*`, `+` ou `-`: remover o primeiro caractere indicador e fazer `Trim()`.
- Linhas vazias viram um item separador com altura fixa de 8px e sem conteúdo textual ou ícone visível.

---

### PA-01-04 · C — Ordenação · 🟢 Menor ✅ Resolvido

**Problema:**  
O requisito estipula: *"toda novidade deve ficar ao topo do modal e as mais antigas abaixo, ou seja, em ordem decrescente"*. Se o operador por engano adicionar novas versões no fim do array no JSON, o modal poderia exibir na ordem errada.

**Resolução:**  
Ao carregar a lista de releases no `UpdateNotesDialogViewModel`:
Se os itens possuírem versões parseáveis (SemVer) ou datas válidas, verificar se estão em ordem decrescente. Caso contrário, respeitar a ordem declarada, mas fornecendo documentação e convenção clara de que os itens no topo são as novidades.
