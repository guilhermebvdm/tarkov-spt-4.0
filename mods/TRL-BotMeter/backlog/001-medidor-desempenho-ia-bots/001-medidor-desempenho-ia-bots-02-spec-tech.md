# 001 — Medidor de desempenho da IA dos bots · Spec Técnica

**Mod:** TRL-BotMeter
**Spec funcional:** [001-medidor-desempenho-ia-bots-01-spec.md](001-medidor-desempenho-ia-bots-01-spec.md)
**Criado:** 2026-10-29

> Fonte primária de verdade para qualquer assinatura, fórmula ou ponto de patch: [references/eft-decompiled/Assembly-CSharp/](../../../../references/eft-decompiled/Assembly-CSharp/). Toda referência ao código do EFT cita `arquivo.cs:linha`. Os pontos do FIKA vêm do fork **`mods/FIKA/modded-V4-teste-sync`** (Fika.Core **2.10.5**), que é o instalado no jogo (`Fika.Core.dll` 2.10.5.0 em `BepInEx/plugins/Fika`, e `.last-compile-versions` do FIKA diz `Fika.Core=2.10.5`). O arquivo `mods/FIKA/.active-fork` ainda aponta para `modded-V4` (Fika.Core 2.8.2) e está desatualizado.

## 1. Estratégia

**Observador puro com Harmony.** O medidor nunca altera um resultado do jogo. Cada ponto medido recebe um **Prefix** com prioridade `First` (que só abre o cronômetro e devolve `void`, então o método original sempre roda) e um **Finalizer** com prioridade `Last` (que fecha o cronômetro). O Finalizer, e não o Postfix, porque ele também roda quando o método original lança exceção; com Postfix a pilha de cronômetros ficaria desbalanceada. Com `First` e `Last` o medidor enxerga o método por fora de qualquer outro patch, então não há medição dupla nem perda quando outro mod patcheia o mesmo ponto (ver §7).

**Tempo próprio (self) com pilha.** Na thread principal, `Probe` mantém uma pilha: o tempo de um sistema aninhado é subtraído do pai. Isso resolve o requisito da spec funcional de não somar duas vezes (o SAIN roda dentro do cérebro vanilla, e o caminho roda dentro das camadas). O tempo **inclusivo** também é guardado. Chamadas em outras threads (o SAIN `multithread`) não entram na pilha: somam à parte em `off`, com `Interlocked`.

**Pontos nomeados e estáveis, nunca ofuscados.** Os 14 alvos do jogo são métodos públicos com nome próprio, cada um com uma única declaração ou com as sobrecargas esperadas (verificado, ver §9 check 3). O laço central `BotsClass.UpdateByUnity` dá o custo total do cérebro de **todos** os bots com **uma** chamada por frame; patchear o `BotOwner.UpdateManual` de cada bot custaria N chamadas por frame para o mesmo número. As duas estruturas ofuscadas que o medidor lê (o conjunto de bots e a lista estática de estatísticas) são resolvidas **pelo tipo do campo**, não pelo nome (AP-09).

**Atribuição por dono (BigBrain).** As camadas e lógicas de todo mod que usa o BigBrain passam por `CustomLayerWrapper` e `CustomLogicWrapper`. O medidor patcheia esses dois wrappers e atribui o tempo ao **assembly dono** do tipo concreto da camada (SAIN, ORBIT, ...), em até 3 slots por ordem de aparição, e o resto vira `layer_other`. Os componentes do SAIN que rodam fora do cérebro (`BotComponent.LateUpdate`, `SAINEnemyController.LateUpdate`, `CoverFinderComponent.Update`) têm patch próprio.

**Sessão da raid.** A sessão começa no **primeiro frame em que o mundo da raid existe** (polling no `LateUpdate`, não por patch), para incluir o carregamento, e termina em `GameWorld.OnDestroy` (patch na base virtual, cobre extração, morte seguida de saída, MIA e transição), com `OnApplicationQuit` como rede de segurança. O `OnGameStarted` marca só o fim do carregamento; o mundo e o instante do aviso ficam guardados mesmo sem sessão aberta (`Session.NoteGameStarted`), então uma sessão aberta **depois** dele (medidor religado no F12 no meio da raid) começa direto em `i` ou `r` e grava `midraid:1` e `since_start_s` no cabeçalho. Rede de segurança: se o aviso nunca chegar, o carregamento vira regime após 10 min (`SessionPacer`). Não se patcheia `BaseLocalGame.Stop`: ele é virtual e o `CoopGame` o sobrescreve (`CoopGame.cs:729`); o `OnDestroy` já cobre todos os caminhos. Três fases por janela: `c` (carregando, até `OnGameStarted`), `i` (os 60 s seguintes) e `r` (regime). *Refinamento da spec funcional: ela falava em início e regime; a fase `c` separa o carregamento, que pode durar um minuto em máquina lenta e consumiria o "início".*

**Janelas e percentis sem alocar.** Janelas de 1 s (fases `c` e `i`) e de 10 s (`r`). Cada sistema tem um histograma de buckets logarítmicos (base 1,2, de 1 µs a ~2 s); o p50, p95 e p99 saem do histograma (erro de até cerca de 10%; no teste, p95 de 1..100 ms deu 88,9 contra 95), e o máximo e a soma são exatos.

**Tempo do frame.** É o intervalo entre dois fechamentos de frame consecutivos (`SessionPacer.FrameMs`), na mesma base de tempo em que o `Probe` acumula. `Time.unscaledDeltaTime` não serve: num `LateUpdate` ele é a duração do frame **anterior**, então uma travada do cérebro no `Update` do frame N-1 seria vista no frame N, onde o `Probe` já só tem o `Update` do N, e o sistema dominante do pico sairia sempre como `other`. O primeiro frame da sessão e o primeiro depois de perder o foco não contam (o intervalo carrega todo o tempo parado).

**Mapa.** O jogo só atribui o `LocationId` no fim do carregamento ([`EFT/BaseLocalGame-1.cs:574`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/BaseLocalGame-1.cs#L574) no jogo local; [`EFT/NetworkGame-1.cs:551`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/NetworkGame-1.cs#L551) no online, depois do `await` de [`EFT/NetworkGame-1.cs:536`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/NetworkGame-1.cs#L536)), e a sessão começa antes disso. O cabeçalho grava o mapa se já existir; senão grava `""`, e uma linha `m` sai assim que ele aparecer (checagem de 1 s, no `OnGameStarted` e no fim). O nome do arquivo usa o mapa ou `unk`, e o mapa não é parte da identidade do arquivo. A linha de pico leva o `map` atual. A `Continuation` lê o mapa do cabeçalho ou da linha `m`.

**Gravação fora do frame.** A thread principal só monta a linha em um buffer e a copia para um bloco pré-alocado; uma thread própria grava. Sem bloco livre, a linha é descartada e contada (`drop`), nunca bloqueia. Formato JSON Lines, uma linha por janela, pico ou evento.

**FIKA por reflexão, sem referência de compilação.** `FikaBackendUtils` (`IsServer`, `IsClient`, `IsHeadless`, `IsReconnect`, `IsInvasion`, `ServerGuid`) é lido por reflexão uma vez por raid. Sem o FIKA, o modo é `offline`. O `ServerGuid` (Guid da sessão da raid, igual para host e convidados, sem relação com pessoa) é o identificador da raid da spec funcional. Dependência fraca (`BepInDependency` Soft) do FIKA, do BigBrain e do SAIN, para que carreguem antes e para o medidor não quebrar na ausência deles. **Jogadores remotos (cliente do FIKA):** o sistema `fika_remote` mede `ObservedPlayer.ManualUpdate` e `ObservedPlayer.LateUpdate` (resolvidos por nome, sem referência de compilação; ausentes fora do FIKA entram em `patch_missing`), e o censo de 1 s conta os `ObservedPlayer` vivos em `bots.remote`. No host a classe só existe para os jogadores humanos conectados, então o custo e a contagem ficam perto de zero.

**Autoproteção.** Cada janela registra o custo do próprio medidor: o fechamento do frame (medido) mais o custo estimado dos ganchos (chamadas × custo calibrado de um **gancho completo** no `Awake`: o mesmo par Prefix/Finalizer aplicado a um método vazio do próprio medidor, com o trampolim do Harmony e o Mono, descontado o custo do mesmo método sem patch; o custo do par `Enter`/`Exit` puro fica registrado à parte). Se passar de 0,1 ms por frame por 3 janelas seguidas, o medidor **remove os ganchos de alta frequência** (movimento, caminho, visão, audição, cobertura, camadas) e continua com o total do cérebro, os spawns e o SAIN, e a linha registra `light:1`. O modo leve vale para o **processo** (`PatchRegistry.LightMode`) até reiniciar o jogo: o cabeçalho de cada arquivo seguinte registra `light0:1` e lista em `patch_missing` os ganchos já removidos, com o sufixo `(light)`, para a análise não ler a ausência como custo zero.

**Alternativas descartadas.** (a) `Postfix` em vez de `Finalizer`: pilha desbalanceada em exceção. (b) Patch no `BotOwner.UpdateManual` por bot: N chamadas por frame sem ganho. (c) Marcadores do Unity Profiler: não gravam em build de release. (d) Log do BepInEx como saída: compartilhado, sobrescrito a cada abertura e caro (aloca texto). (e) `string.Format`/`System.Text.Json`: alocam por linha. (f) `Transpiler`/`Replace`: frágeis a cada build do EFT e desnecessários para observar. (g) Patchear `BaseLocalGame.Stop`: ver acima. (h) `Time.unscaledDeltaTime` como tempo do frame: é a duração do frame anterior e desalinha o frame dos tempos do `Probe` (ver "Tempo do frame").

## 2. Pontos de patch

**Patches de medição** (Prefix `First` + Finalizer `Last`; o prefixo devolve `void`, o original sempre roda). A coluna *Quem mais patcheia* vem do índice de patches do repositório (`scripts/il-index/.cache/*.patches.json`, dos mods instalados).

| Alvo (Assembly) | Tipo | Motivo |
|---|---|---|
| [`BotsClass.cs:272`](../../../../references/eft-decompiled/Assembly-CSharp/BotsClass.cs#L272) `UpdateByUnity` | Prefix + Finalizer | **Sistema `brain`.** Laço central: chama o `UpdateManual` de todo bot (único chamador: `BotsController.method_0`, il-index). 1 chamada por frame. Ninguém mais patcheia. |
| [`EFT/BotOwner.cs:454`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/BotOwner.cs#L454) `Create` (estático) | Prefix + Finalizer | **`spawn_bot`.** Criação do bot (onda de spawn). Quem mais patcheia: TRL-DynamicSpawn (postfix), medido junto. |
| [`StandartBotBrain.cs:40`](../../../../references/eft-decompiled/Assembly-CSharp/StandartBotBrain.cs#L40) `Activate` | Prefix + Finalizer | **`spawn_brain`.** Cria o cérebro e as camadas (D-15). Quem mais patcheia: BigBrain, MoreBotsPlugin e spt-custom (postfix), medidos junto: o custo de criar as camadas do BigBrain entra aqui. |
| [`BotMover.cs:555`](../../../../references/eft-decompiled/Assembly-CSharp/BotMover.cs#L555) `SetPlayerToNavMesh` | Prefix + Finalizer | **`mover`** (alta frequência). Chama o grude de 4 `SamplePosition` ([`BotMover.cs:631`](../../../../references/eft-decompiled/Assembly-CSharp/BotMover.cs#L631); D-04). Único chamador de `method_4`; chamado por `BotMover.method_12` e `GClass494.method_21`. Ninguém mais patcheia. |
| [`BotPathFinderClass.cs:501`](../../../../references/eft-decompiled/Assembly-CSharp/BotPathFinderClass.cs#L501) e [`BotPathFinderClass.cs:537`](../../../../references/eft-decompiled/Assembly-CSharp/BotPathFinderClass.cs#L537) `GoToPosition` (2 sobrecargas) | Prefix + Finalizer | **`path`** (alta frequência). Pedido de caminho do bot (D-05). Ninguém mais patcheia. |
| [`BotPathFinderClass.cs:458`](../../../../references/eft-decompiled/Assembly-CSharp/BotPathFinderClass.cs#L458) `FindPath` e [`BotPathFinderClass.cs:90`](../../../../references/eft-decompiled/Assembly-CSharp/BotPathFinderClass.cs#L90), [`BotPathFinderClass.cs:180`](../../../../references/eft-decompiled/Assembly-CSharp/BotPathFinderClass.cs#L180) `CalculatePathFull` (2 sobrecargas) | Prefix + Finalizer | **`path`.** `FindPath` é chamado, por exemplo, pela busca de corpos ([`BotDeadBodyWork.cs:494`](../../../../references/eft-decompiled/Assembly-CSharp/BotDeadBodyWork.cs#L494)). Quem mais patcheia o `FindPath`: DrakiaXYZ-Waypoints (prefixo que pode substituir o caminho); medido por fora dele. |
| [`EnemyInfo.cs:491`](../../../../references/eft-decompiled/Assembly-CSharp/EnemyInfo.cs#L491) `CheckLookEnemy` | Prefix + Finalizer | **`vision`** (alta frequência). Checagem de visão por inimigo (D-07). Chamado também pelo SAIN. Ninguém mais patcheia. |
| [`BotEventHandler.cs:1277`](../../../../references/eft-decompiled/Assembly-CSharp/BotEventHandler.cs#L1277) `PlaySound` | Prefix + Finalizer | **`hearing`.** Entrega cada som a todos os bots (D-08), então o tempo inclui os tratadores dos bots. Quem mais patcheia: CustomClasses-Client (prefixo). |
| [`CoverPointMaster.cs:94`](../../../../references/eft-decompiled/Assembly-CSharp/CoverPointMaster.cs#L94) `GetCoverPointMain` | Prefix + Finalizer | **`cover`.** Busca de cobertura (D-10). Ninguém mais patcheia. |
| [`Internal/CustomLayerWrapper.cs:30`](../../../../references/spt-bigbrain/Internal/CustomLayerWrapper.cs#L30) `GetDecision`, [`Internal/CustomLayerWrapper.cs:60`](../../../../references/spt-bigbrain/Internal/CustomLayerWrapper.cs#L60) `ShallUseNow`, [`Internal/CustomLayerWrapper.cs:65`](../../../../references/spt-bigbrain/Internal/CustomLayerWrapper.cs#L65) `ShallEndCurrentDecision` | Prefix + Finalizer | **`layer_a/b/c/other`** (BigBrain, dependência fraca). Tipo interno `DrakiaXYZ.BigBrain.Internal.CustomLayerWrapper`, resolvido por nome. O dono vem do campo privado `customLayer` ([`Internal/CustomLayerWrapper.cs:20`](../../../../references/spt-bigbrain/Internal/CustomLayerWrapper.cs#L20)). Ninguém mais patcheia. |
| [`Internal/CustomLogicWrapper.cs:18`](../../../../references/spt-bigbrain/Internal/CustomLogicWrapper.cs#L18) `UpdateNodeByBrain` | Prefix + Finalizer | **`layer_*`.** A lógica (ação) das camadas do BigBrain; dono pelo campo `customLogic` ([`Internal/CustomLogicWrapper.cs:11`](../../../../references/spt-bigbrain/Internal/CustomLogicWrapper.cs#L11)). |
| [`Components/BotComponent.cs:605`](../../../../mods/SAIN/modded-multithread/SAIN/Components/BotComponent.cs#L605) `LateUpdate`, [`Classes/Bot/EnemyControllers/SAINEnemyController.cs:65`](../../../../mods/SAIN/modded-multithread/SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs#L65) `LateUpdate`, [`Components/CoverFinderComponent.cs:38`](../../../../mods/SAIN/modded-multithread/SAIN/Components/CoverFinderComponent.cs#L38) `Update` | Prefix + Finalizer | **`sain_bot`, `sain_enemy`, `sain_cover`** (SAIN `modded-multithread` 4.8.0, `me.sol.sain`, dependência fraca). Ausente, o sistema entra em `patch_missing`. Ninguém mais patcheia. |

**Patches de ciclo de vida** (não medem; só abrem e fecham a sessão):

| Alvo (Assembly) | Tipo | Motivo |
|---|---|---|
| [`EFT/GameWorld.cs:2584`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/GameWorld.cs#L2584) `OnGameStarted` | Postfix | Marca o fim do carregamento (fase `c` para `i`). Virtual, **0 overrides** (il-index `overrides`). 28 patches de 27 mods; o nosso só lê um campo estático. |
| [`EFT/GameWorld.cs:2111`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/GameWorld.cs#L2111) `OnDestroy` | Prefix | Fim da sessão (idempotente). Virtual: **2 overrides no Assembly**, os dois chamam a base ([`EFT/ClientGameWorld.cs:222`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/ClientGameWorld.cs#L222), [`ClientNetworkGameWorld.cs:64`](../../../../references/eft-decompiled/Assembly-CSharp/ClientNetworkGameWorld.cs#L64)). `ClientLocalGameWorld` ([`ClientLocalGameWorld.cs:7`](../../../../references/eft-decompiled/Assembly-CSharp/ClientLocalGameWorld.cs#L7)) não sobrescreve, e as classes do FIKA que derivam dele ([`Main/ClientClasses/FikaClientGameWorld.cs:20`](../../../../mods/FIKA/modded-V4-teste-sync/Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientGameWorld.cs#L20), [`Main/HostClasses/FikaHostGameWorld.cs:22`](../../../../mods/FIKA/modded-V4-teste-sync/Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostGameWorld.cs#L22)) também não. Patch na base cobre todos os caminhos. Outros patches no `OnDestroy`: DynamicMaps, SkillsExtended, TRL-DynamicSpawn, TRL-StancesAndMobility, TRL-WeatherSync. |

**Leituras sem patch** (estado lido no máximo uma vez por segundo, ou uma vez por raid):

| Alvo (Assembly) | Tipo | Motivo |
|---|---|---|
| [`EFT/GameWorld.cs:825`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/GameWorld.cs#L825) `LocationId` | Leitura | Mapa da raid. Atribuído só no fim do carregamento ([`EFT/BaseLocalGame-1.cs:574`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/BaseLocalGame-1.cs#L574), [`EFT/NetworkGame-1.cs:551`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/NetworkGame-1.cs#L551)): lido na abertura e, se vazio, de novo a cada segundo (linha `m`). |
| [`HideoutGameWorld.cs:3`](../../../../references/eft-decompiled/Assembly-CSharp/HideoutGameWorld.cs#L3) | Filtro de tipo | O esconderijo também tem `GameWorld`; só a raid é medida. |
| [`BotsClass.cs:36`](../../../../references/eft-decompiled/Assembly-CSharp/BotsClass.cs#L36) `HashSet_0` (campo ofuscado, achado pelo tipo `HashSet<BotOwner>`) | Leitura | Conjunto de bots. Iterar o campo evita o enumerador boxeado de `BotOwners` ([`BotsClass.cs:58`](../../../../references/eft-decompiled/Assembly-CSharp/BotsClass.cs#L58)). |
| [`AILootPointsCluster.cs:253`](../../../../references/eft-decompiled/Assembly-CSharp/AILootPointsCluster.cs#L253) `Singleton<IBotGame>.Instance?.BotsController` | Leitura | Acesso ao `BotsController`; no cliente do FIKA não existe (os bots são jogadores remotos). |
| [`BotStandBy.cs:30`](../../../../references/eft-decompiled/Assembly-CSharp/BotStandBy.cs#L30) `StandByType`, [`BotStandByType.cs:1`](../../../../references/eft-decompiled/Assembly-CSharp/BotStandByType.cs#L1) | Leitura | `paused` = IA suspensa; os demais valores contam como acordado. |
| [`EFT/BotOwner.cs:385`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/BotOwner.cs#L385) `IsDead` | Leitura | Bot morto. |
| [`GClass628.cs:9`](../../../../references/eft-decompiled/Assembly-CSharp/GClass628.cs#L9) `List_0` (achada pelo tipo `List<BotPersonalStats>`), [`GClass628.cs:48`](../../../../references/eft-decompiled/Assembly-CSharp/GClass628.cs#L48) | Leitura | A lista estática que nunca é esvaziada (índice I-17), alimentada por [`BotPersonalStats.cs:126`](../../../../references/eft-decompiled/Assembly-CSharp/BotPersonalStats.cs#L126). |

**FIKA (fork `modded-V4-teste-sync`, Fika.Core 2.10.5), por reflexão:**

| Alvo | Tipo | Motivo |
|---|---|---|
| [`Main/Utils/FikaBackendUtils.cs:133`](../../../../mods/FIKA/modded-V4-teste-sync/Fika-Plugin/Fika.Core/Main/Utils/FikaBackendUtils.cs#L133) `IsServer` ("um headless é sempre servidor"), [`Main/Utils/FikaBackendUtils.cs:143`](../../../../mods/FIKA/modded-V4-teste-sync/Fika-Plugin/Fika.Core/Main/Utils/FikaBackendUtils.cs#L143) `IsClient`, [`Main/Utils/FikaBackendUtils.cs:59`](../../../../mods/FIKA/modded-V4-teste-sync/Fika-Plugin/Fika.Core/Main/Utils/FikaBackendUtils.cs#L59) `IsHeadless` | Leitura | Modo da sessão: offline, host, headless ou client. |
| [`Main/Utils/FikaBackendUtils.cs:63`](../../../../mods/FIKA/modded-V4-teste-sync/Fika-Plugin/Fika.Core/Main/Utils/FikaBackendUtils.cs#L63) `IsReconnect`, [`Main/Utils/FikaBackendUtils.cs:99`](../../../../mods/FIKA/modded-V4-teste-sync/Fika-Plugin/Fika.Core/Main/Utils/FikaBackendUtils.cs#L99) `IsInvasion` (campo `internal static`, definido nas linhas 370 e 824 de `MainMenuUIScript` e `MatchMakerUIScript`) | Leitura | Como a máquina entrou: reconexão, invasão de raid em andamento, ou normal. |
| [`Main/Utils/FikaBackendUtils.cs:166`](../../../../mods/FIKA/modded-V4-teste-sync/Fika-Plugin/Fika.Core/Main/Utils/FikaBackendUtils.cs#L166) `ServerGuid` | Leitura | Identificador da raid (Guid da sessão). |
| [`Main/Players/ObservedPlayer.cs:1722`](../../../../mods/FIKA/modded-V4-teste-sync/Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs#L1722) `ManualUpdate` e [`Main/Players/ObservedPlayer.cs:1624`](../../../../mods/FIKA/modded-V4-teste-sync/Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs#L1624) `LateUpdate` | Prefix + Finalizer (reflexão, classe `sealed`) | **`fika_remote`** (alta frequência, sai no modo leve). Custo dos jogadores remotos no cliente do FIKA: a lógica (`ManualUpdate`: `method_13`, culling, estados) e o passe visual (`LateUpdate`: `ObservedVisualPass`, `PropUpdate`). Cada método tem uma única declaração na classe, e ninguém mais patcheia esses métodos (índice de patches). Sem o FIKA, o sistema entra em `patch_missing`. |
| [`EFT/GameWorld.cs:556`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/GameWorld.cs#L556) `AllAlivePlayersList` e [`EFT/GameWorld.cs:2260`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/GameWorld.cs#L2260) `RegisterPlayer` | Leitura | Conta os jogadores remotos vivos (tipo `ObservedPlayer`, por nome, 1 vez por segundo): `RegisterPlayer` põe todo `Player` na lista, o do FIKA inclusive (as classes de mundo do FIKA também a percorrem, por exemplo `FikaClientGameWorld.cs:83`). |
| [`Main/GameMode/CoopGame.cs:697`](../../../../mods/FIKA/modded-V4-teste-sync/Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs#L697) `HealthController_DiedEvent` | Só leitura de código | Confirma que a morte do jogador local só marca `ExitStatus.Killed` (`:717`) e salva; a raid segue até o `Stop` ([`Main/GameMode/CoopGame.cs:729`](../../../../mods/FIKA/modded-V4-teste-sync/Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs#L729)). O host que morre continua com a raid rodando, então o arquivo segue (spec funcional, critério do host). |
| `FikaRaidStartedEvent` e `FikaGameEndedEvent` (`Modding/Events/`) | Não usados | Existem, mas acoplariam o medidor à versão do FIKA. `GameWorld.OnDestroy` cobre o mesmo. |

## 3. Novas propriedades F12 (BepInEx)

| Seção | Nome (EN) | Tipo | Padrão | Faixa | Avançado | Tooltip (pt-BR) |
|---|---|---|---|---|---|---|
| `General` | `Enable Meter` | bool | `true` | — | — | Liga a medição de desempenho da IA dos bots. Cada raid gera um arquivo na pasta 'metrics' do mod, só com tempos, contagens e contexto técnico (sem nome nem ID de jogador). Nada é enviado: você envia o arquivo manualmente. Desligar fecha o arquivo da raid atual, mas não remove os ganchos do jogo: para custo zero, reinicie o jogo. |
| `Advanced` | `Spike Threshold Ms` | float | `50` | 16 a 500 | Sim | Tempo de frame, em milissegundos, a partir do qual o medidor registra um pico com contexto. Valores menores registram mais picos, mas o arquivo atinge o limite de tamanho mais cedo. |
| `Advanced` | `Max Files` | int | `30` | 5 a 200 | Sim | Quantidade máxima de arquivos de raid guardados. Ao passar disso, os mais antigos são apagados. O mais recente nunca é apagado. |
| `Advanced` | `Max Total Size MB` | int | `20` | 5 a 200 | Sim | Tamanho total máximo, em megabytes, dos arquivos de raid guardados. Ao passar disso, os mais antigos são apagados. |

**Estado neutro e semântica (AP-05).** `Enable Meter = false`: nenhum arquivo é criado e nenhuma medição roda (os ganchos do Harmony continuam no jogo e voltam na primeira linha; só reiniciar zera esse custo); se for desligado no meio da raid, o arquivo é fechado com `reason:"disabled"` e, ao religar, a sessão recomeça no próximo frame com arquivo novo (ou continuação, se a regra de reconexão casar) e já começa em início ou regime, com `midraid:1` no cabeçalho, porque o `OnGameStarted` já passou. Os limites de retenção valem por arquivo e nunca apagam o mais recente, mesmo acima do limite. Janelas (1 s e 10 s), fases, 60 s de início, orçamento de picos (50 por raid, 3 no carregamento sem detalhe, 20 no início, 20 com detalhe, 1 a cada 5 s) e tetos de tamanho (1 MB para picos, 2 MB para tudo) são **constantes**, não configuráveis: menos superfície de configuração; calibrar no piloto.

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `modded/Client/TRL-BotMeter.csproj` | CRIAR | `netstandard2.1`, `Version 0.1.0`, sem referência de compilação ao `Fika.Core`, ao BigBrain nem ao SAIN. |
| `modded/Client/BotMeterPlugin.cs` | CRIAR | Plugin (`com.trl.botmeter`), verificação do build do EFT, calibração, patches, GameObject do `FrameLoop`. |
| `modded/Client/MeterConfig.cs` | CRIAR | Os 4 `ConfigEntry` e o interruptor de autodesligamento. |
| `modded/Client/Core/Sys.cs` | CRIAR | Índices e nomes dos sistemas; dono das camadas do BigBrain. |
| `modded/Client/Core/Probe.cs` | CRIAR | Cronômetro com tempo próprio, pilha, época e calibração. |
| `modded/Client/Core/LogHistogram.cs` | CRIAR | Histograma logarítmico sem alocação. |
| `modded/Client/Core/Window.cs` | CRIAR | Agregados da janela, serialização e a caixa-preta (`FrameRing`). |
| `modded/Client/Core/BotCensus.cs` | CRIAR | Contagem de bots por estado, de jogadores remotos do FIKA e da lista estática (1 vez por segundo). |
| `modded/Client/Core/Session.cs` | CRIAR | Sessão da raid: cabeçalho, janelas, picos, fim, descarte do arquivo vazio e o modo leve. Depende do Unity, então só a regra pura foi extraída (abaixo). |
| `modded/Client/Core/SessionPacer.cs` | CRIAR | Regras de tempo sem Unity (testáveis): tempo do frame, fases `c`/`i`/`r`, duração da janela e orçamento de picos. |
| `modded/Client/Core/Continuation.cs` | CRIAR | Regra de continuação do arquivo na reconexão, sem Unity (testável). |
| `modded/Client/Core/BotCounts.cs` | CRIAR | Contagens do censo de 1 s, tipo sem dependência do jogo (a `Window` e os testes usam). |
| `modded/Client/Core/LineWriters.cs` | CRIAR | Texto das linhas `h`, `own`, `m`, `r`, `s` e `e`, sem Unity, validado por leitor de JSON nos testes. |
| `modded/Client/Core/FrameLoop.cs` | CRIAR | `MonoBehaviour` que abre e fecha a sessão e fecha cada frame. |
| `modded/Client/Output/LineBuilder.cs` | CRIAR | Monta linhas JSON em buffer pré-alocado, só ASCII. |
| `modded/Client/Output/FileSink.cs` | CRIAR | Gravador em segundo plano, sem bloquear o frame. |
| `modded/Client/Output/Retention.cs` | CRIAR | Retenção por quantidade e tamanho. |
| `modded/Client/Context/FikaBridge.cs` | CRIAR | Leitura por reflexão do modo, da entrada e da raid no FIKA. |
| `modded/Client/Patches/Hooks.cs` | CRIAR | Pares Prefix/Finalizer por sistema. |
| `modded/Client/Patches/PatchRegistry.cs` | CRIAR | Resolução dos alvos, registro, modo leve. |
| `tests/Tests.csproj`, `tests/Program.cs` | CRIAR | Projeto de teste das partes puras (102 verificações); os caminhos do `Tests.csproj` partem de `mods/TRL-BotMeter/tests/`, fora de `modded/` para não entrar no build do plugin. |
| `PROPRIEDADES.md` | CRIAR | Tabela das 4 propriedades (seção 3). |
| `CHANGELOG.md` | CRIAR | Versão 0.1.0. |
| `README.md` | MODIFICAR | Já existe; ajustar a estrutura (`tests/`) e o texto de privacidade ao que a spec técnica fixou. |

## 5. Stubs de código

> **Versão destes stubs:** são os do build **0.1.0**. As correções da code review 01 (versão 0.1.1: `retained_gone`, `-1` para lista não achada, resolução de alvo dentro do `try`, log em duas linhas) estão só no código do repositório; a fonte a partir do 0.1.1 é o código e o [`05-asbuild.md`](001-medidor-desempenho-ia-bots-05-asbuild.md).
>
> **Validação.** Estes arquivos são exatamente os que foram compilados fora do repositório contra as DLLs do jogo instalado (`Assembly-CSharp`, `Comfort`, `UnityEngine*`, `BepInEx`, `0Harmony`, lidas só para leitura, sem copiar): **0 erros, 0 avisos**. As partes puras (`Probe`, `LogHistogram`, `LineBuilder`, `FileSink`, `Retention`, `SessionPacer`, `Continuation`, `Window`, `FrameRing` e `LineWriters`) rodam num projeto de teste, no layout do repositório (`mods/TRL-BotMeter/{modded/Client,tests}`): **102 verificações, 0 falhas** (5.17), incluindo a validação de que cada tipo de linha do arquivo é um JSON válido. **O que isso não prova:** a `Session` em si (depende do Unity e não roda nos testes: as regras que mais erraram na revisão 01 foram extraídas para `SessionPacer`, `Continuation` e `LineWriters`; o resto, `RollWindow` e `End`, foi conferido por leitura e está no checklist in-game, §8), o comportamento dentro do jogo (Harmony injetando `__state` e `___customLayer`, o Mono do Unity, o momento exato em que o mundo da raid passa a existir). Isso fica para o checklist in-game (§8) e para o `/review-technical-spec`.
>
> Cada referência ao EFT tem um comentário `// ref: Assembly-CSharp/<arquivo>:<linha>`. Os nomes ofuscados (`HashSet_0`, `GClass628`) aparecem só em comentário: o código os resolve **pelo tipo do campo**. `GClass628` = BotsGlobalStaistics (nome 4.1 projetado, ver `docs/files-from-4.1/consolidated-mappings.txt`; não pinar, AP-09).

### 5.1 `modded/Client/TRL-BotMeter.csproj`

As DLLs são resolvidas pelo `/compile-mod` em `References/` (não copiar à mão).

```xml
<!-- modded/Client/TRL-BotMeter.csproj -->
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>netstandard2.1</TargetFramework>
    <LangVersion>latest</LangVersion>
    <Nullable>enable</Nullable>
    <RootNamespace>TarkovRedLine.BotMeter</RootNamespace>
    <AssemblyName>TRL-BotMeter</AssemblyName>
    <Version>0.1.0</Version>
    <AssemblyVersion>0.1.0.0</AssemblyVersion>
    <FileVersion>0.1.0.0</FileVersion>
    <AppendTargetFrameworkToOutputPath>false</AppendTargetFrameworkToOutputPath>
    <GenerateAssemblyInfo>false</GenerateAssemblyInfo>
  </PropertyGroup>

  <ItemGroup>
    <Reference Include="Assembly-CSharp">
      <HintPath>References/Assembly-CSharp.dll</HintPath>
      <Private>false</Private>
    </Reference>
    <Reference Include="Comfort">
      <HintPath>References/Comfort.dll</HintPath>
      <Private>false</Private>
    </Reference>
    <Reference Include="BepInEx">
      <HintPath>References/BepInEx.dll</HintPath>
      <Private>false</Private>
    </Reference>
    <Reference Include="0Harmony">
      <HintPath>References/0Harmony.dll</HintPath>
      <Private>false</Private>
    </Reference>
    <Reference Include="UnityEngine">
      <HintPath>References/UnityEngine.dll</HintPath>
      <Private>false</Private>
    </Reference>
    <Reference Include="UnityEngine.CoreModule">
      <HintPath>References/UnityEngine.CoreModule.dll</HintPath>
      <Private>false</Private>
    </Reference>
  </ItemGroup>

</Project>
```

### 5.2 `modded/Client/BotMeterPlugin.cs`

```csharp
// BotMeterPlugin.cs
using System;
using System.Diagnostics;
using System.IO;
using BepInEx;
using BepInEx.Logging;
using TarkovRedLine.BotMeter.Core;
using TarkovRedLine.BotMeter.Patches;
using UnityEngine;

namespace TarkovRedLine.BotMeter;

[BepInPlugin(Guid, Name, Version)]
[BepInDependency("xyz.drakia.bigbrain", BepInDependency.DependencyFlags.SoftDependency)]
[BepInDependency("me.sol.sain", BepInDependency.DependencyFlags.SoftDependency)]
[BepInDependency("com.fika.core", BepInDependency.DependencyFlags.SoftDependency)]
public class BotMeterPlugin : BaseUnityPlugin
{
    public const string Guid = "com.trl.botmeter";
    public const string Name = "TRL-BotMeter";
    public const string Version = "0.1.0";

    /// <summary>Build do EFT para o qual os pontos de medição foram verificados (0.16.9.40087).</summary>
    public const int SupportedEftBuild = 40087;

    internal static ManualLogSource Log = null!;
    internal static int EftBuild;

    void Awake()
    {
        Log = Logger;
        try
        {
            MeterConfig.Bind(Config);

            // Mesmo critério do BigBrain: FilePrivatePart do executável. O Assembly-CSharp.dll vem com versão 0.0.0.0.
            // ref: spt-bigbrain VersionChecker/TarkovVersion.cs
            EftBuild = FileVersionInfo.GetVersionInfo(BepInEx.Paths.ExecutablePath).FilePrivatePart;
            if (EftBuild != SupportedEftBuild)
            {
                Log.LogWarning($"EFT build {EftBuild} is not the supported build {SupportedEftBuild}; meter disabled.");
                MeterConfig.SelfDisabled = true;
                return;
            }

            string dir = Path.Combine(Path.GetDirectoryName(Info.Location) ?? ".", "metrics");
            FrameLoop.MetricsDir = dir;

            Probe.Calibrate();
            PatchRegistry.CalibrateHooks();
            Log.LogInfo($"hook cost: {Probe.HookNs:F0} ns per hook (pair alone: {Probe.HookNsRaw:F0} ns)");
            PatchRegistry.ApplyAll(Log);

            var go = new GameObject("TRL-BotMeter");
            DontDestroyOnLoad(go);
            go.AddComponent<FrameLoop>();

            string rel = dir.StartsWith(BepInEx.Paths.GameRootPath, StringComparison.OrdinalIgnoreCase)
                ? dir.Substring(BepInEx.Paths.GameRootPath.Length).TrimStart('\\', '/')
                : "metrics";
            Log.LogInfo($"{Name} {Version} {(MeterConfig.Enabled.Value ? "ON" : "OFF")}; files in '{rel}'. " +
                        "It records only timings, counts and technical context (no player name or ID) and sends nothing.");
        }
        catch (Exception e)
        {
            MeterConfig.SelfDisabled = true;
            Log.LogError("init failed, meter disabled: " + e);
        }
    }
}
```

### 5.3 `modded/Client/MeterConfig.cs`

```csharp
// MeterConfig.cs
using BepInEx.Configuration;

namespace TarkovRedLine.BotMeter;

internal static class MeterConfig
{
    public static ConfigEntry<bool> Enabled { get; private set; } = null!;
    public static ConfigEntry<float> SpikeMs { get; private set; } = null!;
    public static ConfigEntry<int> MaxFiles { get; private set; } = null!;
    public static ConfigEntry<int> MaxTotalMb { get; private set; } = null!;

    /// <summary>Ligado quando o medidor se desliga sozinho (erro, disco, versão do jogo). Vale até reiniciar o jogo.</summary>
    public static volatile bool SelfDisabled;

    public static void Bind(ConfigFile cfg)
    {
        Enabled = cfg.Bind(
            "General", "Enable Meter", true,
            new ConfigDescription(
                "Liga a medição de desempenho da IA dos bots. Cada raid gera um arquivo na pasta 'metrics' do mod, " +
                "só com tempos, contagens e contexto técnico (sem nome nem ID de jogador). Nada é enviado: você envia o arquivo manualmente. " +
                "Desligar fecha o arquivo da raid atual, mas não remove os ganchos do jogo: para custo zero, reinicie o jogo."));

        SpikeMs = cfg.Bind(
            "Advanced", "Spike Threshold Ms", 50f,
            new ConfigDescription(
                "Tempo de frame, em milissegundos, a partir do qual o medidor registra um pico com contexto. " +
                "Valores menores registram mais picos, mas o arquivo atinge o limite de tamanho mais cedo.",
                new AcceptableValueRange<float>(16f, 500f)));

        MaxFiles = cfg.Bind(
            "Advanced", "Max Files", 30,
            new ConfigDescription(
                "Quantidade máxima de arquivos de raid guardados. Ao passar disso, os mais antigos são apagados. O mais recente nunca é apagado.",
                new AcceptableValueRange<int>(5, 200)));

        MaxTotalMb = cfg.Bind(
            "Advanced", "Max Total Size MB", 20,
            new ConfigDescription(
                "Tamanho total máximo, em megabytes, dos arquivos de raid guardados. Ao passar disso, os mais antigos são apagados.",
                new AcceptableValueRange<int>(5, 200)));
    }
}
```

### 5.4 `modded/Client/Core/Sys.cs`

```csharp
// Core/Sys.cs
using System;
using System.Collections.Generic;

namespace TarkovRedLine.BotMeter.Core;

/// <summary>Sistemas medidos. A ordem define o índice nos vetores do Probe e das janelas.</summary>
internal static class Sys
{
    public const int Brain = 0, Mover = 1, Path = 2, Vision = 3, Hearing = 4, Cover = 5,
        SpawnBot = 6, SpawnBrain = 7, SainBot = 8, SainEnemy = 9, SainCover = 10,
        LayerA = 11, LayerB = 12, LayerC = 13, LayerOther = 14, FikaRemote = 15, Count = 16;

    public static readonly string[] Names =
    {
        "brain", "mover", "path", "vision", "hearing", "cover",
        "spawn_bot", "spawn_brain", "sain_bot", "sain_enemy", "sain_cover",
        "layer_a", "layer_b", "layer_c", "layer_other", "fika_remote"
    };

    // Dono (assembly) das camadas do BigBrain, por ordem de aparição: A, B, C. O resto vira "layer_other".
    static readonly string?[] _owners = new string?[3];
    static readonly Dictionary<Type, int> _slotByType = new();

    /// <summary>Slot de uma camada ou lógica do BigBrain, pelo assembly do tipo concreto. Só roda na thread principal.</summary>
    public static int LayerSlot(object? layer)
    {
        if (layer == null) return LayerOther;
        Type t = layer.GetType();
        if (_slotByType.TryGetValue(t, out int cached)) return cached;

        string owner = t.Assembly.GetName().Name ?? "?";
        int slot = LayerOther;
        for (int i = 0; i < _owners.Length; i++)
        {
            if (_owners[i] == owner) { slot = LayerA + i; break; }
            if (_owners[i] == null) { _owners[i] = owner; slot = LayerA + i; break; }
        }
        _slotByType[t] = slot;
        return slot;
    }

    /// <summary>Assembly dono de um slot de camada (ou "other"), para as linhas "own" do arquivo.</summary>
    public static string OwnerOf(int slot) =>
        slot >= LayerA && slot <= LayerC ? (_owners[slot - LayerA] ?? "") : "other";

    /// <summary>Chamado no início de cada sessão: as linhas "own" são por arquivo, então o mapa recomeça.</summary>
    public static void ResetOwners()
    {
        for (int i = 0; i < _owners.Length; i++) _owners[i] = null;
        _slotByType.Clear();
    }
}
```

### 5.5 `modded/Client/Core/Probe.cs`

Núcleo da medição. O teste confirmou: self(brain) 20,5 ms e self(path) 40,5 ms para 20 ms e 40 ms dormidos, e a soma dos próprios igual ao inclusivo do pai.

```csharp
// Core/Probe.cs
using System;
using System.Diagnostics;
using System.Threading;

namespace TarkovRedLine.BotMeter.Core;

/// <summary>Token devolvido por Enter e entregue a Exit. É struct: o Harmony guarda em variável local, sem alocação.</summary>
internal struct Tok
{
    public long T;
    public int Epoch;
    /// <summary>0 = ignorar, 1 = thread principal (empilhado), 2 = outra thread.</summary>
    public sbyte Kind;
}

internal struct LayerTok
{
    public Tok Tok;
    public int Sys;
}

/// <summary>
/// Cronômetro por sistema com tempo próprio (self) e inclusivo. Na thread principal usa uma pilha para que o tempo
/// de um sistema aninhado não seja contado duas vezes. Em outras threads só soma o tempo inclusivo, à parte.
/// </summary>
internal static class Probe
{
    const int MaxDepth = 64;

    static readonly long[] ChildTicks = new long[MaxDepth + 2];
    static int _depth;

    internal static int MainThreadId;
    internal static volatile bool Active;
    internal static int Epoch;

    internal static readonly long[] SelfTicks = new long[Sys.Count];
    internal static readonly long[] InclTicks = new long[Sys.Count];
    internal static readonly int[] Calls = new int[Sys.Count];
    internal static readonly long[] OffThreadTicks = new long[Sys.Count];

    /// <summary>
    /// Custo de um gancho completo (par Enter/Exit dentro do trampolim do Harmony), em nanossegundos, calibrado no Awake
    /// por PatchRegistry.CalibrateHooks. Enquanto não houver essa calibração, vale o custo do par puro (HookNsRaw).
    /// </summary>
    internal static double HookNs = 100;

    /// <summary>Custo do par Enter/Exit sem o Harmony (Calibrate).</summary>
    internal static double HookNsRaw = 100;

    public static Tok Enter()
    {
        if (!Active) return default;
        Tok tok;
        tok.T = Stopwatch.GetTimestamp();
        tok.Epoch = Epoch;
        if (Environment.CurrentManagedThreadId == MainThreadId)
        {
            if (_depth >= MaxDepth) return default;
            _depth++;
            ChildTicks[_depth] = 0;
            tok.Kind = 1;
        }
        else
        {
            tok.Kind = 2;
        }
        return tok;
    }

    public static void Exit(int sys, Tok tok)
    {
        if (tok.Kind == 0 || tok.Epoch != Epoch) return;
        long dt = Stopwatch.GetTimestamp() - tok.T;
        if (tok.Kind == 2)
        {
            Interlocked.Add(ref OffThreadTicks[sys], dt);
            return;
        }

        int d = _depth;
        if (d <= 0) return;
        long self = dt - ChildTicks[d];
        if (self < 0) self = 0;
        _depth = d - 1;
        ChildTicks[d - 1] += dt;

        SelfTicks[sys] += self;
        InclTicks[sys] += dt;
        Calls[sys]++;
    }

    /// <summary>Zera os acumuladores do frame. Também recupera uma pilha desbalanceada.</summary>
    public static void ResetFrame()
    {
        _depth = 0;
        Array.Clear(SelfTicks, 0, Sys.Count);
        Array.Clear(InclTicks, 0, Sys.Count);
        Array.Clear(Calls, 0, Sys.Count);
    }

    public static void ResetAll()
    {
        ResetFrame();
        Array.Clear(OffThreadTicks, 0, Sys.Count);
    }

    public static double TicksToMs(long ticks) => ticks * 1000.0 / Stopwatch.Frequency;

    /// <summary>Mede o custo de um par Enter/Exit. Chamar no Awake, na thread principal.</summary>
    public static void Calibrate()
    {
        MainThreadId = Environment.CurrentManagedThreadId;
        bool was = Active;
        Active = true;
        Epoch++;
        const int N = 200_000;
        long t0 = Stopwatch.GetTimestamp();
        for (int i = 0; i < N; i++)
        {
            Tok tok = Enter();
            Exit(Sys.Brain, tok);
        }
        long dt = Stopwatch.GetTimestamp() - t0;
        HookNsRaw = HookNs = dt * 1e9 / Stopwatch.Frequency / N;
        Active = was;
        Epoch++;
        ResetAll();
    }
}
```

### 5.6 `modded/Client/Core/LogHistogram.cs`

```csharp
// Core/LogHistogram.cs
using System;

namespace TarkovRedLine.BotMeter.Core;

/// <summary>
/// Histograma de tempos em buckets logarítmicos (base 1,2, de 1 µs a cerca de 2 s). Não aloca ao adicionar.
/// Os percentis são aproximados: erro relativo de até cerca de 10%. O máximo e a soma são exatos.
/// </summary>
internal sealed class LogHistogram
{
    public const int Buckets = 80;
    const double Base = 1.2;
    static readonly double InvLogBase = 1.0 / Math.Log(Base);

    readonly int[] _c = new int[Buckets];

    public int Count { get; private set; }
    public float Max { get; private set; }
    public double Sum { get; private set; }

    public void Add(float ms)
    {
        if (float.IsNaN(ms) || ms < 0f) ms = 0f;
        Count++;
        Sum += ms;
        if (ms > Max) Max = ms;

        double us = ms * 1000.0;
        int b = us <= 1.0 ? 0 : (int)(Math.Log(us) * InvLogBase) + 1;
        if (b >= Buckets) b = Buckets - 1;
        _c[b]++;
    }

    /// <summary>Percentil p (0 a 1) em milissegundos. Devolve 0 se vazio.</summary>
    public float Percentile(double p)
    {
        if (Count == 0) return 0f;
        int target = (int)Math.Ceiling(p * Count);
        if (target < 1) target = 1;
        int acc = 0;
        for (int b = 0; b < Buckets; b++)
        {
            acc += _c[b];
            if (acc >= target) return Math.Min(BucketMidMs(b), Max);
        }
        return Max;
    }

    static float BucketMidMs(int b) => b == 0 ? 0.0005f : (float)(Math.Pow(Base, b - 0.5) / 1000.0);

    public void Reset()
    {
        Array.Clear(_c, 0, Buckets);
        Count = 0;
        Max = 0f;
        Sum = 0.0;
    }
}
```

### 5.7 `modded/Client/Core/Window.cs`

```csharp
// Core/Window.cs
using System;
using TarkovRedLine.BotMeter.Output;

namespace TarkovRedLine.BotMeter.Core;

/// <summary>Agregados de uma janela de tempo (1 s no começo da raid, 10 s depois). Reaproveitada, sem alocar.</summary>
internal sealed class Window
{
    public readonly LogHistogram Frame = new();
    public readonly LogHistogram Close = new();
    public readonly LogHistogram[] Self = new LogHistogram[Sys.Count];
    public readonly double[] InclMs = new double[Sys.Count];
    public readonly long[] Calls = new long[Sys.Count];
    public readonly int[] ActiveFrames = new int[Sys.Count];

    public double StartT;
    public char Phase = 'c';
    public int Frames, UnfocusedFrames, GcCollections;
    public double AllocSumKb, AllocMaxKb;

    public bool BotsAvailable;
    public int BotSamples;
    public readonly int[] BotMin = new int[3], BotMax = new int[3];
    public readonly long[] BotSum = new long[3];
    public int Retained, RetainedDead;

    /// <summary>Jogadores remotos vivos (ObservedPlayer do FIKA), mínimo, soma e máximo das amostras de 1 s.</summary>
    public int RemoteSamples, RemoteMin, RemoteMax;
    public long RemoteSum;

    public Window()
    {
        for (int i = 0; i < Sys.Count; i++) Self[i] = new LogHistogram();
    }

    public void Reset(double startT, char phase)
    {
        StartT = startT;
        Phase = phase;
        Frame.Reset();
        Close.Reset();
        for (int i = 0; i < Sys.Count; i++) Self[i].Reset();
        Array.Clear(InclMs, 0, Sys.Count);
        Array.Clear(Calls, 0, Sys.Count);
        Array.Clear(ActiveFrames, 0, Sys.Count);
        Frames = UnfocusedFrames = GcCollections = 0;
        AllocSumKb = AllocMaxKb = 0;
        BotsAvailable = false;
        BotSamples = 0;
        for (int i = 0; i < 3; i++) { BotMin[i] = int.MaxValue; BotMax[i] = 0; BotSum[i] = 0; }
        Retained = RetainedDead = 0;
        RemoteSamples = 0;
        RemoteMin = int.MaxValue;
        RemoteMax = 0;
        RemoteSum = 0;
    }

    public void AddBots(in BotCounts c)
    {
        Retained = c.Retained;
        RetainedDead = c.RetainedDead;
        if (c.RemoteKnown)
        {
            RemoteSamples++;
            if (c.Remote < RemoteMin) RemoteMin = c.Remote;
            if (c.Remote > RemoteMax) RemoteMax = c.Remote;
            RemoteSum += c.Remote;
        }
        if (!c.Available) return;
        BotsAvailable = true;
        BotSamples++;
        Track(0, c.Awake);
        Track(1, c.Asleep);
        Track(2, c.Dead);
    }

    void Track(int i, int v)
    {
        if (v < BotMin[i]) BotMin[i] = v;
        if (v > BotMax[i]) BotMax[i] = v;
        BotSum[i] += v;
    }

    static void P4(LineBuilder b, LogHistogram h) =>
        b.Ch('[').Ms(h.Percentile(0.50)).Ch(',').Ms(h.Percentile(0.95)).Ch(',').Ms(h.Percentile(0.99)).Ch(',').Ms(h.Max).Ch(']');

    void Bots(LineBuilder b, string key, int i)
    {
        b.Raw(",\"").Raw(key).Raw("\":[");
        if (BotSamples == 0) b.Raw("0,0,0");
        else b.Int(BotMin[i]).Ch(',').Ms((double)BotSum[i] / BotSamples).Ch(',').Int(BotMax[i]);
        b.Ch(']');
    }

    /// <summary>Uma linha JSON da janela. hookEstMs = custo estimado dos ganchos nesta janela.</summary>
    public void Write(LineBuilder b, double endT, double hookEstMs, bool light, int dropped, double[] offMs)
    {
        b.Raw("{\"k\":\"w\",\"t0\":").Ms(StartT).Raw(",\"t1\":").Ms(endT);
        b.Raw(",\"ph\":\"").Ch(Phase).Raw("\",\"n\":").Int(Frames).Raw(",\"unf\":").Int(UnfocusedFrames);
        b.Raw(",\"frame\":");
        P4(b, Frame);

        b.Raw(",\"bots\":{\"on\":").Int(BotsAvailable ? 1 : 0);
        Bots(b, "awake", 0);
        Bots(b, "asleep", 1);
        Bots(b, "dead", 2);
        b.Raw(",\"remote\":[");
        if (RemoteSamples == 0) b.Raw("0,0,0");
        else b.Int(RemoteMin).Ch(',').Ms((double)RemoteSum / RemoteSamples).Ch(',').Int(RemoteMax);
        b.Ch(']');
        b.Raw(",\"retained\":").Int(Retained).Raw(",\"retained_dead\":").Int(RetainedDead).Ch('}');

        b.Raw(",\"gc\":{\"n\":").Int(GcCollections).Raw(",\"alloc_kb_avg\":")
         .Ms(Frames > 0 ? AllocSumKb / Frames : 0).Raw(",\"alloc_kb_max\":").Ms(AllocMaxKb).Ch('}');

        b.Raw(",\"sys\":{");
        bool first = true;
        for (int s = 0; s < Sys.Count; s++)
        {
            if (Calls[s] == 0 && offMs[s] <= 0) continue;
            if (!first) b.Ch(',');
            first = false;
            b.Ch('"').Raw(Sys.Names[s]).Raw("\":{\"n\":").Int(Calls[s]).Raw(",\"fr\":").Int(ActiveFrames[s])
             .Raw(",\"self\":");
            P4(b, Self[s]);
            b.Raw(",\"sum\":").Ms(Self[s].Sum).Raw(",\"incl\":").Ms(InclMs[s]).Raw(",\"off\":").Ms(offMs[s]).Ch('}');
        }
        b.Ch('}');

        b.Raw(",\"meter\":{\"close\":");
        P4(b, Close);
        b.Raw(",\"hook_est_ms\":").Ms(hookEstMs).Raw(",\"light\":").Int(light ? 1 : 0).Ch('}');
        b.Raw(",\"drop\":").Int(dropped).Ch('}').Nl();
    }
}

/// <summary>Caixa-preta: os últimos 5 s de detalhe por frame, em memória pré-alocada (1200 frames = 5 s a 240 FPS).</summary>
internal sealed class FrameRing
{
    const int Cap = 1200;
    readonly float[] _t = new float[Cap];
    readonly float[] _frame = new float[Cap];
    readonly float[] _sys = new float[Cap * Sys.Count];
    int _head, _count;

    public void Clear()
    {
        _head = _count = 0;
    }

    public void Push(float t, float frameMs)
    {
        int i = _head;
        _t[i] = t;
        _frame[i] = frameMs;
        int o = i * Sys.Count;
        for (int s = 0; s < Sys.Count; s++) _sys[o + s] = (float)Probe.TicksToMs(Probe.SelfTicks[s]);
        _head = (i + 1) % Cap;
        if (_count < Cap) _count++;
    }

    /// <summary>
    /// Escreve "d":[[t,frame,s0..sN],...]. O último segundo sai frame a frame; o resto é amostrado
    /// para caber em cerca de 120 linhas. Valores zero saem como "0".
    /// </summary>
    public void Dump(LineBuilder b, float now, float seconds)
    {
        int older = 0;
        for (int k = 0; k < _count; k++)
        {
            int i = (_head - _count + k + Cap) % Cap;
            if (_t[i] >= now - seconds && _t[i] < now - 1f) older++;
        }
        int step = Math.Max(1, (older + 119) / 120);

        b.Raw(",\"d\":[");
        bool first = true;
        int seen = 0;
        for (int k = 0; k < _count; k++)
        {
            int i = (_head - _count + k + Cap) % Cap;
            float t = _t[i];
            if (t < now - seconds) continue;
            if (t < now - 1f && (seen++ % step) != 0) continue;
            if (!first) b.Ch(',');
            first = false;
            b.Ch('[').Ms2(t).Ch(',').Ms2(_frame[i]);
            int o = i * Sys.Count;
            for (int s = 0; s < Sys.Count; s++) b.Ch(',').Ms2(_sys[o + s]);
            b.Ch(']');
        }
        b.Ch(']');
    }
}
```

### 5.8 `modded/Client/Core/BotCensus.cs`

```csharp
// Core/BotCensus.cs
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Comfort.Common;
using EFT;
using HarmonyLib;

namespace TarkovRedLine.BotMeter.Core;

/// <summary>Contagem de bots por estado, uma vez por segundo (não por frame). Não aloca.</summary>
internal static class BotCensus
{
    // Jogador remoto do FIKA, resolvido por nome (sem referência de compilação). Ausente fora do FIKA.
    // ref: Fika.Core/Main/Players/ObservedPlayer.cs:42 (modded-V4-teste-sync, Fika.Core 2.10.5)
    static readonly Type? _observed = AccessTools.TypeByName("Fika.Core.Main.Players.ObservedPlayer");

    // O campo do conjunto de bots é ofuscado (HashSet_0): resolvido pelo tipo, nunca pelo nome (AP-09).
    // ref: Assembly-CSharp/BotsClass.cs:36
    static readonly AccessTools.FieldRef<BotsClass, HashSet<BotOwner>>? _set = ResolveSet();

    // A lista estática vive numa classe ofuscada: resolvida pelo tipo do campo (List<BotPersonalStats>).
    // ref: Assembly-CSharp/GClass628.cs:9 (BotsGlobalStaistics, rótulo 4.1)
    static readonly List<BotPersonalStats>? _retained = ResolveRetained();

    static AccessTools.FieldRef<BotsClass, HashSet<BotOwner>>? ResolveSet()
    {
        try
        {
            FieldInfo? f = typeof(BotsClass)
                .GetFields(BindingFlags.Public | BindingFlags.Instance)
                .FirstOrDefault(x => x.FieldType == typeof(HashSet<BotOwner>));
            return f == null ? null : AccessTools.FieldRefAccess<BotsClass, HashSet<BotOwner>>(f);
        }
        catch (Exception)
        {
            return null;
        }
    }

    static List<BotPersonalStats>? ResolveRetained()
    {
        try
        {
            foreach (Type t in typeof(BotPersonalStats).Assembly.GetTypes())
            {
                FieldInfo? f = t
                    .GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static)
                    .FirstOrDefault(x => x.FieldType == typeof(List<BotPersonalStats>));
                if (f != null) return f.GetValue(null) as List<BotPersonalStats>;
            }
        }
        catch (Exception)
        {
            // sem a lista, o campo fica fora do arquivo
        }
        return null;
    }

    public static BotCounts Sample()
    {
        BotCounts c = default;

        if (_retained != null)
        {
            c.Retained = _retained.Count;
            foreach (BotPersonalStats s in _retained)
            {
                if (s.Owner != null && s.Owner.IsDead) c.RetainedDead++;
            }
        }

        // Jogadores remotos vivos. ref: Assembly-CSharp/EFT/GameWorld.cs:556 (AllAlivePlayersList)
        GameWorld? gw = Singleton<GameWorld>.Instantiated ? Singleton<GameWorld>.Instance : null;
        if (_observed != null && gw != null)
        {
            c.RemoteKnown = true;
            List<Player> all = gw.AllAlivePlayersList;
            for (int i = 0; i < all.Count; i++)
            {
                if (_observed.IsInstanceOfType(all[i])) c.Remote++;
            }
        }

        // ref: Assembly-CSharp/AILootPointsCluster.cs:253 — Singleton<IBotGame>.Instance?.BotsController
        // No cliente do FIKA não há BotsController: os bots são jogadores remotos.
        BotsClass? bots = Singleton<IBotGame>.Instance?.BotsController?.Bots;
        if (bots == null || _set == null) return c;

        c.Available = true;
        foreach (BotOwner b in _set(bots))
        {
            if (b.IsDead) c.Dead++;
            // ref: Assembly-CSharp/BotStandBy.cs:30 e BotStandByType.cs:1-7 — paused = IA suspensa
            else if (b.StandBy != null && b.StandBy.StandByType == BotStandByType.paused) c.Asleep++;
            else c.Awake++;
        }
        return c;
    }
}
```

### 5.8a `modded/Client/Core/BotCounts.cs`

Contagens do censo de 1 s, num tipo sem dependência do jogo (a `Window` e os testes usam este).

```csharp
// Core/BotCounts.cs
namespace TarkovRedLine.BotMeter.Core;

/// <summary>Contagens de 1 s do censo. Sem dependência do jogo: a Window e os testes usam este tipo.</summary>
internal struct BotCounts
{
    public bool Available;
    public int Awake, Asleep, Dead;
    /// <summary>Tamanho da lista estática de estatísticas por bot, que o jogo nunca esvazia (achado I-17).</summary>
    public int Retained;
    /// <summary>Quantos bots da lista estática já estão mortos.</summary>
    public int RetainedDead;
    /// <summary>Jogadores remotos vivos (ObservedPlayer do FIKA). Só vale se RemoteKnown (FIKA presente e mundo existe).</summary>
    public bool RemoteKnown;
    public int Remote;
}
```

### 5.9 `modded/Client/Core/Session.cs`

```csharp
// Core/Session.cs
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using BepInEx.Bootstrap;
using EFT;
using TarkovRedLine.BotMeter.Context;
using TarkovRedLine.BotMeter.Output;
using TarkovRedLine.BotMeter.Patches;
using UnityEngine;
using UnityEngine.Rendering;

namespace TarkovRedLine.BotMeter.Core;

/// <summary>Uma raid medida nesta máquina: do primeiro frame do mundo até o OnDestroy. Teardown idempotente.</summary>
internal sealed class Session
{
    public static Session? Current { get; private set; }

    /// <summary>Acima deste tamanho de arquivo (teto rígido) o medidor para de gravar tudo, menos a linha final.</summary>
    const long HardCapBytes = 2 * 1024 * 1024;
    const double MeterBudgetMs = 0.1;
    /// <summary>Uma sessão que nunca saiu do carregamento e durou menos que isto é "saída antes de carregar": o arquivo é apagado.</summary>
    const double DiscardLoadingBelowS = 120.0;

    // Mundo e instante do último OnGameStarted, guardados mesmo sem sessão aberta (sessão aberta depois do aviso, por
    // exemplo ao religar o medidor no F12, começa direto em início ou regime).
    static int _startedWorldId;
    static double _startedRealT = -1;

    readonly GameWorld _world;
    readonly FileSink _sink;
    readonly SessionPacer _p;
    readonly bool _checkFocus, _appended;
    readonly LineBuilder _line = new(60 * 1024);
    readonly Window _w = new();
    readonly FrameRing _ring = new();
    readonly double[] _offMs = new double[Sys.Count];
    readonly bool[] _ownWritten = new bool[3];
    readonly double _t0;

    string _map;
    double _nextCensus, _deathT = -1;
    int _gcPrev, _lightStreak, _windowsWritten;
    long _memPrev, _frames;
    bool _ending, _ended, _truncated, _skipNext;
    BotCounts _last;

    Session(GameWorld world, FileSink sink, SessionPacer pacer, string map, bool checkFocus, bool appended)
    {
        _world = world;
        _sink = sink;
        _p = pacer;
        _map = map;
        _checkFocus = checkFocus;
        _appended = appended;
        _t0 = Time.realtimeSinceStartupAsDouble;
        _gcPrev = GC.CollectionCount(0);
        _memPrev = GC.GetTotalMemory(false);
        _w.Reset(0, _p.Phase);
    }

    double Now => Time.realtimeSinceStartupAsDouble - _t0;

    /// <summary>O jogo avisou o fim do carregamento (postfix de GameWorld.OnGameStarted). Vale com ou sem sessão aberta.</summary>
    public static void NoteGameStarted(GameWorld gw)
    {
        _startedWorldId = gw.GetInstanceID();
        _startedRealT = Time.realtimeSinceStartupAsDouble;
        Current?.OnGameStarted();
    }

    /// <summary>Segundos desde o OnGameStarted deste mundo, ou -1 se a sessão abre antes do aviso.</summary>
    static double StartedSince(GameWorld gw) =>
        _startedRealT >= 0 && _startedWorldId == gw.GetInstanceID() ? Time.realtimeSinceStartupAsDouble - _startedRealT : -1;

    public static Session? TryBegin(GameWorld gw, string dir)
    {
        FileSink? sink = null;
        try
        {
            Directory.CreateDirectory(dir);
            // O jogo só atribui o mapa no fim do carregamento (BaseLocalGame-1.cs:574, NetworkGame-1.cs:551): pode estar vazio aqui.
            string map = gw.LocationId ?? "";
            string raid = FikaBridge.RaidId();
            string join = FikaBridge.JoinKind();
            string inst = InstallId(dir);
            // O arquivo novo ainda vai nascer: a pasta termina com no máximo "Max Files" arquivos.
            Retention.Apply(dir, Math.Max(1, MeterConfig.MaxFiles.Value - 1), MeterConfig.MaxTotalMb.Value * 1024L * 1024L);

            // Reconexão na mesma raid: continua o arquivo anterior se as condições batem; senão abre um novo que aponta para ele.
            ContinuationResult cont = default;
            if (join == "reconnect") cont = Continuation.TryFind(dir, map, raid, 30, HardCapBytes);

            bool appended = false;
            if (cont.Path != null)
            {
                try
                {
                    sink = new FileSink(cont.Path, append: true);
                    appended = true;
                }
                catch (IOException)
                {
                    sink = null; // aberto por outra instância: cai para arquivo novo
                }
            }
            sink ??= OpenNew(dir, map, inst);

            // Servidor sem janela (batchmode, sem GPU ou headless do FIKA) pode reportar "sem foco" o tempo todo.
            bool checkFocus = !Application.isBatchMode
                && SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null
                && FikaBridge.Mode() != "headless";

            double since = StartedSince(gw);
            Sys.ResetOwners();
            var s = new Session(gw, sink, new SessionPacer(0, since), map, checkFocus, appended);
            if (appended) s.WriteReconnect(cont.NeedsNewline, cont.AfterEnd);
            else s.WriteHeader(join, raid, inst, cont.Path == null ? "" : Path.GetFileName(cont.Path), since, checkFocus);

            Probe.ResetAll();
            Probe.Epoch++;
            Probe.Active = true;
            Current = s;
            return s;
        }
        catch (Exception e)
        {
            BotMeterPlugin.Log.LogWarning("session start failed, meter disabled: " + e.Message);
            MeterConfig.SelfDisabled = true;
            try { sink?.Dispose(); } // não deixa o arquivo e a thread de gravação abertos
            catch (Exception) { /* nada a fazer */ }
            return null;
        }
    }

    /// <summary>Abre um arquivo novo. Se o nome já existir (religar o medidor no mesmo instante), tenta com sufixo antes de desistir.</summary>
    static FileSink OpenNew(string dir, string map, string inst)
    {
        string baseName = NewName(map, inst);
        for (int i = 0; ; i++)
        {
            string name = i == 0 ? baseName : baseName.Substring(0, baseName.Length - ".jsonl".Length) + "_" + (i + 1) + ".jsonl";
            string path = Path.Combine(dir, name);
            try { return new FileSink(path, append: false); }
            catch (IOException) when (i < 4 && File.Exists(path)) { /* nome em uso: próximo sufixo */ }
        }
    }

    static string NewName(string map, string inst)
    {
        char[] m = map.Length == 0 ? "unk".ToCharArray() : map.ToCharArray();
        for (int i = 0; i < m.Length; i++) if (!char.IsLetterOrDigit(m[i])) m[i] = '_';
        return "raid_" + DateTime.UtcNow.ToString("yyyyMMdd_HHmmss_fff") + "_" + new string(m) + "_" + inst.Substring(0, 8) + ".jsonl";
    }

    /// <summary>Identificador aleatório da instalação (não é ligado a nenhuma conta).</summary>
    static string InstallId(string dir)
    {
        string p = Path.Combine(dir, "install.id");
        try
        {
            if (File.Exists(p)) { string t = File.ReadAllText(p).Trim(); if (t.Length >= 8) return t; }
            string id = Guid.NewGuid().ToString("N");
            File.WriteAllText(p, id);
            return id;
        }
        catch (Exception)
        {
            return Guid.NewGuid().ToString("N");
        }
    }

    void Emit()
    {
        if (!_line.Overflow && !_sink.Failed) _sink.TryWrite(_line.Buffer, _line.Length);
        _line.Clear();
    }

    static string UtcNow() => DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ");

    void WriteHeader(string join, string raid, string inst, string continues, double since, bool focusGate)
    {
        BotCounts c = BotCensus.Sample();
        bool noGpu = SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null;

        var mods = new List<string>();
        foreach (var kv in Chainloader.PluginInfos) mods.Add(kv.Key + "@" + kv.Value.Metadata.Version);
        // Ganchos de alta frequência já removidos pelo modo leve nesta execução do jogo: também não aparecem nos dados.
        var missing = new List<string>(PatchRegistry.Missing);
        foreach (string m in PatchRegistry.LightRemoved) missing.Add(m + "(light)");

        var h = new HeaderData
        {
            Meter = BotMeterPlugin.Version, Eft = BotMeterPlugin.EftBuild, Map = _map, Mode = FikaBridge.Mode(),
            Join = join, Raid = raid, Inst = inst, Utc = UtcNow(), Continues = continues,
            MidRaid = since >= 0, SinceStartS = Math.Max(0, since), FocusGate = focusGate,
            HookNs = Probe.HookNs, HookNsRaw = Probe.HookNsRaw, Light0 = PatchRegistry.LightMode,
            Mem0Mb = GC.GetTotalMemory(false) / (1024 * 1024), Retained0 = c.Retained,
            // Hardware básico. Não grava nome da máquina, do usuário do sistema nem identificador do aparelho.
            Cpu = SystemInfo.processorType, Cores = SystemInfo.processorCount, RamMb = SystemInfo.systemMemorySize,
            Gpu = noGpu ? "n/d" : SystemInfo.graphicsDeviceName, VramMb = noGpu ? 0 : SystemInfo.graphicsMemorySize,
            Res = Screen.width + "x" + Screen.height, Quality = QualitySettings.GetQualityLevel(),
            Mods = mods.ToArray(), PatchMissing = missing.ToArray(),
        };
        LineWriters.Header(_line, h);
        Emit();
    }

    void WriteReconnect(bool needsNewline, bool afterEnd)
    {
        LineWriters.Reconnect(_line, needsNewline, UtcNow(), afterEnd);
        Emit();
    }

    /// <summary>Se o mapa ainda não era conhecido na abertura, grava a linha "m" assim que o jogo o atribuir.</summary>
    void LearnMap(double now)
    {
        if (_map.Length > 0) return;
        string m = _world.LocationId ?? "";
        if (m.Length == 0) return;
        _map = m;
        LineWriters.MapKnown(_line, now, m);
        Emit();
    }

    public void OnGameStarted()
    {
        if (_ended || _ending || _p.Phase != 'c') return;
        double now = Now;
        LearnMap(now);
        RollWindow(now);
        _p.OnGameStarted(now);
        _w.Reset(now, _p.Phase);
        _p.StartWindow(now);
        CheckSinkFailure();
    }

    /// <summary>Chamado pelo FrameLoop no LateUpdate, uma vez por frame. Fecha o frame que acabou.</summary>
    public void CloseFrame()
    {
        if (_ended || _ending || _truncated) return;
        long c0 = Stopwatch.GetTimestamp();
        double now = Now;

        // Tempo do frame = intervalo entre dois fechamentos, na mesma base do Probe. Time.unscaledDeltaTime seria o
        // frame anterior: o pico apontaria para o sistema errado.
        double frameMs = _p.FrameMs(now);
        bool skip = frameMs < 0 || _skipNext;
        _skipNext = false;

        if (_checkFocus && !Application.isFocused)
        {
            _w.UnfocusedFrames++;
            _skipNext = true; // o primeiro frame depois de voltar o foco carrega todo o tempo parado
            Probe.ResetFrame();
            return;
        }
        if (skip)
        {
            Probe.ResetFrame();
            return;
        }

        if (_p.TryAdvance(now))
        {
            RollWindow(now);
            _w.Reset(now, _p.Phase);
            _p.StartWindow(now);
            if (CheckSinkFailure()) return;
        }

        _frames++;
        _w.Frames++;
        _w.Frame.Add((float)frameMs);
        for (int s = 0; s < Sys.Count; s++)
        {
            _w.Self[s].Add((float)Probe.TicksToMs(Probe.SelfTicks[s]));
            if (Probe.Calls[s] > 0)
            {
                _w.ActiveFrames[s]++;
                _w.Calls[s] += Probe.Calls[s];
                _w.InclMs[s] += Probe.TicksToMs(Probe.InclTicks[s]);
            }
        }

        // Alocação por frame (aproximada): diferença do heap gerenciado quando não houve coleta no frame.
        int gc = GC.CollectionCount(0);
        long mem = GC.GetTotalMemory(false);
        if (gc != _gcPrev)
        {
            _w.GcCollections += gc - _gcPrev;
            _gcPrev = gc;
        }
        else
        {
            double kb = (mem - _memPrev) / 1024.0;
            if (kb > 0)
            {
                _w.AllocSumKb += kb;
                if (kb > _w.AllocMaxKb) _w.AllocMaxKb = kb;
            }
        }
        _memPrev = mem;

        _ring.Push((float)now, (float)frameMs);
        if (frameMs >= MeterConfig.SpikeMs.Value) OnSpike(now, (float)frameMs);
        Probe.ResetFrame();

        if (now >= _nextCensus)
        {
            _nextCensus = now + 1.0;
            _last = BotCensus.Sample();
            _w.AddBots(_last);
            PollDeath(now);
            LearnMap(now);
        }

        if (_p.WindowDue(now))
        {
            RollWindow(now);
            _w.Reset(now, _p.Phase);
            _p.StartWindow(now);
            if (CheckSinkFailure()) return;
        }

        _w.Close.Add((float)Probe.TicksToMs(Stopwatch.GetTimestamp() - c0));
    }

    void PollDeath(double now)
    {
        if (_deathT >= 0) return;
        var p = _world.MainPlayer;
        if (p != null && p.HealthController != null && !p.HealthController.IsAlive) _deathT = now;
    }

    void OnSpike(double now, float frameMs)
    {
        if (!_p.CanSpike(now, _sink.BytesWritten, out bool detail)) return;

        int dom = -1;
        long best = 0;
        for (int s = 0; s < Sys.Count; s++)
        {
            if (Probe.SelfTicks[s] > best) { best = Probe.SelfTicks[s]; dom = s; }
        }
        double domMs = Probe.TicksToMs(best);
        string domName = dom >= 0 && domMs >= frameMs * 0.5 ? Sys.Names[dom] : "other";

        for (int attempt = 0; attempt < 2; attempt++)
        {
            LineWriters.Spike(_line, now, _p.Phase, frameMs, domName, domMs, _map,
                _last.Awake, _last.Asleep, _last.Dead, detail ? _ring : null, (float)now);
            if (!_line.Overflow) break;
            _line.Clear();
            detail = false; // não coube com o detalhe: grava o pico sem ele
        }
        Emit();
        _p.CommitSpike(now, detail);
    }

    /// <summary>Fecha a janela atual e grava a linha. Nunca chama End: o chamador confere CheckSinkFailure depois.</summary>
    void RollWindow(double endT)
    {
        if (_truncated || (_w.Frames == 0 && _w.UnfocusedFrames == 0)) return;
        if (_sink.BytesWritten >= HardCapBytes)
        {
            _truncated = true; // raid muito longa: para de medir e de gravar, só a linha final ainda sai
            Probe.Active = false;
            return;
        }

        long calls = 0;
        for (int s = 0; s < Sys.Count; s++)
        {
            calls += _w.Calls[s];
            long off = System.Threading.Interlocked.Exchange(ref Probe.OffThreadTicks[s], 0);
            _offMs[s] = Probe.TicksToMs(off);
        }

        for (int i = 0; i < 3; i++)
        {
            string owner = Sys.OwnerOf(Sys.LayerA + i);
            if (_ownWritten[i] || owner.Length == 0) continue;
            _ownWritten[i] = true;
            LineWriters.Own(_line, Sys.Names[Sys.LayerA + i], owner);
            Emit();
        }

        double hookEstMs = calls * Probe.HookNs / 1e6;
        _w.Write(_line, endT, hookEstMs, PatchRegistry.LightMode, _sink.Dropped, _offMs);
        Emit();
        _windowsWritten++;

        // Autoproteção: se o custo do próprio medidor passa da meta por 3 janelas seguidas, tira os ganchos de alta frequência.
        double perFrame = (_w.Close.Sum + hookEstMs) / Math.Max(1, _w.Frames);
        if (perFrame > MeterBudgetMs) _lightStreak++;
        else _lightStreak = 0;
        if (_lightStreak >= 3 && !PatchRegistry.LightMode) PatchRegistry.EnterLightMode();
    }

    /// <summary>Se a gravação falhou, desliga o medidor e fecha a sessão. Chamado só de fora de RollWindow e End.</summary>
    bool CheckSinkFailure()
    {
        if (!_sink.Failed || _ended || _ending) return false;
        MeterConfig.SelfDisabled = true;
        BotMeterPlugin.Log.LogWarning("write failed, meter disabled for this session");
        End("sink_failed");
        return true;
    }

    public void End(string reason)
    {
        if (_ended || _ending) return;
        _ending = true;
        double now = Now;
        try
        {
            LearnMap(now);
            RollWindow(now);
            BotCounts c = BotCensus.Sample();
            LineWriters.End(_line, now, reason, _frames, _p.SpikesSent, _p.SpikesSkipped, _deathT, _deathT >= 0,
                _sink.Dropped, _truncated, GC.GetTotalMemory(false) / (1024 * 1024), c.Retained, c.RetainedDead);
            Emit();
        }
        catch (Exception)
        {
            // fim de sessão nunca lança para o jogo
        }
        finally
        {
            _ended = true;
            Probe.Active = false;
            if (Current == this) Current = null;
            _sink.Dispose();
            DiscardIfEmpty(now);
        }
    }

    /// <summary>
    /// Saída antes de a raid começar (a sessão nunca saiu do carregamento e durou pouco) ou arquivo novo sem nenhuma janela
    /// nem pico: não fica na pasta. Arquivo continuado (reconexão) nunca é apagado. Uma sessão longa que ficou no
    /// carregamento (o aviso de início nunca chegou) é mantida: as janelas de carregamento têm valor.
    /// </summary>
    void DiscardIfEmpty(double now)
    {
        if (_appended) return;
        bool leftBeforeLoaded = _p.Phase == 'c' && now < DiscardLoadingBelowS;
        bool noData = _windowsWritten == 0 && _p.SpikesSent == 0;
        if (!leftBeforeLoaded && !noData) return;
        try { File.Delete(_sink.Path); }
        catch (Exception) { /* fica; a retenção cuida */ }
    }
}
```

### 5.9a `modded/Client/Core/SessionPacer.cs`

Regras de tempo da sessão sem nenhuma dependência do Unity, para poderem ser testadas (5.17).

```csharp
// Core/SessionPacer.cs
using System;

namespace TarkovRedLine.BotMeter.Core;

/// <summary>
/// Regras de tempo de uma sessão, sem nenhuma dependência do Unity (por isso é testável): tempo do frame,
/// fases (c carregando, i início, r regime), duração da janela e orçamento de picos.
/// Todos os tempos são segundos do relógio monotônico da sessão.
/// </summary>
internal sealed class SessionPacer
{
    public const double LoadingWindowS = 1.0, StartWindowS = 1.0, RegimeWindowS = 10.0;
    public const double StartPhaseS = 60.0;
    /// <summary>Rede de segurança: se o OnGameStarted nunca chegar, a fase c vira regime depois disto.</summary>
    public const double MaxLoadingS = 600.0;
    public const int MaxSpikes = 50, MaxLoadingSpikes = 3, MaxStartSpikes = 20, MaxDetailSpikes = 20;
    public const double MinSpikeGapS = 5.0;
    /// <summary>Acima deste tamanho de arquivo o medidor para de gravar picos.</summary>
    public const long MaxSpikeFileBytes = 1024 * 1024;

    public char Phase { get; private set; }
    public double WindowStart { get; private set; }
    /// <summary>Instante em que o jogo avisou o fim do carregamento (ou -1 se ainda não avisou).</summary>
    public double StartedAt { get; private set; } = -1;

    public int SpikesSent { get; private set; }
    public int SpikesSkipped { get; private set; }
    public int SpikesDetail { get; private set; }
    int _spikesLoading, _spikesStart;

    double _prevClose = -1, _lastSpikeT = -1e9;
    readonly double _t0;

    /// <param name="sinceStartS">Segundos desde o OnGameStarted, quando a sessão abre depois dele (senão, negativo).</param>
    public SessionPacer(double now, double sinceStartS)
    {
        _t0 = now;
        WindowStart = now;
        if (sinceStartS < 0)
        {
            Phase = 'c';
        }
        else
        {
            StartedAt = now - sinceStartS;
            Phase = sinceStartS < StartPhaseS ? 'i' : 'r';
        }
    }

    /// <summary>
    /// Tempo do frame em ms: intervalo entre dois fechamentos de frame consecutivos, na mesma base do Probe
    /// (Time.unscaledDeltaTime seria o frame anterior). Devolve -1 no primeiro frame.
    /// </summary>
    public double FrameMs(double now)
    {
        double prev = _prevClose;
        _prevClose = now;
        return prev < 0 ? -1 : (now - prev) * 1000.0;
    }

    /// <summary>O jogo avisou o fim do carregamento: c vira i. Devolve true se a fase mudou.</summary>
    public bool OnGameStarted(double now)
    {
        if (Phase != 'c') return false;
        Phase = 'i';
        StartedAt = now;
        return true;
    }

    /// <summary>i vira r depois de 60 s do início; c vira r se o aviso nunca chegou. Devolve true se a fase mudou.</summary>
    public bool TryAdvance(double now)
    {
        if (Phase == 'i' && now - StartedAt >= StartPhaseS) { Phase = 'r'; return true; }
        if (Phase == 'c' && now - _t0 >= MaxLoadingS) { Phase = 'r'; return true; }
        return false;
    }

    public double WindowLength => Phase == 'r' ? RegimeWindowS : (Phase == 'i' ? StartWindowS : LoadingWindowS);

    public bool WindowDue(double now) => now - WindowStart >= WindowLength;

    public void StartWindow(double now) => WindowStart = now;

    /// <summary>Decide se um pico pode ser gravado agora. Não altera contadores (ver CommitSpike).</summary>
    public bool CanSpike(double now, long fileBytes, out bool detail)
    {
        bool budget = Phase == 'r'
            || (Phase == 'c' ? _spikesLoading < MaxLoadingSpikes : _spikesStart < MaxStartSpikes);
        bool allowed = SpikesSent < MaxSpikes && budget
            && now - _lastSpikeT >= MinSpikeGapS && fileBytes < MaxSpikeFileBytes;
        if (!allowed)
        {
            SpikesSkipped++;
            detail = false;
            return false;
        }
        // O carregamento não grava detalhe: não tem sistema da IA para mostrar.
        detail = Phase != 'c' && SpikesDetail < MaxDetailSpikes;
        return true;
    }

    /// <summary>Registra o pico gravado. detailUsed é false se o detalhe foi descartado por não caber na linha.</summary>
    public void CommitSpike(double now, bool detailUsed)
    {
        SpikesSent++;
        if (Phase == 'c') _spikesLoading++;
        else if (Phase == 'i') _spikesStart++;
        if (detailUsed) SpikesDetail++;
        _lastSpikeT = now;
    }
}
```

### 5.9b `modded/Client/Core/Continuation.cs`

Regra de continuação do arquivo na reconexão, também sem Unity e testada em 5.17.

```csharp
// Core/Continuation.cs
using System;
using System.IO;
using TarkovRedLine.BotMeter.Output;

namespace TarkovRedLine.BotMeter.Core;

/// <summary>Resultado da procura de um arquivo para continuar na reconexão.</summary>
internal readonly struct ContinuationResult
{
    public readonly string? Path;
    /// <summary>O último byte do arquivo não é uma quebra de linha (linha cortada): a linha de reconexão começa por uma.</summary>
    public readonly bool NeedsNewline;
    /// <summary>O arquivo já tinha a linha de fim (a sessão anterior terminou, por exemplo numa queda de rede).</summary>
    public readonly bool AfterEnd;

    public ContinuationResult(string? path, bool needsNewline, bool afterEnd)
    {
        Path = path;
        NeedsNewline = needsNewline;
        AfterEnd = afterEnd;
    }
}

/// <summary>Regra de continuação do arquivo na reconexão (nunca reescreve linhas já gravadas). Sem dependência do Unity.</summary>
internal static class Continuation
{
    const int MaxHeadLines = 5;

    /// <summary>
    /// O arquivo mais recente continua se: é da mesma raid (pelo identificador, se existir); o mapa, quando os dois lados o
    /// conhecem, é o mesmo; foi gravado há pouco tempo; ainda cabe no teto. O mapa do arquivo vem do cabeçalho ou da linha
    /// "m" (o jogo só o atribui no fim do carregamento), nas primeiras linhas. A linha de fim não impede a continuação
    /// quando o identificador da raid confere (queda de rede e saída para o menu também a gravam). Sem identificador da raid,
    /// só continua se os dois lados conhecem o mapa e ele é o mesmo, e o arquivo não tem linha de fim.
    /// </summary>
    public static ContinuationResult TryFind(string dir, string map, string raid, int maxAgeMin, long maxBytes)
    {
        try
        {
            FileInfo? last = null;
            foreach (FileInfo f in new DirectoryInfo(dir).GetFiles(Retention.Pattern))
            {
                if (last == null || f.LastWriteTimeUtc > last.LastWriteTimeUtc) last = f;
            }
            if (last == null || (DateTime.UtcNow - last.LastWriteTimeUtc).TotalMinutes > maxAgeMin) return default;

            using var fs = new FileStream(last.FullName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            if (fs.Length >= maxBytes) return default;
            using var sr = new StreamReader(fs, System.Text.Encoding.ASCII, false, 4096, true);
            string? head = sr.ReadLine();
            if (head == null || !head.Contains("\"k\":\"h\"")) return default;

            string fileMap = StringField(head, "map");
            for (int n = 1; fileMap.Length == 0 && n < MaxHeadLines; n++)
            {
                string? line = sr.ReadLine();
                if (line == null) break;
                if (line.Contains("\"k\":\"m\"")) fileMap = StringField(line, "map");
            }

            if (map.Length > 0 && fileMap.Length > 0 && map != fileMap) return default;
            bool sameRaidId = raid.Length > 0 && StringField(head, "raid") == raid;
            if (raid.Length > 0 && !sameRaidId) return default;
            if (raid.Length == 0 && (map.Length == 0 || map != fileMap)) return default;

            long take = Math.Min(fs.Length, 512);
            var tail = new byte[take];
            fs.Seek(-take, SeekOrigin.End);
            int read = fs.Read(tail, 0, tail.Length);
            string t = System.Text.Encoding.ASCII.GetString(tail, 0, read);
            bool ended = t.Contains("\"k\":\"e\"");
            if (ended && !sameRaidId) return default; // sem identificador, uma raid que terminou é outra raid
            bool needsNewline = read > 0 && tail[read - 1] != (byte)'\n';
            return new ContinuationResult(last.FullName, needsNewline, ended);
        }
        catch (Exception)
        {
            return default;
        }
    }

    /// <summary>Valor de um campo de texto simples ("chave":"valor") da linha, ou vazio.</summary>
    static string StringField(string line, string key)
    {
        string k = "\"" + key + "\":\"";
        int i = line.IndexOf(k, StringComparison.Ordinal);
        if (i < 0) return "";
        i += k.Length;
        int j = line.IndexOf('"', i);
        return j < 0 ? "" : line.Substring(i, j - i);
    }
}
```

### 5.9c `modded/Client/Core/LineWriters.cs`

Texto de cada tipo de linha do arquivo, sem Unity, para os testes validarem o JSON (5.17).

```csharp
// Core/LineWriters.cs
using System;
using TarkovRedLine.BotMeter.Output;

namespace TarkovRedLine.BotMeter.Core;

/// <summary>Dados do cabeçalho do arquivo. A Session preenche com o que lê do jogo; o texto é montado em LineWriters.</summary>
internal sealed class HeaderData
{
    public string Meter = "", Map = "", Mode = "", Join = "", Raid = "", Inst = "", Utc = "", Continues = "";
    public int Eft;
    public bool MidRaid, FocusGate, Light0;
    public double SinceStartS, HookNs, HookNsRaw;
    public long Mem0Mb;
    public int Retained0;
    public string Cpu = "", Gpu = "", Res = "";
    public int Cores, RamMb, VramMb, Quality;
    public string[] Mods = Array.Empty<string>();
    public string[] PatchMissing = Array.Empty<string>();
}

/// <summary>
/// Texto de cada tipo de linha do arquivo (h cabeçalho, own dono da camada, m mapa, r reconexão, s pico, e fim),
/// sem dependência do Unity: os testes validam cada uma com um leitor de JSON. A janela (w) está em Window.Write.
/// </summary>
internal static class LineWriters
{
    public static void Header(LineBuilder b, HeaderData h)
    {
        b.Raw("{\"k\":\"h\",\"v\":1,\"meter\":").Str(h.Meter).Raw(",\"eft\":").Int(h.Eft);
        b.Raw(",\"map\":").Str(h.Map).Raw(",\"mode\":").Str(h.Mode).Raw(",\"join\":").Str(h.Join);
        b.Raw(",\"raid\":").Str(h.Raid).Raw(",\"inst\":").Str(h.Inst).Raw(",\"utc\":").Str(h.Utc);
        b.Raw(",\"continues\":").Str(h.Continues);
        // Sessão aberta depois do aviso de início de raid (por exemplo, medidor religado no F12): quanto já tinha passado.
        b.Raw(",\"midraid\":").Int(h.MidRaid ? 1 : 0).Raw(",\"since_start_s\":").Ms(h.SinceStartS);
        b.Raw(",\"focus_gate\":").Int(h.FocusGate ? 1 : 0);
        b.Raw(",\"hook_ns\":").Ms(h.HookNs).Raw(",\"hook_ns_raw\":").Ms(h.HookNsRaw);
        b.Raw(",\"light0\":").Int(h.Light0 ? 1 : 0);
        b.Raw(",\"mem0_mb\":").Int(h.Mem0Mb).Raw(",\"retained0\":").Int(h.Retained0);

        // Hardware básico. Não grava nome da máquina, do usuário do sistema nem identificador do aparelho.
        b.Raw(",\"hw\":{\"cpu\":").Str(h.Cpu).Raw(",\"cores\":").Int(h.Cores);
        b.Raw(",\"ram_mb\":").Int(h.RamMb).Raw(",\"gpu\":").Str(h.Gpu);
        b.Raw(",\"vram_mb\":").Int(h.VramMb).Raw(",\"res\":").Str(h.Res).Raw(",\"q\":").Int(h.Quality).Ch('}');

        b.Raw(",\"mods\":[");
        for (int i = 0; i < h.Mods.Length; i++)
        {
            if (i > 0) b.Ch(',');
            b.Str(h.Mods[i]);
        }
        b.Raw("],\"sys\":[");
        for (int i = 0; i < Sys.Count; i++)
        {
            if (i > 0) b.Ch(',');
            b.Str(Sys.Names[i]);
        }
        b.Raw("],\"patch_missing\":[");
        for (int i = 0; i < h.PatchMissing.Length; i++)
        {
            if (i > 0) b.Ch(',');
            b.Str(h.PatchMissing[i]);
        }
        b.Raw("]}").Nl();
    }

    /// <summary>Dono (assembly) de um slot de camada do BigBrain.</summary>
    public static void Own(LineBuilder b, string slot, string owner) =>
        b.Raw("{\"k\":\"own\",\"slot\":").Str(slot).Raw(",\"owner\":").Str(owner).Raw("}").Nl();

    /// <summary>O mapa só ficou conhecido depois da abertura do arquivo (o jogo o atribui no fim do carregamento).</summary>
    public static void MapKnown(LineBuilder b, double t, string map) =>
        b.Raw("{\"k\":\"m\",\"t\":").Ms(t).Raw(",\"map\":").Str(map).Raw("}").Nl();

    /// <summary>Reconexão na mesma raid. Se a última linha do arquivo foi cortada, começa por uma quebra de linha.</summary>
    public static void Reconnect(LineBuilder b, bool needsNewline, string utc, bool afterEnd)
    {
        if (needsNewline) b.Nl();
        b.Raw("{\"k\":\"r\",\"utc\":").Str(utc).Raw(",\"join\":\"reconnect\",\"after_end\":").Int(afterEnd ? 1 : 0).Raw("}").Nl();
    }

    /// <summary>Pico de frame. ring é a caixa-preta dos últimos 5 s; null grava o pico sem o detalhe.</summary>
    public static void Spike(LineBuilder b, double t, char phase, double ms, string dom, double domMs, string map,
        int awake, int asleep, int dead, FrameRing? ring, float ringNow)
    {
        b.Raw("{\"k\":\"s\",\"t\":").Ms(t).Raw(",\"ph\":\"").Ch(phase).Raw("\",\"ms\":").Ms(ms);
        b.Raw(",\"map\":").Str(map).Raw(",\"dom\":").Str(dom).Raw(",\"dom_ms\":").Ms(domMs);
        b.Raw(",\"bots\":[").Int(awake).Ch(',').Int(asleep).Ch(',').Int(dead).Ch(']');
        ring?.Dump(b, ringNow, 5f);
        b.Ch('}').Nl();
    }

    public static void End(LineBuilder b, double t, string reason, long frames, int spikesSent, int spikesSkipped,
        double deathT, bool died, int dropped, bool truncated, long mem1Mb, int retained1, int retainedDead1)
    {
        b.Raw("{\"k\":\"e\",\"t\":").Ms(t).Raw(",\"reason\":").Str(reason).Raw(",\"frames\":").Int(frames);
        b.Raw(",\"spikes\":[").Int(spikesSent).Ch(',').Int(spikesSkipped).Raw("],\"death_t\":").Ms(Math.Max(0, deathT));
        b.Raw(",\"died\":").Int(died ? 1 : 0).Raw(",\"drop\":").Int(dropped).Raw(",\"trunc\":").Int(truncated ? 1 : 0);
        b.Raw(",\"mem1_mb\":").Int(mem1Mb).Raw(",\"retained1\":").Int(retained1);
        b.Raw(",\"retained_dead1\":").Int(retainedDead1).Raw("}").Nl();
    }
}
```

### 5.10 `modded/Client/Core/FrameLoop.cs`

```csharp
// Core/FrameLoop.cs
using System;
using Comfort.Common;
using EFT;
using UnityEngine;

namespace TarkovRedLine.BotMeter.Core;

/// <summary>
/// Ponto de entrada por frame. Fica num GameObject persistente criado no Awake; fora de raid só faz uma checagem.
/// Começa a sessão no primeiro frame em que o mundo da raid existe (inclui o carregamento) e a fecha se o mundo sumir.
/// </summary>
[DefaultExecutionOrder(32000)]
internal sealed class FrameLoop : MonoBehaviour
{
    internal static string MetricsDir = "";

    void LateUpdate()
    {
        try
        {
            Session? s = Session.Current;
            GameWorld? gw = Singleton<GameWorld>.Instantiated ? Singleton<GameWorld>.Instance : null;

            // O esconderijo também tem um GameWorld; só a raid é medida.
            // ref: Assembly-CSharp/HideoutGameWorld.cs:3
            bool inRaid = gw != null && gw is not HideoutGameWorld;
            bool on = MeterConfig.Enabled.Value && !MeterConfig.SelfDisabled;

            if (s == null)
            {
                if (inRaid && on) Session.TryBegin(gw!, MetricsDir);
                return;
            }

            if (!inRaid || !on)
            {
                s.End(!on ? "disabled" : "world_gone");
                return;
            }

            s.CloseFrame();
        }
        catch (Exception e)
        {
            MeterConfig.SelfDisabled = true;
            BotMeterPlugin.Log.LogWarning("frame loop error, meter disabled: " + e.Message);
            try { Session.Current?.End("error"); } catch (Exception) { /* nunca lança para o jogo */ }
        }
    }

    void OnApplicationQuit()
    {
        try { Session.Current?.End("quit"); } catch (Exception) { /* idem */ }
    }
}
```

### 5.11 `modded/Client/Output/LineBuilder.cs`

```csharp
// Output/LineBuilder.cs
using System;

namespace TarkovRedLine.BotMeter.Output;

/// <summary>Monta uma linha JSON em um buffer de bytes pré-alocado. Só ASCII; não aloca.</summary>
internal sealed class LineBuilder
{
    readonly byte[] _b;
    int _n;

    public LineBuilder(int capacity) => _b = new byte[capacity];

    public int Length => _n;
    public byte[] Buffer => _b;
    public bool Overflow { get; private set; }

    public void Clear()
    {
        _n = 0;
        Overflow = false;
    }

    bool Room(int k)
    {
        if (_n + k <= _b.Length) return true;
        Overflow = true;
        return false;
    }

    public LineBuilder Ch(char c)
    {
        if (Room(1)) _b[_n++] = (byte)c;
        return this;
    }

    /// <summary>Texto fixo em ASCII (chaves e pontuação do JSON).</summary>
    public LineBuilder Raw(string s)
    {
        if (!Room(s.Length)) return this;
        for (int i = 0; i < s.Length; i++) _b[_n++] = (byte)s[i];
        return this;
    }

    public LineBuilder Int(long v)
    {
        Span<byte> tmp = stackalloc byte[20];
        int i = tmp.Length;
        bool neg = v < 0;
        ulong u = neg ? (ulong)(-(v + 1)) + 1UL : (ulong)v;
        do
        {
            tmp[--i] = (byte)('0' + (int)(u % 10UL));
            u /= 10UL;
        } while (u != 0);
        if (neg) tmp[--i] = (byte)'-';
        int len = tmp.Length - i;
        if (!Room(len)) return this;
        for (; i < tmp.Length; i++) _b[_n++] = tmp[i];
        return this;
    }

    /// <summary>Número com 3 casas decimais (milissegundos). Valores inválidos viram 0.</summary>
    public LineBuilder Ms(double v)
    {
        if (double.IsNaN(v) || double.IsInfinity(v) || v < 0) v = 0;
        long scaled = (long)(v * 1000.0 + 0.5);
        Int(scaled / 1000);
        Ch('.');
        long frac = scaled % 1000;
        if (frac < 100) Ch('0');
        if (frac < 10) Ch('0');
        return Int(frac);
    }

    /// <summary>Como Ms, mas com 2 casas e "0" para zero (detalhe por frame da caixa-preta, para economizar bytes).</summary>
    public LineBuilder Ms2(double v)
    {
        if (double.IsNaN(v) || double.IsInfinity(v) || v <= 0.004) return Ch('0');
        long scaled = (long)(v * 100.0 + 0.5);
        Int(scaled / 100);
        Ch('.');
        long frac = scaled % 100;
        if (frac < 10) Ch('0');
        return Int(frac);
    }

    /// <summary>String entre aspas. Escapa aspas e barra; caractere fora do ASCII imprimível vira '?'.</summary>
    public LineBuilder Str(string? s)
    {
        Ch('"');
        if (s != null)
        {
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (c == '"' || c == '\\')
                {
                    Ch('\\');
                    Ch(c);
                }
                else if (c >= ' ' && c < 127)
                {
                    Ch(c);
                }
                else
                {
                    Ch('?');
                }
            }
        }
        return Ch('"');
    }

    public LineBuilder Nl() => Ch('\n');
}
```

### 5.12 `modded/Client/Output/FileSink.cs`

```csharp
// Output/FileSink.cs
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

namespace TarkovRedLine.BotMeter.Output;

/// <summary>
/// Gravador em segundo plano. A thread principal só copia a linha para um bloco pré-alocado (sem tocar no disco);
/// uma thread própria grava. Sem bloco livre, a linha é descartada e contada: nunca bloqueia o frame.
/// </summary>
internal sealed class FileSink : IDisposable
{
    const int BlockSize = 64 * 1024;
    const int BlockCount = 8;

    readonly object _gate = new();
    readonly Queue<(byte[] Buf, int Len)> _ready = new();
    readonly Stack<byte[]> _free = new();
    readonly Thread _thread;
    readonly Stream _fs;

    bool _stop;
    int _dropped;
    long _written;
    volatile bool _failed;

    public string Path { get; }
    public bool Failed => _failed;
    public int Dropped => _dropped;
    public long BytesWritten => Interlocked.Read(ref _written);

    public FileSink(string path, bool append)
        : this(new FileStream(path, append ? FileMode.Append : FileMode.CreateNew, FileAccess.Write, FileShare.Read, 4096), path)
    {
    }

    /// <summary>Para testes: grava em um fluxo qualquer (por exemplo, um que falha) em vez de um arquivo.</summary>
    internal FileSink(Stream stream, string path)
    {
        Path = path;
        _fs = stream;
        _written = stream.CanSeek ? stream.Length : 0;
        for (int i = 0; i < BlockCount; i++) _free.Push(new byte[BlockSize]);

        _thread = new Thread(Run) { IsBackground = true, Name = "TRL-BotMeter writer" };
        _thread.Start();
    }

    /// <summary>Entrega uma linha ao gravador. Devolve false se foi descartada.</summary>
    public bool TryWrite(byte[] src, int len)
    {
        if (_failed || len <= 0 || len > BlockSize) { Interlocked.Increment(ref _dropped); return false; }
        lock (_gate)
        {
            if (_stop || _free.Count == 0) { _dropped++; return false; }
            byte[] blk = _free.Pop();
            Buffer.BlockCopy(src, 0, blk, 0, len);
            _ready.Enqueue((blk, len));
            Monitor.Pulse(_gate);
        }
        return true;
    }

    void Run()
    {
        while (true)
        {
            (byte[] Buf, int Len) item;
            lock (_gate)
            {
                while (_ready.Count == 0 && !_stop) Monitor.Wait(_gate);
                if (_ready.Count == 0) break;
                item = _ready.Dequeue();
            }
            try
            {
                _fs.Write(item.Buf, 0, item.Len);
                Flush(false);
                Interlocked.Add(ref _written, item.Len);
            }
            catch (Exception)
            {
                _failed = true;
            }
            lock (_gate) _free.Push(item.Buf);
        }
        try { Flush(true); } catch (Exception) { _failed = true; }
    }

    void Flush(bool toDisk)
    {
        if (_fs is FileStream f) f.Flush(toDisk);
        else _fs.Flush();
    }

    public void Dispose()
    {
        lock (_gate)
        {
            _stop = true;
            Monitor.PulseAll(_gate);
        }
        _thread.Join(2000);
        try { _fs.Dispose(); } catch (Exception) { /* já registrado em _failed */ }
    }
}
```

### 5.13 `modded/Client/Output/Retention.cs`

```csharp
// Output/Retention.cs
using System;
using System.IO;
using System.Linq;

namespace TarkovRedLine.BotMeter.Output;

internal static class Retention
{
    public const string Pattern = "raid_*.jsonl";

    /// <summary>
    /// Mantém no máximo maxFiles arquivos e maxBytes no total, apagando os mais antigos primeiro.
    /// Nunca apaga o arquivo mais recente nem o que está aberto por outra instância do jogo (a exclusão falha e é pulada).
    /// </summary>
    public static void Apply(string dir, int maxFiles, long maxBytes)
    {
        FileInfo[] files;
        try
        {
            files = new DirectoryInfo(dir).GetFiles(Pattern).OrderByDescending(f => f.LastWriteTimeUtc).ToArray();
        }
        catch (Exception)
        {
            return;
        }

        long total = 0;
        for (int i = 0; i < files.Length; i++)
        {
            total += files[i].Length;
            bool overLimit = i >= maxFiles || total > maxBytes;
            if (i == 0 || !overLimit) continue;
            long len = files[i].Length;
            try
            {
                files[i].Delete();
                total -= len;
            }
            catch (Exception)
            {
                // em uso por outra instância, ou sem permissão: fica
            }
        }
    }
}
```

### 5.14 `modded/Client/Context/FikaBridge.cs`

```csharp
// Context/FikaBridge.cs
using System;
using HarmonyLib;

namespace TarkovRedLine.BotMeter.Context;

/// <summary>
/// Leitura do estado do FIKA por reflexão (dependência fraca: sem o FIKA, o modo é "offline").
/// ref: FikaBackendUtils (Fika.Core/Main/Utils/FikaBackendUtils.cs:59-166, fork modded-V4-teste-sync, Fika.Core 2.10.5).
/// </summary>
internal static class FikaBridge
{
    static readonly Type? _t = AccessTools.TypeByName("Fika.Core.Main.Utils.FikaBackendUtils");
    static readonly Func<bool>? _isServer = Bool("IsServer");
    static readonly Func<bool>? _isClient = Bool("IsClient");
    static readonly Func<bool>? _isHeadless = Bool("IsHeadless");
    static readonly Func<bool>? _isReconnect = Bool("IsReconnect");
    static readonly Func<bool>? _isInvasion = Bool("IsInvasion");

    public static bool Present => _t != null;

    static Func<bool>? Bool(string name)
    {
        if (_t == null) return null;
        try
        {
            var getter = AccessTools.Property(_t, name)?.GetGetMethod(true);
            if (getter != null) return (Func<bool>)Delegate.CreateDelegate(typeof(Func<bool>), getter);

            var field = AccessTools.Field(_t, name);
            if (field != null && field.FieldType == typeof(bool)) return () => (bool)field.GetValue(null)!;
        }
        catch (Exception)
        {
            // membro ausente nesta versão do FIKA: o campo correspondente fica como desconhecido
        }
        return null;
    }

    static bool Read(Func<bool>? f)
    {
        try { return f != null && f(); }
        catch (Exception) { return false; }
    }

    /// <summary>"offline", "host", "headless" ou "client".</summary>
    public static string Mode()
    {
        if (!Present) return "offline";
        if (Read(_isHeadless)) return "headless";
        if (Read(_isServer)) return "host";
        if (Read(_isClient)) return "client";
        return "offline";
    }

    /// <summary>Como esta máquina entrou na raid: "none", "invasion" (raid em andamento) ou "reconnect".</summary>
    public static string JoinKind()
    {
        if (Read(_isReconnect)) return "reconnect";
        if (Read(_isInvasion)) return "invasion";
        return "none";
    }

    /// <summary>Guid da sessão da raid (igual para host e convidados, não identifica ninguém). Vazio fora do FIKA.</summary>
    public static string RaidId()
    {
        if (_t == null) return "";
        try
        {
            object? v = AccessTools.Property(_t, "ServerGuid")?.GetValue(null);
            return v is Guid g && g != Guid.Empty ? g.ToString("N") : "";
        }
        catch (Exception)
        {
            return "";
        }
    }
}
```

### 5.15 `modded/Client/Patches/Hooks.cs`

```csharp
// Patches/Hooks.cs
using System;
using EFT;
using TarkovRedLine.BotMeter.Core;

namespace TarkovRedLine.BotMeter.Patches;

/// <summary>
/// Ganchos do Harmony. Todos só observam: o prefixo devolve void (o original sempre roda) e o fechamento fica no
/// finalizador, que também roda quando o original lança exceção, mantendo a pilha do Probe balanceada.
/// O parâmetro precisa se chamar __state para o Harmony injetá-lo.
/// Os pares simples (Pre/Fin de um sistema) não têm try/catch de propósito: só chamam Probe.Enter/Exit, que não têm
/// caminho de exceção, e o caminho quente fica sem custo extra. Os ganchos que fazem mais do que isso (camadas do
/// BigBrain e ciclo de vida) são protegidos: uma exceção num prefixo cancelaria o método do jogo.
/// </summary>
internal static class Hooks
{
    public static void PreBrain(out Tok __state) => __state = Probe.Enter();
    public static void FinBrain(Tok __state) => Probe.Exit(Sys.Brain, __state);

    public static void PreMover(out Tok __state) => __state = Probe.Enter();
    public static void FinMover(Tok __state) => Probe.Exit(Sys.Mover, __state);

    public static void PrePath(out Tok __state) => __state = Probe.Enter();
    public static void FinPath(Tok __state) => Probe.Exit(Sys.Path, __state);

    public static void PreVision(out Tok __state) => __state = Probe.Enter();
    public static void FinVision(Tok __state) => Probe.Exit(Sys.Vision, __state);

    public static void PreHearing(out Tok __state) => __state = Probe.Enter();
    public static void FinHearing(Tok __state) => Probe.Exit(Sys.Hearing, __state);

    public static void PreCover(out Tok __state) => __state = Probe.Enter();
    public static void FinCover(Tok __state) => Probe.Exit(Sys.Cover, __state);

    public static void PreSpawnBot(out Tok __state) => __state = Probe.Enter();
    public static void FinSpawnBot(Tok __state) => Probe.Exit(Sys.SpawnBot, __state);

    public static void PreSpawnBrain(out Tok __state) => __state = Probe.Enter();
    public static void FinSpawnBrain(Tok __state) => Probe.Exit(Sys.SpawnBrain, __state);

    public static void PreSainBot(out Tok __state) => __state = Probe.Enter();
    public static void FinSainBot(Tok __state) => Probe.Exit(Sys.SainBot, __state);

    public static void PreSainEnemy(out Tok __state) => __state = Probe.Enter();
    public static void FinSainEnemy(Tok __state) => Probe.Exit(Sys.SainEnemy, __state);

    public static void PreSainCover(out Tok __state) => __state = Probe.Enter();
    public static void FinSainCover(Tok __state) => Probe.Exit(Sys.SainCover, __state);

    // Jogadores remotos do FIKA (cliente): ObservedPlayer.ManualUpdate e LateUpdate.
    // ref: Fika.Core/Main/Players/ObservedPlayer.cs:1722 e :1624
    public static void PreFikaRemote(out Tok __state) => __state = Probe.Enter();
    public static void FinFikaRemote(Tok __state) => Probe.Exit(Sys.FikaRemote, __state);

    // BigBrain: o dono do código é o assembly do tipo concreto da camada ou da lógica.
    // ref: BigBrain Internal/CustomLayerWrapper.cs:20 (campo customLayer) e Internal/CustomLogicWrapper.cs:11 (customLogic)
    public static void PreLayer(object ___customLayer, out LayerTok __state)
    {
        __state = default;
        try
        {
            __state.Tok = Probe.Enter();
            __state.Sys = __state.Tok.Kind == 1 ? Sys.LayerSlot(___customLayer) : Sys.LayerOther;
        }
        catch (Exception e)
        {
            Fail("layer", e);
            __state = default;
        }
    }

    public static void FinLayer(LayerTok __state) => Probe.Exit(__state.Sys, __state.Tok);

    public static void PreLogic(object ___customLogic, out LayerTok __state)
    {
        __state = default;
        try
        {
            __state.Tok = Probe.Enter();
            __state.Sys = __state.Tok.Kind == 1 ? Sys.LayerSlot(___customLogic) : Sys.LayerOther;
        }
        catch (Exception e)
        {
            Fail("logic", e);
            __state = default;
        }
    }

    public static void FinLogic(LayerTok __state) => Probe.Exit(__state.Sys, __state.Tok);

    // Ciclo de vida da raid.
    public static void PostGameStarted(GameWorld __instance)
    {
        try { Session.NoteGameStarted(__instance); }
        catch (Exception e) { Fail("game_started", e); }
    }

    public static void PreWorldDestroy()
    {
        try { Session.Current?.End("destroy"); }
        catch (Exception e) { Fail("world_destroy", e); }
    }

    /// <summary>Falha inesperada num gancho com lógica: desliga o medidor (até reiniciar o jogo) e registra uma vez.</summary>
    static void Fail(string where, Exception e)
    {
        if (MeterConfig.SelfDisabled) return;
        MeterConfig.SelfDisabled = true;
        Probe.Active = false;
        BotMeterPlugin.Log.LogWarning("hook '" + where + "' failed, meter disabled: " + e.Message);
    }
}
```

### 5.16 `modded/Client/Patches/PatchRegistry.cs`

```csharp
// Patches/PatchRegistry.cs
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using BepInEx.Logging;
using EFT;
using HarmonyLib;
using TarkovRedLine.BotMeter.Core;

namespace TarkovRedLine.BotMeter.Patches;

/// <summary>
/// Registro dos patches de medição. Cada alvo é resolvido por tipo e nome; se faltar (mod ausente, outra versão),
/// o sistema fica de fora e entra em Missing, sem erro. Prefixo com prioridade First e finalizador com Last,
/// para medir o método por fora de qualquer outro patch (sem medição dupla nem perda).
/// </summary>
internal static class PatchRegistry
{
    const string HarmonyId = "com.trl.botmeter";
    static readonly Harmony H = new(HarmonyId);

    struct Entry
    {
        public string Label;
        public MethodBase Target;
        public bool Heavy;
    }

    static readonly List<Entry> Entries = new();
    public static readonly List<string> Missing = new();
    /// <summary>Rótulos dos ganchos de alta frequência removidos pelo modo leve (valem até reiniciar o jogo).</summary>
    public static readonly List<string> LightRemoved = new();
    public static int Applied => Entries.Count;

    /// <summary>Modo leve ativo neste processo. Vale para todas as raids seguintes, não só para a sessão que o ligou.</summary>
    public static bool LightMode { get; private set; }

    static MethodInfo Hook(string name) =>
        typeof(Hooks).GetMethod(name, BindingFlags.Public | BindingFlags.Static)
        ?? throw new MissingMethodException(typeof(Hooks).FullName, name);

    static void Measure(string label, MethodBase? target, string pre, string fin, bool heavy)
    {
        if (target == null) { Missing.Add(label); return; }
        try
        {
            H.Patch(target,
                prefix: new HarmonyMethod(Hook(pre)) { priority = Priority.First },
                finalizer: new HarmonyMethod(Hook(fin)) { priority = Priority.Last });
            Entries.Add(new Entry { Label = label, Target = target, Heavy = heavy });
        }
        catch (Exception e)
        {
            Missing.Add(label + ": " + e.GetType().Name);
        }
    }

    static IEnumerable<MethodBase> All(Type? t, params string[] names) =>
        t == null
            ? Enumerable.Empty<MethodBase>()
            : AccessTools.GetDeclaredMethods(t).Where(m => names.Contains(m.Name)).Cast<MethodBase>();

    static void MeasureAll(string label, IEnumerable<MethodBase> targets, string pre, string fin, bool heavy)
    {
        MethodBase[] list = targets.ToArray();
        if (list.Length == 0) { Missing.Add(label); return; }
        foreach (MethodBase m in list) Measure(label, m, pre, fin, heavy);
    }

    public static void ApplyAll(ManualLogSource log)
    {
        // Ciclo de vida. GameWorld.OnDestroy é virtual: os dois overrides conhecidos chamam a base
        // (ClientGameWorld.cs:222, ClientNetworkGameWorld.cs:64) e as classes do FIKA não o sobrescrevem; patch na base cobre tudo.
        // ref: Assembly-CSharp/EFT/GameWorld.cs:2584 (OnGameStarted) e :2111 (OnDestroy)
        try
        {
            H.Patch(AccessTools.Method(typeof(GameWorld), nameof(GameWorld.OnGameStarted)),
                postfix: new HarmonyMethod(Hook(nameof(Hooks.PostGameStarted))) { priority = Priority.Last });
            H.Patch(AccessTools.Method(typeof(GameWorld), nameof(GameWorld.OnDestroy)),
                prefix: new HarmonyMethod(Hook(nameof(Hooks.PreWorldDestroy))) { priority = Priority.First });
        }
        catch (Exception e)
        {
            log.LogError("lifecycle patches failed: " + e);
            throw;
        }

        // Cérebro vanilla de todos os bots, uma chamada por frame. ref: Assembly-CSharp/BotsClass.cs:272
        Measure("brain", AccessTools.Method(typeof(BotsClass), nameof(BotsClass.UpdateByUnity)), nameof(Hooks.PreBrain), nameof(Hooks.FinBrain), false);

        // Criação do bot e do cérebro. ref: Assembly-CSharp/EFT/BotOwner.cs:454 e StandartBotBrain.cs:40
        Measure("spawn_bot", AccessTools.Method(typeof(BotOwner), nameof(BotOwner.Create)), nameof(Hooks.PreSpawnBot), nameof(Hooks.FinSpawnBot), false);
        Measure("spawn_brain", AccessTools.Method(typeof(StandartBotBrain), nameof(StandartBotBrain.Activate)), nameof(Hooks.PreSpawnBrain), nameof(Hooks.FinSpawnBrain), false);

        // Alta frequência: saem primeiro no modo leve.
        // ref: Assembly-CSharp/BotMover.cs:555 (SetPlayerToNavMesh, que chama o grude de 4 SamplePosition, :631)
        Measure("mover", AccessTools.Method(typeof(BotMover), nameof(BotMover.SetPlayerToNavMesh)), nameof(Hooks.PreMover), nameof(Hooks.FinMover), true);
        // ref: Assembly-CSharp/BotPathFinderClass.cs:501 e :537 (GoToPosition), :458 (FindPath), :90 e :180 (CalculatePathFull)
        MeasureAll("path", All(typeof(BotPathFinderClass), "GoToPosition", "FindPath", "CalculatePathFull"), nameof(Hooks.PrePath), nameof(Hooks.FinPath), true);
        // ref: Assembly-CSharp/EnemyInfo.cs:491
        Measure("vision", AccessTools.Method(typeof(EnemyInfo), nameof(EnemyInfo.CheckLookEnemy)), nameof(Hooks.PreVision), nameof(Hooks.FinVision), true);
        // ref: Assembly-CSharp/BotEventHandler.cs:1277 (PlaySound entrega o som a todos os bots)
        Measure("hearing", AccessTools.Method(typeof(BotEventHandler), nameof(BotEventHandler.PlaySound)), nameof(Hooks.PreHearing), nameof(Hooks.FinHearing), true);
        // ref: Assembly-CSharp/CoverPointMaster.cs:94
        Measure("cover", AccessTools.Method(typeof(CoverPointMaster), nameof(CoverPointMaster.GetCoverPointMain)), nameof(Hooks.PreCover), nameof(Hooks.FinCover), true);

        // BigBrain (dependência fraca). ref: BigBrain Internal/CustomLayerWrapper.cs:30,60,65 e CustomLogicWrapper.cs:18
        Type? layer = AccessTools.TypeByName("DrakiaXYZ.BigBrain.Internal.CustomLayerWrapper");
        MeasureAll("layers", All(layer, "GetDecision", "ShallUseNow", "ShallEndCurrentDecision"), nameof(Hooks.PreLayer), nameof(Hooks.FinLayer), true);
        Type? logic = AccessTools.TypeByName("DrakiaXYZ.BigBrain.Internal.CustomLogicWrapper");
        MeasureAll("logics", All(logic, "UpdateNodeByBrain"), nameof(Hooks.PreLogic), nameof(Hooks.FinLogic), true);

        // SAIN (dependência fraca). ref: mods/SAIN/modded-multithread/SAIN: Components/BotComponent.cs:605,
        // Classes/Bot/EnemyControllers/SAINEnemyController.cs:65, Components/CoverFinderComponent.cs:38
        Measure("sain_bot", Declared("SAIN.Components.BotComponent", "LateUpdate"), nameof(Hooks.PreSainBot), nameof(Hooks.FinSainBot), false);
        Measure("sain_enemy", Declared("SAIN.SAINComponent.Classes.EnemyClasses.SAINEnemyController", "LateUpdate"), nameof(Hooks.PreSainEnemy), nameof(Hooks.FinSainEnemy), false);
        Measure("sain_cover", Declared("SAIN.Components.CoverFinder.CoverFinderComponent", "Update"), nameof(Hooks.PreSainCover), nameof(Hooks.FinSainCover), false);

        // Jogadores remotos do FIKA (no cliente são os bots que ele só vê). Classe sealed; cada método tem uma declaração.
        // Alta frequência (um par por jogador remoto por frame): sai no modo leve.
        // ref: Fika.Core/Main/Players/ObservedPlayer.cs:1722 (ManualUpdate) e :1624 (LateUpdate), modded-V4-teste-sync
        Type? observed = AccessTools.TypeByName("Fika.Core.Main.Players.ObservedPlayer");
        MeasureAll("fika_remote", All(observed, "ManualUpdate", "LateUpdate"), nameof(Hooks.PreFikaRemote), nameof(Hooks.FinFikaRemote), true);

        log.LogInfo($"patches: {Applied} applied, {Missing.Count} missing" + (Missing.Count > 0 ? " (" + string.Join(", ", Missing.Distinct()) + ")" : ""));
    }

    static MethodBase? Declared(string typeName, string method)
    {
        Type? t = AccessTools.TypeByName(typeName);
        return t == null ? null : AccessTools.DeclaredMethod(t, method);
    }

    /// <summary>Modo leve: tira os ganchos de alta frequência quando o custo do próprio medidor passa da meta.</summary>
    public static void EnterLightMode()
    {
        if (LightMode) return;
        LightMode = true;
        foreach (Entry e in Entries.Where(x => x.Heavy).ToArray())
        {
            try { H.Unpatch(e.Target, HarmonyPatchType.All, HarmonyId); }
            catch (Exception) { /* já removido */ }
            if (!LightRemoved.Contains(e.Label)) LightRemoved.Add(e.Label);
        }
        BotMeterPlugin.Log.LogInfo("meter cost above target for 3 windows: high-frequency hooks removed (light mode) until the game restarts.");
    }

    // ---- Calibração do custo real de um gancho ----

    [MethodImpl(MethodImplOptions.NoInlining)]
    static int CalibTarget(int x) => x + 1;

    /// <summary>
    /// Mede o custo de um gancho completo, com o trampolim do Harmony e o Mono do Unity: chama um método vazio da própria
    /// TRL-BotMeter N vezes sem patch e N vezes com o mesmo par Prefix/Finalizer dos ganchos reais (instância Harmony
    /// separada, desfeita no fim) e guarda a diferença em Probe.HookNs. Falhando, vale o custo do par puro (Probe.HookNsRaw).
    /// Chamar no Awake, na thread principal, depois de Probe.Calibrate.
    /// </summary>
    public static void CalibrateHooks()
    {
        var h = new Harmony(HarmonyId + ".calib");
        try
        {
            const int N = 200_000;
            MethodInfo target = AccessTools.Method(typeof(PatchRegistry), nameof(CalibTarget));
            int sink = 0;
            for (int i = 0; i < 20_000; i++) sink += CalibTarget(i); // aquece o JIT

            long t0 = Stopwatch.GetTimestamp();
            for (int i = 0; i < N; i++) sink += CalibTarget(i);
            long plain = Stopwatch.GetTimestamp() - t0;

            h.Patch(target,
                prefix: new HarmonyMethod(Hook(nameof(Hooks.PreBrain))),
                finalizer: new HarmonyMethod(Hook(nameof(Hooks.FinBrain))));
            bool was = Probe.Active;
            Probe.Active = true;
            Probe.Epoch++;
            for (int i = 0; i < 20_000; i++) sink += CalibTarget(i); // gera o método dinâmico do Harmony

            t0 = Stopwatch.GetTimestamp();
            for (int i = 0; i < N; i++) sink += CalibTarget(i);
            long patched = Stopwatch.GetTimestamp() - t0;
            Probe.Active = was;
            Probe.Epoch++;
            Probe.ResetAll();

            double ns = (patched - plain) * 1e9 / Stopwatch.Frequency / N;
            if (sink != int.MinValue && ns > 0) Probe.HookNs = Math.Max(ns, Probe.HookNsRaw);
        }
        catch (Exception e)
        {
            BotMeterPlugin.Log.LogWarning("hook calibration failed, using the raw pair cost: " + e.Message);
        }
        finally
        {
            try { h.UnpatchSelf(); } catch (Exception) { /* nada a desfazer */ }
        }
    }
}
```

### 5.17 `tests/Tests.csproj` e `tests/Program.cs`

Roda com `dotnet run -c Release` (net9.0), em `mods/TRL-BotMeter/tests/`. Compila os mesmos arquivos do plugin que não dependem do jogo.

```xml
<!-- tests/Tests.csproj (em mods/TRL-BotMeter/tests/, ao lado de modded/) -->
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net9.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>disable</ImplicitUsings>
    <!-- LayerTok só é preenchido pelos ganchos (Hooks.cs), que não entram neste projeto de teste. -->
    <NoWarn>CS0649</NoWarn>
  </PropertyGroup>
  <ItemGroup>
    <Compile Include="../modded/Client/Core/Sys.cs" />
    <Compile Include="../modded/Client/Core/Probe.cs" />
    <Compile Include="../modded/Client/Core/LogHistogram.cs" />
    <Compile Include="../modded/Client/Core/SessionPacer.cs" />
    <Compile Include="../modded/Client/Core/Continuation.cs" />
    <Compile Include="../modded/Client/Core/BotCounts.cs" />
    <Compile Include="../modded/Client/Core/Window.cs" />
    <Compile Include="../modded/Client/Core/LineWriters.cs" />
    <Compile Include="../modded/Client/Output/LineBuilder.cs" />
    <Compile Include="../modded/Client/Output/FileSink.cs" />
    <Compile Include="../modded/Client/Output/Retention.cs" />
  </ItemGroup>
</Project>
```

```csharp
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Threading;
using TarkovRedLine.BotMeter.Core;
using TarkovRedLine.BotMeter.Output;

static class T
{
    static int _fail, _ok;

    static void Check(bool cond, string what)
    {
        if (cond) { _ok++; Console.WriteLine("  ok   " + what); }
        else { _fail++; Console.WriteLine("  FAIL " + what); }
    }

    static bool Near(double a, double b, double tolRel) => Math.Abs(a - b) <= Math.Abs(b) * tolRel;

    static string Str(LineBuilder b) => Encoding.ASCII.GetString(b.Buffer, 0, b.Length);

    static int Main()
    {
        Console.WriteLine("Probe: tempo próprio com aninhamento");
        Probe.MainThreadId = Environment.CurrentManagedThreadId;
        Probe.Active = true;
        Probe.Epoch++;
        Probe.ResetAll();
        Tok a = Probe.Enter();
        Thread.Sleep(20);
        Tok b = Probe.Enter();
        Thread.Sleep(40);
        Probe.Exit(Sys.Path, b);
        Probe.Exit(Sys.Brain, a);
        double selfA = Probe.TicksToMs(Probe.SelfTicks[Sys.Brain]);
        double selfB = Probe.TicksToMs(Probe.SelfTicks[Sys.Path]);
        double inclA = Probe.TicksToMs(Probe.InclTicks[Sys.Brain]);
        Check(Near(selfA, 20, 0.5), $"self(brain) ~ 20 ms (deu {selfA:F1})");
        Check(Near(selfB, 40, 0.5), $"self(path) ~ 40 ms (deu {selfB:F1})");
        Check(Near(inclA, 60, 0.4), $"incl(brain) ~ 60 ms (deu {inclA:F1})");
        Check(Near(selfA + selfB, inclA, 0.02), "soma dos próprios = inclusivo do pai (sem contar duas vezes)");
        Check(Probe.Calls[Sys.Brain] == 1 && Probe.Calls[Sys.Path] == 1, "contagem de chamadas");

        Console.WriteLine("Probe: mesmo sistema aninhado nele mesmo");
        Probe.ResetAll();
        Tok o = Probe.Enter();
        Thread.Sleep(10);
        Tok i = Probe.Enter();
        Thread.Sleep(10);
        Probe.Exit(Sys.Path, i);
        Probe.Exit(Sys.Path, o);
        double selfSum = Probe.TicksToMs(Probe.SelfTicks[Sys.Path]);
        Check(Near(selfSum, 20, 0.5), $"self soma ~ 20 ms, sem dobrar (deu {selfSum:F1})");

        Console.WriteLine("Probe: outra thread e sessão antiga");
        Probe.ResetAll();
        var th = new Thread(() =>
        {
            Tok t = Probe.Enter();
            Thread.Sleep(15);
            Probe.Exit(Sys.Vision, t);
        });
        th.Start();
        th.Join();
        double off = Probe.TicksToMs(Probe.OffThreadTicks[Sys.Vision]);
        Check(Near(off, 15, 0.6), $"tempo fora da thread principal registrado à parte (deu {off:F1})");
        Check(Probe.SelfTicks[Sys.Vision] == 0, "não entra no tempo do frame");

        Tok old = Probe.Enter();
        Probe.Epoch++;
        Probe.Exit(Sys.Brain, old);
        Check(Probe.Calls[Sys.Brain] == 0, "Exit de uma sessão anterior é ignorado (época)");

        Probe.Active = false;
        Check(Probe.Enter().Kind == 0, "inativo: Enter devolve token ignorado");

        Console.WriteLine("Probe: pilha desbalanceada se recupera no fim do frame");
        Probe.Active = true;
        Probe.Epoch++;
        Probe.Enter();
        Probe.Enter();
        Probe.ResetFrame();
        Tok r = Probe.Enter();
        Probe.Exit(Sys.Brain, r);
        Check(Probe.Calls[Sys.Brain] == 1, "ResetFrame zera a profundidade");

        Console.WriteLine("Probe: custo do gancho");
        Probe.Calibrate();
        Check(Probe.HookNs > 0 && Probe.HookNs < 2000, $"par Enter/Exit custa {Probe.HookNs:F0} ns");

        Console.WriteLine("LogHistogram");
        var h = new LogHistogram();
        for (int k = 1; k <= 100; k++) h.Add(k);
        Check(Near(h.Percentile(0.50), 50, 0.25), $"p50 ~ 50 (deu {h.Percentile(0.50):F1})");
        Check(Near(h.Percentile(0.95), 95, 0.25), $"p95 ~ 95 (deu {h.Percentile(0.95):F1})");
        Check(Near(h.Percentile(0.99), 99, 0.25), $"p99 ~ 99 (deu {h.Percentile(0.99):F1})");
        Check(h.Max == 100f && h.Count == 100 && Near(h.Sum, 5050, 0.001), "max, contagem e soma exatos");
        var e = new LogHistogram();
        Check(e.Percentile(0.5) == 0f, "vazio devolve 0");
        e.Add(float.NaN);
        e.Add(-3f);
        e.Add(5000f);
        Check(e.Count == 3 && e.Max == 5000f, "NaN e negativo viram 0; valor enorme cabe no último bucket");

        Console.WriteLine("LineBuilder");
        var lb = new LineBuilder(256);
        lb.Int(-123).Ch(',').Int(0).Ch(',').Int(long.MaxValue).Ch(',').Int(long.MinValue);
        Check(Str(lb) == "-123,0,9223372036854775807,-9223372036854775808", "inteiros, incluindo extremos: " + Str(lb));
        lb.Clear();
        lb.Ms(1.2345).Ch(',').Ms(0).Ch(',').Ms(12.0).Ch(',').Ms(double.NaN).Ch(',').Ms(-4).Ch(',').Ms(0.05);
        Check(Str(lb) == "1.235,0.000,12.000,0.000,0.000,0.050", "Ms: " + Str(lb));
        lb.Clear();
        lb.Ms2(0).Ch(',').Ms2(1.236).Ch(',').Ms2(0.004).Ch(',').Ms2(12.5).Ch(',').Ms2(0.07);
        Check(Str(lb) == "0,1.24,0,12.50,0.07", "Ms2: " + Str(lb));
        lb.Clear();
        lb.Str("a\"b\\c\né");
        Check(Str(lb) == "\"a\\\"b\\\\c??\"", "Str escapa aspas e barra; fora do ASCII vira '?': " + Str(lb));
        var small = new LineBuilder(4);
        small.Raw("abcdefgh");
        Check(small.Overflow && small.Length == 0, "estouro marca Overflow sem escrever pela metade");

        Console.WriteLine("FileSink");
        string dir = Path.Combine(Path.GetTempPath(), "botmeter-test-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        string path = Path.Combine(dir, "raid_a.jsonl");
        var sink = new FileSink(path, append: false);
        byte[] l1 = Encoding.ASCII.GetBytes("{\"k\":\"h\"}\n");
        byte[] l2 = Encoding.ASCII.GetBytes("{\"k\":\"w\"}\n");
        Check(sink.TryWrite(l1, l1.Length) && sink.TryWrite(l2, l2.Length), "duas linhas aceitas");
        Check(!sink.TryWrite(new byte[200_000], 200_000), "linha maior que o bloco é descartada e contada");
        sink.Dispose();
        Check(File.ReadAllText(path) == "{\"k\":\"h\"}\n{\"k\":\"w\"}\n", "conteúdo e ordem preservados");
        Check(sink.Dropped == 1 && !sink.Failed, "descartes contados, sem falha");
        var sink2 = new FileSink(path, append: true);
        byte[] l3 = Encoding.ASCII.GetBytes("{\"k\":\"r\"}\n");
        sink2.TryWrite(l3, l3.Length);
        sink2.Dispose();
        Check(File.ReadAllText(path).EndsWith("{\"k\":\"r\"}\n") && File.ReadAllLines(path).Length == 3, "append continua o arquivo");

        var s3 = new FileSink(Path.Combine(dir, "raid_busy.jsonl"), append: false);
        bool blocked = false;
        try { using var x = new FileStream(Path.Combine(dir, "raid_busy.jsonl"), FileMode.Append, FileAccess.Write, FileShare.Read); }
        catch (IOException) { blocked = true; }
        Check(blocked, "segunda instância não consegue abrir para escrita o arquivo em uso");
        s3.Dispose();

        Console.WriteLine("Retention");
        foreach (string f in Directory.GetFiles(dir)) File.Delete(f);
        for (int k = 0; k < 6; k++)
        {
            string f = Path.Combine(dir, $"raid_{k}.jsonl");
            File.WriteAllBytes(f, new byte[1000]);
            File.SetLastWriteTimeUtc(f, DateTime.UtcNow.AddMinutes(-60 + k * 10));
        }
        Retention.Apply(dir, maxFiles: 3, maxBytes: long.MaxValue);
        string[] left = Directory.GetFiles(dir);
        Array.Sort(left);
        Check(left.Length == 3 && left[0].EndsWith("raid_3.jsonl") && left[2].EndsWith("raid_5.jsonl"), "mantém os 3 mais recentes");
        Retention.Apply(dir, maxFiles: 100, maxBytes: 1500);
        Check(Directory.GetFiles(dir).Length == 1 && Directory.GetFiles(dir)[0].EndsWith("raid_5.jsonl"), "limite de tamanho apaga os antigos, nunca o mais recente");
        Retention.Apply(dir, maxFiles: 1, maxBytes: 1);
        Check(Directory.GetFiles(dir).Length == 1, "o mais recente nunca é apagado, mesmo acima do limite");
        var busy = new FileSink(Path.Combine(dir, "raid_old.jsonl"), append: false);
        File.SetLastWriteTimeUtc(Path.Combine(dir, "raid_old.jsonl"), DateTime.UtcNow.AddDays(-2));
        Retention.Apply(dir, maxFiles: 1, maxBytes: long.MaxValue);
        Check(File.Exists(Path.Combine(dir, "raid_old.jsonl")), "arquivo aberto por outra instância não é apagado");
        busy.Dispose();
        Directory.Delete(dir, true);

        FileSinkFailure();
        Pacer();
        ContinuationRules();
        JsonLines();

        Console.WriteLine($"\n{_ok} ok, {_fail} falhas");
        return _fail == 0 ? 0 : 1;
    }

    static void FileSinkFailure()
    {
        Console.WriteLine("FileSink: gravação que falha");
        var bad = new FileSink(new ThrowStream(), "x");
        byte[] l = Encoding.ASCII.GetBytes("{\"k\":\"w\"}\n");
        Check(bad.TryWrite(l, l.Length), "a linha é aceita (a falha só aparece na thread de gravação)");
        for (int i = 0; i < 200 && !bad.Failed; i++) Thread.Sleep(10);
        Check(bad.Failed, "a falha da gravação é registrada em Failed");
        int before = bad.Dropped;
        Check(!bad.TryWrite(l, l.Length) && bad.Dropped == before + 1, "com falha, a linha seguinte é descartada e contada");
        var sw = System.Diagnostics.Stopwatch.StartNew();
        bad.Dispose();
        Check(sw.ElapsedMilliseconds < 2500, $"Dispose não trava com o fluxo em falha ({sw.ElapsedMilliseconds} ms)");
    }

    static void Pacer()
    {
        Console.WriteLine("SessionPacer: tempo do frame e fases");
        var p = new SessionPacer(0, -1);
        Check(p.Phase == 'c' && p.WindowLength == 1.0, "nasce em carregando, janela de 1 s");
        Check(p.FrameMs(10.0) < 0, "primeiro frame não tem duração");
        Check(Near(p.FrameMs(10.016), 16, 0.01), "frame = intervalo entre dois fechamentos");
        Check(!p.TryAdvance(100), "carregando não passa para regime antes do tempo");
        Check(p.OnGameStarted(30) && p.Phase == 'i' && p.StartedAt == 30, "OnGameStarted: carregando vira início");
        Check(!p.OnGameStarted(31), "um segundo OnGameStarted não muda nada");
        Check(!p.TryAdvance(89.9) && p.TryAdvance(90) && p.Phase == 'r' && p.WindowLength == 10.0, "início dura 60 s e vira regime com janela de 10 s");

        var mid = new SessionPacer(500, 10);
        Check(mid.Phase == 'i' && Near(mid.StartedAt, 490, 0.001), "sessão aberta 10 s depois do aviso começa em início");
        Check(mid.TryAdvance(550) && mid.Phase == 'r', "e vira regime quando completam 60 s do aviso");
        Check(new SessionPacer(500, 100).Phase == 'r', "sessão aberta 100 s depois do aviso começa em regime");

        var lost = new SessionPacer(0, -1);
        Check(!lost.TryAdvance(599) && lost.TryAdvance(601) && lost.Phase == 'r', "sem OnGameStarted, o carregamento vira regime após 10 min");

        var w = new SessionPacer(0, -1);
        w.StartWindow(5);
        Check(!w.WindowDue(5.9) && w.WindowDue(6.0), "janela de carregamento vence em 1 s");

        Console.WriteLine("SessionPacer: orçamento de picos");
        var s = new SessionPacer(0, -1);
        bool detail;
        int sent = 0;
        for (int k = 0; k < 6; k++)
        {
            double t = 10 + k * 5;
            if (s.CanSpike(t, 0, out detail))
            {
                Check(!detail, "picos do carregamento não levam detalhe");
                s.CommitSpike(t, detail);
                sent++;
            }
        }
        Check(sent == 3, $"carregamento permite 3 picos (deu {sent})");
        Check(!s.CanSpike(10 + 5, 0, out detail) && s.SpikesSkipped >= 3, "acima do orçamento, o pico é descartado e contado");

        s.OnGameStarted(60);
        int startSent = 0, startDetail = 0;
        for (int k = 0; k < 30; k++)
        {
            double t = 100 + k * 5;
            if (s.CanSpike(t, 0, out detail))
            {
                if (detail) startDetail++;
                s.CommitSpike(t, detail);
                startSent++;
            }
        }
        Check(startSent == 20 && startDetail == 20, $"início permite 20 picos, todos com detalhe (deu {startSent}/{startDetail})");

        Check(s.TryAdvance(60 + 61) && s.Phase == 'r', "início vira regime");
        int regSent = 0, regDetail = 0;
        for (int k = 0; k < 60; k++)
        {
            double t = 1000 + k * 5;
            if (s.CanSpike(t, 0, out detail))
            {
                if (detail) regDetail++;
                s.CommitSpike(t, detail);
                regSent++;
            }
        }
        Check(s.SpikesSent == 50 && regSent == 27, $"o teto de 50 picos por raid vale (total {s.SpikesSent}, regime {regSent})");
        Check(regDetail == 0 && s.SpikesDetail == 20, "o detalhe para nos 20 primeiros");

        var g = new SessionPacer(0, 200);
        Check(g.CanSpike(1000, 0, out detail), "regime aceita o primeiro pico");
        g.CommitSpike(1000, detail);
        Check(!g.CanSpike(1004.9, 0, out detail) && g.CanSpike(1005.0, 0, out detail), "mínimo de 5 s entre picos");
        Check(!g.CanSpike(2000, SessionPacer.MaxSpikeFileBytes, out detail), "arquivo de 1 MB ou mais não recebe mais picos");
    }

    static string Head(string map, string raid) =>
        "{\"k\":\"h\",\"v\":1,\"map\":\"" + map + "\",\"raid\":\"" + raid + "\"}\n";

    static string MakeRaidFile(string dir, string name, string content, int ageMin)
    {
        string f = Path.Combine(dir, name);
        File.WriteAllText(f, content);
        File.SetLastWriteTimeUtc(f, DateTime.UtcNow.AddMinutes(-ageMin));
        return f;
    }

    static void ContinuationRules()
    {
        Console.WriteLine("Continuation: reconexão na mesma raid");
        string d = Path.Combine(Path.GetTempPath(), "botmeter-cont-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(d);
        const long cap = 2 * 1024 * 1024;
        string win = "{\"k\":\"w\"}\n";
        string end = "{\"k\":\"e\",\"reason\":\"destroy\"}\n";

        string a = MakeRaidFile(d, "raid_a.jsonl", Head("factory4_day", "abc") + win, 5);
        ContinuationResult r = Continuation.TryFind(d, "factory4_day", "abc", 30, cap);
        Check(r.Path == a && !r.NeedsNewline && !r.AfterEnd, "arquivo sem linha de fim, mesmo mapa e mesma raid: continua");

        MakeRaidFile(d, "raid_a.jsonl", Head("factory4_day", "abc") + win + "{\"k\":\"w\",\"x\"", 5);
        r = Continuation.TryFind(d, "factory4_day", "abc", 30, cap);
        Check(r.Path == a && r.NeedsNewline, "última linha cortada: a linha de reconexão começa por uma quebra");

        MakeRaidFile(d, "raid_a.jsonl", Head("factory4_day", "abc") + win + end, 5);
        r = Continuation.TryFind(d, "factory4_day", "abc", 30, cap);
        Check(r.Path == a && r.AfterEnd, "queda de rede ou saída normal gravam a linha de fim: com o identificador igual, continua");

        r = Continuation.TryFind(d, "factory4_day", "", 30, cap);
        Check(r.Path == null, "sem identificador da raid, arquivo com linha de fim é outra raid");

        MakeRaidFile(d, "raid_a.jsonl", Head("factory4_day", "") + win, 5);
        r = Continuation.TryFind(d, "factory4_day", "", 30, cap);
        Check(r.Path == a, "sem identificador e sem linha de fim, o mesmo mapa recente continua");

        MakeRaidFile(d, "raid_a.jsonl", Head("factory4_day", "abc") + win, 5);
        Check(Continuation.TryFind(d, "bigmap", "abc", 30, cap).Path == null, "outro mapa: arquivo novo");
        Check(Continuation.TryFind(d, "factory4_day", "xyz", 30, cap).Path == null, "outra raid: arquivo novo");
        MakeRaidFile(d, "raid_a.jsonl", Head("factory4_day", "abc") + win, 45);
        Check(Continuation.TryFind(d, "factory4_day", "abc", 30, cap).Path == null, "gravado há mais de 30 min: arquivo novo");
        MakeRaidFile(d, "raid_a.jsonl", Head("factory4_day", "abc") + win, 5);
        Check(Continuation.TryFind(d, "factory4_day", "abc", 30, 10).Path == null, "arquivo no teto de tamanho: arquivo novo");

        string b = MakeRaidFile(d, "raid_b.jsonl", Head("factory4_day", "abc") + win, 1);
        Check(Continuation.TryFind(d, "factory4_day", "abc", 30, cap).Path == b, "entre vários, usa o mais recente");
        Check(Continuation.TryFind(Path.Combine(d, "nao-existe"), "m", "r", 30, cap).Path == null, "pasta inexistente: sem erro");

        Console.WriteLine("Continuation: mapa conhecido só depois da abertura");
        string headNoMap = "{\"k\":\"h\",\"v\":1,\"map\":\"\",\"raid\":\"abc\"}\n";
        string mapLine = "{\"k\":\"m\",\"t\":3.2,\"map\":\"factory4_day\"}\n";
        File.Delete(Path.Combine(d, "raid_b.jsonl"));
        a = MakeRaidFile(d, "raid_a.jsonl", headNoMap + win + mapLine + win, 5);
        Check(Continuation.TryFind(d, "factory4_day", "abc", 30, cap).Path == a, "mapa na linha m: continua com o mesmo mapa");
        Check(Continuation.TryFind(d, "bigmap", "abc", 30, cap).Path == null, "mapa na linha m diferente do atual: arquivo novo");
        Check(Continuation.TryFind(d, "", "abc", 30, cap).Path == a, "mapa atual ainda desconhecido: a raid decide");
        Check(Continuation.TryFind(d, "", "", 30, cap).Path == null, "sem raid e sem mapa nos dois lados: não dá para saber, arquivo novo");
        a = MakeRaidFile(d, "raid_a.jsonl", headNoMap + win, 5);
        Check(Continuation.TryFind(d, "factory4_day", "", 30, cap).Path == null, "sem identificador da raid e com mapa desconhecido no arquivo: arquivo novo");

        Directory.Delete(d, true);
    }

    /// <summary>Uma linha do arquivo é um JSON válido terminado em exatamente uma quebra de linha.</summary>
    static bool IsJsonLine(string line, string what, out JsonElement root)
    {
        root = default;
        string body = line.TrimStart('\n');
        bool oneNewline = body.EndsWith("\n") && body.IndexOf('\n') == body.Length - 1;
        try
        {
            using var doc = JsonDocument.Parse(body.TrimEnd('\n'));
            root = doc.RootElement.Clone();
        }
        catch (Exception e)
        {
            Console.WriteLine("  (JSON inválido em " + what + ": " + e.Message + ")\n  " + line);
            return false;
        }
        return oneNewline && root.ValueKind == JsonValueKind.Object;
    }

    static string TakeLine(LineBuilder b)
    {
        string s = Encoding.ASCII.GetString(b.Buffer, 0, b.Length);
        b.Clear();
        return s;
    }

    static bool Arr(JsonElement e, string name, int len) =>
        e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.Array && v.GetArrayLength() == len;

    static void JsonLines()
    {
        Console.WriteLine("Formato do arquivo: cada linha é um JSON válido");
        var b = new LineBuilder(64 * 1024);
        var samples = new List<string>();

        // Cabeçalho, com texto que exige escape.
        var h = new HeaderData
        {
            Meter = "0.1.0", Eft = 40087, Map = "", Mode = "client", Join = "reconnect", Raid = "9f1c2d3e4a5b",
            Inst = "3b1f0a9c77d24e11", Utc = "2026-10-30T12:00:00Z", Continues = "raid_20261030_115500_000_factory4_day_3b1f0a9c.jsonl",
            MidRaid = true, SinceStartS = 12.5, FocusGate = true, HookNs = 180.2, HookNsRaw = 57.3, Light0 = false,
            Mem0Mb = 2048, Retained0 = 40, Cpu = "AMD Ryzen \"X\" \\ é", Cores = 8, RamMb = 32768, Gpu = "NVIDIA GeForce RTX",
            VramMb = 12288, Res = "2560x1440", Quality = 3,
            Mods = new[] { "com.fika.core@2.10.5", "me.sol.sain@4.8.0" }, PatchMissing = new[] { "fika_remote", "mover(light)" },
        };
        LineWriters.Header(b, h);
        string line = TakeLine(b);
        samples.Add(line);
        bool ok = IsJsonLine(line, "cabeçalho", out JsonElement r);
        Check(ok && r.GetProperty("k").GetString() == "h" && r.GetProperty("map").GetString() == "", "cabeçalho: JSON válido, mapa vazio permitido");
        Check(ok && r.GetProperty("hw").GetProperty("cpu").GetString() == "AMD Ryzen \"X\" \\ ?", "cabeçalho: aspas, barra e caractere fora do ASCII");
        Check(ok && Arr(r, "mods", 2) && Arr(r, "sys", Sys.Count) && Arr(r, "patch_missing", 2), "cabeçalho: listas de mods, sistemas e ausentes");
        LineWriters.Header(b, new HeaderData());
        Check(IsJsonLine(TakeLine(b), "cabeçalho vazio", out _), "cabeçalho com todos os campos vazios continua válido");

        // Linhas pequenas.
        LineWriters.Own(b, "layer_a", "SAIN");
        line = TakeLine(b);
        samples.Add(line);
        Check(IsJsonLine(line, "own", out r) && r.GetProperty("owner").GetString() == "SAIN", "linha own");
        LineWriters.MapKnown(b, 3.25, "factory4_day");
        line = TakeLine(b);
        samples.Add(line);
        Check(IsJsonLine(line, "m", out r) && r.GetProperty("map").GetString() == "factory4_day", "linha m (mapa conhecido depois)");
        LineWriters.Reconnect(b, false, "2026-10-30T12:05:00Z", true);
        line = TakeLine(b);
        samples.Add(line);
        Check(IsJsonLine(line, "r", out r) && r.GetProperty("after_end").GetInt32() == 1, "linha r (reconexão)");
        LineWriters.Reconnect(b, true, "2026-10-30T12:05:00Z", false);
        string cut = TakeLine(b);
        Check(cut.StartsWith("\n{") && IsJsonLine(cut, "r com quebra", out _), "linha r depois de uma linha cortada começa por quebra de linha");
        LineWriters.End(b, 1234.5, "destroy", 98765, 7, 3, -1, false, 0, false, 2100, 41, 8);
        line = TakeLine(b);
        samples.Add(line);
        Check(IsJsonLine(line, "e", out r) && r.GetProperty("reason").GetString() == "destroy" && r.GetProperty("died").GetInt32() == 0, "linha e (fim)");

        // Janela nas três fases, com bots, remotos e off-thread.
        foreach (char ph in new[] { 'c', 'i', 'r' })
        {
            Probe.ResetAll();
            var w = new Window();
            w.Reset(0, ph);
            for (int i = 0; i < 100; i++)
            {
                w.Frames++;
                w.Frame.Add(16f + i % 7);
                w.Self[Sys.Brain].Add(2.5f + i % 3);
                w.Self[Sys.Path].Add(i % 10 == 0 ? 4.2f : 0f);
            }
            w.Calls[Sys.Brain] = 100; w.ActiveFrames[Sys.Brain] = 100; w.InclMs[Sys.Brain] = 300.5;
            w.Calls[Sys.Path] = 20; w.ActiveFrames[Sys.Path] = 10; w.InclMs[Sys.Path] = 42;
            w.Close.Add(0.03f);
            w.GcCollections = 1; w.AllocSumKb = 120.5; w.AllocMaxKb = 40;
            w.AddBots(new BotCounts { Available = true, Awake = 12, Asleep = 3, Dead = 5, Retained = 40, RetainedDead = 7, RemoteKnown = true, Remote = 9 });
            var off = new double[Sys.Count];
            off[Sys.SainBot] = 7.25;
            w.Write(b, 10.0, 0.012, false, 0, off);
            line = TakeLine(b);
            if (ph == 'r') samples.Add(line);
            ok = IsJsonLine(line, "janela " + ph, out r);
            Check(ok && r.GetProperty("ph").GetString() == ph.ToString() && Arr(r, "frame", 4), $"janela '{ph}': JSON válido, fase e percentis");
            Check(ok && r.GetProperty("bots").GetProperty("on").GetInt32() == 1 && Arr(r.GetProperty("bots"), "awake", 3)
                && Arr(r.GetProperty("bots"), "remote", 3), $"janela '{ph}': contagens de bots e de jogadores remotos");
            Check(ok && Arr(r.GetProperty("sys").GetProperty("brain"), "self", 4) && r.GetProperty("sys").GetProperty("sain_bot").GetProperty("off").GetDouble() > 7
                && Arr(r.GetProperty("meter"), "close", 4), $"janela '{ph}': sistemas, tempo fora da thread principal e custo do medidor");
        }

        // Janela vazia, com NaN, infinito e valores enormes.
        var w2 = new Window();
        w2.Reset(0, 'r');
        w2.Frames = 1;
        w2.Frame.Add(float.NaN);
        w2.Frame.Add(1e9f);
        w2.Self[Sys.Brain].Add(-5f);
        w2.AllocSumKb = double.NaN;
        w2.Write(b, 5.0, double.PositiveInfinity, true, 3, new double[Sys.Count]);
        ok = IsJsonLine(TakeLine(b), "janela extrema", out r);
        Check(ok && r.GetProperty("bots").GetProperty("on").GetInt32() == 0 && Arr(r.GetProperty("bots"), "dead", 3), "janela sem bots, com NaN e infinito: válida, contagens zeradas");

        // Pico: com a caixa-preta cheia, sem ela, com ela vazia, e estouro do buffer.
        Probe.ResetAll();
        Probe.SelfTicks[Sys.Brain] = System.Diagnostics.Stopwatch.Frequency / 100;
        var ring = new FrameRing();
        for (int i = 0; i < 1200; i++) ring.Push(i * 0.005f, 5f + i % 50);
        LineWriters.Spike(b, 6.0, 'r', 85.0, "brain", 60.0, "factory4_day", 10, 2, 1, ring, 6f);
        line = TakeLine(b);
        ok = IsJsonLine(line, "pico com detalhe", out r);
        bool rows = ok && r.TryGetProperty("d", out var d) && d.GetArrayLength() > 100 && d[0].GetArrayLength() == 2 + Sys.Count;
        Check(ok && r.GetProperty("map").GetString() == "factory4_day" && r.GetProperty("dom").GetString() == "brain" && Arr(r, "bots", 3), "pico: mapa, sistema dominante e bots");
        Check(rows, $"pico: detalhe dos últimos 5 s com {2 + Sys.Count} colunas por frame ({line.Length} bytes)");
        Check(line.Length < 60 * 1024, "pico com a caixa-preta cheia cabe no buffer da sessão (60 KB)");
        LineWriters.Spike(b, 6.0, 'i', 85.0, "other", 0.0, "", 0, 0, 0, null, 6f);
        ok = IsJsonLine(TakeLine(b), "pico sem detalhe", out r);
        Check(ok && !r.TryGetProperty("d", out _), "pico sem detalhe e com mapa vazio: válido, sem o campo d");
        LineWriters.Spike(b, 6.0, 'r', 85.0, "brain", 60.0, "factory4_day", 1, 1, 1, new FrameRing(), 6f);
        ok = IsJsonLine(TakeLine(b), "pico com caixa-preta vazia", out r);
        Check(ok && r.TryGetProperty("d", out var d0) && d0.GetArrayLength() == 0, "pico com caixa-preta vazia: d é uma lista vazia");
        var tiny = new LineBuilder(100);
        LineWriters.Spike(tiny, 6.0, 'r', 85.0, "brain", 60.0, "factory4_day", 1, 1, 1, ring, 6f);
        Check(tiny.Overflow, "buffer pequeno demais marca Overflow (a sessão regrava o pico sem o detalhe)");

        // Exemplo de pico para o arquivo de amostras: caixa-preta pequena.
        Probe.ResetAll();
        Probe.SelfTicks[Sys.Brain] = System.Diagnostics.Stopwatch.Frequency / 100;
        var small = new FrameRing();
        for (int i = 0; i < 8; i++) small.Push(5.0f + i * 0.1f, 14f + i * 9f);
        LineWriters.Spike(b, 5.8, 'r', 85.0, "brain", 60.0, "factory4_day", 12, 3, 5, small, 5.8f);
        samples.Add(TakeLine(b));

        string? file = Environment.GetEnvironmentVariable("BOTMETER_SAMPLES");
        if (!string.IsNullOrEmpty(file)) File.WriteAllText(file, string.Concat(samples));
    }
}

/// <summary>Fluxo cuja gravação sempre falha, para testar o FileSink.</summary>
sealed class ThrowStream : Stream
{
    public override bool CanRead => false;
    public override bool CanSeek => false;
    public override bool CanWrite => true;
    public override long Length => throw new NotSupportedException();
    public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
    public override void Flush() { }
    public override int Read(byte[] buffer, int offset, int count) => throw new NotSupportedException();
    public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
    public override void SetLength(long value) => throw new NotSupportedException();
    public override void Write(byte[] buffer, int offset, int count) => throw new IOException("disco cheio (simulado)");
}
```

## 6. Fluxo de dados

```
[Unity: todo frame]
  Update: o jogo roda; os ganchos abrem e fecham cronômetros (Probe.Enter/Exit na pilha da thread principal)
    BotsController.method_0 -> BotsClass.UpdateByUnity (brain)            (BotsClass.cs:272)
      -> BotOwner.UpdateManual de cada bot -> camadas BigBrain (layer_a/b/c/other) -> lógicas
         -> BotPathFinderClass.GoToPosition/FindPath (path), EnemyInfo.CheckLookEnemy (vision),
            CoverPointMaster.GetCoverPointMain (cover), BotMover.SetPlayerToNavMesh (mover)
    SAIN: BotComponent.LateUpdate, SAINEnemyController.LateUpdate, CoverFinderComponent.Update
    BotEventHandler.PlaySound (hearing) fora do laço de bots, quando alguém faz barulho
  LateUpdate (FrameLoop, DefaultExecutionOrder 32000, por último)
    1. há GameWorld de raid e sessão ainda não aberta? -> Session.TryBegin (abre arquivo, escreve cabeçalho, liga o Probe)
    2. Session.CloseFrame: frameMs = intervalo desde o fechamento anterior (SessionPacer.FrameMs; o primeiro frame e o primeiro depois de perder o foco não contam); sem foco (teste desligado no headless) -> só conta; senão:
       - histograma do frame e do tempo próprio de cada sistema (Probe.SelfTicks), chamadas, tempo inclusivo
       - alocação ~ delta do heap gerenciado (se não houve coleta), coletas
       - FrameRing.Push (caixa-preta de 5 s)
       - frameMs >= Spike Threshold -> Session.OnSpike (orçamento, sistema dominante, detalhe dos últimos 5 s)
       - a cada 1 s: BotCensus.Sample (acordados, suspensos, mortos, lista estática) e checagem de morte do jogador local
       - fim da janela (1 s no carregamento e no início, 10 s no regime) -> Window.Write -> LineBuilder -> FileSink.TryWrite
       - Probe.ResetFrame
[Thread do FileSink] grava os blocos em raid_<utc>_<mapa>_<inst>.jsonl (append, flush por bloco)
[GameWorld.OnGameStarted] fim do carregamento: fase c -> i; 60 s depois, i -> r (o instante fica guardado mesmo sem sessão; sessão aberta depois começa em i ou r)
[GameWorld.OnDestroy | mundo some | OnApplicationQuit | desligado no F12] Session.End: janela parcial, linha final k:"e", dispose do sink (idempotente)
```

Linhas do arquivo (`k`): `h` cabeçalho, `w` janela, `s` pico (com o detalhe `d` nos primeiros 20), `own` dono de um slot de camada, `m` mapa conhecido depois da abertura, `r` reconexão (continuação, com `after_end:1` se o arquivo já tinha a linha de fim), `e` fim. Cada linha é um JSON completo; só a última de um arquivo cortado pode estar incompleta. O viés do próprio medidor (cada gancho inclui parte do custo do cronômetro, o que infla sobretudo `layer_*`, de métodos minúsculos) se corrige na análise: subtrair de cada sistema `n × hook_ns` (campo `n` da janela e `hook_ns` do cabeçalho). A ferramenta de agregação é outro item. Outro cuidado de leitura: `incl` conta em dobro quando o mesmo sistema aninha nele mesmo (`path`: `GoToPosition` chama `CalculatePathFull`); o custo de um sistema é o `sum` (tempo próprio), não o `incl` (CR-01-04). `retained`, `retained_dead` e `retained_gone` valem `-1` quando a lista estática do jogo não foi achada (CR-01-02).

### Exemplos de linhas (gerados pelos testes)

Uma linha de cada tipo, como o `LineWriters` e a `Window` as escrevem, validadas por leitor de JSON em 5.17. Os valores são ilustrativos (dados fabricados pelo teste: por exemplo, `sum` maior que `incl` não acontece de verdade), e a caixa-preta `d` do pico traz tempo, tempo do frame e um valor por sistema, na ordem do campo `sys` do cabeçalho. Formato do arquivo para a ferramenta de agregação (outro item).

```jsonl
{"k":"h","v":1,"meter":"0.1.0","eft":40087,"map":"","mode":"client","join":"reconnect","raid":"9f1c2d3e4a5b","inst":"3b1f0a9c77d24e11","utc":"2026-10-30T12:00:00Z","continues":"raid_20261030_115500_000_factory4_day_3b1f0a9c.jsonl","midraid":1,"since_start_s":12.500,"focus_gate":1,"hook_ns":180.200,"hook_ns_raw":57.300,"light0":0,"mem0_mb":2048,"retained0":40,"retained_gone0":12,"hw":{"cpu":"AMD Ryzen \"X\" \\ ?","cores":8,"ram_mb":32768,"gpu":"NVIDIA GeForce RTX","vram_mb":12288,"res":"2560x1440","q":3},"mods":["com.fika.core@2.10.5","me.sol.sain@4.8.0"],"sys":["brain","mover","path","vision","hearing","cover","spawn_bot","spawn_brain","sain_bot","sain_enemy","sain_cover","layer_a","layer_b","layer_c","layer_other","fika_remote"],"patch_missing":["fika_remote","mover(light)"]}
{"k":"own","slot":"layer_a","owner":"SAIN"}
{"k":"m","t":3.250,"map":"factory4_day"}
{"k":"r","utc":"2026-10-30T12:05:00Z","join":"reconnect","after_end":1}
{"k":"e","t":1234.500,"reason":"destroy","frames":98765,"spikes":[7,3],"death_t":0.000,"died":0,"drop":0,"trunc":0,"mem1_mb":2100,"retained1":41,"retained_dead1":8,"retained_gone1":25}
{"k":"w","t0":0.000,"t1":10.000,"ph":"r","n":100,"unf":0,"frame":[20.672,20.672,20.672,22.000],"bots":{"on":1,"awake":[12,12.000,12],"asleep":[3,3.000,3],"dead":[5,5.000,5],"remote":[9,9.000,9],"retained":40,"retained_dead":7,"retained_gone":25},"gc":{"n":1,"alloc_kb_avg":1.205,"alloc_kb_max":40.000},"sys":{"brain":{"n":100,"fr":100,"self":[3.339,4.500,4.500,4.500],"sum":349.000,"incl":300.500,"off":0.000},"path":{"n":20,"fr":10,"self":[0.001,4.006,4.006,4.200],"sum":42.000,"incl":42.000,"off":0.000},"sain_bot":{"n":0,"fr":0,"self":[0.000,0.000,0.000,0.000],"sum":0.000,"incl":0.000,"off":7.250}},"meter":{"close":[0.029,0.029,0.029,0.030],"hook_est_ms":0.012,"light":0},"drop":0}
{"k":"s","t":5.800,"ph":"r","ms":85.000,"map":"factory4_day","dom":"brain","dom_ms":60.000,"bots":[12,3,5],"d":[[5.00,14.00,10.00,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0],[5.10,23.00,10.00,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0],[5.20,32.00,10.00,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0],[5.30,41.00,10.00,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0],[5.40,50.00,10.00,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0],[5.50,59.00,10.00,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0],[5.60,68.00,10.00,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0],[5.70,77.00,10.00,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0]]}
```

## 7. Riscos e dependências

**Patches existentes em `modded/Patches/` do mod:** nenhum (mod novo).

**Outros mods nos mesmos pontos** (índice de patches do repositório, ver §2): `BotEventHandler.PlaySound` (CustomClasses-Client, prefixo), `BotPathFinderClass.FindPath` (DrakiaXYZ-Waypoints, prefixo), `BotOwner.Create` (TRL-DynamicSpawn), `StandartBotBrain.Activate` (BigBrain, MoreBotsPlugin, spt-custom), `GameWorld.OnDestroy` (5 mods) e `GameWorld.OnGameStarted` (28 patches de 27 mods). Com prefixo `First` e finalizador `Last`, o medidor mede por fora deles, e o tempo desses patches entra na conta do sistema (por exemplo, o `FindPath` do Waypoints entra em `path`). Um prefixo de outro mod com a mesma prioridade `First` pode rodar antes do nosso; nesse caso o tempo dele não entra, e o efeito é de microssegundos. O medidor nunca devolve `false` nem altera `__result`.

**Riscos e mitigações:**

1. **Custo dos ganchos maior que a meta.** Medido: um par `Enter`/`Exit` custa **57 ns** no meu computador (.NET 9, Release). O Mono do Unity costuma ser mais lento (estimo 2 a 4 vezes, sem medição, ❓) e o Harmony acrescenta o trampolim; por isso o `Awake` calibra o gancho **completo** (o mesmo par Prefix/Finalizer num método vazio do medidor, com Harmony e Mono) em vez de só o par `Enter`/`Exit`. Os jogadores remotos do FIKA somam 2 pares por jogador remoto por frame (estimativa, não medida: 40 a 80 pares com 20 a 40 remotos, cerca de 10 a 20 µs) e saem junto no modo leve. O volume por frame é o ponto crítico: as camadas do BigBrain (`ShallUseNow` por camada por bot por frame, D-01) podem somar centenas de chamadas por frame com 30 bots. A meta de 0,1 ms por frame **provavelmente só se sustenta com poucos bots ou no modo leve**. Mitigação: cada janela registra `hook_est_ms` e `close`; o modo leve remove os ganchos de alta frequência após 3 janelas acima da meta; o piloto decide se a meta de 0,1 ms muda.
2. **Alocação por frame aproximada.** `GC.GetTotalMemory(false)` no Mono do Unity (Boehm) tem granularidade de bloco; o valor por frame é impreciso, mas a soma por janela tende a ser confiável. Mitigação: validar no piloto contra o Profiler; plano B: delta por janela entre coletas. Só é medido em frames sem coleta.
3. **Percentil aproximado** (erro de até ~10%): suficiente para atribuir custo; o máximo e a soma são exatos.
4. **Threads.** A pilha do `Probe` é estática e só a thread principal a usa; outras threads só somam em `off` com `Interlocked`. O SAIN `multithread` roda lógica fora da thread principal: aparece em `off`, não no tempo do frame.
5. **Tamanho do arquivo.** Estimativa (❓, medir no piloto): janela de regime ≈ 1,5 KB com ~12 sistemas ativos, ≈ 580 KB por hora; início e carregamento ≈ 150 KB; picos com detalhe ≈ 13 KB cada (até 20 = 260 KB); pior caso a 240 FPS: último segundo frame a frame (240 linhas) mais cerca de 120 amostradas, 17 colunas de até ~6 bytes, perto de 40 KB por pico, ainda dentro do `LineBuilder` de 60 KB e do bloco de 64 KB do `FileSink` (se não couber, o detalhe é descartado e o pico sai sem ele). Raid típica de 30 a 40 min ≈ 0,6 MB. **Correção em relação à spec funcional:** o teto de 1 MB só para picos não impede o crescimento das janelas numa raid muito longa, então há um **teto rígido de 2 MB** (acima dele o medidor para de medir e grava só a linha final com `trunc:1`). Com 30 arquivos de até 2 MB, o limite de 20 MB total é que manda na retenção.
6. **Versão do jogo.** Os pontos foram verificados para o build **40087** (EFT 0.16.9, SPT 4.0.13). O `Assembly-CSharp.dll` vem com versão 0.0.0.0, então usa-se o `FilePrivatePart` do executável, como o BigBrain (`VersionChecker/TarkovVersion.cs`). Outro build: o medidor se desliga e avisa no log, sem patchear.
7. **FIKA.** Sem referência de compilação: leitura por reflexão, tolerante a campo ausente (o campo vira "desconhecido"). `IsInvasion` é `internal static` e existe só no fork `modded-V4-teste-sync`; num FIKA sem ele, `join` sai `none`.
8. **Reconexão.** Sem o `ServerGuid` (fora do FIKA), a continuação do arquivo casa só por mapa e idade (menos de 30 min) e pode juntar duas raids seguidas do mesmo mapa. Com o FIKA, o `ServerGuid` evita isso, e com o `ServerGuid` igual a linha de fim do arquivo anterior **não** impede a continuação (queda de rede e saída para o menu também a gravam); sem identificador, ela impede. A linha `r` leva `after_end`, e arquivo no teto de 2 MB não é continuado. O medidor nunca reescreve linhas já gravadas.
9. **Duas instâncias do jogo no mesmo computador** (headless e cliente): nomes de arquivo com horário (com milissegundos), mapa (ou `unk`) e identificador da instalação, e sufixo `_2`, `_3`... se o nome já existir; o gravador abre com `FileShare.Read` (a segunda instância não consegue escrever no mesmo arquivo); a retenção pula arquivo em uso.
10. **Privacidade.** O arquivo não leva nome de perfil, ID, nome da máquina, usuário do Windows nem endereço de rede. A lista de mods e o hardware (CPU, GPU, RAM) podem identificar uma instalação em conjunto com o identificador aleatório; isso é aceito e deve estar no texto que seus amigos veem (README e linha de log).
11. **Distribuição com FIKA.** No início, cada cliente do FIKA envia ao servidor o GUID e o CRC32 da DLL de cada plugin ([`Main/Utils/FikaModHandler.cs:39`](../../../../mods/FIKA/modded-V4-teste-sync/Fika-Plugin/Fika.Core/Main/Utils/FikaModHandler.cs#L39), `VerifyMods`). Só se o servidor tiver alguma lista `client.mods.required` ou `client.mods.optional` na configuração do FIKA é que ele barra o que está fora dela (`Forbidden`) ou com hash diferente (`HashMismatch`), e o cliente mostra uma tela de erro que só deixa sair ([`ClientService.cs:68`](../../../../references/fika-server/FikaServer/Services/ClientService.cs#L68) (`GetCheckModsResponse`, até `:117`)). Sem lista, tudo é permitido e o hash não é conferido. Conferido em 2026-10-30 na configuração do servidor de teste (`E:\Tarkov Red Line - SERVER TEST`, `SPT/user/mods/fika-server/assets/configs/fika.jsonc`): `required` e `optional` vazios, então nada a fazer ali. O medidor é instalado à mão em poucos jogadores; em outro servidor com lista, o dono precisa pôr `com.trl.botmeter` em `optional` (anotado no README, sem mudança de código).

**TODO confirmar (em jogo, com o piloto):**
- O momento exato em que o `GameWorld` da raid passa a existir durante o carregamento (define o início da fase `c`).
- Injeção do Harmony: `___customLayer`/`___customLogic` (campos privados) com parâmetro `object`; `Finalizer` com `__state`. O código da spec compila, mas só a execução prova (AP-09: o runtime pega injeção de campo errada). O `PatchRegistry` isola cada patch em `try/catch`; um alvo que falha vira `patch_missing`.
- **Preset gráfico do EFT:** a spec funcional pede o preset; o medidor grava só o nível de qualidade do Unity e a resolução. O acesso ao preset do EFT não foi localizado.
- Custo por frame dos bots mortos: não é separável sem cronometrar por bot; o medidor entrega a **contagem** (`dead`, `retained_dead`) e o tempo do laço central, para correlação na análise.
- O ponto exato da hora de início da raid sem o FIKA.
- O momento em que o `LocationId` é atribuído em cada modo (local: `BaseLocalGame-1.cs:574`; online: `NetworkGame-1.cs:551`, depois do `await` de `:536`). Se vier antes da abertura da sessão, o cabeçalho já tem o mapa e a linha `m` não aparece; se vier depois, a linha `m` aparece no primeiro censo de 1 s. A ordem relativa ao carregamento do jogo local (`BaseLocalGame-1.cs:963`) não foi provada.
- `Application.isFocused` no headless: o teste de foco fica desligado nele (headless, `-batchmode` ou sem GPU) por precaução; confirmar no headless real que as janelas saem com `n > 0`. O EFT em raid não tem pausa (só foco); se existir uma, citar o `arquivo.cs:linha` e tratá-la como o foco.
- Jogadores remotos: confirmar em jogo (cliente) que `fika_remote` e `bots.remote` aparecem e quantas chamadas por frame existem de fato (a estimativa de custo da §7 não foi medida).
- "Entrada no meio da raid" mede só o tempo desde o `OnGameStarted` **desta máquina** (`since_start_s`); o relógio da raid no servidor não é lido, então uma invasão registra `join:"invasion"` mas não o minuto da raid em que entrou.

**Ordem de inicialização:** `BepInDependency` Soft em FIKA, BigBrain e SAIN para eles carregarem antes. O patch do SAIN e do BigBrain é resolvido por nome de tipo no `Awake`; se o tipo ainda não existir, o sistema fica ausente (sem erro).

## 8. Checklist de implementação

- [x] Criar `modded/Client/` com o `.csproj` (5.1). **Falta rodar `/compile-mod TRL-BotMeter`** (popula `References/`); avisar antes de qualquer cópia para a pasta do jogo.
- [x] Copiar os arquivos 5.2 a 5.16 (feito pelo `/code-mod`, escritos a partir dos blocos da spec: os arquivos do repositório são idênticos a eles). Compilação de verificação fora do repositório contra as DLLs do jogo: 0 erros, 0 avisos (DLL de 51712 bytes, não entregue); o build de verdade é do `/compile-mod`.
- [x] Criar `tests/` (5.17) em `mods/TRL-BotMeter/tests/` e rodar `dotnet run -c Release`: 102 verificações, 0 falhas (rodado no repositório).
- [x] Escrever `PROPRIEDADES.md` (seção 3) e `CHANGELOG.md` (0.1.0); ajustar o `README.md` (feito pelo `/code-mod`, com a nota do FIKA e a privacidade).
- [ ] In-game, offline: o log mostra `ON` e a pasta; uma raid gera um arquivo com cabeçalho (`k:"h"`), janelas (`k:"w"`) e linha final (`k:"e"`); `patch_missing` coerente com os mods instalados.
- [ ] In-game: a soma de `self` dos sistemas dentro do cérebro não passa do `incl` do `brain`; `layer_a` é o assembly esperado (linha `own`).
- [ ] In-game: o custo próprio (`meter.close` + `hook_est_ms`) com 30 bots; anotar se o modo leve entrou (`light:1`). Regra de decisão: se passar de 0,1 ms por frame na média sem o modo leve entrar, a tarefa não está concluída (ajustar o critério ou a autoproteção antes de distribuir). Conferir também `hook_ns` e `hook_ns_raw` do cabeçalho (o primeiro deve ser maior que o segundo).
- [ ] In-game: em nenhuma janela o `self` máximo de um sistema passa do `frame` máximo (PA-01-02); um pico provocado (muitos bots no cérebro) aponta o sistema certo em `dom`, e não `other`.
- [ ] In-game: falha de gravação (tirar a permissão de escrita da pasta `metrics` ou encher o disco no meio da raid): o jogo segue, o log mostra a linha de desligamento e não há estouro de pilha (PA-01-01).
- [ ] In-game: desligar e religar o medidor no F12 no meio da raid: o arquivo novo tem `midraid:1`, a fase não fica em `c` e as janelas passam a ser de 10 s depois dos 60 s do início (PA-01-04).
- [ ] In-game: abrir a raid e voltar ao menu antes de ela começar: nenhum arquivo novo resta na pasta (PA-01-11).
- [ ] In-game: o cabeçalho de uma raid offline e o de um cliente do FIKA têm o mapa, ou a linha `m` o traz logo na primeira janela depois do carregamento; todo pico tem `map` (PA-02-02). O nome do arquivo tem o mapa ou `unk`.
- [ ] In-game: desligar e religar o medidor no F12 dentro do mesmo segundo não desliga o medidor (nome com sufixo `_2`, PA-02-05).
- [ ] FIKA: conferir `client.mods.required` e `client.mods.optional` em `SPT/user/mods/fika-server/assets/configs/fika.jsonc` do servidor onde o medidor vai rodar: vazios, nada a fazer; com lista, pôr `com.trl.botmeter` em `optional` (PA-02-03). O servidor de teste está com as duas listas vazias.
- [ ] In-game: raid 1, sair, raid 2 com o modo leve ligado na primeira: o segundo arquivo registra `light0:1` e os ganchos removidos em `patch_missing` com o sufixo `(light)` (PA-01-07).
- [ ] In-game: provocar um travamento (alt-tab não conta); conferir um evento `k:"s"` com sistema dominante e detalhe `d`.
- [ ] In-game: raid 1, sair, raid 2: dois arquivos; `retained` e `mem1_mb` crescem de uma raid para a outra (ou não), registrados nos dois.
- [ ] FIKA: host (e headless, se possível), cliente e invasão de raid: `mode`, `join` e `raid` corretos; no cliente `bots.on:0`.
- [ ] FIKA: queda de rede simulada seguida de reconexão na mesma raid: o mesmo arquivo continua (linha `k:"r"` com `after_end:1`); saída normal seguida de raid de outro `ServerGuid` abre um arquivo novo que aponta para o anterior (`continues`).
- [ ] FIKA cliente: `fika_remote` aparece nas janelas e `bots.remote` conta os jogadores remotos; no host, `fika_remote` fica perto de zero.
- [ ] FIKA headless: as janelas saem com `n > 0` (o teste de foco não se aplica) e o cabeçalho traz `focus_gate:0`.
- [ ] Fechar o jogo à força no meio de uma raid: o arquivo fica legível até a última linha completa.
- [ ] Desligar no F12 no meio da raid: o arquivo fecha com `reason:"disabled"`.
- [ ] Segunda instância no mesmo computador: sem colisão de nomes e sem apagar o arquivo da outra.
- [ ] Buscar o nome do perfil e o ID no arquivo: 0 ocorrências.
- [x] Spec funcional atualizada com os refinamentos (fase `c`, teto de 2 MB, nível de qualidade no lugar do preset, orçamento do carregamento, reconexão, critério de custo, jogadores remotos): feito em 2026-10-30. Falta só o `mod-backlog.md`, ao fim do `/code-mod`.

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid: start hook + stop hooks idempotentes (`GameWorld.OnDestroy` + `BaseLocalGame.Stop`) — AP-01 | ✅ | Início por polling no primeiro frame do mundo de raid (5.10); fim em `GameWorld.OnDestroy` (5.16), `OnApplicationQuit` (5.10) e "mundo some" (5.10); `Session.End` é idempotente (`_ended`, 5.9). `BaseLocalGame.Stop` **não** é patcheado de propósito: virtual, o `CoopGame` o sobrescreve (`CoopGame.cs:729`) e o `OnDestroy` cobre todos os caminhos (§1). |
| 2 | Filtro MainPlayer/Fika em todo patch que reage a ação de player — AP-02 | N/A | Nenhum patch reage a ação de player (tiro, recarga, postura, movimento): todos só medem tempo e contam, sem filtrar nem alterar nada. Os dois métodos do `ObservedPlayer` (`fika_remote`) também só cronometram; rodam para todo jogador remoto, e é isso que se quer medir. A distinção host/cliente/headless é registrada como dado (`mode`). No cliente `bots.on` é 0 e o custo dos remotos vem de `fika_remote` e de `bots.remote` (PA-01-03). |
| 3 | Alvos ofuscados/virtuais resolvidos por assinatura; TODOS os overrides auditados — AP-03 | ✅ | Os dois alvos virtuais são `GameWorld.OnDestroy` (os overrides `ClientGameWorld` e `ClientNetworkGameWorld` chamam a base; `ClientLocalGameWorld`, `FikaClientGameWorld` e `FikaHostGameWorld` não sobrescrevem, §2) e `GameWorld.OnGameStarted` (0 overrides). Os demais 12 alvos são não virtuais, com uma única declaração (contagem por `grep` no dump), exceto `GoToPosition` (2), `CalculatePathFull` (2), resolvidos por `GetDeclaredMethods`. Os dois campos ofuscados são achados pelo **tipo do campo** (5.8). Os dois métodos do `ObservedPlayer` são overrides de uma classe `sealed` e o patch está no corpo do próprio override: quem chama por despacho virtual cai nele. |
| 4 | Mudança de estado via API canônica do EFT; side-effects mapeados — AP-04 | N/A | O medidor não muda nenhum estado do jogo: só lê. Prefixos devolvem `void`; nenhum patch toca `__result`. |
| 5 | Estado entre raids: raid1→exit→raid2 e alt-F4/morte/MIA cobertos | ✅ | `Session` é por raid e nova a cada raid; `Probe.ResetAll` e `Epoch++` no início; `FrameRing`, `Window` e as linhas `own` são da sessão (o mapa dos donos das camadas recomeça a cada sessão, `Sys.ResetOwners`; o modo leve vale para o processo e é registrado no cabeçalho, `light0` e `patch_missing` com o sufixo `(light)`). Morte do jogador não encerra (`CoopGame.cs:717`); `OnApplicationQuit` fecha no alt-F4; processo morto à força deixa linhas completas gravadas (flush por bloco). Checklist §8. |
| 6 | Semântica/defaults/faixas de cada ConfigEntry sem ambiguidade (incl. estado neutro) — AP-05 | ✅ | Seção 3: unidade, faixa, padrão e comportamento ao desligar e acima do limite. |
| 7 | Re-invocação de método patcheado tem reentry-guard/`ReversePatch` — AP-07 | N/A | Nenhum gancho chama um método patcheado. Um sistema aninhado nele mesmo (por exemplo `GoToPosition` chamando `CalculatePathFull`, ambos em `path`) é tratado pela pilha de tempo próprio, sem recursão (teste "mesmo sistema aninhado nele mesmo"). |
| 8 | Flags/caches de intercept validados contra o contexto atual após troca — AP-08 | ✅ | O `Tok` leva a `Epoch` da sessão; um `Exit` de sessão anterior é ignorado (teste). O cache `Type -> slot` do BigBrain é refeito a cada sessão (`Sys.ResetOwners`) e só mapeia tipo a assembly (não depende de contexto). |
| 9 | Todo patch-point reconfirmado no `.cs` do dump; "não existe" conferido no `types-index.json` — AP-09 | ✅ | Todas as linhas da §2 foram abertas no dump (e no fork do FIKA, BigBrain e SAIN do repositório) nesta sessão. Nenhum "não existe" foi concluído de grep vazio. A confirmação em tempo de execução está no checklist §8. |
| 10 | Skill EFT usada como lever confirmada não-inerte — AP-10 | N/A | O medidor não usa skill do EFT. |
| 11 | Pacote FIKA próprio: envelope, `TryGet*`, `Valid`, main thread, registro por instância, `UnregisterPacket`, airbag — AP-11 | N/A | O medidor não declara nem envia nenhum pacote; não usa rede. |

## Histórico

| Data | Evento |
|---|---|
| 2026-10-29 | Spec técnica criada via `/create-technical-spec` |
| 2026-10-30 | Review `/review-technical-spec` 01 criada: 3 🔴 · 8 🟡 · 1 🟢 ([03-spec-tech-review-01](001-medidor-desempenho-ia-bots-03-spec-tech-review-01.md)) |
| 2026-10-30 | Review 01 aplicada (12 pontos aceitos, `fika_remote` incluído): stubs recompilados (0 erros, 0 avisos) e 72 verificações passando; novos `SessionPacer` e `Continuation`; sistema `fika_remote`; checklist §8 ampliado |
| 2026-10-30 | Review `/review-technical-spec` 02 criada: 0 🔴 · 4 🟡 · 1 🟢 ([03-spec-tech-review-02](001-medidor-desempenho-ia-bots-03-spec-tech-review-02.md)) |
| 2026-10-30 | Review 02 aplicada (5 pontos aceitos; PA-02-03 vira só nota no README e no §7, porque o servidor de teste não tem lista de mods): `LineWriters`, `BotCounts`, linha `m` e `map` no pico, `Continuation` com o mapa da linha `m`, nome de arquivo sem colisão, descarte só de sessão curta, `Tests.csproj` com os caminhos do repositório; stubs recompilados (0 erros, 0 avisos) e 102 verificações passando |
| 2026-10-30 | Code review 01 do código aplicada (5 pontos, versão 0.1.1); exemplos de linhas regenerados |
