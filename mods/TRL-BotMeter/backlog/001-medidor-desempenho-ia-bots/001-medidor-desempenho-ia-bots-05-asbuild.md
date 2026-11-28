# 001 — Medidor de desempenho da IA dos bots · As-Built

**Mod:** TRL-BotMeter
**Spec funcional:** [001-medidor-desempenho-ia-bots-01-spec.md](001-medidor-desempenho-ia-bots-01-spec.md)
**Spec técnica:** [001-medidor-desempenho-ia-bots-02-spec-tech.md](001-medidor-desempenho-ia-bots-02-spec-tech.md)
**Reviews técnicas:** [01](001-medidor-desempenho-ia-bots-03-spec-tech-review-01.md) · [02 (última)](001-medidor-desempenho-ia-bots-03-spec-tech-review-02.md)
**Build inicial:** 2026-10-30

> Documentação **pós-implementação**. Reflete o estado real do código entregue pelo `/code-mod` e atualizado por `/apply-code-review`. Quando o conteúdo aqui diverge da spec técnica, este documento ganha — a spec é planejamento, o asbuild é o que foi feito.

## Estado

Código escrito e **verificado só fora do jogo**: compilação contra as DLLs do jogo instalado (0 erros, 0 avisos) e 102 verificações unitárias passando. **Nada foi rodado dentro do jogo** e o `/compile-mod` ainda não rodou (não há DLL em `builds/`). O item fica 🟡 no `mod-backlog.md` até o piloto passar o checklist in-game (§8 da spec técnica).

## Arquivos alterados (build inicial)

Os arquivos de código foram escritos **a partir dos blocos da seção 5 da spec técnica** (os do repositório são idênticos a eles). O que a spec não cobre está na lista final.

| Ação | Path | Resumo |
| --- | --- | --- |
| CRIADO | `mods/TRL-BotMeter/modded/Client/TRL-BotMeter.csproj` | `netstandard2.1`, versão 0.1.0, referências ao jogo por `References/` (resolvidas pelo `/compile-mod`). |
| CRIADO | `mods/TRL-BotMeter/modded/Client/BotMeterPlugin.cs` | Plugin `com.trl.botmeter`: confere o build do jogo (40087), calibra o custo do gancho, aplica os patches e cria o `FrameLoop`. |
| CRIADO | `mods/TRL-BotMeter/modded/Client/MeterConfig.cs` | As 4 opções do F12 e o interruptor de autodesligamento. |
| CRIADO | `mods/TRL-BotMeter/modded/Client/Core/Sys.cs` | Os 16 sistemas medidos e o dono das camadas do BigBrain. |
| CRIADO | `mods/TRL-BotMeter/modded/Client/Core/Probe.cs` | Cronômetro com tempo próprio, pilha, época e calibração. |
| CRIADO | `mods/TRL-BotMeter/modded/Client/Core/LogHistogram.cs` | Histograma logarítmico sem alocação (percentis). |
| CRIADO | `mods/TRL-BotMeter/modded/Client/Core/Window.cs` | Agregados da janela, linha `w` e a caixa-preta `FrameRing`. |
| CRIADO | `mods/TRL-BotMeter/modded/Client/Core/BotCounts.cs` | Contagens do censo de 1 s, sem dependência do jogo. |
| CRIADO | `mods/TRL-BotMeter/modded/Client/Core/BotCensus.cs` | Censo de 1 s: bots acordados, em suspensão, mortos, lista estática do jogo e jogadores remotos do FIKA. |
| CRIADO | `mods/TRL-BotMeter/modded/Client/Core/Session.cs` | Sessão da raid: abertura, cabeçalho, janelas, picos, mapa, fim, descarte do arquivo vazio e modo leve. |
| CRIADO | `mods/TRL-BotMeter/modded/Client/Core/SessionPacer.cs` | Regras de tempo sem Unity: tempo do frame, fases `c`/`i`/`r`, janela e orçamento de picos. |
| CRIADO | `mods/TRL-BotMeter/modded/Client/Core/Continuation.cs` | Regra de continuação do arquivo na reconexão. |
| CRIADO | `mods/TRL-BotMeter/modded/Client/Core/LineWriters.cs` | Texto das linhas `h`, `own`, `m`, `r`, `s` e `e`, sem Unity. |
| CRIADO | `mods/TRL-BotMeter/modded/Client/Core/FrameLoop.cs` | `MonoBehaviour` que abre e fecha a sessão e fecha cada frame (ordem de execução 32000). |
| CRIADO | `mods/TRL-BotMeter/modded/Client/Output/LineBuilder.cs` | Monta linhas JSON em buffer pré-alocado, só ASCII. |
| CRIADO | `mods/TRL-BotMeter/modded/Client/Output/FileSink.cs` | Gravador em segundo plano, sem bloquear o frame. |
| CRIADO | `mods/TRL-BotMeter/modded/Client/Output/Retention.cs` | Retenção por quantidade e tamanho. |
| CRIADO | `mods/TRL-BotMeter/modded/Client/Context/FikaBridge.cs` | Leitura do modo, da entrada e da raid no FIKA por reflexão. |
| CRIADO | `mods/TRL-BotMeter/modded/Client/Patches/Hooks.cs` | Pares Prefix/Finalizer por sistema e ganchos de ciclo de vida, com `try/catch` onde há lógica. |
| CRIADO | `mods/TRL-BotMeter/modded/Client/Patches/PatchRegistry.cs` | Resolução dos alvos, registro dos patches, calibração do gancho completo e modo leve. |
| CRIADO | `mods/TRL-BotMeter/tests/Tests.csproj` · `tests/Program.cs` | Testes das partes sem Unity (102 verificações), fora de `modded/`. |
| CRIADO | `mods/TRL-BotMeter/PROPRIEDADES.md` | Tabela das 4 opções do F12, estado neutro e constantes. |
| CRIADO | `mods/TRL-BotMeter/CHANGELOG.md` | Versão 0.1.0. |
| MODIFICADO | `mods/TRL-BotMeter/modded/Client/Core/BotCensus.cs` | (CR-01-01, CR-01-02) Conta `retained_gone` (dono destruído), `-1` quando a lista estática não é achada, busca por `GetTypesFromAssembly` e log único. |
| MODIFICADO | `mods/TRL-BotMeter/modded/Client/Core/BotCounts.cs` · `Window.cs` · `LineWriters.cs` · `Session.cs` | (CR-01-01, CR-01-02) Campo e saída `retained_gone`, `retained_gone0` e `retained_gone1`; `Window` guarda o último valor do censo. |
| MODIFICADO | `mods/TRL-BotMeter/modded/Client/Patches/PatchRegistry.cs` | (CR-01-03) A resolução do alvo fica dentro do `try`: um alvo que lança vira `patch_missing`. |
| MODIFICADO | `mods/TRL-BotMeter/modded/Client/Core/Probe.cs` · `BotMeterPlugin.cs` · `TRL-BotMeter.csproj` | (CR-01-04, CR-01-05) Comentário sobre `incl`; log de início em duas linhas; versão 0.1.1. |
| MODIFICADO | `mods/TRL-BotMeter/tests/Program.cs` | 4 verificações novas (106 no total). |
| MODIFICADO | `mods/TRL-BotMeter/README.md` | Instalação e uso, privacidade, nota do FIKA e estrutura (`tests/`). |
| MODIFICADO | `mods/TRL-BotMeter/backlog/mod-backlog.md` | Item 001 em 🟡. |
| MODIFICADO | `mods/TRL-BotMeter/backlog/001-medidor-desempenho-ia-bots/001-…-02-spec-tech.md` | Checklist §8 marcado (código, testes e documentação). |

## PA-NN-MM resolvidos durante o build

> As duas reviews foram resolvidas **na spec técnica e nos stubs antes do código** (17 pontos, todos ✅ nos arquivos de review). O código do build é o dos stubs já corrigidos; a tabela mostra onde cada ponto da última review aparece no código.

| ID | Categoria · Impacto | Resumo da resolução |
| --- | --- | --- |
| PA-02-01 | C — Erro de lógica · 🟡 | `tests/Tests.csproj` com os caminhos `../modded/Client/...`; rodado no repositório. |
| PA-02-02 | B — Edge case · 🟡 | `Session` guarda o mapa e grava a linha `m`; pico com `map`; `Continuation` lê o mapa do cabeçalho ou da linha `m`. |
| PA-02-03 | A — Gap · 🟡 | Sem mudança de código: instalação manual em poucos jogadores; nota do FIKA no README e no §7; servidor de teste sem lista de mods. |
| PA-02-04 | A — Gap · 🟡 | `LineWriters` e `BotCounts`; 25 verificações de JSON válido; exemplos de cada linha na spec. |
| PA-02-05 | B — Edge case · 🟢 | Nome do arquivo com milissegundos e sufixo; descarte só de sessão curta; tooltip do F12. |

## Verificação feita no build

- **Compilação:** os arquivos do repositório compilados fora dele (projeto de verificação no diretório temporário da sessão, DLLs do jogo só lidas, nada copiado para `References/`): 0 erros, 0 avisos.
- **Testes:** `dotnet run -c Release` em `mods/TRL-BotMeter/tests/`: 102 ok, 0 falhas.
- **Não verificado:** tudo o que depende do jogo rodando (injeção de `__state` e dos campos privados do BigBrain pelo Harmony, momento em que o `GameWorld` existe, custo real do gancho no Mono, `Application.isFocused` no headless, `ObservedPlayer` no cliente do FIKA). Está no checklist in-game da spec técnica (§8) e nos TODO da §7.

## Mudanças posteriores

> Atualizado por `/apply-code-review` a cada rodada. Cada entrada lista os achados aplicados/rejeitados/pulados naquela rodada e os arquivos tocados.

### Rodada 01 de code-review (2026-10-30) — versão 0.1.1

Aplicados 5 de 5 achados ([04-code-review-01](001-medidor-desempenho-ia-bots-04-code-review-01.md)): CR-01-01 (`retained_gone`), CR-01-02 (`-1` para lista não achada e último valor do censo), CR-01-03 (resolução do alvo dentro do `try`), CR-01-04 (documentado) e CR-01-05 (log em duas linhas). Os stubs da seção 5 da spec técnica descrevem o build 0.1.0; o código do repositório é a fonte a partir do 0.1.1. **Os jogadores que já têm o DLL 0.1.0 gravam `retained_dead` sem as entradas zumbis e `retained` 0 em janelas sem censo.**

### Diagnóstico pós-teste em jogo (2026-10-30) — versão 0.1.2

Primeiro teste no jogo do usuário (0.1.1, FIKA host, Customs, Alt+F4 no meio da raid): o plugin carregou (`20 applied, 1 missing (sain_cover)`), a raid rodou, mas a pasta `metrics` nunca foi criada (nem o `install.id`) e nenhum aviso apareceu no `LogOutput.log` nem no `Player.log`. Como `Session.TryBegin` cria a pasta como primeiro passo, a sessão nunca abriu; todos os caminhos de autodesligamento registram aviso, então `SelfDisabled` também não foi. As classes de mundo do FIKA (`FikaHostGameWorld`, `FikaClientGameWorld`) herdam de `ClientLocalGameWorld`, irmã de `HideoutGameWorld`, então o teste "é raid?" passa. Hipótese restante, **não provada**: o `FrameLoop` não roda o `LateUpdate` (objeto destruído ou desativado).

Versão 0.1.2 só adiciona diagnóstico: linhas `diag:` em `Core/FrameLoop.cs` (Awake, OnEnable, OnDisable, OnDestroy, primeiro LateUpdate, transições de mundo/raid e de ligado/desligado, abertura da sessão, aviso de 'sem sessão' após 20 s) e `Session.FilePath` (só para o log). Nenhuma lógica de medição foi alterada; 106 verificações ainda passam. DLL 55808 bytes.

### Correção pós-diagnóstico (2026-10-30) — versão 0.1.3

O log da 0.1.2 mostrou `frame loop created/enabled`, depois `disabled` e `destroyed` logo após `Chainloader startup complete`, sem nenhum `LateUpdate`: o `GameObject` próprio do medidor era destruído no início do jogo (quem destrói não foi identificado). `BotMeterPlugin.cs` agora faz `gameObject.AddComponent<FrameLoop>()` no objeto do plugin, que o BepInEx protege. O resto é igual à 0.1.2 (linhas `diag:` mantidas). Não validado em jogo. DLL 55808 bytes.

### Ganchos de rede do FIKA (2026-10-31) — versão 0.1.4

Pedido do usuário depois de notar que todos os testes eram host sozinho. `Core/Sys.cs`: `FikaNet = 16`, `FikaSend = 17`, `Count = 18`. `Patches/Hooks.cs`: pares `PreFikaNet/FinFikaNet` e `PreFikaSend/FinFikaSend`. `Patches/PatchRegistry.cs`: `MeasureAll("fika_net", ...)` em `FikaServer.Update` e `FikaClient.Update`, e `Measure("fika_send", ...)` em `BotStateManager.SendBatchStates`. `Core/FrameLoop.cs`: removida a mensagem `first world is not a raid`. Fonte do FIKA: `mods/FIKA/modded-V4-teste-sync` (2.10.5); o `references/fika-plugin` é a 2.3.8 e não serve. Verificado: compilação sem erros nem avisos, 106 verificações passam (os testes se ajustam a `Sys.Count`), e os 3 métodos-alvo existem uma vez cada, privados, na `Fika.Core.dll` 2.10.5 instalada (verificação por `MetadataLoadContext`). **Não validado em jogo** (precisa de host com convidado). DLL 56832 bytes.

## Histórico

| Data | Evento |
| --- | --- |
| 2026-10-30 | Build concluído via `/code-mod` |
| 2026-10-30 | Aplicação de 5 achados de code-review 01 via `/apply-code-review` — IDs: CR-01-01, CR-01-02, CR-01-03, CR-01-04, CR-01-05 |
| 2026-10-30 | Teste em jogo sem arquivo gerado; 0.1.2 com diagnóstico no `FrameLoop` (sem mudança de medição) |
| 2026-10-30 | 0.1.3: laço de frames movido para o objeto do plugin (o GameObject próprio era destruído no boot) |
| 2026-10-31 | 0.1.4: ganchos `fika_net` e `fika_send` (rede do FIKA) e remoção da mensagem de diagnóstico enganosa |
