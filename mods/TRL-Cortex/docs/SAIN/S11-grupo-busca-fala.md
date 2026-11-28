---
title: SAIN — S11 — Grupo, busca e fala
mod: SAIN 4.4.3 (original)
date: 2026-11-01
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-01)
executor: Claude
---

# SAIN — S11 — Grupo, busca e fala

> Fonte: `mods/SAIN/original` (caminhos relativos a essa pasta). Lista: [`S11-lista-arquivos.txt`](S11-lista-arquivos.txt). Inventário: [`S11-inventario-membros.md`](S11-inventario-membros.md) (13 arquivos, 4482 linhas, 25 tipos, 4 patches).
> Liga com: S06 (lugares conhecidos do inimigo e esquecimento), S09 (decisões de busca e de grupo), S05 (audição), S14 (valores da personalidade).

## 1. Resumo em linguagem simples

- **Quando o bot busca.** A busca é a única saída ativa do S09 contra um inimigo sumido. Ela começa quando:
  - o bot não vê nem ouve o inimigo há mais que o **tempo antes da busca** da personalidade;
  - ou o inimigo é fraco (equipamento com menos da metade do poder do bot): aí busca **na hora**;
  - ou o inimigo está saqueando (40% de chance por segundo);
  - ou a personalidade "busca na hora" ao ouvir da paz.

  Ela **não** começa se o bot já chegou à última posição conhecida (ou um colega chegou), se a personalidade não busca, se não busca por som e o inimigo nunca foi visto, ou com supressão pesada.
- **Tempo antes da busca, por personalidade** (padrão do código, antes do sorteio de ±33% e da divisão pela agressividade):

  | Personalidade | Tempo base |
  |---|---|
  | Wreckless | 0,1 s |
  | GigaChad | 6 s |
  | Chad | 16 s |
  | Coward (sem valor próprio) | 40 s |
  | Normal | 60 s |
  | SnappingTurtle, Timmy | 90 s |
  | Rat | 240 s |
  | seguidor em grupo | 10 s |
  | Killa, Tagilla | 0,1 s |

- **Achado grave do fork (❌ como está):** o fork faz o bot **esquecer** o inimigo 20 s depois do último sinal (`DisengageWithoutContactTime` = 20 s, igual para todas as personalidades, S06). O teste roda **antes** de olhar se o bot está buscando. Para Coward, Normal, SnappingTurtle, Timmy e Rat, o inimigo some da memória **antes** de o tempo de busca chegar. **A busca de um inimigo silencioso quase nunca acontece no fork.** Junto com o S09 (não existe "avançar"), essa é a explicação mais forte para a passividade no fork. A regra do fork tinha um motivo (bots que nunca desengajavam). A correção é amarrar o tempo de esquecer ao tempo de busca, não descartá-la.
- **Como o bot busca.**
  - Anda, ou corre se pedido, **direto pelo caminho até a última posição conhecida** do inimigo. Desacelera e abaixa em prédio, se for sorrateiro; para para recarregar.
  - **Chegou a menos de 2 m: a busca acaba.** Não varre os cômodos em volta.
  - Os modos "espiar" e "avançar" existem no código, mas estão desligados (`ShallStartPeek` devolve sempre falso).
- **O grupo.**
  - Junta os bots do mesmo grupo do jogo e escolhe o líder: o chefe, senão o de equipamento mais forte.
  - Repassa a posição vista ou ouvida do inimigo a cada colega, com 40 a 100% de chance pela "coordenação" do esquadrão.
  - Repassa também "o inimigo está recarregando ou se curando" (vulnerável, S09), dentro do alcance de rádio: 50 m sem fone, ou qualquer distância se os dois têm fone.
  - A "personalidade de esquadrão" (Elite, GigaChads, Rats, TimmyTeam6) define fala e coordenação. **A "agressividade de esquadrão" não é usada em lugar nenhum.**
- **A fala.**
  - O SAIN **assume a voz** do bot: bloqueia a fala do jogo e o `Player.Say` para bot do SAIN, e fala pela própria fila (prioridade e intervalo por frase).
  - A fala de grupo e a provocação ao inimigo são **sabor**: avisos de posição, "recarregando", "cobre", gestos de ok/não quando o líder vê.
  - **Interop:** qualquer mod que faça um bot do SAIN falar por `Player.Say` fica mudo.
- **A fala do inimigo é informação.** Dor a até 40 m, respiração a 15–35 m e qualquer outra fala a até 50 m dão a posição do inimigo (erro de 5% da distância) a todo bot que já o conhece. **A distância é em linha reta, sem parede.**
- **Defeitos menores:**
  - o novo líder é escolhido logo, sem a espera de 60 s prevista (a conta do tempo está ao contrário);
  - um `||` que é sempre verdadeiro na resposta de "silêncio";
  - os lugares para checar do grupo vanilla estão desligados.
- **Fork, outras mudanças:**
  - repassar a posição do inimigo passa a exigir alcance de rádio (🔧 mais realista, mas menos aviso, o que acelera o esquecimento de 20 s);
  - descarte dos esquadrões no fim da raid (⚠️ pode lançar exceção e pular o descarte dos bots, §7);
  - tabela de frases copiada de um modelo (✅).

## 2. Decidir a busca — `SearchDeciderClass`, `SearchReasonsStruct` e `WantSearchReasonsStruct`

`SAIN/Classes/Bot/Search/SearchDeciderClass.cs:7-285`. O construtor `SearchDeciderClass` desliga o tick. Chamado pela decisão individual (S09 §4.1).
- `ShallStartSearch` (`:15-43`):
  1. `calcSearchTime` (`:45-52`, `_nextRecalcSearchTime`): fora da busca, sorteia de novo o tempo antes da busca a cada 120 s (S09 §8.1);
  2. `WantToSearch` (`:54-90`);
  3. já buscando, precisa de um lugar-alvo;
  4. senão, precisa de caminho até ele (`HasPathToSearchTarget`, §3.2).
- `WantToSearch`, em ordem:
  1. inimigo e última posição existem;
  2. a última posição **ainda não foi visitada** pelo bot nem pelo grupo;
  3. se nunca foi visto, a personalidade precisa buscar por som (`WillSearchFromAudio`);
  4. `canStartSearch` (`:201-222`): a personalidade busca (`WillSearchForEnemy`) e sem supressão pesada. O teste "inimigo visível" marca o motivo, mas **deixa passar** (o `return false` está comentado);
  5. `shallSearch` (`:92-118`).
- `shallSearch`:
  - "ouviu da paz" com a personalidade "busca na hora" → sim;
  - sorrateiro (`ShallBeStealthyDuringSearch`, `:120-141`: opção global, personalidade sorrateira, ouviu da paz, a menos da distância máxima) e paralisado (S09), com a notícia mais velha que 10 s → sim;
  - senão, começa (`shallBeginSearch`) ou continua (`shallContinueSearch`).
- `shallBeginSearch` (`:157-199`):
  - inimigo saqueando: 40% de chance por segundo (`shallBeginSearchCauseLooting`, `_checkLootFreq`, `_searchLootChance`, `_nextCheckLootTime`);
  - **inimigo fraco** (poder do equipamento < metade do bot) → **na hora**;
  - visto há mais que o tempo antes da busca, pelo bot ou pelo grupo;
  - com busca por som: ouvido há mais que esse tempo, pelo bot ou pelo grupo.
- `shallContinueSearch` (`:224-279`): continua enquanto vê o inimigo, o saque ou o poder valem, ou passou 1/3 do tempo. **Com busca por som, continua sempre** que o inimigo já foi ouvido alguma vez.
- Motivos para a depuração: `SearchReasonsStruct` (`SAIN/Classes/Bot/Search/SearchReasonsStruct.cs:3-63`: `WantSearchReasons`, `NotSearchReason`, `PathCalcFailReason`) e `WantSearchReasonsStruct` (`NotWantToSearchReason`, `WantToSearchReason`, `CantStartReason`), com os enums de motivo `ENotSearchReason`, `ENotWantToSearchReason`, `EWantToSearchReason` e `ECantStartReason`.

### 2.1 O fork e o esquecimento de 20 s

- No fork, `EnemyKnownChecker` (S06) devolve "esquecido" quando nada pessoal chegou há mais de `DisengageWithoutContactTime` e o grupo também não atualizou (fork, linhas 75 a 85 de `EnemyKnownChecker.cs`). "Nada pessoal" = não visível, não visto, não ouvido, sem tiro perto e sem acerto, tudo há mais de 20 s.
- Esse teste vem **antes** da exceção "estou buscando por ele" (que fica logo abaixo, no mesmo método).
- O fork não muda nenhum tempo de busca (o diff de `PersonalityDefaultsClass.cs` é vazio nesses campos), e 20 s é o padrão de todas as personalidades.
- **Consequência:** contra um inimigo que para de fazer barulho, a busca só começa nas personalidades com tempo efetivo abaixo de 20 s (Wreckless, GigaChad, Chad em parte, seguidores em grupo, Killa, Tagilla), ou nos atalhos (fraco, saqueando, "busca na hora"). Nas outras, o inimigo é esquecido antes.
- Se a busca já começou, ela também é cortada aos 20 s sem sinal novo.
- **Veredito:** ❌ como está. Manter a ideia de desengajar por recência, mas com o limite ≥ tempo antes da busca + duração da busca, e com a exceção da busca **antes** do corte.

## 3. Executar a busca — `SAINSearchClass` e `SearchPathFinder`

### 3.1 Mover — `SAINSearchClass`

`SAIN/Classes/Bot/Search/SAINSearchClass.cs:12-356`. O construtor `SAINSearchClass` desliga o tick e cria `SearchDecider` e `PathFinder`.
- `ToggleSearch` (`:32-62`): liga e desliga a busca (`SearchActive`, `SearchTarget`, evento `OnSearch` do inimigo), chamado pela ação de busca (S03).
- `Search` (`:64-68`) → `UpdateSearchDestination` (§3.2) e `SwitchSearchModes` (`:128-228`):
  - sem lugar-alvo, nada;
  - velocidade e postura (`GetSpeedandPose`, `:249-276`; `GetIndoorsSpeedPose`, `:278-298`): em prédio, sorrateiro usa os valores da personalidade, cauteloso 33% de velocidade; fora, sorrateiro com cobertura por perto e sem tiro há 30 s vai a 25% e meio agachado;
  - lanterna (`HandleLight`, `:111-126`): apagada se sorrateiro, senão perto das esquinas (S10 §3.2);
  - correndo → `RunToPointByWay` pelo caminho até o inimigo;
  - senão, `MoveToEnemy` (`:89-107`, `_timeLastMoved`, no máximo um pedido por segundo): `WalkToPointByWay` **aceitando caminho parcial**, até 1 m.
- Estados (`CurrentState`, `LastState`, `NextState`): na prática só **nenhum → movimento direto**. "Esperar" vem só da recarga (`CheckShallWaitandReload`, `:300-309`; `WaitAtPoint`, `:70-87`, `_waitAtPointTimer`, tempo × `SearchWaitMultiplier`). "Avançar" tem limite de 5 s (`_advanceTime`), mas nada entra nele. `ShallStartPeek` (`:311-314`) devolve sempre falso; `CheckEndPeek` não acha estado de espiar. `SetSpeedPose`.
- `Reset` e `ResetStates` zeram; `BotIsAtPoint` e `DistanceToDestination` são ajudas.

### 3.2 O alvo — `SearchPathFinder`

`SAIN/Classes/Bot/Search/SearchPathFinder.cs:21-147`. O construtor `SearchPathFinder` desliga o tick. `EPathCalcFailReason` (`:8-19`) existe, mas os motivos vão como texto.
- `CheckEnemyPath` (`:104-144`):
  - usa o caminho até o inimigo (S06) e a última posição conhecida;
  - recusa caminho inválido, de menos de 2 esquinas ou que termina colado ao bot;
  - recusa quando o fim do caminho fica a mais de ~0,7 m da última posição e há algo no meio (`SphereCast` de 1 m);
  - aceita → `TargetPlace`.
  
  Também zera o estado da busca (`BaseClass.Reset`), a cada 4 s (`UpdateSearchDestination`, `:42-57`, `_nextCheckPosTime`): uma espera em curso é cortada.
- `checkFinishedSearch` (`:59-96`): com o caminho de até 2 esquinas e o lugar a menos de 2 m → **marca o lugar como visitado** (`SetPlaceAsSearched`) e encerra. Com isso, `WantToSearch` passa a dizer "não" (§2), e o bot volta à cobertura da decisão (S09).
- `SearchedTargetPosition`, `FinishedPeeking`, `HasPathToSearchTarget` e `Reset`.

## 4. O esquadrão — `Squad`, `BotSquads`, `MemberInfo`, `SquadPersonalityManager` e `SquadPersonalitySettings`

### 4.1 Montar e liderar — `BotSquads` e `Squad`

- `BotSquads` (`SAIN/Classes/BotManager/BotSquads.cs:9-158`), no gerente (S02):
  - `GetSquad` (`:79-144`): procura um membro do mesmo grupo do jogo que já tenha esquadrão, senão cria um novo (`Squads`, `SquadArray`);
  - `Update` roda cada esquadrão e tira os vazios (`ClearEmptySquads`, `RemoveSquad`, `_squadsToRemove`);
  - depuração (`LogDebug`, `DebugTimer`).
- `Squad` (`SAIN/Classes/BotManager/Squad.cs:17-792`). O construtor `Squad` assina a troca de preset (`updateSettings`, `_maxReportActionRangeSqr`) e marca 10 s para ficar pronto (`_checkSquadTime`).
  - `AddMember` (`:673-713`): guarda o bot em `Members` e `MemberInfos`, assina a decisão (`memberMadeDecision` → `OnMemberDecisionMade`) e a morte (`memberWasKilled`). Chefe vira líder na hora; quem tem mais poder que o líder não chefe também.
  - `Update` (`:427-474`): aos 10 s, `SquadReady`, `findSquadLeader` (`:610-642`: o chefe, senão o maior poder) e a personalidade do esquadrão (`getSquadPersonality`). Depois, a cada 3 s com o líder morto (`_recheckSquadTime`), escolhe outro.
  - ⚠️ A espera prevista de 60 s (`LEADER_KILL_COOLDOWN`), ou "todos fora de combate", **nunca acontece**: o teste `TimeThatLeaderDied < currentTime + LEADER_KILL_COOLDOWN` (`:452`) é sempre verdadeiro. O novo líder sai em ~3 s. Efeito pequeno.
  - Líder: `assignSquadLeader`, `LeaderComponent`, `LeaderId`, `LeaderPowerLevel`, `LeaderIsDeadorNull`, `TimeThatLeaderDied`, eventos `LeaderKilled` e `NewLeaderFound`. Também `OnMemberKilled`, `SquadPowerLevel`, `Id`, `GUID`, `GetId` e `Roles` (sem uso).
  - Saída: `memberWasKilled`, `MemberExtracted`, `RemoveMember` (`:725-746`; vazio → `OnSquadEmpty`), `removeMember` (`:772-784`, o grupo do jogo tirou o bot vivo), `BotsGroup` (`_botsGroup`, assina a remoção do grupo do jogo).
  - `Dispose` (`:476-494`): só é chamado com o esquadrão **vazio** (pelo `RemoveSquad`). ⚠️ Se fosse chamado com membros, o laço remove de `MemberInfos` enquanto o percorre. No original isso não acontece; no fork, sim (§7).

### 4.2 Repassar o que se sabe — `Squad`

- `ReportEnemyPosition` (`SAIN/Classes/BotManager/Squad.cs:88-128`), chamado quando o bot vê ou ouve o inimigo (S06, S05): cada colega recebe a posição com 25% + 15% × coordenação (40 a 100%, padrão 70%), **sem limite de distância** no original.
- `UpdateSharedEnemyStatus` (`:512-557`): o "ouviu" e o "vulnerável" (recarga, cura, cirurgia) vão aos colegas no alcance de rádio (`isInCommunicationRange`, `:496-510`: os dois com fone, ou a até `MaxRangeToReportEnemyActionNoHeadset` = 50 m). Cria o inimigo para o colega se ele ainda não o conhece (`CheckAddEnemy`).
- `SquadIsSuppressEnemy` (`:142-155`): alguém do grupo está suprimindo esse inimigo (S09 §6, "o colega suprime, eu avanço").
- `MemberHasDecision` (três versões) e `MemberIsRegrouping` (S09: reagrupar nunca acontece).
- `AddPointToSearch` (`:163-166` e `:223-241`) → `AddPlaceForCheck` (`:188-221`): registra "ouviu" no inimigo e dispara `OnMemberHeardEnemy` (fala, §5). `CheckSoundIsDanger` (`SOUND_DIST_ALWAYS_DANGER` 25 m, `SOUND_DIST_GUNSHOT_ALWAYS_DANGER` 100 m). O enum `ESearchPointType` (som, lanterna) não é usado para decidir nada.
- **Desligado:** os "lugares para checar" do grupo vanilla.
  - `addNewPlaceForCheck` (`:243-283`, `navSampleDist`, `dontLerpDist`, `findNavMesh`, `canPathToPoint`), `calcGoalForBot` (corpo comentado), `AddOrUpdatePlaceForPlayer` e `clearPlayerPlace` não são chamados;
  - `PlayerPlaceChecks` e `GroupPlacesForCheck` ficam sem escrita do SAIN.
  
  Somado ao S09 §8.6 (o alvo do jogo apagado aos 2 minutos), a investigação vanilla de lugares não funciona para bot do SAIN.

### 4.3 Cada membro e a personalidade — `MemberInfo`, `SquadPersonalityManager` e `SquadPersonalitySettings`

- `MemberInfo` (`SAIN/Classes/BotManager/MemberInfo.cs:7-83`):
  - o construtor `MemberInfo` guarda `Bot`, `Player`, `ProfileId` e `Nickname`, e assina decisão (`UpdateDecisions` → `SoloDecision`, `SquadDecision`, `SelfDecision`), saúde (`UpdateHealth` → `HealthStatus`) e descarte do bot (`removeMe`);
  - `UpdatePowerLevel` → `PowerLevel`; `HasEnemy`; `Dispose` solta tudo; `_squad`.
- `SquadPersonalityManager` (`SAIN/Classes/BotManager/SquadPersonalityManager.cs:9-142`):
  - `GetSquadPersonality` → a personalidade mais frequente dos membros vivos (`GetMemberPersonalities`, `GetMostFrequentPersonality`, `MemberPersonalities`, `PersonalityCounts`) → `PickSquadPersonality` (`:68-96`): Chads e Wreckless viram GigaChads (66%) ou Elite; Timmy e Coward, TimmyTeam6; Rat e SnappingTurtle, Rats; o resto, sorteio;
  - `GetSquadSettings` (`:98-117`, `CreateSettings`, `SquadSettings` estático): fala, coordenação e agressividade.

  | Esquadrão | Fala | Coordenação | Agressividade |
  |---|---|---|---|
  | Elite | 2 | 5 | 4 |
  | GigaChads | 5 | 4 | 5 |
  | Rats | 1 | 2 | 1 |
  | TimmyTeam6 | 3 | 1 | 2 |
  | outros | 3 | 3 | 3 |

- `SquadPersonalitySettings` (`SAIN/Classes/BotManager/SquadPersonalitySettings.cs:3-8`): `VocalizationLevel` (chance de fala, §5), `CoordinationLevel` (chance de repasse, §4.2) e **`AggressionLevel`, que nada lê**.

## 5. A fala — `SAINBotTalkClass`, `BotTalkPackage`, `PhraseInfo`, `GroupTalk` e `EnemyTalk`

### 5.1 A fila — `SAINBotTalkClass`, `BotTalkPackage` e `PhraseInfo`

`SAIN/Classes/Bot/Talk/SAINBotTalkClass.cs:8-475`. Tick "fora de espera". O construtor `SAINBotTalkClass` monta a tabela de frases (`PhraseObjectsAdd`, `:383-455`, `AddPhrase`, `_phraseDictionary`), cria `GroupTalk` e `EnemyTalk` e espera 1 a 2 s antes de poder falar (`_timeCanTalk`).
- `CanTalk` (preset e espera inicial), `IsSpeaking`, `Init`, `Dispose`.
- `ManualUpdate` (`:57-80`): fala de grupo; sem a opção que devolve a fala ao jogo e sem estar falando, roda a fala com o inimigo e esvazia a fila (`checkTalk`, `:82-124`, `_allTalkDelay`).
  - Com "ok" ou "negativo" e o líder vendo o bot (sem inimigo visível), faz o **gesto** em vez de falar.
- `Say` (`:176-210`), `CanSay` (`:138-174`) e `checkDictionaryDelay`:
  - morte e agonia sempre;
  - senão, sem estar falando, com o intervalo da frase vencido e, se pedido, o intervalo do grupo do jogo;
  - guarda a de maior prioridade numa janela de 0,25 s (`CheckPriority`, `_botTalkPackage`, `_talkCacheActive`, `_talkCacheTimer`).
- `GroupSay` (`:212-221`): chance + (fala do esquadrão × 10 − 25), só com amigo perto. `TalkAfterDelay` (`_talkDelayPackage`, `_talkDelayTimer`).
- `tellSpeakerToSay` (`:243-264`): toca a voz pelo componente do jogador, **avisa a audição dos bots** (S05) e o grupo do jogo. A etiqueta (`SetETagMask`, `:266-323`) junta solo ou coop, combate, alerta ou calmo, e o lado do inimigo.
- `GetHit` (`_nextGetHitTime`) sem uso (a assinatura está comentada).
- `BotTalkPackage` (`:477-487`, `phraseInfo`, `Mask`) e `PhraseInfo` (`:489-504`, `Phrase`, `Priority`, `TimeDelay`, `TimeLastSaid`).

### 5.2 Com o grupo — `GroupTalk`

`SAIN/Classes/Bot/Talk/GroupTalk.cs:12-1179`. O construtor `GroupTalk` marca a primeira fala aleatória em 15 s.
- `ManualUpdate` (`:43-75`): só em grupo e com a fala de esquadrão ligada; assina e solta os eventos conforme o caso (`sub`, `unsub`, `Subscribed`). A cada 0,5 s (`CheckGroupTalk`, `:77-108`, `_groupTalkFreq`, `TalkTimer`), com amigo a até 40 m (`FriendIsClose`, `updateFriendClose`, `PersonIsClose`, `_friendCloseDist`, `_friendIsClose`, `_nextCheckFriendsTime`, `FRIEND_DISTANCE_INTERVAL`):
  - o líder dá ordens (`UpdateLeaderCommand`, `CheckIfLeaderShouldCommand`, `checkLeaderTalk`, `LeaderMadeDecision`, `_leaderCommandTime`, `_leadTime`, `CheckFriendliesTimer`, `LeaderComponent`, `Randomized`);
  - primeiro contato (`CheckEnemyContact`);
  - direção do inimigo (`TalkEnemyLocation`, `EnemyDirectionCheck`, `IsEnemyInDirection`, `CheckFriendlyLocation`, `AngleToRadians`, `AngleToDot`, `EnemyPosTimer`, `_enemyLocationTalkChance`, `_enemyLocationTalkTimeSinceSeen`, `_enemyNeedHelpChance`, `_enemyLocationTalkFreq`, `_enemyLocationBehindAngle`, `_enemyLocationSideAngle`, `_enemyLocationFrontAngle`);
  - "perdi de vista" e "rato" (`ShallReportLostVisual`, `_reportLostVisualChance`, `_reportRatChance`, `_reportRatTimeSinceSeen`);
  - "preciso de ajuda" sob fogo (`ShallReportNeedHelp`, `_underFireNeedHelpTime`, `_underFireNeedHelpChance`, `_underFireNeedHelpTrigger`, `_underFireNeedHelpMask`, `_underFireNeedHelpGroupDelay`, `_underFireNeedHelpFreq`);
  - murmúrio na paz, a cada 30 a 120 s (`randomTalk`, `_nextRandomTalkTime`, `RANDOM_TALK_INTERVAL_MIN`, `RANDOM_TALK_INTERVAL_MAX`).
- Por evento:
  - decisões próprias e de colegas (`OnDecisionMade`, `OnMemberMadeDecision`, `TalkSelfDecision`, `TalkSoloDecision`, `_nextReportReloadTime`, `_reportReloadingChance`, `_reportReloadingFreq`, `reloadPhrases`, `_nextCheckTalkRetreatTime`, `_talkRetreatChance`, `_talkRetreatFreq`, `_talkRetreatTrigger`, `_talkRetreatMask`, `_talkRetreatGroupDelay`);
  - colega morto (`friendlyDown`, `_reportFriendKilledChance`);
  - inimigo morto (`OnEnemyDown`, `_reportEnemyKilledChance`, `_reportEnemyKilledSquadLeadChance`, `_reportEnemyKilledToxicSquadLeader`);
  - saúde do inimigo (`onEnemyHealthChanged`, `_nextCheckEnemyHPTime`, `_reportEnemyHealthChance`, `_reportEnemyHealthFreq`);
  - própria saúde (`myHealthChanged`, `HurtTalkTimer`);
  - colega ouviu algo (`enemyHeard`, `_hearNoiseTime`, `_hearNoiseChance`, `_hearNoiseMaxDist`, `_hearNoiseFreq`);
  - fala do inimigo sem combate (`EnemyConversation`, `_reportEnemyConversationChance`, `_reportEnemyMaxDist`);
  - saque de corpo (`OnLootBody`, `LootPhrases`);
  - resposta de todos à ordem (`allMembersSay`, com gestos);
  - "preciso de atirador" (`_nextsayNeedSniperTime`, `_needSniperFreq`, `_needSniperChance`) e `TalkEnemySniper`.
- `updateConfigSettings` (`:1059`) lê o preset. `BotSquad` é atalho. `Dispose` → `unsub`.
- ⚠️ `unsub` solta os eventos do esquadrão **atual** do bot. Se o bot trocou de esquadrão (`RemoveFromSquad`), o antigo continua com o bot assinado. Efeito: falas de um esquadrão em que o bot não está mais.
- **É só voz.** Nada aqui muda decisão ou conhecimento. O repasse real de informação é o do §4.2.

### 5.3 Com o inimigo — `EnemyTalk`

`SAIN/Classes/Bot/Talk/EnemyTalkClass.cs:16-636`. O construtor `EnemyTalk` só liga ao bot. `Init` e `Dispose` assinam a explosão de granada (`tryFakeDeathGrenade`), a fala dos jogadores (`playerTalked`) e a morte de inimigo (`enemyKilled`). `UpdatePresetSettings` (`:121-147`) lê `CanTaunt`, `CanFakeDeath` (`FakeDeathChance`), `CanBegForLife`, `_canRespondToEnemy`, `TauntDist`, `TauntFreq` (`_randomizationFactor`) e os valores de resposta a amigo.
- `ManualUpdate` (`:56-90`, `_nextCheckTime`, `_tauntTimer`):
  - **implorar** (`ShallBegForLife`, `:198-231`, `_begTimer`, `BegPhrases`, `IsBeggingForLife`, `_isBegging`, `_beggingTimer`): Scav, ou PMC sozinho, ferido, inimigo a até 50 m → "para", "não atira", "recua". Nada lê o `IsBeggingForLife`: é só voz;
  - **fingir de morto** (`ShallFakeDeath`, `tryFakeDeathGrenade`, `_fakeDeathTimer`): 2% de chance, só o grito de morte; o bot não se finge morto de fato;
  - **provocar** (`TauntEnemy`, `canTauntEnemy`, `tauntTrigger`, `SetEnemyTalk`, `RespondToEnemy`) pela personalidade.
- `enemyKilled` (`:35-54`): comemora.
- `playerTalked` (`:441-528`): quando **qualquer jogador** fala (patch, §6):
  - de um inimigo já conhecido: dor a até 40 m, respiração a até 15 m (35 m ofegante), outra fala a até 50 m → **"ouviu" na posição do inimigo**, com erro de 5% da distância (`randomizePos`), avisando o grupo;
  - ⚠️ distância em linha reta, sem teste de parede e sem passar pela audição do S05;
  - de um não inimigo: `SetFriendlyTalked` (`:566-617`, `RespondToFriendly`, `_friendlyResponseDistance`, `_friendlyResponseDistanceAI`, `_friendlyResponseChance`, `_friendlyResponseChanceAI`, `_friendlyResponseFrequencyLimit`, `_friendlyResponseMinRandom`, `_friendlyResponseMaxRandom`, `_nextResponseTime`, `_nextGestureTime`) responde (murmúrio) se "tagarela" (`ShallBeChatty`, `:540-564`, pela opção global por tipo).
  - ⚠️ O "silêncio" dos Chads testa `SquadPersonality != GigaChads || != Elite`, que é sempre verdadeiro (`_saySilenceTime`).

## 6. Patches de fala — `PlayerTalkPatch`, `PlayerHurtPatch`, `BotTalkPatch` e `BotTalkManualUpdatePatch`

`SAIN/Patches/TalkPatches.cs`. Todos ligados sempre (S01 §2), salvo a opção global `DisableBotTalkPatching`.

| Patch | Alvo (`GetTargetMethod`) | Método | O que faz | Para quem |
|---|---|---|---|---|
| `PlayerTalkPatch` (`:30-66`) | `Player.Say` | `PatchPrefix` | Avisa a audição dos bots de toda fala (§5.3). **Para bot do SAIN, bloqueia** a fala, salvo morte, dor, agonia e respiração | todos / bot do SAIN |
| `PlayerHurtPatch` (`:9-28`) | `Player.ApplyHitDebuff` | `PatchPrefix` | Todo bot vivo **grita de dor** a cada acerto (salvo com analgésico e dano até 4) | **todos os bots** |
| `BotTalkPatch` (`:68-113`) | `BotTalk.Say` | `PatchPrefix` | Bloqueia a fala vanilla do bot do SAIN; braço ou perna quebrados viram fala de grupo | bot do SAIN |
| `BotTalkManualUpdatePatch` (`:115-129`) | `BotTalk.ManualUpdate` | `PatchPrefix` | Pula o tick de fala vanilla | bot do SAIN |

**Interop:** um mod que use `Player.Say` num bot do SAIN (voz personalizada, comandos de grupo) fica **mudo**. O SAIN fala por outro caminho (o componente do jogador).

## 7. Diferenças do fork multithread

| Arquivo | Mudança no fork | Origem | Veredito |
|---|---|---|---|
| `EnemyKnownChecker.cs` (S06) × busca | Esquece o inimigo 20 s após o último sinal, antes da exceção de busca (fork, linhas 75 a 85) | item de comportamento do fork ("01-spec"), `CR-01-01` | ❌ **como está** (§2.1): impede a busca de quase todas as personalidades. Amarrar o limite ao tempo de busca. Revisa o ⚠️ do S06 |
| `Squad.cs` (`ReportEnemyPosition`) | Repassar a posição exige alcance de rádio (fork, linha 116): os dois com fone ou a até 50 m | mesmo item | 🔧 mais realista. ⚠️ Combina mal com o esquecimento de 20 s, que usa justamente a atualização do grupo para segurar o inimigo: menos repasse = esquece mais cedo |
| `BotSquads.cs` + `BotManagerComponent.cs` | `Dispose` dos esquadrões no fim da raid (fork, linha 152 de `BotSquads.cs`), chamado **antes** de descartar os bots (fork, linha 125 de `BotManagerComponent.cs`) | `AUD-03-03` | ⚠️ Com membros, `Squad.Dispose` remove de `MemberInfos` enquanto o percorre (fork, linhas 484 a 492 de `Squad.cs`). Se o runtime lançar, o `try` do gerente registra "Dispose SAIN BotController Error" e **pula o descarte dos bots**. A conferir no log de uma raid. Correção: percorrer uma cópia das chaves |
| `Squad.cs` (`Dispose`) | Zera eventos, coleções e o grupo do jogo | `AUD-09-01` | 🔧 limpeza |
| `SAINBotTalkClass.cs` | Tabela de frases copiada de um modelo estático (fork, linha 466) em vez de montada por bot | `AUD-03-07` | ✅ menos trabalho no nascimento |
| `GroupTalk.cs`, `EnemyTalkClass.cs`, `BotSquads.cs` (resto) | Checagens de nulo; `enemy.IsVisible` no lugar de `Bot.GoalEnemy.IsVisible` | `AUD-03-05`, `AUD-09-02`, `AUD-09-03`, `AUD-27-02`, `AUD-03-06`, `AUD-21-02`, `AUD-03-01` | ➖ |

O fork **não** corrige:
- a busca que acaba na última posição;
- o espiar desligado;
- o líder sem espera;
- a fala do inimigo através de paredes;
- a "agressividade de esquadrão" sem uso.

## 8. Respostas às perguntas do S11

1. **Como o grupo coordena.**
   - Repasse de posição (por chance de coordenação) e de "vulnerável" (por alcance de rádio).
   - As duas manobras do S09 §6: suprimir para quem recua, e avançar contra quem está suprimido.
   - Fala como sinal sonoro.
   - Não há divisão de setores, cerco nem formação.
2. **Como a busca funciona e por que pode não acontecer.**
   - Ela é só "andar até a última posição".
   - No original, espera o tempo de busca da personalidade (6 a 240 s).
   - No fork, o esquecimento de 20 s chega antes na maioria das personalidades (§2.1).
3. **Fala e interop.** O SAIN assume a voz do bot e bloqueia `Player.Say` (§6).

## 9. Conclusões para o Cortex

| # | Conclusão | Ação |
|---|---|---|
| S11-C1 | Busca = ir à última posição e parar. | Busca por **área**: dividir os cômodos e cantos em volta da última posição, limpar por ordem (CQB), com o grupo repartindo. |
| S11-C2 | Esquecer × buscar desencontrados (fork). | Uma só **máquina de estados do contato** (ativo, perdido, buscando, desengajado), com tempos coerentes entre si e por personalidade. |
| S11-C3 | Repasse por chance, sem setor. | Quadro do grupo (o que cada um sabe), com rádio e distância. O líder distribui setores e manobras. |
| S11-C4 | Fala do inimigo vira posição sem parede. | Fala entra pela **audição** (oclusão e distância do S05), como qualquer som. |
| S11-C5 | Voz assumida e `Player.Say` bloqueado. | Expor um caminho de fala para outros mods (ou não bloquear `Player.Say`). |
| S11-C6 | Personalidade de esquadrão com agressividade sem uso. | Usar a personalidade do grupo na escolha de manobra (S9-C2). |

## Checklist de cobertura (S11)

| Arquivo | Tipos | Seção |
|---|---|---|
| `SAIN/Classes/Bot/Search/SearchDeciderClass.cs`, `SearchReasonsStruct.cs` | `SearchDeciderClass`, `SearchReasonsStruct`, `WantSearchReasonsStruct` | §2 |
| `SAIN/Classes/Bot/Search/SAINSearchClass.cs`, `SearchPathFinder.cs` | `SAINSearchClass`, `SearchPathFinder` | §3 |
| `SAIN/Classes/BotManager/*` | `Squad`, `BotSquads`, `MemberInfo`, `SquadPersonalityManager`, `SquadPersonalitySettings` | §4 |
| `SAIN/Classes/Bot/Talk/*` | `SAINBotTalkClass`, `BotTalkPackage`, `PhraseInfo`, `GroupTalk`, `EnemyTalk` | §5 |
| `SAIN/Patches/TalkPatches.cs` | 4 patches | §6 |

## Errata

- **2026-11-01 (achado no S14b):** a tabela do §1 lista Coward com 40 s ("sem valor próprio"). Coward tem `WillSearchForEnemy` = falso: **não busca nunca**, em nenhum tempo. Timmy não busca por som (`WillSearchFromAudio` = falso). E o Rat, quando enfim busca, fica parado dentro de prédio (velocidade sorrateira 0). Detalhe no [S14b §4.2](S14b-config-bot-personalidades.md). A conclusão do §2.1 (o esquecimento de 20 s do fork impede a busca) não muda.
