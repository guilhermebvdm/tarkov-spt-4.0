---
title: SAIN — S12 — Medicina, extração, memória e ambiente
mod: SAIN 4.4.3 (original)
date: 2026-11-01
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-01)
executor: Claude
---

# SAIN — S12 — Medicina, extração, memória e ambiente

> Fonte: `mods/SAIN/original` (caminhos relativos a essa pasta). Lista: [`S12-lista-arquivos.txt`](S12-lista-arquivos.txt). Inventário: [`S12-inventario-membros.md`](S12-inventario-membros.md) (21 arquivos, 2487 linhas, 21 tipos, sem patches próprios).
> Contexto vanilla: EFT núcleo [N12](../EFT-NUCLEO/N12-subsistemas-paz-itens-grupo.md) (medicina e extração vanilla). Liga com S03 (ações de cirurgia e extração), S09 (decisão de cura), S10 (recuo e reação a tiro), S04 e S05 (clima e hora na visão e na audição).

## 1. Resumo em linguagem simples

- **Medicina.** A decisão de curar é do S09. A aplicação usa a medicina **do jogo**: primeiros socorros, estimulante e kit cirúrgico. Os remédios disponíveis são procurados no inventário a cada 30 s.
- **Cirurgia: o que acontece de fato é diferente do que o S03 descreveu.**
  - O "área livre para cirurgia" (`AreaClearForSurgery`) **nunca é escrito**. A conta existe (`CheckAreaClearForSurgery`), mas o resultado não é guardado.
  - Por isso, a ação de cirurgia **nunca usa o kit**, e as duas "curas completas de graça" que o S03 apontou **não acontecem**.
  - A decisão de cirurgia acende por 0,1 s a cada ~2 s (a continuação falha logo em seguida, S09 §5.1). Toda vez que a ação termina, braços, pernas e estômago **destruídos** voltam com 1 de vida e a vida máxima cheia, **sem usar o kit e sem olhar inimigos**.
  - É a única cura grátis real. O fork mantém. Registrada errata no S03.
- **Reação a tiro.** Cada tiro recebido alimenta a cobertura (S07), a ficha do inimigo (S06) e o desvio da mira (este só com a opção do S10 ligada). ⚠️ O ferimento nos braços **não aumenta o recuo**: o recuo (S10) lê dois campos que nunca são escritos. "Atordoado" também nunca acontece.
- **Peso.** ⚠️ Com a opção de inércia (ligada por padrão), o SAIN troca o cálculo de peso do inventário do bot. Mas a função **esvazia a lista de equipamentos** depois do primeiro cálculo. Na primeira mudança de inventário, o bot passa a pesar **zero**. Somado ao patch do S08 (limites de peso de 9000 kg), o peso do bot do SAIN quase não pesa.
- **Mochila.** Largar e pegar a mochila está **desligado** (o código está comentado).
- **Memória.** Saúde (a cada 0,5 s), "dentro de prédio" (a cada 0,2 s) e quem atirou no bot. Quando quem atirou morre, o "sob fogo" do jogo acaba na hora (correto).
- **Extração.** Escolhe para PMC e Scav uma saída aleatória com caminho completo, a mais de 10 m. O líder escolhe pelo grupo; carros esperam todos que pagaram. Descarta saídas de trem, de cooperação e as que dependem de interruptor. É a base do interop com o QuestingBots (S01).
  - Os pontos de saída sobre a malha são procurados aos poucos (a cada 10 s, uma por frame), esperando o **Waypoints** pôr os obstáculos nas portas trancadas.
- **Clima e hora.**
  - Neblina, chuva e nuvens reduzem a distância de visão e tornam o "ganho de visão" mais lento (S04).
  - A chuva abafa o som (S05).
  - A hora divide o dia em dia, amanhecer, anoitecer e noite, e reduz a visão à noite (mais na neve).
- **Fork:** acorda o bot ao levar tiro (parte do LOD já aprovado no S02, ✅) e limpa a lista de saídas ao destruir o componente (➖).

## 2. Medicina — `SAINBotMedicalClass`, `BotSurgery` e `EInjurySeverity`

### 2.1 Remédios e tiros — `SAINBotMedicalClass`

`SAIN/Classes/Bot/Medical/SAINBotMedicalClass.cs:13-245`. Tick "fora de espera". O construtor `SAINBotMedicalClass` cria `Surgery`, `HitReaction` e `HitByEnemy`.
- `Init` (`:195-204`): assina o tiro recebido (`GetHit`) e o fim dos primeiros socorros do jogo (que dispara `FindHealingItems`). `ManualUpdate` repassa a cirurgia, a reação e a ficha do atirador; `Dispose` solta as assinaturas.
- `FindHealingItems` (`:36-46`):
  - a cada 30 s (`_fullRefreshFreq`, `_nextFullRefreshTime`), lê os remédios dos bolsos, colete, mochila e contêiner (`allSlots`, `_availableHealingItems`);
  - `UpdateAvailableMeds` (`:133-175`) guarda um por efeito (sangramento forte, leve, dor) em `Meds`. As três marcas de "já achei" nunca ficam verdadeiras, então o laço sempre vai até o fim (custo pequeno).
- `TryUseMedItem` (`:48-75`), `SelectItemToUse` e `FindPainKiller` usariam o remédio certo pelo efeito, mas **nada chama** (a chamada está comentada no S09 §5.1).
- `TryCancelHeal` (`:181-190`, `_nextCancelTime`, `_cancelFreq`): **vazio** (os cancelamentos do jogo estão comentados).
- `OnHealthEffectStarted` (`:111-128`): falaria "braço quebrado" ou "perna quebrada", mas nada o assina. Essa fala vem pelo patch de fala (S11 §6).
- `GetHit` (`:232-238`): marca `TimeLastShot` (`TimeSinceShot`) e repassa à ficha do atirador (§3.3), à reação (§3) e à cobertura (S07 §4).

### 2.2 Cirurgia — `BotSurgery`

`SAIN/Classes/Bot/Medical/BotSurgery.cs:7-121`. O construtor `BotSurgery` desliga o tick.
- `CheckCanStartUsingKit` (`:41-44`): sem sangramento e com o kit do jogo querendo trabalhar. É o que a decisão do S09 usa para **começar** a cirurgia.
- `CheckAreaClearForSurgery` (`:36-39`) → `CheckEnemies` (`:46-82`, a cada 0,1 s, `_nextCheckEnemiesTime`, `_allClear`): nenhum inimigo visível, visto há menos de 60 s (`minTimeSinceSeen`), com notícia há menos de 60 s (`minTimeSinceLastKnown`) ou a menos de 80 m de caminho (`minPathDist`). **Devolve** o resultado.
- ⚠️ **Defeito:** `AreaClearForSurgery` (`:34`) só tem leitura. Nenhuma linha do mod o escreve. A continuação da decisão (S09) e a ação (`DoSurgeryAction`, S03) leem esse campo, que é sempre falso.
- **Efeito real:**
  1. a decisão começa a cirurgia (só pelo kit, **sem olhar inimigos**);
  2. 0,1 s depois a continuação vê "área ocupada" e solta;
  3. a ação da camada entra pelo lado "sem área livre" (levanta e faz o movimento de luta próxima não agressivo);
  4. ao sair, `Stop` restaura as partes destruídas (`RestoreBodyPart(part, 1f)`).
  
  O jogo base, com `healthPenalty` = 1, deixa a vida máxima cheia (`EFT.HealthSystem/ActiveHealthController.cs:3891-3907`). A cada ~2 s isso se repete enquanto houver kit.
- `checkEnemies` e `checkThisEnemy` (`:84-117`): uma versão antiga, sem uso. `StartSurgery` é vazio. `SurgeryStarted` e `SurgeryStartTime` (`_surgeryStarted`) só a ação do S03 escreve.
- **Para o ICM:** a cirurgia grátis do SAIN conserta membros destruídos sem kit e sem tempo, o que fura o realismo da medicina do ICM. A ideia "curar um aliado" (perguntas para depois §1) **não existe** no SAIN.

`EInjurySeverity` (`SAIN/Classes/Bot/Medical/EInjurySeverity.cs:3-9`): nenhum, ferido, muito ferido, destruído.

## 3. Reação a tiro — `SAINBotHitReaction`, `BodyPartHitEffectClass`, `BodyPartStatus`, `AimHitEffectClass` e `BotHitByEnemyClass`

### 3.1 Partes do corpo — `SAINBotHitReaction`, `BodyPartHitEffectClass` e `BodyPartStatus`

- `SAINBotHitReaction` (`SAIN/Classes/Bot/Medical/SAINBotHitReaction.cs:10-105`):
  - o construtor `SAINBotHitReaction` cria `BodyHitEffect` e `AimHitEffect` e uma ficha por parte (`addPart`, `BodyParts`);
  - `GetHit` repassa aos dois; `ManualUpdate` e `Dispose`;
  - `HitReaction`, `HealthController`, `ArmsInjured` (vem de `BodyHitEffect`);
  - ⚠️ **`LeftArmInjury` e `RightArmInjury` (`:48-49`) desta classe nunca são escritos.** O recuo do S10 (`Recoil.ArmInjuryModifier`) lê justamente esses dois, então sempre vê "nenhum ferimento". Braço ferido **não aumenta o recuo**, embora o código queira 1,15 a 1,65×;
  - atordoamento (`IsStunned`, `_isStunned`, `StunTime`, `TimeStunHappened`, `StunDamageThreshold`, `BaseStunTime`): ninguém liga; `IsStunnedFromDamage` devolve sempre falso.
- `BodyPartHitEffectClass` (`SAIN/Classes/Bot/Medical/BodyPartHitEffectClass.cs:7-77`):
  - `GetHit` (`:31-53`) marca a região (`GetHitInHead`, `GetHitInCenter`, `GetHitInLegs`, `GetHitInArms` → `HitReaction`);
  - `checkArmInjuries` (`:24-29`, a cada 1 s pelo `ManualUpdate`, `_updateHealthTime`) atualiza **os seus** `LeftArmInjury` e `RightArmInjury`, os certos.
  - O construtor `BodyPartHitEffectClass` só liga ao bot.
- `BodyPartStatus` (`SAIN/Classes/Bot/Medical/BodyPartStatus.cs:5-56`, construtor `BodyPartStatus`, `_bodyPart`, `_hitReaction`): `InjurySeverity` pela vida da parte (`:21-40`: acima de 75% nenhum, 40% ferido, 1% muito ferido, senão destruído), `PartHealth`, `PartHealthNormalized` e `PartDestoyed`.

### 3.2 Desvio da mira — `AimHitEffectClass`

`SAIN/Classes/Bot/Medical/AimHitEffectClass.cs:9-142`. O construtor `AimHitEffectClass` só liga ao bot. Só vale com a opção `HIT_REACTION_TOGGLE` (desligada de fábrica, S10 §6).
- `GetHit` (`:103-126`): força pelo dano (`calcDamageMod`, metade se já está desviando) → direção pelo ponto de impacto (`getHitReactionDir`) ou um giro aleatório; dura o tempo vanilla × força (`_finishDelay`, `_timeFinished`, `_affectActive`, `_affectVector`).
- `ApplyEffect` (`:65-76`) soma o desvio à mira, decaindo (`decayAffect`, `_affectAmount`).

### 3.3 Quem atirou — `BotHitByEnemyClass`

`SAIN/Classes/Bot/Medical/BotHitByEnemyClass.cs:6-51`. O construtor `BotHitByEnemyClass` desliga o tick. `Init` e `Dispose` assinam a remoção de inimigo (`clearEnemy`).
- `GetHit` (`:22-36`): se o atirador é um inimigo ativo, guarda em `EnemyWhoLastShotMe` (olhar para o terceiro atirador, S08 §8.1) e avisa a ficha dele (S06).

## 4. Memória — `SAINMemoryClass`, `HealthTracker`, `LocationTracker`, `SAINExtract`, `EExtractStatus` e `EExtractReason`

- `SAINMemoryClass` (`SAIN/Classes/Bot/Memory/SAINMemoryClass.cs:8-87`). Tick "fora de espera". O construtor `SAINMemoryClass` cria `Health`, `Location` e `Extract`.
  - `SetUnderFire` (`:46-57`): marca o "sob fogo" do jogo e guarda `LastUnderFireSource`, `LastUnderFireEnemy` e `UnderFireFromPosition` (o olhar do S08 usa).
  - `resetUnderFire` (`:77-84`, a cada 0,5 s pelo `checkResetUnderFire`, `_nextCheckDeadTime`, e quando o inimigo sai, `clearEnemy`): se quem atirou morreu, grava `Float_4 = Time.time`. No jogo, `Float_4` é o **fim** do período (`IsUnderFire => Float_4 > Time.time`, `BotMemoryClass.cs:428`), então o "sob fogo" acaba na hora. Correto.
  - `Init`, `ManualUpdate`, `Dispose`.
- `HealthTracker` (`SAIN/Classes/Bot/Memory/HealthTracker.cs:8-56`): a cada 0,5 s (`_nextHealthUpdateTime`) copia `HealthStatus` do jogo, avisa `HealthStatusChanged` (fala, grupo) e lê `OnPainKillers`. Atalhos `Healthy`, `Injured`, `BadlyInjured` e `Dying`. O construtor `HealthTracker` só liga ao bot.
- `LocationTracker` (`SAIN/Classes/Bot/Memory/LocationTracker.cs:7-35`): `IsIndoors` a cada 0,2 s (`_checkIndoorsTime`) pelo ambiente do jogo (`EnvironmentId != 0`); `BotZone` e `BotZoneCollider`. O construtor `LocationTracker` só liga ao bot. Usado na paralisia e na granada (S09, S10).
- `SAINExtract` (`SAIN/Classes/Bot/Memory/SAINExtract.cs:6-12`): `ExfilPosition`, `ExfilPoint`, `ExtractReason` (`EExtractReason`, `SAIN/Classes/Bot/Memory/EExtractReason.cs:3-10`: ferido, tempo, saque, externo) e `ExtractStatus` (`EExtractStatus`, `SAIN/Classes/Bot/Memory/EExtractStatus.cs:3-10`).

## 5. Equipamento — `BotWeightManagement` e `BotBackpackDropClass`

- `BotWeightManagement` (`SAIN/Classes/Bot/BotWeightManagement.cs:10-62`). O construtor `BotWeightManagement` desliga o tick.
  - `Init` (`:18-27`): com `BOT_INERTIA_TOGGLE` (ligado de fábrica), troca a função de peso total do inventário do jogo (por `Traverse`, campo `TotalWeight`) e liga o "sobrecarregado".
  - `GetSlots` junta os slots de `_botEquipmentSlots` em `_slots`.
  - ⚠️ **Defeito em `GetBotTotalWeight` (`:38-44`):** soma o peso de `_slots` e em seguida **esvazia `_slots`** (`:41`). O valor do jogo é "adiado": recalcula quando o inventário muda (`GClass849` = Deferred, `GClass849-1.cs:12-37`). A partir da primeira mudança, a soma é de uma lista vazia, e **o bot pesa zero**.
  - Com o `EncumberedPatch` do S08 (limites de 9000 kg), o peso quase não afeta o bot do SAIN.
- `BotBackpackDropClass` (`SAIN/Classes/Bot/BotBackpackDropClass.cs:10-111`). O construtor `BotBackpackDropClass` só liga ao bot.
  - `DropBackpack` devolve sempre falso e o `ManualUpdate` só limpa a posição. `ExecuteDrop` e `ExecuteBackpackDrop` (`_dropCoroutine`, larga a mochila do jogo) não são chamados. `RetreiveBackpack` devolve falso.
  - Estado: `BackpackStatus`, `DroppedBackpack`, `BackpackDropPosition` e `BackpackDropped`. **Desligado.**

## 6. Extração — `BotExtractManager`, `ExtractFinderComponent` e `ExtractPositionFinder`

### 6.1 Escolher a saída — `BotExtractManager`

`SAIN/Classes/BotManager/BotExtractManager.cs:14-404`, no gerente (S02).
- `Update` → `CheckTimeRemaining` (`:388-403`, a cada 5 s, `CheckRaidProgressTimer`): `TotalRaidTime`, `TimeRemaining` e `PercentageRemaining` pela SPT. A extração por tempo (S03, S09 §8.1 `PercentageBeforeExtract`) compara com isso.
- `TryFindExfilForBot` (`:119-191`), chamado pela camada de extração (S03) e pelo interop (`TrySetExfilForBot`, QuestingBots, S01):
  - tenta de novo no máximo a cada 10 s por bot (`exfilSearchRetryDelay`, `botExfilSearchRetryTime`, `ResetExfilSearchTime`);
  - só PMC e Scav (`IsBotAllowedToExfil`);
  - em grupo, o líder escolhe e espalha a posição a 2 m para cada membro (`TryAssignSquadExfil`, `:337-382`); sozinho, `TryAssignExfilForBot`.
- `SelectExfilForBot` (`:213-285`): cada saída válida, que os bots podem usar, a mais de `MinDistanceToExtract` (10 m) e com **caminho completo** (`NavMesh.CalculatePath` síncrono, um por saída) → uma ao acaso.
- `CanBotsUseExtract` (`:287-335`): fora do mapa, cooperação com Scav, trem (sem obstáculo na malha), interruptor ainda não ligado (elevador do Labs) ou carro a menos de 1 s de partir → não.
- Carro (`GetExfilTime`, `:74-102`; `HasExfilBeenActivated`, `GetTimeRemainingForExfil`, `exfilActivationTimes`): todos que pagam partem na mesma hora (+0,2 s, para o jogo não ver a fila vazia).
- Registro: `LogExtractionOfBot`, `ExtractedBots` e `BotExtractionInfos`.
- `botExfilSearchRetryTime` guarda o `BotComponent` como chave e nunca remove; dura só a raid (o gerente é por raid).

### 6.2 Os pontos de saída — `ExtractFinderComponent` e `ExtractPositionFinder`

- `ExtractFinderComponent` (`SAIN/Components/ExtractFinderComponent.cs:13-234`), no mundo:
  - `ManualUpdate` (`:27-50`): espera o controle de saídas do jogo (`GetExfilControl`, `:123-160`, `hasExfilControl`). O comentário diz que **espera o Waypoints pôr os obstáculos nas portas trancadas**;
  - depois, a cada 10 s (`CheckExtractDelay`, `NextCheckExtractTime`), a corrotina `FindAllExfils` (`:162-185`, `IsFindingExtracts`) testa as saídas que ainda não têm ponto (`UpdateValidExfils`, `GetExtractPositionSearchJob`, `extractPositionFinders`) → `ValidExfils` e `ValidScavExfils` (de `AllExfils` e `AllScavExfils`);
  - `CountValidExfilsForBot` e `GetValidExfilsForBot` respondem pelo tipo do bot;
  - `OnDisable` para as corrotinas; `OnGUI` e `DrawGizmoSpheres` são depuração.
- `ExtractPositionFinder` (`SAIN/Classes/ExtractPositionFinder.cs:13-403`, construtor `ExtractPositionFinder`, `ex`):
  - `SearchForExfilPosition` (`:65-155`):
    - `FindExtractPositionsOnNavMesh` (`:179-231`) monta uma grade de até 25 pontos dentro do colisor da saída (lido por reflexão, `colliderField`), com raio pelo menor lado (`GetColliderTestPointSearchRadius`) e densidade decrescente (`GetColliderTestPoints`, `initialColliderTestPointDensityFactor`, `minColliderTestPointDensityFactor`, `maxColliderTestPoints`, `defaultExtractNavMeshSearchRadius`, `maxExtractNavMeshSearchRadius`);
    - acha a malha perto de cada um (`GetColliderTestPointsOnNavMesh`, `finalExtractNavMeshSearchRadiusAddition`) e os ordena do centro para as pontas (`sortedNavMeshPoints`, `CreateNavMeshTestPointStack`, `navMeshTestPoints`);
    - testa o caminho completo de até 2 pontos de nascimento distantes 75 m entre si, penalizando andar diferente (`FindPathEndPoints`, `pathEndpoints`, `PathEndpoints`, `maxPathEndpoints`, `minDistanceBetweenPathEndpoints`, `pathEndpointHeightDeprioritizationFactor`), **um por frame** → `ValidPathFound`, `ExtractPosition`.
  - Usa LINQ e listas novas, mas uma vez por saída. Usa `NavMeshHelpers` (S08 §10).

## 7. Clima e hora — `SAINWeatherClass` e `TimeClass`

- `SAINWeatherClass` (`SAIN/Classes/BotManager/SAINWeatherClass.cs:7-136`), no gerente. O construtor `SAINWeatherClass` grava `Instance` (estático, sobrevive à raid até a próxima, sem custo real).
  - `Update` (`:27-49`): a cada 5 s (`WEATHER_VISION_UPDATE_FREQ`, `_weatherCheckTime`), `CalcWeatherVisibility` (`:51-69`) = neblina (`FogModifier`) × chuva por faixas (`RainModifier`) × nuvens (`CloudsModifier`) → `VisionDistanceModifier`, e `GainSightModifier` = 2 − ele (S04).
  - A cada 1 s (`WEATHER_RAINSOUND_UPDATE_FREQ`, `_rainCheckTime`), o abafamento do som pela chuva, fora e dentro (`RainSoundModifierOutdoor`, `RainSoundModifierIndoor`, S05).
- `TimeClass` (`SAIN/Classes/BotManager/TimeClass.cs:9-121`), no gerente. O construtor `TimeClass` só liga.
  - `Update` (`:24-60`): a cada 5 s (`TIME_CALC_FREQ`, `_visUpdateTime`) lê a hora do jogo (`DateTime`), calcula a hora decimal (`calcTime`, `:63-66`, com `Minute / 59f`, que deveria ser 60) e a fase (`getTimeEnum`, `:102-118`) → `TimeOfDay`;
  - `getModifier` (`:68-100`): dia 1; noite o mínimo do preset (outro com neve); amanhecer e anoitecer interpolam → `TimeVisionDistanceModifier`, `VisibilityRatio` e `TimeGainSightModifier`. Avisa `OnTimeUpdated`.

## 8. Diferenças do fork multithread

| Arquivo | Mudança no fork | Origem | Veredito |
|---|---|---|---|
| `SAINBotMedicalClass.cs` | `GetHit` acorda o bot e o grupo na hora (fork, linha 238) | parte do LOD do fork (S02) | ✅ necessário com o LOD: bot longe que leva tiro não pode continuar "dormindo" |
| `ExtractFinderComponent.cs` | `OnDestroy` limpa as listas de saídas | `AUD-04-03`, `AUD-22-02` | ➖ o componente morre com o mundo |

O fork **não** corrige:
- a cirurgia (`AreaClearForSurgery` nunca escrito, restauração grátis);
- o ferimento no braço que não chega ao recuo;
- o peso zerado;
- o cancelamento de cura vazio.

## 9. Respostas às perguntas do S12

1. **Como o bot se cura e onde o SAIN muda o vanilla.**
   - A decisão é do SAIN (S09 §5); a aplicação, do jogo.
   - A cirurgia não usa o kit e restaura membros destruídos de graça (§2.2).
   - Não há cura de aliado.
2. **Extração.** Saída aleatória com caminho completo, coordenada pelo líder, com regras para carro, trem, cooperação e interruptor (§6). Esta é a parte que o QuestingBots usa.
3. **Ambiente.** Clima e hora mudam visão e audição (§7). O peso quase não pesa (§5).

## 10. Conclusões para o Cortex

| # | Conclusão | Ação |
|---|---|---|
| S12-C1 | Cirurgia grátis e sem kit. | **Não copiar** (S3-C4). A cura passa pelo ICM, com item, tempo e animação. |
| S12-C2 | Cura de aliado inexistente. | Papel de "médico" no grupo, usando o ICM (perguntas §1 e §5). |
| S12-C3 | Ferimento no braço e peso não afetam o bot. | Consequências físicas reais (recuo, inércia, velocidade) para o bot como para o jogador. |
| S12-C4 | Extração com caminho completo, carro coordenado e exclusões. | **Copiar** a lógica (e manter a API que o QuestingBots usa). |
| S12-C5 | Clima e hora em visão e audição. | **Copiar** como fatores do sentido, centralizados. |

## Checklist de cobertura (S12)

| Arquivo | Tipos | Seção |
|---|---|---|
| `SAIN/Classes/Bot/Medical/SAINBotMedicalClass.cs`, `BotSurgery.cs`, `EInjurySeverity.cs` | `SAINBotMedicalClass`, `BotSurgery`, `EInjurySeverity` | §2 |
| `SAIN/Classes/Bot/Medical/SAINBotHitReaction.cs`, `BodyPartHitEffectClass.cs`, `BodyPartStatus.cs`, `AimHitEffectClass.cs`, `BotHitByEnemyClass.cs` | `SAINBotHitReaction`, `BodyPartHitEffectClass`, `BodyPartStatus`, `AimHitEffectClass`, `BotHitByEnemyClass` | §3 |
| `SAIN/Classes/Bot/Memory/*` | `SAINMemoryClass`, `HealthTracker`, `LocationTracker`, `SAINExtract`, `EExtractStatus`, `EExtractReason` | §4 |
| `SAIN/Classes/Bot/BotWeightManagement.cs`, `BotBackpackDropClass.cs` | `BotWeightManagement`, `BotBackpackDropClass` | §5 |
| `SAIN/Classes/BotManager/BotExtractManager.cs`, `SAIN/Components/ExtractFinderComponent.cs`, `SAIN/Classes/ExtractPositionFinder.cs` | `BotExtractManager`, `ExtractFinderComponent`, `ExtractPositionFinder` | §6 |
| `SAIN/Classes/BotManager/SAINWeatherClass.cs`, `TimeClass.cs` | `SAINWeatherClass`, `TimeClass` | §7 |
