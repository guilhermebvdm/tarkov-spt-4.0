# TRL-NoPunishment

Mod de servidor para **SPT 4.0.11–4.0.13** (`com.trl.nopunishment`, v`1.0.0`) que remove as punições aplicadas por `ClientLogCallbacks.HandleClientLog()` quando o cliente envia `"-1"` para `/singleplayer/log`.

## O que faz

- **Bloqueia `ClientLogCallbacks.HandleClientLog()`** via Harmony `Prefix` ([HandleClientLogPatch.cs](modded/Server/Patches/HandleClientLogPatch.cs)), impedindo o servidor de sobrescrever em memória:
  - `InsuranceConfig.ReturnChancePercent` (Prapor e Therapist para `10%`)
  - `BotConfig.MaxBotCap` (`default = 7`)
  - `BotConfig.Durability.BotDurabilities["assault"]` (`Armor.MaxDelta = 78`, `Weapon.LowestMax = 30`)
  - `PmcConfig.LootSettings.Backpack.TotalRubByLevel` (`20000`)
  - `PmcConfig.GameVersionWeight["unheard_edition"]` (`44`)
- **Observabilidade (sem alterar configs do servidor/SVM):**
  - [NoPunishmentMod.cs](modded/Server/NoPunishmentMod.cs) registra o snapshot do `InsuranceConfig` no boot e avisa caso mude em memória.
  - [RollForDeletePatch.cs](modded/Server/Patches/RollForDeletePatch.cs) registra em nível `Info` a chance aplicada, o número sorteado (`0..99`) e o resultado (`Keep`/`Delete`) de cada item no retorno do seguro.

## Build

```powershell
dotnet build mods/TRL-NoPunishment/modded/Server/TRL-NoPunishment.csproj -c Release
```

Artefato gerado em `mods/TRL-NoPunishment/modded/Server/bin/Release/net9.0/TRL-NoPunishment.dll`.

## Backlog

Consulte [backlog/mod-backlog.md](backlog/mod-backlog.md).
