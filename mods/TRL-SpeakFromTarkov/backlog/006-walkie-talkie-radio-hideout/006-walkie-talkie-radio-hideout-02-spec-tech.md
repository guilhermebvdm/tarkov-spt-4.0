# 006 — walkie-talkie-radio-hideout — Spec Técnica (Correções Pós-Teste 1 — Fase 1)

- **Mod:** `TRL-SpeakFromTarkov`
- **Target / Fork:** `mods/TRL-SpeakFromTarkov/modded-V4/` (Client C# / BepInEx)
- **Backlog:** `006-walkie-talkie-radio-hideout`
- **Spec funcional:** [006-walkie-talkie-radio-hideout-01-spec.md](./006-walkie-talkie-radio-hideout-01-spec.md)
- **Data:** 2026-12-07
- **Status:** Aprovada pós-Review 01 (0 🔴 abertos — pronta para `/code-mod`)

---

## 1. Contexto e Diagnóstico com Evidências

No teste in-raid da v1.8.0 (Fase 1 do Walkie-Talkie R-12), três falhas foram reportadas:
1. Ícone do R-12 no inventário fica carregando infinitamente (spinner eterno).
2. Ao inspecionar o R-12, o modelo 3D abre de "costas" (precisa abrir de frente).
3. O PTT do rádio (`CapsLock`) não funciona (sem áudio, sem squelch, sem animação de mão esquerda).

### 1.1 Causa raiz primária (crash único em cascata no `Awake`)

✅ **Provado** (`LogOutput.log:1847-1866`, `WalkieTalkieVisualPatch.cs:20`, `PoolManagerClass.cs:973,978`, `VOIPPlugin.cs:414-418`, `VoipController.cs:291`):

1. `WalkieTalkiePreviewPivotPatch.GetTargetMethod()` (`mods/TRL-SpeakFromTarkov/modded-V4/Radio/WalkieTalkieVisualPatch.cs:20`) chama:
   ```csharp
   AccessTools.Method(typeof(PoolManagerClass), nameof(PoolManagerClass.CreateItem))
   ```
   sem informar `Type[] parameters`.
2. `PoolManagerClass` possui **dois** overloads de `CreateItem`:
   - `PoolManagerClass.cs:973`: `public GameObject CreateItem(Item item, bool isAnimated)`
   - `PoolManagerClass.cs:978`: `public GameObject CreateItem(Item item, ECameraType cameraType, [CanBeNull] IPlayer player, bool isAnimated)`
3. Ao chamar `new Radio.WalkieTalkiePreviewPivotPatch().Enable()` em `GameSessionPatcher.Init()` (`GameSessionPatcher.cs:20`), o Harmony lança **`AmbiguousMatchException: Ambiguous match in Harmony patch for PoolManagerClass:CreateItem`** (`LogOutput.log:1849-1862`).
4. Essa exceção não capturada aborta `GameSessionPatcher.Init()` (impedindo também `GameWorldDisposePatch.Enable()` na linha 22) e aborta `VoIPPlugin.Awake()` (`VOIPPlugin.cs:414`) **antes** de `SceneManager.sceneLoaded += OnSceneLoaded;` (`VOIPPlugin.cs:417`).
5. Sem `OnSceneLoaded`, `VoipController.OnMenuSceneLoaded()` nunca roda, `isMenuLoaded` permanece `false` para sempre, e `VoipController.Update()` retorna na linha `291` (`if (capturer == null || !isMenuLoaded) return;`) em todos os frames — desligando completamente `HandleKeys()`, abertura de microfone, `CurrentChannel = 0`, PTT normal, PTT do rádio e animação da mão esquerda.

### 1.2 Causas raiz secundárias (quebrariam mesmo após corrigir o crash)

| # | Problema | Evidência | Impacto |
|---|---|---|---|
| **S1** | Gerador de ícones **não** chama `PoolManagerClass.CreateItem` | ✅ `GClass926.cs:277` chama `PoolManagerClass.CreateCleanLootPrefabAsync(item2)` → `PoolManagerClass.cs:1224` chama `CreateItemAsync(...)` → `PoolManagerClass.cs:1023` chama `method_2(item.Prefab, poolCategory)`. Em `GClass926.cs:296,311`, `PreviewPivot component = gameObject.GetComponent<PreviewPivot>()` seguido de `component.Icon.overrideIcon` lança `NullReferenceException` se `PreviewPivot` estiver ausente, travando a `Task<RenderModelResult>` e deixando o ícone em spinner infinito. | Mesmo corrigindo a ambiguidade de `CreateItem`, o ícone continuaria infinito. |
| **S2** | Rotação por manipulação de filhos (`_trl_rotated_180`) polui o pool | ✅ `GClass926.cs:121-125` (`PoseModelByPivot`) e `WeaponPreview.cs:284-289` (`SetupItemPreview`, chamado com `initialRotation: null` por `ItemSpecificationPanel.cs:860-868`) leem nativamente **`PreviewPivot.Icon.rotation`** para orientar o item tanto no ícone quanto no Inspecionar. Girar os filhos do prefab no pool afeta também instâncias reutilizadas no mundo/mão. | Usar `PreviewPivot.Icon.rotation` é o mecanismo nativo do EFT e não altera a hierarquia do prefab. |
| **S3** | `WalkieTalkieHandController.DestroyProp()` destrói objeto do pool | ✅ `WalkieTalkieHandController.cs:161` obtém o prop via `PoolManagerClass.CreateFromPool<Transform>()` (`PoolManagerClass.cs:968` → `method_2`), mas `DestroyProp()` (`WalkieTalkieHandController.cs:232`) chama `UnityEngine.Object.Destroy(_radioPropInstance)` em vez de `AssetPoolObject.ReturnToPool(_radioPropInstance)`. | Corrompe referência no `PoolManagerClass` entre raids / após morte. |
| **S4** | `WalkieTalkieHandController` força `CompassState` sem respeitar `CanChangeCompassState` e duplica chamadas | ✅ `Player.cs:17870` faz `CompositeDisposable.BindState(CompassState, CompassStateHandler)`. `CompassStateHandler` (`Player.cs:17931-17936`) já chama `_player.CreateCompass()`, `_player.SetCompassState(isActive)` e `_objectInHandsAnimator.ShowCompass(isActive)`. `CanChangeCompassState(true)` (`Player.cs:17918-17929`) verifica `_player.MovementContext.CanUseProp.Value && !IsInInteractionStrictCheck()` (ex.: falso durante sprint, cura, recarga). Forçar `CompassState.Value = true` quando `CanUseProp == false` entra em conflito com `OnCanUsePropChanged` (`Player.cs:17875-17881`), que imediatamente chama `SetCompassState(false)`. Além disso, `TriggerLeftHandCompassAnimation` chama `ShowCompass` e `player.SetCompassState` redundante após `CompassState.Value`. | Risco de dessincronização do Animator e tentativa de levantar mão durante sprint/recarga. |
| **S5** | `KeyboardShortcut.IsPressed()` bloqueia PTT durante corrida/agachamento | ✅ `VoipController.cs:462-466` usa `shortcut.IsPressed()`. No BepInEx, `KeyboardShortcut.IsPressed()` retorna `false` se qualquer tecla modificadora (`LeftShift`, `LeftControl`, `LeftAlt`) estiver pressionada e não fizer parte do atalho. | Segurar `CapsLock` enquanto corre (`Shift`) ou agacha (`Ctrl`) corta o PTT do rádio. |
| **S6** | Falta de isolamento `try/catch` em `GameSessionPatcher.Init()` | ✅ `GameSessionPatcher.cs:14-24` habilita patches sem `try/catch` por patch (viola `AP-09`). | Qualquer falha em 1 patch derruba `VoIPPlugin.Awake()` e mata todo o mod. |

---

## 2. Arquitetura da Solução

### 2.1 Patch de `PreviewPivot` e Orientação (`WalkieTalkieVisualPatch.cs`)

**Alvo Harmony:** `PoolManagerClass.method_2(ResourceKey resourceKey, PoolsCategory poolCategory)` (`PoolManagerClass.cs:866`).

- **Resolução imune a ofuscação (`AP-03`):** busca em `typeof(PoolManagerClass)` o único método de instância que retorna `GameObject` e possui exatamente 2 parâmetros: `(ResourceKey, PoolManagerClass.PoolsCategory)`. Validado em `PoolManagerClass.cs:866` — assinatura única na classe.
- **Cobertura completa de caminhos:**
  - Ícone no inventário: `GClass926.RenderModel` (`GClass926.cs:277`) → `CreateCleanLootPrefabAsync` (`PoolManagerClass.cs:1224`) → `CreateItemAsync` (`PoolManagerClass.cs:1023`) → `method_2`.
  - Tela de Inspecionar: `ItemSpecificationPanel.method_7` (`ItemSpecificationPanel.cs:860`) → `WeaponPreview.SetupItemPreview` (`WeaponPreview.cs:93`) → `CreateCleanLootPrefab` (`PoolManagerClass.cs:1213`) → `CreateItem` → `CreateItemAsync` → `method_2`.
  - Prop na mão esquerda / loot no mundo: `CreateFromPool<Transform>` (`PoolManagerClass.cs:970`) → `method_2`.
- **Filtro rápido (zero-alloc, `PA-01-03`):**
  ```csharp
  if (__result == null || resourceKey == null || string.IsNullOrEmpty(resourceKey.path))
      return;
  if (!string.Equals(resourceKey.path, RadioEquipmentManager.WalkieTalkieBundlePath, StringComparison.OrdinalIgnoreCase))
      return;
  if (__result.TryGetComponent<PreviewPivot>(out _))
      return;
  ```
- **Injeção de `PreviewPivot` (nativo, sem rotacionar filhos, `PA-01-02`):**
  - Adiciona `PreviewPivot`:
    - `pivotRotation = Quaternion.identity`, `scale = Vector3.one`, `SpawnPosition = Vector3.zero`
    - Chama `pivot.AutoAdjustPivot()` (`PreviewPivot.cs:48-51` → `pivotPosition = WeaponPreview.GetBounds(go).center`) para centralizar corretamente o modelo na tela de Inspecionar (`WeaponPreview.cs:287`), garantindo que o objeto esteja temporariamente com os bounds mensuráveis ou usando `Bounds` local dos `MeshRenderer`s.
    - `Icon = new PreviewPivot.IconSettings`:
      - `rotation = Quaternion.Euler(0f, 180f, 0f)` — orienta o modelo 180° em Y tanto no **Ícone** (`GClass926.cs:123`: `model.transform.rotation = settings.rotation`) quanto no **Inspecionar** (`WeaponPreview.cs:288`: `transform_2.localRotation = component.Icon.rotation`, pois `ItemSpecificationPanel.cs:868` passa `initialRotation: null`).
      - `boundsScale = 0.92f` (margem visual limpa dentro da célula 1×2), `perspective = 15f`, `orthographic = false`, `orthographicSize = 10f`, `hasOffset = false`, `position = Vector3.zero`.
  - **Remoção** da rotação de filhos (`_trl_rotated_180`) para não contaminar o prefab reutilizado no pool nem alterar o eixo local da mão esquerda.

### 2.2 Isolamento de Patches (`GameSessionPatcher.cs` e `VOIPPlugin.cs`)

- Criar helper `TryEnablePatch(ModulePatch patch, string name)` em `GameSessionPatcher.cs` que envolve `patch.Enable()` em `try/catch`, logando erro completo em `VoIPPlugin.Log.LogError` sem abortar os demais patches nem `VoIPPlugin.Awake()` (`AP-09`).
- Garantir que `SceneManager.sceneLoaded += OnSceneLoaded` em `VOIPPlugin.cs:417` seja sempre registrado mesmo que algum patch opcional falhe.

### 2.3 PTT Tolerante a Modificadores de Movimento (`VoipController.cs`)

- Em `VoipController.IsShortcutHeld(KeyboardShortcut shortcut)` (`VoipController.cs:462-466`):
  - Em vez de `shortcut.IsPressed()` (que exige que `Shift`/`Ctrl`/`Alt` extras **não** estejam pressionados), validar:
    1. `Input.GetKey(shortcut.MainKey)` é `true`.
    2. Todos os `shortcut.Modifiers` configurados explicitamente no atalho estão pressionados (`Input.GetKey(mod)`).
  - Permite segurar `CapsLock` (Radio PTT) ou `V` (PTT normal) mesmo correndo (`LeftShift`) ou agachado (`LeftControl`).
  - Manter `IsShortcutDown` com `shortcut.IsDown()` para atalhos de toggle/menu (`P`, `Ctrl+M`, `Alt+P`, `F8`), evitando disparos acidentais.

### 2.4 Refinamento da Animação da Mão Esquerda e Pool (`WalkieTalkieHandController.cs`)

- **Fluxo canônico da animação (`AP-04`):**
  1. Verificar `handsController.CanChangeCompassState(true)` antes de tentar levantar a mão esquerda. Se `false` (ex.: jogador está correndo, recarregando, curando ou em interação), **o áudio do rádio continua transmitindo normalmente**, mas não força `CompassState.Value = true` contra o estado do `MovementContext` (evita conflito com `OnCanUsePropChanged` e bugs de Animator). Assim que `CanChangeCompassState(true)` voltar a ser `true` enquanto o PTT ainda estiver segurado, o `Update()` / `SetRadioRaised(true)` levanta a mão.
  2. Quando `CanChangeCompassState(true)` é `true`, chamar apenas a API canônica `handsController.SetCompassState(true)` (`Player.cs:14556`/`2249`/`16927`/`19169`/`17902`), que seta `CompassState.Value = true` e dispara `CompassStateHandler(true)` (`Player.cs:17931`) → `_objectInHandsAnimator.ShowCompass(true)`.
  3. **Sincronização estrita com `CurrentCompassState` (`PA-01-01`):**
     - Só ativar `_radioPropInstance.SetActive(true)` e marcar `_isRaised = true` se **`handsController.CurrentCompassState == true`** após a chamada (evita o rádio aparecer colado no guarda-mão quando `CurrentOperation` não é Idle e `SetFirearmCompassState` é no-op em `Player.cs:3740`).
     - No `Update()`, enquanto `_isRaised == true`, verificar se `handsController == null || !handsController.CurrentCompassState`: se o EFT baixou a mão (ex.: sprint/recarga via `OnCanUsePropChanged`), esconder imediatamente `_radioPropInstance.SetActive(false)` e setar `_isRaised = false` (o áudio do PTT segue normalmente e o próximo tick tenta reerguer quando a mão liberar).
  4. Ao soltar o PTT (`raise == false`), ocultar `_radioPropInstance` e, se `!_previousCompassState`, chamar `handsController.SetCompassState(false)` (em `CanChangeCompassState(false)` sempre retorna `true`, `Player.cs:17928`).
  5. **Remover** os fallbacks redundantes que forçavam `CompassState.Value` diretamente e chamavam `player.SetCompassState` + `ShowCompass` via Reflection por cima do handler já bindado.
- **Conflito com Bússola equipada (corner case):**
  - Se o jogador também tiver uma bússola vanilla (`CompassItemClass`) em `FastAccess.BoundItems`, `_player.CreateCompass()` (`Player.cs:27153`) instancia a bússola na ribcage/mão. Por enquanto, documentado como limitação conhecida da Fase 1 (ocultar `_compassArrow`/prop vanilla só se reportado, para evitar mutação de campos privados de `Player`).
- **Retorno seguro ao pool (`DestroyProp`):**
  - Antes de devolver ao pool: reabilitar colliders que foram desabilitados, desparentar (`transform.SetParent(null, false)`), resetar `localScale = Vector3.one`, e chamar `AssetPoolObject.ReturnToPool(_radioPropInstance)` (com fallback `Destroy` apenas se `AssetPoolObject` for `null`).
- **Teardown entre raids (`AP-01`):**
  - `ResetRadioState()` já é chamado em `SetGameStateChannel(false)` (via `GameWorldDisposePatch`) e em `SetPlayerStatus(true)` (via `PlayerOnDeadPatch`). Com o fix do `GameSessionPatcher.Init()`, `GameWorldDisposePatch` voltará a estar ativo.

---

## 3. Arquivos a Modificar (Escopo)

| Arquivo | Mudança |
|---|---|
| `modded-V4/Radio/WalkieTalkieVisualPatch.cs` | Trocar alvo para `PoolManagerClass.method_2(ResourceKey, PoolsCategory)` resolvido por assinatura única; remover `_trl_rotated_180`; configurar `PreviewPivot.Icon.rotation = Quaternion.Euler(0f, 180f, 0f)` e `boundsScale = 0.92f`. |
| `modded-V4/Radio/RadioEquipmentManager.cs` | Expor constante `public const string WalkieTalkieBundlePath = "item_r12_walkie_talkie.bundle";` (fonte única entre `WalkieTalkieVisualPatch` e `WalkieTalkieHandController`). |
| `modded-V4/GameSessionPatcher.cs` | Isolar cada `.Enable()` em `TryEnablePatch(...)` (`AP-09`). |
| `modded-V4/Core/VoipController.cs` | Tornar `IsShortcutHeld` tolerante a modificadores extras (`Shift`/`Ctrl`) durante combate. |
| `modded-V4/Radio/WalkieTalkieHandController.cs` | Usar API canônica `SetCompassState` respeitando `CanChangeCompassState`, permitir re-tentativa suave se `CanUseProp` liberar durante o hold, e devolver prop via `AssetPoolObject.ReturnToPool`. |

*(Nenhum arquivo de servidor precisa mudar — `WalkieTalkieItemService.cs` e `bundles.json` já estão corretos e o item já aparece no Mechanic e abre no Inspecionar.)*

---

## 4. Conformidade com Skills e Antipatterns (§9)

| Check | Regra / AP | Status | Justificativa |
|---|---|---|---|
| 1. Raid lifecycle hooks | `AP-01` | ✅ | `GameWorldDisposePatch` (agora garantido de habilitar) + `PlayerOnDeadPatch` chamam `ResetRadioState()` → `ForceReset()`. |
| 2. Filtro MainPlayer / Fika | `AP-02` | ✅ | `WalkieTalkieHandController` e `RadioEquipmentManager` operam exclusivamente sobre `GameWorld.Instance.MainPlayer`. `WalkieTalkiePreviewPivotPatch` filtra estritamente por `resourceKey.path == WalkieTalkieBundlePath`. |
| 3. Alvo virtual / ofuscado auditado | `AP-03` | ✅ | `PoolManagerClass.method_2` não é virtual; resolvido por assinatura única `(ResourceKey, PoolsCategory) -> GameObject`, sem nome literal ofuscado. |
| 4. API canônica vs mutação direta | `AP-04` | ✅ | Removida mutação direta de `CompassState.Value` e Reflection em `_objectInHandsAnimator.ShowCompass`; usa apenas `handsController.SetCompassState(bool)` após `CanChangeCompassState(bool)`. |
| 5. Semântica / defaults claros | `AP-05` | ✅ | Nenhuma nova `ConfigEntry` adicionada; defaults existentes preservados. |
| 6. Validação in-game prevista | `AP-06` | ✅ | Critérios de validação: ícone carrega sem spinner, Inspecionar abre de frente, PTT `CapsLock` transmite/toca squelch/levanta mão esquerda (inclusive correndo sem cortar áudio), raid1→exit→raid2 limpa prop sem erro no pool. |
| 7. Reentrância | `AP-07` | ✅ | `WalkieTalkiePreviewPivotPatch` (Postfix em `method_2`) não chama `PoolManagerClass` de volta. |
| 8. Estado stale em troca de contexto | `AP-08` | ✅ | `WalkieTalkieHandController` compara `ReferenceEquals(player, _boundPlayer)` e verifica `handsController` atual a cada transição; limpa `_boundPlayer` e prop em `ForceReset()`. |
| 9. Recon verificado + `try/catch` em `Enable()` | `AP-09` | ✅ | Todas as assinaturas verificadas diretamente em `references/eft-decompiled/Assembly-CSharp/`; `TryEnablePatch` isola falhas de patch no startup. |
| 10. Pacotes FIKA | `AP-11` | N/A | Nenhum `INetSerializable` alterado nesta correção. |


---

## 5. Rodada 2 — Correções Pós-Teste 2 (v1.8.3)

### 5.1 Mão esquerda não soltando a arma (`WalkieTalkieHandController.cs`)

- **Causa raiz (✅ provado):** `ItemHandsController.SetCompassState(true)` aciona apenas o `HandsAnimator` legado (`ObjectInHandsAnimator.ShowCompass` → `LActionIndex = 404`). No EFT 0.16.9, quem libera o IK da mão esquerda da arma (`_firstPersonLeftHand = 1f - method_25(PlayerAnimator.LEFT_HAND_WEIGHT)`, `Player.cs:26274`) é o **`BodyAnimator`** via **`PlayerAnimator.SetUseLeftHand(true)`** (`PlayerAnimator.cs:807-810`, usado pelo `LeftHandController` / `GClass2725.cs:81-84`).
- **Solução:**
  - Substituir `handsController.SetCompassState(...)` por `player.MovementContext.PlayerAnimator.SetUseLeftHand(true)` ao levantar e `Animator.SetFloat(PlayerAnimator.REMOVE_LEFT_HAND_SPEED_FLOAT_HASH, 1.5f)` + `SetUseLeftHand(false)` ao abaixar (`GClass2725.cs:71-89`).
  - Validar pré-condições canônicas idênticas às de `Player.method_132` (`Player.cs:32113`): `!LeftStanceEnabled && !IsSprintEnabled && !PlayerAnimatorGetIsVaulting() && !IsStationaryWeaponInHands && !IsInMountedState && !HandsController.IsAiming && (!(HandsController is FirearmController fc) || (!fc.IsInReloadOperation() && !fc.IsInRemoveOperation()))`.
  - No `Update()`, se `_isRaised` e `CanRaiseLeftHand(player)` ficar `false` (ex.: jogador começou a correr, mirar ou recarregar), baixar a mão (`SetUseLeftHand(false)`) e esconder o prop imediatamente (mantendo o áudio do PTT).
  - Em `ForceReset()` / `OnDestroy()`, garantir `SetUseLeftHand(false)` se `_isRaised` estava ativo (`AP-01`).

### 5.2 `Radio Volume` no `Local Echo Loopback` (`VoipController.cs`)

- **Causa raiz (✅ provado):** `VoipController.cs:140, 168` chama `echoSpeaker.SetVolume(VoIPPlugin.EchoVolume.Value)` ignorando `VoIPPlugin.RadioVolume.Value`.
- **Solução:** quando `echoAsRadio == true`, aplicar `echoSpeaker.SetVolume(VoIPPlugin.EchoVolume.Value * (VoIPPlugin.RadioVolume?.Value ?? 1.0f))`.

### 5.3 Presença e resposta do `Radio Squelch Volume` (`RadioSquelchPlayer.cs`)

- **Causa raiz (✅ provado):** `RadioSquelchPlayer.cs:19-23` cria `AudioSource` sem `bypassEffects`/`bypassListenerEffects`/`bypassReverbZones`, e os clipes têm pico `0.55` e duração muito curta (`80ms`), ficando quase inaudíveis em `0.35`.
- **Solução:**
  - Configurar `_source.bypassEffects = true; _source.bypassListenerEffects = true; _source.bypassReverbZones = true;` para não sofrer abafamento do mixer/capacete do EFT.
  - Reforçar os clipes procedurais (`open`: click de portadora + bip ascendente `1380Hz→1850Hz` em `105ms`, pico `0.88`; `close` / Roger Beep: bip descendente `1220Hz→840Hz` + estalo de squelch de encerramento em `145ms`, pico `0.88`).
  - Aplicar curva perceptível no slider `RadioSquelchVolume` (`0.0..1.0`).

### 5.4 Escala de `Radio Voice Distortion` + Chiado Sutil Esporádico (`RemoteSpeaker.cs`)

- **Causa raiz (✅ provado):** `RemoteSpeaker.cs:557-573` tinha `drive` máximo `4.55` com curva muito suave (soando como ~30% em 100%) e zero ruído ambiente nas pausas.
- **Solução (zero-alloc na audio thread):**
  - **Distorção de voz (`dist` `0.0..1.0`):** elevar `drive` de `1.5f` (0%) até `13.5f` (100%) com saturação assimétrica `tanh`-like mais agressiva + leve *hard-knee* quando `dist > 0.5f`, além de granulação de portadora na voz (`dist * 0.85f`), de forma que `0.35–0.45` soe nítido/tático e `1.0` soe fortemente saturado de rádio militar.
  - **Estática sutil e esporádica:** enquanto o canal de rádio está ativo (`_isRadioProfile`), um contador leve na audio thread dispara micro-rajadas ocasionais de estática filtrada no bandpass (duração `35–95ms`, intervalo pseudo-aleatório de `0.7–2.2s`, amplitude baixa `0.015–0.040` escalada por `0.5 + 0.5 * dist`), dando sensação autêntica de rádio ligado sem chiado contínuo de TV fora do ar.


---

## 6. Rodada 3 — Ajuste de Posição da Mão Esquerda e Articulação dos Dedos no F12 (v1.8.6)

### 6.1 Evidência Técnica (✅ Provado)

- `Player.cs:26369` (`Player.LateUpdate()` → `VisualPass()`) executa o pipeline final de ossos em 1ª pessoa: `_limbs[0].solver.Update()` (`Player.cs:26778`) e `HandPosers[0].ManualUpdate()` (`Player.cs:26793`).
- `HandPoser.cs:73-76` confirma que os dedos do rig são `Transform`s Unity padrão filhos de `PlayerBones.LeftPalm` (`Base HumanLDigit11..13` = polegar; `Base HumanLDigit21..53` = indicador, médio, anelar, mínimo), manipulados por `localRotation`.
- Um Postfix em `Player.VisualPass()` filtrado por `__instance.IsYourPlayer && __instance.FirstPersonPointOfView` (`AP-02`) executa **após** o Animator/IK/HandPoser e **antes** da renderização da câmera, permitindo ajustar tanto o braço/mão esquerda (via 2-Bone IK analítico sobre `LUpperarm → LForearm1 → LeftPalm`) quanto a flexão dos dedos com custo zero quando inativo.

### 6.2 Novos Sliders no F12 (`VOIPPlugin.cs`)

Na seção `"Walkie-Talkie (R-12) — Hand Calibration"` (todos com default `0f`, ou seja, comportamento neutro até o usuário ajustar — `AP-05`):

| ConfigEntry | Faixa | Default | Efeito |
|---|---|---|---|
| `Arm Offset Right (X)` | `-0.25..0.25` m | `0.0` | Move a mão esquerda horizontalmente relativa à câmera |
| `Arm Offset Up (Y)` | `-0.25..0.25` m | `0.0` | Move a mão esquerda verticalmente relativa à câmera |
| `Arm Offset Camera (Z)` | `-0.30..0.30` m | `0.0` | Aproxima (`< 0`) ou afasta (`> 0`) a mão esquerda da câmera |
| `Wrist Rot X / Y / Z` | `-90..90` ° | `0.0` | Rotação aditiva da palma/pulso esquerdo |
| `Fingers Curl (Deg)` | `-45..90` ° | `0.0` | Flexão aditiva das falanges dos 4 dedos (`Digit2..5`) |
| `Thumb Curl (Deg)` | `-45..90` ° | `0.0` | Flexão aditiva das falanges do polegar (`Digit1`) |
| `Thumb Spread (Deg)` | `-45..45` ° | `0.0` | Abertura/rotação lateral da base do polegar (`Digit11`) |

### 6.3 Comportamento e Segurança

- **Cache de ossos:** resolvido 1 única vez por `MainPlayer` em `CacheLeftArmAndFingerBones(player)` (sem `GetComponentsInChildren` por frame) e limpo em `ForceReset()` (`AP-01`).
- **Blend suave (`_poseBlend` 0→1→0):** interpolação suave (`MoveTowards`, ~120ms) ativada apenas quando o prop 3D do R-12 está visível na mão esquerda, evitando pulos bruscos na entrada/saída da animação.
- **2-Bone Analytical IK:** resolve a nova rotação de `LUpperarm` e `LForearm1` preservando o plano natural do cotovelo, mantendo o antebraço conectado sem esticar nem quebrar a malha (clamp de alcance em `98%` do comprimento total dos 2 ossos).


---

## 7. Rodada 4 — Fix NRE em `GClass2725` (3D na mão) & Rotação `+15°/+15°` (v1.8.7)

### 7.1 Causa raiz do 3D não aparecer na mão (✅ Provado pelo stack trace)

- Ao chamar `PlayerAnimator.SetUseLeftHand(true)` sem `LeftHandItem` nativo, a animação dispara `LeftHandInteractionEvents.OnTakeEvent` normalmente, mas o primeiro subscriber do evento é `GClass2725.method_4` (`GClass2725.cs:93, 107`) → `GClass2725.method_8(Item_0)` (`GClass2725.cs:128`) com `Item_0 == null`.
- `item.Prefab.path` lança `NullReferenceException`, abortando o multicast delegate de `OnTakeEvent` **antes** que `WalkieTalkieHandController.OnLeftHandTake` seja invocado — deixando `_radioPropInstance` em `SetActive(false)` para sempre.
- **Solução:** Prefix defensivo `LeftHandControllerNullItemPatch` em `GClass2725.<method>(Item)` (resolvido por assinatura única `ReturnType == typeof(void) && Params == [Item] && Name != "ToggleHand"`, `AP-03`):
  ```csharp
  if (item == null) return false;
  ```
  Isso impede o `NullReferenceException` quando `Item_0 == null` (sem afetar nenhum `LeftHandItem` nativo onde `item != null`), permitindo que `OnTakeEvent` prossiga e execute `WalkieTalkieHandController.OnLeftHandTake` no frame exato da bússola.

### 7.2 Rotação do R-12 no Inspecionar e Ícone (`WalkieTalkieVisualPatch.cs`)

- Alterar `PreviewPivot.Icon.rotation` de `Quaternion.Euler(0f, 165f, -15f)` para **`Quaternion.Euler(0f, 195f, 15f)`** (`0°` vertical, `+15°` lateral = `180 + 15`, `+15°` diagonal).
- **Miniatura no inventário:** confirmado em `GClass930.cs:7` que o cache de ícones em disco fica em `Application.temporaryCachePath/Icon Cache` (`%LOCALAPPDATA%\Temp\Battlestate Games\EscapeFromTarkov\Icon Cache`). Enquanto o PNG antigo gerado na `v1.8.1` permanecer nesse diretório, o EFT não regera o ícone com a nova rotação.


---

## 8. Rodada 5 — `RadioSquelchPlayer` via `OnAudioFilterRead` + Delays Configuráveis + Estática Grave de Portadora (v1.8.9)

### 8.1 Causa raiz do blip inaudível (✅ Provado)

- `RadioSquelchPlayer.cs` usava `AudioClip.Create(..., stream: false)` + `AudioSource.PlayOneShot()` no mesmo `GameObject` do `VoipController`, enquanto `RemoteSpeaker.cs` (que toca 100% audível no jogo) usa um `GameObject` filho dedicado com `AudioSource` em `loop = true` escrevendo amostras diretamente no callback `OnAudioFilterRead(float[] data, int channels)`.
- **Solução:** reescrever `RadioSquelchPlayer` em um `GameObject` filho dedicado (`"SftRadioSquelch"`) usando **exatamente o mesmo pipeline `OnAudioFilterRead`** do `RemoteSpeaker` (áudio limpo e direto, 100% independente do filtro/noise gate da voz):
  - `AudioClip.Create("SftRadioSquelchStream", sampleRate, 1, sampleRate, false)` em loop (silêncio) + `audioSource.Play()`.
  - `OnAudioFilterRead(float[] data, int channels)` lê diretamente dos arrays pré-calculados `float[] _openSamples` (`0.22s`, bip tático ascendente limpo + click) e `float[] _closeSamples` (`0.28s`, Roger Beep descendente limpo + micro-click), escalados por `RadioSquelchVolume`.

### 8.2 Delays configuráveis dos blips no F12 (`VOIPPlugin.cs` + `VoipController.cs`)

| ConfigEntry | Faixa | Default | Efeito |
|---|---|---|---|
| `Radio Open Blip Delay (s)` | `0.00..1.50` s | `0.35` s | Atraso após apertar o PTT para tocar o blip de abertura (`0.0` = antes do spawn na mão, `~0.35` = no spawn na mão, `>0.4` = depois). |
| `Radio Close Blip Delay (s)` | `0.00..1.50` s | `0.25` s | Atraso após soltar o PTT para tocar o blip de encerramento (`0.0` = antes do despawn na mão, `~0.25–0.4` = no despawn, `>0.5` = depois). |
| `Radio Carrier Static Volume` | `0.00..1.00` | `0.25` | Volume do leve ruído estático de baixa frequência + estaladinhas suaves enquanto o rádio está ligado (mesmo sem voz). |

### 8.3 Leve ruído estático de baixa frequência + estaladinhas (enquanto rádio ligado, mesmo sem voz)

- No mesmo `OnAudioFilterRead` do `RadioSquelchPlayer` (zero-alloc, thread-safe via `volatile bool _carrierActive`), quando o PTT do rádio está segurado (ou recebendo transmissão no Canal 3):
  - **Piso grave/morno:** ruído branco filtrado em Low-Pass 2-estágios bem fechado (`~320Hz`), sem agudos estridentes de TV fora do ar.
  - **Estaladinhas sutis de RF:** pulsos esparsos curtos (`8–25ms` a cada `0.25–0.9s`) filtrados em médios-graves (`~600Hz`), dando feedback tátil de que o rádio está ligado mesmo em silêncio.
  - Fade-in/fade-out suave de ~20ms ao abrir/fechar a portadora (sem estalo DC).


---

## 9. Rodada 7 — Transição Imediata (`CrossFade`) ao Soltar PTT Durante o Saque (v1.8.11)

### 9.1 Causa raiz (✅ Provado)

- No `BodyAnimator` do EFT, o estado de saque acionado por `UseLeftHand = true` (`PlayerAnimator.USE_LEFT_HAND_BOOL_HASH`) possui `Has Exit Time`, então setar `SetUseLeftHand(false)` durante o saque espera o clipe terminar antes de iniciar o recolhimento — fazendo a mão completar o movimento vazia.
- `Player.cs:13771` usa `REMOVE_LEFT_HAND_SPEED_FLOAT_HASH` (`3.0f`) para acelerar o recolhimento nativo.

### 9.2 Solução (Auto-descoberta de Layer + `CrossFade` Imediato)

- Em `WalkieTalkieHandController`:
  1. Ao vincular ao `MainPlayer`, localizar o `UnityEngine.Animator` do corpo (`player.PlayerBody.GetComponentInChildren<Animator>()` ou `player.GetComponentInChildren<Animator>()` que possui o parâmetro `USE_LEFT_HAND_BOOL_HASH`).
  2. Antes de acionar `SetUseLeftHand(true)`, capturar o `fullPathHash` de todas as layers (snapshot leve em array reutilizável `int[]`, zero-alloc após cache) e identificar a layer da mão esquerda (por nome contendo `"LeftHand"`/`"LHand"`/`"Left_Hand"` ou pela primeira layer que mudou de estado após `SetUseLeftHand(true)`).
  3. Ao soltar o PTT (`LowerLeftHand`):
     - Seta `SetUseLeftHand(false)` imediatamente.
     - Se o rádio **ainda não apareceu na mão** (`!propVisible`, ou seja, o usuário soltou no meio da animação de saque):
       - Seta `REMOVE_LEFT_HAND_SPEED_FLOAT_HASH = 3.0f`.
       - Executa `bodyAnimator.CrossFade(_leftHandIdleStateHash, 0.15f, _leftHandLayerIndex, 0f)` — cancelando o saque imediatamente com transição suave de `150ms` direto de volta para o estado neutro na arma.
     - Se o rádio **já está na mão** (`propVisible == true`):
       - Seta `REMOVE_LEFT_HAND_SPEED_FLOAT_HASH = 1.35f` e deixa a animação de recolhimento guardar o rádio até `OnRemoveEvent`.


---

## 10. Rodada 8 — Interação Tática Completa: Toque vs Segurar (`CapsLock`) + Ligar/Desligar (`Ctrl + CapsLock`) (v1.9.0)

### 10.1 Fluxo de Comandos (`VoipController.cs` + `RadioEquipmentManager.cs`)

- **Estado de Energia (`RadioEquipmentManager.IsRadioPoweredOn`, default `true` por raid, resetado em `ResetCache`):**
  - **`Ctrl + CapsLock` (`RadioPowerToggleKey`):** alterna `IsRadioPoweredOn`.
    - Se o rádio está **guardado** (não na mão), aciona `WalkieTalkieHandController.PlayHalfPowerToggleAnimation(onClickCallback)`: inicia `SetUseLeftHand(true)` por `0.28s` (mão desce até o bolso/peito) e, **no instante exato em que cancela a animação (`SetUseLeftHand(false)` + `CrossFade` de retorno para a arma)**, dispara o callback que toca `RadioSquelchPlayer.PlayPowerClick(turningOn)`.
    - Se o rádio **já está na mão**, toca `PlayPowerClick(turningOn)` imediatamente (e se desligou, encerra qualquer transmissão ativa).
  - Quando `!IsRadioPoweredOn`: bloqueia transmissão no Canal 3 e descarta pacotes recebidos no Canal 3 em `SftNetwork.cs:594`.
- **`CapsLock` (sem `Ctrl` pressionado) — Toque Rápido (`< 0.25s`) vs Segurar (`>= 0.25s`):**
  - **Toque rápido (`< 0.25s`):** alterna `_isRadioToggledInHand` (puxa o rádio e mantém segurando na frente, ou guarda de volta se já estava puxado). Não transmite voz nem dispara blips.
  - **Segurar (`>= 0.25s`):** inicia transmissão de rádio (`BeginTransmission`) se `IsRadioPoweredOn` e ativa pose de transmissão (`SetTransmittingPose(true)` — preparado com sliders `TX Talk Offset Z` e `TX Index Press (Deg)` no F12, default `0.0` até calibração). Ao soltar, chama `EndTransmission`, desativa `SetTransmittingPose(false)`, e **mantém o rádio na mão** se `_isRadioToggledInHand == true` (ou guarda se não estava travado na mão).

### 10.2 Som de Clique Mecânico (`RadioSquelchPlayer.cs`)

- `PlayPowerClick(bool turningOn)`: síntese limpa de chave rotativa/botão mecânico tático (`~45ms` de clique seco duplo mecânico + micro-pulso sutil de energização se `turningOn == true`), disparado pelo mesmo `OnAudioFilterRead` (`clipId = 3` / `4`).
