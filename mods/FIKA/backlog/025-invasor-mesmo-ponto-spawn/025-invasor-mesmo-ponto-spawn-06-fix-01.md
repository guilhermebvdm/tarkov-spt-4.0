# 025 — Fix 01 · A config "mesmo lugar" do host sobrescreve a escolha da invasão e o invasor cai no ponto do host
> **Nota 2026-11-17:** o fork `modded-V4-teste-sync` citado neste documento foi migrado inteiro para `modded-V4/` (Fika.Core 2.10.6) e pode ser apagado. Onde o texto diz `modded-V4-teste-sync`, leia `modded-V4`; frases como "não aplicado no `modded-V4`" descrevem o estado da época.

**Mod:** FIKA
**Fork:** `modded-V4-teste-sync` (2.10.4)
**Item raiz:** [025-invasor-mesmo-ponto-spawn-01-spec.md](025-invasor-mesmo-ponto-spawn-01-spec.md)
**Criado:** 2026-10-23
**Disparado por:** feedback in-raid — o convidado Sivan invadiu a raid do usuário e spawnou no mesmo ponto dele.

## Contexto

Log do convidado (`LogOutput (25).log`, raid `PSGLRM`): não aparece o `Using random spawn points!` que o cliente registra quando escolhe o próprio ponto (`Main/GameMode/ClientGameController.cs:178`). Ou seja, ele seguiu pelo caminho "spawn junto" e pediu o ponto ao host.

## Causa raiz

- O item 025 grava `PlayersSpawnPlace = DifferentPlaces` no momento de invadir (`UI/Custom/MainMenuUIScript.cs`, `RaidSettings` da invasão; `UI/Custom/MatchMakerUIScript.cs`, quando `isInvade`).
- Mais adiante, na criação do jogo, **todo cliente** busca a config da raid do host no servidor e sobrescreve o campo: `raidSettings.PlayersSpawnPlace = raidSettingsResponse.PlayersSpawnPlace;` (`Main/Patches/LocalGame/TarkovApplication_LocalGameCreator_Patch.cs`, bloco `if (!isServer)`). Com o host em "mesmo lugar", o invasor volta a pedir o ponto do host (`ClientGameController.CheckSpawnTogether`).
- Não existia flag global de "esta entrada é invasão"; o 025 só mexia na configuração da tela.

## Mudanças aplicadas

| Arquivo | Mudança |
|---|---|
| `modded-V4-teste-sync/Fika-Plugin/Fika.Core/Main/Utils/FikaBackendUtils.cs` | Nova flag `internal static bool IsInvasion`, zerada em `CleanUpVariables` junto com `IsReconnect` |
| `.../UI/Custom/MainMenuUIScript.cs` | Depois do `RaidJoin` aceito: `IsInvasion = information.Started && !isReconnect` (reconexão, do Fix 01 do item 010, não é invasão) |
| `.../UI/Custom/MatchMakerUIScript.cs` | `IsInvasion = isInvade` antes do `JoinMatch` (pré-raid normal = false) |
| `.../Main/Patches/LocalGame/TarkovApplication_LocalGameCreator_Patch.cs` | Se `IsInvasion`, mantém `DifferentPlaces` e loga `[Item025-Fix01] Invasão: mantendo spawn em lugar diferente (host usa ...)`; senão, segue a config do host como antes |
| `.../Fika.Core/FikaPlugin.cs`, `Fika.Core.csproj` | 2.10.3 → 2.10.4 (junto com o [Fix 01 do item 030](../030-resposta-definitiva-host-espera-passiva/030-resposta-definitiva-host-espera-passiva-06-fix-01.md)) |

**Build:** `Fika.Core.dll` 2.10.4, 0 erros (2026-10-23 22:13), cópia em `mods/FIKA/builds/fork-teste-sync-2.10.4/`.

## Checklist de validação (obrigatório antes de marcar o fix como entregue)

- [x] Compila via `/compile-mod` sem erros
- [ ] **In-raid:** invadir pela lista de jogadores online, com a raid do host em "mesmo lugar" → log do convidado com `[Item025-Fix01] Invasão: mantendo spawn ...` e `Using random spawn points!`; spawn longe do host
- [ ] **In-raid:** o mesmo pelo MatchMaker
- [ ] **In-raid:** join normal de pré-raid em "mesmo lugar" continua spawnando junto (sem o log `[Item025-Fix01]`)
- [ ] **In-raid:** reconexão (Fix 01 do item 010) não é tratada como invasão (volta onde caiu)
- [ ] **raid1 → exit → raid2:** a flag não vaza: raid 2 hospedada ou em pré-raid sem `[Item025-Fix01]`
- [ ] **alt-F4 / morte / MIA:** sem efeito na flag (zerada no fim da raid)
- [ ] Memória do mod atualizada (`/update-memory`) com a lição do fix

## Histórico

| Data | Evento |
|---|---|
| 2026-10-23 | Fix criado e aplicado no fork `modded-V4-teste-sync` (2.10.4) |
