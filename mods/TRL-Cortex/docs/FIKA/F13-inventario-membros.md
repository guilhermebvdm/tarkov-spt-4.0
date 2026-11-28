# Inventário — FIKA F13

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/mods/FIKA/original`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **155** · Linhas: **6105**
- Tipos: **153**
- Ocorrências de patch (atributos + alvos): **277**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **5**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `Fika-Headless/Fika.Headless.AssetNuker/FileHandler.cs` | 132 | FileHandler | | |
| `Fika-Headless/Fika.Headless.AssetNuker/Program.cs` | 187 | Program | | |
| `Fika-Headless/Fika.Headless/Classes/FikaHeadlessTransitController.cs` | 353 | FikaHeadlessTransitController | | |
| `Fika-Headless/Fika.Headless/Classes/GameMode/HeadlessGame.cs` | 673 | HeadlessGame, UpdateType | | |
| `Fika-Headless/Fika.Headless/Classes/GameMode/HeadlessGameController.cs` | 160 | — | | |
| `Fika-Headless/Fika.Headless/Classes/HeadlessClientMovementContext.cs` | 23 | HeadlessClientMovementContext | | |
| `Fika-Headless/Fika.Headless/Classes/HeadlessMovementContext.cs` | 28 | HeadlessMovementContext | | |
| `Fika-Headless/Fika.Headless/Classes/HeadlessRaidController.cs` | 12 | HeadlessRaidController | | |
| `Fika-Headless/Fika.Headless/Classes/HeadlessWebSocket.cs` | 139 | HeadlessWebSocket | | |
| `Fika-Headless/Fika.Headless/FikaHeadlessPlugin.cs` | 611 | FikaHeadlessPlugin | | |
| `Fika-Headless/Fika.Headless/GlobalUsings.cs` | 3 | — | | |
| `Fika-Headless/Fika.Headless/Patches/Airdrop/AirdropEventClass_FlareSuccessEventHandler_Patch.cs` | 36 | AirdropEventClass_FlareSuccessEventHandler_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/Audio/AmbientPlayerAutoPanner_Awake_Patch.cs` | 21 | AmbientPlayerAutoPanner_Awake_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/Audio/AmbientSoundPlayer_Awake_Patch.cs` | 20 | AmbientSoundPlayer_Awake_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/Audio/AudioSource_Play_Transpiler.cs` | 24 | AudioSource_Play_Transpiler | | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BaseAmbientSoundPlayer_Awake_Patch.cs` | 20 | BaseAmbientSoundPlayer_Awake_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BaseAmbientSoundPlayer_Stop_Transpiler.cs` | 22 | BaseAmbientSoundPlayer_Stop_Transpiler | | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BaseRandomAmbientSoundPlayer_Awake_Patch.cs` | 20 | EventLoopPlayer_Awake_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BaseSpatialAudioPortal_Awake_Transpiler - Copy.cs` | 21 | AudioSourceCulling_method_1_Transpiler | | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BaseSpatialAudioPortal_Awake_Transpiler.cs` | 22 | BaseSpatialAudioPortal_Awake_Transpiler | | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_AddToAudioSourceQueue_Transpiler.cs` | 21 | BetterAudio_AddToAudioSourceQueue_Transpiler | | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_BorrowWeaponAudioQueue_Transpiler.cs` | 22 | BetterAudio_BorrowWeaponAudioQueue_Transpiler | | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_GetSource1_Transpiler.cs` | 32 | — | | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_GetSource2_Transpiler.cs` | 32 | — | | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_LimitedPlayNonSpatial_Transpiler.cs` | 21 | BetterAudio_LimitedPlayNonSpatial_Transpiler | | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_LimitedPlay_Transpiler.cs` | 25 | BetterAudio_LimitedPlay_Transpiler | | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayAtPoint1_Transpiler.cs` | 25 | BetterAudio_PlayAtPoint1_Transpiler | | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayAtPoint2_Transpiler.cs` | 24 | BetterAudio_PlayAtPoint2_Transpiler | | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayAtPoint3_Transpiler.cs` | 25 | BetterAudio_PlayAtPoint3_Transpiler | | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayAtPoint4_Transpiler.cs` | 25 | BetterAudio_PlayAtPoint4_Transpiler | | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayAtPointDelayed1_Transpiler.cs` | 25 | BetterAudio_PlayAtPointDelayed1_Transpiler | | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayAtPointDelayed2_Transpiler.cs` | 26 | BetterAudio_PlayAtPointDelayed2_Transpiler | | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayAtPointDistant_Transpiler.cs` | 22 | BetterAudio_PlayAtPointDistant_Transpiler | | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayDropItem1_Transpiler.cs` | 22 | BetterAudio_PlayDropItem1_Transpiler | | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayDropItem2_Transpiler.cs` | 22 | BetterAudio_PlayDropItem2_Transpiler | | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayNonspatial_Transpiler.cs` | 21 | BetterAudio_PlayNonspatial_Transpiler | | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_StartTinnitusEffect_Transpiler.cs` | 21 | BetterAudio_StartTinnitusEffect_Transpiler | | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_TryPlayAtPoint_Transpiler.cs` | 22 | BetterAudio_TryPlayAtPoint_Transpiler | | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_Update_Transpiler.cs` | 22 | BetterAudio_Update_Transpiler | | |
| `Fika-Headless/Fika.Headless/Patches/Audio/EventLoopPlayer_Awake_Patch.cs` | 20 | BaseRandomAmbientSoundPlayer_Awake_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/Audio/EventRandomPlayer_Awake_Patch.cs` | 20 | EventRandomPlayer_Awake_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/Audio/LoopAmbientSoundPlayer_Awake_Patch.cs` | 20 | LoopAmbientSoundPlayer_Awake_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/Audio/SeasonAmbientSoundPlayer_Awake_Patch.cs` | 20 | SeasonAmbientSoundPlayer_Awake_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/Audio/SeasonLoopAmbientSoundPlayer_Awake_Patch.cs` | 20 | SeasonLoopAmbientSoundPlayer_Awake_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/Audio/SoundPlayerRandomPointComponent_Awake_Patch.cs` | 20 | SoundPlayerRandomPointComponent_Awake_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/Audio/TarkovApplication_method_43_Patch.cs` | 35 | TarkovApplication_method_43_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/Audio/Tripwire/GClass2581_PlayCollisionSound_Transpiler.cs` | 22 | GClass2581_PlayCollisionSound_Transpiler | | |
| `Fika-Headless/Fika.Headless/Patches/Audio/Tripwire/GClass2581_PlayFuzeSound_Transpiler.cs` | 22 | GClass2581_PlayFuzeSound_Transpiler | | |
| `Fika-Headless/Fika.Headless/Patches/Audio/Tripwire/GClass2581_PlayPinSound_Transpiler.cs` | 22 | GClass2581_PlayPinSound_Transpiler | | |
| `Fika-Headless/Fika.Headless/Patches/Audio/Tripwire/GClass2581_PlayPlantSound_Transpiler.cs` | 22 | GClass2581_PlayPlantSound_Transpiler | | |
| `Fika-Headless/Fika.Headless/Patches/Audio/WindowBreaker_method_22_Transpiler.cs` | 23 | WindowBreaker_method_22_Transpiler | | |
| `Fika-Headless/Fika.Headless/Patches/Audio/WindowBreaker_method_23_Transpiler.cs` | 23 | WindowBreaker_method_23_Transpiler | | |
| `Fika-Headless/Fika.Headless/Patches/Audio/WorldInteractiveObject_PlaySoundAtPoint_Transpiler.cs` | 22 | WorldInteractiveObject_PlaySoundAtPoint_Transpiler | | |
| `Fika-Headless/Fika.Headless/Patches/BTR/BTRControllerClass_method_18_Transpiler.cs` | 25 | BTRControllerClass_method_18_Transpiler | | |
| `Fika-Headless/Fika.Headless/Patches/BTR/BTRControllerClass_method_19_Transpiler.cs` | 25 | BTRControllerClass_method_19_Transpiler | | |
| `Fika-Headless/Fika.Headless/Patches/BTR/BtrSoundController_UpdateImpactPlayers_Patch.cs` | 24 | BtrSoundController_UpdateImpactPlayers_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/BaseGrenadeHansController_vmethod_0_Transpiler.cs` | 23 | BaseGrenadeHansController_vmethod_0_Transpiler | | |
| `Fika-Headless/Fika.Headless/Patches/BotStandBy_Update_Transpiler.cs` | 26 | BotStandBy_Update_Transpiler | | |
| `Fika-Headless/Fika.Headless/Patches/CarExtraction_Update_Patch.cs` | 21 | CarExtraction_Update_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/Class444_Run_Patch.cs` | 24 | Class444_Run_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/ConsoleScreen_OnProfileReceive_Patch.cs` | 45 | ConsoleScreen_OnProfileReceive_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/CoopPlayer_CreateMovementContext_Patch.cs` | 31 | CoopPlayer_CreateMovementContext_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/DLSS/DLSSPatch1.cs` | 23 | DLSSPatch1 | | |
| `Fika-Headless/Fika.Headless/Patches/DLSS/DLSSPatch2.cs` | 22 | DLSSPatch2 | | |
| `Fika-Headless/Fika.Headless/Patches/DLSS/DLSSPatch3.cs` | 22 | DLSSPatch3 | | |
| `Fika-Headless/Fika.Headless/Patches/DLSS/DLSSPatch4.cs` | 27 | DLSSPatch4 | | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/AmbientLight_Start_Patch.cs` | 19 | AmbientLight_Start_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/AnticheatMipMapChecker_Awake_Patch.cs` | 20 | AnticheatMipMapChecker_Awake_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/CameraNuker_Patch.cs` | 77 | CameraNuker | | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/CloudController_Patches.cs` | 34 | CloudController_OnEnable_Patch, CloudController_UpdateAmbient_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/ControlledLampGroup_Start_Patch.cs` | 19 | ControlledLampGroup_Start_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/DistantShadow_Patches.cs` | 34 | DistantShadow_Awake_Patch, DistantShadow_Update_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/DistortRenderer_Start_Patch.cs` | 19 | DistortRenderer_Start_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/EffectsController_method_0_Patch.cs` | 21 | EffectsController_method_0_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/FlareLight_OnEnable_Patch.cs` | 20 | FlareLight_OnEnable_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/FlareSceneSettings_Awake_Patch.cs` | 20 | FlareSceneSettings_Awake_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/Flicker_Awake_Patch.cs` | 20 | Flicker_Awake_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/GClass3687_SetResolution_Patch.cs` | 19 | GClass3687_SetResolution_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/GPUInstancerDetailManager_Awake_Patch.cs` | 20 | GPUInstancerDetailManager_Awake_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/GPUInstancerHiZOcclusionGenerator_Awake_Patch.cs` | 20 | GPUInstancerHiZOcclusionGenerator_Awake_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/GPUInstancerManager_Update_Transpiler.cs` | 22 | GPUInstancerManager_Update_Transpiler | | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/GrassInitialization_Awake_Patch.cs` | 21 | GrassInitialization_Awake_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/GrassInitialization_OnEnable_Patch.cs` | 22 | LaserBeam_Awake_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/ImpostorsRenderer_OnEnable_Patch.cs` | 23 | ImpostorsRenderer_OnEnable_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/LoadScenePatch.cs` | 131 | LoadScenePatch, SceneModificationHandler | | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/LocalDustParticlesParent_Awake_Patch.cs` | 19 | LocalDustParticlesParent_Awake_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/ParticleIntensityFromAnimator_Awake_Patch.cs` | 20 | ParticleIntensityFromAnimator_Awake_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/PerfectCullingCrossSceneGroup_Update_Transpiler.cs` | 22 | PerfectCullingCrossSceneGroup_Update_Transpiler | | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/RainController_Awake_Patch.cs` | 19 | RainController_Awake_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/RainFallDrops_Awake_Patch.cs` | 19 | RainFallDrops_Awake_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/ScopeMaskRenderer_Awake_Patch.cs` | 20 | ScopeMaskRenderer_Awake_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/SingleFlareController_OnEnable_Patch.cs` | 19 | SingleFlareController_OnEnable_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/StaticDeferredDecalRenderer_Awake_Patch.cs` | 19 | StaticDeferredDecalRenderer_Awake_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/StaticDeferredDecal_OnEnable_Patch.cs` | 21 | StaticDeferredDecal_OnEnable_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/TextureDecalsPainter_Awake_Patch.cs` | 26 | TextureDecalsPainter_Awake_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/TubeLight_Start_Patch.cs` | 19 | TubeLight_Start_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/VolumetricLightRenderer_Awake_Patch.cs` | 19 | VolumetricLightRenderer_Awake_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/WaterRendererv3_OnEnable_Patch.cs` | 20 | WaterRendererv3_OnEnable_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/ErrorScreen_Show_Patch.cs` | 30 | ErrorScreen_Show_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/GClass3887_HasItems_Patch.cs` | 22 | GClass3887_HasItems_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/GameMode/Headless_LocalGameCreator_Patch.cs` | 178 | Headless_LocalGameCreator_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/GameMode/TarkovApplication_method_53_Patch.cs` | 22 | TarkovApplication_method_53_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/GameWorld_OnGameStarted_Patch.cs` | 35 | — | | |
| `Fika-Headless/Fika.Headless/Patches/HeadlessPatch.cs` | 22 | HeadlessPatch | | |
| `Fika-Headless/Fika.Headless/Patches/HealthTreatmentScreen_IsAvailable_Patch.cs` | 20 | HealthTreatmentScreen_IsAvailable_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/LevelSettings_ApplySettings_Transpiler.cs` | 25 | LevelSettings_ApplySettings_Transpiler | | |
| `Fika-Headless/Fika.Headless/Patches/LevelSettings_ApplyTreeWindSettings_Transpiler.cs` | 25 | LevelSettings_ApplyTreeWindSettings_Transpiler | | |
| `Fika-Headless/Fika.Headless/Patches/Lighting/LampController_TurnLights_Transpiler.cs` | 22 | LampController_TurnLights_Transpiler | | |
| `Fika-Headless/Fika.Headless/Patches/Lighting/LampSystem_HasUpdate_Transpiler.cs` | 24 | LampSystem_HasUpdate_Transpiler | | |
| `Fika-Headless/Fika.Headless/Patches/LoadingPatches/AmbientLight_RuntimeOptimizePrepare_Patch.cs` | 19 | AmbientLight_RuntimeOptimizePrepare_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/LoadingPatches/PerfectCullingCrossSceneSampler_InitializeAutoCulling_Patch.cs` | 22 | PerfectCullingCrossSceneSampler_InitializeAutoCulling_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/LoadingPatches/SpatialAudioSystem_Initialize_Patch.cs` | 22 | SpatialAudioSystem_Initialize_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/LoadingPatches/StaticDeferredDecalRenderer_UpdateInstancesBuffers_Patch.cs` | 19 | StaticDeferredDecalRenderer_UpdateInstancesBuffers_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/LocaleFixPatch.cs` | 23 | LocaleFixPatch | | |
| `Fika-Headless/Fika.Headless/Patches/LocaleManagerClass_String_0_Patch.cs` | 20 | LocaleManagerClass_String_0_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/Locales/LocaleClass_LoadMainMenuLocale_Patch.cs` | 22 | LocaleClass_LoadMainMenuLocale_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/Locales/LocaleManagerClass_UpdateLocales_Patch - Copy.cs` | 19 | LocaleManagerClass_method_4_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/Locales/LocaleManagerClass_UpdateLocales_Patch.cs` | 18 | LocaleManagerClass_UpdateLocales_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/Locales/TarkovApplication_method_6_Patch.cs` | 21 | TarkovApplication_method_6_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/MainMenuControllerClass_method_49_Patch.cs` | 24 | MainMenuControllerClass_method_49_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/MainMenuControllerClass_method_50_Patch.cs` | 23 | MainMenuControllerClass_method_50_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/MainMenuControllerClass_method_53_Patch.cs` | 23 | MainMenuControllerClass_method_53_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/MainMenuControllerClass_method_77_Patch.cs` | 22 | MainMenuControllerClass_method_77_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/MainMenuControllerClass_method_78_Patch.cs` | 25 | MainMenuControllerClass_method_78_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/MessageWindow_Show_Patch.cs` | 26 | MessageWindow_Show_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/PhysicsPatches/EftBulletClass_method_14_Transpiler.cs` | 31 | EftBulletClass_method_14_Transpiler | | |
| `Fika-Headless/Fika.Headless/Patches/PlayerLoopSystems/CustomPlayerLoopSystemsInjector_Injection_Patch.cs` | 25 | CustomPlayerLoopSystemsInjector_Injection_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/PlayerPatches/Player_VisualPass_Patch.cs` | 49 | — | | |
| `Fika-Headless/Fika.Headless/Patches/PlayerPatches/Player_method_44_Transpiler.cs` | 23 | Player_method_44_Transpiler | | |
| `Fika-Headless/Fika.Headless/Patches/PlayerPatches/Player_method_60_Transpiler.cs` | 23 | Player_method_60_Transpiler | | |
| `Fika-Headless/Fika.Headless/Patches/PlayerPatches/Player_method_76_Transpiler.cs` | 23 | Player_method_76_Transpiler | | |
| `Fika-Headless/Fika.Headless/Patches/ProceduralWeaponAnimation_StartFovCoroutine_Transpiler.cs` | 31 | ProceduralWeaponAnimation_StartFovCoroutine_Transpiler | | |
| `Fika-Headless/Fika.Headless/Patches/ReflexPatches/IsReflexAvailablePatch.cs` | 25 | IsReflexAvailablePatch | | |
| `Fika-Headless/Fika.Headless/Patches/ReflexPatches/ReflexHelper_IsReflexAvailable_Patch.cs` | 24 | ReflexHelper_IsReflexAvailable_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/ReflexPatches/Reflex_Start_Patch.cs` | 21 | Reflex_Start_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/SessionResultExitStatus_Show_Patchcs.cs` | 23 | SessionResultExitStatusPatch | | |
| `Fika-Headless/Fika.Headless/Patches/SettingsPatch.cs` | 117 | SettingsPatch, FikaHeadlessSettingsManager | | |
| `Fika-Headless/Fika.Headless/Patches/SkipRaidSettingsOnlinePvePatch.cs` | 19 | SkipRaidSettingsOnlinePvePatch | | |
| `Fika-Headless/Fika.Headless/Patches/TODPatches/TOD_Sky_Headless_Patch.cs` | 21 | TOD_Sky_Headless_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/TarkovAppPatches/HideoutClass_Init_Patch.cs` | 24 | HideoutClass_Init_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/TarkovAppPatches/MainMenuControllerClass_method_5_Transpiler.cs` | 33 | MainMenuControllerClass_method_5_Transpiler | | |
| `Fika-Headless/Fika.Headless/Patches/TextureValidateFormat/TextureValidateFormatPatch1.cs` | 31 | ValidateFormatPatch1 | | |
| `Fika-Headless/Fika.Headless/Patches/TextureValidateFormat/TextureValidateFormatPatch2.cs` | 31 | ValidateFormatPatch2 | | |
| `Fika-Headless/Fika.Headless/Patches/TextureValidateFormat/TextureValidateFormatPatch3.cs` | 32 | ValidateFormatPatch3 | | |
| `Fika-Headless/Fika.Headless/Patches/Triggers/TriggerBallistic_method_2_Transpiler.cs` | 22 | TriggerBallistic_method_2_Transpiler | | |
| `Fika-Headless/Fika.Headless/Patches/VRAM/VRAMPatch1.cs` | 25 | VRAMPatch1 | | |
| `Fika-Headless/Fika.Headless/Patches/VRAM/VRAMPatch2.cs` | 32 | VRAMPatch2 | | |
| `Fika-Headless/Fika.Headless/Patches/VRAM/VRAMPatch3.cs` | 21 | VRAMPatch3 | | |
| `Fika-Headless/Fika.Headless/Patches/VRAM/VRAMPatch4.cs` | 22 | VRAMPatch4 | | |
| `Fika-Headless/Fika.Headless/Patches/WeaponManagerClassPatches/UnderbarrelManagerClass_method_6_Patch.cs` | 21 | UnderbarrelManagerClass_method_6_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/WeaponManagerClassPatches/UnderbarrelManagerClass_method_7_Patch.cs` | 21 | UnderbarrelManagerClass_method_7_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/WeaponManagerClassPatches/WeaponManagerClass_method_3_Patch.cs` | 20 | WeaponManagerClass_method_3_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/WeaponManagerClassPatches/WeaponManagerClass_method_4_Patch.cs` | 20 | WeaponManagerClass_method_4_Patch | | |
| `Fika-Headless/Fika.Headless/Patches/WindowBreaker_method_11_Transpiler.cs` | 39 | WindowBreaker_method_11_Transpiler | | |
| `Fika-Headless/Properties/AssemblyInfo.cs` | 9 | — | | |

## 2. Tipos

| Arquivo:linha | Tipo | Nome | Modificadores | Herda/implementa | Coberto em |
|---|---|---|---|---|---|
| `Fika-Headless/Fika.Headless.AssetNuker/FileHandler.cs:9` | class | `FileHandler` | internal static |  | |
| `Fika-Headless/Fika.Headless.AssetNuker/Program.cs:14` | class | `Program` | internal |  | |
| `Fika-Headless/Fika.Headless/Classes/FikaHeadlessTransitController.cs:22` | class | `FikaHeadlessTransitController` | public | TransitControllerAbstractClass | |
| `Fika-Headless/Fika.Headless/Classes/GameMode/HeadlessGame.cs:39` | class | `HeadlessGame` | public | AbstractGame, IFikaGame, IClientHearingTable | |
| `Fika-Headless/Fika.Headless/Classes/GameMode/HeadlessGame.cs:546` | class | `UpdateType` | private |  | |
| `Fika-Headless/Fika.Headless/Classes/HeadlessClientMovementContext.cs:6` | class | `HeadlessClientMovementContext` | public | MovementContext | |
| `Fika-Headless/Fika.Headless/Classes/HeadlessMovementContext.cs:7` | class | `HeadlessMovementContext` | public | MovementContext | |
| `Fika-Headless/Fika.Headless/Classes/HeadlessRaidController.cs:6` | class | `HeadlessRaidController` | public | MonoBehaviour | |
| `Fika-Headless/Fika.Headless/Classes/HeadlessWebSocket.cs:14` | class | `HeadlessWebSocket` | public |  | |
| `Fika-Headless/Fika.Headless/FikaHeadlessPlugin.cs:48` | class | `FikaHeadlessPlugin` | public | BaseUnityPlugin | |
| `Fika-Headless/Fika.Headless/Patches/Airdrop/AirdropEventClass_FlareSuccessEventHandler_Patch.cs:11` | class | `AirdropEventClass_FlareSuccessEventHandler_Patch` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/Audio/AmbientPlayerAutoPanner_Awake_Patch.cs:8` | class | `AmbientPlayerAutoPanner_Awake_Patch` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/Audio/AmbientSoundPlayer_Awake_Patch.cs:7` | class | `AmbientSoundPlayer_Awake_Patch` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/Audio/AudioSource_Play_Transpiler.cs:10` | class | `AudioSource_Play_Transpiler` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BaseAmbientSoundPlayer_Awake_Patch.cs:7` | class | `BaseAmbientSoundPlayer_Awake_Patch` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BaseAmbientSoundPlayer_Stop_Transpiler.cs:10` | class | `BaseAmbientSoundPlayer_Stop_Transpiler` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BaseRandomAmbientSoundPlayer_Awake_Patch.cs:7` | class | `EventLoopPlayer_Awake_Patch` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BaseSpatialAudioPortal_Awake_Transpiler - Copy.cs:9` | class | `AudioSourceCulling_method_1_Transpiler` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BaseSpatialAudioPortal_Awake_Transpiler.cs:10` | class | `BaseSpatialAudioPortal_Awake_Transpiler` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_AddToAudioSourceQueue_Transpiler.cs:9` | class | `BetterAudio_AddToAudioSourceQueue_Transpiler` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_BorrowWeaponAudioQueue_Transpiler.cs:9` | class | `BetterAudio_BorrowWeaponAudioQueue_Transpiler` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_LimitedPlayNonSpatial_Transpiler.cs:9` | class | `BetterAudio_LimitedPlayNonSpatial_Transpiler` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_LimitedPlay_Transpiler.cs:10` | class | `BetterAudio_LimitedPlay_Transpiler` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayAtPoint1_Transpiler.cs:10` | class | `BetterAudio_PlayAtPoint1_Transpiler` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayAtPoint2_Transpiler.cs:10` | class | `BetterAudio_PlayAtPoint2_Transpiler` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayAtPoint3_Transpiler.cs:10` | class | `BetterAudio_PlayAtPoint3_Transpiler` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayAtPoint4_Transpiler.cs:10` | class | `BetterAudio_PlayAtPoint4_Transpiler` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayAtPointDelayed1_Transpiler.cs:10` | class | `BetterAudio_PlayAtPointDelayed1_Transpiler` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayAtPointDelayed2_Transpiler.cs:11` | class | `BetterAudio_PlayAtPointDelayed2_Transpiler` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayAtPointDistant_Transpiler.cs:9` | class | `BetterAudio_PlayAtPointDistant_Transpiler` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayDropItem1_Transpiler.cs:10` | class | `BetterAudio_PlayDropItem1_Transpiler` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayDropItem2_Transpiler.cs:10` | class | `BetterAudio_PlayDropItem2_Transpiler` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayNonspatial_Transpiler.cs:9` | class | `BetterAudio_PlayNonspatial_Transpiler` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_StartTinnitusEffect_Transpiler.cs:9` | class | `BetterAudio_StartTinnitusEffect_Transpiler` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_TryPlayAtPoint_Transpiler.cs:9` | class | `BetterAudio_TryPlayAtPoint_Transpiler` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_Update_Transpiler.cs:9` | class | `BetterAudio_Update_Transpiler` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/Audio/EventLoopPlayer_Awake_Patch.cs:7` | class | `BaseRandomAmbientSoundPlayer_Awake_Patch` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/Audio/EventRandomPlayer_Awake_Patch.cs:7` | class | `EventRandomPlayer_Awake_Patch` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/Audio/LoopAmbientSoundPlayer_Awake_Patch.cs:7` | class | `LoopAmbientSoundPlayer_Awake_Patch` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/Audio/SeasonAmbientSoundPlayer_Awake_Patch.cs:7` | class | `SeasonAmbientSoundPlayer_Awake_Patch` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/Audio/SeasonLoopAmbientSoundPlayer_Awake_Patch.cs:7` | class | `SeasonLoopAmbientSoundPlayer_Awake_Patch` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/Audio/SoundPlayerRandomPointComponent_Awake_Patch.cs:7` | class | `SoundPlayerRandomPointComponent_Awake_Patch` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/Audio/TarkovApplication_method_43_Patch.cs:10` | class | `TarkovApplication_method_43_Patch` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/Audio/Tripwire/GClass2581_PlayCollisionSound_Transpiler.cs:9` | class | `GClass2581_PlayCollisionSound_Transpiler` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/Audio/Tripwire/GClass2581_PlayFuzeSound_Transpiler.cs:9` | class | `GClass2581_PlayFuzeSound_Transpiler` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/Audio/Tripwire/GClass2581_PlayPinSound_Transpiler.cs:9` | class | `GClass2581_PlayPinSound_Transpiler` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/Audio/Tripwire/GClass2581_PlayPlantSound_Transpiler.cs:9` | class | `GClass2581_PlayPlantSound_Transpiler` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/Audio/WindowBreaker_method_22_Transpiler.cs:10` | class | `WindowBreaker_method_22_Transpiler` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/Audio/WindowBreaker_method_23_Transpiler.cs:10` | class | `WindowBreaker_method_23_Transpiler` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/Audio/WorldInteractiveObject_PlaySoundAtPoint_Transpiler.cs:10` | class | `WorldInteractiveObject_PlaySoundAtPoint_Transpiler` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/BTR/BTRControllerClass_method_18_Transpiler.cs:12` | class | `BTRControllerClass_method_18_Transpiler` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/BTR/BTRControllerClass_method_19_Transpiler.cs:12` | class | `BTRControllerClass_method_19_Transpiler` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/BTR/BtrSoundController_UpdateImpactPlayers_Patch.cs:10` | class | `BtrSoundController_UpdateImpactPlayers_Patch` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/BaseGrenadeHansController_vmethod_0_Transpiler.cs:10` | class | `BaseGrenadeHansController_vmethod_0_Transpiler` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/BotStandBy_Update_Transpiler.cs:13` | class | `BotStandBy_Update_Transpiler` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/CarExtraction_Update_Patch.cs:7` | class | `CarExtraction_Update_Patch` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/Class444_Run_Patch.cs:10` | class | `Class444_Run_Patch` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/ConsoleScreen_OnProfileReceive_Patch.cs:10` | class | `ConsoleScreen_OnProfileReceive_Patch` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/CoopPlayer_CreateMovementContext_Patch.cs:9` | class | `CoopPlayer_CreateMovementContext_Patch` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/DLSS/DLSSPatch1.cs:8` | class | `DLSSPatch1` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/DLSS/DLSSPatch2.cs:7` | class | `DLSSPatch2` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/DLSS/DLSSPatch3.cs:7` | class | `DLSSPatch3` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/DLSS/DLSSPatch4.cs:7` | class | `DLSSPatch4` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/AmbientLight_Start_Patch.cs:6` | class | `AmbientLight_Start_Patch` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/AnticheatMipMapChecker_Awake_Patch.cs:6` | class | `AnticheatMipMapChecker_Awake_Patch` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/CameraNuker_Patch.cs:10` | class | `CameraNuker` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/CloudController_Patches.cs:7` | class | `CloudController_OnEnable_Patch` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/CloudController_Patches.cs:22` | class | `CloudController_UpdateAmbient_Patch` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/ControlledLampGroup_Start_Patch.cs:6` | class | `ControlledLampGroup_Start_Patch` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/DistantShadow_Patches.cs:6` | class | `DistantShadow_Awake_Patch` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/DistantShadow_Patches.cs:22` | class | `DistantShadow_Update_Patch` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/DistortRenderer_Start_Patch.cs:6` | class | `DistortRenderer_Start_Patch` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/EffectsController_method_0_Patch.cs:8` | class | `EffectsController_method_0_Patch` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/FlareLight_OnEnable_Patch.cs:7` | class | `FlareLight_OnEnable_Patch` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/FlareSceneSettings_Awake_Patch.cs:7` | class | `FlareSceneSettings_Awake_Patch` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/Flicker_Awake_Patch.cs:7` | class | `Flicker_Awake_Patch` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/GClass3687_SetResolution_Patch.cs:6` | class | `GClass3687_SetResolution_Patch` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/GPUInstancerDetailManager_Awake_Patch.cs:7` | class | `GPUInstancerDetailManager_Awake_Patch` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/GPUInstancerHiZOcclusionGenerator_Awake_Patch.cs:7` | class | `GPUInstancerHiZOcclusionGenerator_Awake_Patch` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/GPUInstancerManager_Update_Transpiler.cs:10` | class | `GPUInstancerManager_Update_Transpiler` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/GrassInitialization_Awake_Patch.cs:7` | class | `GrassInitialization_Awake_Patch` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/GrassInitialization_OnEnable_Patch.cs:6` | class | `LaserBeam_Awake_Patch` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/ImpostorsRenderer_OnEnable_Patch.cs:10` | class | `ImpostorsRenderer_OnEnable_Patch` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/LoadScenePatch.cs:12` | class | `LoadScenePatch` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/LoadScenePatch.cs:29` | class | `SceneModificationHandler` | public | MonoBehaviour | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/LocalDustParticlesParent_Awake_Patch.cs:6` | class | `LocalDustParticlesParent_Awake_Patch` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/ParticleIntensityFromAnimator_Awake_Patch.cs:7` | class | `ParticleIntensityFromAnimator_Awake_Patch` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/PerfectCullingCrossSceneGroup_Update_Transpiler.cs:10` | class | `PerfectCullingCrossSceneGroup_Update_Transpiler` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/RainController_Awake_Patch.cs:6` | class | `RainController_Awake_Patch` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/RainFallDrops_Awake_Patch.cs:6` | class | `RainFallDrops_Awake_Patch` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/ScopeMaskRenderer_Awake_Patch.cs:7` | class | `ScopeMaskRenderer_Awake_Patch` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/SingleFlareController_OnEnable_Patch.cs:6` | class | `SingleFlareController_OnEnable_Patch` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/StaticDeferredDecalRenderer_Awake_Patch.cs:6` | class | `StaticDeferredDecalRenderer_Awake_Patch` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/StaticDeferredDecal_OnEnable_Patch.cs:6` | class | `StaticDeferredDecal_OnEnable_Patch` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/TextureDecalsPainter_Awake_Patch.cs:6` | class | `TextureDecalsPainter_Awake_Patch` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/TubeLight_Start_Patch.cs:6` | class | `TubeLight_Start_Patch` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/VolumetricLightRenderer_Awake_Patch.cs:6` | class | `VolumetricLightRenderer_Awake_Patch` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/WaterRendererv3_OnEnable_Patch.cs:7` | class | `WaterRendererv3_OnEnable_Patch` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/ErrorScreen_Show_Patch.cs:7` | class | `ErrorScreen_Show_Patch` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/GClass3887_HasItems_Patch.cs:7` | class | `GClass3887_HasItems_Patch` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/GameMode/Headless_LocalGameCreator_Patch.cs:19` | class | `Headless_LocalGameCreator_Patch` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/GameMode/TarkovApplication_method_53_Patch.cs:8` | class | `TarkovApplication_method_53_Patch` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/HeadlessPatch.cs:8` | class | `HeadlessPatch` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/HealthTreatmentScreen_IsAvailable_Patch.cs:7` | class | `HealthTreatmentScreen_IsAvailable_Patch` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/LevelSettings_ApplySettings_Transpiler.cs:12` | class | `LevelSettings_ApplySettings_Transpiler` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/LevelSettings_ApplyTreeWindSettings_Transpiler.cs:9` | class | `LevelSettings_ApplyTreeWindSettings_Transpiler` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/Lighting/LampController_TurnLights_Transpiler.cs:10` | class | `LampController_TurnLights_Transpiler` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/Lighting/LampSystem_HasUpdate_Transpiler.cs:10` | class | `LampSystem_HasUpdate_Transpiler` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/LoadingPatches/AmbientLight_RuntimeOptimizePrepare_Patch.cs:6` | class | `AmbientLight_RuntimeOptimizePrepare_Patch` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/LoadingPatches/PerfectCullingCrossSceneSampler_InitializeAutoCulling_Patch.cs:8` | class | `PerfectCullingCrossSceneSampler_InitializeAutoCulling_Patch` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/LoadingPatches/SpatialAudioSystem_Initialize_Patch.cs:8` | class | `SpatialAudioSystem_Initialize_Patch` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/LoadingPatches/StaticDeferredDecalRenderer_UpdateInstancesBuffers_Patch.cs:6` | class | `StaticDeferredDecalRenderer_UpdateInstancesBuffers_Patch` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/LocaleFixPatch.cs:7` | class | `LocaleFixPatch` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/LocaleManagerClass_String_0_Patch.cs:6` | class | `LocaleManagerClass_String_0_Patch` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/Locales/LocaleClass_LoadMainMenuLocale_Patch.cs:7` | class | `LocaleClass_LoadMainMenuLocale_Patch` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/Locales/LocaleManagerClass_UpdateLocales_Patch - Copy.cs:6` | class | `LocaleManagerClass_method_4_Patch` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/Locales/LocaleManagerClass_UpdateLocales_Patch.cs:6` | class | `LocaleManagerClass_UpdateLocales_Patch` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/Locales/TarkovApplication_method_6_Patch.cs:8` | class | `TarkovApplication_method_6_Patch` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/MainMenuControllerClass_method_49_Patch.cs:10` | class | `MainMenuControllerClass_method_49_Patch` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/MainMenuControllerClass_method_50_Patch.cs:9` | class | `MainMenuControllerClass_method_50_Patch` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/MainMenuControllerClass_method_53_Patch.cs:9` | class | `MainMenuControllerClass_method_53_Patch` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/MainMenuControllerClass_method_77_Patch.cs:9` | class | `MainMenuControllerClass_method_77_Patch` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/MainMenuControllerClass_method_78_Patch.cs:10` | class | `MainMenuControllerClass_method_78_Patch` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/MessageWindow_Show_Patch.cs:7` | class | `MessageWindow_Show_Patch` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/PhysicsPatches/EftBulletClass_method_14_Transpiler.cs:12` | class | `EftBulletClass_method_14_Transpiler` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/PlayerLoopSystems/CustomPlayerLoopSystemsInjector_Injection_Patch.cs:13` | class | `CustomPlayerLoopSystemsInjector_Injection_Patch` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/PlayerPatches/Player_method_44_Transpiler.cs:10` | class | `Player_method_44_Transpiler` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/PlayerPatches/Player_method_60_Transpiler.cs:10` | class | `Player_method_60_Transpiler` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/PlayerPatches/Player_method_76_Transpiler.cs:10` | class | `Player_method_76_Transpiler` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/ProceduralWeaponAnimation_StartFovCoroutine_Transpiler.cs:13` | class | `ProceduralWeaponAnimation_StartFovCoroutine_Transpiler` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/ReflexPatches/IsReflexAvailablePatch.cs:9` | class | `IsReflexAvailablePatch` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/ReflexPatches/ReflexHelper_IsReflexAvailable_Patch.cs:8` | class | `ReflexHelper_IsReflexAvailable_Patch` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/ReflexPatches/Reflex_Start_Patch.cs:7` | class | `Reflex_Start_Patch` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/SessionResultExitStatus_Show_Patchcs.cs:9` | class | `SessionResultExitStatusPatch` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/SettingsPatch.cs:8` | class | `SettingsPatch` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/SettingsPatch.cs:24` | class | `FikaHeadlessSettingsManager` | public static |  | |
| `Fika-Headless/Fika.Headless/Patches/SkipRaidSettingsOnlinePvePatch.cs:7` | class | `SkipRaidSettingsOnlinePvePatch` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/TODPatches/TOD_Sky_Headless_Patch.cs:6` | class | `TOD_Sky_Headless_Patch` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/TarkovAppPatches/HideoutClass_Init_Patch.cs:10` | class | `HideoutClass_Init_Patch` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/TarkovAppPatches/MainMenuControllerClass_method_5_Transpiler.cs:13` | class | `MainMenuControllerClass_method_5_Transpiler` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/TextureValidateFormat/TextureValidateFormatPatch1.cs:9` | class | `ValidateFormatPatch1` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/TextureValidateFormat/TextureValidateFormatPatch2.cs:9` | class | `ValidateFormatPatch2` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/TextureValidateFormat/TextureValidateFormatPatch3.cs:10` | class | `ValidateFormatPatch3` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/Triggers/TriggerBallistic_method_2_Transpiler.cs:10` | class | `TriggerBallistic_method_2_Transpiler` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/VRAM/VRAMPatch1.cs:9` | class | `VRAMPatch1` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/VRAM/VRAMPatch2.cs:9` | class | `VRAMPatch2` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/VRAM/VRAMPatch3.cs:7` | class | `VRAMPatch3` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/VRAM/VRAMPatch4.cs:8` | class | `VRAMPatch4` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/WeaponManagerClassPatches/UnderbarrelManagerClass_method_6_Patch.cs:7` | class | `UnderbarrelManagerClass_method_6_Patch` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/WeaponManagerClassPatches/UnderbarrelManagerClass_method_7_Patch.cs:7` | class | `UnderbarrelManagerClass_method_7_Patch` | internal | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/WeaponManagerClassPatches/WeaponManagerClass_method_3_Patch.cs:6` | class | `WeaponManagerClass_method_3_Patch` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/WeaponManagerClassPatches/WeaponManagerClass_method_4_Patch.cs:6` | class | `WeaponManagerClass_method_4_Patch` | public | ModulePatch | |
| `Fika-Headless/Fika.Headless/Patches/WindowBreaker_method_11_Transpiler.cs:13` | class | `WindowBreaker_method_11_Transpiler` | public | ModulePatch | |

## 3. Patches (atributos e alvos)

| Arquivo:linha | Classe | Ocorrência | Texto | Coberto em |
|---|---|---|---|---|
| `Fika-Headless/Fika.Headless/Patches/Airdrop/AirdropEventClass_FlareSuccessEventHandler_Patch.cs:16` | `AirdropEventClass_FlareSuccessEventHandler_Patch` | alvo | `.GetMethod(nameof(AirdropEventClass.FlareSuccessEventHandler))` | |
| `Fika-Headless/Fika.Headless/Patches/Airdrop/AirdropEventClass_FlareSuccessEventHandler_Patch.cs:19` | `AirdropEventClass_FlareSuccessEventHandler_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/AmbientPlayerAutoPanner_Awake_Patch.cs:12` | `AmbientPlayerAutoPanner_Awake_Patch` | alvo | `typeof(AmbientPlayerAutoPanner).GetMethod(nameof(AmbientPlayerAutoPanner.Awake))` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/AmbientPlayerAutoPanner_Awake_Patch.cs:15` | `AmbientPlayerAutoPanner_Awake_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/AmbientSoundPlayer_Awake_Patch.cs:11` | `AmbientSoundPlayer_Awake_Patch` | alvo | `typeof(AmbientSoundPlayer).GetMethod(nameof(AmbientSoundPlayer.Awake))` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/AmbientSoundPlayer_Awake_Patch.cs:14` | `AmbientSoundPlayer_Awake_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/AudioSource_Play_Transpiler.cs:19` | `AudioSource_Play_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BaseAmbientSoundPlayer_Awake_Patch.cs:11` | `BaseAmbientSoundPlayer_Awake_Patch` | alvo | `typeof(BaseAmbientSoundPlayer).GetMethod(nameof(BaseAmbientSoundPlayer.Awake))` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BaseAmbientSoundPlayer_Awake_Patch.cs:14` | `BaseAmbientSoundPlayer_Awake_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BaseAmbientSoundPlayer_Stop_Transpiler.cs:14` | `BaseAmbientSoundPlayer_Stop_Transpiler` | alvo | `typeof(BaseAmbientSoundPlayer).GetMethod(nameof(BaseAmbientSoundPlayer.Stop))` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BaseAmbientSoundPlayer_Stop_Transpiler.cs:17` | `BaseAmbientSoundPlayer_Stop_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BaseRandomAmbientSoundPlayer_Awake_Patch.cs:11` | `EventLoopPlayer_Awake_Patch` | alvo | `typeof(EventLoopPlayer).GetMethod(nameof(EventLoopPlayer.Awake))` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BaseRandomAmbientSoundPlayer_Awake_Patch.cs:14` | `EventLoopPlayer_Awake_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BaseSpatialAudioPortal_Awake_Transpiler - Copy.cs:13` | `AudioSourceCulling_method_1_Transpiler` | alvo | `typeof(AudioSourceCulling).GetMethod(nameof(AudioSourceCulling.method_1))` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BaseSpatialAudioPortal_Awake_Transpiler - Copy.cs:16` | `AudioSourceCulling_method_1_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BaseSpatialAudioPortal_Awake_Transpiler.cs:14` | `BaseSpatialAudioPortal_Awake_Transpiler` | alvo | `typeof(BaseSpatialAudioPortal).GetMethod(nameof(BaseSpatialAudioPortal.Awake))` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BaseSpatialAudioPortal_Awake_Transpiler.cs:17` | `BaseSpatialAudioPortal_Awake_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_AddToAudioSourceQueue_Transpiler.cs:13` | `BetterAudio_AddToAudioSourceQueue_Transpiler` | alvo | `typeof(BetterAudio).GetMethod(nameof(BetterAudio.AddToAudioSourceQueue))` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_AddToAudioSourceQueue_Transpiler.cs:16` | `BetterAudio_AddToAudioSourceQueue_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_BorrowWeaponAudioQueue_Transpiler.cs:13` | `BetterAudio_BorrowWeaponAudioQueue_Transpiler` | alvo | `typeof(BetterAudio).GetMethod(nameof(BetterAudio.BorrowWeaponAudioQueue))` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_BorrowWeaponAudioQueue_Transpiler.cs:16` | `BetterAudio_BorrowWeaponAudioQueue_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_LimitedPlayNonSpatial_Transpiler.cs:13` | `BetterAudio_LimitedPlayNonSpatial_Transpiler` | alvo | `typeof(BetterAudio).GetMethod(nameof(BetterAudio.LimitedPlayNonSpatial))` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_LimitedPlayNonSpatial_Transpiler.cs:16` | `BetterAudio_LimitedPlayNonSpatial_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_LimitedPlay_Transpiler.cs:19` | `BetterAudio_LimitedPlay_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayAtPoint1_Transpiler.cs:14` | `BetterAudio_PlayAtPoint1_Transpiler` | alvo | `typeof(BetterAudio).GetMethod(nameof(BetterAudio.PlayAtPoint),` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayAtPoint1_Transpiler.cs:19` | `BetterAudio_PlayAtPoint1_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayAtPoint2_Transpiler.cs:14` | `BetterAudio_PlayAtPoint2_Transpiler` | alvo | `typeof(BetterAudio).GetMethod(nameof(BetterAudio.PlayAtPoint),` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayAtPoint2_Transpiler.cs:18` | `BetterAudio_PlayAtPoint2_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayAtPoint3_Transpiler.cs:14` | `BetterAudio_PlayAtPoint3_Transpiler` | alvo | `typeof(BetterAudio).GetMethod(nameof(BetterAudio.PlayAtPoint),` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayAtPoint3_Transpiler.cs:19` | `BetterAudio_PlayAtPoint3_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayAtPoint4_Transpiler.cs:14` | `BetterAudio_PlayAtPoint4_Transpiler` | alvo | `typeof(BetterAudio).GetMethod(nameof(BetterAudio.PlayAtPoint),` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayAtPoint4_Transpiler.cs:19` | `BetterAudio_PlayAtPoint4_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayAtPointDelayed1_Transpiler.cs:14` | `BetterAudio_PlayAtPointDelayed1_Transpiler` | alvo | `typeof(BetterAudio).GetMethod(nameof(BetterAudio.PlayAtPointDelayed),` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayAtPointDelayed1_Transpiler.cs:19` | `BetterAudio_PlayAtPointDelayed1_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayAtPointDelayed2_Transpiler.cs:15` | `BetterAudio_PlayAtPointDelayed2_Transpiler` | alvo | `typeof(BetterAudio).GetMethod(nameof(BetterAudio.PlayAtPointDelayed),` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayAtPointDelayed2_Transpiler.cs:20` | `BetterAudio_PlayAtPointDelayed2_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayAtPointDistant_Transpiler.cs:13` | `BetterAudio_PlayAtPointDistant_Transpiler` | alvo | `typeof(BetterAudio).GetMethod(nameof(BetterAudio.PlayAtPointDistant))` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayAtPointDistant_Transpiler.cs:16` | `BetterAudio_PlayAtPointDistant_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayDropItem1_Transpiler.cs:14` | `BetterAudio_PlayDropItem1_Transpiler` | alvo | `typeof(BetterAudio).GetMethod(nameof(BetterAudio.PlayDropItem), [typeof(SoundBank), typeof(Vector3), typeof(float)])` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayDropItem1_Transpiler.cs:17` | `BetterAudio_PlayDropItem1_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayDropItem2_Transpiler.cs:14` | `BetterAudio_PlayDropItem2_Transpiler` | alvo | `typeof(BetterAudio).GetMethod(nameof(BetterAudio.PlayDropItem), [typeof(BaseBallistic.ESurfaceSound), typeof(EItemDropSoundType), typeof(Vector3), typeof(float)` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayDropItem2_Transpiler.cs:17` | `BetterAudio_PlayDropItem2_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayNonspatial_Transpiler.cs:13` | `BetterAudio_PlayNonspatial_Transpiler` | alvo | `typeof(BetterAudio).GetMethod(nameof(BetterAudio.PlayNonspatial))` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayNonspatial_Transpiler.cs:16` | `BetterAudio_PlayNonspatial_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_StartTinnitusEffect_Transpiler.cs:13` | `BetterAudio_StartTinnitusEffect_Transpiler` | alvo | `typeof(BetterAudio).GetMethod(nameof(BetterAudio.StartTinnitusEffect))` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_StartTinnitusEffect_Transpiler.cs:16` | `BetterAudio_StartTinnitusEffect_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_TryPlayAtPoint_Transpiler.cs:13` | `BetterAudio_TryPlayAtPoint_Transpiler` | alvo | `typeof(BetterAudio).GetMethod(nameof(BetterAudio.TryPlayAtPoint))` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_TryPlayAtPoint_Transpiler.cs:16` | `BetterAudio_TryPlayAtPoint_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_Update_Transpiler.cs:14` | `BetterAudio_Update_Transpiler` | alvo | `.GetMethod(nameof(BetterAudio.Update))` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_Update_Transpiler.cs:17` | `BetterAudio_Update_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/EventLoopPlayer_Awake_Patch.cs:11` | `BaseRandomAmbientSoundPlayer_Awake_Patch` | alvo | `typeof(BaseRandomAmbientSoundPlayer).GetMethod(nameof(BaseRandomAmbientSoundPlayer.Awake))` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/EventLoopPlayer_Awake_Patch.cs:14` | `BaseRandomAmbientSoundPlayer_Awake_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/EventRandomPlayer_Awake_Patch.cs:11` | `EventRandomPlayer_Awake_Patch` | alvo | `typeof(EventRandomPlayer).GetMethod(nameof(EventRandomPlayer.Awake))` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/EventRandomPlayer_Awake_Patch.cs:14` | `EventRandomPlayer_Awake_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/LoopAmbientSoundPlayer_Awake_Patch.cs:11` | `LoopAmbientSoundPlayer_Awake_Patch` | alvo | `typeof(LoopAmbientSoundPlayer).GetMethod(nameof(LoopAmbientSoundPlayer.Awake))` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/LoopAmbientSoundPlayer_Awake_Patch.cs:14` | `LoopAmbientSoundPlayer_Awake_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/SeasonAmbientSoundPlayer_Awake_Patch.cs:11` | `SeasonAmbientSoundPlayer_Awake_Patch` | alvo | `typeof(SeasonAmbientSoundPlayer).GetMethod(nameof(SeasonAmbientSoundPlayer.Awake))` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/SeasonAmbientSoundPlayer_Awake_Patch.cs:14` | `SeasonAmbientSoundPlayer_Awake_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/SeasonLoopAmbientSoundPlayer_Awake_Patch.cs:11` | `SeasonLoopAmbientSoundPlayer_Awake_Patch` | alvo | `typeof(SeasonLoopAmbientSoundPlayer).GetMethod(nameof(SeasonLoopAmbientSoundPlayer.Awake))` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/SeasonLoopAmbientSoundPlayer_Awake_Patch.cs:14` | `SeasonLoopAmbientSoundPlayer_Awake_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/SoundPlayerRandomPointComponent_Awake_Patch.cs:11` | `SoundPlayerRandomPointComponent_Awake_Patch` | alvo | `typeof(SoundPlayerRandomPointComponent).GetMethod(nameof(SoundPlayerRandomPointComponent.Awake))` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/SoundPlayerRandomPointComponent_Awake_Patch.cs:14` | `SoundPlayerRandomPointComponent_Awake_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/TarkovApplication_method_43_Patch.cs:14` | `TarkovApplication_method_43_Patch` | alvo | `typeof(TarkovApplication).GetMethod(nameof(TarkovApplication.method_43))` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/TarkovApplication_method_43_Patch.cs:17` | `TarkovApplication_method_43_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/Tripwire/GClass2581_PlayCollisionSound_Transpiler.cs:14` | `GClass2581_PlayCollisionSound_Transpiler` | alvo | `.GetMethod(nameof(GClass2581.PlayCollisionSound))` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/Tripwire/GClass2581_PlayCollisionSound_Transpiler.cs:17` | `GClass2581_PlayCollisionSound_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/Tripwire/GClass2581_PlayFuzeSound_Transpiler.cs:14` | `GClass2581_PlayFuzeSound_Transpiler` | alvo | `.GetMethod(nameof(GClass2581.PlayFuzeSound))` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/Tripwire/GClass2581_PlayFuzeSound_Transpiler.cs:17` | `GClass2581_PlayFuzeSound_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/Tripwire/GClass2581_PlayPinSound_Transpiler.cs:14` | `GClass2581_PlayPinSound_Transpiler` | alvo | `.GetMethod(nameof(GClass2581.PlayPinSound))` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/Tripwire/GClass2581_PlayPinSound_Transpiler.cs:17` | `GClass2581_PlayPinSound_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/Tripwire/GClass2581_PlayPlantSound_Transpiler.cs:14` | `GClass2581_PlayPlantSound_Transpiler` | alvo | `.GetMethod(nameof(GClass2581.PlayPlantSound))` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/Tripwire/GClass2581_PlayPlantSound_Transpiler.cs:17` | `GClass2581_PlayPlantSound_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/WindowBreaker_method_22_Transpiler.cs:15` | `WindowBreaker_method_22_Transpiler` | alvo | `.GetMethod(nameof(WindowBreaker.method_22))` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/WindowBreaker_method_22_Transpiler.cs:18` | `WindowBreaker_method_22_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/WindowBreaker_method_23_Transpiler.cs:15` | `WindowBreaker_method_23_Transpiler` | alvo | `.GetMethod(nameof(WindowBreaker.method_23))` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/WindowBreaker_method_23_Transpiler.cs:18` | `WindowBreaker_method_23_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/WorldInteractiveObject_PlaySoundAtPoint_Transpiler.cs:14` | `WorldInteractiveObject_PlaySoundAtPoint_Transpiler` | alvo | `typeof(WorldInteractiveObject).GetMethod(nameof(WorldInteractiveObject.PlaySoundAtPoint))` | |
| `Fika-Headless/Fika.Headless/Patches/Audio/WorldInteractiveObject_PlaySoundAtPoint_Transpiler.cs:17` | `WorldInteractiveObject_PlaySoundAtPoint_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Headless/Fika.Headless/Patches/BTR/BTRControllerClass_method_18_Transpiler.cs:17` | `BTRControllerClass_method_18_Transpiler` | alvo | `.GetMethod(nameof(BTRControllerClass.method_18))` | |
| `Fika-Headless/Fika.Headless/Patches/BTR/BTRControllerClass_method_18_Transpiler.cs:20` | `BTRControllerClass_method_18_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Headless/Fika.Headless/Patches/BTR/BTRControllerClass_method_19_Transpiler.cs:17` | `BTRControllerClass_method_19_Transpiler` | alvo | `.GetMethod(nameof(BTRControllerClass.method_19))` | |
| `Fika-Headless/Fika.Headless/Patches/BTR/BTRControllerClass_method_19_Transpiler.cs:20` | `BTRControllerClass_method_19_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Headless/Fika.Headless/Patches/BTR/BtrSoundController_UpdateImpactPlayers_Patch.cs:15` | `BtrSoundController_UpdateImpactPlayers_Patch` | alvo | `.GetMethod(nameof(BtrSoundController.Update))` | |
| `Fika-Headless/Fika.Headless/Patches/BTR/BtrSoundController_UpdateImpactPlayers_Patch.cs:18` | `BtrSoundController_UpdateImpactPlayers_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/BaseGrenadeHansController_vmethod_0_Transpiler.cs:15` | `BaseGrenadeHansController_vmethod_0_Transpiler` | alvo | `.GetMethod(nameof(Player.BaseGrenadeHandsController.vmethod_0))` | |
| `Fika-Headless/Fika.Headless/Patches/BaseGrenadeHansController_vmethod_0_Transpiler.cs:18` | `BaseGrenadeHansController_vmethod_0_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Headless/Fika.Headless/Patches/BotStandBy_Update_Transpiler.cs:18` | `BotStandBy_Update_Transpiler` | alvo | `.GetMethod(nameof(BotStandBy.Update))` | |
| `Fika-Headless/Fika.Headless/Patches/BotStandBy_Update_Transpiler.cs:21` | `BotStandBy_Update_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Headless/Fika.Headless/Patches/CarExtraction_Update_Patch.cs:12` | `CarExtraction_Update_Patch` | alvo | `.GetMethod(nameof(CarExtraction.Update))` | |
| `Fika-Headless/Fika.Headless/Patches/CarExtraction_Update_Patch.cs:15` | `CarExtraction_Update_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/Class444_Run_Patch.cs:14` | `Class444_Run_Patch` | alvo | `typeof(Class444).GetMethod(nameof(Class444.Run))` | |
| `Fika-Headless/Fika.Headless/Patches/Class444_Run_Patch.cs:17` | `Class444_Run_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/ConsoleScreen_OnProfileReceive_Patch.cs:15` | `ConsoleScreen_OnProfileReceive_Patch` | alvo | `.GetMethod(nameof(ConsoleScreen.OnProfileReceive))` | |
| `Fika-Headless/Fika.Headless/Patches/ConsoleScreen_OnProfileReceive_Patch.cs:18` | `ConsoleScreen_OnProfileReceive_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Headless/Fika.Headless/Patches/CoopPlayer_CreateMovementContext_Patch.cs:14` | `CoopPlayer_CreateMovementContext_Patch` | alvo | `.GetMethod(nameof(FikaPlayer.CreateMovementContext))` | |
| `Fika-Headless/Fika.Headless/Patches/CoopPlayer_CreateMovementContext_Patch.cs:17` | `CoopPlayer_CreateMovementContext_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/DLSS/DLSSPatch1.cs:13` | `DLSSPatch1` | alvo | `typeof(SystemInfo).GetProperty("graphicsDeviceType").GetGetMethod()` | |
| `Fika-Headless/Fika.Headless/Patches/DLSS/DLSSPatch1.cs:17` | `DLSSPatch1` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/DLSS/DLSSPatch2.cs:12` | `DLSSPatch2` | alvo | `typeof(DLSSWrapper).GetMethod("IsDLSSLibraryLoaded")` | |
| `Fika-Headless/Fika.Headless/Patches/DLSS/DLSSPatch2.cs:16` | `DLSSPatch2` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/DLSS/DLSSPatch3.cs:12` | `DLSSPatch3` | alvo | `typeof(DLSSWrapper).GetMethod("IsDLSSSupported")` | |
| `Fika-Headless/Fika.Headless/Patches/DLSS/DLSSPatch3.cs:16` | `DLSSPatch3` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/DLSS/DLSSPatch4.cs:12` | `DLSSPatch4` | alvo | `typeof(DLSSWrapper).GetConstructor(` | |
| `Fika-Headless/Fika.Headless/Patches/DLSS/DLSSPatch4.cs:20` | `DLSSPatch4` | atributo | `[PatchPostfix]` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/AmbientLight_Start_Patch.cs:10` | `AmbientLight_Start_Patch` | alvo | `typeof(AmbientLight).GetMethod(nameof(AmbientLight.Start))` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/AmbientLight_Start_Patch.cs:13` | `AmbientLight_Start_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/AnticheatMipMapChecker_Awake_Patch.cs:10` | `AnticheatMipMapChecker_Awake_Patch` | alvo | `typeof(AnticheatMipMapChecker).GetMethod(nameof(AnticheatMipMapChecker.Awake))` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/AnticheatMipMapChecker_Awake_Patch.cs:13` | `AnticheatMipMapChecker_Awake_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/CameraNuker_Patch.cs:59` | `CameraNuker` | alvo | `typeof(CameraClass).GetMethod(nameof(CameraClass.method_2))` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/CameraNuker_Patch.cs:62` | `CameraNuker` | atributo | `[PatchPostfix]` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/CloudController_Patches.cs:11` | `CloudController_OnEnable_Patch` | alvo | `typeof(CloudController).GetMethod(nameof(CloudController.OnEnable))` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/CloudController_Patches.cs:14` | `CloudController_OnEnable_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/CloudController_Patches.cs:26` | `CloudController_UpdateAmbient_Patch` | alvo | `typeof(CloudController).GetMethod(nameof(CloudController.UpdateAmbient))` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/CloudController_Patches.cs:29` | `CloudController_UpdateAmbient_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/ControlledLampGroup_Start_Patch.cs:10` | `ControlledLampGroup_Start_Patch` | alvo | `typeof(ControlledLampGroup).GetMethod(nameof(ControlledLampGroup.Start))` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/ControlledLampGroup_Start_Patch.cs:13` | `ControlledLampGroup_Start_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/DistantShadow_Patches.cs:10` | `DistantShadow_Awake_Patch` | alvo | `typeof(DistantShadow).GetMethod(nameof(DistantShadow.Awake))` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/DistantShadow_Patches.cs:13` | `DistantShadow_Awake_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/DistantShadow_Patches.cs:26` | `DistantShadow_Update_Patch` | alvo | `typeof(DistantShadow).GetMethod(nameof(DistantShadow.Update))` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/DistantShadow_Patches.cs:29` | `DistantShadow_Update_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/DistortRenderer_Start_Patch.cs:10` | `DistortRenderer_Start_Patch` | alvo | `typeof(DistortRenderer).GetMethod(nameof(DistortRenderer.Start))` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/DistortRenderer_Start_Patch.cs:13` | `DistortRenderer_Start_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/EffectsController_method_0_Patch.cs:12` | `EffectsController_method_0_Patch` | alvo | `typeof(EffectsController).GetMethod(nameof(EffectsController.method_0))` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/EffectsController_method_0_Patch.cs:15` | `EffectsController_method_0_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/FlareLight_OnEnable_Patch.cs:11` | `FlareLight_OnEnable_Patch` | alvo | `typeof(FlareLight).GetMethod(nameof(FlareLight.OnEnable))` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/FlareLight_OnEnable_Patch.cs:14` | `FlareLight_OnEnable_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/FlareSceneSettings_Awake_Patch.cs:11` | `FlareSceneSettings_Awake_Patch` | alvo | `typeof(FlareSceneSettings).GetMethod(nameof(FlareSceneSettings.Awake))` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/FlareSceneSettings_Awake_Patch.cs:14` | `FlareSceneSettings_Awake_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/Flicker_Awake_Patch.cs:11` | `Flicker_Awake_Patch` | alvo | `typeof(Flicker).GetMethod(nameof(Flicker.Awake))` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/Flicker_Awake_Patch.cs:14` | `Flicker_Awake_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/GClass3687_SetResolution_Patch.cs:11` | `GClass3687_SetResolution_Patch` | alvo | `.GetMethod(nameof(GClass3687.SetResolution))` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/GClass3687_SetResolution_Patch.cs:14` | `GClass3687_SetResolution_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/GPUInstancerDetailManager_Awake_Patch.cs:11` | `GPUInstancerDetailManager_Awake_Patch` | alvo | `typeof(GPUInstancerDetailManager).GetMethod(nameof(GPUInstancerDetailManager.Awake))` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/GPUInstancerDetailManager_Awake_Patch.cs:14` | `GPUInstancerDetailManager_Awake_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/GPUInstancerHiZOcclusionGenerator_Awake_Patch.cs:11` | `GPUInstancerHiZOcclusionGenerator_Awake_Patch` | alvo | `typeof(GPUInstancerHiZOcclusionGenerator).GetMethod(nameof(GPUInstancerHiZOcclusionGenerator.Awake))` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/GPUInstancerHiZOcclusionGenerator_Awake_Patch.cs:14` | `GPUInstancerHiZOcclusionGenerator_Awake_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/GPUInstancerManager_Update_Transpiler.cs:14` | `GPUInstancerManager_Update_Transpiler` | alvo | `typeof(GPUInstancerManager).GetMethod(nameof(GPUInstancerManager.Update))` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/GPUInstancerManager_Update_Transpiler.cs:17` | `GPUInstancerManager_Update_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/GrassInitialization_Awake_Patch.cs:12` | `GrassInitialization_Awake_Patch` | alvo | `.GetMethod(nameof(GrassInitialization.Awake))` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/GrassInitialization_Awake_Patch.cs:15` | `GrassInitialization_Awake_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/GrassInitialization_OnEnable_Patch.cs:11` | `LaserBeam_Awake_Patch` | alvo | `.GetMethod(nameof(LaserBeam.Awake))` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/GrassInitialization_OnEnable_Patch.cs:14` | `LaserBeam_Awake_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/ImpostorsRenderer_OnEnable_Patch.cs:14` | `ImpostorsRenderer_OnEnable_Patch` | alvo | `typeof(ImpostorsRenderer).GetMethod(nameof(ImpostorsRenderer.OnEnable))` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/ImpostorsRenderer_OnEnable_Patch.cs:17` | `ImpostorsRenderer_OnEnable_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/LoadScenePatch.cs:16` | `LoadScenePatch` | alvo | `AccessTools.Method(typeof(SceneManager), nameof(SceneManager.LoadSceneAsync), [typeof(string), typeof(LoadSceneMode)])` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/LoadScenePatch.cs:19` | `LoadScenePatch` | atributo | `[PatchPostfix]` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/LocalDustParticlesParent_Awake_Patch.cs:10` | `LocalDustParticlesParent_Awake_Patch` | alvo | `typeof(LocalDustParticlesParent).GetMethod(nameof(LocalDustParticlesParent.Awake))` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/LocalDustParticlesParent_Awake_Patch.cs:13` | `LocalDustParticlesParent_Awake_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/ParticleIntensityFromAnimator_Awake_Patch.cs:11` | `ParticleIntensityFromAnimator_Awake_Patch` | alvo | `typeof(ParticleIntensityFromAnimator).GetMethod(nameof(ParticleIntensityFromAnimator.Awake))` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/ParticleIntensityFromAnimator_Awake_Patch.cs:14` | `ParticleIntensityFromAnimator_Awake_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/PerfectCullingCrossSceneGroup_Update_Transpiler.cs:14` | `PerfectCullingCrossSceneGroup_Update_Transpiler` | alvo | `typeof(PerfectCullingCrossSceneGroup).GetMethod(nameof(PerfectCullingCrossSceneGroup.Update))` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/PerfectCullingCrossSceneGroup_Update_Transpiler.cs:17` | `PerfectCullingCrossSceneGroup_Update_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/RainController_Awake_Patch.cs:10` | `RainController_Awake_Patch` | alvo | `typeof(RainController).GetMethod(nameof(RainController.Awake))` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/RainController_Awake_Patch.cs:13` | `RainController_Awake_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/RainFallDrops_Awake_Patch.cs:10` | `RainFallDrops_Awake_Patch` | alvo | `typeof(RainFallDrops).GetMethod(nameof(RainFallDrops.smethod_0))` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/RainFallDrops_Awake_Patch.cs:13` | `RainFallDrops_Awake_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/ScopeMaskRenderer_Awake_Patch.cs:11` | `ScopeMaskRenderer_Awake_Patch` | alvo | `typeof(ScopeMaskRenderer).GetMethod(nameof(ScopeMaskRenderer.Awake))` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/ScopeMaskRenderer_Awake_Patch.cs:14` | `ScopeMaskRenderer_Awake_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/SingleFlareController_OnEnable_Patch.cs:10` | `SingleFlareController_OnEnable_Patch` | alvo | `typeof(SingleFlareController).GetMethod(nameof(SingleFlareController.OnEnable))` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/SingleFlareController_OnEnable_Patch.cs:13` | `SingleFlareController_OnEnable_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/StaticDeferredDecalRenderer_Awake_Patch.cs:10` | `StaticDeferredDecalRenderer_Awake_Patch` | alvo | `typeof(StaticDeferredDecalRenderer).GetMethod(nameof(StaticDeferredDecalRenderer.Awake))` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/StaticDeferredDecalRenderer_Awake_Patch.cs:13` | `StaticDeferredDecalRenderer_Awake_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/StaticDeferredDecal_OnEnable_Patch.cs:11` | `StaticDeferredDecal_OnEnable_Patch` | alvo | `.GetMethod(nameof(StaticDeferredDecal.OnEnable))` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/StaticDeferredDecal_OnEnable_Patch.cs:14` | `StaticDeferredDecal_OnEnable_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/TextureDecalsPainter_Awake_Patch.cs:11` | `TextureDecalsPainter_Awake_Patch` | alvo | `.GetMethod(nameof(TextureDecalsPainter.Awake))` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/TextureDecalsPainter_Awake_Patch.cs:14` | `TextureDecalsPainter_Awake_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/TubeLight_Start_Patch.cs:10` | `TubeLight_Start_Patch` | alvo | `typeof(TubeLight).GetMethod(nameof(TubeLight.Start))` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/TubeLight_Start_Patch.cs:13` | `TubeLight_Start_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/VolumetricLightRenderer_Awake_Patch.cs:10` | `VolumetricLightRenderer_Awake_Patch` | alvo | `typeof(VolumetricLightRenderer).GetMethod(nameof(VolumetricLightRenderer.Awake))` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/VolumetricLightRenderer_Awake_Patch.cs:13` | `VolumetricLightRenderer_Awake_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/WaterRendererv3_OnEnable_Patch.cs:11` | `WaterRendererv3_OnEnable_Patch` | alvo | `typeof(WaterRendererv3).GetMethod(nameof(WaterRendererv3.OnEnable))` | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/WaterRendererv3_OnEnable_Patch.cs:14` | `WaterRendererv3_OnEnable_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/ErrorScreen_Show_Patch.cs:11` | `ErrorScreen_Show_Patch` | alvo | `typeof(ErrorScreen).GetMethod(nameof(ErrorScreen.Show),` | |
| `Fika-Headless/Fika.Headless/Patches/ErrorScreen_Show_Patch.cs:15` | `ErrorScreen_Show_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/GClass3887_HasItems_Patch.cs:16` | `GClass3887_HasItems_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/GameMode/Headless_LocalGameCreator_Patch.cs:24` | `Headless_LocalGameCreator_Patch` | alvo | `.GetMethod(nameof(TarkovApplication.method_49))` | |
| `Fika-Headless/Fika.Headless/Patches/GameMode/Headless_LocalGameCreator_Patch.cs:27` | `Headless_LocalGameCreator_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/GameMode/TarkovApplication_method_53_Patch.cs:13` | `TarkovApplication_method_53_Patch` | alvo | `.GetMethod(nameof(TarkovApplication.method_53))` | |
| `Fika-Headless/Fika.Headless/Patches/GameMode/TarkovApplication_method_53_Patch.cs:16` | `TarkovApplication_method_53_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/HeadlessPatch.cs:12` | `HeadlessPatch` | alvo | `AccessTools.Method(typeof(ValidationUtil), nameof(ValidationUtil.Validate))` | |
| `Fika-Headless/Fika.Headless/Patches/HeadlessPatch.cs:15` | `HeadlessPatch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/HealthTreatmentScreen_IsAvailable_Patch.cs:11` | `HealthTreatmentScreen_IsAvailable_Patch` | alvo | `typeof(HealthTreatmentScreen).GetMethod(nameof(HealthTreatmentScreen.IsAvailable), BindingFlags.Public \| BindingFlags.Static)` | |
| `Fika-Headless/Fika.Headless/Patches/HealthTreatmentScreen_IsAvailable_Patch.cs:14` | `HealthTreatmentScreen_IsAvailable_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/LevelSettings_ApplySettings_Transpiler.cs:17` | `LevelSettings_ApplySettings_Transpiler` | alvo | `.GetMethod(nameof(LevelSettings.ApplySettings))` | |
| `Fika-Headless/Fika.Headless/Patches/LevelSettings_ApplySettings_Transpiler.cs:20` | `LevelSettings_ApplySettings_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Headless/Fika.Headless/Patches/LevelSettings_ApplyTreeWindSettings_Transpiler.cs:17` | `LevelSettings_ApplyTreeWindSettings_Transpiler` | alvo | `.GetMethod(nameof(LevelSettings.ApplyTreeWindSettings))` | |
| `Fika-Headless/Fika.Headless/Patches/LevelSettings_ApplyTreeWindSettings_Transpiler.cs:20` | `LevelSettings_ApplyTreeWindSettings_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Headless/Fika.Headless/Patches/Lighting/LampController_TurnLights_Transpiler.cs:14` | `LampController_TurnLights_Transpiler` | alvo | `typeof(LampController).GetMethod(nameof(LampController.TurnLights))` | |
| `Fika-Headless/Fika.Headless/Patches/Lighting/LampController_TurnLights_Transpiler.cs:17` | `LampController_TurnLights_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Headless/Fika.Headless/Patches/Lighting/LampSystem_HasUpdate_Transpiler.cs:18` | `LampSystem_HasUpdate_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Headless/Fika.Headless/Patches/LoadingPatches/AmbientLight_RuntimeOptimizePrepare_Patch.cs:11` | `AmbientLight_RuntimeOptimizePrepare_Patch` | alvo | `.GetMethod(nameof(AmbientLight.RuntimeOptimizePrepare))` | |
| `Fika-Headless/Fika.Headless/Patches/LoadingPatches/AmbientLight_RuntimeOptimizePrepare_Patch.cs:14` | `AmbientLight_RuntimeOptimizePrepare_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/LoadingPatches/PerfectCullingCrossSceneSampler_InitializeAutoCulling_Patch.cs:13` | `PerfectCullingCrossSceneSampler_InitializeAutoCulling_Patch` | alvo | `.GetMethod(nameof(PerfectCullingCrossSceneSampler.InitializeAutoCulling))` | |
| `Fika-Headless/Fika.Headless/Patches/LoadingPatches/PerfectCullingCrossSceneSampler_InitializeAutoCulling_Patch.cs:16` | `PerfectCullingCrossSceneSampler_InitializeAutoCulling_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/LoadingPatches/SpatialAudioSystem_Initialize_Patch.cs:13` | `SpatialAudioSystem_Initialize_Patch` | alvo | `.GetMethod(nameof(SpatialAudioSystem.Initialize))` | |
| `Fika-Headless/Fika.Headless/Patches/LoadingPatches/SpatialAudioSystem_Initialize_Patch.cs:16` | `SpatialAudioSystem_Initialize_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/LoadingPatches/StaticDeferredDecalRenderer_UpdateInstancesBuffers_Patch.cs:11` | `StaticDeferredDecalRenderer_UpdateInstancesBuffers_Patch` | alvo | `.GetMethod(nameof(StaticDeferredDecalRenderer.UpdateInstancesBuffers))` | |
| `Fika-Headless/Fika.Headless/Patches/LoadingPatches/StaticDeferredDecalRenderer_UpdateInstancesBuffers_Patch.cs:14` | `StaticDeferredDecalRenderer_UpdateInstancesBuffers_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/LocaleFixPatch.cs:12` | `LocaleFixPatch` | alvo | `.GetMethod(nameof(ValidationUtil.Validate))` | |
| `Fika-Headless/Fika.Headless/Patches/LocaleFixPatch.cs:15` | `LocaleFixPatch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/LocaleManagerClass_String_0_Patch.cs:10` | `LocaleManagerClass_String_0_Patch` | alvo | `typeof(LocaleManagerClass).GetProperty(nameof(LocaleManagerClass.String_0)).GetSetMethod()` | |
| `Fika-Headless/Fika.Headless/Patches/LocaleManagerClass_String_0_Patch.cs:13` | `LocaleManagerClass_String_0_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/Locales/LocaleClass_LoadMainMenuLocale_Patch.cs:12` | `LocaleClass_LoadMainMenuLocale_Patch` | alvo | `.GetMethod(nameof(LocaleClass.LoadMainMenuLocale))` | |
| `Fika-Headless/Fika.Headless/Patches/Locales/LocaleClass_LoadMainMenuLocale_Patch.cs:15` | `LocaleClass_LoadMainMenuLocale_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/Locales/LocaleManagerClass_UpdateLocales_Patch - Copy.cs:10` | `LocaleManagerClass_method_4_Patch` | alvo | `typeof(LocaleManagerClass).GetMethod(nameof(LocaleManagerClass.method_4))` | |
| `Fika-Headless/Fika.Headless/Patches/Locales/LocaleManagerClass_UpdateLocales_Patch - Copy.cs:13` | `LocaleManagerClass_method_4_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/Locales/LocaleManagerClass_UpdateLocales_Patch.cs:10` | `LocaleManagerClass_UpdateLocales_Patch` | alvo | `typeof(LocaleManagerClass).GetMethod(nameof(LocaleManagerClass.UpdateLocales))` | |
| `Fika-Headless/Fika.Headless/Patches/Locales/LocaleManagerClass_UpdateLocales_Patch.cs:13` | `LocaleManagerClass_UpdateLocales_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/Locales/TarkovApplication_method_6_Patch.cs:12` | `TarkovApplication_method_6_Patch` | alvo | `typeof(TarkovApplication).GetMethod(nameof(TarkovApplication.method_6))` | |
| `Fika-Headless/Fika.Headless/Patches/Locales/TarkovApplication_method_6_Patch.cs:15` | `TarkovApplication_method_6_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/MainMenuControllerClass_method_49_Patch.cs:15` | `MainMenuControllerClass_method_49_Patch` | alvo | `.GetMethod(nameof(MainMenuControllerClass.method_49))` | |
| `Fika-Headless/Fika.Headless/Patches/MainMenuControllerClass_method_49_Patch.cs:18` | `MainMenuControllerClass_method_49_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/MainMenuControllerClass_method_50_Patch.cs:14` | `MainMenuControllerClass_method_50_Patch` | alvo | `.GetMethod(nameof(MainMenuControllerClass.method_50))` | |
| `Fika-Headless/Fika.Headless/Patches/MainMenuControllerClass_method_50_Patch.cs:17` | `MainMenuControllerClass_method_50_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/MainMenuControllerClass_method_53_Patch.cs:14` | `MainMenuControllerClass_method_53_Patch` | alvo | `.GetMethod(nameof(MainMenuControllerClass.method_53))` | |
| `Fika-Headless/Fika.Headless/Patches/MainMenuControllerClass_method_53_Patch.cs:17` | `MainMenuControllerClass_method_53_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/MainMenuControllerClass_method_77_Patch.cs:14` | `MainMenuControllerClass_method_77_Patch` | alvo | `.GetMethod(nameof(MainMenuControllerClass.method_77))` | |
| `Fika-Headless/Fika.Headless/Patches/MainMenuControllerClass_method_77_Patch.cs:17` | `MainMenuControllerClass_method_77_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/MainMenuControllerClass_method_78_Patch.cs:14` | `MainMenuControllerClass_method_78_Patch` | alvo | `typeof(MainMenuControllerClass).GetMethod(nameof(MainMenuControllerClass.method_78))` | |
| `Fika-Headless/Fika.Headless/Patches/MainMenuControllerClass_method_78_Patch.cs:17` | `MainMenuControllerClass_method_78_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Headless/Fika.Headless/Patches/MessageWindow_Show_Patch.cs:12` | `MessageWindow_Show_Patch` | alvo | `.GetMethod(nameof(MessageWindow.Show),` | |
| `Fika-Headless/Fika.Headless/Patches/MessageWindow_Show_Patch.cs:19` | `MessageWindow_Show_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Headless/Fika.Headless/Patches/PhysicsPatches/EftBulletClass_method_14_Transpiler.cs:17` | `EftBulletClass_method_14_Transpiler` | alvo | `.GetMethod(nameof(EftBulletClass.method_14))` | |
| `Fika-Headless/Fika.Headless/Patches/PhysicsPatches/EftBulletClass_method_14_Transpiler.cs:20` | `EftBulletClass_method_14_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Headless/Fika.Headless/Patches/PhysicsPatches/EftBulletClass_method_14_Transpiler.cs:23` | `EftBulletClass_method_14_Transpiler` | alvo | `typeof(Physics).GetMethod(nameof(Physics.SyncTransforms))` | |
| `Fika-Headless/Fika.Headless/Patches/PlayerLoopSystems/CustomPlayerLoopSystemsInjector_Injection_Patch.cs:17` | `CustomPlayerLoopSystemsInjector_Injection_Patch` | alvo | `typeof(CustomPlayerLoopSystemsInjector).GetMethod(nameof(CustomPlayerLoopSystemsInjector.Injection))` | |
| `Fika-Headless/Fika.Headless/Patches/PlayerLoopSystems/CustomPlayerLoopSystemsInjector_Injection_Patch.cs:20` | `CustomPlayerLoopSystemsInjector_Injection_Patch` | atributo | `[PatchTranspiler]` | |
| `Fika-Headless/Fika.Headless/Patches/PlayerPatches/Player_method_44_Transpiler.cs:15` | `Player_method_44_Transpiler` | alvo | `.GetMethod(nameof(Player.method_44))` | |
| `Fika-Headless/Fika.Headless/Patches/PlayerPatches/Player_method_44_Transpiler.cs:18` | `Player_method_44_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Headless/Fika.Headless/Patches/PlayerPatches/Player_method_60_Transpiler.cs:15` | `Player_method_60_Transpiler` | alvo | `.GetMethod(nameof(Player.method_60))` | |
| `Fika-Headless/Fika.Headless/Patches/PlayerPatches/Player_method_60_Transpiler.cs:18` | `Player_method_60_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Headless/Fika.Headless/Patches/PlayerPatches/Player_method_76_Transpiler.cs:15` | `Player_method_76_Transpiler` | alvo | `.GetMethod(nameof(Player.method_76))` | |
| `Fika-Headless/Fika.Headless/Patches/PlayerPatches/Player_method_76_Transpiler.cs:18` | `Player_method_76_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Headless/Fika.Headless/Patches/ProceduralWeaponAnimation_StartFovCoroutine_Transpiler.cs:17` | `ProceduralWeaponAnimation_StartFovCoroutine_Transpiler` | alvo | `typeof(ProceduralWeaponAnimation).GetMethod(nameof(ProceduralWeaponAnimation.StartFovCoroutine))` | |
| `Fika-Headless/Fika.Headless/Patches/ProceduralWeaponAnimation_StartFovCoroutine_Transpiler.cs:20` | `ProceduralWeaponAnimation_StartFovCoroutine_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Headless/Fika.Headless/Patches/ReflexPatches/IsReflexAvailablePatch.cs:14` | `IsReflexAvailablePatch` | alvo | `.GetMethod(nameof(GClass3692.IsReflexAvailable),` | |
| `Fika-Headless/Fika.Headless/Patches/ReflexPatches/IsReflexAvailablePatch.cs:19` | `IsReflexAvailablePatch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/ReflexPatches/ReflexHelper_IsReflexAvailable_Patch.cs:17` | `ReflexHelper_IsReflexAvailable_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/ReflexPatches/Reflex_Start_Patch.cs:12` | `Reflex_Start_Patch` | alvo | `.GetMethod("Start", BindingFlags.Instance \| BindingFlags.NonPublic)` | |
| `Fika-Headless/Fika.Headless/Patches/ReflexPatches/Reflex_Start_Patch.cs:15` | `Reflex_Start_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/SessionResultExitStatus_Show_Patchcs.cs:13` | `SessionResultExitStatusPatch` | alvo | `typeof(SessionResultExitStatus).GetMethod(nameof(SessionResultExitStatus.Show),` | |
| `Fika-Headless/Fika.Headless/Patches/SessionResultExitStatus_Show_Patchcs.cs:18` | `SessionResultExitStatusPatch` | atributo | `[PatchPostfix]` | |
| `Fika-Headless/Fika.Headless/Patches/SettingsPatch.cs:13` | `SettingsPatch` | alvo | `.GetMethod(nameof(GClass2304.smethod_2))` | |
| `Fika-Headless/Fika.Headless/Patches/SettingsPatch.cs:16` | `SettingsPatch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/SkipRaidSettingsOnlinePvePatch.cs:11` | `SkipRaidSettingsOnlinePvePatch` | alvo | `typeof(RaidSettings).GetMethod(nameof(RaidSettings.UpdateOnlinePveRaidStates))` | |
| `Fika-Headless/Fika.Headless/Patches/SkipRaidSettingsOnlinePvePatch.cs:14` | `SkipRaidSettingsOnlinePvePatch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/TODPatches/TOD_Sky_Headless_Patch.cs:15` | `TOD_Sky_Headless_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/TarkovAppPatches/HideoutClass_Init_Patch.cs:15` | `HideoutClass_Init_Patch` | alvo | `.GetMethod(nameof(HideoutClass.Init))` | |
| `Fika-Headless/Fika.Headless/Patches/TarkovAppPatches/HideoutClass_Init_Patch.cs:18` | `HideoutClass_Init_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/TarkovAppPatches/MainMenuControllerClass_method_5_Transpiler.cs:18` | `MainMenuControllerClass_method_5_Transpiler` | alvo | `.GetMethod(nameof(MainMenuControllerClass.Struct438.MoveNext))` | |
| `Fika-Headless/Fika.Headless/Patches/TarkovAppPatches/MainMenuControllerClass_method_5_Transpiler.cs:21` | `MainMenuControllerClass_method_5_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Headless/Fika.Headless/Patches/TextureValidateFormat/TextureValidateFormatPatch1.cs:13` | `ValidateFormatPatch1` | alvo | `typeof(Texture).GetMethods(BindingFlags.NonPublic \| BindingFlags.Instance)` | |
| `Fika-Headless/Fika.Headless/Patches/TextureValidateFormat/TextureValidateFormatPatch1.cs:26` | `ValidateFormatPatch1` | atributo | `[PatchPostfix]` | |
| `Fika-Headless/Fika.Headless/Patches/TextureValidateFormat/TextureValidateFormatPatch2.cs:13` | `ValidateFormatPatch2` | alvo | `typeof(Texture).GetMethods(BindingFlags.NonPublic \| BindingFlags.Instance)` | |
| `Fika-Headless/Fika.Headless/Patches/TextureValidateFormat/TextureValidateFormatPatch2.cs:26` | `ValidateFormatPatch2` | atributo | `[PatchPostfix]` | |
| `Fika-Headless/Fika.Headless/Patches/TextureValidateFormat/TextureValidateFormatPatch3.cs:14` | `ValidateFormatPatch3` | alvo | `typeof(Texture).GetMethods(BindingFlags.NonPublic \| BindingFlags.Instance)` | |
| `Fika-Headless/Fika.Headless/Patches/TextureValidateFormat/TextureValidateFormatPatch3.cs:27` | `ValidateFormatPatch3` | atributo | `[PatchPostfix]` | |
| `Fika-Headless/Fika.Headless/Patches/Triggers/TriggerBallistic_method_2_Transpiler.cs:14` | `TriggerBallistic_method_2_Transpiler` | alvo | `typeof(TriggerBallistic).GetMethod(nameof(TriggerBallistic.method_2))` | |
| `Fika-Headless/Fika.Headless/Patches/Triggers/TriggerBallistic_method_2_Transpiler.cs:17` | `TriggerBallistic_method_2_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Headless/Fika.Headless/Patches/VRAM/VRAMPatch1.cs:14` | `VRAMPatch1` | alvo | `typeof(EnvironmentUIRoot).GetMethod("SetCameraActive")` | |
| `Fika-Headless/Fika.Headless/Patches/VRAM/VRAMPatch1.cs:18` | `VRAMPatch1` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/VRAM/VRAMPatch2.cs:14` | `VRAMPatch2` | alvo | `typeof(CameraClass).GetMethod("SetCamera")` | |
| `Fika-Headless/Fika.Headless/Patches/VRAM/VRAMPatch2.cs:18` | `VRAMPatch2` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/VRAM/VRAMPatch3.cs:12` | `VRAMPatch3` | alvo | `typeof(CameraClass).GetMethod("GetVRamUsage")` | |
| `Fika-Headless/Fika.Headless/Patches/VRAM/VRAMPatch3.cs:16` | `VRAMPatch3` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/VRAM/VRAMPatch4.cs:13` | `VRAMPatch4` | alvo | `typeof(GraphicsSettingsTab).GetMethod("UpdateRecommendedVRAMLabel")` | |
| `Fika-Headless/Fika.Headless/Patches/VRAM/VRAMPatch4.cs:17` | `VRAMPatch4` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/WeaponManagerClassPatches/UnderbarrelManagerClass_method_6_Patch.cs:12` | `UnderbarrelManagerClass_method_6_Patch` | alvo | `.GetMethod(nameof(Player.FirearmController.UnderbarrelManagerClass.method_6))` | |
| `Fika-Headless/Fika.Headless/Patches/WeaponManagerClassPatches/UnderbarrelManagerClass_method_6_Patch.cs:15` | `UnderbarrelManagerClass_method_6_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/WeaponManagerClassPatches/UnderbarrelManagerClass_method_7_Patch.cs:12` | `UnderbarrelManagerClass_method_7_Patch` | alvo | `.GetMethod(nameof(Player.FirearmController.UnderbarrelManagerClass.method_7))` | |
| `Fika-Headless/Fika.Headless/Patches/WeaponManagerClassPatches/UnderbarrelManagerClass_method_7_Patch.cs:15` | `UnderbarrelManagerClass_method_7_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/WeaponManagerClassPatches/WeaponManagerClass_method_3_Patch.cs:11` | `WeaponManagerClass_method_3_Patch` | alvo | `.GetMethod(nameof(WeaponManagerClass.method_3))` | |
| `Fika-Headless/Fika.Headless/Patches/WeaponManagerClassPatches/WeaponManagerClass_method_3_Patch.cs:14` | `WeaponManagerClass_method_3_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/WeaponManagerClassPatches/WeaponManagerClass_method_4_Patch.cs:11` | `WeaponManagerClass_method_4_Patch` | alvo | `.GetMethod(nameof(WeaponManagerClass.method_4))` | |
| `Fika-Headless/Fika.Headless/Patches/WeaponManagerClassPatches/WeaponManagerClass_method_4_Patch.cs:14` | `WeaponManagerClass_method_4_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Headless/Fika.Headless/Patches/WindowBreaker_method_11_Transpiler.cs:18` | `WindowBreaker_method_11_Transpiler` | alvo | `.GetMethod(nameof(WindowBreaker.method_11))` | |
| `Fika-Headless/Fika.Headless/Patches/WindowBreaker_method_11_Transpiler.cs:21` | `WindowBreaker_method_11_Transpiler` | atributo | `[PatchTranspiler]` | |

## 4. Chamadas BigBrain

| Arquivo:linha | Classe | Trecho | Coberto em |
|---|---|---|---|

## 5. Configuração (`.Bind`)

| Arquivo:linha | Classe | Trecho | Coberto em |
|---|---|---|---|
| `Fika-Headless/Fika.Headless/FikaHeadlessPlugin.cs:276` | `FikaHeadlessPlugin` | `UpdateRate = Config.Bind("Headless", "Update Rate", 60,` | |
| `Fika-Headless/Fika.Headless/FikaHeadlessPlugin.cs:280` | `FikaHeadlessPlugin` | `RAMCleanInterval = Config.Bind("Headless", "RAM Clean Interval", 15,` | |
| `Fika-Headless/Fika.Headless/FikaHeadlessPlugin.cs:284` | `FikaHeadlessPlugin` | `ShouldBotsSleep = Config.Bind("Headless", "Bot sleeping", false,` | |
| `Fika-Headless/Fika.Headless/FikaHeadlessPlugin.cs:287` | `FikaHeadlessPlugin` | `ShouldDestroyGraphics = Config.Bind("Headless", "Destroy Graphics", true,` | |
| `Fika-Headless/Fika.Headless/FikaHeadlessPlugin.cs:290` | `FikaHeadlessPlugin` | `DestroyRenderersOnSceneLoad = Config.Bind("Headless", "Destroy Renderers", true,` | |

## 6. Atributos BepInEx

| Arquivo:linha | Atributo | Coberto em |
|---|---|---|
| `Fika-Headless/Fika.Headless/FikaHeadlessPlugin.cs:45` | `[BepInPlugin("com.fika.headless", "Fika.Headless", HeadlessVersion)]` | |
| `Fika-Headless/Fika.Headless/FikaHeadlessPlugin.cs:46` | `[BepInDependency("com.fika.core", BepInDependency.DependencyFlags.HardDependency)]` | |
| `Fika-Headless/Fika.Headless/FikaHeadlessPlugin.cs:47` | `[BepInDependency("com.SPT.custom", BepInDependency.DependencyFlags.HardDependency)]` | |

## 7. Membros

| Arquivo:linha | Tipo | Espécie | Nome | Modificadores | Coberto em |
|---|---|---|---|---|---|
| `Fika-Headless/Fika.Headless.AssetNuker/FileHandler.cs:11` | `FileHandler` | campo | `_pngEncoder` | private static readonly | |
| `Fika-Headless/Fika.Headless.AssetNuker/FileHandler.cs:12` | `FileHandler` | campo | `_pictureData` | private static | |
| `Fika-Headless/Fika.Headless.AssetNuker/FileHandler.cs:14` | `FileHandler` | método | `CreatePictureStream` | internal static async | |
| `Fika-Headless/Fika.Headless.AssetNuker/FileHandler.cs:23` | `FileHandler` | método | `HandleBundleFile` | public static async | |
| `Fika-Headless/Fika.Headless.AssetNuker/FileHandler.cs:81` | `FileHandler` | método | `HandleAssetsFile` | public static async | |
| `Fika-Headless/Fika.Headless.AssetNuker/Program.cs:16` | `Program` | campo | `_signatureLength` | private static readonly | |
| `Fika-Headless/Fika.Headless.AssetNuker/Program.cs:17` | `Program` | campo | `_fileLock` | private static readonly | |
| `Fika-Headless/Fika.Headless.AssetNuker/Program.cs:18` | `Program` | campo | `_runningDirectory` | private static readonly | |
| `Fika-Headless/Fika.Headless.AssetNuker/Program.cs:19` | `Program` | campo | `_parallelOptions` | private static readonly | |
| `Fika-Headless/Fika.Headless.AssetNuker/Program.cs:24` | `Program` | propriedade | `_replacementImage` | public static | |
| `Fika-Headless/Fika.Headless.AssetNuker/Program.cs:26` | `Program` | método | `Main` | static async | |
| `Fika-Headless/Fika.Headless.AssetNuker/Program.cs:53` | `Program` | método | `RunPreChecks` | private static | |
| `Fika-Headless/Fika.Headless.AssetNuker/Program.cs:81` | `Program` | método | `CacheReplacements` | private static async | |
| `Fika-Headless/Fika.Headless.AssetNuker/Program.cs:104` | `Program` | método | `RenameModFiles` | private static async | |
| `Fika-Headless/Fika.Headless.AssetNuker/Program.cs:109` | `Program` | método | `RenameAndDeleteFiles` | private static | |
| `Fika-Headless/Fika.Headless.AssetNuker/Program.cs:118` | `Program` | método | `ProcessFiles` | private static async | |
| `Fika-Headless/Fika.Headless.AssetNuker/Program.cs:123` | `Program` | método | `ProcessFile` | private static async | |
| `Fika-Headless/Fika.Headless.AssetNuker/Program.cs:136` | `Program` | método | `IsValidFile` | private static | |
| `Fika-Headless/Fika.Headless.AssetNuker/Program.cs:163` | `Program` | método | `GetAllFiles` | private async static | |
| `Fika-Headless/Fika.Headless/Classes/FikaHeadlessTransitController.cs:24` | `FikaHeadlessTransitController` | construtor | `FikaHeadlessTransitController` |  | |
| `Fika-Headless/Fika.Headless/Classes/FikaHeadlessTransitController.cs:37` | `FikaHeadlessTransitController` | propriedade | `IsEvent` | public | |
| `Fika-Headless/Fika.Headless/Classes/FikaHeadlessTransitController.cs:47` | `FikaHeadlessTransitController` | campo | `_localRaidSettings` | private readonly | |
| `Fika-Headless/Fika.Headless/Classes/FikaHeadlessTransitController.cs:48` | `FikaHeadlessTransitController` | campo | `_server` | private readonly | |
| `Fika-Headless/Fika.Headless/Classes/FikaHeadlessTransitController.cs:49` | `FikaHeadlessTransitController` | campo | `_playersInTransitZone` | private readonly | |
| `Fika-Headless/Fika.Headless/Classes/FikaHeadlessTransitController.cs:50` | `FikaHeadlessTransitController` | campo | `_headlessTransit` | private | |
| `Fika-Headless/Fika.Headless/Classes/FikaHeadlessTransitController.cs:51` | `FikaHeadlessTransitController` | campo | `_transittedPlayers` | private readonly | |
| `Fika-Headless/Fika.Headless/Classes/FikaHeadlessTransitController.cs:52` | `FikaHeadlessTransitController` | campo | `_usedPoint` | private | |
| `Fika-Headless/Fika.Headless/Classes/FikaHeadlessTransitController.cs:62` | `FikaHeadlessTransitController` | método | `HeadlessOnPlayerEnter` | private | |
| `Fika-Headless/Fika.Headless/Classes/FikaHeadlessTransitController.cs:104` | `FikaHeadlessTransitController` | método | `method_11` | private | |
| `Fika-Headless/Fika.Headless/Classes/FikaHeadlessTransitController.cs:127` | `FikaHeadlessTransitController` | método | `method_10` | private | |
| `Fika-Headless/Fika.Headless/Classes/FikaHeadlessTransitController.cs:138` | `FikaHeadlessTransitController` | método | `method_9` | private | |
| `Fika-Headless/Fika.Headless/Classes/FikaHeadlessTransitController.cs:143` | `FikaHeadlessTransitController` | método | `HeadlessOnPlayerExit` | private | |
| `Fika-Headless/Fika.Headless/Classes/FikaHeadlessTransitController.cs:177` | `FikaHeadlessTransitController` | método | `InactivePointNotification` | public override | |
| `Fika-Headless/Fika.Headless/Classes/FikaHeadlessTransitController.cs:193` | `FikaHeadlessTransitController` | método | `Sizes` | public override | |
| `Fika-Headless/Fika.Headless/Classes/FikaHeadlessTransitController.cs:207` | `FikaHeadlessTransitController` | método | `Timers` | public override | |
| `Fika-Headless/Fika.Headless/Classes/FikaHeadlessTransitController.cs:222` | `FikaHeadlessTransitController` | método | `InteractWithTransit` | public override | |
| `Fika-Headless/Fika.Headless/Classes/FikaHeadlessTransitController.cs:242` | `FikaHeadlessTransitController` | método | `CheckForPlayers` | private | |
| `Fika-Headless/Fika.Headless/Classes/FikaHeadlessTransitController.cs:286` | `FikaHeadlessTransitController` | método | `Transit` | public override | |
| `Fika-Headless/Fika.Headless/Classes/FikaHeadlessTransitController.cs:305` | `FikaHeadlessTransitController` | método | `ExtractHeadlessClient` | private | |
| `Fika-Headless/Fika.Headless/Classes/FikaHeadlessTransitController.cs:320` | `FikaHeadlessTransitController` | método | `DelayHeadlessExtract` | private async | |
| `Fika-Headless/Fika.Headless/Classes/FikaHeadlessTransitController.cs:338` | `FikaHeadlessTransitController` | método | `StopHeadlessGameFromTransit` | private | |
| `Fika-Headless/Fika.Headless/Classes/FikaHeadlessTransitController.cs:343` | `FikaHeadlessTransitController` | método | `Dispose` | public override | |
| `Fika-Headless/Fika.Headless/Classes/FikaHeadlessTransitController.cs:349` | `FikaHeadlessTransitController` | método | `Init` | public | |
| `Fika-Headless/Fika.Headless/Classes/GameMode/HeadlessGame.cs:65` | `HeadlessGame` | propriedade | `ExtractedPlayers` | public | |
| `Fika-Headless/Fika.Headless/Classes/GameMode/HeadlessGame.cs:67` | `HeadlessGame` | propriedade | `ExitStatus` | public | |
| `Fika-Headless/Fika.Headless/Classes/GameMode/HeadlessGame.cs:69` | `HeadlessGame` | propriedade | `ExitLocation` | public | |
| `Fika-Headless/Fika.Headless/Classes/GameMode/HeadlessGame.cs:96` | `HeadlessGame` | propriedade | `_logger` | private | |
| `Fika-Headless/Fika.Headless/Classes/GameMode/HeadlessGame.cs:98` | `HeadlessGame` | propriedade | `BackendSession` | public | |
| `Fika-Headless/Fika.Headless/Classes/GameMode/HeadlessGame.cs:100` | `HeadlessGame` | propriedade | `GameController` | public | |
| `Fika-Headless/Fika.Headless/Classes/GameMode/HeadlessGame.cs:112` | `HeadlessGame` | propriedade | `GameWorld` | public | |
| `Fika-Headless/Fika.Headless/Classes/GameMode/HeadlessGame.cs:114` | `HeadlessGame` | campo | `_localRaidSettings` | private | |
| `Fika-Headless/Fika.Headless/Classes/GameMode/HeadlessGame.cs:115` | `HeadlessGame` | campo | `_exitCallback` | private | |
| `Fika-Headless/Fika.Headless/Classes/GameMode/HeadlessGame.cs:116` | `HeadlessGame` | campo | `_location` | private | |
| `Fika-Headless/Fika.Headless/Classes/GameMode/HeadlessGame.cs:117` | `HeadlessGame` | campo | `_tarkovDateTime` | private | |
| `Fika-Headless/Fika.Headless/Classes/GameMode/HeadlessGame.cs:118` | `HeadlessGame` | campo | `_dateTime` | private | |
| `Fika-Headless/Fika.Headless/Classes/GameMode/HeadlessGame.cs:119` | `HeadlessGame` | campo | `_voipDistance` | private | |
| `Fika-Headless/Fika.Headless/Classes/GameMode/HeadlessGame.cs:120` | `HeadlessGame` | campo | `_factoryTimes` | private readonly | |
| `Fika-Headless/Fika.Headless/Classes/GameMode/HeadlessGame.cs:132` | `HeadlessGame` | método | `Create` | public static | |
| `Fika-Headless/Fika.Headless/Classes/GameMode/HeadlessGame.cs:156` | `HeadlessGame` | campo | `num` | const | |
| `Fika-Headless/Fika.Headless/Classes/GameMode/HeadlessGame.cs:216` | `HeadlessGame` | método | `HandleLocationData` | private | |
| `Fika-Headless/Fika.Headless/Classes/GameMode/HeadlessGame.cs:241` | `HeadlessGame` | método | `DoWeatherThings` | private | |
| `Fika-Headless/Fika.Headless/Classes/GameMode/HeadlessGame.cs:271` | `HeadlessGame` | método | `Init` | public async | |
| `Fika-Headless/Fika.Headless/Classes/GameMode/HeadlessGame.cs:382` | `HeadlessGame` | método | `RunMemoryCleanup` | private | |
| `Fika-Headless/Fika.Headless/Classes/GameMode/HeadlessGame.cs:397` | `HeadlessGame` | método | `InitializeCameraAndUnloadAssets` | private | |
| `Fika-Headless/Fika.Headless/Classes/GameMode/HeadlessGame.cs:452` | `HeadlessGame` | método | `FinishRaidSetup` | private | |
| `Fika-Headless/Fika.Headless/Classes/GameMode/HeadlessGame.cs:458` | `HeadlessGame` | método | `FinishHeadlessRaidSetup` | private | |
| `Fika-Headless/Fika.Headless/Classes/GameMode/HeadlessGame.cs:466` | `HeadlessGame` | método | `StartBotSystemsAndCountdown` | private async | |
| `Fika-Headless/Fika.Headless/Classes/GameMode/HeadlessGame.cs:471` | `HeadlessGame` | método | `LoadLoot` | private async | |
| `Fika-Headless/Fika.Headless/Classes/GameMode/HeadlessGame.cs:533` | `HeadlessGame` | método | `HandleProgress` | private | |
| `Fika-Headless/Fika.Headless/Classes/GameMode/HeadlessGame.cs:541` | `HeadlessGame` | método | `StaticUpdateFunction` | private | |
| `Fika-Headless/Fika.Headless/Classes/GameMode/HeadlessGame.cs:551` | `HeadlessGame` | método | `GetResourceKeys` | private | |
| `Fika-Headless/Fika.Headless/Classes/GameMode/HeadlessGame.cs:556` | `HeadlessGame` | método | `IsItemSpecialContainer` | private | |
| `Fika-Headless/Fika.Headless/Classes/GameMode/HeadlessGame.cs:561` | `HeadlessGame` | método | `IsLootItemContainer` | public | |
| `Fika-Headless/Fika.Headless/Classes/GameMode/HeadlessGame.cs:566` | `HeadlessGame` | método | `ItemFromPositionClass` | public | |
| `Fika-Headless/Fika.Headless/Classes/GameMode/HeadlessGame.cs:571` | `HeadlessGame` | método | `IsHeard` | public | |
| `Fika-Headless/Fika.Headless/Classes/GameMode/HeadlessGame.cs:576` | `HeadlessGame` | método | `ReportAbuse` | public | |
| `Fika-Headless/Fika.Headless/Classes/GameMode/HeadlessGame.cs:581` | `HeadlessGame` | método | `Stop` | public | |
| `Fika-Headless/Fika.Headless/Classes/GameMode/HeadlessGame.cs:662` | `HeadlessGame` | método | `CleanUp` | private | |
| `Fika-Headless/Fika.Headless/Classes/GameMode/HeadlessGame.cs:669` | `HeadlessGame` | método | `FixedUpdate` | public override | |
| `Fika-Headless/Fika.Headless/Classes/GameMode/HeadlessGameController.cs:18` | `None` | método | `HeadlessGameController` | internal | |
| `Fika-Headless/Fika.Headless/Classes/GameMode/HeadlessGameController.cs:22` | `None` | método | `SetupEventsAndExfils` | public override | |
| `Fika-Headless/Fika.Headless/Classes/GameMode/HeadlessGameController.cs:85` | `None` | método | `ActivateBots` | public | |
| `Fika-Headless/Fika.Headless/Classes/GameMode/HeadlessGameController.cs:90` | `None` | método | `CreateSpawnSystem` | public override | |
| `Fika-Headless/Fika.Headless/Classes/GameMode/HeadlessGameController.cs:107` | `None` | método | `WaitForHeadlessInit` | public | |
| `Fika-Headless/Fika.Headless/Classes/GameMode/HeadlessGameController.cs:138` | `None` | método | `InitializeTransitSystem` | public override | |
| `Fika-Headless/Fika.Headless/Classes/HeadlessClientMovementContext.cs:8` | `HeadlessClientMovementContext` | método | `ApplyGravity` | public override | |
| `Fika-Headless/Fika.Headless/Classes/HeadlessClientMovementContext.cs:13` | `HeadlessClientMovementContext` | método | `Create` | public new static | |
| `Fika-Headless/Fika.Headless/Classes/HeadlessClientMovementContext.cs:19` | `HeadlessClientMovementContext` | método | `DirectApplyMotion` | public override | |
| `Fika-Headless/Fika.Headless/Classes/HeadlessMovementContext.cs:9` | `HeadlessMovementContext` | campo | `_onMotion` | private | |
| `Fika-Headless/Fika.Headless/Classes/HeadlessMovementContext.cs:11` | `HeadlessMovementContext` | método | `Create` | public new static | |
| `Fika-Headless/Fika.Headless/Classes/HeadlessMovementContext.cs:22` | `HeadlessMovementContext` | método | `DirectApplyMotion` | public override | |
| `Fika-Headless/Fika.Headless/Classes/HeadlessRaidController.cs:8` | `HeadlessRaidController` | método | `FixedUpdate` | protected | |
| `Fika-Headless/Fika.Headless/Classes/HeadlessWebSocket.cs:16` | `HeadlessWebSocket` | campo | `_logger` | private static readonly | |
| `Fika-Headless/Fika.Headless/Classes/HeadlessWebSocket.cs:18` | `HeadlessWebSocket` | propriedade | `Host` | public | |
| `Fika-Headless/Fika.Headless/Classes/HeadlessWebSocket.cs:19` | `HeadlessWebSocket` | propriedade | `Url` | public | |
| `Fika-Headless/Fika.Headless/Classes/HeadlessWebSocket.cs:20` | `HeadlessWebSocket` | propriedade | `SessionId` | public | |
| `Fika-Headless/Fika.Headless/Classes/HeadlessWebSocket.cs:29` | `HeadlessWebSocket` | campo | `_webSocket` | private readonly | |
| `Fika-Headless/Fika.Headless/Classes/HeadlessWebSocket.cs:30` | `HeadlessWebSocket` | campo | `_attempts` | private | |
| `Fika-Headless/Fika.Headless/Classes/HeadlessWebSocket.cs:32` | `HeadlessWebSocket` | construtor | `HeadlessWebSocket` |  | |
| `Fika-Headless/Fika.Headless/Classes/HeadlessWebSocket.cs:52` | `HeadlessWebSocket` | método | `Connect` | public | |
| `Fika-Headless/Fika.Headless/Classes/HeadlessWebSocket.cs:59` | `HeadlessWebSocket` | método | `Close` | public | |
| `Fika-Headless/Fika.Headless/Classes/HeadlessWebSocket.cs:64` | `HeadlessWebSocket` | método | `WebSocket_OnOpen` | private | |
| `Fika-Headless/Fika.Headless/Classes/HeadlessWebSocket.cs:70` | `HeadlessWebSocket` | método | `WebSocket_OnMessage` | private | |
| `Fika-Headless/Fika.Headless/Classes/HeadlessWebSocket.cs:113` | `HeadlessWebSocket` | método | `WebSocket_OnError` | private | |
| `Fika-Headless/Fika.Headless/Classes/HeadlessWebSocket.cs:118` | `HeadlessWebSocket` | método | `WebSocket_OnClose` | private | |
| `Fika-Headless/Fika.Headless/Classes/HeadlessWebSocket.cs:126` | `HeadlessWebSocket` | método | `RetryConnect` | private async | |
| `Fika-Headless/Fika.Headless/FikaHeadlessPlugin.cs:50` | `FikaHeadlessPlugin` | campo | `HeadlessVersion` | public const | |
| `Fika-Headless/Fika.Headless/FikaHeadlessPlugin.cs:52` | `FikaHeadlessPlugin` | propriedade | `Instance` | public static | |
| `Fika-Headless/Fika.Headless/FikaHeadlessPlugin.cs:53` | `FikaHeadlessPlugin` | campo | `FikaHeadlessLogger` | public static | |
| `Fika-Headless/Fika.Headless/FikaHeadlessPlugin.cs:61` | `FikaHeadlessPlugin` | propriedade | `CanHost` | public | |
| `Fika-Headless/Fika.Headless/FikaHeadlessPlugin.cs:62` | `FikaHeadlessPlugin` | propriedade | `CurrentRaidCount` | public | |
| `Fika-Headless/Fika.Headless/FikaHeadlessPlugin.cs:64` | `FikaHeadlessPlugin` | campo | `_fikaHeadlessWebSocket` | private | |
| `Fika-Headless/Fika.Headless/FikaHeadlessPlugin.cs:65` | `FikaHeadlessPlugin` | campo | `_gcCounter` | private | |
| `Fika-Headless/Fika.Headless/FikaHeadlessPlugin.cs:66` | `FikaHeadlessPlugin` | campo | `_gcPoint` | private | |
| `Fika-Headless/Fika.Headless/FikaHeadlessPlugin.cs:67` | `FikaHeadlessPlugin` | campo | `_invalidPluginsFound` | private | |
| `Fika-Headless/Fika.Headless/FikaHeadlessPlugin.cs:68` | `FikaHeadlessPlugin` | campo | `_restartAfterAmountOfRaids` | private | |
| `Fika-Headless/Fika.Headless/FikaHeadlessPlugin.cs:69` | `FikaHeadlessPlugin` | campo | `_hasVerified` | private | |
| `Fika-Headless/Fika.Headless/FikaHeadlessPlugin.cs:71` | `FikaHeadlessPlugin` | propriedade | `UpdateRate` | public static | |
| `Fika-Headless/Fika.Headless/FikaHeadlessPlugin.cs:72` | `FikaHeadlessPlugin` | propriedade | `RAMCleanInterval` | public static | |
| `Fika-Headless/Fika.Headless/FikaHeadlessPlugin.cs:73` | `FikaHeadlessPlugin` | propriedade | `ShouldBotsSleep` | public static | |
| `Fika-Headless/Fika.Headless/FikaHeadlessPlugin.cs:74` | `FikaHeadlessPlugin` | propriedade | `ShouldDestroyGraphics` | public static | |
| `Fika-Headless/Fika.Headless/FikaHeadlessPlugin.cs:75` | `FikaHeadlessPlugin` | propriedade | `DestroyRenderersOnSceneLoad` | public static | |
| `Fika-Headless/Fika.Headless/FikaHeadlessPlugin.cs:95` | `FikaHeadlessPlugin` | método | `Awake` | protected | |
| `Fika-Headless/Fika.Headless/FikaHeadlessPlugin.cs:132` | `FikaHeadlessPlugin` | método | `TrySetConsoleTitle` | private | |
| `Fika-Headless/Fika.Headless/FikaHeadlessPlugin.cs:145` | `FikaHeadlessPlugin` | método | `Update` | protected | |
| `Fika-Headless/Fika.Headless/FikaHeadlessPlugin.cs:165` | `FikaHeadlessPlugin` | método | `DisableSPTPatches` | private | |
| `Fika-Headless/Fika.Headless/FikaHeadlessPlugin.cs:191` | `FikaHeadlessPlugin` | método | `DisableFikaCorePatches` | private static | |
| `Fika-Headless/Fika.Headless/FikaHeadlessPlugin.cs:213` | `FikaHeadlessPlugin` | método | `StartDebugGame` | private | |
| `Fika-Headless/Fika.Headless/FikaHeadlessPlugin.cs:225` | `FikaHeadlessPlugin` | método | `CleanupLogFiles` | private | |
| `Fika-Headless/Fika.Headless/FikaHeadlessPlugin.cs:274` | `FikaHeadlessPlugin` | método | `SetupConfig` | private | |
| `Fika-Headless/Fika.Headless/FikaHeadlessPlugin.cs:300` | `FikaHeadlessPlugin` | método | `OnFikaStartRaid` | public | |
| `Fika-Headless/Fika.Headless/FikaHeadlessPlugin.cs:347` | `FikaHeadlessPlugin` | método | `RunPluginValidation` | public async | |
| `Fika-Headless/Fika.Headless/FikaHeadlessPlugin.cs:392` | `FikaHeadlessPlugin` | método | `CreateHeadlessWebsocket` | private | |
| `Fika-Headless/Fika.Headless/FikaHeadlessPlugin.cs:404` | `FikaHeadlessPlugin` | método | `VerifyPlugins` | private | |
| `Fika-Headless/Fika.Headless/FikaHeadlessPlugin.cs:454` | `FikaHeadlessPlugin` | método | `BeginFikaStartRaid` | private async | |
| `Fika-Headless/Fika.Headless/FikaHeadlessPlugin.cs:556` | `FikaHeadlessPlugin` | método | `WaitForPlayersToConnect` | private async | |
| `Fika-Headless/Fika.Headless/FikaHeadlessPlugin.cs:567` | `FikaHeadlessPlugin` | método | `OnReady` | public | |
| `Fika-Headless/Fika.Headless/FikaHeadlessPlugin.cs:583` | `FikaHeadlessPlugin` | método | `ToggleFramelimit` | public | |
| `Fika-Headless/Fika.Headless/FikaHeadlessPlugin.cs:606` | `FikaHeadlessPlugin` | método | `GetHeadlessRestartAfterRaidAmount` | private | |
| `Fika-Headless/Fika.Headless/Patches/Airdrop/AirdropEventClass_FlareSuccessEventHandler_Patch.cs:13` | `AirdropEventClass_FlareSuccessEventHandler_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/Airdrop/AirdropEventClass_FlareSuccessEventHandler_Patch.cs:20` | `AirdropEventClass_FlareSuccessEventHandler_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/Audio/AmbientPlayerAutoPanner_Awake_Patch.cs:10` | `AmbientPlayerAutoPanner_Awake_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/Audio/AmbientPlayerAutoPanner_Awake_Patch.cs:16` | `AmbientPlayerAutoPanner_Awake_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/Audio/AmbientSoundPlayer_Awake_Patch.cs:9` | `AmbientSoundPlayer_Awake_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/Audio/AmbientSoundPlayer_Awake_Patch.cs:15` | `AmbientSoundPlayer_Awake_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/Audio/AudioSource_Play_Transpiler.cs:12` | `AudioSource_Play_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/Audio/AudioSource_Play_Transpiler.cs:20` | `AudioSource_Play_Transpiler` | método | `Transpile` | public static | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BaseAmbientSoundPlayer_Awake_Patch.cs:9` | `BaseAmbientSoundPlayer_Awake_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BaseAmbientSoundPlayer_Awake_Patch.cs:15` | `BaseAmbientSoundPlayer_Awake_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BaseAmbientSoundPlayer_Stop_Transpiler.cs:12` | `BaseAmbientSoundPlayer_Stop_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BaseAmbientSoundPlayer_Stop_Transpiler.cs:18` | `BaseAmbientSoundPlayer_Stop_Transpiler` | método | `Transpile` | public static | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BaseRandomAmbientSoundPlayer_Awake_Patch.cs:9` | `EventLoopPlayer_Awake_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BaseRandomAmbientSoundPlayer_Awake_Patch.cs:15` | `EventLoopPlayer_Awake_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BaseSpatialAudioPortal_Awake_Transpiler - Copy.cs:11` | `AudioSourceCulling_method_1_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BaseSpatialAudioPortal_Awake_Transpiler - Copy.cs:17` | `AudioSourceCulling_method_1_Transpiler` | método | `Transpile` | public static | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BaseSpatialAudioPortal_Awake_Transpiler.cs:12` | `BaseSpatialAudioPortal_Awake_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BaseSpatialAudioPortal_Awake_Transpiler.cs:18` | `BaseSpatialAudioPortal_Awake_Transpiler` | método | `Transpile` | public static | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_AddToAudioSourceQueue_Transpiler.cs:11` | `BetterAudio_AddToAudioSourceQueue_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_AddToAudioSourceQueue_Transpiler.cs:17` | `BetterAudio_AddToAudioSourceQueue_Transpiler` | método | `Transpile` | public static | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_BorrowWeaponAudioQueue_Transpiler.cs:11` | `BetterAudio_BorrowWeaponAudioQueue_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_BorrowWeaponAudioQueue_Transpiler.cs:17` | `BetterAudio_BorrowWeaponAudioQueue_Transpiler` | método | `Transpile` | public static | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_LimitedPlayNonSpatial_Transpiler.cs:11` | `BetterAudio_LimitedPlayNonSpatial_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_LimitedPlayNonSpatial_Transpiler.cs:17` | `BetterAudio_LimitedPlayNonSpatial_Transpiler` | método | `Transpile` | public static | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_LimitedPlay_Transpiler.cs:12` | `BetterAudio_LimitedPlay_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_LimitedPlay_Transpiler.cs:20` | `BetterAudio_LimitedPlay_Transpiler` | método | `Transpile` | public static | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayAtPoint1_Transpiler.cs:12` | `BetterAudio_PlayAtPoint1_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayAtPoint1_Transpiler.cs:20` | `BetterAudio_PlayAtPoint1_Transpiler` | método | `Transpile` | public static | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayAtPoint2_Transpiler.cs:12` | `BetterAudio_PlayAtPoint2_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayAtPoint2_Transpiler.cs:19` | `BetterAudio_PlayAtPoint2_Transpiler` | método | `Transpile` | public static | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayAtPoint3_Transpiler.cs:12` | `BetterAudio_PlayAtPoint3_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayAtPoint3_Transpiler.cs:20` | `BetterAudio_PlayAtPoint3_Transpiler` | método | `Transpile` | public static | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayAtPoint4_Transpiler.cs:12` | `BetterAudio_PlayAtPoint4_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayAtPoint4_Transpiler.cs:20` | `BetterAudio_PlayAtPoint4_Transpiler` | método | `Transpile` | public static | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayAtPointDelayed1_Transpiler.cs:12` | `BetterAudio_PlayAtPointDelayed1_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayAtPointDelayed1_Transpiler.cs:20` | `BetterAudio_PlayAtPointDelayed1_Transpiler` | método | `Transpile` | public static | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayAtPointDelayed2_Transpiler.cs:13` | `BetterAudio_PlayAtPointDelayed2_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayAtPointDelayed2_Transpiler.cs:21` | `BetterAudio_PlayAtPointDelayed2_Transpiler` | método | `Transpile` | public static | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayAtPointDistant_Transpiler.cs:11` | `BetterAudio_PlayAtPointDistant_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayAtPointDistant_Transpiler.cs:17` | `BetterAudio_PlayAtPointDistant_Transpiler` | método | `Transpile` | public static | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayDropItem1_Transpiler.cs:12` | `BetterAudio_PlayDropItem1_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayDropItem1_Transpiler.cs:18` | `BetterAudio_PlayDropItem1_Transpiler` | método | `Transpile` | public static | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayDropItem2_Transpiler.cs:12` | `BetterAudio_PlayDropItem2_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayDropItem2_Transpiler.cs:18` | `BetterAudio_PlayDropItem2_Transpiler` | método | `Transpile` | public static | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayNonspatial_Transpiler.cs:11` | `BetterAudio_PlayNonspatial_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayNonspatial_Transpiler.cs:17` | `BetterAudio_PlayNonspatial_Transpiler` | método | `Transpile` | public static | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_StartTinnitusEffect_Transpiler.cs:11` | `BetterAudio_StartTinnitusEffect_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_StartTinnitusEffect_Transpiler.cs:17` | `BetterAudio_StartTinnitusEffect_Transpiler` | método | `Transpile` | public static | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_TryPlayAtPoint_Transpiler.cs:11` | `BetterAudio_TryPlayAtPoint_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_TryPlayAtPoint_Transpiler.cs:17` | `BetterAudio_TryPlayAtPoint_Transpiler` | método | `Transpile` | public static | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_Update_Transpiler.cs:11` | `BetterAudio_Update_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_Update_Transpiler.cs:18` | `BetterAudio_Update_Transpiler` | método | `Transpile` | public static | |
| `Fika-Headless/Fika.Headless/Patches/Audio/EventLoopPlayer_Awake_Patch.cs:9` | `BaseRandomAmbientSoundPlayer_Awake_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/Audio/EventLoopPlayer_Awake_Patch.cs:15` | `BaseRandomAmbientSoundPlayer_Awake_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/Audio/EventRandomPlayer_Awake_Patch.cs:9` | `EventRandomPlayer_Awake_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/Audio/EventRandomPlayer_Awake_Patch.cs:15` | `EventRandomPlayer_Awake_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/Audio/LoopAmbientSoundPlayer_Awake_Patch.cs:9` | `LoopAmbientSoundPlayer_Awake_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/Audio/LoopAmbientSoundPlayer_Awake_Patch.cs:15` | `LoopAmbientSoundPlayer_Awake_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/Audio/SeasonAmbientSoundPlayer_Awake_Patch.cs:9` | `SeasonAmbientSoundPlayer_Awake_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/Audio/SeasonAmbientSoundPlayer_Awake_Patch.cs:15` | `SeasonAmbientSoundPlayer_Awake_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/Audio/SeasonLoopAmbientSoundPlayer_Awake_Patch.cs:9` | `SeasonLoopAmbientSoundPlayer_Awake_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/Audio/SeasonLoopAmbientSoundPlayer_Awake_Patch.cs:15` | `SeasonLoopAmbientSoundPlayer_Awake_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/Audio/SoundPlayerRandomPointComponent_Awake_Patch.cs:9` | `SoundPlayerRandomPointComponent_Awake_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/Audio/SoundPlayerRandomPointComponent_Awake_Patch.cs:15` | `SoundPlayerRandomPointComponent_Awake_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/Audio/TarkovApplication_method_43_Patch.cs:12` | `TarkovApplication_method_43_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/Audio/TarkovApplication_method_43_Patch.cs:18` | `TarkovApplication_method_43_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/Audio/Tripwire/GClass2581_PlayCollisionSound_Transpiler.cs:11` | `GClass2581_PlayCollisionSound_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/Audio/Tripwire/GClass2581_PlayCollisionSound_Transpiler.cs:18` | `GClass2581_PlayCollisionSound_Transpiler` | método | `Transpile` | public static | |
| `Fika-Headless/Fika.Headless/Patches/Audio/Tripwire/GClass2581_PlayFuzeSound_Transpiler.cs:11` | `GClass2581_PlayFuzeSound_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/Audio/Tripwire/GClass2581_PlayFuzeSound_Transpiler.cs:18` | `GClass2581_PlayFuzeSound_Transpiler` | método | `Transpile` | public static | |
| `Fika-Headless/Fika.Headless/Patches/Audio/Tripwire/GClass2581_PlayPinSound_Transpiler.cs:11` | `GClass2581_PlayPinSound_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/Audio/Tripwire/GClass2581_PlayPinSound_Transpiler.cs:18` | `GClass2581_PlayPinSound_Transpiler` | método | `Transpile` | public static | |
| `Fika-Headless/Fika.Headless/Patches/Audio/Tripwire/GClass2581_PlayPlantSound_Transpiler.cs:11` | `GClass2581_PlayPlantSound_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/Audio/Tripwire/GClass2581_PlayPlantSound_Transpiler.cs:18` | `GClass2581_PlayPlantSound_Transpiler` | método | `Transpile` | public static | |
| `Fika-Headless/Fika.Headless/Patches/Audio/WindowBreaker_method_22_Transpiler.cs:12` | `WindowBreaker_method_22_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/Audio/WindowBreaker_method_22_Transpiler.cs:19` | `WindowBreaker_method_22_Transpiler` | método | `Transpile` | public static | |
| `Fika-Headless/Fika.Headless/Patches/Audio/WindowBreaker_method_23_Transpiler.cs:12` | `WindowBreaker_method_23_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/Audio/WindowBreaker_method_23_Transpiler.cs:19` | `WindowBreaker_method_23_Transpiler` | método | `Transpile` | public static | |
| `Fika-Headless/Fika.Headless/Patches/Audio/WorldInteractiveObject_PlaySoundAtPoint_Transpiler.cs:12` | `WorldInteractiveObject_PlaySoundAtPoint_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/Audio/WorldInteractiveObject_PlaySoundAtPoint_Transpiler.cs:18` | `WorldInteractiveObject_PlaySoundAtPoint_Transpiler` | método | `Transpile` | public static | |
| `Fika-Headless/Fika.Headless/Patches/BTR/BTRControllerClass_method_18_Transpiler.cs:14` | `BTRControllerClass_method_18_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/BTR/BTRControllerClass_method_18_Transpiler.cs:21` | `BTRControllerClass_method_18_Transpiler` | método | `Transpile` | public static | |
| `Fika-Headless/Fika.Headless/Patches/BTR/BTRControllerClass_method_19_Transpiler.cs:14` | `BTRControllerClass_method_19_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/BTR/BTRControllerClass_method_19_Transpiler.cs:21` | `BTRControllerClass_method_19_Transpiler` | método | `Transpile` | public static | |
| `Fika-Headless/Fika.Headless/Patches/BTR/BtrSoundController_UpdateImpactPlayers_Patch.cs:12` | `BtrSoundController_UpdateImpactPlayers_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/BTR/BtrSoundController_UpdateImpactPlayers_Patch.cs:19` | `BtrSoundController_UpdateImpactPlayers_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/BaseGrenadeHansController_vmethod_0_Transpiler.cs:12` | `BaseGrenadeHansController_vmethod_0_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/BaseGrenadeHansController_vmethod_0_Transpiler.cs:19` | `BaseGrenadeHansController_vmethod_0_Transpiler` | método | `Transpile` | public static | |
| `Fika-Headless/Fika.Headless/Patches/BotStandBy_Update_Transpiler.cs:15` | `BotStandBy_Update_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/BotStandBy_Update_Transpiler.cs:22` | `BotStandBy_Update_Transpiler` | método | `Transpile` | public static | |
| `Fika-Headless/Fika.Headless/Patches/CarExtraction_Update_Patch.cs:9` | `CarExtraction_Update_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/CarExtraction_Update_Patch.cs:16` | `CarExtraction_Update_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/Class444_Run_Patch.cs:12` | `Class444_Run_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/Class444_Run_Patch.cs:18` | `Class444_Run_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/ConsoleScreen_OnProfileReceive_Patch.cs:12` | `ConsoleScreen_OnProfileReceive_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/ConsoleScreen_OnProfileReceive_Patch.cs:19` | `ConsoleScreen_OnProfileReceive_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/CoopPlayer_CreateMovementContext_Patch.cs:11` | `CoopPlayer_CreateMovementContext_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/CoopPlayer_CreateMovementContext_Patch.cs:18` | `CoopPlayer_CreateMovementContext_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/DLSS/DLSSPatch1.cs:11` | `DLSSPatch1` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/DLSS/DLSSPatch1.cs:18` | `DLSSPatch1` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/DLSS/DLSSPatch2.cs:10` | `DLSSPatch2` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/DLSS/DLSSPatch2.cs:17` | `DLSSPatch2` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/DLSS/DLSSPatch3.cs:10` | `DLSSPatch3` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/DLSS/DLSSPatch3.cs:17` | `DLSSPatch3` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/DLSS/DLSSPatch4.cs:10` | `DLSSPatch4` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/DLSS/DLSSPatch4.cs:21` | `DLSSPatch4` | método | `Postfix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/AmbientLight_Start_Patch.cs:8` | `AmbientLight_Start_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/AmbientLight_Start_Patch.cs:14` | `AmbientLight_Start_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/AnticheatMipMapChecker_Awake_Patch.cs:8` | `AnticheatMipMapChecker_Awake_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/AnticheatMipMapChecker_Awake_Patch.cs:14` | `AnticheatMipMapChecker_Awake_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/CameraNuker_Patch.cs:13` | `CameraNuker` | campo | `_deleteTypes` | private static | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/CameraNuker_Patch.cs:57` | `CameraNuker` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/CameraNuker_Patch.cs:63` | `CameraNuker` | método | `Postfix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/CloudController_Patches.cs:9` | `CloudController_OnEnable_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/CloudController_Patches.cs:15` | `CloudController_OnEnable_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/CloudController_Patches.cs:24` | `CloudController_UpdateAmbient_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/CloudController_Patches.cs:30` | `CloudController_UpdateAmbient_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/ControlledLampGroup_Start_Patch.cs:8` | `ControlledLampGroup_Start_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/ControlledLampGroup_Start_Patch.cs:14` | `ControlledLampGroup_Start_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/DistantShadow_Patches.cs:8` | `DistantShadow_Awake_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/DistantShadow_Patches.cs:14` | `DistantShadow_Awake_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/DistantShadow_Patches.cs:24` | `DistantShadow_Update_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/DistantShadow_Patches.cs:30` | `DistantShadow_Update_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/DistortRenderer_Start_Patch.cs:8` | `DistortRenderer_Start_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/DistortRenderer_Start_Patch.cs:14` | `DistortRenderer_Start_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/EffectsController_method_0_Patch.cs:10` | `EffectsController_method_0_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/EffectsController_method_0_Patch.cs:16` | `EffectsController_method_0_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/FlareLight_OnEnable_Patch.cs:9` | `FlareLight_OnEnable_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/FlareLight_OnEnable_Patch.cs:15` | `FlareLight_OnEnable_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/FlareSceneSettings_Awake_Patch.cs:9` | `FlareSceneSettings_Awake_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/FlareSceneSettings_Awake_Patch.cs:15` | `FlareSceneSettings_Awake_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/Flicker_Awake_Patch.cs:9` | `Flicker_Awake_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/Flicker_Awake_Patch.cs:15` | `Flicker_Awake_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/GClass3687_SetResolution_Patch.cs:8` | `GClass3687_SetResolution_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/GClass3687_SetResolution_Patch.cs:15` | `GClass3687_SetResolution_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/GPUInstancerDetailManager_Awake_Patch.cs:9` | `GPUInstancerDetailManager_Awake_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/GPUInstancerDetailManager_Awake_Patch.cs:15` | `GPUInstancerDetailManager_Awake_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/GPUInstancerHiZOcclusionGenerator_Awake_Patch.cs:9` | `GPUInstancerHiZOcclusionGenerator_Awake_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/GPUInstancerHiZOcclusionGenerator_Awake_Patch.cs:15` | `GPUInstancerHiZOcclusionGenerator_Awake_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/GPUInstancerManager_Update_Transpiler.cs:12` | `GPUInstancerManager_Update_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/GPUInstancerManager_Update_Transpiler.cs:18` | `GPUInstancerManager_Update_Transpiler` | método | `Transpile` | public static | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/GrassInitialization_Awake_Patch.cs:9` | `GrassInitialization_Awake_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/GrassInitialization_Awake_Patch.cs:16` | `GrassInitialization_Awake_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/GrassInitialization_OnEnable_Patch.cs:8` | `LaserBeam_Awake_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/GrassInitialization_OnEnable_Patch.cs:15` | `LaserBeam_Awake_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/ImpostorsRenderer_OnEnable_Patch.cs:12` | `ImpostorsRenderer_OnEnable_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/ImpostorsRenderer_OnEnable_Patch.cs:18` | `ImpostorsRenderer_OnEnable_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/LoadScenePatch.cs:14` | `LoadScenePatch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/LoadScenePatch.cs:20` | `LoadScenePatch` | método | `Postfix` | static | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/LoadScenePatch.cs:31` | `SceneModificationHandler` | método | `WaitForSceneLoad` | public | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/LoadScenePatch.cs:50` | `SceneModificationHandler` | método | `ModifyLoadedScene` | private | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/LoadScenePatch.cs:59` | `SceneModificationHandler` | campo | `_protectedComponents` | private static readonly | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/LoadScenePatch.cs:71` | `SceneModificationHandler` | método | `DestroyRenderers` | private | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/LocalDustParticlesParent_Awake_Patch.cs:8` | `LocalDustParticlesParent_Awake_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/LocalDustParticlesParent_Awake_Patch.cs:14` | `LocalDustParticlesParent_Awake_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/ParticleIntensityFromAnimator_Awake_Patch.cs:9` | `ParticleIntensityFromAnimator_Awake_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/ParticleIntensityFromAnimator_Awake_Patch.cs:15` | `ParticleIntensityFromAnimator_Awake_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/PerfectCullingCrossSceneGroup_Update_Transpiler.cs:12` | `PerfectCullingCrossSceneGroup_Update_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/PerfectCullingCrossSceneGroup_Update_Transpiler.cs:18` | `PerfectCullingCrossSceneGroup_Update_Transpiler` | método | `Transpile` | public static | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/RainController_Awake_Patch.cs:8` | `RainController_Awake_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/RainController_Awake_Patch.cs:14` | `RainController_Awake_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/RainFallDrops_Awake_Patch.cs:8` | `RainFallDrops_Awake_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/RainFallDrops_Awake_Patch.cs:14` | `RainFallDrops_Awake_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/ScopeMaskRenderer_Awake_Patch.cs:9` | `ScopeMaskRenderer_Awake_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/ScopeMaskRenderer_Awake_Patch.cs:15` | `ScopeMaskRenderer_Awake_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/SingleFlareController_OnEnable_Patch.cs:8` | `SingleFlareController_OnEnable_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/SingleFlareController_OnEnable_Patch.cs:14` | `SingleFlareController_OnEnable_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/StaticDeferredDecalRenderer_Awake_Patch.cs:8` | `StaticDeferredDecalRenderer_Awake_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/StaticDeferredDecalRenderer_Awake_Patch.cs:14` | `StaticDeferredDecalRenderer_Awake_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/StaticDeferredDecal_OnEnable_Patch.cs:8` | `StaticDeferredDecal_OnEnable_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/StaticDeferredDecal_OnEnable_Patch.cs:15` | `StaticDeferredDecal_OnEnable_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/TextureDecalsPainter_Awake_Patch.cs:8` | `TextureDecalsPainter_Awake_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/TextureDecalsPainter_Awake_Patch.cs:15` | `TextureDecalsPainter_Awake_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/TextureDecalsPainter_Awake_Patch.cs:22` | `TextureDecalsPainter_Awake_Patch` | método | `FakeClassFunc` | private static | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/TubeLight_Start_Patch.cs:8` | `TubeLight_Start_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/TubeLight_Start_Patch.cs:14` | `TubeLight_Start_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/VolumetricLightRenderer_Awake_Patch.cs:8` | `VolumetricLightRenderer_Awake_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/VolumetricLightRenderer_Awake_Patch.cs:14` | `VolumetricLightRenderer_Awake_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/WaterRendererv3_OnEnable_Patch.cs:9` | `WaterRendererv3_OnEnable_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/WaterRendererv3_OnEnable_Patch.cs:15` | `WaterRendererv3_OnEnable_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/ErrorScreen_Show_Patch.cs:9` | `ErrorScreen_Show_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/ErrorScreen_Show_Patch.cs:16` | `ErrorScreen_Show_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/GClass3887_HasItems_Patch.cs:9` | `GClass3887_HasItems_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/GClass3887_HasItems_Patch.cs:17` | `GClass3887_HasItems_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/GameMode/Headless_LocalGameCreator_Patch.cs:21` | `Headless_LocalGameCreator_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/GameMode/Headless_LocalGameCreator_Patch.cs:28` | `Headless_LocalGameCreator_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/GameMode/Headless_LocalGameCreator_Patch.cs:43` | `Headless_LocalGameCreator_Patch` | método | `CreateFikaGame` | public static async | |
| `Fika-Headless/Fika.Headless/Patches/GameMode/Headless_LocalGameCreator_Patch.cs:153` | `Headless_LocalGameCreator_Patch` | método | `GetRaidMinutes` | private static | |
| `Fika-Headless/Fika.Headless/Patches/GameMode/Headless_LocalGameCreator_Patch.cs:158` | `Headless_LocalGameCreator_Patch` | método | `StartHandler` | private | |
| `Fika-Headless/Fika.Headless/Patches/GameMode/Headless_LocalGameCreator_Patch.cs:161` | `Headless_LocalGameCreator_Patch` | campo | `_tarkovApplication` | private readonly | |
| `Fika-Headless/Fika.Headless/Patches/GameMode/Headless_LocalGameCreator_Patch.cs:162` | `Headless_LocalGameCreator_Patch` | campo | `_pmcProfile` | private readonly | |
| `Fika-Headless/Fika.Headless/Patches/GameMode/Headless_LocalGameCreator_Patch.cs:163` | `Headless_LocalGameCreator_Patch` | campo | `_scavProfile` | private readonly | |
| `Fika-Headless/Fika.Headless/Patches/GameMode/Headless_LocalGameCreator_Patch.cs:164` | `Headless_LocalGameCreator_Patch` | campo | `_location` | private readonly | |
| `Fika-Headless/Fika.Headless/Patches/GameMode/Headless_LocalGameCreator_Patch.cs:165` | `Headless_LocalGameCreator_Patch` | campo | `HeadlessGame` | public | |
| `Fika-Headless/Fika.Headless/Patches/GameMode/Headless_LocalGameCreator_Patch.cs:167` | `Headless_LocalGameCreator_Patch` | método | `HandleStop` | public | |
| `Fika-Headless/Fika.Headless/Patches/GameMode/Headless_LocalGameCreator_Patch.cs:172` | `Headless_LocalGameCreator_Patch` | método | `ReleaseSingleton` | public | |
| `Fika-Headless/Fika.Headless/Patches/GameMode/TarkovApplication_method_53_Patch.cs:10` | `TarkovApplication_method_53_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/GameMode/TarkovApplication_method_53_Patch.cs:17` | `TarkovApplication_method_53_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/HeadlessPatch.cs:10` | `HeadlessPatch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/HeadlessPatch.cs:16` | `HeadlessPatch` | método | `PatchPrefix` | private static | |
| `Fika-Headless/Fika.Headless/Patches/HealthTreatmentScreen_IsAvailable_Patch.cs:9` | `HealthTreatmentScreen_IsAvailable_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/HealthTreatmentScreen_IsAvailable_Patch.cs:15` | `HealthTreatmentScreen_IsAvailable_Patch` | método | `PatchPrefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/LevelSettings_ApplySettings_Transpiler.cs:14` | `LevelSettings_ApplySettings_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/LevelSettings_ApplySettings_Transpiler.cs:21` | `LevelSettings_ApplySettings_Transpiler` | método | `Transpile` | public static | |
| `Fika-Headless/Fika.Headless/Patches/LevelSettings_ApplyTreeWindSettings_Transpiler.cs:14` | `LevelSettings_ApplyTreeWindSettings_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/LevelSettings_ApplyTreeWindSettings_Transpiler.cs:21` | `LevelSettings_ApplyTreeWindSettings_Transpiler` | método | `Transpile` | public static | |
| `Fika-Headless/Fika.Headless/Patches/Lighting/LampController_TurnLights_Transpiler.cs:12` | `LampController_TurnLights_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/Lighting/LampController_TurnLights_Transpiler.cs:18` | `LampController_TurnLights_Transpiler` | método | `Transpile` | public static | |
| `Fika-Headless/Fika.Headless/Patches/Lighting/LampSystem_HasUpdate_Transpiler.cs:12` | `LampSystem_HasUpdate_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/Lighting/LampSystem_HasUpdate_Transpiler.cs:19` | `LampSystem_HasUpdate_Transpiler` | método | `Transpile` | public static | |
| `Fika-Headless/Fika.Headless/Patches/LoadingPatches/AmbientLight_RuntimeOptimizePrepare_Patch.cs:8` | `AmbientLight_RuntimeOptimizePrepare_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/LoadingPatches/AmbientLight_RuntimeOptimizePrepare_Patch.cs:15` | `AmbientLight_RuntimeOptimizePrepare_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/LoadingPatches/PerfectCullingCrossSceneSampler_InitializeAutoCulling_Patch.cs:10` | `PerfectCullingCrossSceneSampler_InitializeAutoCulling_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/LoadingPatches/PerfectCullingCrossSceneSampler_InitializeAutoCulling_Patch.cs:17` | `PerfectCullingCrossSceneSampler_InitializeAutoCulling_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/LoadingPatches/SpatialAudioSystem_Initialize_Patch.cs:10` | `SpatialAudioSystem_Initialize_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/LoadingPatches/SpatialAudioSystem_Initialize_Patch.cs:17` | `SpatialAudioSystem_Initialize_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/LoadingPatches/StaticDeferredDecalRenderer_UpdateInstancesBuffers_Patch.cs:8` | `StaticDeferredDecalRenderer_UpdateInstancesBuffers_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/LoadingPatches/StaticDeferredDecalRenderer_UpdateInstancesBuffers_Patch.cs:15` | `StaticDeferredDecalRenderer_UpdateInstancesBuffers_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/LocaleFixPatch.cs:9` | `LocaleFixPatch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/LocaleFixPatch.cs:16` | `LocaleFixPatch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/LocaleManagerClass_String_0_Patch.cs:8` | `LocaleManagerClass_String_0_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/LocaleManagerClass_String_0_Patch.cs:14` | `LocaleManagerClass_String_0_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/Locales/LocaleClass_LoadMainMenuLocale_Patch.cs:9` | `LocaleClass_LoadMainMenuLocale_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/Locales/LocaleClass_LoadMainMenuLocale_Patch.cs:16` | `LocaleClass_LoadMainMenuLocale_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/Locales/LocaleManagerClass_UpdateLocales_Patch - Copy.cs:8` | `LocaleManagerClass_method_4_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/Locales/LocaleManagerClass_UpdateLocales_Patch - Copy.cs:14` | `LocaleManagerClass_method_4_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/Locales/LocaleManagerClass_UpdateLocales_Patch.cs:8` | `LocaleManagerClass_UpdateLocales_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/Locales/LocaleManagerClass_UpdateLocales_Patch.cs:14` | `LocaleManagerClass_UpdateLocales_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/Locales/TarkovApplication_method_6_Patch.cs:10` | `TarkovApplication_method_6_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/Locales/TarkovApplication_method_6_Patch.cs:16` | `TarkovApplication_method_6_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/MainMenuControllerClass_method_49_Patch.cs:12` | `MainMenuControllerClass_method_49_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/MainMenuControllerClass_method_49_Patch.cs:19` | `MainMenuControllerClass_method_49_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/MainMenuControllerClass_method_50_Patch.cs:11` | `MainMenuControllerClass_method_50_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/MainMenuControllerClass_method_50_Patch.cs:18` | `MainMenuControllerClass_method_50_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/MainMenuControllerClass_method_53_Patch.cs:11` | `MainMenuControllerClass_method_53_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/MainMenuControllerClass_method_53_Patch.cs:18` | `MainMenuControllerClass_method_53_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/MainMenuControllerClass_method_77_Patch.cs:11` | `MainMenuControllerClass_method_77_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/MainMenuControllerClass_method_77_Patch.cs:18` | `MainMenuControllerClass_method_77_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/MainMenuControllerClass_method_78_Patch.cs:12` | `MainMenuControllerClass_method_78_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/MainMenuControllerClass_method_78_Patch.cs:18` | `MainMenuControllerClass_method_78_Patch` | método | `Postfix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/MessageWindow_Show_Patch.cs:9` | `MessageWindow_Show_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/MessageWindow_Show_Patch.cs:20` | `MessageWindow_Show_Patch` | método | `PatchPostfix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/PhysicsPatches/EftBulletClass_method_14_Transpiler.cs:14` | `EftBulletClass_method_14_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/PhysicsPatches/EftBulletClass_method_14_Transpiler.cs:21` | `EftBulletClass_method_14_Transpiler` | método | `Transpile` | public static | |
| `Fika-Headless/Fika.Headless/Patches/PlayerLoopSystems/CustomPlayerLoopSystemsInjector_Injection_Patch.cs:15` | `CustomPlayerLoopSystemsInjector_Injection_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/PlayerLoopSystems/CustomPlayerLoopSystemsInjector_Injection_Patch.cs:21` | `CustomPlayerLoopSystemsInjector_Injection_Patch` | método | `Transpile` | public static | |
| `Fika-Headless/Fika.Headless/Patches/PlayerPatches/Player_method_44_Transpiler.cs:12` | `Player_method_44_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/PlayerPatches/Player_method_44_Transpiler.cs:19` | `Player_method_44_Transpiler` | método | `Transpile` | public static | |
| `Fika-Headless/Fika.Headless/Patches/PlayerPatches/Player_method_60_Transpiler.cs:12` | `Player_method_60_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/PlayerPatches/Player_method_60_Transpiler.cs:19` | `Player_method_60_Transpiler` | método | `Transpile` | public static | |
| `Fika-Headless/Fika.Headless/Patches/PlayerPatches/Player_method_76_Transpiler.cs:12` | `Player_method_76_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/PlayerPatches/Player_method_76_Transpiler.cs:19` | `Player_method_76_Transpiler` | método | `Transpile` | public static | |
| `Fika-Headless/Fika.Headless/Patches/ProceduralWeaponAnimation_StartFovCoroutine_Transpiler.cs:15` | `ProceduralWeaponAnimation_StartFovCoroutine_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/ProceduralWeaponAnimation_StartFovCoroutine_Transpiler.cs:21` | `ProceduralWeaponAnimation_StartFovCoroutine_Transpiler` | método | `Transpile` | public static | |
| `Fika-Headless/Fika.Headless/Patches/ReflexPatches/IsReflexAvailablePatch.cs:11` | `IsReflexAvailablePatch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/ReflexPatches/IsReflexAvailablePatch.cs:20` | `IsReflexAvailablePatch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/ReflexPatches/ReflexHelper_IsReflexAvailable_Patch.cs:10` | `ReflexHelper_IsReflexAvailable_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/ReflexPatches/ReflexHelper_IsReflexAvailable_Patch.cs:18` | `ReflexHelper_IsReflexAvailable_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/ReflexPatches/Reflex_Start_Patch.cs:9` | `Reflex_Start_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/ReflexPatches/Reflex_Start_Patch.cs:16` | `Reflex_Start_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/SessionResultExitStatus_Show_Patchcs.cs:11` | `SessionResultExitStatusPatch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/SessionResultExitStatus_Show_Patchcs.cs:19` | `SessionResultExitStatusPatch` | método | `PatchPostfix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/SettingsPatch.cs:10` | `SettingsPatch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/SettingsPatch.cs:17` | `SettingsPatch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/SettingsPatch.cs:26` | `FikaHeadlessSettingsManager` | campo | `_hasSet` | private static | |
| `Fika-Headless/Fika.Headless/Patches/SettingsPatch.cs:28` | `FikaHeadlessSettingsManager` | método | `Initalize` | internal static async | |
| `Fika-Headless/Fika.Headless/Patches/SettingsPatch.cs:36` | `FikaHeadlessSettingsManager` | método | `SetSettings` | internal static async | |
| `Fika-Headless/Fika.Headless/Patches/SkipRaidSettingsOnlinePvePatch.cs:9` | `SkipRaidSettingsOnlinePvePatch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/SkipRaidSettingsOnlinePvePatch.cs:15` | `SkipRaidSettingsOnlinePvePatch` | método | `PatchPrefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/TODPatches/TOD_Sky_Headless_Patch.cs:8` | `TOD_Sky_Headless_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/TODPatches/TOD_Sky_Headless_Patch.cs:16` | `TOD_Sky_Headless_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/TarkovAppPatches/HideoutClass_Init_Patch.cs:12` | `HideoutClass_Init_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/TarkovAppPatches/HideoutClass_Init_Patch.cs:19` | `HideoutClass_Init_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/TarkovAppPatches/MainMenuControllerClass_method_5_Transpiler.cs:15` | `MainMenuControllerClass_method_5_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/TarkovAppPatches/MainMenuControllerClass_method_5_Transpiler.cs:22` | `MainMenuControllerClass_method_5_Transpiler` | método | `Transpile` | public static | |
| `Fika-Headless/Fika.Headless/Patches/TextureValidateFormat/TextureValidateFormatPatch1.cs:11` | `ValidateFormatPatch1` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/TextureValidateFormat/TextureValidateFormatPatch1.cs:27` | `ValidateFormatPatch1` | método | `Postfix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/TextureValidateFormat/TextureValidateFormatPatch2.cs:11` | `ValidateFormatPatch2` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/TextureValidateFormat/TextureValidateFormatPatch2.cs:27` | `ValidateFormatPatch2` | método | `Postfix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/TextureValidateFormat/TextureValidateFormatPatch3.cs:12` | `ValidateFormatPatch3` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/TextureValidateFormat/TextureValidateFormatPatch3.cs:28` | `ValidateFormatPatch3` | método | `Postfix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/Triggers/TriggerBallistic_method_2_Transpiler.cs:12` | `TriggerBallistic_method_2_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/Triggers/TriggerBallistic_method_2_Transpiler.cs:18` | `TriggerBallistic_method_2_Transpiler` | método | `Transpile` | public static | |
| `Fika-Headless/Fika.Headless/Patches/VRAM/VRAMPatch1.cs:12` | `VRAMPatch1` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/VRAM/VRAMPatch1.cs:19` | `VRAMPatch1` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/VRAM/VRAMPatch2.cs:12` | `VRAMPatch2` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/VRAM/VRAMPatch2.cs:19` | `VRAMPatch2` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/VRAM/VRAMPatch3.cs:10` | `VRAMPatch3` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/VRAM/VRAMPatch3.cs:17` | `VRAMPatch3` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/VRAM/VRAMPatch4.cs:11` | `VRAMPatch4` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/VRAM/VRAMPatch4.cs:18` | `VRAMPatch4` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/WeaponManagerClassPatches/UnderbarrelManagerClass_method_6_Patch.cs:9` | `UnderbarrelManagerClass_method_6_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/WeaponManagerClassPatches/UnderbarrelManagerClass_method_6_Patch.cs:16` | `UnderbarrelManagerClass_method_6_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/WeaponManagerClassPatches/UnderbarrelManagerClass_method_7_Patch.cs:9` | `UnderbarrelManagerClass_method_7_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/WeaponManagerClassPatches/UnderbarrelManagerClass_method_7_Patch.cs:16` | `UnderbarrelManagerClass_method_7_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/WeaponManagerClassPatches/WeaponManagerClass_method_3_Patch.cs:8` | `WeaponManagerClass_method_3_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/WeaponManagerClassPatches/WeaponManagerClass_method_3_Patch.cs:15` | `WeaponManagerClass_method_3_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/WeaponManagerClassPatches/WeaponManagerClass_method_4_Patch.cs:8` | `WeaponManagerClass_method_4_Patch` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/WeaponManagerClassPatches/WeaponManagerClass_method_4_Patch.cs:15` | `WeaponManagerClass_method_4_Patch` | método | `Prefix` | public static | |
| `Fika-Headless/Fika.Headless/Patches/WindowBreaker_method_11_Transpiler.cs:15` | `WindowBreaker_method_11_Transpiler` | método | `GetTargetMethod` | protected override | |
| `Fika-Headless/Fika.Headless/Patches/WindowBreaker_method_11_Transpiler.cs:22` | `WindowBreaker_method_11_Transpiler` | método | `Transpile` | public static | |
