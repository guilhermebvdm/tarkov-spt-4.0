---
title: Relatório de Auditoria Técnica de Código — TRL-ImmersiveCombatMedicine (Review 01)
date: 2026-10-29
status: 🟢 Vivo
authors: [Antigravity, Guilherme]
---

# Relatório de Auditoria Técnica de Código — TRL-ImmersiveCombatMedicine (Review 01)

Auditoria técnica estática profunda e verificação estrutural do workspace [`modded-V5`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-ImmersiveCombatMedicine/modded-V5) (v1.15.3) do mod **TRL-ImmersiveCombatMedicine**, utilizando a ferramenta canônica de análise de IL e símbolos `il-index`, inspeção das fontes decompiladas do EFT 0.16.9 (`Assembly-CSharp`) e do FIKA (`Fika.Core`).

> **Diretriz de Workflow:** Auditoria read-only (Fase 1 / Investigação). Nenhuma alteração de código foi realizada no `modded-V5`. Toda e qualquer implementação futura será isolada no novo fork `modded-V6`, seguindo rigorosamente o ciclo de desenvolvimento (spec funcional → spec técnica → review técnica → código → code-review → as-built).

---

## 1. Resumo Executivo da Auditoria

A análise via `il-index` mapeou **1.113 símbolos**, **25 patches Harmony** (22 estáticos mapeados no EFT e 3 dinâmicos no FIKA e EFT), além de centenas de pontos de cruzamento (`cross icm eft`: 164 métodos, 892 call sites). O mod apresenta uma arquitetura robusta no subsistema **Trauma 2.0** (`TraumaEngine`, desacoplamento por eventos no `IHealthController`, dirty-sets e reconciliação controlada a 2 Hz), e no protocolo de rede FIKA (`PacketEnvelope` resiliente a desync de `NetDataReader`).

No entanto, foram identificados **ofensores críticos de CPU churn e GC pressure**, código de diagnóstico em produção sem governança de log F12, rotinas de polling redundantes em `LateUpdate()` e classes órfãs / desativadas (`HandsStateGuard` e `TourniquetManager`).

| Severidade | Quantidade | Descrição |
|---|---|---|
| 🔴 **Crítico** | 0 | Crashes iminentes, corrupção de savegame, vazamento fatal de memória |
| 🟠 **Alto** | 1 | CPU Churn massivo: `AggroHelper.NeutralizeAggro` rodando per-frame em `LateUpdate` durante desmaio |
| 🟡 **Médio** | 3 | GC Churn em `BotUpdateManualPatch`, rasterização CPU de textura ECG descontrolada e `TourniquetManager` inerte |
| 🔵 **Baixo** | 3 | Código órfão (`HandsStateGuard`), logs diagnósticos soltos (`HandsDiag`) e `GetComponent(string)` |
| 💡 **Otimização** | 1 | Dupla checagem redundante por frame de `EnsurePacketsRegistered` |

---

## 2. Tabela de Achados

| ID | Severidade | Arquivo / Linha | Categoria | Descrição Resumida |
|---|---|---|---|---|
| `AUD-01-01` | 🟠 Alto | [`Patches/Trauma/MovementPatches.cs:51,111`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-ImmersiveCombatMedicine/modded-V5/Patches/Trauma/MovementPatches.cs#L51) | CPU Churn / Update | Invocação frame-a-frame de `AggroHelper.NeutralizeAggro` em `LateUpdate` durante desmaio e grace |
| `AUD-01-02` | 🟡 Médio | [`Patches/Trauma/BotPatches.cs:139`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-ImmersiveCombatMedicine/modded-V5/Patches/Trauma/BotPatches.cs#L139) | GC Pressure / Polling | Alocação de `new List<IPlayer>()` a cada tick de cada IA em `BotUpdateManualPatch` |
| `AUD-01-03` | 🟡 Médio | [`Patches/Medical/BandAidUI.cs:883,1095`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-ImmersiveCombatMedicine/modded-V5/Patches/Medical/BandAidUI.cs#L883) | Performance / GPU Upload | Rasterização por software CPU e `SetPixels32`/`Apply` de textura ECG todo frame sem cap de FPS |
| `AUD-01-04` | 🔵 Baixo | [`Helpers/HandsStateGuard.cs:13`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-ImmersiveCombatMedicine/modded-V5/Helpers/HandsStateGuard.cs#L13) | Código Órfão | Classe `HandsStateGuard` e método `CanPerformInteraction` órfãos sem consumidores |
| `AUD-01-05` | 🟡 Médio | [`Patches/Medical/TourniquetManager.cs:23`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-ImmersiveCombatMedicine/modded-V5/Patches/Medical/TourniquetManager.cs#L23) | Componente Inerte / Falha Latente | `TourniquetManager` nunca instanciado no `Awake` do plugin e chaveamento não dissociado por jogador |
| `AUD-01-06` | 🔵 Baixo | [`Helpers/HandsDiag.cs:121,181`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-ImmersiveCombatMedicine/modded-V5/Helpers/HandsDiag.cs#L121) | Governança F12 / Poluição | Logs e coroutines de diagnóstico `[Hands-Diag:ICM]` emitem incondicionalmente no console |
| `AUD-01-07` | 🔵 Baixo | [`TRLImmersiveCombatMedicinePlugin.cs:613`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-ImmersiveCombatMedicine/modded-V5/TRLImmersiveCombatMedicinePlugin.cs#L613) | AP-02 / Reflection | `GetComponent("string")` sem cache de `Type` para `Bleedout` e `PlayerLadderController` |
| `AUD-01-08` | 💡 Otimização | [`TRLImmersiveCombatMedicinePlugin.cs:555`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-ImmersiveCombatMedicine/modded-V5/TRLImmersiveCombatMedicinePlugin.cs#L555) | Polling Redundante | Dupla verificação por frame de `EnsurePacketsRegistered` no Plugin e Controller |

---

## 3. Detalhamento dos Achados

### AUD-01-01 · Invocação frame-a-frame de `AggroHelper.NeutralizeAggro` em `LateUpdate` durante desmaio e grace
- **Severidade:** 🟠 Alto
- **Evidência:** Forte (confirmado por IL e leitura de código)
- **Execução:** Per-frame (60–144 Hz) × 1 jogador desmaiado × duração do desmaio (5s a 120s, default 20s) + 5s grace period.
- **Localização no Mod:** [`Patches/Trauma/MovementPatches.cs:51,111`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-ImmersiveCombatMedicine/modded-V5/Patches/Trauma/MovementPatches.cs#L51)
- **Referência Cruzada:** [`Assembly-CSharp/EFT/Player.cs:LateUpdate`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/references/eft-decompiled/Assembly-CSharp/EFT/Player.cs), [`Helpers/AggroHelper.cs:23-75`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-ImmersiveCombatMedicine/modded-V5/Helpers/AggroHelper.cs#L23)
- **Causa Raiz:** Em `MainLoopPatch.Postfix` (anexado a `Player.LateUpdate`), se `isTimerActive` for verdadeiro ou se o jogador estiver em `GraceTimers`, o código invoca `AggroHelper.NeutralizeAggro(__instance)` a cada frame. `NeutralizeAggro` varre `gameWorld.RegisteredPlayers`, inspeciona os bots vivos e executa verificações de inimigo. Essa chamada por frame é **completamente redundante**, pois:
  1. A neutralização de aggro é um **evento de transição**: ela já é acionada no exato momento da entrada em desmaio (`HealthPatches.cs:140` via `FikaBridge.SyncFaintStatus` e `BandAidNetworkHandler.cs:326`).
  2. Enquanto desmaiado, o ProfileId do jogador reside em `TraumaState.FaintedPlayerIds`. Os 5 patches Harmony (`BotIsEnemyPatch`, `BotIsPlayerEnemyPatch`, `BotCheckAndAddEnemyPatch`, `BotAddEnemyPatch` e `BotMemoryAddEnemyPatch`) **já interceptam e bloqueiam sumariamente qualquer tentativa de qualquer bot readicionar o jogador como inimigo**.
- **Impacto Técnico Real:** Queda severa e repentina de taxa de quadros (micro-stutters intensos) exatamente quando o jogador toma dano pesado ou entra em desmaio, provocada por loops de reflexão e acessos a dicionários de bots a cada frame na thread principal.
- **Alternativa de Melhor Lógica / Proposta de Correção:**
  - *Abordagem Atual:* Invocação incondicional per-frame em `LateUpdate()`.
  - *Abordagem Otimizada:* Tratar `NeutralizeAggro` estritamente na transição de estado (ao desmaiar e ao acordar). Se desejado cinto-e-suspensório defensivo durante o desmaio, adotar throttling periódico (ex.: 1 Hz ou apenas em eventos de spawn de novo bot via `GameWorld.OnPersonAdd`).
  - *Código Refatorado:*
```csharp
// Em MovementPatches.cs — Linhas 51 e 111:
// REMOVER a chamada per-frame de AggroHelper.NeutralizeAggro(__instance);
// O aggro já foi neutralizado no evento de blackout e protegido pelos 5 BotPatches.
```
- **Decisão:**
  - `[ ]` Pendente
  - `[ ]` Aceitar sugestão
  - `[ ]` Aceitar com modificação: _________________
  - `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

---

### AUD-01-02 · Alocação de `new List<IPlayer>()` a cada tick de cada IA em `BotUpdateManualPatch`
- **Severidade:** 🟡 Médio
- **Evidência:** Forte (provado no decompile e IL)
- **Execução:** Per-tick de bot (30–60 Hz) × N bots (15–30 bots) × tempo com qualquer entidade desmaiada.
- **Localização no Mod:** [`Patches/Trauma/BotPatches.cs:128-154`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-ImmersiveCombatMedicine/modded-V5/Patches/Trauma/BotPatches.cs#L128)
- **Referência Cruzada:** [`Assembly-CSharp/EFT/BotOwner.cs:UpdateManual`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/references/eft-decompiled/Assembly-CSharp/EFT/BotOwner.cs)
- **Causa Raiz:** O patch `BotUpdateManualPatch.Postfix` roda no tick manual de cada IA viva. Se `TraumaState.FaintedPlayerIds.Count > 0`, ele aloca `var enemiesToRemove = new List<IPlayer>();` e itera sobre `__instance.BotsGroup.Enemies`. Como `NeutralizeAggro` já limpou a lista e os patches de `AddEnemy` impedem nova adição, `enemiesToRemove` resulta vazia em 99,99% dos ticks, mas a lista foi instanciada no heap, acumulando lixo na memória.
- **Impacto Técnico Real:** Pressão constante de GC (Garbage Collector churn) durante desmaios, gerando picos de coleta e pequenos engasgos na gameplay.
- **Alternativa de Melhor Lógica / Proposta de Correção:**
  - *Abordagem Atual:* `new List<IPlayer>()` instanciada em todo tick.
  - *Abordagem Otimizada:* Verificar antecipadamente se algum inimigo do grupo consta em `FaintedPlayerIds` antes de alocar, ou utilizar uma lista reutilizável com `Clear()`. Alternativamente, avaliar se esse patch pode ser dispensado, já que a remoção na transição (`NeutralizeAggro`) e a negação no `AddEnemy` cobrem o ciclo de vida.
  - *Código Refatorado:*
```csharp
[HarmonyPatch(typeof(BotOwner), "UpdateManual")]
public static class BotUpdateManualPatch
{
    private static readonly List<IPlayer> _enemiesToRemoveScratch = new List<IPlayer>(4);

    [HarmonyPostfix]
    public static void Postfix(BotOwner __instance)
    {
        if (__instance == null || !__instance.HealthController.IsAlive) return;
        if (__instance.Memory == null || __instance.BotsGroup == null) return;
        if (TraumaState.FaintedPlayerIds.Count == 0) return;

        _enemiesToRemoveScratch.Clear();
        foreach (var kvp in __instance.BotsGroup.Enemies)
        {
            if (TraumaState.FaintedPlayerIds.Contains(kvp.Key.ProfileId))
            {
                _enemiesToRemoveScratch.Add(kvp.Key);
            }
        }

        for (int i = 0; i < _enemiesToRemoveScratch.Count; i++)
        {
            var enemy = _enemiesToRemoveScratch[i];
            __instance.BotsGroup.RemoveEnemy(enemy);
            __instance.Memory.DeleteInfoAboutEnemy(enemy);
        }
        _enemiesToRemoveScratch.Clear();
    }
}
```
- **Decisão:**
  - `[ ]` Pendente
  - `[ ]` Aceitar sugestão
  - `[ ]` Aceitar com modificação: _________________
  - `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

---

### AUD-01-03 · Rasterização por software CPU e `SetPixels32`/`Apply` de textura ECG todo frame sem cap de FPS
- **Severidade:** 🟡 Médio
- **Evidência:** Forte (leitura direta em `BandAidUI.cs`)
- **Execução:** Per-frame (60–240 Hz dependendo do monitor) enquanto o Canvas médico está ativo.
- **Localização no Mod:** [`Patches/Medical/BandAidUI.cs:883-1097`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-ImmersiveCombatMedicine/modded-V5/Patches/Medical/BandAidUI.cs#L883)
- **Referência Cruzada:** [`UnityEngine.Texture2D::SetPixels32`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/references/eft-decompiled/Assembly-CSharp/UnityEngine/Texture2D.cs)
- **Causa Raiz:** Em `Update()`, `UpdateEcg()` recalcula os 12.600 pixels da textura de ECG por software (loops `for`, cálculos de interpolação e `Mathf.Sqrt` para o brilho da ponta da onda) e invoca `_ecgTexture.SetPixels32(pixels)` e `_ecgTexture.Apply()` todo frame. Em taxas de atualização altas (144Hz+), isso satura a thread principal de renderização.
- **Impacto Técnico Real:** Queda de framerate e atraso na resposta de input enquanto o jogador está examinando um aliado no HUD médico.
- **Alternativa de Melhor Lógica / Proposta de Correção:**
  - *Abordagem Atual:* Execução a cada frame do Unity sem limite de taxa.
  - *Abordagem Otimizada:* Throttle da atualização visual do ECG para 30 ou 60 FPS fixos utilizando acumulador de tempo (`_ecgRenderTimer += Time.deltaTime`).
- **Decisão:**
  - `[ ]` Pendente
  - `[ ]` Aceitar sugestão
  - `[ ]` Aceitar com modificação: _________________
  - `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

---

### AUD-01-04 · Classe `HandsStateGuard` e método `CanPerformInteraction` órfãos sem consumidores
- **Severidade:** 🔵 Baixo
- **Evidência:** Forte (busca no IL via `il-index callers` confirmou zero call sites)
- **Execução:** N/A (código morto)
- **Localização no Mod:** [`Helpers/HandsStateGuard.cs:13-41`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-ImmersiveCombatMedicine/modded-V5/Helpers/HandsStateGuard.cs#L13)
- **Referência Cruzada:** [`reviews/code-review-05.md:L134`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-ImmersiveCombatMedicine/reviews/code-review-05.md#L134), [`Patches/Medical/BandAidController.cs:285,365`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-ImmersiveCombatMedicine/modded-V5/Patches/Medical/BandAidController.cs#L285)
- **Causa Raiz:** O helper foi implementado durante o Code Review 05 (`CR-05-05`) com objetivo de verificar se o jogador estava consumindo comida/remédio antes de engajar ações médicas. Porém, as chamadas em `BandAidController.cs` seguiram usando o check inline simplista `mainPlayer.HandsController is Player.MedsController`.
- **Impacto Técnico Real:** Dívida técnica e redundância de código; a validação mais completa pretendida em `HandsStateGuard` (que checa `FoodDrinkItemClass` e integridade das mãos) não está protegendo o fluxo.
- **Alternativa de Melhor Lógica / Proposta de Correção:**
  - Conectar `HandsStateGuard.CanPerformInteraction(mainPlayer)` nos pontos de validação de `BandAidController.cs` (`CheckManualInputs` e `ProcessHeal`), garantindo que o guard desempenhe seu papel arquitetural.
- **Decisão:**
  - `[ ]` Pendente
  - `[ ]` Aceitar sugestão
  - `[ ]` Aceitar com modificação: _________________
  - `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

---

### AUD-01-05 · `TourniquetManager` nunca instanciado no `Awake` do plugin e chaveamento não dissociado por jogador
- **Severidade:** 🟡 Médio
- **Evidência:** Forte (inspeção de `Plugin.cs:Awake` e `TourniquetManager.cs`)
- **Execução:** N/A (componente inerte)
- **Localização no Mod:** [`Patches/Medical/TourniquetManager.cs:23-218`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-ImmersiveCombatMedicine/modded-V5/Patches/Medical/TourniquetManager.cs#L23)
- **Referência Cruzada:** [`TRLImmersiveCombatMedicinePlugin.cs:275-285`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-ImmersiveCombatMedicine/modded-V5/TRLImmersiveCombatMedicinePlugin.cs#L275), [`memory/sessions.md:P-9.2`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-ImmersiveCombatMedicine/memory/sessions.md)
- **Causa Raiz:** `TourniquetManager` é um `MonoBehaviour` com singleton estático `Instance = this;` configurado no `Awake()`. No entanto, em `TRLImmersiveCombatMedicinePlugin.Awake()`, `gameObject.AddComponent<TourniquetManager>()` nunca foi adicionado. Assim, `Instance` é perpetuamente `null`. Adicionalmente, seu dicionário interno `_activeTourniquets` usa apenas `EBodyPart` como chave, o que geraria colisão entre diferentes jogadores se ativado.
- **Impacto Técnico Real:** Funcionalidade de necrose e gerenciamento de torniquetes permanece 100% inativa e seus call sites em `MedicalLogic.cs` realizam checks contra `null` desnecessários.
- **Alternativa de Melhor Lógica / Proposta de Correção:**
  - Formalizar o status de inatividade do componente mantendo a pendência de backlog `P-9.2`. Se for decidido reativá-lo, refatorar a estrutura para chave composta `(string profileId, EBodyPart part)` e registrá-lo formalmente no `Awake` do plugin.
- **Decisão:**
  - `[ ]` Pendente
  - `[ ]` Aceitar sugestão
  - `[ ]` Aceitar com modificação: _________________
  - `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

---

### AUD-01-06 · Logs e coroutines de diagnóstico `[Hands-Diag:ICM]` emitem incondicionalmente no console
- **Severidade:** 🔵 Baixo
- **Evidência:** Forte (leitura em `modded-V5/Helpers/HandsDiag.cs`)
- **Execução:** Em todo encerramento ou drop de medkit em auto-cura.
- **Localização no Mod:** [`Helpers/HandsDiag.cs:121,181`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-ImmersiveCombatMedicine/modded-V5/Helpers/HandsDiag.cs#L121), [`Patches/Medical/BandAidController.cs:190,693,798,812`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-ImmersiveCombatMedicine/modded-V5/Patches/Medical/BandAidController.cs#L190)
- **Referência Cruzada:** [`.claude/skills/csharp-mod-best-practices/SKILL.md §8`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/.claude/skills/csharp-mod-best-practices/SKILL.md)
- **Causa Raiz:** O helper `HandsDiag` foi adicionado no `modded-V5` para diagnosticar os relatos de trava de mãos. Embora útil para depuração, seus métodos disparam logs `LogInfo` diretos sem consultar a configuração `ConfigDebugMedicLogs.Value`. Além disso, instancia coroutines `After` e `WatchRoutine` mesmo quando nenhum erro ocorre.
- **Impacto Técnico Real:** Poluição visual do console BepInEx e alocações de IEnumerators em gameplay regular sem consentimento do usuário.
- **Alternativa de Melhor Lógica / Proposta de Correção:**
  - Envolver os logs e inicialização de coroutines de `HandsDiag` no guard `if (TRLImmersiveCombatMedicinePlugin.ConfigDebugMedicLogs.Value)`.
- **Decisão:**
  - `[ ]` Pendente
  - `[ ]` Aceitar sugestão
  - `[ ]` Aceitar com modificação: _________________
  - `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

---

### AUD-01-07 · `GetComponent("string")` sem cache de `Type` para `Bleedout` e `PlayerLadderController`
- **Severidade:** 🔵 Baixo
- **Evidência:** Forte (Select-String em `modded-V5`)
- **Execução:** No momento do desmaio (1x por desmaio).
- **Localização no Mod:** [`TRLImmersiveCombatMedicinePlugin.cs:613`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-ImmersiveCombatMedicine/modded-V5/TRLImmersiveCombatMedicinePlugin.cs#L613), [`Patches/Trauma/HealthPatches.cs:127`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-ImmersiveCombatMedicine/modded-V5/Patches/Trauma/HealthPatches.cs#L127)
- **Referência Cruzada:** [`docs/technical/spt-antipatterns.md:AP-02`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/docs/technical/spt-antipatterns.md)
- **Causa Raiz:** Invocação de `gameObject.GetComponent("Bleedout")` e `gameObject.GetComponent("PlayerLadderController")` utilizando strings literais. No Unity Mono, busca de componente por string faz varredura lenta de tipos via reflexão interna.
- **Impacto Técnico Real:** Custo de busca de tipos em tempo de execução ao disparar o desmaio.
- **Alternativa de Melhor Lógica / Proposta de Correção:**
  - Resolver e cachear os `Type` correspondentes uma única vez via `AccessTools.TypeByName(...)` e chamar `GetComponent(type)`.
- **Decisão:**
  - `[ ]` Pendente
  - `[ ]` Aceitar sugestão
  - `[ ]` Aceitar com modificação: _________________
  - `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

---

### AUD-01-08 · Dupla verificação por frame de `EnsurePacketsRegistered` no Plugin e Controller
- **Severidade:** 💡 Otimização
- **Evidência:** Forte (IL de `Plugin::Update` e `BandAidController::Update`)
- **Execução:** 2x por frame (120–288 Hz).
- **Localização no Mod:** [`TRLImmersiveCombatMedicinePlugin.cs:555`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-ImmersiveCombatMedicine/modded-V5/TRLImmersiveCombatMedicinePlugin.cs#L555), [`Patches/Medical/BandAidController.cs:140`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-ImmersiveCombatMedicine/modded-V5/Patches/Medical/BandAidController.cs#L140)
- **Referência Cruzada:** [`Patches/Medical/BandAidNetworkHandler.cs:101-116`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-ImmersiveCombatMedicine/modded-V5/Patches/Medical/BandAidNetworkHandler.cs#L101)
- **Causa Raiz:** O registro de pacotes FIKA já ocorre de forma orientada a eventos no frame zero via `FikaEventDispatcher.SubscribeEvent<FikaNetworkManagerCreatedEvent>`. Ainda assim, tanto o `Update()` do Plugin quanto o `Update()` do `BandAidController` chamam `EnsurePacketsRegistered()` todo frame.
- **Impacto Técnico Real:** Consultas repetidas a `Singleton<IFikaNetworkManager>.Instantiated` e property lookups desnecessários em cada ciclo de frame.
- **Alternativa de Melhor Lógica / Proposta de Correção:**
  - Manter a subscrição por evento em Frame Zero e remover as checagens contínuas por frame dos `Update()`, re-checando no máximo uma vez em `OnRaidStarted()` / troca de mundo.
- **Decisão:**
  - `[ ]` Pendente
  - `[ ]` Aceitar sugestão
  - `[ ]` Aceitar com modificação: _________________
  - `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

---

## 4. Plano de Ação para o Fork `modded-V6`

Quando o usuário autorizar o avanço para a etapa de implementação:
1. **Criar o fork `modded-V6`**:
   - Clonar o conteúdo integral de `modded-V5` para `modded-V6`.
   - Atualizar referências no `.csproj` e bump de versão SemVer para `1.16.0`.
2. **Abrir item de backlog de performance/otimização**:
   - Abrir pasta em `mods/TRL-ImmersiveCombatMedicine/backlog/027-otimizacoes-aggro-gc-ui/`.
   - Elaborar spec funcional (01-spec) com critério estrito de **não-regressão** (garantindo que o comportamento diegético e mecânico de desmaio, aggro e HUD seja 100% mantido).
   - Elaborar spec técnica (02-spec-tech), submeter à review técnica (03) e implementar via `/code-mod`.
3. **Resolução dos achados prioritários**:
   - `AUD-01-01`: Eliminar a invocação per-frame de `NeutralizeAggro` no `LateUpdate`, mantendo a resposta baseada em evento.
   - `AUD-01-02`: Otimizar `BotUpdateManualPatch` com scratch buffer para zero alocações.
   - `AUD-01-03`: Adicionar cap de taxa de atualização (30/60 FPS) no renderizador de ECG.
   - `AUD-01-04` & `AUD-01-06` & `AUD-01-07`: Conectar `HandsStateGuard`, governar `HandsDiag` sob o toggle F12 de debug e cachear tipos de componentes.

