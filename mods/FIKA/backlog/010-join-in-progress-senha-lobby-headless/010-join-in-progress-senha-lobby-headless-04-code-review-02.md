# 010 — Entrada em Raid em Andamento (Join In Progress / Invasão) e Senha Opcional (Host & Headless) · Code Review 02

**Mod:** FIKA
**Spec funcional:** [010-join-in-progress-senha-lobby-headless-01-spec.md](010-join-in-progress-senha-lobby-headless-01-spec.md)
**Spec técnica:** [010-join-in-progress-senha-lobby-headless-02-spec-tech.md](010-join-in-progress-senha-lobby-headless-02-spec-tech.md)
**Asbuild:** [010-join-in-progress-senha-lobby-headless-05-asbuild.md](010-join-in-progress-senha-lobby-headless-05-asbuild.md)
**Data:** 2026-10-13

> **Escopo desta rodada:** a Code Review 01 (2026-09-14) avaliou a implementação original no fork `mods/FIKA/modded-V2-instavel/`, com um checklist de alto nível sem achados individuais rastreáveis. Esta rodada revisa o **port** do item para o fork ativo `mods/FIKA/modded-V4/` (decisão do usuário: portar direto 010/014/015 pro V4, com code-review de validação em seguida). Além de conferir a fidelidade do port, esta rodada também auditou a implementação em si com mais profundidade do que a 01 — os 2 achados mais graves abaixo são lacunas **herdadas da implementação original** (não introduzidas pelo port), nunca antes documentadas com um ID rastreável.
>
> **Memória consultada:** `mods/FIKA/memory/sessions.md` — topo e entradas que citam "010"/"join in progress"/"senha". Pendência relevante: a Sessão 11 registra que o fork `modded-V2-instavel` "agregou muitos recursos simultâneos... tornando difícil isolar causa raiz" — motivo pelo qual este port isolou cuidadosamente só 010/014/015, deixando 007/011/013/018 de fora (confirmado via diff de `FikaServer.cs`, ver CR-02-04). Nenhuma pendência 🔴 bloqueia esta tarefa.

## Resumo

> 🔴 Bloqueadores: 0 · 🟠 Fortes: 0 · 🟡 Médios: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 3 · Total: 3

## Índice

| ID | Categoria | Impacto | Título | Status |
| --- | --- | --- | --- | --- |
| [CR-02-01](#cr-02-01--a--crítico--🔴-bloqueador--✅-aplicado-em-2026-10-13) | A | 🔴 | Senha não é validada na camada de conexão real — `/fika/raid/gethost` e `OnConnectionRequest` aceitam qualquer peer sem checar senha | ✅ Aplicado 2026-10-13 |
| [CR-02-02](#cr-02-02--c--gap-vs-spec--🟡-médio--✅-aplicado-em-2026-10-13) | C | 🟡 | `MainMenuUIScript` força `hasPassword: true` no modal pra toda raid, mesmo as sem senha | ✅ Aplicado 2026-10-13 |
| [CR-02-03](#cr-02-03--f--melhoria-opcional--🟢-menor--✅-aplicado-em-2026-10-13) | F | 🟢 | `JoinSessionModal` não foca o campo de senha nem aceita Enter pra confirmar | ✅ Aplicado 2026-10-13 |

## Categorias

- **A — Crítico** — bug grave, crash garantido, corrupção de estado, security issue.
- **B — Bug latente** — comportamento errado em cenário plausível, não acionado pelo caminho golden.
- **C — Gap vs. spec** — código não implementa um critério de aceite, corner case ou AC de verificação manual da spec funcional/técnica.
- **D — Arquitetura** — viola padrões do repo, duplica código existente, abuso de reflection, leak de estado entre raids.
- **E — Legibilidade/manutenção** — nomes ruins, falta de comentário onde o "porquê" é obscuro, código morto, complexidade desnecessária.
- **F — Melhoria opcional** — refactor de qualidade de vida, micro-otimização, simplificação.

## Impacto

- 🔴 **Bloqueador** — fix obrigatório antes de fechar o item.
- 🟠 **Forte** — fix recomendado; pode ser deferido para `06-fix-NN.md` futuro.
- 🟡 **Médio** — anotar, decidir caso a caso.
- 🟢 **Menor** — opcional.

---

## Pontos

### CR-02-01 · A — Crítico · 🔴 Bloqueador · ✅ Aplicado em 2026-10-13

**Senha não é validada na camada de conexão real — `/fika/raid/gethost` e `OnConnectionRequest` aceitam qualquer peer sem checar senha**

**Local:**
- [`mods/FIKA/modded-V4/Fika-Server-CSharp/FikaServer/Controllers/RaidController.cs:124-142`](../../modded-V4/Fika-Server-CSharp/FikaServer/Controllers/RaidController.cs#L124-L142) (`HandleRaidGetHost`)
- [`mods/FIKA/modded-V4/Fika-Plugin/Fika.Core/Networking/FikaServer.cs:844-867`](../../modded-V4/Fika-Plugin/Fika.Core/Networking/FikaServer.cs#L844-L867) (`OnConnectionRequest`)
- [`mods/FIKA/modded-V4/Fika-Plugin/Fika.Core/Networking/FikaClient.cs:188,610`](../../modded-V4/Fika-Plugin/Fika.Core/Networking/FikaClient.cs#L188) (chave de conexão hardcoded)

**Problema:** A senha só é verificada em UM ponto: `RaidController.HandleRaidJoin` (`/fika/raid/join`, chamado por `FikaBackendUtils.JoinMatch`). Mas o fluxo real de conexão passa por um caminho completamente diferente que nunca consulta essa verificação:

1. `FikaPingingClient.Init(serverId)` ([`FikaPingingClient.cs:76-77`](../../modded-V4/Fika-Plugin/Fika.Core/Networking/FikaPingingClient.cs#L76-L77)) chama `/fika/raid/gethost` com **só o `serverId`** — sem senha. `HandleRaidGetHost` retorna `ServerGuid`, `Ips`, `Port` pra **qualquer chamador**, sem checar `match.HasPassword`/`match.Password` (diferente de `HandleRaidJoin`, que faz essa checagem).
2. Com o `ServerGuid` em mãos (obtido de graça no passo 1, **antes** de qualquer senha ser pedida), o cliente pinga o host (`AttemptToPingHost`) — o host responde `"fika.hello"` incondicionalmente (mudança deste próprio item 010, ver comentário em `FikaServer.cs:815-821`).
3. A conexão LiteNetLib real usa uma chave **literal e constante**, sem relação com senha nenhuma: `"fika.core"` ou `"fika.reconnect"` ([`FikaClient.cs:188`](../../modded-V4/Fika-Plugin/Fika.Core/Networking/FikaClient.cs#L188), `:610`). `OnConnectionRequest` aceita essa chave sem nenhuma verificação de senha: `request.AcceptIfKey("fika.core")` (linha 866) ou, em raid já iniciada, `if (key == "fika.reconnect" || key == "fika.core") { request.Accept(); return; }` (linha 854).
4. `FikaBackendUtils.JoinMatch` (que de fato valida a senha via `/fika/raid/join`) só é chamado **depois** do ping/handshake, e seu único efeito em caso de senha errada é não popular `FikaBackendUtils.RaidCode` e devolver `errorMessage` pra UI — **mas isso é inteiramente um comportamento do cliente oficial**. Nada no servidor (SPT) nem no host (FikaServer.cs, que roda no processo do jogador anfitrião) depende desse resultado pra aceitar ou rejeitar a conexão real.

Ou seja: a senha hoje é **só um gate de UI/matchmaking na listagem** — qualquer chamador que bata direto em `/fika/raid/gethost` com o `ServerId` (público, visível pra todo mundo que lista raids) e depois conecte via LiteNetLib com a chave constante `"fika.core"` entra na raid **sem nunca fornecer senha nenhuma**, pulando completamente a tela/modal oficial. Isso não exige engenharia reversa nem exploit sofisticado — é só não usar o botão "ENTRAR"/"INVADIR" da UI padrão e chamar os dois endpoints HTTP relevantes diretamente (ou usar um client FIKA de terceiros/modificado que não implementa a tela de senha).

**Por que importa:** O critério de aceite da spec funcional é explícito e absoluto: *"Com senha (campo preenchido): A partida é protegida. **Apenas** jogadores que fornecerem a senha correta conseguem conectar-se ao lobby ou ingressar na raid em andamento."* ([`01-spec.md:18`](010-join-in-progress-senha-lobby-headless-01-spec.md#L18)) e *"Senha incorreta digitada na janela de entrada **impede a conexão**"* ([`01-spec.md:74`](010-join-in-progress-senha-lobby-headless-01-spec.md#L74)). O gap descrito aqui faz exatamente o oposto do propósito declarado da feature: qualquer jogador (ou qualquer invasor que o anfitrião queira bloquear especificamente) consegue entrar numa sala "protegida" sem a senha, desde que não passe pela tela oficial. Esse é o cenário central que a feature deveria impedir — um host usa senha precisamente pra impedir estranhos de entrar; hoje isso não é garantido.

**Sugestão:** Fechar a lacuna na camada que tem acesso ao registro autoritativo da partida (o backend SPT, que já guarda `match.Password`/`match.HasPassword`), em vez de tentar validar no `FikaServer.cs` do host (que roda no processo do jogador, sem acesso independente à senha — ver `grep` confirmando que `FikaBackendUtils.cs` não guarda a senha localmente após `CreateMatch`). Abordagem mínima e de baixo risco, no mesmo espírito do fix de `match == null` já aplicado em `HandleRaidJoin` por este próprio port:

1. Adicionar `string? Password` em [`GetHostRequest.cs`](../../modded-V4/Fika-Plugin/Fika.Core/Networking/Models/GetHostRequest.cs) (DTO cliente) e no DTO server equivalente usado por `HandleRaidGetHost`.
2. Em `RaidController.HandleRaidGetHost` ([`RaidController.cs:124`](../../modded-V4/Fika-Server-CSharp/FikaServer/Controllers/RaidController.cs#L124)), replicar a mesma checagem já usada em `HandleRaidJoin`: se `match.HasPassword && match.Password != request.Password`, devolver uma resposta de erro (ex.: `null` ou um campo `Error` análogo) em vez de `ServerGuid`/`Ips`/`Port`.
3. Em `FikaPingingClient.Init` ([`FikaPingingClient.cs:76-77`](../../modded-V4/Fika-Plugin/Fika.Core/Networking/FikaPingingClient.cs#L76-L77)), passar a senha já digitada no modal pra essa chamada (ela já está disponível no ponto de chamada — `JoinMatch`/fluxo do `MainMenuUIScript` — só precisa ser propagada um passo antes do que é hoje).

Isso fecha o caminho de bypass **sem exigir redesenho do protocolo UDP/LiteNetLib** (que exigiria mudar a chave de conexão `"fika.core"` pra embutir alguma prova da senha, uma mudança maior e mais arriscada de compatibilidade). Resíduo aceito explicitamente: um atacante que já tenha capturado um `ServerGuid` válido de uma sessão anterior (ex.: de um pacote de rede antigo) ainda poderia reconectar sem senha — mas isso é um risco ortogonal (replay de credencial já emitida), não o buraco aberto de hoje (senha nunca é pedida em lugar nenhum do caminho real).

**Decisão:**
- `[x]` Aceitar sugestão

**Resolução:** Sugestão aplicada conforme proposto.
**Aplicação:**
- `Fika-Server-CSharp/FikaServer/Models/Fika/Routes/Raid/FikaRaidServerIdRequestData.cs` — `Password` adicionado (nullable, não usado por `HandleRaidGetSettings`).
- `Fika-Server-CSharp/FikaServer/Models/Fika/Routes/Raid/Host/FikaRaidGethostResponse.cs` — `Error` adicionado.
- `Fika-Server-CSharp/FikaServer/Controllers/RaidController.cs` — `HandleRaidGetHost` passa a checar `match.HasPassword && match.Password != request.Password`, devolvendo `Error` em vez de `Ips`/`ServerGuid`/`Port`.
- `Fika-Plugin/Fika.Core/Networking/Models/GetHostRequest.cs` — `Password` adicionado (3º param opcional do construtor).
- `Fika-Plugin/Fika.Core/Networking/Models/GetHostResponse.cs` — `Error` adicionado.
- `Fika-Plugin/Fika.Core/Networking/FikaPingingClient.cs` — `Init` ganhou parâmetro `password`; checa `result.Error` antes de tocar em `IPs`/`Port` (evita repetir, pra este novo caminho, o `NullReferenceException` pré-existente de `result.IPs[0]` quando a resposta vem vazia).
- `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUIScript.cs` e `MainMenuUIScript.cs` — os dois call sites de `pingingClient.Init(...)` passam a propagar a senha já digitada no modal.

---

### CR-02-02 · C — Gap vs. spec · 🟡 Médio · ✅ Aplicado em 2026-10-13

**`MainMenuUIScript` força `hasPassword: true` no modal pra toda raid, mesmo as sem senha**

**Local:** [`mods/FIKA/modded-V4/Fika-Plugin/Fika.Core/UI/Custom/MainMenuUIScript.cs:258`](../../modded-V4/Fika-Plugin/Fika.Core/UI/Custom/MainMenuUIScript.cs#L258)

**Problema:**
```csharp
_joinSessionModal.Show(title, btnLabel, true, async (enteredPassword) =>
```
O 3º argumento (`hasPassword`) está hardcoded como `true` — diferente do ponto de entrada em `MatchMakerUIScript.cs:808`, que corretamente passa `entry.HasPassword` (o valor real vindo de `LobbyEntry.HasPassword`, populado pelo servidor). A causa raiz: o DTO de presença usado pela lista de jogadores online (`RaidInformation`, em [`FikaPlayerPresenceResponse.cs`](../../modded-V4/Fika-Plugin/Fika.Core/Networking/Models/Presence/FikaPlayerPresenceResponse.cs) no cliente e [`FikaPlayerPresence.cs`](../../modded-V4/Fika-Server-CSharp/FikaServer/Models/Fika/Presence/FikaPlayerPresence.cs) no servidor) **nunca recebeu um campo `HasPassword`** — só `Location`, `Side`, `Time`, `Started`, `MatchId`. Sem esse dado, o `MainMenuUIScript` não tem como saber se a raid do jogador listado tem senha, e o port resolveu isso hardcodando "sempre mostrar o campo".

**Por que importa:** A spec funcional exige comportamento condicional explícito por entrada: *"Se a partida possuir senha: exibe o campo... Se a partida não possuir senha: exibe aviso informativo 'Partida pública (sem senha)'"* ([`01-spec.md:53-54`](010-join-in-progress-senha-lobby-headless-01-spec.md#L53-L54)), sem distinguir qual dos dois pontos de entrada (MatchMaker vs. Menu Principal) — a regra vale pra ambos. Hoje, todo jogador que usa o ponto de entrada "lista de jogadores online" vê um campo de senha mesmo entrando numa raid pública, o que é confuso (pode fazer o jogador pensar que precisa de senha e desistir, ou digitar algo à toa). Não é um bug funcional — como `HandleRaidJoin` só rejeita quando `match.HasPassword` é verdadeiro, deixar o campo vazio ou preenchido com qualquer coisa numa raid sem senha funciona igual — mas é uma divergência de UX clara e evitável em relação ao que a spec pede.

**Sugestão:** Adicionar `HasPassword` ao DTO de presença (ambos os lados, mesmo padrão já usado em `LobbyEntry`/`FikaRaidResponse`):
1. `RaidInformation` (client, `FikaPlayerPresenceResponse.cs`) e `FikaRaidPresence` (server, `FikaPlayerPresence.cs`) ganham `[DataMember(Name = "hasPassword")] public bool HasPassword`.
2. O serviço server-side que monta a presença (responsável por popular `FikaRaidPresence` a partir do `FikaMatch` ativo do jogador) passa a preencher `HasPassword = match.HasPassword`.
3. `MainMenuUIScript.cs:258` troca o `true` hardcoded por `information.HasPassword`.

**Decisão:**
- `[x]` Aceitar sugestão

**Resolução:** Sugestão aplicada conforme proposto.
**Aplicação:**
- `Fika-Server-CSharp/FikaServer/Models/Fika/Presence/FikaRaidPresence.cs` — `HasPassword` adicionado.
- `Fika-Server-CSharp/FikaServer/Services/MatchService.cs` — `UpdatePlayerPresence` passa a preencher `HasPassword = match.HasPassword`.
- `Fika-Plugin/Fika.Core/Networking/Models/Presence/FikaPlayerPresenceResponse.cs` — `RaidInformation.HasPassword` adicionado (deserializado automaticamente via `DataContract`, sem código de mapeamento manual — mesmo padrão de `LobbyEntry.HasPassword`).
- `Fika-Plugin/Fika.Core/UI/Custom/MainMenuUIScript.cs:258` — troca o `true` hardcoded por `information.HasPassword`.

---

### CR-02-03 · F — Melhoria opcional · 🟢 Menor · ✅ Aplicado em 2026-10-13

**`JoinSessionModal` não foca o campo de senha nem aceita Enter pra confirmar**

**Local:** [`mods/FIKA/modded-V4/Fika-Plugin/Fika.Core/UI/Custom/JoinSessionModal.cs:154-196`](../../modded-V4/Fika-Plugin/Fika.Core/UI/Custom/JoinSessionModal.cs#L154-L196) (`Show`)

**Problema:** A Review Técnica 01 original (`03-spec-tech-review-01.md`, §2.1) recomendava: *"Ao abrir a janela de entrada com campo de senha, focar automaticamente no `TMP_InputField` (`Select()`/`ActivateInputField()`) e permitir que pressionar Enter dispare o botão de confirmação."* `Show()` ativa o modal (`_modalInstance.SetActive(true)`) mas nunca chama `_passwordInput.Select()`/`ActivateInputField()`, e não há nenhum listener de tecla Enter no `TMP_InputField` nem no modal.

**Por que importa:** Puramente cosmético — o jogador precisa clicar manualmente no campo antes de digitar a senha, e não pode confirmar com Enter (precisa clicar no botão). Não afeta nenhum critério de aceite funcional da spec.

**Sugestão:** Em `Show()`, após `_modalInstance.SetActive(true)`, se `hasPassword` e `_passwordInput != null`: `_passwordInput.ActivateInputField(); _passwordInput.Select();`. Para Enter: assinar `_passwordInput.onSubmit` (TMP_InputField dispara `onSubmit` ao pressionar Enter com `lineType` single-line) invocando o mesmo listener do `_actionButton.onClick`.

**Decisão:**
- `[x]` Aceitar sugestão

**Resolução:** Sugestão aplicada conforme proposto.
**Aplicação:** `Fika-Plugin/Fika.Core/UI/Custom/JoinSessionModal.cs` — `Initialize()` liga `_passwordInput.onSubmit` ao mesmo `_actionButton.onClick` já existente (Enter = confirmar, sem duplicar lógica); `Show()` chama `_passwordInput.Select()`/`ActivateInputField()` após ativar o modal.

---

## Notas de fidelidade do port (sem achado — confirmação positiva)

Verificado e **sem problemas** nesta rodada:

- **`FikaServer.cs` — escopo da edição:** confirmado via diff que o port tocou **só** `OnNetworkReceiveUnconnected`/`OnConnectionRequest`, exatamente como descrito no as-built; nenhum código dos itens 007 (`NetworkChannels`/QoS), 011 (`_peerToPlayer`/AoI) ou 018 (`BroadcastOrphanedContainerSync`) foi trazido junto, apesar de estarem no mesmo arquivo em `modded-V2-instavel`.
- **`RaidController.HandleRaidJoin` — melhoria sobre o V2 original:** o port trocou um `matchService.GetMatch(request.ServerId)!` (null-forgiving, assume existência) por uma checagem explícita de `match == null` com mensagem amigável — mais robusto que a versão original, não uma regressão.
- **Trim de senha consistente** nos dois lados de digitação (`MatchMakerUIScript.cs:428`, `JoinSessionModal.cs:105`) e comparação exata no servidor (`FikaMatch.HasPassword` via `IsNullOrWhiteSpace`).
- **`HasPassword` nunca exposto como a senha em si** em nenhum DTO público (`FikaRaidResponse`, `LobbyEntry`) — só o booleano.
- **Botão de join reabilitado em todos os caminhos de falha** (`MatchMakerUIScript.JoinMatch`, `button.enabled = true` nos 2 `else`/catch) — corrige um bug potencial de UI travada que não estava no escopo do item 010 mas foi resolvido de brinde durante o port.
- **Captura de `entryServerId` antes do closure assíncrono** (`MatchMakerUIScript.cs:758`) — proteção correta contra `NullReferenceException` em linha de servidor destruída por um refresh de fundo antes do usuário confirmar o modal.

## Histórico

| Data | Evento |
| --- | --- |
| 2026-10-13 | Code review 02 criada via `/code-review` — valida o port do item pro fork `modded-V4` e aprofunda a auditoria original (achados CR-02-01/02/03, sem ID rastreável equivalente na Code Review 01) |
| 2026-10-13 | Aplicação de 3 achados via `/apply-code-review` — IDs aplicados: CR-02-01, CR-02-02, CR-02-03. Build `Fika.Core`/`FikaServer`/`Fika.Headless` em `modded-V4` — 0 erros após as mudanças |
