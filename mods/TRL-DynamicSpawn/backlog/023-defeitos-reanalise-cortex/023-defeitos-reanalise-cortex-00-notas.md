# 023 — Defeitos achados na reanálise do Cortex — notas

> Origem: [D01 do bloco 6a](../../../TRL-Cortex/docs/SPAWN-6A/D01-dynamicspawn.md), 2026-11-06, lendo a versão 3.7.31.
> **Só anotação.** Nada foi alterado no mod e ainda não há spec. Decidir na sessão própria se vira um item ou vários.
> Os caminhos são relativos a `modded/`. Os arquivos do jogo ficam em `references/eft-decompiled/Assembly-CSharp`.

## Decisões de 2026-11-09 (destino de cada defeito)

| # | Defeito | Destino |
|---|---|---|
| 1 | Só um membro é conferido antes do teleporte | Elegibilidade do grupo inteiro: [024](../024-raiders-fora-limite-despawn/). Bot em combate: [027](../027-teleporte-combate-limpeza/) |
| 2 | Números soltos no filtro de especiais | [024](../024-raiders-fora-limite-despawn/) |
| 3 | Duas limpezas pós-teleporte não fazem nada | [027](../027-teleporte-combate-limpeza/) (inclui conferir o ponto de origem do bot) |
| 4 | Lista própria de pontos baixada e não usada | [028](../028-pontos-proprios-spawn/): ativar |
| 5 | Líder atrasado gera dois chefes | [029](../029-grupos-lider-chefe-guardas/): corrigir |
| 6 | Guardas de chefe fora do mapa nativo sem chefe | [029](../029-grupos-lider-chefe-guardas/): investigar com log e corrigir |
| 7 | Nascer à vista antes de nascer fora da bolha | [030](../030-nascer-fora-bolha-nunca-a-vista/): nascer fora da bolha, nunca à vista |

Os itens "Menores" abaixo seguem aqui, sem destino. Itens do 023 ainda sem decisão: três versões da checagem de visão, listas de altura diferentes entre spawn e teleporte, `pScavSlots`, função sem uso, `AddMember`, distância entre bots no nascimento, `README` e licença.

## Confirmados pela leitura do código

### 1. Só um membro é conferido antes do teleporte

O laço confere distância e visão de um bot só e enfileira o grupo inteiro. `AttemptToTeleportGroup` move todos os membros sem conferir cada um.

- **Efeito:** membro à vista do jogador, ou em combate perto dele, some junto com o grupo.
- **Onde:** `Client/Components/BotDespawnManager.cs:236-250` e `:776`.
- **Direção:** só mover o grupo se todos os membros passarem. Avaliar também não mover bot em combate, porque hoje nada olha isso.

### 2. Números soltos no filtro de especiais

`IsSpecialBot` libera `(WildSpawnType)41` e `42`. O comentário diz que 41 é `arenaFighter`, mas no enum 41 e 42 são `followerBoarClose1` e `followerBoarClose2`. O enum tem `exUsec = 24` e `arenaFighter = 34`.

- **Efeito:** guardas do Kaban entram no teleporte. Como `GetGroupMembers` inclui o grupo e o chefe, o Kaban vai junto.
- **Onde:** `Client/Components/BotDespawnManager.cs:341`; `EFT/WildSpawnType.cs`.
- **Direção:** trocar por nomes do enum e decidir quais papéis devem mesmo entrar.

### 3. Duas limpezas pós-teleporte não fazem nada

- `WipeMemoryResidue` procura os campos `LastEnemy` e `_lastEnemy`. `LastEnemy` é propriedade, e nenhum dos dois campos existe.
- `ForceBackToPatrol` procura `ComeToPatrol`, que não aparece em nenhum arquivo do código descompilado.

Os dois casos falham em silêncio, com `?.` e `catch` vazio.

- **Efeito:** o bot teleportado mantém o último inimigo e não recebe a volta à patrulha.
- **Onde:** `Client/Components/BotDespawnManager.cs:348` e `:367`; `BotMemoryClass.cs:267`.
- **Direção:** usar a propriedade `LastEnemy`, achar o caminho real de volta à patrulha e avisar no log quando a busca falhar.

### 4. Lista própria de pontos baixada e não usada

`PmcSpawns`, `ScavSpawns` e `SniperSpawns` são baixadas do servidor, com `enableCustom*` ligados no `config.json`, mas o spawn não as lê. Só o revisor de pontos usa. Nenhum `new CustomSpawnPoint` existe no cliente.

- **Efeito:** ligar a opção no painel não muda onde o bot nasce. As listas têm dados: Customs tem 40 pontos de PMC e 74 de scav. As listas de sniper estão vazias.
- **Onde:** `Client/Components/DynamicSpawnManager.cs:355-372`; `Client/Components/CustomSpawnPoint.cs`.
- **Direção:** decidir se liga as listas ao spawn ou se remove a opção.

## Precisam de teste em jogo

### 5. Líder atrasado gera dois chefes

O mod escuta o nascimento do líder só durante a pausa de 0,8 a 1,8 s. Se ele demorar mais, `leaderBot` fica nulo e o seguidor é promovido com `SetBoss`. Quando o líder nascer, o jogo também o faz chefe.

- **Efeito esperado:** grupo com dois chefes. É mais provável com FIKA, por causa da espera de peers.
- **Onde:** `Client/Components/DynamicSpawnManager.cs:1533-1554` e `:1639-1649`; `EFT/BotSpawner.cs:1012-1016`.
- **Como confirmar:** log com o tempo de nascimento do líder e `IamBoss` dos membros, em raid com convidado.

### 6. Guardas de chefe fora do mapa nativo sem chefe

Chefe e guardas nascem com tamanho 1, sem `ShallBeGroup`. `IamBoss` só liga em `SetBoss`, e o jogo só o chama para quem veio com grupo. O guarda só procura quem tem `IamBoss`. A spec do item 016 diz que a relação vem pronta do jogo, mas a leitura não mostra isso.

- **Efeito esperado:** o chefe não tem seguidores de fato, e os guardas não o acompanham.
- **Onde:** `Client/Components/DynamicSpawnManager.cs:935` e `:961`; `BotBoss.cs:155`; `BotFollower.cs:215`.
- **Como confirmar:** spawnar um chefe não nativo e logar `IamBoss`, `Followers.Count` e `HaveBoss`.

## Decisão de design

### 7. Nascer à vista antes de nascer fora da bolha

A lista `noLosPoints` não confere visão e vem antes de `noBubblePoints`. Sem pontos, a última saída devolve a escolha ao jogo, sem raio nem visão do mod.

- **Efeito:** bot pode surgir diante do jogador. Pode ser intencional, para nunca perder o spawn.
- **Onde:** `Client/Patches/Patches.cs:772-798`.
- **Direção:** decidir o que pesa mais: visão ou bolha.

## Menores

- Três versões da checagem de visão, com cones e camadas diferentes: `IsBotVisibleToPlayer`, `GetValidTeleportPoint` e `LoSCache`.
- Listas de altura por mapa diferentes entre spawn e teleporte.
- `pScavSlots` sugere scav de jogador, mas as duas metades nascem como `assault`.
- `IsHostOrSolo` privado de `BotDespawnManager` está sem uso.
- `AddMember` (`Client/Components/DynamicSpawnManager.cs:1628`) só coloca o seguidor na lista do grupo do líder. O bot segue apontando para o grupo antigo.
- O nascimento não confere distância entre bots. A variedade vem do sorteio e de não repetir a última zona (`_lastSelectedZone`), mas dois bots podem cair no mesmo ponto, e seguidores recebem o ponto mais próximo do líder, sem desvio. O teleporte já tem histórico de 50 m e desvio de 1,5 m, e o nascimento não. O spawn forçado também pula `IsValidSpawn` do jogo.
- A conferir: o teleporte não atualiza `StartCorePoint`, que só é gravado na criação do bot (`EFT/BotOwner.cs:473`) e que o motor do jogo usa para achar caminho (`BotPathFinderClass.cs:557`). Achado no [B01 §4](../../../TRL-Cortex/docs/SPAWN-6A/B01-abps.md).
- `README.md` diz v3.1.2 e servidor em TypeScript. O mod está na 3.7.31, com servidor em C#.
- Licença: `LICENSE.md` diz CC BY-NC-ND e os metadados dizem MIT.
