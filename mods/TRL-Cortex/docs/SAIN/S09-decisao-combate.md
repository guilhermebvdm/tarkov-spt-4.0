---
title: SAIN — S09 — Decisão de combate
mod: SAIN 4.4.3 (original)
date: 2026-11-01
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-01)
executor: Claude
---

# SAIN — S09 — Decisão de combate

> Fonte: `mods/SAIN/original` (caminhos relativos a essa pasta). Lista: [`S09-lista-arquivos.txt`](S09-lista-arquivos.txt). Inventário: [`S09-inventario-membros.md`](S09-inventario-membros.md) (13 arquivos, 3204 linhas, 13 tipos, sem patches).
> Liga com: S03 (as camadas só executam a decisão), S06 (escolha do inimigo), S07 (cobertura), S11 (busca e grupo), S14 (valores do preset).

## 1. Resumo em linguagem simples

- **Quem decide.** Cada bot decide 10 vezes por segundo, numa **fila fixa**. A primeira regra que responde "sim" ganha:
  1. sem inimigo → nada;
  2. precisa recarregar ou se curar → cobertura (com a autoação);
  3. Tagilla com a marreta perto → corpo a corpo;
  4. só zumbis → lutar com zumbis;
  5. inimigo muito perto → luta próxima;
  6. faca na mão → corpo a corpo;
  7. já correndo para a cobertura → continua;
  8. decisão de **grupo** (empurrar o inimigo suprimido, busca em grupo, suprimir para o colega recuar, ajudar o colega);
  9. decisão **individual**, que é outra fila (§4).
- **A decisão individual nunca escolhe "avançar".** A ordem é:
  1. sem bala ou recarregando → recuar;
  2. vendo o inimigo ao alcance → ficar e atirar;
  3. inimigo muito longe → tiro a distância por uns 2 s a cada ~6 s;
  4. sem supressão pesada → avançar correndo **só** se o inimigo está vulnerável e a até 10 a 20 m, granada ou busca;
  5. paralisar;
  6. trocar de cobertura;
  7. **senão, cobertura.**
  
  Existe uma regra pronta de "avançar até o inimigo" (`shallMoveToEngage`), mas **nada a chama**. **Esta é a resposta principal para a passividade:** o SAIN não tem caminho de decisão que aproxime o bot de um inimigo que ele não vê e que não está vulnerável. Ele fica na cobertura até a **busca** começar (o tempo de busca vem da personalidade, S11/S14).
- **Decisões que existem mas nunca acontecem:**
  - individuais: avançar até o inimigo, fugir, rastejar até o inimigo e desviar de granada;
  - de grupo: cercar, recuar, recuar em lances, reagrupar, espalhar e segurar posição.
  
  Os defeitos de "avançar" do S03 (40 m) e do S07 (cobertura atrás) estão, portanto, **adormecidos**. Ganharam errata.
- **"Ficar e atirar" sem limite.** Se o inimigo **não está olhando** para o bot, ele fica de pé atirando pelo tempo que for. Com o inimigo olhando, fica só o "tempo de segurar posição" da personalidade.
- **Defeito sério: o alvo do jogo é apagado depois de 2 minutos de raid.** O SAIN compara a **hora** de criação do "lugar para checar" do jogo com 120, como se fosse a idade. Depois do segundo 120 da raid, todo lugar para checar (som ouvido, pedido de ajuda, corpo) é apagado em até 0,5 s. O jogo base perde a investigação de lugares para os bots do SAIN. O fork mantém.
- **Recarregar e curar:**
  - só recarrega com o pente abaixo de 80%, e nunca com **qualquer** inimigo conhecido visto há menos de 2 s;
  - cura com regras de tempo por distância do inimigo (quanto mais perto e mais recente, mais espera);
  - "cancelar a recarga longa" não cancela nada (a chamada está comentada).
- **Fork:**
  - acrescenta "ameaça pessoal nunca vista → cobertura por até 20 s" (🔧 com ⚠️: bloqueia busca e avanço nesse tempo);
  - estende "suprimir para o colega" também ao colega que vai para a cobertura (🔧);
  - a luta próxima não reordena mais a lista de inimigos (✅).

## 2. O coordenador — `SAINDecisionClass`

`SAIN/Classes/Bot/Decision/SAINDecisionClass.cs:5-131`. Tick "bot ativo". O construtor `SAINDecisionClass` cria `DecisionManager`, `SelfActionDecisions`, `EnemyDecisions`, `SquadDecisions` e `DogFightDecision`. `Init`, `ManualUpdate`, `Dispose` e `ResetDecisions` repassam a eles.
- Atalhos para o resto do SAIN: `HasDecision`, `CurrentCombatDecision`, `PreviousCombatDecision`, `CurrentSquadDecision`, `PreviousSquadDecision`, `CurrentSelfDecision`, `PreviousSelfDecision`, `ChangeDecisionTime` e `TimeSinceChangeDecision`.
- `RunningToCover` (`:52-68`): recuar e fugir contam sempre. A cobertura conta só correndo e sem cobertura em uso.
- `IsSearching` (`:70-78`): busca individual, de grupo ou em grupo.

## 3. A fila principal — `BotDecisionManager`

`SAIN/Classes/Bot/Decision/BotDecisionManager.cs:12-316`. `ManualUpdate` (`:44-51`) roda `getDecision` a cada 0,1 s (`DECISION_FREQUENCY`, `_nextGetDecisionTime`). `Init` e `Dispose` assinam e soltam a ativação do bot (`resetDecisions`).
- `getDecision` (`:105-179`), em ordem:
  1. `ChooseEnemy` (S06). Sem inimigo → tudo "nenhuma";
  2. `SelfActionDecisions.GetDecision` (§5) → **cobertura** + a autoação;
  3. Tagilla (`shallTagillaHammerAttack`, `:59-103`): saudável ou ferido, caminho completo, e a menos de 35 m (caminho < 30 m) com o inimigo vulnerável, ou a menos de 20 m (caminho < 15 m). Continua até 40 m (caminho < 35 m) se não está morrendo;
  4. inimigo zumbi e **nenhum** inimigo atirador conhecido → lutar com zumbis (com as decisões de autoação e de grupo);
  5. luta próxima ativa (`DogFightDecision`, §7) → luta próxima;
  6. faca na mão → corpo a corpo;
  7. `ContinueMoveToCover` (`:275-313`): correndo para a cobertura, há menos de 0,5 s ou com o ponto ainda bom → continua;
  8. `SquadDecisions.GetDecision` (§6) → decisão de grupo, **com decisão individual "nenhuma"**;
  9. `EnemyDecisions.GetDecision` (§4);
  10. senão, nada.
- `SetDecisions` (`:181-214`) e `checkForNewDecision` (`:216-253`, `_lastDecisionEnemy`): troca as atuais e anteriores (`CurrentCombatDecision`, `PreviousCombatDecision`, `CurrentSquadDecision`, `PreviousSquadDecision`, `CurrentSelfDecision`, `PreviousSelfDecision`), marca `ChangeDecisionTime`, liga `HasDecisionToggle`, **pausa a patrulha vanilla** e dispara `OnDecisionMade`. Na depuração, as escolhas forçadas do editor (S15) substituem a decisão.
- `ResetDecisions` (`:257-265`) e `resetDecisions` zeram ao desativar o bot.
- **Custo:** 10 Hz por bot ativo, só lógica sobre estado já calculado (S06). O caro mora nos sentidos e no caminho, não aqui.

## 4. A decisão individual — `EnemyDecisionClass`

`SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:12-603`. O construtor `EnemyDecisionClass` desliga o tick próprio. `DecisionReasons` e `DebugSearchReasons` só se preenchem na depuração.

### 4.1 A fila — `GetDecision`

`GetDecision` (`:34-180`):
1. **sem bala ou recarregando** (a recarga do jogo) → **recuar**;
2. `shallStandAndShoot` (§4.2) → ficar e atirar (sorteia de novo o tempo de segurar ao entrar, `CalcHoldGroundDelay`);
3. `shallShootDistantEnemy` (`:442-469`, `_nextShootDistTargetTime`, `_endShootDistTargetTime`): visível, atirável, além de `MaxPointFireDistance`, e saudável ou ferido → atira de longe por ~2 s, de novo só ~6 s depois;
4. se pode ser agressivo (`CanBeAggressive`, `:182-201`, sem supressão pesada ou extrema):
   - `shallRushEnemy` (`:257-312`): não morrendo, caminho completo, pente acima de 50% (`RushEnemyLowAmmoRatio`), a até 10 m, ou 20 m podendo correr (`checkInRangeForRush`, `RushEnemyMaxPathDistance`, `RushEnemyMaxPathDistanceSprint`; dobra contra cirurgia). Avança se a personalidade "carrega" ao ouvir da paz, ou, se a personalidade pode (`CanRushEnemyReloadHeal`), se o inimigo está recarregando, se curando, morrendo, ou muito ferido e deitado;
   - `shallThrowGrenade` → granada (S10);
   - `shallSearch` (`:471-485`, `DebugShallSearch`) → busca, contando as buscas iniciadas (S11);
5. `shallFreezeAndWait` (`:203-250`): personalidade que "paralisa" ao ouvir da paz, **dentro de prédio**, sem ver o inimigo há 240 s (`FREEZE_MIN_TIMESINCESEEN`), notícia dele há menos de 80 s (`FREEZE_MAX_TIMESINCEHEARD`), a até 70 m (`FREEZE_MAX_DISTANCE`). Paralisa por 10 a 120 s ÷ agressividade (`FrozenDuration`, `TimeToUnfreeze`);
6. `shallShiftCover` (`:329-384`, `ContinueShiftCover`, `ShiftCoverComplete`, `TimeForNewShift`, `ShiftResetTimer`): personalidade que pode, sem supressão, numa cobertura, com o inimigo sumido há algum tempo → trocar de cobertura. Os tempos vêm do preset global de cobertura (S14);
7. **senão, cobertura.**

### 4.2 Ficar e atirar — `shallStandAndShoot`

`shallStandAndShoot` (`SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs:487-562`):
- exige: visível, atirável, com bala, a até 1,25 × o alcance da arma (`EffectiveWeaponDistance`, §8.2);
- só zumbis → sempre;
- tempo de segurar posição (`HoldGroundDelay`, §8.1; na busca, no mínimo 0,5 s com sorteio). Zero → não fica;
- ⚠️ **se o inimigo não está olhando para o bot** (`EnemyLookingAtMe`, cone de ~41° do S06) → **fica, sem limite de tempo** (`:537-541`);
- com o inimigo olhando: fica até 2/3 do tempo; depois, só se algum membro tem proteção (`CheckLimbsForCover`, S07 §4); passou do tempo → sai.

### 4.3 O que não está na fila

- ⚠️ **`shallMoveToEngage` (`:408-440`) não é chamado.** Ela escolheria avançar quando o inimigo foi visto há mais de 8 s, está além do alcance da arma, o bot não está suprimido e ele não está olhando. **A decisão `MoveToEngage` nunca acontece.**
- Também nunca são produzidas, em parte alguma do mod: `RunAway`, `CreepOnEnemy` e `AvoidGrenade` (só pela escolha forçada da depuração).
- **Consequência para a passividade:** contra um inimigo que o bot não vê, fora do alcance de avanço (10 a 20 m) e que não está vulnerável, as únicas saídas ativas são a granada e a **busca**. O resto é cobertura, paralisia ou troca de cobertura. A busca depende do tempo antes da busca (`TimeBeforeSearch`, §8.1) e do decisor de busca (S11). Uma personalidade com tempo de busca alto ou agressividade baixa fica **muito** tempo parada.

## 5. Recarregar e se curar — `SelfActionDecisionClass` e `SAINSelfActionClass`

### 5.1 A decisão — `SelfActionDecisionClass`

`SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs:13-736`. O construtor `SelfActionDecisionClass` desliga o tick.
- `GetDecision` (`:26-55`, `_lastReloadTime`): continua a autoação em curso (`CheckContinueSelfAction`, `:274-301`); atirando → nada; senão recarga (`CheckDoReload`); senão cura (`StartBotHeal`).
- **Recarga** (`CheckDoReload`, `:59-163`; `TryReload`, `:165-184`):
  - no máximo uma por segundo; não durante outra recarga ou interação, remédio ou pane (fora a falha de tiro);
  - com faca, troca de arma em vez de recarregar;
  - a regra de quantidade (`CheckReloadRatiosCanReload`, `:186-234`, com `RELOAD_AMMORATIO_MAX` 80% e `RELOAD_AMMORATIO_MIN_PEACE` 70%, este sem uso real porque sempre há inimigo aqui):
    - pente vazio → sempre;
    - na busca, abaixo de 20% sim e acima de 50% não;
    - senão, **todo** inimigo conhecido precisa liberar (`CheckReloadByAmmoRemaining`, `:562-695`).
  - Por inimigo:
    - visto há menos de 2 s → não;
    - acima de 66% (`RELOAD_AMMORATIO_UPPER`), só com ele longe e sumido há mais de 3 s (`RELOAD_AMMORATIO_UPPER_DIST_ENEMY_Far`, `RELOAD_AMMORATIO_UPPER_DIST_ENEMY_VeryFar`);
    - acima de 50% (`RELOAD_AMMORATIO_MID`), de média distância para cima, com tempos de 4 e 2 s (`RELOAD_AMMORATIO_MID_DIST_ENEMY_Mid`, `RELOAD_AMMORATIO_MID_DIST_ENEMY_Far`, `RELOAD_AMMORATIO_MID_DIST_ENEMY_VeryFar`);
    - nunca visto e sem ter atirado → sim;
    - acima de 25% (`RELOAD_AMMORATIO_LOW`), de perto para cima, com 1 a 2 s (`RELOAD_AMMORATIO_LOW_DIST_ENEMY_Close`, `RELOAD_AMMORATIO_LOW_DIST_ENEMY_Mid`, `RELOAD_AMMORATIO_LOW_DIST_ENEMY_Far`, `RELOAD_AMMORATIO_LOW_DIST_ENEMY_VeryFar`);
    - abaixo disso, sumido há mais de 2 s (`RELOAD_AMMORATIO_MINIMUM_TIMESINCESEEN`).
  - Não conseguiu recarregar, com o inimigo visível a menos de 10 m → troca de arma, ou faca.
- **Contagem de munição:** `AmmoRatio`, `LowOnAmmo`, `getAmmoRatio` (`_ammoRatio`, `_nextGetRatioTime`), com um `try/catch` vazio em volta.
- **Cura** (`StartBotHeal`, `:236-270`, `_nextCheckHealTime`): a cada 2 s, e não até 0,5 s depois de levar tiro (`TimeSinceShotToBlockHeal`). A ordem:
  1. estimulante (`startUseStims`, `:426-453`; `GetCanUseStims`), só **muito ferido ou morrendo**, e com cada inimigo liberando (`ShallUseStimsCheckEnemy`);
  2. primeiros socorros (`startFirstAid`, `:455-474`; `CanUseFirstAid`), com a tabela de espera por estado de saúde e distância (`ShallFirstAidCheckEnemy`, `:508-560`):

     | Estado | Muito perto | Perto | Médio | Longe | Muito longe |
     |---|---|---|---|---|---|
     | ferido | 20 s | 15 s | 8 s | 5 s | 3 s |
     | muito ferido | 18 s | 12 s | 6 s | 4 s | 2 s |
     | morrendo | 15 s | 10 s | 4 s | 3 s | 2 s |

     (tempo sem notícia ou sem ver o inimigo; inimigo em linha de visão bloqueia sempre);
  3. cirurgia, se a área está livre (S12).
- **Continuar** (`checkContinueReload`, `checkContinueFirstAid`, `checkContinueStims`, `checkContinueSurgery`): recarga até 8 s, primeiros socorros até 6 s, estimulante até 3 s, cirurgia até 60 s com a área livre (`checkDecisionTooLong`).
  - ⚠️ Passados 8 s, a recarga pede `BotCancelReload`, que **não faz nada** (a chamada está comentada, §5.2). A decisão sai da recarga, mas o jogo continua recarregando.

### 5.2 A execução — `SAINSelfActionClass`

`SAIN/Classes/Bot/Decision/SAINSelfActionClass.cs:7-171`. Tick "fora de espera". O construtor `SAINSelfActionClass` só liga ao bot.
- `ManualUpdate` (`:19-92`, `_nextCheckTime`, `_nextHealTime`, `_handsBusyTimer`): com camada do SAIN, a cada 0,2 a 1 s, aplica a cura decidida (`DoFirstAid` com `_firstAidTimer`, `DoStims` com `_stimTimer`). A cirurgia fica com a ação da camada (S03). Depois de agir, espera 5 s.
- `DoSurgery` (`_trySurgeryTime`) não é usado aqui (a ação da camada tem a sua). `HaveStimsToHelp` devolve sempre falso, sem uso. `BotCancelReload` está vazio.

## 6. A decisão de grupo — `SquadDecisionClass`

`SAIN/Classes/Bot/Decision/SquadDecisionClass.cs:10-299`. O construtor `SquadDecisionClass` desliga o tick.
- `GetDecision` (`:23-43`): só em grupo, com líder vivo. `EnemyDecision` (`:48-100`):
  1. **empurrar o inimigo suprimido** (`shallPushSuppressedEnemy`, `:106-149`):
     - pente acima de 50% (`PushSuppressedEnemyLowAmmoRatio`), personalidade que pode, saudável ou ferido;
     - caminho a menos de 75 m, ou 100 m correndo (`PushSuppressedEnemyMaxPathDistance`, `PushSuppressedEnemyMaxPathDistanceSprint`);
     - **outro** membro suprimindo esse inimigo, e o inimigo vulnerável, muito ferido ou deitado;
  2. vendo o próprio inimigo, ou visto há menos de 10 s → **nenhuma decisão de grupo** (a individual segue);
  3. **busca em grupo** (`shallGroupSearch`, `:196-211`, `doesMemberShareEnemy`): um membro buscando o mesmo inimigo;
  4. para cada membro com o mesmo inimigo, a até 35 m sem rádio (sem fone, `HasRadioComms`; com fone, qualquer distância):
     - **suprimir** (`shallSuppressEnemy`, `:159-182`): o membro está **recuando**, o bot não vê o inimigo mas tem alvo de supressão, a até 30 m (fica até 50 m) com pente acima de 50% (fica até 10%);
     - **ajudar** (`shallHelp`, `:227-238`): o inimigo do membro visível a menos de 30 m de caminho (fica até 45 m e visto há menos de 8 s).
- **Nunca produzidas:** `Surround`, `Retreat`, `BoundingRetreat`, `Regroup`, `SpreadOut`, `HoldPositions` e `Search` (de grupo).
  - `shallRegroup` (`:246-298`) existe, mas a chamada está comentada.
  - A outra versão de `shallGroupSearch` (`:184-194`, por membro) não tem uso.
  - O grupo do SAIN faz **duas manobras de verdade**: fogo de cobertura para o colega que recua, e "o colega suprime, eu avanço" contra inimigo vulnerável.

## 7. Escolher a luta próxima — `DogFightDecisionClass`

`SAIN/Classes/Bot/Decision/DogFightDecisionClass.cs:7-139`. O construtor `DogFightDecisionClass` desliga o tick. `Init` e `Dispose` assinam a remoção de inimigo (`checkClear`). Chamado pela escolha de inimigo (S06): `CheckShallDogFight` em `SAINEnemyController.cs:274`.
- `CheckShallDogFight` (`:32-100`):
  - sem bala ou recarregando → não;
  - avançando → não;
  - recuando ou correndo para a cobertura com pente abaixo de 30% → não;
  - mantém o alvo atual (`_lastDogFightTarget`) enquanto vale; solta pelos limites de saída (`shallClearDogfightTarget`);
  - a cada 0,5 s (`_changeDFTargetTime`) **ordena a lista de inimigos conhecidos** por caminho e pega o primeiro que vale (`ShallDogfightEnemy`, `:102-111`).
- Entra: inimigo conhecido, a até `DOGFIGHT_PATH_DIST_START` de caminho, visto há menos de `DOGFIGHT_TIMESINCESEEN_START` ou que acabou de acertar o bot. Sai: além de `DOGFIGHT_PATH_DIST_END`, ou sumido há mais de `DOGFIGHT_TIMESINCESEEN_END` (valores da personalidade, S14).
- ⚠️ Ordenar a lista compartilhada `KnownEnemies` muda a ordem para todo o resto do bot (por exemplo, o olhar aleatório, S08 §8.2). O fork troca por uma busca linear (✅).

## 8. Quem o bot é — `SAINBotInfoClass`, `BotWeaponInfoClass`, `BotDifficultyClass`, `BotSquadContainer`, `BotProfile` e `CurrentTargetClass`

### 8.1 Informação e tempos — `SAINBotInfoClass`

`SAIN/Classes/Bot/Info/SAINBotInfoClass.cs:12-209`. Tick "fora de espera". O construtor `SAINBotInfoClass` cria `Profile`, `WeaponInfo`, `Personality` (`GetPersonality`, `PersonalitySettingsClass`) e `Difficulty`. `Init`, `ManualUpdate` e `Dispose` repassam.
- `ConfigureBot` (`:87-96`, também em `UpdatePresetSettings`): personalidade, dificuldade (§8.3), tempos e `SetConfigValues` (`:191-206`), que **aplica os valores do SAIN às configurações do jogo** do bot. Cada bot tem uma cópia própria delas (`EFT: GClass620.cs:93-98` devolve `.Copy()`), então não vaza entre bots.
- `FileSettings` (`_fileSettings`): o preset do SAIN por tipo e dificuldade (S14). `SetPersonality` troca a personalidade.
- `CalcHoldGroundDelay` (`:104-112`): base da personalidade × agressividade, com sorteio → `HoldGroundDelay` (§4.2).
- `CalcTimeBeforeSearch` (`:114-149`):
  - Killa e Tagilla: 0,1 s;
  - seguidor em grupo: 10 s;
  - os outros: a base da personalidade;
  - tudo com sorteio de ±33% ÷ agressividade → `TimeBeforeSearch`.
  
  O **tempo de esquecer o inimigo** (`ForgetEnemyTime`) = esse tempo + 20 a 60 s, escrito também no jogo (`TIME_TO_FORGOR_ABOUT_ENEMY_SEC`, `:147`). Responde a pendência do S06: no original, o bot esquece entre ~20 s e ~60 s **depois** do tempo de busca. O fork esquece aos 20 s sem contato (S06), o que pode cortar a busca antes de ela começar.
- `UpdateExtractTime` (`:151-184`): porcentagem da raid antes de extrair, a mesma para todo o grupo (o líder distribui) → `PercentageBeforeExtract`. `ForceExtract` (S12).
- `AggressionMultiplier` vem da dificuldade (§8.3).

### 8.2 A arma — `BotWeaponInfoClass`

`SAIN/Classes/Bot/Info/BotWeaponInfoClass.cs:14-207`. O construtor `BotWeaponInfoClass` cria `Recoil`, `Firerate` e `Firemode` (S10). `Init`, `ManualUpdate`, `Dispose`; `UpdatePresetSettings` força recálculo (`_forceNewCheck`).
- `checkCalcWeaponInfo` (`:52-73`): olha a arma a cada 1 s (`_checkWeapFreq`, `_nextCheckWeapTime`) e recalcula ao trocar de arma ou a cada 10 s (`_recalcFreq`, `_nextRecalcTime`, `_lastCheckedWeapon`).
- `calculateCurrentWeapon` (`:75-82`): `EWeaponClass`, `ECaliber`, `calculateShootModifier` (`:116-140`: classe, recuo, ergonomia, calibre, proficiência ÷ dificuldade → `FinalModifier`; `getAmmoShootability`, `getWeaponShootability`) e as distâncias de troca de modo (`SwapToSemiDist`, `SwapToAutoDist`, `getWeaponSwapToSemiDist`, `getWeaponSwapToFullAutoDist`).
- **`EffectiveWeaponDistance` (`:148-162`)**: o alcance por classe de arma do preset global (S14); 9×39 sempre 125 m; padrão 125 m. **Decide** o "ficar e atirar" (§4.2).
- `IsFireModeSet`, `HasFireMode`, `SelectedFireMode` e `CurrentWeapon`.

### 8.3 Dificuldade e agressividade — `BotDifficultyClass`

`SAIN/Classes/Bot/Info/BotDifficultyClass.cs:7-142`. O construtor `BotDifficultyClass` cria `GlobalDifficultyModifiers`, `BotDifficultyModifiers`, `PersonalityDifficultyModifiers` e `LocationDifficultyModifiers`.
- `UpdateSettings` (`:32-42`): desfaz os anteriores (`dismiss`) e aplica, nesta ordem, global, bot, mapa e personalidade (`applyGlobal`, `applyBot`, `applyLocation`, `applyPersonality`, `apply`). Os itens são velocidade de precisão, alcance de visão, dispersão, ganho de visão e audição. `Dispose` desfaz.
- `createCustomMods` (`:44-63`): **`AggressionModifier`** e `HearingDistanceModifier` = global × bot × personalidade × mapa. A agressividade divide o tempo antes da busca e o de paralisia, e multiplica o de segurar posição.

### 8.4 Grupo — `BotSquadContainer`

`SAIN/Classes/Bot/Info/BotSquadClass.cs:9-128`. Tick "fora de espera". O construtor `BotSquadContainer` pega o grupo do gerente (`getSquad`, `SquadInfo`, `RemoveFromSquad`; S11).
- `BotInGroup` (`:52-55`): mais de um membro, **ou um humano amigo a menos de 50 m** (`HumanFriendClose`, `humanFriendClose`, `HUMAN_FRIEND_CLOSE_DISTANCE`, `HUMAN_FRIEND_CLOSE_DISTANCE_INTERVAL`, `_humanFriendclose`, `_nextCheckhumantime`).
- `ManualUpdate` (`:96-110`, `_updateMemberTime`): a cada 1 s (`CHECK_VISIBLE_MEMBERS_INTERVAL`), `checkVisibleMembers` (`:112-127`) lança um raio do olho até cada membro a até 75 m (`CHECK_VISIBLE_MEMBERS_DISTANCE`) → `VisibleMembers`. O próprio bot está na lista de membros e também é testado. Mede `DistanceToSquadLeader`.
- `IAmLeader`, `LeaderComponent` e `Members`.

### 8.5 Perfil — `BotProfile`

`SAIN/Classes/Bot/Info/BotProfile.cs:8-84`. O construtor `BotProfile` lê `Name`, `Side`, `WildSpawnType`, `BotDifficulty`, `PlayerLevel`, `IsBoss`, `IsFollower`, `IsScav`, `IsPMC` e `IsPlayerScav`.
- `SetDiffModifier` (`:49-83`): `DifficultyModifier` = o do preset × 0,5 (fácil), 1 (normal), 1,5 (difícil) ou 1,75 (impossível); `DifficultyModifierSqrt`.
- `PowerLevel` = poder do equipamento do jogo. `NickName` nunca é preenchido. O resultado de `IsSectant` é descartado (`:23`).

### 8.6 O alvo do jogo — `CurrentTargetClass`

`SAIN/Classes/Bot/CurrentTargetClass.cs:6-39`. Tick "bot ativo". O construtor `CurrentTargetClass` só liga ao bot.
- `UpdateGoalTarget` (`:19-36`, `_updateGoalTargetTime`), a cada 0,5 s: apaga o alvo do jogo (`BotOwner.Memory.GoalTarget`) se o bot está a menos de 1 m dele **ou se `CreatedTime > 120`**.
- ⚠️ **Defeito:** `CreatedTime` é a **hora** de criação, não a idade:
  - o jogo grava `CreatedTime = Time.time` (`PlaceForCheck.cs:140`) e usa `if (Time.time - PlaceForCheck_0.CreatedTime > 30f)` (`GoalTargetClass.cs:197`);
  - a comparação do SAIN é verdadeira para **todo** alvo criado depois do segundo 120 da raid. A partir dos 2 minutos, todo "lugar para checar" do jogo é apagado em até 0,5 s;
  - a intenção era "mais velho que 120 s" (`Time.time - CreatedTime > 120`).
- **Efeito:** a investigação vanilla de lugares (som, pedido de ajuda, corpo) some para os bots do SAIN depois dos 2 minutos. A investigação do próprio SAIN (S05, S11) não depende disso. O fork mantém.

## 9. Diferenças do fork multithread

| Arquivo | Mudança no fork | Origem | Veredito |
|---|---|---|---|
| `EnemyDecisionClass.cs` | Nova regra logo depois da de munição (fork, linhas 72 a 80): inimigo **nunca visto** que é ameaça pessoal (atirou no bot ou perto, S06), há até `DisengageWithoutContactTime` (20 s) → **cobertura** | item de comportamento do fork ("01-spec §10"), `PA-02-01`, `CR-02-02` | 🔧 com ⚠️. Reagir com cobertura a quem atira sem ser visto é certo. Mas, nesses 20 s, a regra **pula** avanço, granada, busca, paralisia e troca de cobertura. Somado ao "parar de atirar na cobertura" do mesmo item (S03 §9), o bot fica defensivo e calado justamente quando leva tiro. A testar em raid |
| `SquadDecisionClass.cs` | "Suprimir para o colega" vale também para o colega **indo para a cobertura** (fork, linha 180), não só recuando | mesmo item | 🔧 mais fogo de cobertura; a decisão já existia e usa a mesma ação |
| `DogFightDecisionClass.cs` | Busca linear do mais perto, sem ordenar `KnownEnemies` | `AUD-03-04`, `AUD-15-02` | ✅ mesmo resultado, sem mexer na lista compartilhada |
| `BotDecisionManager.cs` | Tagilla: `enemy.BotOwner` vira `Bot.BotOwner`; o laço dos zumbis para no primeiro atirador | `AUD-03-01`, `AUD-03-03` | ➖ `enemy.BotOwner` já era o próprio bot (`BotBase.BotOwner` devolve `Bot.BotOwner`); sem mudança de comportamento |
| `SAINDecisionClass.cs`, `SelfActionDecisionClass.cs`, `SquadDecisionClass.cs` (resto) | Checagens de nulo | `AUD-27-01`, `AUD-15-01`, `AUD-15-03`, `AUD-21-01`, `AUD-03-02` | ➖ |

O fork **não** corrige:
- a decisão de avançar que nunca é chamada;
- o "ficar e atirar" sem limite contra inimigo que não olha;
- o alvo do jogo apagado aos 2 minutos;
- o cancelamento de recarga vazio.

## 10. Respostas às perguntas do S09

1. **A árvore de decisão: entradas, saídas e valores do preset que pesam.**
   - **Entradas:** o inimigo escolhido e o estado por inimigo (S06), a munição, a saúde, a supressão (S10), a cobertura (S07) e o grupo.
   - **Saídas reais:** nenhuma, recuar, ficar e atirar, tiro a distância, avançar contra vulnerável, granada, busca, paralisar, trocar de cobertura, cobertura, luta próxima, corpo a corpo e zumbis. As de grupo são empurrar, busca em grupo, suprimir e ajudar. As autoações são recarga, primeiros socorros, estimulante e cirurgia.
   - **Valores que pesam (detalhe no S14):**
     - personalidade: tempo de segurar posição (base e sorteio), tempo de busca, "ouviu da paz" (paralisar ou carregar), pode avançar contra recarga e cura, pode trocar de cobertura, limites da luta próxima;
     - agressividade: global × bot × personalidade × mapa;
     - alcance por classe de arma; distância do tiro a distância;
     - tempos de troca de cobertura.
2. **O que o Cortex mantém, melhora ou corta.**
   - **Mantém:** a fila de autoações com as regras de "seguro para recarregar e se curar" por distância e tempo; o "colega suprime, eu avanço"; o fogo de cobertura para quem recua; a paralisia em prédio.
   - **Melhora:**
     - um ramo de **avançar** de verdade (lances, flanco, com cobertura à frente);
     - limite no "ficar e atirar";
     - decisões de grupo que hoje só existem no nome (cercar, recuar em lances, segurar posição);
     - decisão por grupo em vez de 10 Hz por bot.
   - **Corta:** o apagamento do alvo do jogo aos 2 minutos e os estados que nunca são produzidos.

**Pendências de blocos anteriores, respondidas aqui:**
- S03: `RunAway`, `CreepOnEnemy` e as decisões de grupo sem ação **não são produzidas** (§4.3, §6).
- S05: o "empurra quando o inimigo recarrega" vem de `VulnerableAction` (S06). O fork mudou a classificação de "recarga" (S05); como o avanço contra vulnerável depende dela, **menos sons classificados como recarga = menos avanços**. O efeito é a medir.
- S06/S14: tempo de esquecer (§8.1).

## 11. Conclusões para o Cortex

| # | Conclusão | Ação |
|---|---|---|
| S9-C1 | Não existe decisão de avançar; a padrão é cobertura. | Fila de decisão com **avançar** como saída normal (alcance, iniciativa, doutrina), e cobertura como meio, não como fim. |
| S9-C2 | Grupo com duas manobras reais; o resto é enum. | Manobras de grupo como primeira classe: cobrir e avançar, cercar, recuar em lances, segurar setor (CQB). Decididas pelo líder ou pelo grupo, não por bot. |
| S9-C3 | "Ficar e atirar" sem limite contra quem não olha. | Limite de exposição e troca de posição depois de atirar. |
| S9-C4 | Regras de recarga e cura seguras e bem pensadas. | **Copiar** as tabelas, como dados do preset do Cortex. |
| S9-C5 | Alvo do jogo apagado aos 2 minutos. | Não repetir; se o Cortex limpar estado vanilla, usar idade (`agora − criação`). |
| S9-C6 | Decisão a 10 Hz por bot, toda em sequência. | Mesma ideia de prioridade, mas com o grupo decidindo a manobra e o bot só a execução; ritmo menor fora de contato. |

## Checklist de cobertura (S09)

| Arquivo | Tipos | Seção |
|---|---|---|
| `SAIN/Classes/Bot/Decision/SAINDecisionClass.cs` | `SAINDecisionClass` | §2 |
| `SAIN/Classes/Bot/Decision/BotDecisionManager.cs` | `BotDecisionManager` | §3 |
| `SAIN/Classes/Bot/Decision/EnemyDecisionClass.cs` | `EnemyDecisionClass` | §4 |
| `SAIN/Classes/Bot/Decision/SelfActionDecisionClass.cs`, `SAINSelfActionClass.cs` | `SelfActionDecisionClass`, `SAINSelfActionClass` | §5 |
| `SAIN/Classes/Bot/Decision/SquadDecisionClass.cs` | `SquadDecisionClass` | §6 |
| `SAIN/Classes/Bot/Decision/DogFightDecisionClass.cs` | `DogFightDecisionClass` | §7 |
| `SAIN/Classes/Bot/Info/*`, `SAIN/Classes/Bot/CurrentTargetClass.cs` | `SAINBotInfoClass`, `BotWeaponInfoClass`, `BotDifficultyClass`, `BotSquadContainer`, `BotProfile`, `CurrentTargetClass` | §8 |
