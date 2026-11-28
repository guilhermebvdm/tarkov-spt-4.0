---
title: FIKA — F13 — Headless
mod: Fika.Headless 1.4.15 (fork em uso: modded-V4)
date: 2026-11-18
authors: [Saraiva, Claude]
status: escrito pelo Claude (aguarda ok do usuário)
executor: Claude (profundo nas partes que tocam bots; enxuto por grupo nos patches de gráfico e som)
---

# FIKA — F13 — Headless

> Fonte: `mods/FIKA/original/Fika-Headless`. Lista: [`F13-lista-arquivos.txt`](F13-lista-arquivos.txt). Inventário: [`F13-inventario-membros.md`](F13-inventario-membros.md) (155 arquivos, 6105 linhas).
> 143 dos 155 arquivos são patches que desligam gráfico, som e telas. Eles são descritos por grupo (§5).
> Fork: `modded-V4` (§6).

## 1. Resumo em linguagem simples

- **O headless é um cliente do jogo sem tela que faz o papel de host.** Roda a IA de todos os bots e não tem jogador.
- **A visão dos bots não depende de gráfico.** Ela usa colisores e raios da física, que continuam ligados. O headless ainda força a animação de todos os corpos a rodar sempre, para os ossos ficarem no lugar certo mesmo sem ninguém olhando.
- **Mas a luz das lâmpadas não existe no headless.** O FIKA desliga a luz das lâmpadas e o sistema de lâmpadas. Para o Cortex: medir escuridão pelas luzes acesas no host não funciona no headless. Tem que ser pelos dados do mapa (perguntas §23).
- **Por padrão, os bots nunca dormem no headless.** O "sono" do jogo põe bots longe dos inimigos em pausa. O headless desliga isso, a menos que a opção "Bot sleeping" esteja ligada. Todo bot pensa o tempo todo, e o LOD do Cortex é o que vai segurar o custo.
- **O headless roda a 60 quadros por segundo por padrão** (de 30 a 120). Esse é o ritmo do cérebro dos bots e do envio de posição (F7-C2).
- **Perfil do headless:** um perfil USEC criado pelo servidor do FIKA, novo, sem progresso de missões. Na raid, o nível vira a média da sala (item 034 §10).

## 2. Respostas às perguntas do bloco

1. **O que muda num cliente sem câmera e sem gráfico? A visão do bot depende disso?** §3. A visão não depende: raios e colisores seguem ligados, e a animação dos corpos é forçada. A luz das lâmpadas some.
2. **Que perfil o headless usa, e com quais quests ativas?** ← Q04. §4. Um perfil USEC novo, criado pelo servidor do FIKA, sem quests em andamento. Regras que leem as quests do "jogador principal" (QuestingBots, Q04 §8) leem esse perfil vazio.
3. **O que faz a opção de bots dormirem no headless?** §3.2. Desligada (padrão), o "sono" do jogo nunca acontece.

## 3. O que muda para os bots

### 3.1 Visão, animação e física

- **Animação sempre ligada:** o headless troca o modo da animação do corpo e dos braços para "sempre animar" (`AlwaysAnimate`, `Player_VisualPass_Patch.cs:21`) e só faz o essencial do passo visual. Os ossos, que a visão dos bots usa como alvo de raio, ficam corretos.
- **Física antes do tiro:** antes de testar o acerto de uma bala, o headless sincroniza as posições da física (`SyncTransforms`, `EftBulletClass_method_14_Transpiler.cs:23`). Sem câmera, a física poderia estar um passo atrás.
- **Todo bot conta como visível** e não há som do bot no headless (F3-C11).
- **Gatilho balístico** desligado (`Ret`, `TriggerBallistic_method_2_Transpiler.cs:20`).

### 3.2 Sono dos bots

O jogo tem um "sono" para bots longe dos inimigos: o `BotStandBy` (`Update`, `BotStandBy.cs:77`) põe o bot em espera e depois em pausa (`method_0`, `BotStandBy.cs:180`). No headless, se a opção "Bot sleeping" estiver desligada, que é o padrão (`ShouldBotsSleep`, `FikaHeadlessPlugin.cs:284`), o FIKA esvazia esse método (`ShouldBotsSleep`, `FikaHeadlessPlugin.cs:116`; `Ret`, `BotStandBy_Update_Transpiler.cs:24`). Nenhum bot dorme.

### 3.3 Luz

- A luz das lâmpadas não liga (`Ret`, `LampController_TurnLights_Transpiler.cs:20`). No jogo, esse método acende e apaga as luzes de verdade (`TurnLights`, `LampController.cs:845`).
- O sistema de lâmpadas responde "nada a atualizar" (`Ldc_I4_0`, `LampSystem_HasUpdate_Transpiler.cs:21`).
- Com "Destroy Graphics" ligado (padrão), vários objetos de luz e brilho são desligados (§5).

O estado da lâmpada (ligada ou quebrada) continua existindo como dado e vai aos convidados (F9-C6). O que não existe é a luz que ilumina a cena.

### 3.4 Ritmo

O headless limita os quadros por segundo à opção "Update Rate", padrão 60, de 30 a 120 (`UpdateRate`, `FikaHeadlessPlugin.cs:276`; `targetFrameRate`, `FikaHeadlessPlugin.cs:597`). Fora da raid baixa para 1 quadro por segundo (`targetFrameRate`, `FikaHeadlessPlugin.cs:588`).

## 4. Perfil do headless

O servidor do FIKA cria perfis próprios para o headless, do lado USEC (`Side`, `HeadlessProfileService.cs:83`), pela criação normal de perfil do SPT (`CreateFullProfile`, `HeadlessProfileService.cs:153`). É um perfil novo: sem quests em andamento e sem progresso. Na raid, o nível é trocado pela média da sala (item 034 §10a).

## 5. Patches por grupo

| Grupo | O que faz | Para o Cortex |
|---|---|---|
| `DestroyGraphics` (32 arquivos) | Desliga gráfico: luzes de ambiente, nuvens, chuva, água, grama, decalques, partículas, sombras, impostores, ocultação por GPU, câmeras. | Nada, desde que o Cortex não use nada gráfico para decidir. |
| `Audio` e `Audio/Tripwire` | Desliga sons de ambiente e a reprodução de áudio. | A audição dos bots usa eventos de som do jogo, não áudio. Nada muda. |
| `Lighting` | Luz das lâmpadas (§3.3). | Escuridão pelos dados do mapa. |
| `PlayerPatches` | Passo visual reduzido (§3.1) e três métodos de som esvaziados (som de mochila, de mirar e de piso). | Nada. |
| `PhysicsPatches`, `Triggers` | §3.1. | Nada. |
| `PlayerLoopSystems`, `TarkovAppPatches`, `LoadingPatches`, `GameMode`, `Locales`, `TextureValidateFormat`, `VRAM`, `DLSS`, `ReflexPatches`, `TODPatches`, `WeaponManagerClassPatches`, `Airdrop`, `BTR` e os patches soltos de menu e de tela | Pular telas, carregar sem gráfico, economizar memória e criar a raid sozinho. | Nada. |
| `Classes` (`HeadlessRaidController`, `HeadlessMovementContext`, `HeadlessClientMovementContext`, `FikaHeadlessTransitController`, `HeadlessWebSocket`) e `FikaHeadlessPlugin` | Controle da raid, movimento sem câmera, trânsito, canal com o servidor e opções. | Opções de sono e de ritmo (§3). |
| `Fika.Headless.AssetNuker` | Programa à parte que apaga arquivos de gráfico de uma cópia do jogo. | Nada. |

## 6. Fork em uso — `modded-V4`

Dois arquivos mudam (o canal com o servidor e o arquivo principal). Seis arquivos do original não existem na pasta do fork. Nada ligado a bots.

## 7. Defeitos

Nenhum defeito novo. Os pontos do headless já anotados: nível do headless com erro de +1 (item 034 §10a) e pulo de obstáculo sem animação na cópia (F8-C7).

## 8. Conclusões para o Cortex

| # | Conclusão | Ação |
|---|---|---|
| F13-C1 | A visão dos bots não depende de gráfico, e a animação dos corpos é forçada no headless. | O Cortex funciona igual no headless e num host normal. |
| F13-C2 | A luz das lâmpadas não existe no headless. | **Regra do Cortex:** escuridão pelos dados do mapa (áreas escuras, estado das lâmpadas), nunca pelas luzes acesas. Completa as perguntas §23. |
| F13-C3 | Por padrão nenhum bot dorme no headless. | O LOD do Cortex segura o custo sozinho. Fecha o F3-C11. |
| F13-C4 | O headless roda a 60 quadros por segundo por padrão. | Orçamento do Cortex no headless medido nesse ritmo. |
| F13-C5 | O perfil do headless é novo, sem quests. | Regra de "quests do jogador principal" não vale no headless; o Cortex usa as quests dos jogadores da sala. Responde à Q04. |

## Apêndice — demais membros

Lista só para cobertura. O comportamento está descrito nas seções acima.

### `class`

`FileHandler` · `HeadlessGame` · `UpdateType` · `AirdropEventClass_FlareSuccessEventHandler_Patch` · `AmbientPlayerAutoPanner_Awake_Patch` · `AmbientSoundPlayer_Awake_Patch` · `AudioSource_Play_Transpiler` · `BaseAmbientSoundPlayer_Awake_Patch` · `BaseAmbientSoundPlayer_Stop_Transpiler` · `EventLoopPlayer_Awake_Patch` · `BaseSpatialAudioPortal_Awake_Transpiler` · `BetterAudio_AddToAudioSourceQueue_Transpiler` · `BetterAudio_BorrowWeaponAudioQueue_Transpiler` · `BetterAudio_LimitedPlayNonSpatial_Transpiler` · `BetterAudio_LimitedPlay_Transpiler` · `BetterAudio_PlayAtPoint1_Transpiler` · `BetterAudio_PlayAtPoint2_Transpiler` · `BetterAudio_PlayAtPoint3_Transpiler` · `BetterAudio_PlayAtPoint4_Transpiler` · `BetterAudio_PlayAtPointDelayed1_Transpiler` · `BetterAudio_PlayAtPointDelayed2_Transpiler` · `BetterAudio_PlayAtPointDistant_Transpiler` · `BetterAudio_PlayDropItem1_Transpiler` · `BetterAudio_PlayDropItem2_Transpiler` · `BetterAudio_PlayNonspatial_Transpiler` · `BetterAudio_StartTinnitusEffect_Transpiler` · `BetterAudio_TryPlayAtPoint_Transpiler` · `BetterAudio_Update_Transpiler` · `BaseRandomAmbientSoundPlayer_Awake_Patch` · `EventRandomPlayer_Awake_Patch` · `LoopAmbientSoundPlayer_Awake_Patch` · `SeasonAmbientSoundPlayer_Awake_Patch` · `SeasonLoopAmbientSoundPlayer_Awake_Patch` · `SoundPlayerRandomPointComponent_Awake_Patch` · `TarkovApplication_method_43_Patch` · `GClass2581_PlayCollisionSound_Transpiler` · `GClass2581_PlayFuzeSound_Transpiler` · `GClass2581_PlayPinSound_Transpiler` · `GClass2581_PlayPlantSound_Transpiler` · `WindowBreaker_method_22_Transpiler` · `WindowBreaker_method_23_Transpiler` · `WorldInteractiveObject_PlaySoundAtPoint_Transpiler` · `BTRControllerClass_method_18_Transpiler` · `BTRControllerClass_method_19_Transpiler` · `BtrSoundController_UpdateImpactPlayers_Patch` · `BaseGrenadeHansController_vmethod_0_Transpiler` · `CarExtraction_Update_Patch` · `Class444_Run_Patch` · `ConsoleScreen_OnProfileReceive_Patch` · `CoopPlayer_CreateMovementContext_Patch` · `DLSSPatch1` · `DLSSPatch2` · `DLSSPatch3` · `DLSSPatch4` · `AmbientLight_Start_Patch` · `AnticheatMipMapChecker_Awake_Patch` · `CameraNuker` · `CloudController_OnEnable_Patch` · `CloudController_UpdateAmbient_Patch` · `ControlledLampGroup_Start_Patch` · `DistantShadow_Awake_Patch` · `DistantShadow_Update_Patch` · `DistortRenderer_Start_Patch` · `EffectsController_method_0_Patch` · `FlareLight_OnEnable_Patch` · `FlareSceneSettings_Awake_Patch` · `Flicker_Awake_Patch` · `GClass3687_SetResolution_Patch` · `GPUInstancerDetailManager_Awake_Patch` · `GPUInstancerHiZOcclusionGenerator_Awake_Patch` · `GPUInstancerManager_Update_Transpiler` · `GrassInitialization_Awake_Patch` · `LaserBeam_Awake_Patch` · `ImpostorsRenderer_OnEnable_Patch` · `LoadScenePatch` · `SceneModificationHandler` · `LocalDustParticlesParent_Awake_Patch` · `ParticleIntensityFromAnimator_Awake_Patch` · `PerfectCullingCrossSceneGroup_Update_Transpiler` · `RainController_Awake_Patch` · `RainFallDrops_Awake_Patch` · `ScopeMaskRenderer_Awake_Patch` · `SingleFlareController_OnEnable_Patch` · `StaticDeferredDecalRenderer_Awake_Patch` · `StaticDeferredDecal_OnEnable_Patch` · `TextureDecalsPainter_Awake_Patch` · `TubeLight_Start_Patch` · `VolumetricLightRenderer_Awake_Patch` · `WaterRendererv3_OnEnable_Patch` · `ErrorScreen_Show_Patch` · `GClass3887_HasItems_Patch` · `Headless_LocalGameCreator_Patch` · `TarkovApplication_method_53_Patch` · `HeadlessPatch` · `HealthTreatmentScreen_IsAvailable_Patch` · `LevelSettings_ApplySettings_Transpiler` · `LevelSettings_ApplyTreeWindSettings_Transpiler` · `AmbientLight_RuntimeOptimizePrepare_Patch` · `PerfectCullingCrossSceneSampler_InitializeAutoCulling_Patch` · `SpatialAudioSystem_Initialize_Patch` · `StaticDeferredDecalRenderer_UpdateInstancesBuffers_Patch` · `LocaleFixPatch` · `LocaleManagerClass_String_0_Patch` · `LocaleClass_LoadMainMenuLocale_Patch` · `LocaleManagerClass_UpdateLocales_Patch` · `TarkovApplication_method_6_Patch` · `MainMenuControllerClass_method_49_Patch` · `MainMenuControllerClass_method_50_Patch` · `MainMenuControllerClass_method_53_Patch` · `MainMenuControllerClass_method_77_Patch` · `MainMenuControllerClass_method_78_Patch` · `MessageWindow_Show_Patch` · `CustomPlayerLoopSystemsInjector_Injection_Patch` · `Player_method_44_Transpiler` · `Player_method_60_Transpiler` · `Player_method_76_Transpiler` · `ProceduralWeaponAnimation_StartFovCoroutine_Transpiler` · `IsReflexAvailablePatch` · `ReflexHelper_IsReflexAvailable_Patch` · `Reflex_Start_Patch` · `SessionResultExitStatusPatch` · `SettingsPatch` · `FikaHeadlessSettingsManager` · `SkipRaidSettingsOnlinePvePatch` · `TOD_Sky_Headless_Patch` · `HideoutClass_Init_Patch` · `MainMenuControllerClass_method_5_Transpiler` · `ValidateFormatPatch1` · `ValidateFormatPatch2` · `ValidateFormatPatch3` · `VRAMPatch1` · `VRAMPatch2` · `VRAMPatch3` · `VRAMPatch4` · `UnderbarrelManagerClass_method_6_Patch` · `UnderbarrelManagerClass_method_7_Patch` · `WeaponManagerClass_method_3_Patch` · `WeaponManagerClass_method_4_Patch` · `WindowBreaker_method_11_Transpiler`

### `AirdropEventClass_FlareSuccessEventHandler_Patch`

`.GetMethod(nameof(AirdropEventClass.FlareSuccessEventHandler))` · `GetTargetMethod` · `Prefix`

### `AmbientPlayerAutoPanner_Awake_Patch`

`typeof(AmbientPlayerAutoPanner).GetMethod(nameof(AmbientPlayerAutoPanner.Awake))` · `GetTargetMethod` · `Prefix`

### `AmbientSoundPlayer_Awake_Patch`

`typeof(AmbientSoundPlayer).GetMethod(nameof(AmbientSoundPlayer.Awake))` · `GetTargetMethod` · `Prefix`

### `BaseAmbientSoundPlayer_Awake_Patch`

`typeof(BaseAmbientSoundPlayer).GetMethod(nameof(BaseAmbientSoundPlayer.Awake))` · `GetTargetMethod` · `Prefix`

### `BaseAmbientSoundPlayer_Stop_Transpiler`

`typeof(BaseAmbientSoundPlayer).GetMethod(nameof(BaseAmbientSoundPlayer.Stop))` · `GetTargetMethod`

### `EventLoopPlayer_Awake_Patch`

`typeof(EventLoopPlayer).GetMethod(nameof(EventLoopPlayer.Awake))` · `GetTargetMethod` · `Prefix`

### `BaseSpatialAudioPortal_Awake_Transpiler`

`typeof(BaseSpatialAudioPortal).GetMethod(nameof(BaseSpatialAudioPortal.Awake))` · `GetTargetMethod`

### `BetterAudio_AddToAudioSourceQueue_Transpiler`

`typeof(BetterAudio).GetMethod(nameof(BetterAudio.AddToAudioSourceQueue))` · `GetTargetMethod`

### `BetterAudio_BorrowWeaponAudioQueue_Transpiler`

`typeof(BetterAudio).GetMethod(nameof(BetterAudio.BorrowWeaponAudioQueue))` · `GetTargetMethod`

### `BetterAudio_LimitedPlayNonSpatial_Transpiler`

`typeof(BetterAudio).GetMethod(nameof(BetterAudio.LimitedPlayNonSpatial))` · `GetTargetMethod`

### `BetterAudio_PlayAtPoint1_Transpiler`

`typeof(BetterAudio).GetMethod(nameof(BetterAudio.PlayAtPoint),` · `GetTargetMethod`

### `BetterAudio_PlayAtPoint2_Transpiler`

`typeof(BetterAudio).GetMethod(nameof(BetterAudio.PlayAtPoint),` · `GetTargetMethod`

### `BetterAudio_PlayAtPoint3_Transpiler`

`typeof(BetterAudio).GetMethod(nameof(BetterAudio.PlayAtPoint),` · `GetTargetMethod`

### `BetterAudio_PlayAtPoint4_Transpiler`

`typeof(BetterAudio).GetMethod(nameof(BetterAudio.PlayAtPoint),` · `GetTargetMethod`

### `BetterAudio_PlayAtPointDelayed1_Transpiler`

`typeof(BetterAudio).GetMethod(nameof(BetterAudio.PlayAtPointDelayed),` · `GetTargetMethod`

### `BetterAudio_PlayAtPointDelayed2_Transpiler`

`typeof(BetterAudio).GetMethod(nameof(BetterAudio.PlayAtPointDelayed),` · `GetTargetMethod`

### `BetterAudio_PlayAtPointDistant_Transpiler`

`typeof(BetterAudio).GetMethod(nameof(BetterAudio.PlayAtPointDistant))` · `GetTargetMethod`

### `BetterAudio_PlayDropItem1_Transpiler`

`typeof(BetterAudio).GetMethod(nameof(BetterAudio.PlayDropItem), [typeof(SoundBank), typeof(Vector3), typeof(float)])` · `GetTargetMethod`

### `BetterAudio_PlayDropItem2_Transpiler`

`typeof(BetterAudio).GetMethod(nameof(BetterAudio.PlayDropItem), [typeof(BaseBallistic.ESurfaceSound), typeof(EItemDropSoundType), typeof(Vector3), typeof(float)` · `GetTargetMethod`

### `BetterAudio_PlayNonspatial_Transpiler`

`typeof(BetterAudio).GetMethod(nameof(BetterAudio.PlayNonspatial))` · `GetTargetMethod`

### `BetterAudio_StartTinnitusEffect_Transpiler`

`typeof(BetterAudio).GetMethod(nameof(BetterAudio.StartTinnitusEffect))` · `GetTargetMethod`

### `BetterAudio_TryPlayAtPoint_Transpiler`

`typeof(BetterAudio).GetMethod(nameof(BetterAudio.TryPlayAtPoint))` · `GetTargetMethod`

### `BetterAudio_Update_Transpiler`

`.GetMethod(nameof(BetterAudio.Update))` · `GetTargetMethod`

### `BaseRandomAmbientSoundPlayer_Awake_Patch`

`typeof(BaseRandomAmbientSoundPlayer).GetMethod(nameof(BaseRandomAmbientSoundPlayer.Awake))` · `GetTargetMethod` · `Prefix`

### `EventRandomPlayer_Awake_Patch`

`typeof(EventRandomPlayer).GetMethod(nameof(EventRandomPlayer.Awake))` · `GetTargetMethod` · `Prefix`

### `LoopAmbientSoundPlayer_Awake_Patch`

`typeof(LoopAmbientSoundPlayer).GetMethod(nameof(LoopAmbientSoundPlayer.Awake))` · `GetTargetMethod` · `Prefix`

### `SeasonAmbientSoundPlayer_Awake_Patch`

`typeof(SeasonAmbientSoundPlayer).GetMethod(nameof(SeasonAmbientSoundPlayer.Awake))` · `GetTargetMethod` · `Prefix`

### `SeasonLoopAmbientSoundPlayer_Awake_Patch`

`typeof(SeasonLoopAmbientSoundPlayer).GetMethod(nameof(SeasonLoopAmbientSoundPlayer.Awake))` · `GetTargetMethod` · `Prefix`

### `SoundPlayerRandomPointComponent_Awake_Patch`

`typeof(SoundPlayerRandomPointComponent).GetMethod(nameof(SoundPlayerRandomPointComponent.Awake))` · `GetTargetMethod` · `Prefix`

### `TarkovApplication_method_43_Patch`

`typeof(TarkovApplication).GetMethod(nameof(TarkovApplication.method_43))` · `GetTargetMethod` · `Prefix`

### `GClass2581_PlayCollisionSound_Transpiler`

`.GetMethod(nameof(GClass2581.PlayCollisionSound))` · `GetTargetMethod`

### `GClass2581_PlayFuzeSound_Transpiler`

`.GetMethod(nameof(GClass2581.PlayFuzeSound))` · `GetTargetMethod`

### `GClass2581_PlayPinSound_Transpiler`

`.GetMethod(nameof(GClass2581.PlayPinSound))` · `GetTargetMethod`

### `GClass2581_PlayPlantSound_Transpiler`

`.GetMethod(nameof(GClass2581.PlayPlantSound))` · `GetTargetMethod`

### `WindowBreaker_method_22_Transpiler`

`.GetMethod(nameof(WindowBreaker.method_22))` · `GetTargetMethod`

### `WindowBreaker_method_23_Transpiler`

`.GetMethod(nameof(WindowBreaker.method_23))` · `GetTargetMethod`

### `WorldInteractiveObject_PlaySoundAtPoint_Transpiler`

`typeof(WorldInteractiveObject).GetMethod(nameof(WorldInteractiveObject.PlaySoundAtPoint))` · `GetTargetMethod`

### `BTRControllerClass_method_18_Transpiler`

`.GetMethod(nameof(BTRControllerClass.method_18))` · `GetTargetMethod`

### `BTRControllerClass_method_19_Transpiler`

`.GetMethod(nameof(BTRControllerClass.method_19))` · `GetTargetMethod`

### `BtrSoundController_UpdateImpactPlayers_Patch`

`.GetMethod(nameof(BtrSoundController.Update))` · `GetTargetMethod` · `Prefix`

### `BaseGrenadeHansController_vmethod_0_Transpiler`

`.GetMethod(nameof(Player.BaseGrenadeHandsController.vmethod_0))` · `GetTargetMethod`

### `BotStandBy_Update_Transpiler`

`.GetMethod(nameof(BotStandBy.Update))` · `GetTargetMethod`

### `CarExtraction_Update_Patch`

`.GetMethod(nameof(CarExtraction.Update))` · `GetTargetMethod` · `Prefix`

### `Class444_Run_Patch`

`typeof(Class444).GetMethod(nameof(Class444.Run))` · `GetTargetMethod` · `Prefix`

### `ConsoleScreen_OnProfileReceive_Patch`

`.GetMethod(nameof(ConsoleScreen.OnProfileReceive))` · `GetTargetMethod` · `Prefix`

### `CoopPlayer_CreateMovementContext_Patch`

`.GetMethod(nameof(FikaPlayer.CreateMovementContext))` · `GetTargetMethod` · `Prefix`

### `DLSSPatch1`

`typeof(SystemInfo).GetProperty("graphicsDeviceType").GetGetMethod()` · `GetTargetMethod` · `Prefix`

### `DLSSPatch2`

`typeof(DLSSWrapper).GetMethod("IsDLSSLibraryLoaded")` · `GetTargetMethod` · `Prefix`

### `DLSSPatch3`

`typeof(DLSSWrapper).GetMethod("IsDLSSSupported")` · `GetTargetMethod` · `Prefix`

### `DLSSPatch4`

`typeof(DLSSWrapper).GetConstructor(` · `GetTargetMethod` · `Postfix`

### `AmbientLight_Start_Patch`

`typeof(AmbientLight).GetMethod(nameof(AmbientLight.Start))` · `GetTargetMethod` · `Prefix`

### `AnticheatMipMapChecker_Awake_Patch`

`typeof(AnticheatMipMapChecker).GetMethod(nameof(AnticheatMipMapChecker.Awake))` · `GetTargetMethod` · `Prefix`

### `CameraNuker`

`typeof(CameraClass).GetMethod(nameof(CameraClass.method_2))` · `_deleteTypes` · `GetTargetMethod` · `Postfix`

### `CloudController_OnEnable_Patch`

`typeof(CloudController).GetMethod(nameof(CloudController.OnEnable))` · `GetTargetMethod` · `Prefix`

### `CloudController_UpdateAmbient_Patch`

`typeof(CloudController).GetMethod(nameof(CloudController.UpdateAmbient))` · `GetTargetMethod` · `Prefix`

### `ControlledLampGroup_Start_Patch`

`typeof(ControlledLampGroup).GetMethod(nameof(ControlledLampGroup.Start))` · `GetTargetMethod` · `Prefix`

### `DistantShadow_Awake_Patch`

`typeof(DistantShadow).GetMethod(nameof(DistantShadow.Awake))` · `GetTargetMethod` · `Prefix`

### `DistantShadow_Update_Patch`

`typeof(DistantShadow).GetMethod(nameof(DistantShadow.Update))` · `GetTargetMethod` · `Prefix`

### `DistortRenderer_Start_Patch`

`typeof(DistortRenderer).GetMethod(nameof(DistortRenderer.Start))` · `GetTargetMethod` · `Prefix`

### `EffectsController_method_0_Patch`

`typeof(EffectsController).GetMethod(nameof(EffectsController.method_0))` · `GetTargetMethod` · `Prefix`

### `FlareLight_OnEnable_Patch`

`typeof(FlareLight).GetMethod(nameof(FlareLight.OnEnable))` · `GetTargetMethod` · `Prefix`

### `FlareSceneSettings_Awake_Patch`

`typeof(FlareSceneSettings).GetMethod(nameof(FlareSceneSettings.Awake))` · `GetTargetMethod` · `Prefix`

### `Flicker_Awake_Patch`

`typeof(Flicker).GetMethod(nameof(Flicker.Awake))` · `GetTargetMethod` · `Prefix`

### `GClass3687_SetResolution_Patch`

`.GetMethod(nameof(GClass3687.SetResolution))` · `GetTargetMethod` · `Prefix`

### `GPUInstancerDetailManager_Awake_Patch`

`typeof(GPUInstancerDetailManager).GetMethod(nameof(GPUInstancerDetailManager.Awake))` · `GetTargetMethod` · `Prefix`

### `GPUInstancerHiZOcclusionGenerator_Awake_Patch`

`typeof(GPUInstancerHiZOcclusionGenerator).GetMethod(nameof(GPUInstancerHiZOcclusionGenerator.Awake))` · `GetTargetMethod` · `Prefix`

### `GPUInstancerManager_Update_Transpiler`

`typeof(GPUInstancerManager).GetMethod(nameof(GPUInstancerManager.Update))` · `GetTargetMethod`

### `GrassInitialization_Awake_Patch`

`.GetMethod(nameof(GrassInitialization.Awake))` · `GetTargetMethod` · `Prefix`

### `LaserBeam_Awake_Patch`

`.GetMethod(nameof(LaserBeam.Awake))` · `GetTargetMethod` · `Prefix`

### `ImpostorsRenderer_OnEnable_Patch`

`typeof(ImpostorsRenderer).GetMethod(nameof(ImpostorsRenderer.OnEnable))` · `GetTargetMethod` · `Prefix`

### `LocalDustParticlesParent_Awake_Patch`

`typeof(LocalDustParticlesParent).GetMethod(nameof(LocalDustParticlesParent.Awake))` · `GetTargetMethod` · `Prefix`

### `ParticleIntensityFromAnimator_Awake_Patch`

`typeof(ParticleIntensityFromAnimator).GetMethod(nameof(ParticleIntensityFromAnimator.Awake))` · `GetTargetMethod` · `Prefix`

### `PerfectCullingCrossSceneGroup_Update_Transpiler`

`typeof(PerfectCullingCrossSceneGroup).GetMethod(nameof(PerfectCullingCrossSceneGroup.Update))` · `GetTargetMethod`

### `RainController_Awake_Patch`

`typeof(RainController).GetMethod(nameof(RainController.Awake))` · `GetTargetMethod` · `Prefix`

### `RainFallDrops_Awake_Patch`

`typeof(RainFallDrops).GetMethod(nameof(RainFallDrops.smethod_0))` · `GetTargetMethod` · `Prefix`

### `ScopeMaskRenderer_Awake_Patch`

`typeof(ScopeMaskRenderer).GetMethod(nameof(ScopeMaskRenderer.Awake))` · `GetTargetMethod` · `Prefix`

### `SingleFlareController_OnEnable_Patch`

`typeof(SingleFlareController).GetMethod(nameof(SingleFlareController.OnEnable))` · `GetTargetMethod` · `Prefix`

### `StaticDeferredDecalRenderer_Awake_Patch`

`typeof(StaticDeferredDecalRenderer).GetMethod(nameof(StaticDeferredDecalRenderer.Awake))` · `GetTargetMethod` · `Prefix`

### `StaticDeferredDecal_OnEnable_Patch`

`.GetMethod(nameof(StaticDeferredDecal.OnEnable))` · `GetTargetMethod` · `Prefix`

### `TextureDecalsPainter_Awake_Patch`

`.GetMethod(nameof(TextureDecalsPainter.Awake))` · `GetTargetMethod` · `Prefix` · `FakeClassFunc`

### `TubeLight_Start_Patch`

`typeof(TubeLight).GetMethod(nameof(TubeLight.Start))` · `GetTargetMethod` · `Prefix`

### `VolumetricLightRenderer_Awake_Patch`

`typeof(VolumetricLightRenderer).GetMethod(nameof(VolumetricLightRenderer.Awake))` · `GetTargetMethod` · `Prefix`

### `WaterRendererv3_OnEnable_Patch`

`typeof(WaterRendererv3).GetMethod(nameof(WaterRendererv3.OnEnable))` · `GetTargetMethod` · `Prefix`

### `ErrorScreen_Show_Patch`

`typeof(ErrorScreen).GetMethod(nameof(ErrorScreen.Show),` · `GetTargetMethod` · `Prefix`

### `Headless_LocalGameCreator_Patch`

`.GetMethod(nameof(TarkovApplication.method_49))` · `GetTargetMethod` · `Prefix` · `CreateFikaGame` · `GetRaidMinutes` · `StartHandler` · `_tarkovApplication` · `_pmcProfile` · `_scavProfile` · `_location` · `HeadlessGame` · `HandleStop` · `ReleaseSingleton`

### `TarkovApplication_method_53_Patch`

`.GetMethod(nameof(TarkovApplication.method_53))` · `GetTargetMethod` · `Prefix`

### `HealthTreatmentScreen_IsAvailable_Patch`

`typeof(HealthTreatmentScreen).GetMethod(nameof(HealthTreatmentScreen.IsAvailable), BindingFlags.Public \| BindingFlags.Static)` · `GetTargetMethod` · `PatchPrefix`

### `LevelSettings_ApplySettings_Transpiler`

`.GetMethod(nameof(LevelSettings.ApplySettings))` · `GetTargetMethod`

### `LevelSettings_ApplyTreeWindSettings_Transpiler`

`.GetMethod(nameof(LevelSettings.ApplyTreeWindSettings))` · `GetTargetMethod`

### `LampController_TurnLights_Transpiler`

`typeof(LampController).GetMethod(nameof(LampController.TurnLights))` · `GetTargetMethod`

### `AmbientLight_RuntimeOptimizePrepare_Patch`

`.GetMethod(nameof(AmbientLight.RuntimeOptimizePrepare))` · `GetTargetMethod` · `Prefix`

### `PerfectCullingCrossSceneSampler_InitializeAutoCulling_Patch`

`.GetMethod(nameof(PerfectCullingCrossSceneSampler.InitializeAutoCulling))` · `GetTargetMethod` · `Prefix`

### `SpatialAudioSystem_Initialize_Patch`

`.GetMethod(nameof(SpatialAudioSystem.Initialize))` · `GetTargetMethod` · `Prefix`

### `StaticDeferredDecalRenderer_UpdateInstancesBuffers_Patch`

`.GetMethod(nameof(StaticDeferredDecalRenderer.UpdateInstancesBuffers))` · `GetTargetMethod` · `Prefix`

### `LocaleFixPatch`

`.GetMethod(nameof(ValidationUtil.Validate))` · `GetTargetMethod` · `Prefix`

### `LocaleManagerClass_String_0_Patch`

`typeof(LocaleManagerClass).GetProperty(nameof(LocaleManagerClass.String_0)).GetSetMethod()` · `GetTargetMethod` · `Prefix`

### `LocaleClass_LoadMainMenuLocale_Patch`

`.GetMethod(nameof(LocaleClass.LoadMainMenuLocale))` · `GetTargetMethod` · `Prefix`

### `LocaleManagerClass_UpdateLocales_Patch`

`typeof(LocaleManagerClass).GetMethod(nameof(LocaleManagerClass.UpdateLocales))` · `GetTargetMethod` · `Prefix`

### `TarkovApplication_method_6_Patch`

`typeof(TarkovApplication).GetMethod(nameof(TarkovApplication.method_6))` · `GetTargetMethod` · `Prefix`

### `MainMenuControllerClass_method_49_Patch`

`.GetMethod(nameof(MainMenuControllerClass.method_49))` · `GetTargetMethod` · `Prefix`

### `MainMenuControllerClass_method_50_Patch`

`.GetMethod(nameof(MainMenuControllerClass.method_50))` · `GetTargetMethod` · `Prefix`

### `MainMenuControllerClass_method_53_Patch`

`.GetMethod(nameof(MainMenuControllerClass.method_53))` · `GetTargetMethod` · `Prefix`

### `MainMenuControllerClass_method_77_Patch`

`.GetMethod(nameof(MainMenuControllerClass.method_77))` · `GetTargetMethod` · `Prefix`

### `MainMenuControllerClass_method_78_Patch`

`typeof(MainMenuControllerClass).GetMethod(nameof(MainMenuControllerClass.method_78))` · `GetTargetMethod` · `Postfix`

### `MessageWindow_Show_Patch`

`.GetMethod(nameof(MessageWindow.Show),` · `GetTargetMethod` · `PatchPostfix`

### `EftBulletClass_method_14_Transpiler`

`.GetMethod(nameof(EftBulletClass.method_14))` · `typeof(Physics).GetMethod(nameof(Physics.SyncTransforms))` · `GetTargetMethod`

### `CustomPlayerLoopSystemsInjector_Injection_Patch`

`typeof(CustomPlayerLoopSystemsInjector).GetMethod(nameof(CustomPlayerLoopSystemsInjector.Injection))` · `GetTargetMethod`

### `Player_method_44_Transpiler`

`.GetMethod(nameof(Player.method_44))` · `GetTargetMethod`

### `Player_method_60_Transpiler`

`.GetMethod(nameof(Player.method_60))` · `GetTargetMethod`

### `Player_method_76_Transpiler`

`.GetMethod(nameof(Player.method_76))` · `GetTargetMethod`

### `ProceduralWeaponAnimation_StartFovCoroutine_Transpiler`

`typeof(ProceduralWeaponAnimation).GetMethod(nameof(ProceduralWeaponAnimation.StartFovCoroutine))` · `GetTargetMethod`

### `IsReflexAvailablePatch`

`.GetMethod(nameof(GClass3692.IsReflexAvailable),` · `GetTargetMethod` · `Prefix`

### `Reflex_Start_Patch`

`.GetMethod("Start", BindingFlags.Instance \| BindingFlags.NonPublic)` · `GetTargetMethod` · `Prefix`

### `SessionResultExitStatusPatch`

`typeof(SessionResultExitStatus).GetMethod(nameof(SessionResultExitStatus.Show),` · `GetTargetMethod` · `PatchPostfix`

### `SettingsPatch`

`.GetMethod(nameof(GClass2304.smethod_2))` · `GetTargetMethod` · `Prefix`

### `SkipRaidSettingsOnlinePvePatch`

`typeof(RaidSettings).GetMethod(nameof(RaidSettings.UpdateOnlinePveRaidStates))` · `GetTargetMethod` · `PatchPrefix`

### `HideoutClass_Init_Patch`

`.GetMethod(nameof(HideoutClass.Init))` · `GetTargetMethod` · `Prefix`

### `MainMenuControllerClass_method_5_Transpiler`

`.GetMethod(nameof(MainMenuControllerClass.Struct438.MoveNext))` · `GetTargetMethod`

### `ValidateFormatPatch1`

`typeof(Texture).GetMethods(BindingFlags.NonPublic \| BindingFlags.Instance)` · `GetTargetMethod` · `Postfix`

### `ValidateFormatPatch2`

`typeof(Texture).GetMethods(BindingFlags.NonPublic \| BindingFlags.Instance)` · `GetTargetMethod` · `Postfix`

### `ValidateFormatPatch3`

`typeof(Texture).GetMethods(BindingFlags.NonPublic \| BindingFlags.Instance)` · `GetTargetMethod` · `Postfix`

### `TriggerBallistic_method_2_Transpiler`

`typeof(TriggerBallistic).GetMethod(nameof(TriggerBallistic.method_2))` · `GetTargetMethod`

### `VRAMPatch1`

`typeof(EnvironmentUIRoot).GetMethod("SetCameraActive")` · `GetTargetMethod` · `Prefix`

### `VRAMPatch2`

`typeof(CameraClass).GetMethod("SetCamera")` · `GetTargetMethod` · `Prefix`

### `VRAMPatch3`

`typeof(CameraClass).GetMethod("GetVRamUsage")` · `GetTargetMethod` · `Prefix`

### `VRAMPatch4`

`typeof(GraphicsSettingsTab).GetMethod("UpdateRecommendedVRAMLabel")` · `GetTargetMethod` · `Prefix`

### `UnderbarrelManagerClass_method_6_Patch`

`.GetMethod(nameof(Player.FirearmController.UnderbarrelManagerClass.method_6))` · `GetTargetMethod` · `Prefix`

### `UnderbarrelManagerClass_method_7_Patch`

`.GetMethod(nameof(Player.FirearmController.UnderbarrelManagerClass.method_7))` · `GetTargetMethod` · `Prefix`

### `WeaponManagerClass_method_3_Patch`

`.GetMethod(nameof(WeaponManagerClass.method_3))` · `GetTargetMethod` · `Prefix`

### `WeaponManagerClass_method_4_Patch`

`.GetMethod(nameof(WeaponManagerClass.method_4))` · `GetTargetMethod` · `Prefix`

### `WindowBreaker_method_11_Transpiler`

`.GetMethod(nameof(WindowBreaker.method_11))` · `GetTargetMethod`

### `FikaHeadlessPlugin`

`UpdateRate = Config.Bind("Headless", "Update Rate", 60,` · `RAMCleanInterval = Config.Bind("Headless", "RAM Clean Interval", 15,` · `ShouldBotsSleep = Config.Bind("Headless", "Bot sleeping", false,` · `ShouldDestroyGraphics = Config.Bind("Headless", "Destroy Graphics", true,` · `DestroyRenderersOnSceneLoad = Config.Bind("Headless", "Destroy Renderers", true,` · `HeadlessVersion` · `Instance` · `FikaHeadlessLogger` · `CanHost` · `CurrentRaidCount` · `_fikaHeadlessWebSocket` · `_gcCounter` · `_gcPoint` · `_invalidPluginsFound` · `_restartAfterAmountOfRaids` · `_hasVerified` · `RAMCleanInterval` · `ShouldDestroyGraphics` · `DestroyRenderersOnSceneLoad` · `Awake` · `TrySetConsoleTitle` · `DisableSPTPatches` · `DisableFikaCorePatches` · `StartDebugGame` · `CleanupLogFiles` · `SetupConfig` · `OnFikaStartRaid` · `RunPluginValidation` · `CreateHeadlessWebsocket` · `VerifyPlugins` · `BeginFikaStartRaid` · `WaitForPlayersToConnect` · `OnReady` · `ToggleFramelimit` · `GetHeadlessRestartAfterRaidAmount`

### `FileHandler`

`_pngEncoder` · `_pictureData` · `CreatePictureStream` · `HandleBundleFile` · `HandleAssetsFile`

### `Program`

`_signatureLength` · `_fileLock` · `_runningDirectory` · `_parallelOptions` · `_replacementImage` · `Main` · `RunPreChecks` · `CacheReplacements` · `RenameModFiles` · `RenameAndDeleteFiles` · `ProcessFiles` · `ProcessFile` · `IsValidFile` · `GetAllFiles`

### `FikaHeadlessTransitController`

`IsEvent` · `_localRaidSettings` · `_server` · `_playersInTransitZone` · `_headlessTransit` · `_transittedPlayers` · `_usedPoint` · `HeadlessOnPlayerEnter` · `method_11` · `method_10` · `method_9` · `HeadlessOnPlayerExit` · `InactivePointNotification` · `Sizes` · `Timers` · `InteractWithTransit` · `CheckForPlayers` · `ExtractHeadlessClient` · `DelayHeadlessExtract` · `StopHeadlessGameFromTransit` · `Dispose` · `Init`

### `HeadlessGame`

`ExtractedPlayers` · `ExitStatus` · `ExitLocation` · `_logger` · `BackendSession` · `GameController` · `GameWorld` · `_localRaidSettings` · `_exitCallback` · `_location` · `_tarkovDateTime` · `_dateTime` · `_voipDistance` · `_factoryTimes` · `HandleLocationData` · `DoWeatherThings` · `Init` · `RunMemoryCleanup` · `InitializeCameraAndUnloadAssets` · `FinishRaidSetup` · `FinishHeadlessRaidSetup` · `StartBotSystemsAndCountdown` · `LoadLoot` · `HandleProgress` · `StaticUpdateFunction` · `GetResourceKeys` · `IsItemSpecialContainer` · `IsLootItemContainer` · `ItemFromPositionClass` · `IsHeard` · `ReportAbuse` · `Stop` · `CleanUp` · `FixedUpdate`

### `None`

`HeadlessGameController` · `SetupEventsAndExfils` · `ActivateBots` · `CreateSpawnSystem` · `WaitForHeadlessInit` · `InitializeTransitSystem`

### `HeadlessClientMovementContext`

`ApplyGravity` · `DirectApplyMotion`

### `HeadlessMovementContext`

`_onMotion` · `DirectApplyMotion`

### `HeadlessRaidController`

`FixedUpdate`

### `HeadlessWebSocket`

`_logger` · `Host` · `Url` · `SessionId` · `_webSocket` · `_attempts` · `Connect` · `Close` · `WebSocket_OnOpen` · `WebSocket_OnMessage` · `WebSocket_OnError` · `WebSocket_OnClose` · `RetryConnect`

### `AudioSource_Play_Transpiler`

`GetTargetMethod`

### `BetterAudio_LimitedPlay_Transpiler`

`GetTargetMethod`

### `LoadScenePatch`

`GetTargetMethod` · `Postfix`

### `SceneModificationHandler`

`WaitForSceneLoad` · `ModifyLoadedScene` · `_protectedComponents` · `DestroyRenderers`

### `GClass3887_HasItems_Patch`

`GetTargetMethod` · `Prefix`

### `HeadlessPatch`

`GetTargetMethod` · `PatchPrefix`

### `LampSystem_HasUpdate_Transpiler`

`GetTargetMethod`

### `ReflexHelper_IsReflexAvailable_Patch`

`GetTargetMethod` · `Prefix`

### `FikaHeadlessSettingsManager`

`_hasSet` · `Initalize` · `SetSettings`

### `TOD_Sky_Headless_Patch`

`GetTargetMethod` · `Prefix`

## Apêndice — complemento

Lista só para cobertura. O comportamento está descrito nas seções acima.

### `HeadlessGame`

`Create` · `num`

### `HeadlessClientMovementContext`

`Create`

### `HeadlessMovementContext`

`Create`

### `CustomPlayerLoopSystemsInjector_Injection_Patch`

`Transpile`

### Arquivos com "- Copy" no nome

Dois patches estão em arquivos copiados, com espaço no nome: `AudioSourceCulling_method_1_Transpiler` (`typeof(AudioSourceCulling).GetMethod(nameof(AudioSourceCulling.method_1))`), que corta áudio, e `LocaleManagerClass_method_4_Patch` (`typeof(LocaleManagerClass).GetMethod(nameof(LocaleManagerClass.method_4))`), que mexe nos textos traduzidos. Nada ligado a bots.
