---
title: Bloco 6a — D01 — TRL-DynamicSpawn
mod: TRL-DynamicSpawn 3.7.31
date: 2026-11-06
authors: [Saraiva, Claude]
status: 🟢 aprovado pelo usuário (2026-11-06)
executor: Claude (bloco curto)
---

# Bloco 6a — D01 — TRL-DynamicSpawn

> Fonte: `mods/TRL-DynamicSpawn/modded` (caminhos relativos a essa pasta). Lista: [`D01-lista-arquivos.txt`](D01-lista-arquivos.txt). Inventário: [`D01-inventario-membros.md`](D01-inventario-membros.md) (17 arquivos, 5794 linhas, 34 tipos).
> Escopo: **só o que afeta os bots.** Ficaram de fora o painel web, o revisor de pontos, o mapa e a instrumentação. O servidor foi conferido à parte: só entrega a configuração e as listas de pontos do §4.
> ⚠️ **Desvio conhecido (2026-11-18):** este documento descreve a versão 3.7.31, que não foi commitada. Em 2026-11-18 o `modded` estava na 3.8.0 (itens 020–031 do backlog do DynamicSpawn), e 30 citações passaram a apontar para linhas que mudaram. Foram aceitas na linha de base da rodada por decisão do usuário. Refazer contra a versão atual se o Cortex voltar a depender do DynamicSpawn.
> Liga com: [Q07 §8](../QUESTING-BOTS/Q07-spawn-pmc-pscav.md) (as seis perguntas), perguntas §9 e §11.
> O Cortex não copia código e não depende do DynamicSpawn. Aqui estudamos a lógica e o que a IA precisa saber de quem spawna.

## 1. Resumo em linguagem simples

- **Ondas durante a raid.** O mod espera a janela inicial do jogo e depois assume. A cada ciclo ele conta quem está vivo e completa as vagas.
- **Bolha em volta dos humanos.** Os bots nascem perto dos jogadores, mas nunca colados: existe um raio de segurança, e a visão do jogador é conferida.
- **Teleporte de bots distantes.** No preset `balanced`, a cada 60 s, bot longe de todos os humanos é levado de volta para a bolha. Isso vale para PMC também.
- **Grupo é o do jogo.** O mod cria o líder primeiro e os outros depois, com 1 a 2 s entre eles. Ele não fecha o grupo.
- **Maior conflito com o Cortex:** o teleporte. Um bot que anda até um objetivo distante é puxado de volta, e o mod não sabe que existe um plano. É como mudar uma pessoa de cidade no meio da viagem sem avisar.
- **Boa referência para o nosso último recurso (perguntas §11):** a escolha do ponto de destino é a parte mais madura do mod.
- **Defeitos achados:** sete, listados no §10. O principal é que só um membro do grupo é conferido antes do teleporte, e o grupo todo vai junto.

## 2. Respostas às seis perguntas (Q07 §8)

| # | Pergunta | Resposta |
|---|---|---|
| 1 | Como formam grupo e nomeiam chefe? | Usa o grupo do jogo. O membro 0 nasce primeiro e vira chefe; os outros vêm depois (§5). |
| 2 | Trata PMC como humano para o spawn? | **Não.** Só humanos de verdade contam. Bot pode nascer ao lado de outro bot (§4). |
| 3 | Olha linha de visão ao nascer? | **Sim, mas não é regra absoluta no nascimento.** Se faltar ponto, aceita um que o jogador vê (§4). No teleporte a regra é absoluta (§6). |
| 4 | Hostilidade entre PMCs do mesmo lado? | **O mod não mexe.** Vale a regra do jogo: mesmo papel não é inimigo (§5). |
| 5 | Geram antes ou durante a raid? | Durante, em ondas. O jogo mantém um estoque de perfis prontos (§3). |
| 6 | O que acontece com o limite de bots? | Limite do mapa mais os bots especiais vivos. O mod ignora o limite do jogo e faz o próprio controle (§3). |

## 3. Quantos e quando — `SpawnHordeLoop`, `ProcessWave` e o limite

**Ritmo.** `SpawnHordeLoop` (`Client/Components/DynamicSpawnManager.cs:612`) espera a janela inicial, em que chefes e snipers nativos nascem. Depois, enquanto há vagas, dispara ondas. Com o mapa cheio, descansa pelo tempo configurado.

**Quem o jogo não spawna mais.** `DisableVanillaWavesPatch` (`Client/Patches/Patches.cs:350`), `DisableVanillaBossWavesPatch` (`Client/Patches/Patches.cs:435`) e `ActivateBotsWithoutWavePatch` (`Client/Patches/SpawnGatePatches.cs:21`) barram scav e PMC do jogo. Chefes nativos continuam, com chance e zona ajustadas.

**Limite.** `GetDynamicCap` (`Client/Components/DynamicSpawnManager.cs:593`) soma o limite do mapa, do F12, aos especiais vivos de `GetSpecialBotsCount` (`Client/Components/DynamicSpawnManager.cs:526`). Assim, chefe não rouba vaga de PMC ou scav.

O mod chama o spawn com `TryToSpawnInZoneAndDelay` (`Client/Components/DynamicSpawnManager.cs:1507`) forçado e sem checar limite. O controle de teto fica em `AliveAndLoadingBotsCount` (`Client/Components/DynamicSpawnManager.cs:1162`).

**Perfis.** `AddToTargetBackup` (`Client/Components/DynamicSpawnManager.cs:384`) pede ao jogo um estoque de perfis por papel. Na onda, `SpawnGroupBotsCoroutine` (`Client/Components/DynamicSpawnManager.cs:1372`) tira o perfil, carrega os arquivos do modelo e só então ativa o bot. Se falhar, tenta de novo e depois tenta com dificuldade normal. Bot sem perfil pronto não entra.

**"Scav de jogador" é só um nome.** `pScavSlots` (`Client/Components/DynamicSpawnManager.cs:1068`) divide os scavs em dois, mas as duas metades nascem como `assault` (`Client/Components/DynamicSpawnManager.cs:1110`). O mod não cria scav de jogador. Por isso, o erro de distância do QuestingBots (Q7-C10) não existe aqui.

**Dificuldade.** `isSainActive` (`Client/Components/DynamicSpawnManager.cs:1078`) mantém tudo em `normal` quando o SAIN está instalado. Sem ele, cada onda sorteia. Como o Cortex substitui o SAIN, essa troca vai acontecer sozinha (§8).

## 4. Onde nasce — `IsValidSpawnZone`, `TryToSpawnInZoneAndDelayPatch` e `LoSCache`

A escolha tem duas etapas: primeiro a zona, depois o ponto.

**Zona.** `IsValidSpawnZone` (`Client/Components/DynamicSpawnManager.cs:1673`) confere o centro da zona (`zonePos`, `Client/Components/DynamicSpawnManager.cs:1698`). Se nenhuma passar, `poolToPick` (`Client/Components/DynamicSpawnManager.cs:1333`) usa uma mesmo assim, e a decisão fica para o ponto.

**Ponto.** `TryToSpawnInZoneAndDelayPatch` (`Client/Patches/Patches.cs:562`) separa os pontos em listas e escolhe na ordem abaixo:

| Ordem | Lista | Dentro da bolha | Fora do raio de segurança | Sem visão do jogador |
|---|---|---|---|---|
| 1 | `strictPoints` (`Client/Patches/Patches.cs:774`) | Sim | Sim | Sim |
| 2 | `noLosPoints` (`Client/Patches/Patches.cs:775`) | Sim | Sim | **Não confere** |
| 3 | `noBubblePoints` (`Client/Patches/Patches.cs:776`) | Não | Sim | Sim |
| 4 | Escolha do jogo, `LogWarning` (`Client/Patches/Patches.cs:797`) | Não | **Não confere** | **Não confere** |

Ou seja: quando a primeira lista esvazia, o mod prefere nascer à vista dentro da bolha a nascer escondido fora dela. O bot pode surgir na frente do jogador, respeitando só o raio de segurança.

**O raio de segurança é um losango.** `limitW` (`Client/Patches/Patches.cs:757`) mede o limite na horizontal, e `limitH` (`Client/Patches/Patches.cs:758`) na vertical. Um andar acima conta como mais longe do que a mesma distância no chão. É uma boa ideia para prédios.

**Visão com cache.** `CheckLoSToPlayers` (`Client/Helpers/LoSCache.cs:59`) corta em 150 m, olha o cone de visão e só então faz o raio físico. O resultado vale 1,5 s (`CACHE_EXPIRATION_SECONDS`, `Client/Helpers/LoSCache.cs:16`) para uma grade de 1,5 m. O teste barato vem primeiro.

**Quem conta como humano.** `IsHeadlessPlayer` (`Client/Components/DynamicSpawnManager.cs:2454`) tira o headless da conta. Bots não contam. Não há distância mínima entre bots, e o spawn forçado também pula `IsValidSpawn` (`EFT/BotSpawner.cs:532`). Logo, PMC pode nascer ao lado de scav inimigo.

**Filtros de mapa.** `IsRaiderExclusiveZone` (`Client/Helpers/SpawnPointHelper.cs:74`) tira as zonas de Raider da Labs para PMC comum. `IsSniperSpawnPoint` (`Client/Helpers/SpawnPointHelper.cs:33`) separa pontos de sniper nos dois sentidos.

**Lista própria de pontos, sem uso.** O servidor guarda pontos próprios, e `PmcSpawns` (`Client/Components/DynamicSpawnManager.cs:360`) os baixa no início da raid, com as chaves ligadas no `config.json`. Mas o spawn não lê essas listas: só a ferramenta de revisão de pontos usa. Nenhum `CustomSpawnPoint` é criado. Na prática, o bot nasce só nos pontos do jogo.

**Ajuste ao chão.** `OnBotCreatedSafetySnap` (`Client/Components/DynamicSpawnManager.cs:2152`) corrige a altura só se a diferença for pequena, de até 0,35 m, e se houver malha ali. Acima disso, não mexe, para não atravessar ponte.

## 5. Grupo, chefe e hostilidade

**Como o grupo nasce.** `spawnParams` (`Client/Components/DynamicSpawnManager.cs:1389`) leva `ShallBeGroupParams` (`Client/Components/DynamicSpawnManager.cs:1392`) quando o grupo tem mais de um. O membro 0 nasce primeiro. Os outros vêm um a um, depois de 0,8 a 1,8 s (`staggerDelay`, `Client/Components/DynamicSpawnManager.cs:1521`), no ponto mais próximo do líder. Esse ponto pula todas as checagens (`pointsToSpawn`, `Client/Patches/Patches.cs:660`).

**O que o jogo faz.** O primeiro que termina de nascer vira chefe, em `SetBoss` (`EFT/BotSpawner.cs:1015`). O grupo do jogo é escolhido por zona e papel em `GetGroupAndSetEnemies` (`EFT/BotSpawner.cs:318`). Para o jogo, PMC conta como chefe e seguidor ao mesmo tempo (`pmcUSEC`, `BotSettingsRepoClass.cs:93`).

**O grupo não é fechado.** O teste em `ShallBeGroup` (`EFT/BotSpawner.cs:327`) deixa entrar quem não veio com grupo, e quem veio com grupo entra se o grupo achado não estiver cheio. Dois esquadrões na mesma zona podem virar um. O jogo tem trava: `Locked` (`BotsGroup.cs:352`). O DynamicSpawn não usa. O QuestingBots usa (Q3-C6).

**Líder atrasado.** `onLeaderCreated` (`Client/Components/DynamicSpawnManager.cs:1533`) escuta o nascimento só durante a pausa, até `OnBotCreated` (`Client/Components/DynamicSpawnManager.cs:1554`). Se o líder demorar mais que isso, o mod acha que ele falhou, e `SetBoss` (`Client/Components/DynamicSpawnManager.cs:1645`) promove um seguidor. Quando o líder aparecer, serão dois chefes. O próprio mod sabe que há espera no host com FIKA (`targetProfileId`, `Client/Components/DynamicSpawnManager.cs:1488`). Sem prova em jogo.

**Ligação pela metade.** `AddMember` (`Client/Components/DynamicSpawnManager.cs:1628`) só coloca o seguidor na lista do grupo do líder (`AddMember`, `BotsGroup.cs:953`). O bot continua apontando para o grupo antigo. É o mesmo tipo de aliança pela metade do Q03 §7.

**Guardas de chefe que não é do mapa.** Chefe e guardas nascem como bots soltos: `guardRole` (`Client/Components/DynamicSpawnManager.cs:961`) usa tamanho 1, e `elites` (`Client/Components/DynamicSpawnManager.cs:1122`) embaralha a ordem. Só que `IamBoss` (`BotBoss.cs:155`) é ligado por `SetBoss`, e o jogo só chama isso para quem veio com grupo. Pela leitura, esse chefe nunca vira chefe, e o guarda não acha a quem seguir (`IamBoss`, `BotFollower.cs:215`). A spec do item 016 diz que a relação vem pronta do jogo, mas o código não mostra isso. **Precisa de teste em jogo.**

**Hostilidade.** O mod só mexe no Zryachiy fora do Lighthouse (`ZryachiyAggressivenessPatch`, `Client/Patches/ZryachiyAggressivenessPatch.cs:14`). Entre PMCs vale o jogo: mesmo papel nunca é inimigo (`IsSuitable`, `BotsGroup.cs:361`). Dois USEC bots não se atacam, a menos que outro mod troque a regra. QuestingBots e ABPS trocam. Não conferi o plugin do SPT, porque a fonte dele não está em `references/`.

## 6. Teleporte — `BotDespawnManager`

O nome diz "despawn", mas o mod só move. Nenhum bot é removido.

**Quando.** `DespawnLoop` (`Client/Components/BotDespawnManager.cs:77`) roda no intervalo do mapa, só no host. Elegível é o bot fora da bolha de todos os humanos e que ninguém vê (`IsBotVisibleToPlayer`, `Client/Components/BotDespawnManager.cs:287`). Chefes ficam de fora em `IsSpecialBot` (`Client/Components/BotDespawnManager.cs:336`).

**Valores do preset `balanced`** (`Server/config/config.json`): ligado em Customs, Interchange, Lighthouse, Reserve, Shoreline, Streets e Woods. Roda a cada 60 s, com PMC incluído, bolha de 350 a 450 m e destino a pelo menos 100 m do jogador.

**Não há checagem do que o bot está fazendo.** Combate com outro bot, saque ou objetivo não contam. Isso importa para o Cortex (§8).

**Destino.** `GetValidTeleportPoint` (`Client/Components/BotDespawnManager.cs:427`) percorre os pontos de nascimento:

1. Descarta quem está dentro do raio de segurança (`outsideSafe`, `Client/Components/BotDespawnManager.cs:539`). **Regra absoluta.**
2. Descarta quem tem visão do jogador (`hasLoS`, `Client/Components/BotDespawnManager.cs:576`). **Regra absoluta.**
3. Separa em quatro listas: dentro ou fora da bolha, e perto ou longe de um destino recente (`tooCloseToRecent`, `Client/Components/BotDespawnManager.cs:491`). O histórico guarda 6 pontos, com raio de 50 m.
4. Usa a melhor lista que tiver ponto (`chosenList`, `Client/Components/BotDespawnManager.cs:596`) e avisa no log quando relaxa.
5. Prefere pontos à frente do jogador (`forwardPoints`, `Client/Components/BotDespawnManager.cs:620`). Essa parte é convergência, e fica fora do Cortex.

**Preparo do bot.** `AttemptToTeleportGroup` (`Client/Components/BotDespawnManager.cs:766`) para o motor (`Stop`, `Client/Components/BotDespawnManager.cs:842`) e zera a velocidade (`SetCharacterMovementSpeed`, `Client/Components/BotDespawnManager.cs:850`). Depois acerta a altura, procura a malha a até 1 m e faz o `Teleport` (`Client/Components/BotDespawnManager.cs:856`). Cada membro ganha um desvio de até 1,5 m e fica 30 s sem novo teleporte (`_teleportCooldowns`, `Client/Components/BotDespawnManager.cs:783`).

**Sem pico.** `teleportQueue` (`Client/Components/BotDespawnManager.cs:249`) guarda os grupos, e a fila move um grupo por frame.

**Limpeza depois do teleporte.** `SafeResetBotForTeleport` (`Client/Components/BotDespawnManager.cs:657`) tira o alvo atual, para o tiro e limpa a fila de decisões. Duas partes não fazem nada:

| Parte | O que tenta | O que acontece |
|---|---|---|
| `WipeMemoryResidue` (`Client/Components/BotDespawnManager.cs:348`) | Apagar o último inimigo | Procura um campo, mas `LastEnemy` (`BotMemoryClass.cs:267`) é propriedade. Não acha e não avisa. |
| `ComeToPatrol` (`Client/Components/BotDespawnManager.cs:378`) | Chamar a volta à patrulha | Esse método não existe no código do jogo. Não acha e não avisa. |

`ResetExternalAI` (`Client/Components/BotDespawnManager.cs:399`) só conhece o SAIN, por nome. Ele busca o componente por texto (`GetComponent`, `Client/Components/BotDespawnManager.cs:404`). O método existe no SAIN (`ClearEnemy`, `SAIN/Classes/Bot/EnemyControllers/SAINEnemyController.cs:264`), mas não conferi se a busca por texto com namespace funciona no Unity. Sem prova em jogo.

**A lista de inimigos fica intacta.** O bot só perde o alvo atual. Ele continua lembrando de quem via.

## 7. O que mais mexe no bot

**Corpos.** `RegisterDeadBot` (`Client/Components/CorpseCleanupManager.cs:86`) marca o corpo. Depois de 5 minutos (`corpseLifetimeMinutes`, `Client/Helpers/Settings.cs:165`), se nenhum humano estiver perto ou olhando, o corpo vira mochila em `ConvertToBackpack` (`Client/Components/CorpseCleanupManager.cs:328`) ou some em `DestroyCorpse` (`Client/Components/CorpseCleanupManager.cs:499`). O padrão é virar mochila (`corpseCleanupMode`, `Client/Helpers/Settings.cs:161`). Para um bot que planeja saquear, o corpo lembrado pode ter mudado.

**Cultistas ao amanhecer.** `CultistDawnEvacuationWatcher` (`Client/Components/DynamicSpawnManager.cs:2036`) manda os cultistas embora com `DoLeaveExternal` (`Client/Components/DynamicSpawnManager.cs:2071`).

**Sem teleporte do motor do jogo.** `NoTeleportPatch` (`Client/Patches/Patches.cs:18`) força `mustHaveWay` (`Client/Patches/Patches.cs:40`) para falso. Isso evita o `Teleport` (`BotPathFinderClass.cs:566`) do jogo quando o caminho falha, em todos os bots. Só vale para quem usa o motor do jogo.

**Escolha de perfil.** `ChooseProfilePatch` (`Client/Patches/Patches.cs:808`) aceita outra dificuldade se faltar a exata. Assim o bot não fica esperando perfil novo.

**Pausa na entrada de jogador.** `IsJoinPauseActive` (`Client/Components/DynamicSpawnManager.cs:60`) segura ondas novas enquanto alguém entra na raid, com teto de 90 s.

## 8. O que o Cortex precisa saber

**Contrato com quem spawna (Q07 §8), aplicado ao DynamicSpawn:**

| O Cortex precisa | O DynamicSpawn entrega? |
|---|---|
| Saber quem é chefe e quem é seguidor | Em parte. PMC e grupos comuns sim; pode haver dois chefes, e guardas sem chefe. |
| Grupo fechado | **Não.** |
| Membro do grupo nunca inimigo | Pelo jogo, enquanto estiver no mesmo grupo. |
| Saber o tipo do bot | Sim, pelo papel. Não existe scav de jogador. |
| Nada de bot ativo sem perfil pronto | **Sim.** |

**Coisas que o mod faz sem avisar:**

| O mod faz | O Cortex deve |
|---|---|
| Move o bot | Perceber o salto de posição por conta própria e refazer o plano. Vale para qualquer mod. |
| Tira o alvo e limpa a fila de decisões | Não guardar estado que dependa disso sem conferir. |
| Muda ou apaga corpo | Conferir o corpo antes de ir, e de novo ao chegar. |
| Sorteia dificuldade sem o SAIN | Decidir se o Cortex lê essa dificuldade. |
| Nasce colado em inimigo | Estar pronto para combate no primeiro instante de vida do bot. |

**O conflito do teleporte.** O Cortex quer bots com vida própria no mapa. A bolha do DynamicSpawn quer todos perto do jogador, para poupar processamento. No preset `balanced`, as duas ideias se chocam em sete mapas.

**Decisão do usuário (2026-11-06, perguntas §18):**

1. O Cortex oferece na API uma pergunta simples: "este bot pode ser movido agora?". A resposta é não para bot em combate, saqueando ou a caminho de um objetivo.
2. O DynamicSpawn consulta isso pela API, sem depender do Cortex, como já combinado para a convergência (perguntas §9).
3. O Cortex detecta o salto de qualquer forma. Assim funciona até com um mod que não pergunta.

**Último recurso de bot preso (perguntas §11).** O que estudar aqui deu:

- **Levar a lógica:** losango com altura, regras absolutas de raio e visão, histórico de destinos, um grupo por frame, e o preparo antes de mover.
- **Não levar:** preferir a frente do jogador, relaxar a bolha e a limpeza parcial.
- **Faltava no mod e o Cortex exige:** conferir todos os membros e não mover bot em combate. As duas regras já estão nos verificadores do §11.

## 9. FIKA

Todo o spawn, o teleporte e a limpeza de corpos rodam só no host (`IsClient`, `Client/Helpers/FikaHelper.cs:41`). O convidado segue o jogo, sem filtro.

**Para o bloco do FIKA:** como o teleporte e a troca de corpo por mochila chegam ao convidado. `DestroyCorpse` destrói o corpo no host, e não conferi o que o convidado vê.

## 10. Defeitos do DynamicSpawn

Nada foi alterado no mod. A lista foi anotada no item [023 do backlog do mod](../../../TRL-DynamicSpawn/backlog/023-defeitos-reanalise-cortex/023-defeitos-reanalise-cortex-00-notas.md), para sessão separada.

| # | Defeito | Efeito | Prova |
|---|---|---|---|
| 1 | Só um membro é conferido antes do teleporte. | Membro à vista ou em combate perto do jogador some junto com o grupo. | `GetGroupMembers` (`Client/Components/BotDespawnManager.cs:776`) |
| 2 | Números soltos no filtro de especiais. | 41 e 42 são guardas do Kaban, não o que o comentário diz. Eles entram no teleporte e levam o grupo, com o chefe. | `IsSpecialBot` (`Client/Components/BotDespawnManager.cs:336`) |
| 3 | Duas limpezas que não fazem nada. | Bot teleportado mantém o último inimigo e não recebe a volta à patrulha. | §6 |
| 4 | Líder atrasado gera dois chefes. | Grupo com dois chefes. Sem prova em jogo. | §5 |
| 5 | Guardas sem chefe. | Chefe fora do mapa nativo sem seguidores de fato. Sem prova em jogo. | §5 |
| 6 | Nascimento à vista antes de nascer fora da bolha. | Bot surge diante do jogador. Pode ser intenção do mod. | §4 |
| 7 | Lista própria de pontos baixada e não usada. | Ligar a opção no painel não muda onde o bot nasce. | §4 |

**Detalhes menores.** Há três versões da checagem de visão, com cones e camadas diferentes (`IsBotVisibleToPlayer`, `GetValidTeleportPoint` e `LoSCache`). As listas de altura por mapa também diferem. E `IsHostOrSolo` (`Client/Components/BotDespawnManager.cs:314`) sobrou sem uso.

## 11. Diferenças dos forks

O `modded` é nosso. Os arquivos novos em relação ao `original` nesta lista são `CorpseCleanupManager`, `EliteFollowerMap`, `LoSCache`, `ZoneCache` e `PeerJoinPausePatches`. A licença segue pendente de acerto: `LICENSE.md` diz CC BY-NC-ND e o `mod.json` diz MIT.

## 12. Conclusões para o Cortex

| # | Conclusão | Ação |
|---|---|---|
| D1-C1 | Raio de segurança em losango, com peso para a altura. | **Aproveitar a lógica** no último recurso (perguntas §11). |
| D1-C2 | Raio e visão como regras absolutas, e o resto em ordem de preferência. | **Aproveitar a lógica** no último recurso. |
| D1-C3 | Teste barato antes do raio físico, com cache por grade. | **Aproveitar a lógica** em toda checagem de visão do Cortex. |
| D1-C4 | Histórico dos últimos destinos. | **Aproveitar a lógica** no último recurso. |
| D1-C5 | Um grupo por frame. | **Aproveitar a lógica**: cumpre o orçamento por frame. |
| D1-C6 | Parar, zerar velocidade, acertar chão e malha antes de mover. | **Aproveitar a lógica** no último recurso. |
| D1-C7 | Limpeza parcial e silenciosa depois de mover. | Refazer: o bot movido conta como recém-nascido, e toda limpeza falha com aviso. |
| D1-C8 | Um membro decide pelo grupo todo. | Refazer: conferir cada membro. |
| D1-C9 | Mover sem olhar o que o bot faz. | Refazer: bot em combate nunca é movido (perguntas §11). |
| D1-C10 | Qualquer mod pode mover o bot sem avisar. | **Regra do Cortex:** detectar o salto de posição e refazer o plano. |
| D1-C11 | Bolha contra vida própria do bot. | **Decidido:** API "este bot pode ser movido?", mais detecção de salto (perguntas §18). |
| D1-C12 | Corpo pode virar mochila ou sumir. | **Regra do Cortex:** conferir o corpo antes de ir e ao chegar. |
| D1-C13 | Grupo do jogo aberto, por zona e papel. | **Regra do Cortex:** espelhar o grupo sem confiar que ele é fechado. |
| D1-C14 | Grupo pode ter dois chefes, ou nenhum. | **Regra do Cortex:** o esquadrão elege o próprio líder quando o do jogo falha. |
| D1-C15 | Dificuldade sorteada quando o SAIN não está. | Decidir se o Cortex lê a dificuldade do jogo. |
| D1-C16 | Bot nasce ao lado de inimigo. | **Regra do Cortex:** bot pronto para combate desde o primeiro instante. |
| D1-C17 | Outro mod limpa IA por nome de componente. | Definir na API como avisar o Cortex de que o bot foi movido. |
| D1-C18 | Pausar trabalho novo enquanto jogador entra. | Avaliar para trabalhos pesados do Cortex. |

## Apêndice — demais membros

Lista só para cobertura. O comportamento está descrito nas seções acima.

### `class`

`DummyToken` · `SpawnGroupData` · `TrackedCorpse` · `RefreshLocation` · `MarkerDumper` · `SniperPatch` · `SetMaxBotCountPatch` · `ZryachiyActivatePatch` · `PeerConnectedPausePatch` · `PeerDisconnectedPausePatch` · `DynamicSpawnManagerPatch` · `CorpseDeathPatch` · `RaidStartPatch` · `GameWorldOnDestroyPatch` · `LocalGameStopPatch` · `CoopGameStopPatch` · `RaidLifecycle` · `Methods`

### `struct`

`CacheEntry`

### `BotDespawnManager`

`.GetMethod("ComeToPatrol", BindingFlags.Instance \| BindingFlags.Public \| BindingFlags.NonPublic)` · `.GetMethod("ClearEnemy", BindingFlags.Public \| BindingFlags.Instance)` · `_instance` · `_despawnRoutine` · `_serverConfig` · `_currentLocation` · `_lastTeleportPositions` · `_maxHistoryTeleportPoint` · `_lastTeleportZone` · `_botsGroupMembersProp` · `_botsGroupMembersField` · `_botsGroupMembersReflectionDone` · `Enable` · `Start` · `StartLoop` · `ClearStaticState` · `StopLoop` · `IsHostOrSolo` · `_comeToPatrolMethod` · `_comeToPatrolResolved` · `_comeToPatrolParamCount` · `ForceBackToPatrol` · `_enemyControllerProp` · `_clearEnemyMethod` · `_sainPropResolved` · `GetGroupMembers`

### `DynamicSpawnManager`

`Instance` · `IsGeneratingDynamicWave` · `IsWarmupActive` · `RaidInitialElitesSpawned` · `_materializingWindows` · `MaterializationSafetyTimeoutSeconds` · `MaterializingBotCount` · `OpenMaterializationWindow` · `CloseMaterializationWindow` · `_pendingPeerJoins` · `_joinPauseDeadline` · `_deferredWaveCount` · `_joinPauseWatcherRunning` · `JoinPauseSafetyTimeoutSeconds` · `OnPeerJoinStarted` · `OnPeerJoinEnded` · `TryStartJoinPauseWatcherIfNeeded` · `JoinPauseWatcherCoroutine` · `_delayBeforeFirstWave` · `_secondsBetweenWaves` · `_nextWaveTime` · `NextWaveTime` · `_factionDistribution` · `_activePerformancePreset` · `_serverConfig` · `ServerConfig` · `_gameWorld` · `_botCreator` · `_botsController` · `_activeWaveCoroutine` · `_cultistDawnCoroutine` · `_sptQueueClearedThisRaid` · `_cachedFikaStatus` · `_lastSelectedZone` · `Init` · `OnDestroy` · `Update` · `PmcSpawns` · `ScavSpawns` · `SniperSpawns` · `AllowedSniperZones` · `BlockedSniperZones` · `IsSniperZoneBlocked` · `IsSniperZoneAllowed` · `_maxPersonsField` · `ClearStaticState` · `FetchServerConfigAndStart` · `ClearSptQueue` · `GetSecondsBetweenWavesForMap` · `GetDelayBeforeFirstWaveForMap` · `GetRealAliveBotsCount` · `GetAliveHumanCount` · `StopSpawnLoops` · `_normalBotRoles` · `_cachedIsSainInstalled` · `IsSainInstalled` · `GetRandomDifficulty` · `ApplyDynamicMaxBot` · `GetCurrentMapName` · `GetHotzone` · `GetChanceForMap` · `GetZonesForMap` · `InitializeSniperZonesForRaid` · `AdjustVanillaBossWaves` · `HasNativeVanillaWave` · `IsNightTimeForCultists` · `GetZoneFromConfig` · `GetBossChanceForMap` · `GetBossGroupSizeForMap` · `GetBossZoneForMap` · `OnGUI` · `IsFikaClient` · `_fikaReflectionEvaluated` · `_fikaIsHeadlessProperty` · `SanitizeMongoId` · `IsValidHex24`

### `DummyToken`

`_cts` · `GetCancelToken`

### `SpawnGroupData`

`Difficulty` · `GroupSize` · `Info`

### `TrackedCorpse`

`DeathTime` · `LifetimeSeconds` · `IsConverted` · `IsDespawned` · `LastRetryTime` · `SpawnedBackpackVisual`

### `CorpseCleanupManager`

`MBSS_BACKPACK_TEMPLATE` · `_instance` · `_corpseRoutine` · `_trackedCorpses` · `_tempRenderers` · `_aliveHumansBuffer` · `_cachedMbssPrefab` · `Enable` · `StartLoop` · `StopLoop` · `ClearStaticState` · `CorpseLoop` · `IsCorpseSafeToProcess` · `PreloadMbssBackpackBundle` · `GetMbssBackpackPrefab` · `IsBossOrSpecial`

### `NoTeleportPatch`

`GetTargetMethod` · `PatchPrefix`

### `RefreshLocation`

`GetTargetMethod` · `Prefix`

### `MarkerDumper`

`GetTargetMethod` · `Postfix`

### `SniperPatch`

`FindFarthestZone` · `GetNearestZone` · `GetRandomPatrol` · `IsNameInBotzones` · `GetBotZoneNameById` · `SetBotZoneName` · `GetTargetMethod` · `_botZoneMaxPersonsField` · `Postfix`

### `SetMaxBotCountPatch`

`GetTargetMethod` · `PatchPostfix`

### `DisableVanillaWavesPatch`

`GetTargetMethod` · `PatchPrefix`

### `DisableVanillaBossWavesPatch`

`GetTargetMethod` · `PatchPrefix`

### `TryToSpawnInZoneAndDelayPatch`

`GetTargetMethod` · `PatchPrefix`

### `ChooseProfilePatch`

`GetTargetMethod` · `PatchPrefix` · `PmcMatches`

### `ActivateBotsWithoutWavePatch`

`GetTargetMethod` · `Prefix`

### `ZryachiyAggressivenessPatch`

`GetTargetMethod` · `PatchPrefix`

### `ZryachiyActivatePatch`

`GetTargetMethod` · `PatchPostfix`

### `PeerConnectedPausePatch`

`TargetType` · `GetTargetMethod` · `Postfix`

### `PeerDisconnectedPausePatch`

`TargetType` · `GetTargetMethod` · `Postfix`

### `DynamicSpawnManagerPatch`

`GetTargetMethod` · `PatchPostfix` · `TryInjectImmediate` · `WaitForBotGameAndInjectCoroutine`

### `CorpseDeathPatch`

`GetTargetMethod` · `Postfix`

### `RaidStartPatch`

`GetTargetMethod` · `Postfix`

### `GameWorldOnDestroyPatch`

`GetTargetMethod` · `Prefix`

### `LocalGameStopPatch`

`GetTargetMethod` · `Prefix`

### `CoopGameStopPatch`

`TargetType` · `GetTargetMethod` · `Prefix`

### `CacheEntry`

`Timestamp` · `HasLoS`

### `LoSCache`

`_cache` · `MAX_LOS_DISTANCE` · `MAX_LOS_DISTANCE_SQ` · `MAX_CACHE_ENTRIES` · `_lastPurgeTime` · `Clear` · `TryPurgeStaleEntries`

### `EliteFollowerMap`

`Empty` · `GetFollowers`

### `SpawnPointHelper`

`IsSniperRole` · `IsCultistRole` · `IsSniperZone` · `IsCommonPmcRole`

### `ZoneCache`

`_allZones` · `_regularZones` · `_sniperZones` · `_isInitialized` · `IsInitialized` · `Initialize` · `GetAllZones` · `GetRegularZones` · `GetSniperZones`

### `FikaHelper`

`_reflectionEvaluated` · `_isClientProp` · `EnsureReflection`

### `RaidLifecycle`

`_raidActive` · `OnRaidStart` · `OnRaidEnd` · `OnWorldDestroyed`

### `Methods`

`DisplayMessage` · `RefreshLocationInfo` · `GetPlayersCoordinatesAndLevel` · `GetRandomZone`

## Apêndice — complemento

Lista só para cobertura. O comportamento está descrito nas seções acima.

### `DynamicSpawnManager`

`IsJoinPauseActive` · `GetSpecialBotsCount` · `GetDynamicCap` · `SpawnHordeLoop` · `ProcessWave` · `SpawnGroupBotsCoroutine` · `IsValidSpawnZone` · `CultistDawnEvacuationWatcher` · `OnBotCreatedSafetySnap` · `IsHeadlessPlayer`

### `SpawnGroupData`

`Role`

### `TrackedCorpse`

`Player` · `Role` · `ProfileId`

### `CorpseCleanupManager`

`RegisterDeadBot` · `ConvertToBackpack` · `DestroyCorpse`

### `SpawnPointHelper`

`IsSniperSpawnPoint` · `IsRaiderExclusiveZone`

### `ZoneCache`

`Clear`

### `FikaHelper`

`IsClient` · `IsHostOrSolo`
