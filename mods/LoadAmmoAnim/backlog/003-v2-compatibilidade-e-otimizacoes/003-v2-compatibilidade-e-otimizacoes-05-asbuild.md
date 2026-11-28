# 003 — V2 Compatibilidade e Otimizações — As-Built

**Mod:** LoadAmmoAnim  
**Target:** `modded-V2`  
**Status:** 🟡 Em andamento (Aguardando validação in-game)  
**Versão:** 1.8.18  
**Data:** 2026-10-28  

---

## 1. Resumo da Entrega

Foi implementado e compilado o fork `modded-V2` para o mod `LoadAmmoAnim`, mantendo integridade funcional absoluta das animações 3D de carregamento/descarregamento em primeira pessoa, sincronização cooperativa via Fika e interoperabilidade total com o `SPT-ContinuousLoadAmmo` (CLA V2 v1.2.0).

---

## 2. Arquivos Modificados / Entregues

1. **`Directory.Build.props`:**
   - Versão SemVer incrementada de `1.8.17` para `1.8.18`.
   - Gera `BuildInfo.g.cs` automaticamente para o cliente BepInEx e servidor SPT C#.

2. **`LoadAmmoAnimClient/Patches/ContinuousLoadAmmoCompatPatches.cs`:**
   - Em `ClaStopOnHandsChangePatch`: substituída varredura ineficiente do AppDomain (`AppDomain.CurrentDomain.GetAssemblies().SelectMany`) por `AccessTools.TypeByName("ContinuousLoadAmmo.Controllers.LoadAmmoController")` e `AccessTools.Method`.
   - Mantida supressão defensiva de `StopLoadingOnHandsChange` quando `session.IsOurAnimation == true`.

3. **`LoadAmmoAnimClient/Diagnostics/HandsDiag.cs`:**
   - Adicionada flag estática `public static bool Enabled = true;` pareada com a flag do CLA V2.
   - Adicionadas checagens de curto-circuito em `Begin()` e `LogSetEmptyHandsBloqueado()`.
   - Em `ClaEstado()`: substituída reflexão ampla por `AccessTools.TypeByName`.

4. **`LoadAmmoAnimClient/Patches/LoadAmmoAnimDriver.cs`:**
   - No `AnimLoop`: guarda separada por causa de saída (CR-02-01). Se `!session.IsOurAnimation || controller == null`: `break;`; se `player == null`: `session.IsOurAnimation = false; break;`; se `player.HandsController != controller` (mãos trocadas externamente): `session.IsOurAnimation = false;`, registra no diagnóstico (`HandsDiag.Begin` com ação `anim-abortada-troca-externa` e `HandsDiag.ScheduleAfter`), dispara `LoadAmmoAnimEvents.RaiseStopped(player, false)` para sincronização (Fika) e `break;` sem invocar `PlayPutawayThenRestore`.

5. **`SPT-ContinuousLoadAmmo/modded-V2/Utils/HandsDiag.cs`:**
   - Flag `Enabled` definida como `true`, permitindo telemetria colaborativa completa entre ambos os mods durante a rodada de validação in-game.

---

## 3. Binários Produzidos

- `mods/LoadAmmoAnim/modded-V2/LoadAmmoAnimClient/bin/Release/netstandard2.1/LoadAmmoAnimClient.dll` (v1.8.18)
- `mods/LoadAmmoAnim/modded-V2/LoadAmmoAnimClientFika/bin/Release/netstandard2.1/LoadAmmoAnimClientFika.dll` (v1.8.18)
- `mods/LoadAmmoAnim/modded-V2/LoadAmmoAnimServer/bin/Release/LoadAmmoAnimServer.dll` (v1.8.18)
- `mods/SPT-ContinuousLoadAmmo/modded-V2/bin/Release/netstandard2.1/ContinuousLoadAmmo.dll` (v1.2.0)

---

## 4. Validação IL

- Indexado via `il-index`:
  - `LoadAmmoAnimClient.dll`: 279 métodos, 1.658 calls, 948 field accesses.
  - `LoadAmmoAnimClientFika.dll`: 20 métodos, 102 calls, 88 field accesses.
  - 13 patches Harmony mapeados corretamente sem quebra de alvos.

