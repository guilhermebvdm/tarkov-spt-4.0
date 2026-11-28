# 001 — Medidor de desempenho da IA dos bots · Review Técnica 01

**Mod:** TRL-BotMeter
**Spec técnica revisada:** [001-medidor-desempenho-ia-bots-02-spec-tech.md](001-medidor-desempenho-ia-bots-02-spec-tech.md)
**Data:** 2026-10-30

> Análise crítica da spec técnica. Cada ponto recebe um ID `PA-01-MM` (review 01, ponto MM). Resolver até zerar bloqueadores antes de `/code-mod`.
> As linhas citadas como "spec:NNNN" são linhas do arquivo `…-02-spec-tech.md`.

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 12 · Total: 12

**O que foi conferido e está certo** (não vira ponto):

- Os 49 links da §2 e os 21 comentários `// ref:` dos stubs batem com o dump, o BigBrain e o SAIN do repositório.
- O FIKA do fork `modded-V4-teste-sync` confere: `IsInvasion` e `IsReconnect` são zerados em `FikaBackendUtils.cs:121-122`, então não "grudam" entre raids.
- Os rótulos de deofuscação conferem (`GClass628 → BotsGlobalStaistics`, `GClass494 → BotMoverImpostor` na tabela).
- `GClass494.method_21` chama `SetPlayerToNavMesh` (`GClass494.cs:171`, dentro de `method_21`, que começa em `:103`).
- O GUID do SAIN é `me.sol.sain` (`AssemblyInfoClass.cs:25`).
- `BotsClass.UpdateByUnity` é disparado pelo `BaseLocalGame.Update()` (`EFT/BaseLocalGame-1.cs:529`), isto é, na fase `Update`, antes do `LateUpdate` do `FrameLoop`. A ordem do §6 está correta.
- Sem vazamento: `Session.Current` é solto no `End`, o `FileSink` encerra a thread no `Dispose`, o cache `Type → slot` é limitado e o `GameObject` é criado uma única vez.
- `GameWorld.OnDestroy` (`GameWorld.cs:2111`) é um método vazio na base. Isso é irrelevante para o patch, mas explica por que o `Singleton<GameWorld>` é solto em `TarkovApplication.cs`. O `End("world_gone")` do `FrameLoop` pode vir antes do `End("destroy")`, e isso é inofensivo porque o `End` é idempotente.

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| PA-01-01 | C — Erro de lógica | 🔴 Bloqueador | `Session.End` e `RollWindow` se chamam em laço quando a gravação falha (estouro de pilha) | ✅ Resolvido |
| PA-01-02 | C — Erro de lógica | 🔴 Bloqueador | O tempo do frame é o do frame anterior; o sistema dominante do pico sai errado | ✅ Resolvido |
| PA-01-03 | A — Gap | 🔴 Bloqueador | Critério "custo dos jogadores remotos no cliente" sem nenhum ponto de medição | ✅ Resolvido |
| PA-01-04 | B — Edge case | 🟡 Importante | Fase `c` nunca termina se a sessão abrir depois do `OnGameStarted` | ✅ Resolvido |
| PA-01-05 | B — Edge case | 🟡 Importante | Travadas do carregamento gastam o orçamento de picos do início | ✅ Resolvido |
| PA-01-06 | C — Erro de lógica | 🟡 Importante | A regra de continuação na reconexão quase nunca dispara | ✅ Resolvido |
| PA-01-07 | C — Erro de lógica | 🟡 Importante | O modo leve vale só para a sessão, mas os ganchos ficam removidos | ✅ Resolvido |
| PA-01-08 | A — Gap | 🟡 Importante | Meta de 0,1 ms sem calibração honesta nem teste de aceite coerente | ✅ Resolvido |
| PA-01-09 | B — Edge case | 🟡 Importante | Headless: `Application.isFocused` pode descartar todos os frames | ✅ Resolvido |
| PA-01-10 | A — Gap | 🟡 Importante | Ganchos de ciclo de vida e de camada sem `try/catch` | ✅ Resolvido |
| PA-01-11 | A — Gap | 🟡 Importante | "Saída antes de carregar" deixa arquivo sem dados; "entrada no meio da raid" sem o instante | ✅ Resolvido |
| PA-01-12 | A — Gap | 🟢 Menor | Pequenos ajustes (retenção, código morto, testes da sessão) | ✅ Resolvido |

## Categorias

- **A — Gaps de Especificação:** informações ausentes que ambiguam a implementação
- **B — Edge Cases:** cenários válidos não cobertos
- **C — Erros de Lógica:** pressupostos errados, contradições, código incompatível com SPT 4.0+

## Impacto

- 🔴 **Bloqueador** — impede implementar ou causa bug/crash garantido
- 🟡 **Importante** — pode causar comportamento errado em cenário relevante
- 🟢 **Menor** — qualidade/clareza, não bloqueia

---

## Pontos

### PA-01-01 · C — Erro de lógica · 🔴 Bloqueador

**✅ Resolvido em 2026-10-30 — `Session.End` e `RollWindow` se chamam em laço quando a gravação falha (estouro de pilha)**

**Problema:** No final de `RollWindow` (spec:1189-1194) há `if (_sink.Failed) { ...; End("sink_failed"); }`. O `End` (spec:1197-1204) começa com `if (_ended) return;` e chama `RollWindow(now)` **antes** de marcar `_ended = true`. Em `RollWindow` o único retorno antecipado é `_truncated || (_w.Frames == 0 && _w.UnfocusedFrames == 0)` (spec:1150), e `RollWindow` não zera `_w.Frames` (quem zera é o chamador, depois). Logo, com o sink em falha: `RollWindow` → `End` → `RollWindow` → `End` → … sem fim. Vale para os dois caminhos de entrada: `CloseFrame → RollWindow` e `End("destroy") → RollWindow`.

**Por que importa:** `StackOverflowException` no Mono do Unity não é capturável e derruba o processo do jogo. O gatilho é justamente o cenário que a spec funcional manda tratar com "o jogo segue normal e o medidor se desliga" (disco cheio, sem permissão, arquivo apagado). Os 33 testes não pegam isso: cobrem só `Probe`, `LogHistogram`, `LineBuilder`, `FileSink` e `Retention`, e `Session` não foi executada (depende de tipos do Unity).

**Sugestão:** Quebrar o ciclo, sem chamar `End` de dentro do `RollWindow`:
1. Em `RollWindow`, trocar o bloco `if (_sink.Failed) {... End(...)}` por apenas `if (_sink.Failed) _failedFlag = true;` (campo `bool _failedFlag`).
2. Em `CloseFrame`, depois do `RollWindow` normal (no ponto de fim de janela, spec:1094-1098) e também depois do `RollWindow` do `OnGameStarted`/troca de fase, checar: `if (_failedFlag) { MeterConfig.SelfDisabled = true; BotMeterPlugin.Log.LogWarning("write failed, meter disabled for this session"); End("sink_failed"); return; }`.
3. No `End`, marcar `_ended = true` **depois** do `RollWindow` e da linha final, como hoje, mas garantir que `RollWindow` nunca chame `End` (passo 1). Acrescentar um campo `_ending` para o caso de `End` ser chamado de dentro de si por outro caminho: `if (_ended || _ending) return; _ending = true;`.
4. Acrescentar ao checklist §8 uma verificação in-game: apagar/travar o arquivo da raid no meio (por exemplo, abrir com exclusividade em outro programa não funciona porque `FileShare.Read`; usar disco quase cheio ou remover permissão de escrita da pasta) e confirmar que o jogo segue e o log mostra a linha de desligamento.
5. Acrescentar um teste que exercite a falha do sink: extrair de `Session` a lógica de "fim de janela + falha" para uma classe pura (`SessionCore`, ver PA-01-12) ou ao menos testar `FileSink` com um sink que falha e confirmar `Failed == true` e que nada recursivo é chamado.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** `RollWindow` não chama mais `End`; o `CloseFrame` e o `OnGameStarted` conferem `CheckSinkFailure()` depois de cada janela, e o `End` é protegido por `_ending` (spec técnica 5.9). O `FileSink` ganhou um construtor para fluxo de teste e passou a ter teste de falha (fluxo que falha: `Failed` fica verdadeiro, a linha seguinte é descartada e contada, o `Dispose` não trava; 5.17). A `Session` em si segue conferida por leitura e pelo item de falha de gravação do checklist in-game (§8).

---

### PA-01-02 · C — Erro de lógica · 🔴 Bloqueador

**✅ Resolvido em 2026-10-30 — O tempo do frame é o do frame anterior; o sistema dominante do pico sai errado**

**Problema:** `CloseFrame` usa `float frameMs = Time.unscaledDeltaTime * 1000f;` (spec:1032; também no §6). Em um `LateUpdate` do frame N, `Time.unscaledDeltaTime` é o intervalo entre o início do frame N-1 e o início do frame N, isto é, a duração do frame **N-1**. Já os acumuladores do `Probe` (`SelfTicks`, `Calls`) cobrem o intervalo entre o `ResetFrame` do último `LateUpdate` (frame N-1) e o `LateUpdate` atual (frame N): a renderização do N-1 mais o `Update` do N. O laço do cérebro roda no `Update` (`BaseLocalGame-1.cs:529` dispara `UpdateByUnity`), então uma travada de 120 ms do cérebro no `Update` do frame N-1 é consumida e zerada no `CloseFrame` do N-1, onde `frameMs` ainda mostra o frame N-2 (normal). No `CloseFrame` do N, `frameMs` ≈ 120 ms, mas `SelfTicks` já é do `Update` do N (normal).

**Por que importa:** Isso derruba o objetivo principal do mod ("saber por que trava"):
- `OnSpike` calcula `domName = dom >= 0 && domMs >= frameMs * 0.5 ? Sys.Names[dom] : "other"` (spec:1125): quase todo pico causado pelo cérebro, SAIN ou caminho sai como `"other"`.
- A janela fica inconsistente: `Self[brain].Max` pode ser maior que `Frame.Max`, e o `FrameRing` guarda `frameMs` de um frame com tempos de sistema de outro (spec:1081, `_ring.Push(now, frameMs)`).
- O critério de aceite "sistema dominante" e o detalhe de 5 s do pico ficam enganosos, sem ninguém perceber olhando o arquivo.

**Sugestão:** Medir o frame na mesma base de tempo do `Probe`: guardar `double _prevCloseT` e usar `frameMs = (float)((now - _prevCloseT) * 1000.0)`, atualizando `_prevCloseT = now` em **toda** chamada do `CloseFrame` (inclusive no ramo sem foco, que hoje retorna antes) e ignorando o primeiro frame da sessão (`_prevCloseT < 0`). O intervalo entre dois `LateUpdate` consecutivos (ordem 32000, o último) cobre exatamente o que o `Probe` acumulou. Trocar `Time.unscaledDeltaTime` no §6 e no stub 5.9. Acrescentar ao checklist in-game: "em nenhuma janela `self` máximo de um sistema passa do `frame` máximo" e "o pico provocado (carga artificial no cérebro, por exemplo com muitos bots) aponta o sistema certo em `dom`".

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** O tempo do frame passou a ser o intervalo entre fechamentos (`SessionPacer.FrameMs`, 5.9a); o primeiro frame e o primeiro depois de perder o foco são ignorados; `Time.unscaledDeltaTime` saiu (§1, "Tempo do frame", e §6). Testado em 5.17; a conferência in-game (`self` máximo não passa do `frame` máximo; pico provocado aponta o sistema certo) está no checklist §8.

---

### PA-01-03 · A — Gap · 🔴 Bloqueador

**✅ Resolvido em 2026-10-30 — Critério "custo dos jogadores remotos no cliente" sem nenhum ponto de medição**

**Problema:** A spec funcional exige, no comportamento 5 e no critério Fika, que o cliente do FIKA "meça também o custo dos jogadores remotos (inclusive os bots que ele só vê)" e que o arquivo traga esse custo ("confirmado no código do FIKA"). A spec técnica não tem nenhum patch para isso: a §2 só tem leituras do FIKA; o check 2 da §9 vira `N/A` com a frase "no cliente os bots são jogadores remotos e `bots.on` é 0" (spec:2174), que descreve a **ausência** de dado, não a medição pedida. No cliente o arquivo teria `bots.on:0` e `brain` zerado, e nada sobre o custo dos jogadores remotos.

**Por que importa:** O critério falha na aceitação ("jogando como host e como cliente e comparando os dois arquivos"). E o dado é relevante para a decisão do Cortex: mostra o quanto o cliente paga por bots que não simula.

**Sugestão:** Duas saídas, escolher uma:
- **(a) Medir (recomendado, custo baixo):** acrescentar o sistema `fika_remote` (`Sys.Count` 15 → 16, nome `"fika_remote"`, não pesado) com Prefix `First` + Finalizer `Last` por reflexão em `Fika.Core.Main.Players.ObservedPlayer.ManualUpdate` (`ObservedPlayer.cs:1722`, o `Update` lógico: `method_13`, `_cullingHandler.ManualUpdate`, estados) e `ObservedPlayer.LateUpdate` (`:1624`, passe visual `ObservedVisualPass`, `PropUpdate`). Resolvido por `AccessTools.TypeByName` + `DeclaredMethod`; ausente, entra em `patch_missing` (padrão dos outros alvos). Cada método tem uma única declaração na classe `sealed`; conferir antes com `bash scripts/il-index.sh overrides` que nada mais os sobrescreve (a classe é `sealed`, então só a base `FikaPlayer` importa). Contar também, na leitura de 1 s do `BotCensus`, quantos `ObservedPlayer` vivos existem (`GameWorld.AllAlivePlayersList`, filtrando o tipo por nome, sem referência de compilação).
- **(b) Cortar:** retirar a exigência da spec funcional (comportamento 5, última frase, e o trecho do critério Fika) e registrar no Histórico que o custo remoto fica para uma versão futura.
Em qualquer caso, reescrever o check 2 da §9 sem o "N/A frágil": ou ✅ com a evidência dos patches do `fika_remote`, ou N/A citando a decisão de corte.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão (a)
- `[ ]` Aceitar sugestão (b)
- `[ ]` Caminho alternativo: _________________

**Resolução:** Opção (a), medir: sistema `fika_remote` (`ObservedPlayer.ManualUpdate` e `LateUpdate`, por reflexão, de alta frequência, sai no modo leve) e contagem `bots.remote` no censo de 1 s. Linhas novas na §2, risco de custo na §7 (estimativa de 10 a 20 µs, não medida), checklist §8 e check 2 da §9 reescrito sem o N/A frágil. Spec funcional atualizada (contagem de remotos).

---

### PA-01-04 · B — Edge case · 🟡 Importante

**✅ Resolvido em 2026-10-30 — Fase `c` nunca termina se a sessão abrir depois do `OnGameStarted`**

**Problema:** `Session` nasce com `_phase = 'c'` (spec:865) e só passa para `i` no `OnGameStarted()` (spec:1016-1024), chamado pelo postfix `PostGameStarted` (`Session.Current?.OnGameStarted()`, spec:1750). Se a sessão abrir **depois** de o jogo já ter chamado `OnGameStarted`, o evento não volta. Casos reais previstos na própria spec: (1) o jogador desliga e religa `Enable Meter` no F12 no meio da raid (§3: "a sessão recomeça no próximo frame"); (2) entrada no meio da raid / reconexão, se o mundo existir depois do evento; (3) outro postfix do `OnGameStarted` lançar exceção antes do nosso (o nosso é `Priority.Last`).

**Por que importa:** A sessão fica a raid inteira na fase `c` com janelas de 1 s. São ~3600 linhas por hora (≈ 0,4 a 2 KB cada), então o teto rígido de 2 MB estoura em poucos minutos (`trunc:1`) e o arquivo vira inútil. Também rotula como "carregando" uma raid em regime.

**Sugestão:** Guardar o fato em um estático independente da sessão: em `Hooks.PostGameStarted`, gravar `Session.StartedWorld = Singleton<GameWorld>.Instance` (referência fraca ou apenas o `GetInstanceID()` inteiro, sem segurar o objeto) e o instante `Time.realtimeSinceStartupAsDouble`. Em `Session.TryBegin`: se `StartedWorld` for o mesmo mundo, abrir a sessão direto em `i` (se faz menos de 60 s) ou `r`, e gravar no cabeçalho `"midraid":1` e `"since_start_s":<segundos desde o OnGameStarted>`. Como rede de segurança, se `_phase == 'c'` por mais de 10 minutos, passar para `r`. Registrar o `midraid` também resolve o "entrada no meio da raid" (PA-01-11).

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** `Session.NoteGameStarted` guarda o mundo e o instante do `OnGameStarted` mesmo sem sessão aberta; `TryBegin` abre em `i` ou `r` quando o aviso já passou e grava `midraid` e `since_start_s`; rede de segurança de 10 min no `SessionPacer` (5.9 e 5.9a). Testado em 5.17; verificação in-game no checklist §8 (religar o medidor no F12).

---

### PA-01-05 · B — Edge case · 🟡 Importante

**✅ Resolvido em 2026-10-30 — Travadas do carregamento gastam o orçamento de picos do início**

**Problema:** `OnSpike` permite pico quando `_phase == 'r' || _spikesStart < MaxStartSpikes` (spec:1113), e `_spikesStart` conta toda fase diferente de `r` (spec:1143), isto é, `c` e `i`. O carregamento é cheio de quadros longos (cada etapa de carga cede um frame de 100 a 500 ms). Com 1 pico a cada 5 s, os 20 picos "do início" podem acabar durante o carregamento.

**Por que importa:** A motivação do item (spec funcional, comportamento 6) é explicar a travada **depois** que a raid começa ("saberemos por que trava no começo"). Sem orçamento sobrando na fase `i`, o pico mais valioso é o que se perde. Além disso, o pico do carregamento nunca terá sistema dominante (o `Probe` só vê a IA).

**Sugestão:** Orçamento separado para `c`: `MaxLoadingSpikes = 3`, sem detalhe (`detail = false` quando `_phase == 'c'`), e manter os 20 do `MaxStartSpikes` só para `i`. Acrescentar ao resumo da janela de carregamento o campo `max_frame_ms` (já está em `frame[3]`, nada novo). Atualizar a §3 (orçamento de picos: "50 por raid, 20 no início, 3 no carregamento, 20 com detalhe").

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** `MaxLoadingSpikes = 3`, sem detalhe, e os 20 do início valem só para a fase `i` (`SessionPacer.CanSpike`, 5.9a). Testado em 5.17. §3 e spec funcional atualizadas.

---

### PA-01-06 · C — Erro de lógica · 🟡 Importante

**✅ Resolvido em 2026-10-30 — A regra de continuação na reconexão quase nunca dispara**

**Problema:** `Continuation.TryFind` rejeita o arquivo anterior quando as últimas 512 bytes contêm `"k":"e"` ("a raid anterior terminou normalmente: é outra raid", spec:1254). Mas a queda de rede, a saída para o menu e o fechamento normal do jogo passam por `GameWorld.OnDestroy` ou `OnApplicationQuit`, e ambos chamam `Session.End`, que **grava** a linha `k:"e"` (spec:1207). Só o processo morto à força (sem `OnApplicationQuit`) deixa um arquivo sem a linha final.

**Por que importa:** O caso que o usuário descreveu ("cair por rede ou jogo fechar, e ao voltar continuar o mesmo arquivo") é justamente o que a regra não cobre; na prática, cada reconexão abre um arquivo novo com `continues`. A spec funcional literal ("o último arquivo não tem linha de resumo") tem o mesmo problema; a intenção é distinguir "mesma raid" de "outra raid".

**Sugestão:** Com `join == "reconnect"` e `raid` (o `ServerGuid`) **não vazio e igual** ao do cabeçalho, ignorar a presença da linha `k:"e"`: o `ServerGuid` já identifica a raid. Manter a rejeição por `k:"e"` só quando `raid` é vazio (sem FIKA). Ao continuar sobre um arquivo que tem `e`, a linha `r` (reconexão) deve levar `"after_end":1` e o campo `reason` anterior, para a análise tratar o trecho como segmentos. Ajustar o texto do corner case "Reconexão na mesma raid" na spec funcional (hoje diz "sem linha de resumo") e acrescentar ao checklist §8 um teste de queda de rede simulada (host derruba a conexão do cliente) e outro com saída normal para o menu seguida de nova raid de outro `ServerGuid` (deve abrir arquivo novo).

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** `Continuation.TryFind` (5.9b): com o `ServerGuid` igual, a linha de fim não impede a continuação; sem identificador, impede; arquivo no teto de 2 MB não é continuado; a linha `r` leva `after_end`. Extraída para arquivo sem Unity e coberta por 11 verificações (5.17). Spec funcional ajustada (corner case de reconexão).

---

### PA-01-07 · C — Erro de lógica · 🟡 Importante

**✅ Resolvido em 2026-10-30 — O modo leve vale só para a sessão, mas os ganchos ficam removidos**

**Problema:** `Light` é propriedade da instância de `Session` (spec:872, definida em spec:1183-1187). O `PatchRegistry.EnterLightMode` remove os ganchos de alta frequência **do processo** (spec:1882-1889) e não guarda nenhum estado. Na raid seguinte, `new Session` nasce com `Light == false`; as janelas gravam `"light":0`, o cabeçalho não lista os sistemas pesados em `patch_missing` e esses sistemas simplesmente não aparecem.

**Por que importa:** A análise vai ler arquivos da segunda raid em diante como se o medidor estivesse completo, e `mover`, `path`, `vision`, `hearing`, `cover` e `layer_*` "sumiram" sem explicação, o que pode ser lido como "custo zero".

**Sugestão:** Tornar o estado do processo: `PatchRegistry.LightMode` (`static bool`, com o `Heavy` removido). `Session.Light` passa a ser `PatchRegistry.LightMode`; o cabeçalho acrescenta `"light0":0|1` e `patch_missing` inclui os rótulos dos ganchos pesados quando já estiver em modo leve (`"mover(light)"`). Registrar também no log do BepInEx uma linha quando entrar no modo leve (uma vez). Documentar que só reiniciar o jogo volta ao modo completo.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** `PatchRegistry.LightMode` e `LightRemoved` passaram a ser estado do processo; o cabeçalho de cada arquivo grava `light0` e lista os ganchos removidos em `patch_missing` com o sufixo `(light)`; uma linha única no log ao entrar no modo leve (5.16 e 5.9). Verificação in-game no checklist §8.

---

### PA-01-08 · A — Gap · 🟡 Importante

**✅ Resolvido em 2026-10-30 — Meta de 0,1 ms sem calibração honesta nem teste de aceite coerente**

**Problema:** (1) `Probe.Calibrate` mede só o par `Enter`/`Exit` em laço direto (spec:461-479). O custo real no jogo inclui o trampolim do Harmony (método dinâmico, `try/finally` por causa do Finalizer, `__state` em local) e o Mono; o próprio risco 1 da §7 admite "2 a 4 vezes, sem medição". `hook_est_ms = calls * HookNs / 1e6` (spec:1175) subestima, e a autoproteção (3 janelas acima de 0,1 ms) decide com esse número. (2) O critério de aceite da spec funcional pede "até 0,1 ms por frame na média, com 30 bots" e diz "a validar na spec técnica", mas o risco 1 conclui que a meta "provavelmente só se sustenta com poucos bots ou no modo leve". A validação prometida não foi feita: ficou como estimativa, e o critério continua como estava. (3) Medidas de métodos minúsculos (`ShallUseNow`) são dominadas pelo próprio custo do cronômetro (duas leituras de `Stopwatch.GetTimestamp` por chamada), então o `layer_*` fica inflado.

**Por que importa:** O mod vai a vários jogadores; se ele custar 0,3 ms por frame sem avisar, estraga a medição que existe para medir. E o critério de aceite não é verificável do jeito que está escrito.

**Sugestão:**
1. Calibrar com o caminho real: no `Awake`, aplicar o mesmo par `Prefix`/`Finalizer` (`Hooks.PreBrain`/`FinBrain`) em um método estático vazio da própria `TRL-BotMeter` (instância `Harmony` privada), medir 200 mil chamadas contra 200 mil chamadas do mesmo método sem patch e guardar a diferença em `HookNs`; remover o patch no fim. Isso inclui o Harmony e o Mono atual.
2. Registrar no cabeçalho `hook_ns` (valor calibrado) e, na janela, `hook_est_ms` como está; a análise corrige o `layer_*` subtraindo `n × hook_ns` por sistema (documentar a fórmula na §6).
3. Reescrever o critério de aceite na spec funcional: "o custo próprio (`meter.close` + `hook_est_ms`) fica em até 0,1 ms por frame na média **em regime**, com 30 bots, ou o modo leve entra e o arquivo registra `light:1`; o piloto decide se a meta muda". Assim o critério é verificável pelo arquivo e coerente com o risco 1.
4. No checklist §8, o item "custo próprio com 30 bots" ganha um limite explícito de decisão: se o `hook_est_ms` passar de 0,1 ms sem o modo leve, a tarefa não está concluída.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** `PatchRegistry.CalibrateHooks` mede o gancho completo (Prefix/Finalizer num método vazio, com Harmony e Mono) e o cabeçalho grava `hook_ns` e `hook_ns_raw`; critério de aceite reescrito na spec funcional (aceita o modo leve, verificável pelo arquivo); regra de decisão no checklist §8; correção do viés do `layer_*` (`n × hook_ns`) documentada no §6. A ferramenta que aplica essa correção é outro item (fora de escopo).

---

### PA-01-09 · B — Edge case · 🟡 Importante

**✅ Resolvido em 2026-10-30 — Headless: `Application.isFocused` pode descartar todos os frames**

**Problema:** `CloseFrame` retorna cedo com `if (!Application.isFocused)` (spec:1034-1039), contando só `UnfocusedFrames`. Um servidor headless (sem janela, `-batchmode`) pode reportar `isFocused == false` o tempo todo; não consegui provar isso no código do jogo (é comportamento do Unity), então fica como risco a validar. A spec funcional cobre o headless (modo, "sem placa de vídeo", crescimento entre raids). Além disso, a spec funcional trata "jogo pausado" como frame descartado, e o código só olha o foco (o EFT em raid não tem pausa, mas isso não está dito na spec).

**Por que importa:** Se o headless reportar sem foco, o arquivo do headless sai com cabeçalho e janelas vazias (`n:0`), e a medição mais importante para o Cortex (servidor, sem bots no cliente) some.

**Sugestão:** Ignorar o teste de foco quando o jogo está sem janela: `bool checkFocus = !Application.isBatchMode && SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null && FikaBridge.Mode() != "headless";` (calcular uma vez no `TryBegin`). Registrar `"focus_gate":0|1` no cabeçalho. Escrever na §7 que o EFT não tem pausa de raid (só foco), ou, se existir, citar o `arquivo.cs:linha`. Acrescentar ao checklist §8 "FIKA headless: o arquivo tem `n > 0` nas janelas".

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** O teste de foco fica desligado no headless, no batchmode e sem GPU (`focus_gate` no cabeçalho). Verificação do headless no checklist §8; a observação sobre pausa de raid virou item TODO da §7 (o EFT em raid só tem foco, a confirmar). Spec funcional ajustada.

---

### PA-01-10 · A — Gap · 🟡 Importante

**✅ Resolvido em 2026-10-30 — Ganchos de ciclo de vida e de camada sem `try/catch`**

**Problema:** A spec afirma que o medidor "nunca altera o resultado do jogo" e que falha dele "nunca derruba o jogo", e o checklist de C# da skill (item 6) pede `try/catch` em corpos de patch. Em `Hooks`, os ganchos de ciclo de vida (`PostGameStarted`, `PreWorldDestroy`, spec:1750-1752) e os de camada (`PreLayer`, `PreLogic`, que chamam `Sys.LayerSlot` com `GetType`, `Assembly.GetName` e dicionário, spec:1733-1747) não têm proteção. Uma exceção em um prefixo cancela o método original (a camada do bot deixaria de decidir) e uma exceção no postfix de `OnGameStarted` sobe até o chamador do jogo. Os pares simples (`PreBrain` etc.) só chamam `Probe.Enter`/`Exit`, que não têm caminho de exceção.

**Por que importa:** O risco é pequeno, mas o dano seria alto e silencioso (um bot sem decisão ou uma raid que não inicia por causa de um mod de medição).

**Sugestão:** Envolver em `try { ... } catch (Exception e) { Fail(e); }` os quatro ganchos `PostGameStarted`, `PreWorldDestroy`, `PreLayer` e `PreLogic`, com `static void Fail(Exception e)` que faz `MeterConfig.SelfDisabled = true; Probe.Active = false;` e loga uma vez (`Log.LogWarning`). Em `PreLayer`/`PreLogic`, devolver `__state = default` no `catch`. Registrar na §9 (check 4/6) que os pares simples ficam sem `try/catch` de propósito, por não terem caminho de exceção, para o custo no caminho quente continuar mínimo.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** `try/catch` com `Fail` nos quatro ganchos com lógica (`PostGameStarted`, `PreWorldDestroy`, `PreLayer`, `PreLogic`); os pares simples ficam sem `try/catch` por decisão registrada no comentário de `Hooks.cs` (5.15).

---

### PA-01-11 · A — Gap · 🟡 Importante

**✅ Resolvido em 2026-10-30 — "Saída antes de carregar" deixa arquivo sem dados; "entrada no meio da raid" sem o instante**

**Problema:** A spec funcional tem dois corner cases sem implementação na spec técnica: (a) "Saída do menu antes de a raid carregar: não deve restar arquivo vazio ou incompleto; arquivos sem dados são descartados"; (b) "Entrada no meio da raid: o arquivo registra que começou no meio da raid e em que instante". No código, o `TryBegin` cria o arquivo e grava o cabeçalho no primeiro frame do mundo (spec:886-934); se o mundo some antes da primeira janela, o `End` grava `k:"e"` e fecha, e o arquivo (só `h` e `e`) fica na pasta e ainda conta para a retenção de 30 arquivos. O cabeçalho tem `join` (`invasion`/`reconnect`/`none`), mas nenhum instante relativo à raid.

**Por que importa:** Arquivos vazios acumulam e empurram para fora da retenção os de raids reais; e a análise não sabe de que ponto da raid o arquivo em `invasion` começa.

**Sugestão:** (a) No `End`, se `_frames == 0` e nenhuma linha `w` foi gravada e o sink não era continuação, depois do `_sink.Dispose()` apagar o arquivo (`File.Delete` dentro de `try/catch`, ignorando falha) e logar em nível debug. (b) Cabeçalho com `"midraid":0|1` e `"since_start_s":N`, definidos como em PA-01-04 (com o `StartedWorld`). Atualizar o checklist §8: "abrir a raid e voltar ao menu antes de começar: nenhum arquivo novo restou".

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** `DiscardIfEmpty` apaga o arquivo novo que nunca saiu do carregamento ou que ficou sem janela e sem pico (arquivo continuado nunca é apagado); o cabeçalho tem `midraid` e `since_start_s` (5.9). Limitação registrada na §7: o minuto da raid no servidor não é lido, só o tempo desde o início nesta máquina.

---

### PA-01-12 · A — Gap · 🟢 Menor

**✅ Resolvido em 2026-10-30 — Pequenos ajustes (retenção, código morto, testes da sessão)**

**Problema:**
1. `Retention.Apply` roda no início da sessão, antes de criar o novo arquivo (spec:895), então a pasta fica com `Max Files + 1` arquivos (31 com o padrão).
2. `Sys.ResetOwners` (spec:343) não é chamado em lugar nenhum (só a definição aparece na spec). Ou entra no `Session.TryBegin` ou sai.
3. A lógica de `Session` e `Continuation` (fases, orçamento de picos, janelas, regra de continuação, autoproteção) não tem teste, e foi onde os pontos PA-01-01, 02, 04 e 06 apareceram. A spec diz "33 verificações" para as partes puras, mas as partes com mais regra ficam fora.
4. §7 risco 5 estima "≈ 13 KB por pico com detalhe"; no pior caso (240 FPS, último segundo frame a frame mais ~120 linhas amostradas, 16 colunas), a linha chega perto de 40 KB. O `LineBuilder` de 60 KB cobre, e o `FileSink` tem bloco de 64 KB, mas a margem é pequena e o cálculo da spec não aparece.

**Sugestão:**
1. Passar `maxFiles - 1` ao `Retention.Apply` do início da sessão, ou aplicá-la de novo no `End`.
2. Chamar `Sys.ResetOwners()` no `Session.TryBegin` (as linhas `own` são por sessão, o mapa tipo→slot não precisa mudar) ou remover o método; decidir e deixar a §5.4 coerente.
3. Extrair a parte pura da `Session` para `SessionCore` (relógio e `ISink` injetados; sem `UnityEngine`) e cobrir no `tests/Program.cs`: troca de fase, orçamento de picos (incluindo o de carregamento do PA-01-05), `RollWindow` com sink em falha (PA-01-01), teto de 2 MB, e `Continuation.TryFind` com arquivos de exemplo (com e sem `e`, outro mapa, outro `raid`, mais de 30 min).
4. Registrar na §7 o cálculo do tamanho do pico (`linhas × colunas × bytes`) e o pior caso, e manter o fallback `detail = false` já existente (spec:1128-1139).

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** (1) `Retention.Apply` recebe `Max Files - 1`; (2) `Sys.ResetOwners` é chamado no `TryBegin`; (3) `SessionPacer` e `Continuation` foram extraídos e têm testes (72 verificações no total); (4) o cálculo do pior caso do pico ficou na §7 (risco 5).

