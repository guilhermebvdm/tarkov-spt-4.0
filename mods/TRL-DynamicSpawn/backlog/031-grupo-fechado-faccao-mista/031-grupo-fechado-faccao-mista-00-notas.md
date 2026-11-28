# 031 — grupo-fechado-faccao-mista · Notas (backlog, sem spec)

**Mod:** TRL-DynamicSpawn
**Criado:** 2026-11-09
**Status:** só backlog, por decisão do usuário; será especificado depois dos itens 029, 027, 028 e 030.

## Pedido do usuário (2026-11-09)

- **Grupo nasce fechado:** só os membros listados para o grupo fazem parte dele; nenhum bot que nascer depois entra no grupo.
- **Membros sortidos por facção:** num grupo de PMC, cada membro pode ser BEAR ou USEC (sorteado).
- **Opção no painel web, por perfil:** "grupo sempre da mesma facção". Desligada (padrão) → membros sortidos; ligada → grupo inteiro de uma facção só, como hoje.

## Achados técnicos que motivaram o item (leitura de código, sem log em raid)

- O mod não define inimigo/aliado de propósito; só torna o Zryachiy agressivo (`ZryachiyAggressivenessPatch.cs`) e junta seguidores do próprio esquadrão ao líder (`DynamicSpawnManager.cs`, `AddMember`).
- A hostilidade entre PMCs vem do SPT (`references/spt-source/.../SPT_Data/configs/pmc.json`, `hostilitySettings`): BEAR × USEC 100% inimigos; BEAR × BEAR e USEC × USEC 85% de chance de inimigos.
- PMC é tipo "boss/follower" para o jogo (`BotSettingsRepoClass.cs:93-98`). Ao nascer, um PMC **sem marca de grupo** (bot solo do mod, sem `ShallBeGroup`) entra em qualquer grupo compatível que já exista na mesma `BotZone`; um esquadrão entra num grupo existente não cheio (`BotSpawner.cs:325-331`). Grupo criado por bot solo tem `TargetMembersCount = 0` e nunca fica cheio (`BotsGroup.cs:938-941`). Quem está no mesmo `BotsGroup` é aliado. Efeito provável: dois PMCs da mesma facção que o mod faz nascer na mesma zona viram o mesmo time.
- Alavanca do jogo para fechar um grupo: `BotsGroup.Lock()` (`BotsGroup.cs:350-353`); `BotZoneGroupsDictionary.TryGetValue` ignora grupos travados (`BotZoneGroupsDictionary.cs:66`). Hoje só o recurso de seguir jogador usa (`BotPlayerFollowData.cs:133`). Falta conferir outros efeitos de `Locked`.
- Grupo misto BEAR + USEC: falta confirmar como o jogo e o SPT tratam a hostilidade entre membros de lados diferentes no mesmo `BotsGroup`, e como os outros grupos enxergam cada membro (o `Side` do bot entra em `IsPlayerEnemy`, `BotsGroup.cs:379-393`).
- Ponto de encaixe: o estado de "grupo em formação" do item 029 diz quando o grupo terminou de se formar (momento de fechar).

## A investigar antes da spec

- Medir em raid, com log, quantas vezes grupos diferentes do mod caem no mesmo `BotsGroup`.
- Onde e como o SPT sorteia a chance de 85% (por bot, por grupo ou por raid) — parte cliente do SPT, fora do repositório.
- Efeitos colaterais de `Lock()` além do `TryGetValue`.
- Como gerar um esquadrão misto: os perfis são criados de uma vez por papel (`BotCreationDataClass.Create(role, ..., groupSize)`); um grupo misto exige perfis de dois papéis no mesmo `ShallBeGroupParams`.
