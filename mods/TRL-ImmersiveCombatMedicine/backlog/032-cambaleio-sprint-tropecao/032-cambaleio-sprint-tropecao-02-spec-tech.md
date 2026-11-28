# 032 — Cambaleio, sprint, tropeção, mãos e atraso da arma · Spec Técnica

**Mod:** TRL-ImmersiveCombatMedicine
**Spec funcional:** [032-cambaleio-sprint-tropecao-01-spec.md](032-cambaleio-sprint-tropecao-01-spec.md)
**Ordem de implementação (PA-01-08):** 033 → 034 → 032. **Depende de:** [033 spec técnica rev. 2](../033-gatilhos-automaticos-concussao/033-gatilhos-automaticos-concussao-02-spec-tech.md) (medidor: `MoveLevel`, `ConcussionBotShock.Apply`) e [034 spec técnica](../034-esforco-agravante-subconcussao/034-esforco-agravante-subconcussao-02-spec-tech.md) (o agravante entra em `MoveLevel`; `PlayerGate.IsActive`)
**Criado:** 2026-11-11

> Fonte primária de verdade: [references/eft-decompiled/Assembly-CSharp/](../../../../references/eft-decompiled/Assembly-CSharp/), `references/fika-plugin` e o código do próprio mod (`modded-V5`, v1.18.2). **Protótipo:** valores provisórios; **entrega conjunta** com 031, 033 e 034 (um único build).

## 0. Evidência que sustenta as decisões

| Fato | Evidência |
|---|---|
| O comando humano chega em `axes[]`: `axes[0..1]` = movimento (`Player.Move(new Vector2(axes[0], axes[1]))`), `axes[2..3]` = giro principal (`Player.Rotate`), `axes[4..5]` = olhada livre (`Player.Look`), `axes[6]` = lean | [Class1728.cs:40-50](../../../../references/eft-decompiled/Assembly-CSharp/Class1728.cs#L40) |
| **O comando de andar é DIGITAL:** `IdleStateClass.Move` faz `direction.x = Math.Sign(direction.x); direction.y = Math.Sign(direction.y)` antes de usar (`MovementDirection = direction × 0,01`); `y` é "para frente" (`EnableSprint(… direction.y > 0.1f)`, `IsForwardInputDirection => InputDirection.y > 0`). Logo um desvio fracionário em `x` viraria um passo lateral inteiro | [IdleStateClass.cs:92-98](../../../../references/eft-decompiled/Assembly-CSharp/IdleStateClass.cs#L92); [Player.cs:24649](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L24649) |
| `Player.Move(Vector2 direction)` é `virtual` e **nenhuma subclasse de `Player` o sobrescreve** (os `override void Move` achados são de classes de estado de movimento e do FIKA `ObservedIdleStateClass`/`ObservedMountedState`, que não são alvo). Escreve `InputDirection = direction` e repassa a `CurrentManagedState.Move` | [Player.cs:25756-25764](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L25756); `ObservedIdleStateClass.cs:7`, `ObservedMountedState.cs:317` (FIKA) |
| O **peso/atraso da arma já existe no jogo**: `MotionEffector` (`ProceduralWeaponAnimation.MotionReact`) mede a velocidade de giro da câmera e a transforma em balanço da arma/mãos (`MouseProcessors`); a força vem de `SwayFactors` (Vector3), definida por `UpdateSwayFactors()` a partir do peso/ergonomia (`SWAY_STRENGTH_PER_KG`) × `IntensityByAiming`, com o eixo y × 0,3 em mira. **Mover `SwayFactors` não move a câmera** | [MotionEffector.cs:12,28,45,147-160](../../../../references/eft-decompiled/Assembly-CSharp/MotionEffector.cs#L147); [ProceduralWeaponAnimation.cs:222, 2237, 2245-2250](../../../../references/eft-decompiled/Assembly-CSharp/EFT.Animations/ProceduralWeaponAnimation.cs#L2245) |
| `_headRotationVec` (`SetHeadRotation`) gira a **câmera** (`CameraTransform.localRotation`), não a arma — por isso o balanço de cabeça do 029 usa esse ponto e o "deadzone" do TarkovIRL (que o reusa) **mexe no giro da câmera**; **não** serve para o atraso da arma deste item | [ProceduralWeaponAnimation.cs:1861, 1893, 1962, 2087](../../../../references/eft-decompiled/Assembly-CSharp/EFT.Animations/ProceduralWeaponAnimation.cs#L1893); `mods/TarkovIRL-SPT4.0-beta/Patch_SetHeadRotation.cs:54-58` |
| O balanço de mãos de "braços sem stamina" é `BreathEffector`: `StaminaLevel` (campo público `GClass848<float>`) alimenta `AmplitudeCurve`/`Delay`/`Hardness`; `GClass848<T>` (rótulo 4.1 `Compute`) guarda a função em `Func_0` e converte implicitamente para `T`; `Initialize(PlayerSpring)` cria o `StaminaLevel` com `Clamp(HandsStamina.NormalValue, EnergyLowerLimit=0,05, …)`; segurar a respiração reduz (`BreathIntensity = 0,15`) | [BreathEffector.cs:83, 126, 133-145, 169-215](../../../../references/eft-decompiled/Assembly-CSharp/EFT.Animations/BreathEffector.cs#L133); [GClass848-1.cs](../../../../references/eft-decompiled/Assembly-CSharp/GClass848-1.cs) |
| `Breath.Initialize(HandsContainer)` roda na criação do PWA; `Breath.Physical = Physical` é atribuído **depois** (`Player.cs:26669`; observados: `GClass2954.cs:558`) — por isso a identidade do dono só pode ser checada **na leitura** | [ProceduralWeaponAnimation.cs:1296](../../../../references/eft-decompiled/Assembly-CSharp/EFT.Animations/ProceduralWeaponAnimation.cs#L1296); [Player.cs:26669](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L26669) |
| O ICM já usa `Breath.TremorOn` (tremor dos braços feridos) e o reassert em `PhysicalConditionUpdated` | `ArmsAimPatches.cs:40-66`; `TraumaTremor.cs:90-92` |
| Corte de sprint do ICM: `CanSprintPatch` (Postfix do getter virtual `MovementContext.CanSprint`; `ObservedMovementContext` sobrescreve e fica de fora); sprint em curso se corta com `mc.EnableSprint(false)`; limite de velocidade por **causa** (`AddStateSpeedLimit`/`RemoveStateSpeedLimit`, min-composição). Causas em uso: **1000** (pernas), **1001** (ciclo de queda), **1002** (bot desorientado) ⇒ esta spec usa **1003** | `SpeedLimitPatches.cs:14-57`; [MovementContext.cs:1672, 1719](../../../../references/eft-decompiled/Assembly-CSharp/EFT/MovementContext.cs#L1672); `TraumaBotDaze.cs:14, 190-203`; `TraumaSpeedCap.cs:15` |
| Queda involuntária segura: `TraumaPose.CanForcePose(p, out blockedBy)` (no ar, estados de vault/salto/queda, BTR, escada via tarkin-ladders) e a execução `mc.IsInPronePose = true` com **readback** (se o `CanProne` recusar, fallback agachado + `MarkPronePending`). Hoje essa execução está acoplada ao motor de trauma (`ReportOneShotExecuted`, cooldown, `TraumaOneShotKind`) | `TraumaPose.cs:91-125, 168-256, 380-386` |
| Bot desorientado (028): `TraumaBotDaze.Begin(bot, now)` com fase 1 (sem reagir; anda-e-para por `bo.Mover.MovementPause`, `SprintPause`, `ShootData.BlockFor`, teto de velocidade) e fase 2 (mira pior que melhora); só em bots com `BotOwner` | `TraumaBotDaze.cs:52-205`; BotMover/`SprintPause`/`MovementPause` |
| Estados que suspendem o efeito: `EPlayerState` (`ClimbOver`, `ClimbUp`, `VaultingFallDown`, `VaultingLanding`, `Stationary`, `Jump`, `JumpLanding`), `MovementContext.IsStationaryWeaponInHands`, `Player.BtrState` | [EPlayerState.cs](../../../../references/eft-decompiled/Assembly-CSharp/EPlayerState.cs); [MovementContext.cs:1446](../../../../references/eft-decompiled/Assembly-CSharp/EFT/MovementContext.cs#L1446); [Player.cs:25413](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L25413) |
| Entradas do jogador: `Pose` (`EPlayerPose.Prone/Duck/Stand`), `PoseLevel`, `IsInPronePose`, `IsSprintEnabled`, `CurrentStateName` | [Player.cs:24575, 24591, 24609, 24651, 25173](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L24575) |

## 1. Estratégia

**Quatro peças independentes alimentadas por um único número, `ConcussionShockMeter.MoveLevel` (033; já inclui o agravante do 034, a dissipação dos últimos 5 s e a combinação de fontes).** Remédio de analgésico/morfina **não** reduz o `MoveLevel` (regra do 033). Cada peça liga/desliga no F12.

1. **Andar bêbado (desvio lateral + variação de velocidade).** O comando de andar é **digital** (PA-01-01), então o desvio é feito por **pulsos de strafe** modulados no tempo. Prefix em `Player.Move(ref Vector2 direction)` **só para o jogador local**, apenas com `|direction| ≥ 0,01` (sem comando, sem movimento; o giro `Rotate` nunca é tocado): a onda `W(t)` (soma de duas senoides, ≤ 0,5 Hz ⇒ ≤ ~1 troca de sinal por segundo) decide o sentido e o strafe liga quando `|W| ≥ θ`, `θ = sin((1 − f)·π/2)`, `f = clamp01(A / 0,7)`, `A = MaxLateral × nível × fatorPose`; então `direction.x = Clamp(direction.x + sinal(W), −1, 1)` (sem somar frações e sem normalizar). A fração do tempo com strafe fica ~`f` e o deslocamento lateral médio ~`A` do passo (diagonal a 45°: `f × 0,71`). A variação de velocidade usa um **limite de velocidade por causa 1003** (`AddStateSpeedLimit`), atualizado a ≤ 10 Hz entre `MaxSpeed × (1 − Var × nível × fatorPose)` e `MaxSpeed`.
2. **Sprint cortado.** `SprintCut` (histerese de 0,03) liga acima de `Sprint Cut Threshold`; o `CanSprintPatch` existente ganha **um** ramo para o `MovementContext` local e, na borda de subida, `mc.EnableSprint(false)` corta o sprint em curso. Volta quando o nível cruza o limiar para baixo.
3. **Tropeção.** A cada 3 s, com `nível ≥ Stumble Threshold`, intervalo mínimo desde o último e `CanForcePose` verdadeiro: sorteio de `Stumble Chance`. Executa `TraumaPose.StumbleDown(me)` (primitiva **nova**, sem o motor de trauma): `IsInPronePose = true` com readback e fallback agachado (reusa `MarkPronePending`), tira a mira. **Sem trava**: o jogador levanta normalmente. Guarda falhou ⇒ descarta com log (o próximo sorteio tenta de novo). **Guardas (PA-01-03):** descarta com log `ABSORB (ciclo 004)` se `TraumaFallCycleConsumer.IsCycleEngaged(me)` ou houver prone/queda pendente do jogador, e exige `now − TraumaPose.LastForcedFallAt(me) ≥ Stumble Min Interval` (marca comum `NoteForcedFall`, chamada também por `ExecuteFall`/`ExecuteProneOnce`).
4. **Mãos e arma (balanço).** Postfix em `BreathEffector.Initialize`: troca a função de `StaminaLevel` por `Min(original, cap)` com `cap = Lerp(1, 0,05, nível × HandsPercent)`, **só quando o `Breath.Physical` é o do jogador local** (checado na leitura). Não toca a stamina real; vale o **pior dos dois**; segurar a respiração segue reduzindo (vanilla).
5. **Peso e atraso da arma.** Prefix/Postfix em `MotionEffector.Process(float)` **só no `MotionReact` do jogador local**: multiplica `SwayFactors` por `1 + LagMax × Intensidade × nível × (ADS% se mirando)` durante o `Process` e **restaura** o valor original no Postfix (nunca acumula, não briga com o `UpdateSwayFactors` do jogo). A câmera e o giro do mouse **não mudam** (o jogo já move só a arma/mãos por esse caminho).
6. **Bots.** `ConcussionBotShock.Apply` (033) ⇒ `TraumaBotDaze.Begin(bot, now, fator)` (anda-e-para, sem sprint, mira pior — já é o "cambaleio" do 028) e, se `pico × multiplicador de bots ≥ Stumble Threshold`, **um** sorteio de tropeço por concussão: bot vai ao chão e fica **retido 2 s** (`BotLay`/`IsInPronePose` + `MovementPause`/`BlockFor` renovados) e depois é solto. Sem balanço de mãos nem peso de arma em bots. **Tecla de teste de bot:** alvo = bot sob a mira (raycast) ou o mais próximo ≤ 30 m. A retenção é solta por `ConcussionBotShock.TickAll`, chamado no **topo** do `Tick` (PA-01-02); a tecla de teste força o tropeço (`forceStumble`, chance 100%, mantendo limiar e guardas).
7. **Suspensão e fim.** Escada, arma fixa, vault e BTR suspendem as quatro peças do jogador (e removem o teto 1003 e o ramo de sprint) e voltam depois. Desmaio, caído (FIKA) e morte: `PlayerGate.IsActive` falso ⇒ tudo desfeito na hora (via `ResetState`). (O EFT 0.16.x **não** tem estado de nado: "nadando/água" saiu da lista — PA-01-06.)

*Descartado:* (a) `_headRotationVec` para o atraso (move a **câmera**, contradiz a spec funcional e é o jeito do TarkovIRL); (b) `Player.Look`/`Rotate` (alteram a visão); (c) escrever em `HandsStamina` (a spec funcional proíbe mexer na stamina real); (d) girar o **corpo** (§7 — desvio da spec funcional); (e) reusar o motor de one-shots de trauma para o tropeço (publicaria cooldown/estado de perna que não existe).

## 2. Pontos de patch

| Alvo | Tipo | Motivo |
|---|---|---|
| [`Player.Move(Vector2)`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L25756) (`virtual`, sem override em `Player`) | **Prefix** (`ref direction`) | Desvio lateral do jogador local |
| `MovementContext.CanSprint` getter (`CanSprintPatch` **existente**) | **Postfix** (1 ramo) | Corte de sprint do jogador local |
| [`BreathEffector.Initialize(PlayerSpring)`](../../../../references/eft-decompiled/Assembly-CSharp/EFT.Animations/BreathEffector.cs#L133) | **Postfix** | Embrulhar a função de `StaminaLevel` (balanço de mãos) |
| [`MotionEffector.Process(float)`](../../../../references/eft-decompiled/Assembly-CSharp/MotionEffector.cs#L147) | **Prefix + Postfix** | Peso/atraso da arma (`SwayFactors` temporário) |
| `ConcussionShockMeter.Tick` → `ConcussionEffort.Tick` → **`ConcussionMove.Tick`** → `ConcussionPrototype.Tick` (`Plugin.Update`) | Chamada | Estado, teto de velocidade, tropeço, teclas |

**AP-03:** `Player.Move` virtual **sem override em `Player`** (grep no dump e no FIKA); `MovementContext.CanSprint` é virtual com override do FIKA (`ObservedMovementContext`, só espelhos) — já auditado no `CanSprintPatch`; `BreathEffector.Initialize` e `MotionEffector.Process` são públicos não virtuais. **AP-02:** os quatro patches filtram o jogador local por identidade (`Player.IsYourPlayer`/`MotionReact`/`Breath.Physical` do local).

## 3. Novas propriedades F12 (BepInEx)

Seção **`16. Concussão (Movimento)`** — 19 `ConfigEntry`; **provisórios**; lidas por **cache** (`ConfigFile.SettingChanged` filtrado por seção, padrão de `ConcussionVisualCfg`).

| Nome (EN) | Tipo | Padrão | Faixa | Avançado | Tooltip (pt-BR) |
|---|---|---|---|---|---|
| `Movement Enabled` | bool | `true` | — | — | Liga o movimento da concussão (cambaleio, sprint, tropeção, mãos e arma). Desligado = só imagem e som. |
| `Stagger Enabled` | bool | `true` | — | — | Liga o andar bêbado (desvio lateral e variação de velocidade). |
| `Stagger Max Lateral Percent` | float | `30` | 0–60 | — | Desvio lateral médio máximo do andar (% do passo), feito por empurrões de lado intermitentes. |
| `Stagger Max Speed Variation Percent` | float | `15` | 0–40 | — | Variação máxima de velocidade (%). |
| `Stagger Wave Speed` | float | `0.5` | 0–1 | — | Velocidade das ondas do cambaleio (máx. ~1 variação por segundo). |
| `Sprint Cut Enabled` | bool | `true` | — | — | Bloqueia o sprint com choque acima do limiar. |
| `Sprint Cut Threshold` | float | `0.35` | 0–1 | — | Choque a partir do qual o sprint é bloqueado. 1 = nunca. |
| `Stumble Enabled` | bool | `true` | — | — | Choque grave pode derrubar o personagem (sem prendê-lo). |
| `Stumble Threshold` | float | `0.8` | 0–1 | — | Choque a partir do qual pode haver tropeção. 1 = nunca. |
| `Stumble Chance Percent` | float | `35` | 0–100 | — | Chance de tropeçar a cada 3 s acima do limiar. |
| `Stumble Min Interval Seconds` | float | `20` | 5–120 | — | Intervalo mínimo entre tropeções. |
| `Bot Ground Hold Seconds` | float | `2` | 0.5–10 | — | Tempo que o bot fica no chão depois de tropeçar. |
| `Crouch Factor` | float | `0.4` | 0–1 | — | Quanto do cambaleio resta agachado (deitado = 0). |
| `Hands Sway Enabled` | bool | `true` | — | — | Mãos e arma balançam como braços sem stamina (não gasta a stamina real). |
| `Hands Sway Percent` | float | `70` | 0–100 | — | Intensidade máxima do balanço das mãos (100 = braços sem stamina). |
| `Weapon Lag Enabled` | bool | `true` | — | — | A arma e as mãos ficam para trás ao girar a câmera (peso). A câmera não muda. |
| `Weapon Lag Percent` | float | `40` | 0–100 | — | Intensidade do atraso da arma. 0 = sem atraso. |
| `Weapon Lag Ads Percent` | float | `100` | 0–100 | — | Atraso ao mirar (ADS) em % do valor do quadril. 0 = sem atraso em ADS. |
| `Test Key Concuss Nearest Bot` | KeyboardShortcut | nenhuma | — | **sim** | Tecla de teste: aplica a concussão completa ao bot sob a mira (ou o mais próximo até 30 m). |

**Semântica (AP-05):** neutro = vanilla (`Movement Enabled=false` ou cada peça desligada). O multiplicador do atraso é `1 + LagMax × (Percent/100) × nível`, com `LagMax = 3` (constante provisória; calibrar). Os caches são lidos por quadro **só** como campos estáticos.

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `modded-V5/Patches/Trauma/ConcussionMove.cs` | CRIAR | Estado do movimento do jogador local: nível, pose, suspensão, onda, teto de velocidade 1003, corte de sprint, tropeço, teclas; `HandsStaminaCap()`, `LagMultiplier()` |
| `modded-V5/Patches/Trauma/ConcussionMovePatches.cs` | CRIAR | Prefix de `Player.Move`; Postfix de `BreathEffector.Initialize`; Prefix/Postfix de `MotionEffector.Process` |
| `modded-V5/Patches/Trauma/ConcussionMoveCfg.cs` | CRIAR | Cache dos 19 `ConfigEntry` da seção 16 (`Init(ConfigFile)`) |
| `modded-V5/Patches/Trauma/ConcussionBotShock.cs` (033) | MODIFICAR | Tropeço do bot (retenção de 2 s), `Tick` dos bots, tecla de teste de bot |
| `modded-V5/Patches/Trauma/TraumaPose.cs` | MODIFICAR | Nova `StumbleDown(Player)` (guardas + prone/readback + fallback), `IsOnLadder(Player)` extraído de `CanForcePose`, `BotStumbleDown(Player)` |
| `modded-V5/Patches/Trauma/TraumaBotDaze.cs` (028) | MODIFICAR | `Begin(bot, now, fator)` (fator multiplica as durações e a gravidade) |
| `modded-V5/Patches/Trauma/SpeedLimitPatches.cs` | MODIFICAR | `CanSprintPatch`: ramo do jogador local (`ConcussionMove.SprintCut`) **antes** do `return` antecipado |
| `modded-V5/Patches/Trauma/TraumaState.cs` / `TraumaPurge.cs` | MODIFICAR | `ResetAll` → `ConcussionMove.ResetAll()` (remove a causa 1003, limpa referências, solta bots); auditoria de resíduo |
| `modded-V5/TRLImmersiveCombatMedicinePlugin.cs` | MODIFICAR | 19 `ConfigEntry`; `ConcussionMove.Tick` após `ConcussionEffort.Tick`; tecla de teste de bot; versão |
| `PROPRIEDADES.md` | MODIFICAR | Seção 16 |

## 5. Stubs de código

```csharp
// modded-V5/Patches/Trauma/ConcussionMovePatches.cs
using System; using System.Reflection; using System.Runtime.CompilerServices;
using EFT; using EFT.Animations; using HarmonyLib; using UnityEngine;

namespace TRLImmersiveCombatMedicine.Trauma
{
    // --- 1. desvio lateral (jogador local) — ref: Player.cs:25756 (virtual, sem override em Player; AP-03)
    // O comando é DIGITAL (IdleStateClass.cs:92-98: Math.Sign por eixo) ⇒ pulsos de strafe, nunca fração (PA-01-01)
    [HarmonyPatch(typeof(Player), nameof(Player.Move))]
    internal static class ConcussionMovePatch
    {
        [HarmonyPrefix] static void Prefix(Player __instance, ref Vector2 direction)
        {
            if (!ConcussionMove.Active || !__instance.IsYourPlayer) return;                 // AP-02: bool estático no caminho quente
            if (direction.sqrMagnitude < 0.0001f) return;                                   // SEM comando, sem movimento (spec funcional)
            int s = ConcussionMove.StrafeSign(Time.time);                                   // -1 / 0 / +1 (liga quando |W| ≥ θ)
            if (s != 0) direction.x = Mathf.Clamp(direction.x + s, -1f, 1f);                // x = lateral, y = frente (Player.cs:24649); sem normalizar
        }
    }

    // --- 4. balanço das mãos: embrulha a função de StaminaLevel (ref: BreathEffector.cs:126,133-145; GClass848-1.cs: Func_0)
    [HarmonyPatch(typeof(BreathEffector), nameof(BreathEffector.Initialize))]
    internal static class ConcussionHandsPatch
    {
        private static FieldInfo _funcField;                                                // Func<float> do GClass848<float> (nome ofuscado: resolvido por TIPO)
        [HarmonyPostfix] static void Postfix(BreathEffector __instance)
        {
            try
            {
                object lvl = __instance.StaminaLevel;                                       // campo público (BreathEffector.cs:126)
                if (lvl == null) return;
                _funcField = _funcField ?? FindFuncField(lvl.GetType());                    // AP-09: por tipo Func<float>, com cache
                if (_funcField == null) { ConcussionMove.HandsUnavailable("campo Func<float> não resolvido"); return; }
                var orig = (Func<float>)_funcField.GetValue(lvl);
                if (orig == null) return;
                BreathEffector breath = __instance;
                _funcField.SetValue(lvl, (Func<float>)(() =>
                {
                    float v = orig();
                    return ConcussionMove.IsLocalBreath(breath) ? Mathf.Min(v, ConcussionMove.HandsStaminaCap()) : v;   // pior dos dois; dono checado NA LEITURA (Physical vem depois — Player.cs:26669)
                }));
            }
            catch (Exception ex) { ConcussionMove.HandsUnavailable(ex.Message); }
        }
        private static FieldInfo FindFuncField(Type t)
        { foreach (var f in AccessTools.GetDeclaredFields(t)) if (f.FieldType == typeof(Func<float>)) return f; return null; }
    }

    // --- 5. peso/atraso da arma: SwayFactors temporário (ref: MotionEffector.cs:28,147-160; PWA.cs:2245-2250)
    [HarmonyPatch(typeof(MotionEffector), nameof(MotionEffector.Process))]
    internal static class ConcussionLagPatch
    {
        private static Vector3 _saved; private static bool _applied;
        [HarmonyPrefix] static void Prefix(MotionEffector __instance)
        {
            _applied = false;
            if (!ConcussionMove.LagActive || !ReferenceEquals(__instance, ConcussionMove.LocalMotion)) return;   // só o MotionReact do jogador local
            _saved = __instance.SwayFactors;
            __instance.SwayFactors = _saved * ConcussionMove.LagMultiplier();               // 1 + LagMax × % × nível (× ADS%)
            _applied = true;
        }
        [HarmonyFinalizer] static void Finalizer(MotionEffector __instance)                 // sempre restaura (AP-07/08), mesmo com exceção
        { if (_applied) { __instance.SwayFactors = _saved; _applied = false; } }
    }
}
```

```csharp
// modded-V5/Patches/Trauma/ConcussionMove.cs (núcleo) — rev. 2 (review 01)
using EFT; using UnityEngine;

namespace TRLImmersiveCombatMedicine.Trauma
{
    internal static class ConcussionMove
    {
        internal const Player.ESpeedLimit PreferredCause = (Player.ESpeedLimit)1003;          // 1000/1001/1002 já usados; 1004 se 1003 tiver outro dono (PA-01-08)
        private static Player.ESpeedLimit _cause = PreferredCause;
        internal static bool Active, LagActive, SprintCut;                                    // lidos nos caminhos quentes
        internal static MotionEffector LocalMotion;                                           // = local.ProceduralWeaponAnimation.MotionReact
        internal static MovementContext LocalMc => _mc;                                       // usado pelo CanSprintPatch
        private static Player _me; private static MovementContext _mc; private static ProceduralWeaponAnimation _pwa;
        private static float _level, _poseFactor, _capNextAt, _nextRollAt, _lastLogAt, _ph1, _ph2, _fracOn, _lastStrafeAt;
        private static bool _capApplied, _handsBroken;

        internal static void Tick(float now, Player me)
        {
            ConcussionBotShock.TickAll(now);                                                  // PA-01-02: bots são soltos mesmo com o jogador desmaiado/desligado
            if (!ConcussionMoveCfg.Enabled || !TRLImmersiveCombatMedicinePlugin.ConfigMasterEnabled.Value || me == null || !PlayerGate.IsActive(me))
            { if (Active || LagActive || SprintCut || _capApplied || _me != null) ResetState(); return; }
            Bind(me);                                                                         // PA-01-04: TODO tick; re-resolve se o Player/PWA/MovementContext mudou
            float shock = ConcussionShockMeter.MoveLevel;                                     // 033 (inclui o agravante do 034 e a dissipação dos últimos 5 s)
            bool suspended = Suspended(me);
            _level = suspended ? 0f : shock;
            _poseFactor = me.IsInPronePose ? 0f : Mathf.Lerp(ConcussionMoveCfg.CrouchFactor, 1f, Mathf.Clamp01(me.PoseLevel));   // ref: Player.cs:24609,24591
            Active = ConcussionMoveCfg.StaggerEnabled && _level * _poseFactor > 0.001f;
            LagActive = ConcussionMoveCfg.LagEnabled && _level > 0.001f && LocalMotion != null;

            bool cut = ConcussionMoveCfg.SprintCutEnabled && _level >= (SprintCut ? ConcussionMoveCfg.SprintThreshold - 0.03f : ConcussionMoveCfg.SprintThreshold);   // histerese 0,03
            if (cut && !SprintCut) { _mc?.EnableSprint(false); TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Movimento] sprint bloqueado (nivel={_level:0.00})"); }
            if (!cut && SprintCut) TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo("[Movimento] sprint liberado");
            SprintCut = cut;

            UpdateSpeedCap(now);                                                              // causa própria, ≤ 10 Hz, Remove+Add (padrão TraumaBotDaze.ApplySpeedCap)
            TryStumble(now, me);                                                              // a cada 3 s: chance × limiar × intervalo × guardas
            if (ConcussionMoveCfg.KeyBotTest.IsDown() && GUIUtility.keyboardControl == 0) ConcussionBotShock.TestKey(me);
            if (_level > 0f && now - _lastLogAt >= 1f) LogSecond(now, me);
        }

        // ---- strafe digital (PA-01-01): W(t) soma de duas senoides ≤ 0,5 Hz; liga quando |W| ≥ θ ----
        internal static int StrafeSign(float t)
        {
            float f1 = Mathf.Lerp(0.1f, 0.5f, ConcussionMoveCfg.WaveSpeed), f2 = f1 * 0.37f;
            float w = 0.6f * Mathf.Sin(6.2831853f * f1 * t + _ph1) + 0.4f * Mathf.Sin(6.2831853f * f2 * t + _ph2);
            float A = ConcussionMoveCfg.MaxLateral / 100f * _level * _poseFactor;           // máx. 0,30
            float f = Mathf.Clamp01(A / 0.7f);                                              // fração do tempo com strafe (diagonal a 45° ⇒ lateral médio ≈ A)
            float theta = Mathf.Sin((1f - f) * 1.5707963f);
            bool on = f > 0f && Mathf.Abs(w) >= theta;
            _fracOn += ((on ? 1f : 0f) - _fracOn) * 0.02f;                                  // média móvel para o log (fracao-strafe)
            return on ? (w > 0f ? 1 : -1) : 0;
        }

        internal static float HandsStaminaCap()
            => !ConcussionMoveCfg.HandsEnabled || _handsBroken ? 1f : Mathf.Lerp(1f, 0.05f, Mathf.Clamp01(_level * ConcussionMoveCfg.HandsPercent / 100f));   // 0,05 = EnergyLowerLimit (BreathEffector.cs:83)
        internal static float LagMultiplier()
        {
            float p = ConcussionMoveCfg.LagPercent / 100f;
            if (_me != null && _me.HandsController != null && _me.HandsController.IsAiming) p *= ConcussionMoveCfg.LagAdsPercent / 100f;   // multiplicador adicional igual ao do quadril (§7)
            return 1f + 3f * p * _level;                                                      // LagMax = 3 (constante provisória)
        }
        internal static bool IsLocalBreath(BreathEffector b) => _me != null && ReferenceEquals(b.Physical, _me.Physical);

        private static bool Suspended(Player me)                                               // sem "nadando": o EFT 0.16.x não tem estado de nado (PA-01-06)
        {
            EPlayerState st = me.CurrentStateName;                                            // ref: Player.cs:25173
            return st == EPlayerState.ClimbOver || st == EPlayerState.ClimbUp || st == EPlayerState.VaultingFallDown || st == EPlayerState.VaultingLanding
                || st == EPlayerState.Stationary || me.MovementContext.IsStationaryWeaponInHands || me.BtrState != EPlayerBtrState.Outside || TraumaPose.IsOnLadder(me);
        }

        private static void TryStumble(float now, Player me)
        {
            if (!ConcussionMoveCfg.StumbleEnabled || _level < ConcussionMoveCfg.StumbleThreshold || now < _nextRollAt) return;
            _nextRollAt = now + 3f;
            if (TraumaFallCycleConsumer.IsCycleEngaged(me) || TraumaPose.HasPendingFall(me)) { TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo("[Movimento] tropeção ABSORB (ciclo 004/queda pendente)"); return; }   // PA-01-03
            if (now - TraumaPose.LastForcedFallAt(me) < ConcussionMoveCfg.StumbleMinInterval) return;                                                                                              // intervalo COMUM com as quedas das pernas
            bool roll = Random.value * 100f < ConcussionMoveCfg.StumbleChance;
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Movimento] sorteio de tropeção nivel={_level:0.00} chance={ConcussionMoveCfg.StumbleChance:0}% => {(roll ? "SIM" : "não")}");
            if (!roll) return;
            if (!TraumaPose.CanForcePose(me, out string blockedBy)) { TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Movimento] tropeção descartado ({blockedBy})"); return; }
            TraumaPose.StumbleDown(me);                                                       // prone + readback + fallback; chama NoteForcedFall; SEM trava, SEM motor de trauma
        }

        // teto de velocidade (variação): cap = MaxSpeed × (1 − Var × nível × fatorPose × (0,5 + 0,5·onda2)); Remove+Add a cada 0,1 s; remove quando nível ≈ 0 ou suspenso
        private static void UpdateSpeedCap(float now) { /* ref: MovementContext.cs:1672; antes do 1º Add: se SpeedLimits.ContainsKey(1003) de outro dono ⇒ aviso e _cause = 1004 (PA-01-08) */ }

        private static void Bind(Player me)                                                   // PA-01-04: barato, a cada Tick
        {
            if (ReferenceEquals(me, _me) && ReferenceEquals(me.ProceduralWeaponAnimation, _pwa) && ReferenceEquals(me.MovementContext, _mc)) return;
            _me = me; _pwa = me.ProceduralWeaponAnimation; _mc = me.MovementContext; LocalMotion = _pwa != null ? _pwa.MotionReact : null;
            _ph1 = Random.value * 6.28f; _ph2 = Random.value * 6.28f;
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Movimento] ligado ao jogador {me.ProfileId} (pwa={(_pwa != null)} motion={(LocalMotion != null)})");
        }

        internal static void HandsUnavailable(string why) { _handsBroken = true; TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning($"[Movimento] balanço das mãos indisponível: {why}"); }

        // PA-01-05: log por segundo (só com nível > 0)
        private static void LogSecond(float now, Player me)
        {
            _lastLogAt = now;
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Movimento] nivel={_level:0.00} pose={_poseFactor:0.00} fracao-strafe={_fracOn:0.00} lateral-medio={(_fracOn * 0.71f * 100f):0}% " +
                $"teto={(_capApplied ? "sim" : "não")} sprint-cut={SprintCut} mao-real={me.Physical.HandsStamina.NormalValue:0.00} mao-efetiva={me.ProceduralWeaponAnimation.Breath.StaminaLevel.Value:0.00} " +
                $"lag-mult={LagMultiplier():0.00} rot-vel={(LocalMotion != null ? LocalMotion.RotationVelocity.magnitude : 0f):0}°/s");
        }

        private static void ResetState()
        { Active = LagActive = SprintCut = false; /* RemoveStateSpeedLimit(_cause); */ _capApplied = false; LocalMotion = null; _me = null; _mc = null; _pwa = null; _fracOn = 0f; }
        internal static void ResetAll() { ResetState(); ConcussionBotShock.ResetAll(); _handsBroken = false; _cause = PreferredCause; }
    }
}
```

```csharp
// modded-V5/Patches/Trauma/SpeedLimitPatches.cs — ramo acrescentado ao CanSprintPatch (ANTES do 'return' antecipado do 028/003)
static void Postfix(MovementContext __instance, ref bool __result)
{
    if (!__result) return;
    if (ConcussionMove.SprintCut && ReferenceEquals(__instance, ConcussionMove.LocalMc)) { __result = false; return; }   // 032: só o MovementContext do jogador local
    if (!TraumaEngine.AnyLegsSprintGate && TraumaBotDaze.ActiveCount == 0) return;                                        // …restante inalterado
```

```csharp
// modded-V5/Patches/Trauma/TraumaPose.cs — primitivas novas (jogador e bot), SEM motor de trauma
internal static bool IsOnLadder(Player p) { ResolveLadderType(); return _ladderType != null && p.GetComponent(_ladderType) != null; }   // extraído de CanForcePose (mesmo corpo)

/// <summary>Tropeção do JOGADOR (032): mesma execução do ExecuteFall, sem ReportOneShotExecuted/cooldown/callback. Pode levantar depois.</summary>
internal static void StumbleDown(Player p)
{
    var mc = p.MovementContext; if (mc == null) return;
    if (p.HandsController is IFirearmHandsController fh) fh.SetAim(false);                    // a mira sai, como no vanilla ao mudar a pose
    if (mc.IsInPronePose) return;
    mc.IsInPronePose = true; NoteForcedFall(p); TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Movimento] tropeço {p.ProfileId}");
    if (!mc.IsInPronePose) { mc.SetPoseLevel(0f); MarkPronePending(p); }                      // readback: CanProne recusou ⇒ fallback agachado + nova tentativa de prone
}

// PA-01-03: marca comum das quedas forçadas (ExecuteFall, ExecuteProneOnce e StumbleDown chamam NoteForcedFall)
internal static void NoteForcedFall(Player p) { if (!(p is null)) _lastForcedFall[p] = Time.time; }
internal static float LastForcedFallAt(Player p) => p != null && _lastForcedFall.TryGetValue(p, out float t) ? t : -999f;
internal static bool HasPendingFall(Player p) => /* fila de adiados (_deferred) ou _pronePending do jogador */ false;

/// <summary>Tropeção do BOT (032): deita (BotLay/IsInPronePose) e devolve a hora de soltar; a retenção é do ConcussionBotShock.</summary>
internal static bool BotStumbleDown(Player bot)
{
    var bo = bot?.AIData?.BotOwner; if (bo == null || bot.MovementContext == null || !CanForcePose(bot, out _)) return false;
    if (bo.BotLay != null) bo.BotLay.IsLay = true; else bot.MovementContext.IsInPronePose = true;   // mesmo meio do BotProneDip (TraumaPose.cs:261-275)
    return true;
}
```

```csharp
// modded-V5/Patches/Trauma/ConcussionBotShock.cs (033) — acréscimos do 032
internal static void Apply(Player bot, float peak, float duration, EShockKind kind)
{
    bool forceStumble = kind == EShockKind.Test;                                                            // PA-01-02: o teste mostra o tropeço
    var bo = bot?.AIData?.BotOwner; if (bo == null || !bot.IsAI || bot.IsYourPlayer) return;                 // AP-02: só o host (BotOwner local)
    float f = Mathf.Clamp01(peak) * TRLImmersiveCombatMedicinePlugin.ConfigBotDazeIntensity.Value;           // multiplicador de bots (028)
    TraumaBotDaze.Begin(bot, Time.time, f);                                                                  // anda-e-para, sem sprint, mira pior — o "cambaleio" do 028
    if (!ConcussionMoveCfg.StumbleEnabled || f < ConcussionMoveCfg.StumbleThreshold) return;                  // 1 sorteio por concussão (não por 3 s)
    if ((!forceStumble && Random.value * 100f >= ConcussionMoveCfg.StumbleChance) || !TraumaPose.BotStumbleDown(bot)) return;
    _holds[bot.ProfileId] = new Hold { Bot = bot, ReleaseAt = Time.time + ConcussionMoveCfg.BotGroundHold };
    TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"[Movimento] bot {bot.ProfileId} tropeçou; retido {ConcussionMoveCfg.BotGroundHold:0.#}s");
}
internal static void TickAll(float now)                                                                      // PA-01-02: chamado no TOPO do Tick do jogador; poucos bots
{
    foreach (var h in _holds.Values) { /* MovementPause/ShootData.BlockFor renovados; re-aplica IsLay se o SAIN levantou; no prazo: IsLay=false / IsInPronePose=false e remove */ }
}
internal static void TestKey(Player me) { /* alvo = raycast da câmera (100 m) → GetAlivePlayerBridgeByCollider(..).iPlayer; senão o IsAI mais próximo ≤ 30 m; Apply(bot, 1f, 8f, EShockKind.Test) */ }
```

## 6. Fluxo de dados

```
NÍVEL ÚNICO: Meter.MoveLevel (033: fontes − fade final + agravante 034; analgésico/morfina NÃO reduzem)
        │   ConcussionMove.Tick (Plugin.Update: Meter ▶ Effort ▶ Move ▶ Prototype)
        ├─ Suspended(me)? (escada/arma fixa/vault/BTR/água) ─▶ nível 0, remove causa 1003, solta sprint
        │
        ├─▶ DESVIO:  Player.Move(Prefix) ─ direction.x += onda × MaxLateral × nível × pose × |direction|   (sem comando ⇒ nada)
        ├─▶ VELOCIDADE: AddStateSpeedLimit(causa 1003) a ≤ 10 Hz (min-composição com 1000/1001/1002 e o do jogo)
        ├─▶ SPRINT:  nível ≥ limiar ─▶ CanSprintPatch ⇒ false  +  mc.EnableSprint(false) na borda
        ├─▶ TROPEÇO: a cada 3 s: nível ≥ 0,8 ∧ intervalo ≥ 20 s ∧ sorteio 35 % ∧ CanForcePose ─▶ StumbleDown (prone, sem trava)
        ├─▶ MÃOS:    BreathEffector.StaminaLevel.Func = Min(original, Lerp(1; 0,05; nível × 70 %))  (só o Breath do jogador local; stamina real intacta)
        └─▶ ARMA:    MotionEffector.Process (Prefix/Finalizer) ─ SwayFactors × (1 + 3 × 40 % × nível [× ADS %]) ─▶ restaurado   (câmera intacta)

BOTS: 033 ConcussionBotShock.Apply ─▶ TraumaBotDaze.Begin(fator) [028]  +  sorteio único de tropeço ─▶ BotStumbleDown ─▶ retido 2 s ─▶ solto
DESMAIO / CAÍDO / MORTE: PlayerGate.IsActive falso ─▶ ResetState (causa 1003 removida, ramo de sprint desligado, mãos e atraso voltam ao normal)
```

## 7. Riscos e dependências

- **Peso da arma pelo `SwayFactors` (TODO calibrar).** O multiplicador `LagMax = 3` e o efeito em ADS (o vanilla já reduz o eixo y × 0,3 e `IntensityByAiming`) precisam de ajuste em jogo. **"ADS 100%" (decisão delegada ao assistente, 2026-11-11; PA-01-07):** o *multiplicador adicional* em mira é igual ao do quadril; a força **absoluta** em ADS continua menor que no quadril (o jogo já a reduz). Se o teste mostrar pouca dificuldade em ADS, o ajuste é `Weapon Lag Ads Percent` > 100 ou um `LagMax` por postura.
- **Giro do corpo — removido da spec funcional (decisão delegada pelo usuário, 2026-11-11; PA-01-07).** Qualquer variação do yaw muda para onde a câmera aponta (viola "a mira com o mouse nunca é alterada"); o efeito equivalente vem do desvio lateral.
- **Eixo e quantização de `Move` (resolvido, PA-01-01).** `x` = lateral e `y` = frente (`Player.cs:24649`; `IdleStateClass.cs:92-98`); o comando é digital (`Math.Sign`), então o desvio é feito por **pulsos de strafe** no tempo, nunca por fração. O log confirma o sentido e a fração do tempo.
- **Mãos: campo ofuscado.** `GClass848<float>.Func_0` é resolvido **por tipo** (`Func<float>`) e só uma vez; se falhar, `HandsUnavailable` registra aviso único e o balanço fica desligado (nunca erro por quadro). O dono do `Breath` é checado na **leitura** (`Physical` é atribuído depois do `Initialize`); `Initialize` pode ser chamado de novo por troca de arma — cada chamada cria um `StaminaLevel` novo e embrulha **uma** vez (sem aninhamento).
- **Teto de velocidade 1003 × recomputes do jogo.** O jogo recomputa limites (`UpdateSpeedLimitByHealth`); a causa própria + `Remove+Add` a 10 Hz (padrão 028/1002) evita brigar. Soma por mínimo com 1000/1001/1002: nunca acima do menor.
- **Tropeção × ações em andamento.** `StumbleDown` tira a mira e muda a pose como o vanilla; recarga/uso de item médico/saque seguem o que o jogo já faz ao mudar a pose. `CanForcePose` já descarta no ar, em vault, BTR e escada.
- **Bots × SAIN (dono da pose em combate).** A retenção de 2 s re-aplica `IsLay` a cada tick; o SAIN pode levantar o bot antes (teste 5 verifica). Nenhuma API do SAIN é alterada. A fase 1 do 028 já anda-e-para e bloqueia sprint/tiro.
- **Mods do mesmo escopo.** TarkovIRL (deadzone) e ActionPOV mexem na **câmera/cabeça**; este item mexe em `Move`, `SwayFactors` do `MotionReact` e `StaminaLevel` — somam sem conflito direto; o teste registra a convivência (critério de corner case).
- **FIKA.** O desvio e o tropeço são **movimento real** do jogador local (sincronizado pelo FIKA como qualquer movimento); `ObservedPlayer` não passa por `Player.Move` do ICM (filtro por `IsYourPlayer`). Nenhum pacote novo.
- **Desempenho.** Prefix de `Move` e `MotionEffector.Process` = comparação de bool/referência fora da concussão; `Process` roda por quadro **só** para o `MotionReact` local; atualizações de teto ≤ 10 Hz.

## 8. Checklist de implementação

- [x] `ConcussionMoveCfg.cs` (cache por `SettingChanged`) + 19 `ConfigEntry` da seção 16 + `PROPRIEDADES.md`.
- [x] `ConcussionMove.cs` (nível, pose, suspensão, onda, teto 1003, sprint com histerese, tropeço, logs) e `ConcussionMovePatches.cs` (`Move`, `BreathEffector.Initialize`, `MotionEffector.Process` com `Finalizer`).
- [x] `CanSprintPatch`: ramo do jogador local (`LocalMc`) antes do `return` antecipado.
- [x] `TraumaPose`: `IsOnLadder` (extraído, mesmo corpo), `StumbleDown`, `BotStumbleDown`.
- [x] `ConcussionBotShock`: `Apply` com `TraumaBotDaze.Begin(…, fator)`, tropeço do bot, `TickAll`, `TestKey`, `ResetAll`; `TraumaBotDaze.Begin(bot, now, fator)`.
- [x] `TraumaState.ResetAll`/`TraumaPurge` (remove a causa 1003, solta bots, `LocalMotion`/`LocalMc` nulos).
- [x] `Plugin.Update`: `ConcussionMove.Tick` após `ConcussionEffort.Tick`; `dotnet build -c Release` (0 erros/0 avisos); **um único build** com 031, 033 e 034.
- [ ] Teste 1 (andar bêbado): pulsos de strafe com lateral médio ≤ 30% do passo (log `fracao-strafe`/`lateral-medio`), ≤ ~1 troca/s, sem comando = parado, agachado 40%, deitado 0, ADS inalterado; sentido do desvio confere com o log.
- [ ] Teste 2 (sprint): bloqueio ≥ 0,35, corte do sprint em curso, volta ao cruzar para baixo.
- [ ] Teste 3 (mãos e arma): stamina real igual antes/depois; pior-dos-dois; respiração ajuda; grupamento de 10 tiros maior; **atraso**: câmera idêntica com o efeito, arma fica para trás ≤ ~0,5 s; ADS; dissipação.
- [ ] Teste 4 (tropeção): 30 sorteios ⇒ 6–15 quedas; intervalo mínimo **comum** com as quedas das pernas; levanta livre; guardas (vault, escada, BTR, ar, ciclo 004).
- [ ] Teste 5 (bots): tecla de teste (tropeço forçado); cambaleio (028) e tropeço retido 2 s, solto mesmo com o jogador desmaiado; SAIN não levanta antes; sem balanço de mãos.
- [ ] Teste 6 (estado/coop): sair da raid com o efeito (3×); host e cliente; o outro jogador vê o desvio e a queda sem teleporte; TarkovIRL/ActionPOV convivem.

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid: start hook + stop hooks idempotentes — AP-01 | ✅ | `ConcussionMove.ResetAll` em `TraumaState.ResetAll` (início e fim): remove a causa 1003, zera `Active/LagActive/SprintCut`, nula `LocalMotion/LocalMc`, solta retenções; o `Finalizer` do `MotionEffector.Process` sempre restaura `SwayFactors`; `TraumaPurge` audita. |
| 2 | Filtro MainPlayer/Fika em todo patch que reage a ação de player — AP-02 | ✅ | `Move` filtra `IsYourPlayer`; `MotionEffector.Process` compara com o `MotionReact` do local; `BreathEffector` checa `Physical` do local; `CanSprintPatch` compara o `MovementContext` do local; bots só no host (`BotOwner`). |
| 3 | Alvos ofuscados/virtuais por assinatura; TODOS os overrides auditados — AP-03 | ✅ | §2: `Player.Move` virtual sem override em `Player` (grep dump + FIKA: só estados de movimento); `CanSprint` já auditado (override do FIKA só em espelhos); `BreathEffector.Initialize`/`MotionEffector.Process` públicos não virtuais; `Func_0` do `GClass848` resolvido por **tipo**. |
| 4 | Mudança de estado via API canônica do EFT; side-effects mapeados — AP-04 | ✅ | Velocidade por `AddStateSpeedLimit` com causa própria (precedente 028); sprint por `EnableSprint(false)`; pose por `IsInPronePose` com readback (precedente `ExecuteFall`); stamina real **não** é escrita; `SwayFactors` é temporário e restaurado. |
| 5 | Estado entre raids: raid1→exit→raid2 e alt-F4/morte/MIA cobertos | ✅ | `ResetAll` + `Finalizer` + `PlayerGate` (desmaio/caído/morte ⇒ `ResetState`); alt-F4: N/A. |
| 6 | Semântica/defaults/faixas de cada ConfigEntry sem ambiguidade — AP-05 | ✅ | §3 (19 entradas; neutro = vanilla; `LagMax` constante documentada; interpretação do ADS explicada na §7). |
| 7 | Re-invocação de método patcheado tem reentry-guard — AP-07 | ✅ | `MotionEffector.Process` restaura em `Finalizer` e o `Prefix` zera `_applied`; `Player.Move` não é reinvocado pelo patch; `StumbleDown` só altera pose/estado e não chama `Move`. |
| 8 | Flags/caches de intercept validados contra o contexto atual — AP-08 | ✅ | `Active/LagActive/SprintCut` recalculados a cada `Tick`; dono do `Breath`/`MotionReact`/`MovementContext` por identidade na hora; suspensão reavaliada por quadro. |
| 9 | Todo patch-point reconfirmado no `.cs` do dump; "não existe" conferido no `types-index.json` — AP-09 | ✅ | Linhas lidas: `Class1728.cs:40-50`, `Player.cs:24575,24591,24609,24651,25173,25413,25756-25764,26669`, `MotionEffector.cs:12,28,45,147-160`, `ProceduralWeaponAnimation.cs:222,1296,1861,1893,2237,2245-2250`, `BreathEffector.cs:83,126,133-145,169-215`, `GClass848-1.cs`, `MovementContext.cs:1446,1672,1719`, `EPlayerState.cs`, `IdleStateClass.cs:92-98`, `Player.cs:24649`; mod: `SpeedLimitPatches.cs:14-57`, `TraumaPose.cs:91-125,168-256,261-275,380-386`, `TraumaBotDaze.cs:14,52-205`. Aliases só como rótulo (`GClass848`/`Compute`). Pendentes (TODO): calibração de `LagMax` e do strafe em jogo; `HasPendingFall` (fila de adiados do `TraumaPose`). |
| 10 | Skill EFT usada como lever confirmada não-inerte — AP-10 | N/A | Não usa skill do EFT como lever. |
| 11 | Pacote FIKA próprio — AP-11 | N/A | Nenhum pacote novo: o desvio e a queda são movimento real do jogador local (já sincronizado); mãos e arma são visuais locais (o teste registra se o outro jogador vê o balanço da arma). |

## Histórico

| Data | Evento |
|---|---|
| 2026-11-11 | Spec técnica criada via `/create-technical-spec` |
| 2026-11-11 | Revisão técnica 01 aplicada (8 pontos): desvio por **pulsos de strafe** (comando digital), bots soltos no topo do `Tick` e teste que força o tropeço, guarda do ciclo 004 e marca comum de quedas forçadas, `Bind` a cada `Tick`, logs por segundo especificados, "nadando" removido, ordem de implementação e causa 1004 de reserva. Decisões delegadas pelo usuário: giro do corpo removido da spec funcional; ADS = mesmo multiplicador do quadril |
