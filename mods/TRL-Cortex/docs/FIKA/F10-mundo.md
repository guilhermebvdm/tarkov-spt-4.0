---
title: FIKA — F10 — Mundo: saídas, itens, corpos, BTR, farol, minas, armadilhas e patches do mundo
mod: Fika.Core 2.3.9 (fork em uso: modded-V4-teste-sync 2.10.6)
date: 2026-11-08
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-09)
executor: Claude (formato profundo)
---

# FIKA — F10 — Mundo: saídas, itens, corpos, BTR, farol, minas, armadilhas e patches do mundo

> Fonte: `mods/FIKA/original/Fika-Plugin/Fika.Core`. Lista: [`F10-lista-arquivos.txt`](F10-lista-arquivos.txt). Inventário: [`F10-inventario-membros.md`](F10-inventario-membros.md) (44 arquivos, 2230 linhas).
> Fork: `modded-V4-teste-sync` 2.10.6 — os 44 arquivos são iguais ao original (§10).
> O Cortex não copia código: aqui estudamos a lógica.
> Para entender quem decide o dano, este bloco também lê as pontes de dano (F05a §5) e o código de explosão do jogo.

## 1. Resumo em linguagem simples

- **Explosão tem duas partes, e cada uma é decidida num lugar.** ⚠️ Corrige o F6-C7.
  - **Estilhaços** são tiros. Valem as regras da bala: estilhaço de bot é decidido no host, e estilhaço de convidado, no computador dele.
  - **Onda de choque, atordoamento e cegueira** são decididos no computador de quem é atingido.
- **Mina atinge bot, mas o campo minado tem dois problemas no FIKA:**
  - quando um bot ou o host pisa, o jogo tenta atordoar a cópia de um convidado próximo, que não tem esse controle. O código dá erro e o resto da explosão para;
  - quando um convidado pisa, bots e o host perto dele não sofrem dano, e o próprio convidado pode levar o dano duas vezes.
  Nada disso foi testado em jogo.
- **Mina direcional, arame, foguete e artilharia rodam no host.** O convidado vê a explosão.
- **Farol do Lightkeeper:** a zona só existe no host. **Atirar num Rogue dentro da zona não marca o atirador como agressor**, como faz o jogo original. Só fica marcado quem acerta o jogador do host.
- **Itens jogados:** quem joga manda a posição a cada passo da física até o item parar. Vale para host e convidado.
- **Dificuldade dos bots:** o FIKA troca a carga de configurações do jogo pela que baixou do servidor ao abrir. Se esse download falhar, a carga quebra.
- **Bots não extraem pelo FIKA.** O gerente de saídas do FIKA só cuida do jogador local.

## 2. Respostas às perguntas do bloco

1. **Mina, arame e campo minado atingem bot? Quem calcula?** ← perguntas §16. §3 e §4.
2. **Como o FIKA sincroniza corpos e itens jogados?** Corpo: F09 §4 (inventário na morte, queda não sincronizada). Itens jogados: §6.
3. **O que muda no farol do Lightkeeper?** §7.

## 3. Quem decide o dano de explosão

O jogo divide a explosão em duas partes (`Explosion`, `GClass2085.cs:299`; `GClass2085` = ExplosionSharedMethods):

- **Estilhaços:** cada estilhaço é um tiro (`Shoot`, `GClass2085.cs:384`), com o atirador marcado como quem lançou. O dano chega pela parte do corpo (`ApplyHit`, `BodyPartCollider.cs:324`), que chama a ponte (`ApplyShot`, `BodyPartCollider.cs:328`).
- **Onda de choque:** aplicada por parte do corpo como dano de ambiente (`ApplyEnvironmentalDamage`, `GClass2085.cs:242`), que chama o `ApplyDamageInfo` da ponte (`ApplyDamageInfo`, `BodyPartCollider.cs:337`).

**As pontes decidem** (F05a §5):

| Ponte | Estilhaço (`ApplyShot`) | Onda de choque (`ApplyDamageInfo`) |
|---|---|---|
| Bot, no host | Aceita sempre explosão, mina e atirador de elite (`DamageType`, `BotPlayerBridge.cs:43`); fora isso, só de IA ou do jogador do host (`IsAI`, `BotPlayerBridge.cs:48`). | Aceita sempre (`ApplyDamageInfo`, `BotPlayerBridge.cs:36`). |
| Cópia de convidado, no host | Só de IA ou do jogador do host (`IsAI`, `ObservedHostBridge.cs:62`), e manda o dano ao convidado. | Mina e artilharia vão ao convidado; o resto só fica anotado (`ApplyDamageInfo`, `ObservedHostBridge.cs:36`). |
| Cópia, no convidado | Só do jogador local (`IsYourPlayer`, `ObservedClientBridge.cs:51`), e manda o dano ao host. | Mina, artilharia e ambiente são ignorados; do jogador local só fica anotado. |
| Jogador local | Atirador de elite, mina ou IA (`ApplyShot`, `FikaPlayer.cs:784`; `IsAI`, `FikaPlayer.cs:791`). | Aceita, com o filtro de fogo amigo (`ApplyDamageInfo`, `FikaPlayer.cs:767`). |

**Resultado para granada:**

| Quem lança | Em quem | Estilhaço | Onda de choque |
|---|---|---|---|
| Bot | Convidado | Host, pela cópia | Computador do convidado |
| Bot | Bot ou host | Host | Host |
| Convidado | Bot | Computador do convidado, como a bala (F5-C3) | Host |
| Convidado | Ele mesmo | Não se fere por estilhaço próprio no computador dele; no host, a cópia não aceita | Computador dele |

⚠️ A última linha sugere que o convidado não leva estilhaço da própria granada. Pelo código é assim, mas não testei em jogo.

Atordoamento e cegueira são aplicados pelo jogo só no personagem com controle de vida ativo, ou seja, no computador de quem é atingido.

## 4. Minas, arame, foguete e artilharia

### 4.1 Campo minado

O jogo põe na lista do campo **todo** personagem que entra na área, inclusive as cópias (`OnTriggerEnter`, `BorderZone.cs:143`). A cada segundo, quem chegou à área mortal dispara a explosão (`FireCoroutine`, `BorderZone.cs:122`). A explosão percorre a lista e fere cada um (`method_3`, `Minefield.cs:118`).

**O FIKA muda só o caso em que quem pisou é uma cópia** (`ObservedPlayer`, `Minefield_method_2_Patch.cs:31`):

- no convidado, não faz nada;
- no host, calcula o dano de cada um e manda a todos por pacote (`SendNetReusable`, `Minefield_method_2_Patch.cs:88`), sem atordoamento.

**Problema 1 — erro de nulo no atordoamento.** Quando quem pisa não é cópia (bot ou host, no host; o próprio convidado, no computador dele), roda o código do jogo. Ele atordoa cada um da lista pelo controle de vida ativo (`DoContusion`, `Minefield.cs:128`). Cópia não tem esse controle: o controle de vida dela é de outra família (`NetworkHealthControllerAbstractClass`, `ObservedHealthController.cs:13`), e o do jogo devolve nulo nesse caso (`ActiveHealthController`, `Player.cs:25291`). Com uma cópia a até 20 m, o código dá erro de nulo, e a explosão para ali: quem vem depois na lista fica sem dano, e a segunda explosão não acontece.

**Problema 2 — mina pisada por convidado.**

- O pacote do host só é aplicado em bot ou no próprio jogador de quem recebe (F08 §5). O host não recebe o próprio pacote, então **bots e o host perto do convidado não sofrem dano** por essa via.
- No computador do convidado, a cópia do bot recebe o golpe pela ponte, que ignora mina. Também nada.
- O próprio convidado leva o dano do código do jogo no computador dele **e** o pacote do host. ⚠️ Pode levar duas vezes.

**Problema 3 — mina pisada por bot ou host.** O golpe chega à cópia do convidado no host sem atirador, e a ponte dela só aceita tiro de IA ou do jogador do host (`IsAI`, `ObservedHostBridge.cs:62`). **O convidado perto não sofre dano** (isso, se o erro do problema 1 não parar antes).

Tudo provado no código, nada testado em jogo. Os campos minados ficam nas bordas de mapas como Customs, Woods e Lighthouse.

### 4.2 Mina direcional, arame, foguete e artilharia

- **Mina direcional:** só dispara no host (`IsClient`, `MineDirectional_OnTriggerEnter_Patch.cs:17`). O convidado explode a mesma mina ao receber o aviso (F09 §3).
- **Arame:** ao explodir no host, o FIKA manda o estado "explodiu" no lote do mundo (`Exploded`, `TripwireSynchronizableObject_method_11_Patch.cs:30`) e registra a granada do arame (`RegisterGrenade`, `TripwireSynchronizableObject_method_6_Patch.cs:20`). O dano segue a regra da granada (§3).
- **Foguete:** a explosão em cone e o dano só rodam no host (`IsServer`, `RocketProjectile_method_6_Patch.cs:22`; `IsServer`, `RocketLauncherConeBlastClass_Initialize_Patch.cs:21`).
- **Artilharia:** o FIKA monta o controle de bombardeio do host (`Prefix`, `ServerShellingControllerClass_method_0_Patch.cs:22`). Cada projétil se inscreve no relógio do host (`UpdateByUnity`, `ArtilleryServerProjectileClass_Constructor_Patch.cs:24`) e nunca sai dele. O dano em convidado vai pela ponte (artilharia vai ao convidado, §3).

## 5. Dificuldade dos bots e lista de humanos

- **Dificuldade.** O `BotCacher_Patch` troca a carga de configurações de bot do jogo. Usa as dificuldades que o FIKA baixou do servidor ao abrir (F1-C5), ou a carga do jogo se elas faltarem (`BotDifficulties`, `BotCacher_Patch.cs:20`). Mas o laço seguinte usa as dificuldades baixadas sem conferir (`GetComponent`, `BotCacher_Patch.cs:41`): **se o download falhou, dá erro de nulo**, e nenhuma configuração de bot carrega.
- **Lista de humanos.** O jogo filtra "humanos" de uma lista em vários pontos do sistema de nascimento (`ExceptAI`, `SpawnSystemClass.cs:889`). O FIKA troca o resultado por **todos** os humanos da partida, qualquer que seja a lista recebida (`HumanPlayers`, `GClass3585_ExceptAI_Patch.cs:23`; `GClass3585` = PlayersCollectionExtension). O teste de "longe dos humanos" no nascimento passa a olhar todos os humanos.
- **Cenas de servidor.** O convidado não carrega as cenas de servidor do mapa (`IsClient`, `GClass2287_method_0_Patch.cs:18`; `GClass2287` = LoadScenesFromPresetOperation).
- **Sistemas de rede do jogo.** Três transpiladores esvaziam a injeção de sistemas de rede do jogo no laço da Unity (`Ret`, `CustomPlayerLoopSystemsInjector_InjectDataProviderSyncUpdate_Transpiler.cs:23`).

## 6. Itens jogados

O `ItemPositionSyncer` acompanha o item com física de quem o jogou, host ou convidado. A cada passo da física, manda posição, giro e velocidades (`FixedUpdate`, `ItemPositionSyncer.cs:78`). Quando a física para ou o item é pego, manda a posição final e se apaga (`NotifyDone`, `ItemPositionSyncer.cs:100`). O destino aplica no lote do mundo (F09 §6).

Arma que cai da mão de um bot morto vai com o corpo (F09 §4). Item que o bot joga em vida segue este caminho.

## 7. Farol do Lightkeeper

- **A zona só existe no host.** No convidado, o FIKA destrói o objeto da zona (`Destroy`, `LighthouseTraderZone_Patches.cs:135`) e desliga a lógica da zona de proteção (`IsClient`, `BufferZoneControllerClass_method_1_Patch.cs:25`). O host manda as mudanças de acesso e de presença (`BufferInnerZone_ChangePlayerAccessStatus_Patch`, `BufferZoneControllerClass_SetPlayerInZoneStatus_Patch`).
- **Morte do Zryachiy** fecha a zona interna para todos (`SetInnerZoneAvailabilityStatus`, `Zyriachy_Patches.cs:31`).
- **Agressor na zona — diferente do jogo.**
  - No jogo, ao entrar na zona, o bot permitido (Rogue, Zryachiy e seguidores) e o jogador com transmissor válido ganham um aviso de "fui ferido por" (`OnApplyDamageByPlayer`, `LighthouseTraderZone.cs:171`). Quem fere um deles vira agressor e perde a passagem.
  - No FIKA, esse aviso só é ligado se o personagem for o jogador do host (`MyPlayer`, `LighthouseTraderZone_Patches.cs:39`). Para bot, nunca é.
  - **Resultado:** atirar num Rogue dentro da zona não marca ninguém como agressor. Só quem fere o jogador do host é marcado. O próprio FIKA deixa um "a fazer" sobre isso no código.
- **Saída da zona — erro de sinal.** Ao sair, o jogo tira o aviso (`OnApplyDamageByPlayer`, `LighthouseTraderZone.cs:206`). O FIKA, em vez de tirar, põe de novo (`OnApplyDamageByPlayer`, `LighthouseTraderZone_Patches.cs:109`). Cada saída do host acumula mais um aviso.

## 8. Outros

- **Saídas:** o gerente de saídas do FIKA só cuida do jogador local (`IsYourPlayer`, `FikaExfilManager.cs:62`). Bot não extrai por aqui.
- **BTR:** o host roda o BTR, e o convidado só mostra (F09). Um transpilador troca, por posição fixa, o teste de "é cliente" no atirador do BTR (`il`, `BTRTurretView_AttachBot_Postfix.cs:27`), e quebra calado se o jogo mudar.
- **Avião de carga:** a lógica de avião e de caixa nasce marcada como servidor no host e como cliente no convidado.

## 9. O que o Cortex precisa saber

- **Granada de bot em convidado:** estilhaço decidido no host, contra a cópia atrasada (F7-C3), e onda de choque no convidado.
- **Campo minado é perigoso de verdade só para quem pisa, e o resultado muda conforme quem pisa.** O Cortex evita campo minado (perguntas §16) e não usa mina como arma contra convidado.
- **Rogue no Lighthouse com FIKA não marca agressor por dano.** Hostilidade de Rogue contra convidado depende só da lógica normal de inimigo.
- **Dificuldade dos bots vem do servidor**, carregada uma vez. O Cortex não deve depender de mudar essas configurações depois da carga sem saber quem as lê (bloco do SPT server).
- **No nascimento, o teste de distância usa todos os humanos.**

## 10. Fork em uso — `modded-V4-teste-sync` 2.10.6

Os 44 arquivos são iguais ao original. Os defeitos deste bloco também estão no fork. A proteção de nascimento do fork (`SpawnProtectionController`, F2-C9) não faz parte deste bloco: ela zera o fator de dano do próprio jogador até ele andar e mais 5 s. O FIKA original não tem essa proteção. ⚠️ O fator de dano zero não serve de sinal para o Cortex: é o mesmo efeito de um trapaceiro com modo deus, e o bot não pode parar de atirar por isso (perguntas §26).

## 11. Defeitos

Nada foi alterado. Vão ao item 034 do FIKA (§12 de lá).

| # | Defeito | Onde | Efeito |
|---|---|---|---|
| 11a | Atordoamento do campo minado chama o controle de vida ativo da cópia, que é nulo. | `DoContusion` em `Minefield.cs:128` | Original e fork. Mina pisada por bot, pelo host ou pelo próprio convidado, com outra cópia a até 20 m: erro, e a explosão para no meio da lista. Sem teste em jogo. |
| 11b | Mina pisada por convidado: bots e host perto não sofrem dano; o convidado pode levar duas vezes. | `SendNetReusable` em `Minefield_method_2_Patch.cs:88` | Original e fork. Sem teste em jogo. |
| 11c | Mina pisada por bot ou host não fere convidado perto: o golpe chega sem atirador e a ponte da cópia só aceita IA ou o host. | `IsAI` em `ObservedHostBridge.cs:62` | Original e fork. Sem teste em jogo. |
| 11d | Carga de dificuldade usa as dificuldades baixadas sem conferir nulo. | `GetComponent` em `BotCacher_Patch.cs:41` | Original e fork. Se o download falhou, nenhuma configuração de bot carrega. |
| 11e | Agressor na zona do Lightkeeper só é marcado por dano ao jogador do host. | `MyPlayer` em `LighthouseTraderZone_Patches.cs:39` | Original e fork. Ferir Rogue na zona não marca agressor. O FIKA tem um "a fazer" no código. |
| 11f | Ao sair da zona do Lightkeeper, o FIKA põe o aviso de dano de novo em vez de tirar. | `OnApplyDamageByPlayer` em `LighthouseTraderZone_Patches.cs:109` | Original e fork. Avisos acumulam no jogador do host a cada saída. |
| 11g | Cada projétil de artilharia fica inscrito no relógio do host até o fim da raid. | `UpdateByUnity` em `ArtilleryServerProjectileClass_Constructor_Patch.cs:24` | Original e fork. Custo pequeno e crescente com o bombardeio. Sem medida. |

## 12. Conclusões para o Cortex

| # | Conclusão | Ação |
|---|---|---|
| F10-C1 | Estilhaço segue a regra da bala; onda de choque, atordoamento e cegueira são do computador de quem é atingido. | **Errata do F6-C7.** Granada de bot em convidado: estilhaço contra a cópia atrasada no host. |
| F10-C2 | Campo minado: dano errado ou ausente conforme quem pisa, e erro de nulo com cópia por perto. | **Regra do Cortex:** evitar campo minado (perguntas §16) e não contar com mina contra convidado. Defeitos no item 034. |
| F10-C3 | Mina direcional, arame, foguete e artilharia rodam no host. | Completa o F2-C8 e o F9-C5. |
| F10-C4 | No Lighthouse com FIKA, ferir Rogue na zona não marca agressor. | Informação para o comportamento de Rogue do Cortex. Defeito no item 034. |
| F10-C5 | Dificuldade dos bots é a baixada do servidor, carregada uma vez, e a carga quebra se o download falhar. | Fecha o F1-C5 no cliente. Levar ao bloco do SPT server. |
| F10-C6 | O teste de distância de nascimento usa todos os humanos. | Informação para o DynamicSpawn e o nascimento (D01). |
| F10-C7 | Itens jogados com física são sincronizados por quem joga, até parar. | Responde à pergunta 2 junto com o F9-C4. |
| F10-C8 | O gerente de saídas do FIKA não extrai bot. | A extração de bot é do Cortex, sem ajuda do FIKA. |
| F10-C9 | A proteção de nascimento só existe no fork e zera o fator de dano do jogador; um trapaceiro com modo deus produz o mesmo efeito. | Fecha o F2-C9. **Decisão do usuário (2026-11-08):** o Cortex não usa o fator de dano para deixar de atirar e não protege caído nem desmaiado; proteção só por pedido de outro mod pela API (perguntas §26). |

## Apêndice — demais membros

Lista só para cobertura. O comportamento está descrito nas seções acima.

### `class`

`BTRViewSynchronizer` · `CorpsePositionSyncer` · `ExtractionPlayerHandler` · `FikaHalloweenEventManager` · `FikaTimeManager` · `LocalFikaTriggersModule` · `ViewFilter` · `OfflineAirdropServerLogicClass_UpdateOfflineClientLogic_Patch` · `OfflineAirplaneServerLogicClass_UpdateOfflineClientLogic_Patch` · `SyncObjectProcessorClass_GetSyncObjectStrategyByType_Patch` · `ServerShellingControllerClass_method_28_Patch` · `BTRControllerClass_Init_Patch` · `BTRSide_Patches` · `BTRSide_AddPassenger_Patch` · `BTRSide_RemovePassenger_Patch` · `BTRSide_method_9_Patch` · `BTRVehicle_method_38_Patch` · `BTRView_GoIn_Patch` · `BTRView_GoOut_Patch` · `BTRView_Start_Patch` · `Player_UpdateBtrTraderServiceData_Patch` · `GrenadeClass_Init_Patch` · `BufferInnerZone_ChangeZoneInteractionAvailability_Patch` · `LighthouseTraderZone_AddPlayer_Patch` · `LighthouseTraderZone_RemovePlayer_Patch` · `LighthouseTraderZone_Awake_Patch` · `ZyriachyBossLogicClass_Activate_Patch` · `LocaleClass_ReloadBackendLocale_Patch` · `RocketProjectile_Launch_Patch` · `CustomPlayerLoopSystemsInjector_InjectPostUNetUpdateSystem_Transpiler` · `CustomPlayerLoopSystemsInjector_MoveUNetUpdateSystemOnPreUpdate_Transpiler` · `TransitInteractionControllerAbstractClass_method_11_Patch`

### `OfflineAirdropServerLogicClass_UpdateOfflineClientLogic_Patch`

`.GetMethod(nameof(OfflineAirdropServerLogicClass.UpdateOfflineClientLogic))` · `GetTargetMethod`

### `OfflineAirplaneServerLogicClass_UpdateOfflineClientLogic_Patch`

`.GetMethod(nameof(OfflineAirplaneServerLogicClass.UpdateOfflineClientLogic))` · `GetTargetMethod`

### `SyncObjectProcessorClass_GetSyncObjectStrategyByType_Patch`

`typeof(SyncObjectProcessorClass).GetMethod(nameof(SyncObjectProcessorClass.GetSyncObjectStrategyByType), BindingFlags.Static \| BindingFlags.Public)` · `GetTargetMethod`

### `ArtilleryServerProjectileClass_Constructor_Patch`

`typeof(ArtilleryServerProjectileClass).GetConstructors().Single()` · `GetTargetMethod`

### `ServerShellingControllerClass_method_0_Patch`

`.GetMethod(nameof(ServerShellingControllerClass.method_0))` · `GetTargetMethod` · `SetupServerArtilleryController`

### `ServerShellingControllerClass_method_28_Patch`

`typeof(ServerShellingControllerClass).GetMethod(nameof(ServerShellingControllerClass.method_28))` · `GetTargetMethod`

### `BTRControllerClass_Init_Patch`

`.GetMethod(nameof(BTRControllerClass.method_0))` · `GetTargetMethod`

### `BTRSide_method_9_Patch`

`typeof(BTRSide).GetMethod(nameof(BTRSide.method_9))` · `GetTargetMethod`

### `BTRTurretView_AttachBot_Postfix`

`.GetMethod(nameof(BTRTurretView.AttachBot))` · `GetTargetMethod`

### `BTRVehicle_method_38_Patch`

`typeof(BTRVehicle).GetMethod(nameof(BTRVehicle.method_38))` · `GetTargetMethod`

### `BTRView_GoIn_Patch`

`typeof(BTRView).GetMethod(nameof(BTRView.GoIn))` · `GetTargetMethod` · `ObservedGoIn`

### `BTRView_GoOut_Patch`

`typeof(BTRView).GetMethod(nameof(BTRView.GoOut))` · `GetTargetMethod` · `ObservedGoOut`

### `BTRView_Start_Patch`

`.GetMethod(nameof(BTRView.Start))` · `GetTargetMethod`

### `Player_UpdateBtrTraderServiceData_Patch`

`typeof(LocalPlayer).GetMethod(nameof(LocalPlayer.UpdateBtrTraderServiceData))` · `GetTargetMethod`

### `BotCacher_Patch`

`.GetMethod(nameof(LocalBotSettingsProviderClass.LoadInternal),` · `GetTargetMethod` · `PatchPrefix`

### `GClass2287_method_0_Patch`

`.GetMethod(nameof(GClass2287.method_0))` · `GetTargetMethod`

### `GClass3585_ExceptAI_Patch`

`.GetMethod(nameof(GClass3585.ExceptAI))` · `GetTargetMethod`

### `GrenadeClass_Init_Patch`

`.GetMethod(nameof(GrenadeFactoryClass.Create))` · `GetTargetMethod`

### `BufferInnerZone_ChangePlayerAccessStatus_Patch`

`.GetMethod(nameof(BufferInnerZone.ChangePlayerAccessStatus))` · `GetTargetMethod`

### `BufferInnerZone_ChangeZoneInteractionAvailability_Patch`

`.GetMethod(nameof(BufferInnerZone.ChangeZoneInteractionAvailability))` · `GetTargetMethod`

### `BufferZoneControllerClass_SetPlayerInZoneStatus_Patch`

`.GetMethod(nameof(BufferZoneControllerClass.SetPlayerInZoneStatus))` · `GetTargetMethod`

### `BufferZoneControllerClass_method_1_Patch`

`.GetMethod(nameof(BufferZoneControllerClass.method_1))` · `GetTargetMethod`

### `LighthouseTraderZone_AddPlayer_Patch`

`typeof(LighthouseTraderZone).GetMethod(nameof(LighthouseTraderZone.AddPlayer))` · `GetTargetMethod`

### `LighthouseTraderZone_RemovePlayer_Patch`

`typeof(LighthouseTraderZone).GetMethod(nameof(LighthouseTraderZone.RemovePlayer))` · `GetTargetMethod`

### `LighthouseTraderZone_Awake_Patch`

`typeof(LighthouseTraderZone).GetMethod(nameof(LighthouseTraderZone.Awake))` · `GetTargetMethod`

### `ZyriachyBossLogicClass_Activate_Patch`

`.GetMethod(nameof(ZyriachyBossLogicClass.Activate))` · `GetTargetMethod` · `OnZryachiyDead`

### `LocaleClass_ReloadBackendLocale_Patch`

`.GetMethod(nameof(LocaleClass.ReloadBackendLocale))` · `_hasBeenSet` · `GetTargetMethod`

### `MineDirectional_OnTriggerEnter_Patch`

`typeof(MineDirectional).GetMethod(nameof(MineDirectional.OnTriggerEnter))` · `GetTargetMethod`

### `Minefield_method_2_Patch`

`typeof(Minefield).GetMethod(nameof(Minefield.method_2))` · `GetTargetMethod` · `DoReplicatedMineDamage`

### `RocketLauncherConeBlastClass_Initialize_Patch`

`.GetMethod(nameof(RocketLauncherConeBlastClass.Initialize))` · `GetTargetMethod`

### `RocketProjectile_Launch_Patch`

`.GetMethod(nameof(RocketProjectile.Launch))` · `GetTargetMethod`

### `RocketProjectile_method_6_Patch`

`.GetMethod(nameof(RocketProjectile.method_6))` · `GetTargetMethod`

### `CustomPlayerLoopSystemsInjector_InjectDataProviderSyncUpdate_Transpiler`

`typeof(CustomPlayerLoopSystemsInjector).GetMethod(nameof(CustomPlayerLoopSystemsInjector.InjectDataProviderSyncUpdate))` · `GetTargetMethod`

### `CustomPlayerLoopSystemsInjector_InjectPostUNetUpdateSystem_Transpiler`

`typeof(CustomPlayerLoopSystemsInjector).GetMethod(nameof(CustomPlayerLoopSystemsInjector.InjectPostUNetUpdateSystem))` · `GetTargetMethod`

### `CustomPlayerLoopSystemsInjector_MoveUNetUpdateSystemOnPreUpdate_Transpiler`

`typeof(CustomPlayerLoopSystemsInjector).GetMethod(nameof(CustomPlayerLoopSystemsInjector.MoveUNetUpdateSystemOnPreUpdate))` · `GetTargetMethod`

### `TransitInteractionControllerAbstractClass_method_11_Patch`

`.GetMethod(nameof(TransitInteractionControllerAbstractClass.method_11))` · `GetTargetMethod`

### `TripwireSynchronizableObject_method_11_Patch`

`typeof(TripwireSynchronizableObject).GetMethod(nameof(TripwireSynchronizableObject.method_11))` · `GetTargetMethod`

### `TripwireSynchronizableObject_method_6_Patch`

`.GetMethod(nameof(TripwireSynchronizableObject.method_6))` · `GetTargetMethod`

### `BTRViewSynchronizer`

`_server` · `CreateInstance` · `Tick`

### `CorpsePositionSyncer`

`_corpse` · `_data` · `_world` · `_counter` · `Create` · `Start`

### `FikaExfilManager`

`_game` · `_playerHandlers` · `_countdownPoints` · `_exfiltrationPoints` · `_secretExfiltrationPoints` · `Awake` · `Run` · `SecretExfiltrationPoint_OnPointFoundEvent` · `Stop` · `UpdateExfilPointFromServer` · `ExfiltrationPoint_OnCancelExtraction` · `ExfiltrationPoint_OnStartExtraction` · `ExfiltrationPoint_OnStatusChanged`

### `ExtractionPlayerHandler`

`ExfilPoint` · `StartTime`

### `FikaHalloweenEventManager`

`_logger` · `_summonStartedAction` · `_syncStateEvent` · `_syncExitsEvent` · `_server` · `Awake` · `Start` · `OnDestroy` · `OnHalloweenSummonStarted` · `OnHalloweenSyncStateEvent` · `OnHalloweenSyncExitsEvent`

### `FikaTimeManager`

`CoopGame` · `GameTimer` · `Create`

### `ItemPositionSyncer`

`_server` · `_client` · `_isServer` · `_lootItem` · `_data` · `Create` · `Start` · `ItemOwner_RemoveItemEvent`

### `ViewFilter`

`AllowedParts` · `FilterCustomization`

### `BTRSide_Patches`

`Passengers`

### `BTRSide_AddPassenger_Patch`

`GetTargetMethod`

### `BTRSide_RemovePassenger_Patch`

`GetTargetMethod`

## Apêndice — complemento

Lista só para cobertura. O comportamento está descrito nas seções acima.

### `CorpsePositionSyncer`

`FixedUpdate`

### `FikaTimeManager`

`Update`

### `ItemPositionSyncer`

`FixedUpdate` · `NotifyDone`

### `OfflineAirdropServerLogicClass_UpdateOfflineClientLogic_Patch`

`Postfix`

### `OfflineAirplaneServerLogicClass_UpdateOfflineClientLogic_Patch`

`Postfix`

### `SyncObjectProcessorClass_GetSyncObjectStrategyByType_Patch`

`Prefix`

### `ArtilleryServerProjectileClass_Constructor_Patch`

`Prefix`

### `ServerShellingControllerClass_method_0_Patch`

`Prefix`

### `ServerShellingControllerClass_method_28_Patch`

`Prefix`

### `BTRControllerClass_Init_Patch`

`Prefix`

### `BTRSide_AddPassenger_Patch`

`Prefix`

### `BTRSide_RemovePassenger_Patch`

`Prefix`

### `BTRSide_method_9_Patch`

`Prefix`

### `BTRTurretView_AttachBot_Postfix`

`Transpile`

### `BTRVehicle_method_38_Patch`

`Postfix`

### `BTRView_GoIn_Patch`

`Prefix`

### `BTRView_GoOut_Patch`

`Prefix`

### `BTRView_Start_Patch`

`Postfix`

### `Player_UpdateBtrTraderServiceData_Patch`

`Prefix`

### `GClass2287_method_0_Patch`

`Prefix`

### `GClass3585_ExceptAI_Patch`

`Prefix`

### `GrenadeClass_Init_Patch`

`Postfix`

### `BufferInnerZone_ChangePlayerAccessStatus_Patch`

`Postfix`

### `BufferInnerZone_ChangeZoneInteractionAvailability_Patch`

`Postfix`

### `BufferZoneControllerClass_SetPlayerInZoneStatus_Patch`

`Postfix`

### `BufferZoneControllerClass_method_1_Patch`

`Prefix`

### `LighthouseTraderZone_AddPlayer_Patch`

`Prefix`

### `LighthouseTraderZone_RemovePlayer_Patch`

`Prefix`

### `LighthouseTraderZone_Awake_Patch`

`Prefix`

### `ZyriachyBossLogicClass_Activate_Patch`

`Postfix`

### `LocaleClass_ReloadBackendLocale_Patch`

`Postfix`

### `MineDirectional_OnTriggerEnter_Patch`

`Prefix`

### `Minefield_method_2_Patch`

`Prefix`

### `RocketLauncherConeBlastClass_Initialize_Patch`

`Prefix`

### `RocketProjectile_Launch_Patch`

`Prefix`

### `RocketProjectile_method_6_Patch`

`Prefix`

### `TransitInteractionControllerAbstractClass_method_11_Patch`

`Prefix`

### `TripwireSynchronizableObject_method_11_Patch`

`Prefix`

### `TripwireSynchronizableObject_method_6_Patch`

`Prefix`
