# Inventário — FIKA (Fika.Core 2.3.9 e Fika.Headless 1.4.15)

> Gerado por `mods/TRL-Cortex/scripts/inventario_mod.py` a partir de `D:/Projetos/GITHUB TARKOV/tarkov-spt-4.0/mods/FIKA/original`.
> Inventário mecânico (regex): serve para provar cobertura, não semântica. A coluna **Coberto em** é preenchida no fechamento de cada bloco.

## Resumo

- Arquivos `.cs`: **637** · Linhas: **65448**
- Tipos: **763**
- Ocorrências de patch (atributos + alvos): **543**
- Chamadas BigBrain: **0** · Entradas de configuração (`.Bind`): **12**
- Arquivos vazios (stubs): **0**

## 1. Arquivos

| Arquivo | Linhas | Tipos | Bloco | Coberto em |
|---|---|---|---|---|
| `Fika-Headless/Fika.Headless.AssetNuker/FileHandler.cs` | 132 | FileHandler | F13 | |
| `Fika-Headless/Fika.Headless.AssetNuker/Program.cs` | 187 | Program | F13 | |
| `Fika-Headless/Fika.Headless/Classes/FikaHeadlessTransitController.cs` | 353 | FikaHeadlessTransitController | F13 | |
| `Fika-Headless/Fika.Headless/Classes/GameMode/HeadlessGame.cs` | 673 | HeadlessGame, UpdateType | F13 | |
| `Fika-Headless/Fika.Headless/Classes/GameMode/HeadlessGameController.cs` | 160 | — | F13 | |
| `Fika-Headless/Fika.Headless/Classes/HeadlessClientMovementContext.cs` | 23 | HeadlessClientMovementContext | F13 | |
| `Fika-Headless/Fika.Headless/Classes/HeadlessMovementContext.cs` | 28 | HeadlessMovementContext | F13 | |
| `Fika-Headless/Fika.Headless/Classes/HeadlessRaidController.cs` | 12 | HeadlessRaidController | F13 | |
| `Fika-Headless/Fika.Headless/Classes/HeadlessWebSocket.cs` | 139 | HeadlessWebSocket | F13 | |
| `Fika-Headless/Fika.Headless/FikaHeadlessPlugin.cs` | 611 | FikaHeadlessPlugin | F13 | |
| `Fika-Headless/Fika.Headless/GlobalUsings.cs` | 3 | — | F13 | |
| `Fika-Headless/Fika.Headless/Patches/Airdrop/AirdropEventClass_FlareSuccessEventHandler_Patch.cs` | 36 | AirdropEventClass_FlareSuccessEventHandler_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/Audio/AmbientPlayerAutoPanner_Awake_Patch.cs` | 21 | AmbientPlayerAutoPanner_Awake_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/Audio/AmbientSoundPlayer_Awake_Patch.cs` | 20 | AmbientSoundPlayer_Awake_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/Audio/AudioSource_Play_Transpiler.cs` | 24 | AudioSource_Play_Transpiler | F13 | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BaseAmbientSoundPlayer_Awake_Patch.cs` | 20 | BaseAmbientSoundPlayer_Awake_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BaseAmbientSoundPlayer_Stop_Transpiler.cs` | 22 | BaseAmbientSoundPlayer_Stop_Transpiler | F13 | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BaseRandomAmbientSoundPlayer_Awake_Patch.cs` | 20 | EventLoopPlayer_Awake_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BaseSpatialAudioPortal_Awake_Transpiler - Copy.cs` | 21 | AudioSourceCulling_method_1_Transpiler | F13 | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BaseSpatialAudioPortal_Awake_Transpiler.cs` | 22 | BaseSpatialAudioPortal_Awake_Transpiler | F13 | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_AddToAudioSourceQueue_Transpiler.cs` | 21 | BetterAudio_AddToAudioSourceQueue_Transpiler | F13 | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_BorrowWeaponAudioQueue_Transpiler.cs` | 22 | BetterAudio_BorrowWeaponAudioQueue_Transpiler | F13 | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_GetSource1_Transpiler.cs` | 32 | — | F13 | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_GetSource2_Transpiler.cs` | 32 | — | F13 | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_LimitedPlayNonSpatial_Transpiler.cs` | 21 | BetterAudio_LimitedPlayNonSpatial_Transpiler | F13 | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_LimitedPlay_Transpiler.cs` | 25 | BetterAudio_LimitedPlay_Transpiler | F13 | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayAtPoint1_Transpiler.cs` | 25 | BetterAudio_PlayAtPoint1_Transpiler | F13 | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayAtPoint2_Transpiler.cs` | 24 | BetterAudio_PlayAtPoint2_Transpiler | F13 | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayAtPoint3_Transpiler.cs` | 25 | BetterAudio_PlayAtPoint3_Transpiler | F13 | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayAtPoint4_Transpiler.cs` | 25 | BetterAudio_PlayAtPoint4_Transpiler | F13 | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayAtPointDelayed1_Transpiler.cs` | 25 | BetterAudio_PlayAtPointDelayed1_Transpiler | F13 | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayAtPointDelayed2_Transpiler.cs` | 26 | BetterAudio_PlayAtPointDelayed2_Transpiler | F13 | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayAtPointDistant_Transpiler.cs` | 22 | BetterAudio_PlayAtPointDistant_Transpiler | F13 | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayDropItem1_Transpiler.cs` | 22 | BetterAudio_PlayDropItem1_Transpiler | F13 | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayDropItem2_Transpiler.cs` | 22 | BetterAudio_PlayDropItem2_Transpiler | F13 | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_PlayNonspatial_Transpiler.cs` | 21 | BetterAudio_PlayNonspatial_Transpiler | F13 | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_StartTinnitusEffect_Transpiler.cs` | 21 | BetterAudio_StartTinnitusEffect_Transpiler | F13 | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_TryPlayAtPoint_Transpiler.cs` | 22 | BetterAudio_TryPlayAtPoint_Transpiler | F13 | |
| `Fika-Headless/Fika.Headless/Patches/Audio/BetterAudio_Update_Transpiler.cs` | 22 | BetterAudio_Update_Transpiler | F13 | |
| `Fika-Headless/Fika.Headless/Patches/Audio/EventLoopPlayer_Awake_Patch.cs` | 20 | BaseRandomAmbientSoundPlayer_Awake_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/Audio/EventRandomPlayer_Awake_Patch.cs` | 20 | EventRandomPlayer_Awake_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/Audio/LoopAmbientSoundPlayer_Awake_Patch.cs` | 20 | LoopAmbientSoundPlayer_Awake_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/Audio/SeasonAmbientSoundPlayer_Awake_Patch.cs` | 20 | SeasonAmbientSoundPlayer_Awake_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/Audio/SeasonLoopAmbientSoundPlayer_Awake_Patch.cs` | 20 | SeasonLoopAmbientSoundPlayer_Awake_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/Audio/SoundPlayerRandomPointComponent_Awake_Patch.cs` | 20 | SoundPlayerRandomPointComponent_Awake_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/Audio/TarkovApplication_method_43_Patch.cs` | 35 | TarkovApplication_method_43_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/Audio/Tripwire/GClass2581_PlayCollisionSound_Transpiler.cs` | 22 | GClass2581_PlayCollisionSound_Transpiler | F13 | |
| `Fika-Headless/Fika.Headless/Patches/Audio/Tripwire/GClass2581_PlayFuzeSound_Transpiler.cs` | 22 | GClass2581_PlayFuzeSound_Transpiler | F13 | |
| `Fika-Headless/Fika.Headless/Patches/Audio/Tripwire/GClass2581_PlayPinSound_Transpiler.cs` | 22 | GClass2581_PlayPinSound_Transpiler | F13 | |
| `Fika-Headless/Fika.Headless/Patches/Audio/Tripwire/GClass2581_PlayPlantSound_Transpiler.cs` | 22 | GClass2581_PlayPlantSound_Transpiler | F13 | |
| `Fika-Headless/Fika.Headless/Patches/Audio/WindowBreaker_method_22_Transpiler.cs` | 23 | WindowBreaker_method_22_Transpiler | F13 | |
| `Fika-Headless/Fika.Headless/Patches/Audio/WindowBreaker_method_23_Transpiler.cs` | 23 | WindowBreaker_method_23_Transpiler | F13 | |
| `Fika-Headless/Fika.Headless/Patches/Audio/WorldInteractiveObject_PlaySoundAtPoint_Transpiler.cs` | 22 | WorldInteractiveObject_PlaySoundAtPoint_Transpiler | F13 | |
| `Fika-Headless/Fika.Headless/Patches/BTR/BTRControllerClass_method_18_Transpiler.cs` | 25 | BTRControllerClass_method_18_Transpiler | F13 | |
| `Fika-Headless/Fika.Headless/Patches/BTR/BTRControllerClass_method_19_Transpiler.cs` | 25 | BTRControllerClass_method_19_Transpiler | F13 | |
| `Fika-Headless/Fika.Headless/Patches/BTR/BtrSoundController_UpdateImpactPlayers_Patch.cs` | 24 | BtrSoundController_UpdateImpactPlayers_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/BaseGrenadeHansController_vmethod_0_Transpiler.cs` | 23 | BaseGrenadeHansController_vmethod_0_Transpiler | F13 | |
| `Fika-Headless/Fika.Headless/Patches/BotStandBy_Update_Transpiler.cs` | 26 | BotStandBy_Update_Transpiler | F13 | |
| `Fika-Headless/Fika.Headless/Patches/CarExtraction_Update_Patch.cs` | 21 | CarExtraction_Update_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/Class444_Run_Patch.cs` | 24 | Class444_Run_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/ConsoleScreen_OnProfileReceive_Patch.cs` | 45 | ConsoleScreen_OnProfileReceive_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/CoopPlayer_CreateMovementContext_Patch.cs` | 31 | CoopPlayer_CreateMovementContext_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/DLSS/DLSSPatch1.cs` | 23 | DLSSPatch1 | F13 | |
| `Fika-Headless/Fika.Headless/Patches/DLSS/DLSSPatch2.cs` | 22 | DLSSPatch2 | F13 | |
| `Fika-Headless/Fika.Headless/Patches/DLSS/DLSSPatch3.cs` | 22 | DLSSPatch3 | F13 | |
| `Fika-Headless/Fika.Headless/Patches/DLSS/DLSSPatch4.cs` | 27 | DLSSPatch4 | F13 | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/AmbientLight_Start_Patch.cs` | 19 | AmbientLight_Start_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/AnticheatMipMapChecker_Awake_Patch.cs` | 20 | AnticheatMipMapChecker_Awake_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/CameraNuker_Patch.cs` | 77 | CameraNuker | F13 | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/CloudController_Patches.cs` | 34 | CloudController_OnEnable_Patch, CloudController_UpdateAmbient_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/ControlledLampGroup_Start_Patch.cs` | 19 | ControlledLampGroup_Start_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/DistantShadow_Patches.cs` | 34 | DistantShadow_Awake_Patch, DistantShadow_Update_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/DistortRenderer_Start_Patch.cs` | 19 | DistortRenderer_Start_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/EffectsController_method_0_Patch.cs` | 21 | EffectsController_method_0_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/FlareLight_OnEnable_Patch.cs` | 20 | FlareLight_OnEnable_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/FlareSceneSettings_Awake_Patch.cs` | 20 | FlareSceneSettings_Awake_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/Flicker_Awake_Patch.cs` | 20 | Flicker_Awake_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/GClass3687_SetResolution_Patch.cs` | 19 | GClass3687_SetResolution_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/GPUInstancerDetailManager_Awake_Patch.cs` | 20 | GPUInstancerDetailManager_Awake_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/GPUInstancerHiZOcclusionGenerator_Awake_Patch.cs` | 20 | GPUInstancerHiZOcclusionGenerator_Awake_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/GPUInstancerManager_Update_Transpiler.cs` | 22 | GPUInstancerManager_Update_Transpiler | F13 | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/GrassInitialization_Awake_Patch.cs` | 21 | GrassInitialization_Awake_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/GrassInitialization_OnEnable_Patch.cs` | 22 | LaserBeam_Awake_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/ImpostorsRenderer_OnEnable_Patch.cs` | 23 | ImpostorsRenderer_OnEnable_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/LoadScenePatch.cs` | 131 | LoadScenePatch, SceneModificationHandler | F13 | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/LocalDustParticlesParent_Awake_Patch.cs` | 19 | LocalDustParticlesParent_Awake_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/ParticleIntensityFromAnimator_Awake_Patch.cs` | 20 | ParticleIntensityFromAnimator_Awake_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/PerfectCullingCrossSceneGroup_Update_Transpiler.cs` | 22 | PerfectCullingCrossSceneGroup_Update_Transpiler | F13 | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/RainController_Awake_Patch.cs` | 19 | RainController_Awake_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/RainFallDrops_Awake_Patch.cs` | 19 | RainFallDrops_Awake_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/ScopeMaskRenderer_Awake_Patch.cs` | 20 | ScopeMaskRenderer_Awake_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/SingleFlareController_OnEnable_Patch.cs` | 19 | SingleFlareController_OnEnable_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/StaticDeferredDecalRenderer_Awake_Patch.cs` | 19 | StaticDeferredDecalRenderer_Awake_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/StaticDeferredDecal_OnEnable_Patch.cs` | 21 | StaticDeferredDecal_OnEnable_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/TextureDecalsPainter_Awake_Patch.cs` | 26 | TextureDecalsPainter_Awake_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/TubeLight_Start_Patch.cs` | 19 | TubeLight_Start_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/VolumetricLightRenderer_Awake_Patch.cs` | 19 | VolumetricLightRenderer_Awake_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/DestroyGraphics/WaterRendererv3_OnEnable_Patch.cs` | 20 | WaterRendererv3_OnEnable_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/ErrorScreen_Show_Patch.cs` | 30 | ErrorScreen_Show_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/GClass3887_HasItems_Patch.cs` | 22 | GClass3887_HasItems_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/GameMode/Headless_LocalGameCreator_Patch.cs` | 178 | Headless_LocalGameCreator_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/GameMode/TarkovApplication_method_53_Patch.cs` | 22 | TarkovApplication_method_53_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/GameWorld_OnGameStarted_Patch.cs` | 35 | — | F13 | |
| `Fika-Headless/Fika.Headless/Patches/HeadlessPatch.cs` | 22 | HeadlessPatch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/HealthTreatmentScreen_IsAvailable_Patch.cs` | 20 | HealthTreatmentScreen_IsAvailable_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/LevelSettings_ApplySettings_Transpiler.cs` | 25 | LevelSettings_ApplySettings_Transpiler | F13 | |
| `Fika-Headless/Fika.Headless/Patches/LevelSettings_ApplyTreeWindSettings_Transpiler.cs` | 25 | LevelSettings_ApplyTreeWindSettings_Transpiler | F13 | |
| `Fika-Headless/Fika.Headless/Patches/Lighting/LampController_TurnLights_Transpiler.cs` | 22 | LampController_TurnLights_Transpiler | F13 | |
| `Fika-Headless/Fika.Headless/Patches/Lighting/LampSystem_HasUpdate_Transpiler.cs` | 24 | LampSystem_HasUpdate_Transpiler | F13 | |
| `Fika-Headless/Fika.Headless/Patches/LoadingPatches/AmbientLight_RuntimeOptimizePrepare_Patch.cs` | 19 | AmbientLight_RuntimeOptimizePrepare_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/LoadingPatches/PerfectCullingCrossSceneSampler_InitializeAutoCulling_Patch.cs` | 22 | PerfectCullingCrossSceneSampler_InitializeAutoCulling_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/LoadingPatches/SpatialAudioSystem_Initialize_Patch.cs` | 22 | SpatialAudioSystem_Initialize_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/LoadingPatches/StaticDeferredDecalRenderer_UpdateInstancesBuffers_Patch.cs` | 19 | StaticDeferredDecalRenderer_UpdateInstancesBuffers_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/LocaleFixPatch.cs` | 23 | LocaleFixPatch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/LocaleManagerClass_String_0_Patch.cs` | 20 | LocaleManagerClass_String_0_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/Locales/LocaleClass_LoadMainMenuLocale_Patch.cs` | 22 | LocaleClass_LoadMainMenuLocale_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/Locales/LocaleManagerClass_UpdateLocales_Patch - Copy.cs` | 19 | LocaleManagerClass_method_4_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/Locales/LocaleManagerClass_UpdateLocales_Patch.cs` | 18 | LocaleManagerClass_UpdateLocales_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/Locales/TarkovApplication_method_6_Patch.cs` | 21 | TarkovApplication_method_6_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/MainMenuControllerClass_method_49_Patch.cs` | 24 | MainMenuControllerClass_method_49_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/MainMenuControllerClass_method_50_Patch.cs` | 23 | MainMenuControllerClass_method_50_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/MainMenuControllerClass_method_53_Patch.cs` | 23 | MainMenuControllerClass_method_53_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/MainMenuControllerClass_method_77_Patch.cs` | 22 | MainMenuControllerClass_method_77_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/MainMenuControllerClass_method_78_Patch.cs` | 25 | MainMenuControllerClass_method_78_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/MessageWindow_Show_Patch.cs` | 26 | MessageWindow_Show_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/PhysicsPatches/EftBulletClass_method_14_Transpiler.cs` | 31 | EftBulletClass_method_14_Transpiler | F13 | |
| `Fika-Headless/Fika.Headless/Patches/PlayerLoopSystems/CustomPlayerLoopSystemsInjector_Injection_Patch.cs` | 25 | CustomPlayerLoopSystemsInjector_Injection_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/PlayerPatches/Player_VisualPass_Patch.cs` | 49 | — | F13 | |
| `Fika-Headless/Fika.Headless/Patches/PlayerPatches/Player_method_44_Transpiler.cs` | 23 | Player_method_44_Transpiler | F13 | |
| `Fika-Headless/Fika.Headless/Patches/PlayerPatches/Player_method_60_Transpiler.cs` | 23 | Player_method_60_Transpiler | F13 | |
| `Fika-Headless/Fika.Headless/Patches/PlayerPatches/Player_method_76_Transpiler.cs` | 23 | Player_method_76_Transpiler | F13 | |
| `Fika-Headless/Fika.Headless/Patches/ProceduralWeaponAnimation_StartFovCoroutine_Transpiler.cs` | 31 | ProceduralWeaponAnimation_StartFovCoroutine_Transpiler | F13 | |
| `Fika-Headless/Fika.Headless/Patches/ReflexPatches/IsReflexAvailablePatch.cs` | 25 | IsReflexAvailablePatch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/ReflexPatches/ReflexHelper_IsReflexAvailable_Patch.cs` | 24 | ReflexHelper_IsReflexAvailable_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/ReflexPatches/Reflex_Start_Patch.cs` | 21 | Reflex_Start_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/SessionResultExitStatus_Show_Patchcs.cs` | 23 | SessionResultExitStatusPatch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/SettingsPatch.cs` | 117 | SettingsPatch, FikaHeadlessSettingsManager | F13 | |
| `Fika-Headless/Fika.Headless/Patches/SkipRaidSettingsOnlinePvePatch.cs` | 19 | SkipRaidSettingsOnlinePvePatch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/TODPatches/TOD_Sky_Headless_Patch.cs` | 21 | TOD_Sky_Headless_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/TarkovAppPatches/HideoutClass_Init_Patch.cs` | 24 | HideoutClass_Init_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/TarkovAppPatches/MainMenuControllerClass_method_5_Transpiler.cs` | 33 | MainMenuControllerClass_method_5_Transpiler | F13 | |
| `Fika-Headless/Fika.Headless/Patches/TextureValidateFormat/TextureValidateFormatPatch1.cs` | 31 | ValidateFormatPatch1 | F13 | |
| `Fika-Headless/Fika.Headless/Patches/TextureValidateFormat/TextureValidateFormatPatch2.cs` | 31 | ValidateFormatPatch2 | F13 | |
| `Fika-Headless/Fika.Headless/Patches/TextureValidateFormat/TextureValidateFormatPatch3.cs` | 32 | ValidateFormatPatch3 | F13 | |
| `Fika-Headless/Fika.Headless/Patches/Triggers/TriggerBallistic_method_2_Transpiler.cs` | 22 | TriggerBallistic_method_2_Transpiler | F13 | |
| `Fika-Headless/Fika.Headless/Patches/VRAM/VRAMPatch1.cs` | 25 | VRAMPatch1 | F13 | |
| `Fika-Headless/Fika.Headless/Patches/VRAM/VRAMPatch2.cs` | 32 | VRAMPatch2 | F13 | |
| `Fika-Headless/Fika.Headless/Patches/VRAM/VRAMPatch3.cs` | 21 | VRAMPatch3 | F13 | |
| `Fika-Headless/Fika.Headless/Patches/VRAM/VRAMPatch4.cs` | 22 | VRAMPatch4 | F13 | |
| `Fika-Headless/Fika.Headless/Patches/WeaponManagerClassPatches/UnderbarrelManagerClass_method_6_Patch.cs` | 21 | UnderbarrelManagerClass_method_6_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/WeaponManagerClassPatches/UnderbarrelManagerClass_method_7_Patch.cs` | 21 | UnderbarrelManagerClass_method_7_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/WeaponManagerClassPatches/WeaponManagerClass_method_3_Patch.cs` | 20 | WeaponManagerClass_method_3_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/WeaponManagerClassPatches/WeaponManagerClass_method_4_Patch.cs` | 20 | WeaponManagerClass_method_4_Patch | F13 | |
| `Fika-Headless/Fika.Headless/Patches/WindowBreaker_method_11_Transpiler.cs` | 39 | WindowBreaker_method_11_Transpiler | F13 | |
| `Fika-Headless/Properties/AssemblyInfo.cs` | 9 | — | F13 | |
| `Fika-Plugin/Fika.Core/Bundles/InternalBundleLoader.cs` | 132 | InternalBundleLoader, EFikaSprite, EFikaAsset | F01 | |
| `Fika-Plugin/Fika.Core/ConfigurationManagerAttributes.cs` | 149 | ConfigurationManagerAttributes | F01 | |
| `Fika-Plugin/Fika.Core/ConsoleCommands/FikaCommands.cs` | 584 | FikaCommands | F12b | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs` | 916 | FikaConfig | F01 | |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs` | 395 | FikaPlugin, EPingSound, EQuestSharingTypes, ELoadPriority | F01 | |
| `Fika-Plugin/Fika.Core/GlobalUsings.cs` | 5 | — | F01 | |
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs` | 539 | BaseInventoryController, CustomAmmoLoader, CustomAmmoUnloader | F03 | |
| `Fika-Plugin/Fika.Core/Main/BotClasses/BotFirearmController.cs` | 27 | BotFirearmController | F03 | |
| `Fika-Plugin/Fika.Core/Main/BotClasses/BotHealthController.cs` | 59 | BotHealthController | F03 | |
| `Fika-Plugin/Fika.Core/Main/BotClasses/BotInventoryController.cs` | 123 | BotInventoryController | F03 | |
| `Fika-Plugin/Fika.Core/Main/BotClasses/BotInventoryOperationHandlerBase.cs` | 50 | BotInventoryOperationHandler | F03 | |
| `Fika-Plugin/Fika.Core/Main/BotClasses/BotPlayerBridge.cs` | 81 | BotPlayerBridge | F03 | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientHealthController.cs` | 208 | ClientHealthController | F06 | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientInventoryController.cs` | 211 | ClientInventoryController, ServerOperationStatus | F06 | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientInventoryOperationHandler.cs` | 115 | ClientInventoryOperationHandler | F06 | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientMovementContext.cs` | 43 | ClientMovementContext | F06 | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientQuestController.cs` | 292 | ClientQuestController | F06 | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientRunddansController.cs` | 64 | ClientRunddansController | F06 | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientSharedQuestController.cs` | 400 | — | F06 | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientStatisticsManager.cs` | 14 | ClientStatisticsManager | F06 | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientTransitController.cs` | 170 | ClientTransitController | F06 | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientViewFilter.cs` | 16 | ClientViewFilter | F06 | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientGameWorld.cs` | 193 | FikaClientGameWorld | F06 | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientGrenade.cs` | 60 | FikaClientGrenade | F06 | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientGrenadeFactory.cs` | 21 | FikaClientGrenadeFactory | F06 | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientPhysical.cs` | 26 | FikaClientPhysical | F06 | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientSmokeGrenade.cs` | 35 | FikaClientSmokeGrenade | F06 | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientStunGrenade.cs` | 35 | FikaClientStunGrenade | F06 | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientWorld.cs` | 103 | FikaClientWorld | F06 | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs` | 772 | FikaClientFirearmController, CylinderReloadOperation, AmmoPackReloadInternalOneChamberOperation, AmmoPackReloadInternalBoltOpenOperation, DefaultFireOperation, ReloadMagHandler, ReloadCylinderMagazineHandler, ReloadBarrelsHandler, ReloadWithAmmoHandler | F06 | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientGrenadeController.cs` | 246 | FikaClientGrenadeController | F06 | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientKnifeController.cs` | 125 | FikaClientKnifeController | F06 | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientPortableRangeFinderController.cs` | 52 | FikaClientPortableRangeFinderController | F06 | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientQuickGrenadeController.cs` | 52 | FikaClientQuickGrenadeController | F06 | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientQuickKnifeController.cs` | 50 | FikaClientQuickKnifeController | F06 | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientUsableItemController.cs` | 51 | FikaClientUsableItemController | F06 | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/NoInertiaMovementContext.cs` | 54 | NoInertiaMovementContext | F06 | |
| `Fika-Plugin/Fika.Core/Main/Components/BTRViewSynchronizer.cs` | 36 | BTRViewSynchronizer | F10 | |
| `Fika-Plugin/Fika.Core/Main/Components/Bleedout.cs` | 172 | Bleedout | F04 | |
| `Fika-Plugin/Fika.Core/Main/Components/BotStateManager.cs` | 141 | BotStateManager | F03 | |
| `Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs` | 611 | CoopHandler, EQuitState, SpawnObject | F03 | |
| `Fika-Plugin/Fika.Core/Main/Components/CorpsePositionSyncer.cs` | 65 | CorpsePositionSyncer | F10 | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaExfilManager.cs` | 228 | FikaExfilManager, ExtractionPlayerHandler | F10 | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHalloweenEventManager.cs` | 93 | FikaHalloweenEventManager | F10 | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs` | 728 | FikaHealthBar, HealthBarEffect | F12a | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaPing.cs` | 20 | FikaPing | F12b | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaTimeManager.cs` | 31 | FikaTimeManager | F10 | |
| `Fika-Plugin/Fika.Core/Main/Components/ItemPositionSyncer.cs` | 126 | ItemPositionSyncer | F10 | |
| `Fika-Plugin/Fika.Core/Main/Components/LocalFikaTriggersModule.cs` | 47 | LocalFikaTriggersModule | F10 | |
| `Fika-Plugin/Fika.Core/Main/Components/PlayerPlateUI.cs` | 45 | PlayerPlateUI | F12a | |
| `Fika-Plugin/Fika.Core/Main/Components/ReviveInteractable.cs` | 253 | ReviveInteractable | F04 | |
| `Fika-Plugin/Fika.Core/Main/Components/ViewFilter.cs` | 23 | ViewFilter | F10 | |
| `Fika-Plugin/Fika.Core/Main/Custom/BotDifficulties.cs` | 54 | BotDifficulties, RoleData | F03 | |
| `Fika-Plugin/Fika.Core/Main/Custom/ThrottledMono.cs` | 50 | ThrottledMono | F01 | |
| `Fika-Plugin/Fika.Core/Main/Factories/HandsControllerFactory.cs` | 105 | HandsControllerFactory | F04 | |
| `Fika-Plugin/Fika.Core/Main/Factories/PingFactory.cs` | 289 | PingFactory, EPingType, AbstractPing, InteractablePing, PlayerPing, LootContainerPing, DoorPing, PointPing, DeadBodyPing, LootItemPing | F12b | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.PlayerList.cs` | 98 | FreeCamera | F12b | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs` | 818 | FreeCamera, ECameraState | F12b | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCameraController.cs` | 629 | FreeCameraController | F12b | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/DeathFade_Patch.cs` | 25 | DeathFade_Patch | F12b | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/FadeBlackScreen_Patch.cs` | 66 | FadeBlackScreen_Patch, StartBlackScreenShow_Patch, SetBlackImageAlpha_Patch | F12b | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/PlayEndGameSound_Patch.cs` | 27 | PlayEndGameSound_Patch | F12b | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/PlayUISound_Patch.cs` | 30 | PlayUISound_Patch | F12b | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs` | 699 | BaseGameController | F02 | |
| `Fika-Plugin/Fika.Core/Main/GameMode/ClientGameController.cs` | 538 | ClientGameController | F02 | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs` | 1203 | CoopGame, SetupGamePlayerOwnerHandler, ExitManager, CancelExitManager | F02 | |
| `Fika-Plugin/Fika.Core/Main/GameMode/HostGameController.cs` | 1113 | HostGameController | F02 | |
| `Fika-Plugin/Fika.Core/Main/GameMode/IFikaGame.cs` | 24 | IFikaGame | F02 | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostGameWorld.cs` | 227 | FikaHostGameWorld | F02 | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostGrenade.cs` | 14 | FikaHostGrenade | F02 | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostSmokeGrenade.cs` | 12 | FikaHostSmokeGrenade | F02 | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostStunGrenade.cs` | 12 | FikaHostStunGrenade | F02 | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostTransitController.cs` | 382 | FikaHostTransitController | F02 | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostWorld.cs` | 152 | FikaHostWorld | F02 | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/HostGrenadeFactory.cs` | 21 | HostGrenadeFactory | F02 | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/HostInventoryController.cs` | 205 | HostInventoryController | F03 | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/HostInventoryOperationHandler.cs` | 47 | HostInventoryOperationHandler | F03 | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/HostRunddansController.cs` | 244 | HostRunddansController | F02 | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/FikaObservedGrenade.cs` | 5 | FikaObservedGrenade | F05b | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedEmptyHandsController.cs` | 40 | ObservedEmptyHandsController | F05b | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs` | 876 | ObservedFirearmController, ObservedIdleOperation, ObservedThrowPatronOperation1, ObservedThrowPatronOperation2, ObservedThrowPatronOperation3, ObservedThrowPatronOperation4 | F05b | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedGrenadeController.cs` | 132 | ObservedGrenadeController, ObservedTripwireState | F05b | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedKnifeController.cs` | 53 | ObservedKnifeController | F05b | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedMedsController.cs` | 223 | ObservedMedsController, ObservedMedsOperation | F05b | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedQuickGrenadeController.cs` | 63 | ObservedQuickGrenadeController | F05b | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedQuickKnifeController.cs` | 73 | ObservedQuickKnifeController, ObservedQuickKnifeOperation | F05b | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedQuickUseItemController.cs` | 53 | ObservedQuickUseItemController, ObservedQuickUseItemControllerOperation | F05b | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedBreachDoorState.cs` | 39 | ObservedBreachDoorState | F05a | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedDoorInteractionState.cs` | 24 | ObservedDoorInteractionState | F05a | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedIdleStateClass.cs` | 11 | ObservedIdleStateClass | F05a | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedIdleZombieStateClass.cs` | 11 | ObservedIdleZombieStateClass | F05a | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedJumpState.cs` | 44 | ObservedJumpState | F05a | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedMountedState.cs` | 407 | ObservedMountedState | F05a | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedMoveZombieStateClass.cs` | 21 | ObservedMoveZombieStateClass | F05a | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedProneMoveStateClass.cs` | 21 | ObservedProneMoveStateClass | F05a | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedRunState.cs` | 63 | ObservedRunState | F05a | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedSprintState.cs` | 51 | ObservedSprintState | F05a | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedStationaryState.cs` | 59 | ObservedStationaryState | F05a | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedTransit2ProneStateClass.cs` | 16 | ObservedTransit2ProneStateClass | F05a | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedCorpseCulling.cs` | 81 | ObservedCorpseCulling | F05b | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedHealthController.cs` | 146 | ObservedHealthController, EffectHandler | F05b | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedInventoryController.cs` | 322 | ObservedInventoryController | F05b | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedMovementContext.cs` | 357 | ObservedMovementContext, StationaryHandler | F05b | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedQuestController.cs` | 257 | ObservedQuestController, QuestInformation, ZoneDropInformation | F05b | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedState.cs` | 32 | ObservedState | F05b | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedStatisticsManager.cs` | 76 | ObservedStatisticsManager | F05b | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedViewFilter.cs` | 18 | ObservedViewFilter | F05b | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/PlayerBridge/ObservedClientBridge.cs` | 85 | ObservedClientBridge | F05a | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/PlayerBridge/ObservedHostBridge.cs` | 97 | ObservedHostBridge | F05a | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/BotPacketSender.cs` | 81 | BotPacketSender | F03 | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/ClientPacketSender.cs` | 213 | ClientPacketSender | F04 | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/IPacketSender.cs` | 14 | IPacketSender | F04 | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/ObservedPacketSender.cs` | 28 | ObservedPacketSender | F04 | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/ServerPacketSender.cs` | 221 | ServerPacketSender | F04 | |
| `Fika-Plugin/Fika.Core/Main/Patches/AI/AIPlaceLogicPartisan_Dispose_Patch.cs` | 28 | AIPlaceLogicPartisan_Dispose_Patch | F03 | |
| `Fika-Plugin/Fika.Core/Main/Patches/AI/BotReload_method_1_Patch.cs` | 24 | BotReload_method_1_Patch | F03 | |
| `Fika-Plugin/Fika.Core/Main/Patches/AbstractGamePatches/AbstractGame_InRaid_Patch.cs` | 24 | AbstractGame_InRaid_Patch | F02 | |
| `Fika-Plugin/Fika.Core/Main/Patches/Airdrops/OfflineAirdropServerLogicClass_UpdateOfflineClientLogic_Patch.cs` | 26 | OfflineAirdropServerLogicClass_UpdateOfflineClientLogic_Patch | F10 | |
| `Fika-Plugin/Fika.Core/Main/Patches/Airdrops/OfflineAirplaneServerLogicClass_UpdateOfflineClientLogic_Patch.cs` | 26 | OfflineAirplaneServerLogicClass_UpdateOfflineClientLogic_Patch | F10 | |
| `Fika-Plugin/Fika.Core/Main/Patches/Airdrops/SyncObjectProcessorClass_GetSyncObjectStrategyByType_Patch.cs` | 35 | SyncObjectProcessorClass_GetSyncObjectStrategyByType_Patch | F10 | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/FikaPlayer_OnItemAddedOrRemoved_Transpiler.cs` | 30 | FikaPlayer_OnItemAddedOrRemoved_Transpiler | F04 | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_CheckArmorHitByDirection_Transpiler.cs` | 26 | Player_CheckArmorHitByDirection_Transpiler | F04 | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_IsShotDeflectedByHeavyArmor_Transpiler.cs` | 28 | Player_IsShotDeflectedByHeavyArmor_Transpiler | F04 | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_ProceedDamageThroughArmor_Patch.cs` | 78 | Player_ProceedDamageThroughArmor_Patch | F04 | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_RecalculateEquipmentParams_Transpiler.cs` | 34 | Player_RecalculateEquipmentParams_Transpiler | F04 | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_TryGetArmorResistData_Transpiler.cs` | 28 | Player_TryGetArmorResistData_Transpiler | F04 | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_method_95_Transpiler.cs` | 30 | Player_method_95_Transpiler | F04 | |
| `Fika-Plugin/Fika.Core/Main/Patches/Artillery/ArtilleryServerProjectileClass_Constructor_Patch.cs` | 28 | ArtilleryServerProjectileClass_Constructor_Patch | F10 | |
| `Fika-Plugin/Fika.Core/Main/Patches/Artillery/ServerShellingControllerClass_method_0_Patch.cs` | 76 | ServerShellingControllerClass_method_0_Patch | F10 | |
| `Fika-Plugin/Fika.Core/Main/Patches/Artillery/ServerShellingControllerClass_method_28_Patch.cs` | 18 | ServerShellingControllerClass_method_28_Patch | F10 | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRControllerClass_Init_Patch.cs` | 66 | BTRControllerClass_Init_Patch | F10 | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRSide_Patches.cs` | 111 | BTRSide_Patches, BTRSide_AddPassenger_Patch, BTRSide_RemovePassenger_Patch, BTRSide_method_9_Patch | F10 | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRTurretView_AttachBot_Postfix.cs` | 37 | BTRTurretView_AttachBot_Postfix | F10 | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRVehicle_method_38_Patch.cs` | 48 | BTRVehicle_method_38_Patch | F10 | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRView_GoIn_Patch.cs` | 101 | BTRView_GoIn_Patch | F10 | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRView_GoOut_Patch.cs` | 84 | BTRView_GoOut_Patch | F10 | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRView_Start_Patch.cs` | 29 | BTRView_Start_Patch | F10 | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/Player_UpdateBtrTraderServiceData_Patch.cs` | 27 | Player_UpdateBtrTraderServiceData_Patch | F10 | |
| `Fika-Plugin/Fika.Core/Main/Patches/BotCacher_Patch.cs` | 71 | BotCacher_Patch | F10 | |
| `Fika-Plugin/Fika.Core/Main/Patches/Bugfixes/PartyInfoPanel_method_3_Patch.cs` | 31 | PartyInfoPanel_method_3_Patch | F04 | |
| `Fika-Plugin/Fika.Core/Main/Patches/Camera/OpticRetrice_UpdateTransform_Patch.cs` | 19 | OpticRetrice_UpdateTransform_Patch | F12b | |
| `Fika-Plugin/Fika.Core/Main/Patches/Camera/PlayerCameraController_LateUpdate_Transpiler.cs` | 30 | PlayerCameraController_LateUpdate_Transpiler | F12b | |
| `Fika-Plugin/Fika.Core/Main/Patches/Camera/WeaponManagerClass_ValidateScopeSmoothZoomUpdate_Patch.cs` | 22 | WeaponManagerClass_ValidateScopeSmoothZoomUpdate_Patch | F12b | |
| `Fika-Plugin/Fika.Core/Main/Patches/Camera/WeaponManagerClass_method_12_Patch.cs` | 29 | WeaponManagerClass_method_12_Patch | F12b | |
| `Fika-Plugin/Fika.Core/Main/Patches/Cleanup/AnticheatMipMapChecker_Start_Patch.cs` | 21 | AnticheatMipMapChecker_Start_Patch | F02 | |
| `Fika-Plugin/Fika.Core/Main/Patches/DebugPatches/GClass1615_method_0_Patch.cs` | 26 | GClass1640_method_0_Patch | F12b | |
| `Fika-Plugin/Fika.Core/Main/Patches/DebugPatches/LabsKeycardDebugPatch.cs` | 27 | LabsKeycardDebugPatch | F12b | |
| `Fika-Plugin/Fika.Core/Main/Patches/DebugPatches/TestHalloweenPatch.cs` | 40 | TestHalloweenPatch | F12b | |
| `Fika-Plugin/Fika.Core/Main/Patches/DebugPatches/UnityEngine_DebugLog_Patch.cs` | 49 | TasksExtensions_HandleFinishedTask_Patches, TasksExtensions_HandleFinishedTask_Patch1, TasksExtensions_HandleFinishedTask_Patch2 | F12b | |
| `Fika-Plugin/Fika.Core/Main/Patches/GClass2287_method_0_Patch.cs` | 24 | GClass2287_method_0_Patch | F10 | |
| `Fika-Plugin/Fika.Core/Main/Patches/GClass3585_ExceptAI_Patch.cs` | 29 | GClass3585_ExceptAI_Patch | F10 | |
| `Fika-Plugin/Fika.Core/Main/Patches/GameWorldPatches/GameWorld_Create_Patch.cs` | 56 | GameWorld_Create_Patch | F02 | |
| `Fika-Plugin/Fika.Core/Main/Patches/GameWorldPatches/GameWorld_ThrowItem_Patch.cs` | 37 | GameWorld_ThrowItem_Patch | F02 | |
| `Fika-Plugin/Fika.Core/Main/Patches/GameWorldPatches/GameWorld_method_2_Patch.cs` | 32 | GameWorld_method_2_Patch | F02 | |
| `Fika-Plugin/Fika.Core/Main/Patches/GrenadeClass_Init_Patch.cs` | 28 | GrenadeClass_Init_Patch | F10 | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/BufferInnerZone_ChangePlayerAccessStatus_Patch.cs` | 35 | BufferInnerZone_ChangePlayerAccessStatus_Patch | F10 | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/BufferInnerZone_ChangeZoneInteractionAvailability_Patch.cs` | 34 | BufferInnerZone_ChangeZoneInteractionAvailability_Patch | F10 | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/BufferZoneControllerClass_SetPlayerInZoneStatus_Patch.cs` | 35 | BufferZoneControllerClass_SetPlayerInZoneStatus_Patch | F10 | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/BufferZoneControllerClass_method_1_Patch.cs` | 42 | BufferZoneControllerClass_method_1_Patch | F10 | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/LighthouseTraderZone_Patches.cs` | 141 | LighthouseTraderZone_Patches, LighthouseTraderZone_AddPlayer_Patch, LighthouseTraderZone_RemovePlayer_Patch, LighthouseTraderZone_Awake_Patch | F10 | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/Zyriachy_Patches.cs` | 35 | Zyriachy_Patches, ZyriachyBossLogicClass_Activate_Patch | F10 | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/BaseLocalGame_method_14_Patch.cs` | 30 | BaseLocalGame_method_14_Patch | F02 | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/NonWaveSpawnScenario_Patch.cs` | 19 | NonWaveSpawnScenario_Patch | F02 | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/TarkovApplication_LocalGameCreator_Patch.cs` | 312 | TarkovApplication_LocalGameCreator_Patch, ScreenUpdater | F02 | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/TarkovApplication_LocalGamePreparer_Patch.cs` | 79 | TarkovApplication_LocalGamePreparer_Patch | F02 | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/WaveSpawnScenario_Patch.cs` | 19 | WaveSpawnScenario_Patch | F02 | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocaleClass_ReloadBackendLocale_Patch.cs` | 26 | LocaleClass_ReloadBackendLocale_Patch | F10 | |
| `Fika-Plugin/Fika.Core/Main/Patches/Mines/MineDirectional_OnTriggerEnter_Patch.cs` | 23 | MineDirectional_OnTriggerEnter_Patch | F10 | |
| `Fika-Plugin/Fika.Core/Main/Patches/Mines/Minefield_method_2_Patch.cs` | 100 | Minefield_method_2_Patch | F10 | |
| `Fika-Plugin/Fika.Core/Main/Patches/MovementContextPatches/MovementContext_PreviousRotation_Transpiler.cs` | 29 | MovementContext_PreviousRotation_Transpiler | F04 | |
| `Fika-Plugin/Fika.Core/Main/Patches/MovementContextPatches/MovementContext_RestorePreviousYaw_Transpiler.cs` | 34 | MovementContext_RestorePreviousYaw_Transpiler | F04 | |
| `Fika-Plugin/Fika.Core/Main/Patches/MovementContextPatches/MovementContext_Rotation_Transpiler.cs` | 29 | MovementContext_Rotation_Transpiler | F04 | |
| `Fika-Plugin/Fika.Core/Main/Patches/MovementContextPatches/MovementContext_method_11_Transpiler.cs` | 29 | MovementContext_method_11_Transpiler | F04 | |
| `Fika-Plugin/Fika.Core/Main/Patches/MovementContextPatches/MovementContext_method_9_Transpiler.cs` | 31 | MovementContext_method_9_Transpiler | F04 | |
| `Fika-Plugin/Fika.Core/Main/Patches/Muzzle/MuzzleManager_Play_Patch.cs` | 43 | MuzzleManager_Play_Patch | F04 | |
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/FixSavageInventoryScreenPatch_Override.cs` | 60 | GetProfileAtEndOfRaidPatch_Override, FixSavageInventoryScreenPatch_Override | F04 | |
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/OfflineRaidSettingsMenuPatch_Override.cs` | 168 | OfflineRaidSettingsMenuPatch_Override | F04 | |
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/PmcFoundInRaidEquipment_ConfigurePMCFindInRaidStatus_Patch.cs` | 21 | PmcFoundInRaidEquipment_ConfigurePMCFindInRaidStatus_Patch | F04 | |
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/ScavProfileLoad_Override.cs` | 22 | ScavProfileLoad_Override | F04 | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/BodyPartCollider_SetUpPlayer_Patch.cs` | 44 | BodyPartCollider_SetUpPlayer_Patch | F04 | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_HasMarkOfUnknown_Patch.cs` | 39 | Player_HasMarkOfUnknown_Patch | F04 | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_Hide_Patch.cs` | 21 | Player_Hide_Patch | F04 | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_ManageAggressor_Patch.cs` | 31 | Player_ManageAggressor_Patch | F04 | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_OnDead_Patch.cs` | 30 | Player_OnDead_Patch | F04 | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_SetDogtagInfo_Patch.cs` | 31 | Player_SetDogtagInfo_Patch | F04 | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_SpawnInHands_Patch.cs` | 53 | Player_SpawnInHands_Patch | F04 | |
| `Fika-Plugin/Fika.Core/Main/Patches/Revival/ClientHealthController_Kill_Patch.cs` | 29 | ClientHealthController_Kill_Patch | F04 | |
| `Fika-Plugin/Fika.Core/Main/Patches/Revival/GetActionsClass_GetAvailableActions_Patch.cs` | 31 | GetActionsClass_GetAvailableActions_Patch | F04 | |
| `Fika-Plugin/Fika.Core/Main/Patches/Rockets/RocketLauncherConeBlastClass_Initialize_Patch.cs` | 23 | RocketLauncherConeBlastClass_Initialize_Patch | F10 | |
| `Fika-Plugin/Fika.Core/Main/Patches/Rockets/RocketProjectile_Launch_Patch.cs` | 34 | RocketProjectile_Launch_Patch | F10 | |
| `Fika-Plugin/Fika.Core/Main/Patches/Rockets/RocketProjectile_method_6_Patch.cs` | 24 | RocketProjectile_method_6_Patch | F10 | |
| `Fika-Plugin/Fika.Core/Main/Patches/Subsystems/CustomPlayerLoopSystemsInjector_InjectDataProviderSyncUpdate_Transpiler.cs` | 25 | CustomPlayerLoopSystemsInjector_InjectDataProviderSyncUpdate_Transpiler | F10 | |
| `Fika-Plugin/Fika.Core/Main/Patches/Subsystems/CustomPlayerLoopSystemsInjector_InjectPostUNetUpdateSystem_Transpiler.cs` | 25 | CustomPlayerLoopSystemsInjector_InjectPostUNetUpdateSystem_Transpiler | F10 | |
| `Fika-Plugin/Fika.Core/Main/Patches/Subsystems/CustomPlayerLoopSystemsInjector_MoveUNetUpdateSystemOnPreUpdate_Transpiler.cs` | 25 | CustomPlayerLoopSystemsInjector_MoveUNetUpdateSystemOnPreUpdate_Transpiler | F10 | |
| `Fika-Plugin/Fika.Core/Main/Patches/Testing/TestPatchRundans.cs` | 37 | TestPatchRundans | F12b | |
| `Fika-Plugin/Fika.Core/Main/Patches/TransitController/TransitControllerAbstractClass_Exist_Patch.cs` | 37 | TransitControllerAbstractClass_Exist_Patch | F02 | |
| `Fika-Plugin/Fika.Core/Main/Patches/TransitInteractionControllerAbstractClass_method_11_Patch.cs` | 25 | TransitInteractionControllerAbstractClass_method_11_Patch | F10 | |
| `Fika-Plugin/Fika.Core/Main/Patches/Tripwire/TripwireSynchronizableObject_method_11_Patch.cs` | 43 | TripwireSynchronizableObject_method_11_Patch | F10 | |
| `Fika-Plugin/Fika.Core/Main/Patches/Tripwire/TripwireSynchronizableObject_method_6_Patch.cs` | 22 | TripwireSynchronizableObject_method_6_Patch | F10 | |
| `Fika-Plugin/Fika.Core/Main/Patches/VOIP/BasicMicrophoneCapture_UpdateSubscribers_Transpiler.cs` | 32 | BasicMicrophoneCapture_UpdateSubscribers_Transpiler | F12b | |
| `Fika-Plugin/Fika.Core/Main/Patches/VOIP/DissonanceComms_Start_Patch.cs` | 23 | DissonanceComms_Start_Patch | F12b | |
| `Fika-Plugin/Fika.Core/Main/Patches/VOIP/Player_IDissonancePlayerType_Patch.cs` | 23 | Player_IDissonancePlayerType_Patch | F12b | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaBot.cs` | 423 | FikaBot, BotFirearmControllerHandler | F03 | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs` | 2691 | FikaPlayer, KeyHandler, LootableContainerInteractionHandler, EmptyHandsControllerHandler, FirearmControllerHandler, UsableItemControllerHandler, PortableRangeFinderControllerHandler, QuickUseItemControllerHandler, MedsControllerHandler, FoodControllerHandler, KnifeControllerHandler, QuickKnifeControllerHandler, GrenadeControllerHandler, QuickGrenadeControllerHandler, ProceedCallbackHandler | F04 | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs` | 2403 | ObservedPlayer, ObservedSlotViewHandler, RemoveHandsControllerHandler, CreateHandsControllerHandler, CreateFirearmControllerHandler, CreateGrenadeControllerHandler, CreateMedsControllerHandler, CreateKnifeControllerHandler, CreateQuickGrenadeControllerHandler, CreateQuickKnifeControllerHandler, CreateUsableItemControllerHandler, CreateQuickUseItemControllerHandler | F05a | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaBackendUtils.cs` | 337 | EClientType, FikaBackendUtils, FikaCustomRaidSettings | F01 | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaGlobals.cs` | 568 | FikaGlobals | F01 | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaModHandler.cs` | 171 | FikaModHandler | F01 | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs` | 353 | LocaleUtils | F12a | |
| `Fika-Plugin/Fika.Core/Main/Utils/MultiSelectInterop.cs` | 122 | MultiSelect | F12a | |
| `Fika-Plugin/Fika.Core/Main/Utils/WorldToScreen.cs` | 133 | WorldToScreen | F12a | |
| `Fika-Plugin/Fika.Core/Modding/Events/AbstractGameCreatedEvent.cs` | 8 | AbstractGameCreatedEvent | F01 | |
| `Fika-Plugin/Fika.Core/Modding/Events/FikaEvent.cs` | 5 | FikaEvent | F01 | |
| `Fika-Plugin/Fika.Core/Modding/Events/FikaGameCreatedEvent.cs` | 8 | FikaGameCreatedEvent | F01 | |
| `Fika-Plugin/Fika.Core/Modding/Events/FikaGameEndedEvent.cs` | 10 | FikaGameEndedEvent | F01 | |
| `Fika-Plugin/Fika.Core/Modding/Events/FikaNetworkManagerCreatedEvent.cs` | 8 | FikaNetworkManagerCreatedEvent | F01 | |
| `Fika-Plugin/Fika.Core/Modding/Events/FikaNetworkManagerDestroyedEvent.cs` | 8 | FikaNetworkManagerDestroyedEvent | F01 | |
| `Fika-Plugin/Fika.Core/Modding/Events/FikaRaidStartedEvent.cs` | 6 | FikaRaidStartedEvent | F01 | |
| `Fika-Plugin/Fika.Core/Modding/Events/GameWorldStartedEvent.cs` | 8 | GameWorldStartedEvent | F01 | |
| `Fika-Plugin/Fika.Core/Modding/Events/PeerConnectedEvent.cs` | 9 | PeerConnectedEvent | F01 | |
| `Fika-Plugin/Fika.Core/Modding/Events/PeerDisconnectedEvent.cs` | 9 | PeerDisconnectedEvent | F01 | |
| `Fika-Plugin/Fika.Core/Modding/FikaEventDispatcher.cs` | 64 | FikaEventDispatcher | F01 | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs` | 4852 | EFTSerializationExtensions | F11 | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.Callbacks.cs` | 929 | FikaClient | F07 | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs` | 694 | FikaClient | F07 | |
| `Fika-Plugin/Fika.Core/Networking/FikaPingingClient.cs` | 401 | FikaPingingClient | F07 | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs` | 1328 | FikaSerializationExtensions, EFloatCompression | F11 | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.Callbacks.cs` | 890 | FikaServer | F07 | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs` | 1100 | FikaServer | F07 | |
| `Fika-Plugin/Fika.Core/Networking/Http/FikaRequestHandler.cs` | 259 | FikaRequestHandler | F11 | |
| `Fika-Plugin/Fika.Core/Networking/IFikaNetworkManager.cs` | 227 | IFikaNetworkManager, ESendRate | F07 | |
| `Fika-Plugin/Fika.Core/Networking/InventoryOperationHandler.cs` | 78 | InventoryOperationHandler | F03 | |
| `Fika-Plugin/Fika.Core/Networking/Models/AddPlayerRequest.cs` | 23 | AddPlayerRequest | F11 | |
| `Fika-Plugin/Fika.Core/Networking/Models/Admin/CurrentSettingsResponse.cs` | 31 | CurrentSettingsResponse | F11 | |
| `Fika-Plugin/Fika.Core/Networking/Models/Admin/SetSettingsRequest.cs` | 31 | SetSettingsRequest | F11 | |
| `Fika-Plugin/Fika.Core/Networking/Models/Admin/SetSettingsResponse.cs` | 10 | SetSettingsResponse | F11 | |
| `Fika-Plugin/Fika.Core/Networking/Models/CheckVersionResponse.cs` | 10 | CheckVersionResponse | F11 | |
| `Fika-Plugin/Fika.Core/Networking/Models/ClientConfigModel.cs` | 150 | ClientConfigModel, ClientReviveConfig | F11 | |
| `Fika-Plugin/Fika.Core/Networking/Models/CreateMatchRequest.cs` | 48 | — | F11 | |
| `Fika-Plugin/Fika.Core/Networking/Models/DownloadProfileResponse.cs` | 18 | DownloadProfileResponse | F11 | |
| `Fika-Plugin/Fika.Core/Networking/Models/GetHostRequest.cs` | 15 | GetHostRequest | F11 | |
| `Fika-Plugin/Fika.Core/Networking/Models/GetHostResponse.cs` | 32 | GetHostResponse | F11 | |
| `Fika-Plugin/Fika.Core/Networking/Models/GetHostStunRequest.cs` | 31 | GetHostStunRequest | F11 | |
| `Fika-Plugin/Fika.Core/Networking/Models/GetHostStunResponse.cs` | 25 | GetHostStunResponse | F11 | |
| `Fika-Plugin/Fika.Core/Networking/Models/Headless/AvailableHeadlessClientsRequest.cs` | 18 | AvailableHeadlessClientsRequest | F11 | |
| `Fika-Plugin/Fika.Core/Networking/Models/Headless/StartHeadlessRequest.cs` | 44 | StartHeadlessRequest | F11 | |
| `Fika-Plugin/Fika.Core/Networking/Models/Headless/StartHeadlessResponse.cs` | 13 | StartHeadlessResponse | F11 | |
| `Fika-Plugin/Fika.Core/Networking/Models/MatchJoinRequest.cs` | 19 | MatchJoinRequest | F11 | |
| `Fika-Plugin/Fika.Core/Networking/Models/MatchJoinResponse.cs` | 19 | MatchJoinResponse | F11 | |
| `Fika-Plugin/Fika.Core/Networking/Models/ModValidationResponse.cs` | 16 | ModValidationResponse | F11 | |
| `Fika-Plugin/Fika.Core/Networking/Models/NatPunchServerConfigModel.cs` | 46 | NatPunchServerConfigModel | F11 | |
| `Fika-Plugin/Fika.Core/Networking/Models/PingRequest.cs` | 16 | PingRequest | F11 | |
| `Fika-Plugin/Fika.Core/Networking/Models/PlayerLeftRequest.cs` | 20 | PlayerLeftRequest | F11 | |
| `Fika-Plugin/Fika.Core/Networking/Models/PlayerSpawnRequest.cs` | 24 | PlayerSpawnRequest | F11 | |
| `Fika-Plugin/Fika.Core/Networking/Models/Presence/FikaPlayerPresenceResponse.cs` | 62 | FikaPlayerPresence, RaidInformation | F11 | |
| `Fika-Plugin/Fika.Core/Networking/Models/Presence/FikaSetPresence.cs` | 27 | FikaSetPresence | F11 | |
| `Fika-Plugin/Fika.Core/Networking/Models/RaidSettingsRequest.cs` | 16 | RaidSettingsRequest | F11 | |
| `Fika-Plugin/Fika.Core/Networking/Models/RaidSettingsResponse.cs` | 28 | — | F11 | |
| `Fika-Plugin/Fika.Core/Networking/Models/RegisterPlayerRequest.cs` | 23 | RegisterPlayerRequest | F11 | |
| `Fika-Plugin/Fika.Core/Networking/Models/RestartAfterRaidAmountModel.cs` | 15 | RestartAfterRaidAmountModel | F11 | |
| `Fika-Plugin/Fika.Core/Networking/Models/SetHostRequest.cs` | 36 | SetHostRequest | F11 | |
| `Fika-Plugin/Fika.Core/Networking/Models/SetStatusModel.cs` | 20 | SetStatusModel | F11 | |
| `Fika-Plugin/Fika.Core/Networking/NetManagerUtils.cs` | 287 | NetManagerUtils | F07 | |
| `Fika-Plugin/Fika.Core/Networking/NetworkUtils.cs` | 183 | NetworkUtils, EPacketType | F07 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/InformationPacket.cs` | 57 | InformationPacket | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/InraidQuestPacket.cs` | 78 | InRaidQuestPacket, InraidQuestType | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/LoadingProfilePacket.cs` | 44 | LoadingProfilePacket | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/LoadingScreenPacket.cs` | 19 | LoadingScreenPacket | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/LoadingScreenPlayersPacket.cs` | 19 | LoadingScreenPlayersPacket | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/NetworkSettingsPacket.cs` | 42 | NetworkSettingsPacket | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/StashesPacket.cs` | 65 | StashesPacket | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/StatisticsPacket.cs` | 16 | StatisticsPacket | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/BotStatePacket.cs` | 27 | BotStatePacket, EStateType | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/ClearSnapshotterPacket.cs` | 16 | ClearSnapshotterPacket | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/EventControllerEventPacket.cs` | 77 | EventControllerEventPacket, EEventType | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/EventControllerInteractPacket.cs` | 28 | EventControllerInteractPacket | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/FlareSuccessPacket.cs` | 19 | FlareSuccessPacket | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/MessagePacket.cs` | 27 | MessagePacket | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/QuestConditionPacket.cs` | 24 | QuestConditionPacket | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/QuestDropItemPacket.cs` | 24 | QuestDropItemPacket | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/QuestItemPacket.cs` | 21 | QuestItemPacket | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/QuestSyncPacket.cs` | 70 | QuestSyncPacket, EQuestSyncType | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/ResyncInventoryIdPacket.cs` | 21 | ResyncInventoryIdPacket | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/SyncEventPacket.cs` | 19 | SyncEventPacket | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/TextMessagePacket.cs` | 19 | TextMessagePacket | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/TransitEventPacket.cs` | 197 | TransitEventPacket, ETransitEventType | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/TransitInteractPacket.cs` | 29 | TransitInteractPacket | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Debug/CommandPacket.cs` | 68 | CommandPacket, ECommandType | F12b | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Debug/SpawnItemPacket.cs` | 21 | SpawnItemPacket | F12b | |
| `Fika-Plugin/Fika.Core/Networking/Packets/ERequestSubPacketType.cs` | 32 | ERequestSubPacketType | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/EFirearmSubPacketType.cs` | 157 | EFirearmSubPacketType | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/EGrenadePacketType.cs` | 37 | EGrenadePacketType | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/EReloadWithAmmoStatus.cs` | 27 | EReloadWithAmmoStatus | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/ProceedRequestPacket.cs` | 34 | ProceedRequestPacket | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/ProceedResponsePacket.cs` | 19 | ProceedResponsePacket | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CancelGrenadePacket.cs` | 46 | CancelGrenadePacket | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ChangeFireModePacket.cs` | 51 | ChangeFireModePacket | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CheckAmmoPacket.cs` | 46 | CheckAmmoPacket | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CheckChamberPacket.cs` | 46 | CheckChamberPacket | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CheckFireModePacket.cs` | 46 | CheckFireModePacket | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CompassChangePacket.cs` | 50 | CompassChangePacket | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CylinderMagPacket.cs` | 98 | CylinderMagPacket | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ExamineWeaponPacket.cs` | 46 | ExamineWeaponPacket | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/FirearmLootPacket.cs` | 42 | FirearmLootPacket | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/FlareShotPacket.cs` | 94 | FlareShotPacket | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/GrenadePacket.cs` | 156 | GrenadePacket | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/KnifePacket.cs` | 88 | KnifePacket | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/LeftStanceChangePacket.cs` | 53 | LeftStanceChangePacket | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/LightStatesPacket.cs` | 75 | LightStatesPacket | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/QuickReloadMagPacket.cs` | 87 | QuickReloadMagPacket | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadBarrelsPacket.cs` | 92 | ReloadBarrelsPacket | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadBoltActionPacket.cs` | 46 | ReloadBoltActionPacket | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadLauncherPacket.cs` | 64 | ReloadLauncherPacket | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadMagPacket.cs` | 114 | ReloadMagPacket | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadWithAmmoPacket.cs` | 77 | ReloadWithAmmoPacket | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/RocketShotPacket.cs` | 63 | RocketShotPacket | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/RollCylinderPacket.cs` | 50 | RollCylinderPacket | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ScopeStatesPacket.cs` | 76 | ScopeStatesPacket | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ShotInfoPacket.cs` | 157 | ShotInfoPacket | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ToggleAimPacket.cs` | 50 | ToggleAimPacket | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ToggleBipodPacket.cs` | 47 | ToggleBipodPacket | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ToggleInventoryPacket.cs` | 50 | ToggleInventoryPacket | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ToggleLauncherPacket.cs` | 46 | ToggleLauncherPacket | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/UnderbarrelSightingRangeDownPacket.cs` | 47 | UnderbarrelSightingRangeDownPacket | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/UnderbarrelSightingRangeUpPacket.cs` | 46 | UnderbarrelSightingRangeUpPacket | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/WeaponPacket.cs` | 48 | WeaponPacket | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/EGenericSubPacketType.cs` | 107 | EGenericSubPacketType | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/GenericPacket.cs` | 52 | GenericPacket | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/BorderZoneEvent.cs` | 79 | BorderZoneEvent | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/BtrSpawn.cs` | 57 | BtrSpawn | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/CharacterSyncPacket.cs` | 72 | CharacterSyncPacket | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/ClientConnected.cs` | 46 | ClientConnected | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/ClientDisconnected.cs` | 46 | ClientDisconnected | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/ClientExtract.cs` | 86 | ClientExtract | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/DisarmTripwire.cs` | 61 | DisarmTripwire | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/ExfilCountdown.cs` | 101 | ExfilCountdown | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/InventoryPacket.cs` | 55 | InventoryPacket | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/MineEvent.cs` | 58 | MineEvent | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/MuffledState.cs` | 64 | MuffledState | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/OperationCallbackPacket.cs` | 67 | OperationCallbackPacket | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/PingPacket.cs` | 68 | PingPacket | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SecretExfilFound.cs` | 51 | SecretExfilFound | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SendCharacterPacket.cs` | 86 | SendCharacterPacket, PlayerInfoPacket | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SpawnAI.cs` | 75 | SpawnAI | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SyncableItemPacket.cs` | 124 | SyncableItemPacket, ESyncType | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/UpdateBackendData.cs` | 44 | UpdateBackendData | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/INetReusable.cs` | 20 | INetReusable | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/IPoolSubPacket.cs` | 33 | IPoolSubPacket | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/IRequestPacket.cs` | 31 | IRequestPacket | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/IReusable.cs` | 17 | IReusable | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/ISubPacket.cs` | 25 | ISubPacket | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/CommonPlayerPacket.cs` | 48 | CommonPlayerPacket | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/ECommonSubPacketType.cs` | 97 | ECommonSubPacketType | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/EProceedType.cs` | 67 | EProceedType | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/EStationaryCommand.cs` | 22 | EStationaryCommand | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/ArmorDamagePacket.cs` | 49 | ArmorDamagePacket | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/ContainerInteractionPacket.cs` | 67 | ContainerInteractionPacket | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/DamagePacket.cs` | 197 | DamagePacket | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/DownedSyncPacket.cs` | 50 | DownedSyncPacket | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/DropPacket.cs` | 46 | DropPacket | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/HeadLightsPacket.cs` | 76 | HeadLightsPacket | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/HealthSyncPacket.cs` | 467 | HealthSyncPacket, CorpseSyncPackets | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/InteractionPacket.cs` | 45 | InteractionPacket | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/InventoryChangedPacket.cs` | 46 | InventoryChangedPacket | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/MountingPacket.cs` | 156 | MountingPacket | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/PhrasePacket.cs` | 54 | PhrasePacket | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/ProceedPacket.cs` | 108 | ProceedPacket | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/RevivedPlayerPacket.cs` | 50 | RevivedPlayerPacket | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/RevivingPlayerPacket.cs` | 55 | RevivingPlayerPacket | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/StationaryPacket.cs` | 61 | StationaryPacket | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/UsableItemPacket.cs` | 75 | UsableItemPacket | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/VaultPacket.cs` | 82 | VaultPacket | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/WorldInteractionPacket.cs` | 172 | WorldInteractionPacket | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/PlayerStateData.cs` | 377 | PlayerStateSnapshot, PlayerStateData | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/SideEffectPacket.cs` | 21 | SideEffectPacket | F08 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/AirdropUpdatePacket.cs` | 69 | AirdropUpdatePacket | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/BTRInteractionPacket.cs` | 45 | BTRInteractionPacket | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/BufferZonePacket.cs` | 68 | BufferZonePacket | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/CorpsePositionPacket.cs` | 46 | CorpsePositionPacket | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/HalloweenEventPacket.cs` | 69 | HalloweenEventPacket, EHalloweenPacketType | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/InteractableInitPacket.cs` | 31 | InteractableInitPacket | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/KnifeHitPacket.cs` | 27 | KnifeHitPacket | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/LootSyncPacket.cs` | 35 | LootSyncPacket | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/ReconnectPacket.cs` | 117 | ReconnectPacket, EReconnectDataType | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestPacket.cs` | 62 | RequestPacket | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestSubPackets.cs` | 450 | RequestSubPackets, SpawnPointRequest, WeatherRequest, ExfiltrationRequest, TraderServicesRequest, RequestCharactersPacket | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SpawnSyncObjectPacket.cs` | 34 | SpawnSyncObjectPacket | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SpawnSyncObjectSubPackets.cs` | 203 | SpawnSyncObjectSubPackets, SpawnTripwire, SpawnAirplane, SpawnAirdrop | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SyncTransitControllersPacket.cs` | 28 | SyncTransitControllersPacket | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SyncTrapsPacket.cs` | 16 | SyncTrapsPacket | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/WorldLootPacket.cs` | 16 | WorldLootPacket | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/WorldPacket.cs` | 30 | WorldPacket | F09 | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/ArraySegmentPooling.cs` | 96 | ArraySegmentPooling | F07 | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/BasePacketPoolManager.cs` | 132 | BasePacketPoolManager<TEnum, TType> | F07 | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/BotInventoryOperationHandlerPool.cs` | 33 | BotInventoryOperationHandlerPool | F03 | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/ClientInventoryOperationHandlerPool.cs` | 14 | ClientInventoryOperationHandlerPool | F07 | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/CommonSubPacketPoolManager.cs` | 40 | CommonSubPacketPoolManager | F07 | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/FirearmSubPacketPoolManager.cs` | 52 | FirearmSubPacketPoolManager | F07 | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/GenericSubPacketPoolManager.cs` | 40 | GenericSubPacketPoolManager | F07 | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/HostInventoryOperationHandlerPool.cs` | 14 | HostInventoryOperationHandlerPool | F07 | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/InventoryOperationHandlerPool.cs` | 13 | InventoryOperationHandlerPool | F07 | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/PacketPool.cs` | 78 | PacketPool<T> | F07 | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/PoolUtils.cs` | 27 | PoolUtils | F07 | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/WriterPoolManager.cs` | 55 | WriterPoolManager | F07 | |
| `Fika-Plugin/Fika.Core/Networking/Snapshotting/AdaptiveJitterBuffer.cs` | 56 | AdaptiveJitterBuffer | F07 | |
| `Fika-Plugin/Fika.Core/Networking/Snapshotting/Bufferstate.cs` | 11 | EBufferState | F07 | |
| `Fika-Plugin/Fika.Core/Networking/Snapshotting/ISnapshot.cs` | 12 | ISnapshot | F07 | |
| `Fika-Plugin/Fika.Core/Networking/Snapshotting/NetworkTimeSync.cs` | 21 | NetworkTimeSync | F07 | |
| `Fika-Plugin/Fika.Core/Networking/Snapshotting/PlayerSnapshotter.cs` | 176 | PlayerSnapshotter<T> | F07 | |
| `Fika-Plugin/Fika.Core/Networking/Snapshotting/TimeSyncEMA.cs` | 59 | TimeSyncEMA | F07 | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaCommsNetwork.cs` | 111 | FikaCommsNetwork | F12b | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPClient.cs` | 49 | FikaVOIPClient | F12b | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs` | 858 | FikaVOIPController, VOIPState, AbstractOffState, AbstractOffState2, OffState, ReadyState, TalkingState, LimitedState, BlockedState, MicrophoneFailState, BannedState, LimitChecker, TimeState, Struct510 | F12b | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPPeer.cs` | 67 | FikaVOIPPeer, IPeer, LocalPeer, RemotePeer | F12b | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPServer.cs` | 95 | FikaVOIPServer | F12b | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/EFikaHeadlessWSMessageType.cs` | 10 | EFikaHeadlessWSMessageType | F11 | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/EFikaNotification.cs` | 13 | EFikaNotification | F11 | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/FikaNotificationManager.cs` | 237 | FikaNotificationManager | F11 | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/Headless/RequesterJoinRaid.cs` | 7 | RequesterJoinRaid | F11 | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/Headless/StartRaid.cs` | 10 | StartRaid | F11 | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/HeadlessRequesterWebSocket.cs` | 129 | HeadlessRequesterWebSocket | F11 | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/Notifications/HeadlessConnectedNotification.cs` | 29 | HeadlessConnectedNotification | F11 | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/Notifications/OpenAdminMenuNotification.cs` | 26 | OpenAdminMenuNotification | F11 | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/Notifications/PushNotification.cs` | 30 | PushNotification | F11 | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/Notifications/ReceivedSentItemNotification.cs` | 57 | ReceivedSentItemNotification | F11 | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/Notifications/ShutdownClientNotification.cs` | 12 | ShutdownClientNotification | F11 | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/Notifications/StartRaidNotification.cs` | 48 | StartRaidNotification | F11 | |
| `Fika-Plugin/Fika.Core/TaskExtensions.cs` | 24 | TaskExtensions | F01 | |
| `Fika-Plugin/Fika.Core/UI/Custom/AdminSettingsUI.cs` | 13 | AdminSettingsUI | F12a | |
| `Fika-Plugin/Fika.Core/UI/Custom/AdminSettingsUIScript.cs` | 73 | AdminSettingsUIScript | F12a | |
| `Fika-Plugin/Fika.Core/UI/Custom/ButtonHandler.cs` | 71 | ButtonHandler | F12a | |
| `Fika-Plugin/Fika.Core/UI/Custom/DebugUI.cs` | 240 | DebugUI | F12a | |
| `Fika-Plugin/Fika.Core/UI/Custom/FikaChatUI.cs` | 12 | FikaChatUI | F12a | |
| `Fika-Plugin/Fika.Core/UI/Custom/FikaChatUIScript.cs` | 265 | FikaChatUIScript, ChatMessage | F12a | |
| `Fika-Plugin/Fika.Core/UI/Custom/FreecamUI.cs` | 18 | FreecamUI | F12a | |
| `Fika-Plugin/Fika.Core/UI/Custom/IntUpDown.cs` | 32 | IntUpDown | F12a | |
| `Fika-Plugin/Fika.Core/UI/Custom/ListPlayer.cs` | 180 | ListPlayer | F12a | |
| `Fika-Plugin/Fika.Core/UI/Custom/LoadingScreenPlayer.cs` | 35 | LoadingScreenPlayer | F12a | |
| `Fika-Plugin/Fika.Core/UI/Custom/LoadingScreenUI.cs` | 134 | LoadingScreenUI | F12a | |
| `Fika-Plugin/Fika.Core/UI/Custom/MainMenuUI.cs` | 15 | MainMenuUI | F12a | |
| `Fika-Plugin/Fika.Core/UI/Custom/MainMenuUIPlayer.cs` | 41 | MainMenuUIPlayer | F12a | |
| `Fika-Plugin/Fika.Core/UI/Custom/MainMenuUIScript.cs` | 424 | MainMenuUIScript | F12a | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUI.cs` | 48 | MatchMakerUI | F12a | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUIScript.cs` | 675 | MatchMakerUIScript | F12a | |
| `Fika-Plugin/Fika.Core/UI/Custom/RaidAdminUI.cs` | 19 | RaidAdminUI | F12a | |
| `Fika-Plugin/Fika.Core/UI/Custom/RaidAdminUIScript.cs` | 239 | RaidAdminUIScript | F12a | |
| `Fika-Plugin/Fika.Core/UI/Custom/SendItemUI.cs` | 27 | SendItemUI | F12a | |
| `Fika-Plugin/Fika.Core/UI/FikaUIGlobals.cs` | 316 | FikaUIGlobals, EFikaPlayerPresence, EColor | F12a | |
| `Fika-Plugin/Fika.Core/UI/Models/AvailableReceiversRequest.cs` | 10 | AvailableReceiversRequest | F12a | |
| `Fika-Plugin/Fika.Core/UI/Models/FikaLocalization.cs` | 7 | FikaLocalization | F12a | |
| `Fika-Plugin/Fika.Core/UI/Models/LobbyEntry.cs` | 49 | ELobbyStatus | F12a | |
| `Fika-Plugin/Fika.Core/UI/Patches/AchievementView_Show_Patch.cs` | 24 | AchievementView_Show_Patch | F12a | |
| `Fika-Plugin/Fika.Core/UI/Patches/AchievementsScreen_Show_Patch.cs` | 23 | AchievementsScreen_Show_Patch | F12a | |
| `Fika-Plugin/Fika.Core/UI/Patches/ChangeGameModeButton_Patch.cs` | 27 | ChangeGameModeButton_Patch | F12a | |
| `Fika-Plugin/Fika.Core/UI/Patches/CoopSettingsWindow_Show_Patch.cs` | 25 | CoopSettingsWindow_Show_Patch | F12a | |
| `Fika-Plugin/Fika.Core/UI/Patches/DisableInsuranceReadyButton_Patch.cs` | 28 | DisableInsuranceReadyButton_Patch | F12a | |
| `Fika-Plugin/Fika.Core/UI/Patches/DisableMatchSettingsReadyButton_Patch.cs` | 28 | DisableMatchSettingsReadyButton_Patch | F12a | |
| `Fika-Plugin/Fika.Core/UI/Patches/DisableReadyButton_Patch.cs` | 28 | DisableReadyButton_Patch | F12a | |
| `Fika-Plugin/Fika.Core/UI/Patches/DisconnectButton_Patch.cs` | 32 | DisconnectButton_Patch | F12a | |
| `Fika-Plugin/Fika.Core/UI/Patches/FikaVersionLabel_Patch.cs` | 72 | FikaVersionLabel_Patch | F12a | |
| `Fika-Plugin/Fika.Core/UI/Patches/ItemContext_Patch.cs` | 218 | ItemContext_Patch, SendItemsPayload | F12a | |
| `Fika-Plugin/Fika.Core/UI/Patches/LoadingScreen/LoadingLootPatch.cs` | 24 | LoadingLootPatch | F12a | |
| `Fika-Plugin/Fika.Core/UI/Patches/LoadingScreen/MapCachingPatch.cs` | 22 | MapCachingPatch | F12a | |
| `Fika-Plugin/Fika.Core/UI/Patches/LoadingScreen/MapLoadingPatch.cs` | 23 | MapLoadingPatch | F12a | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuControllerClass_method_55_Patch.cs` | 23 | MainMenuControllerClass_method_55_Patch | F12a | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuUI/GClass3871_ShowAction_Patch.cs` | 30 | GClass3871_ShowAction_Patch | F12a | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuUI/HideoutPlayerOwner_SetPointOfView_Patch.cs` | 24 | HideoutPlayerOwner_SetPointOfView_Patch | F12a | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuUI/MenuScreen_Awake_Patch.cs` | 21 | MenuScreen_Awake_Patch | F12a | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuUI/MenuScreen_method_9_Patch.cs` | 24 | MenuScreen_method_9_Patch | F12a | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuUI/RagfairScreen_Show_Patch.cs` | 24 | RagfairScreen_Show_Patch | F12a | |
| `Fika-Plugin/Fika.Core/UI/Patches/MatchmakerAcceptScreen/MatchmakerAcceptScreen_Awake_Patch.cs` | 34 | MatchmakerAcceptScreen_Awake_Patch | F12a | |
| `Fika-Plugin/Fika.Core/UI/Patches/MatchmakerAcceptScreen/MatchmakerAcceptScreen_Show_Patch.cs` | 37 | MatchmakerAcceptScreen_Show_Patch | F12a | |
| `Fika-Plugin/Fika.Core/UI/Patches/MatchmakerOfflineRaidScreen_Awake_Patch.cs` | 34 | MatchmakerOfflineRaidScreen_Show_Patch | F12a | |
| `Fika-Plugin/Fika.Core/UI/Patches/MatchmakerOfflineRaidScreen_Close_Patch.cs` | 24 | MatchmakerOfflineRaidScreen_Close_Patch | F12a | |
| `Fika-Plugin/Fika.Core/UI/Patches/MatchmakerPlayerControllerClass_GetCoopBlockReason_Patch.cs` | 23 | MatchmakerPlayerControllerClass_GetCoopBlockReason_Patch | F12a | |
| `Fika-Plugin/Fika.Core/UI/Patches/MenuTaskBar_Patch.cs` | 156 | MenuTaskBar_Patch | F12a | |
| `Fika-Plugin/Fika.Core/UI/Patches/PartyInfoPanel_Show_Patch.cs` | 30 | PartyInfoPanel_Show_Patch | F12a | |
| `Fika-Plugin/Fika.Core/UI/Patches/RaidSettingsWindow_Show_Patch.cs` | 27 | RaidSettingsWindow_Show_Patch | F12a | |
| `Fika-Plugin/Fika.Core/UI/Patches/RaidSettingsWindow_method_8_Patch.cs` | 36 | RaidSettingsWindow_method_8_Patch | F12a | |
| `Fika-Plugin/Fika.Core/UI/Patches/SessionResultExitStatus_Show_Patch.cs` | 33 | SessionResultExitStatus_Show_Patch | F12a | |
| `Fika-Plugin/Fika.Core/UI/Patches/TarkovApplication_method_16_Patch.cs` | 27 | TarkovApplication_method_16_Patch | F12a | |
| `Fika-Plugin/Properties/AssemblyInfo.cs` | 11 | — | F01 | |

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
| `Fika-Plugin/Fika.Core/Bundles/InternalBundleLoader.cs:17` | class | `InternalBundleLoader` | internal |  | |
| `Fika-Plugin/Fika.Core/Bundles/InternalBundleLoader.cs:108` | enum | `EFikaSprite` | public |  | |
| `Fika-Plugin/Fika.Core/Bundles/InternalBundleLoader.cs:118` | enum | `EFikaAsset` | public |  | |
| `Fika-Plugin/Fika.Core/ConfigurationManagerAttributes.cs:28` | class | `ConfigurationManagerAttributes` | internal sealed |  | |
| `Fika-Plugin/Fika.Core/ConsoleCommands/FikaCommands.cs:19` | class | `FikaCommands` | public |  | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:21` | class | `FikaConfig` | public sealed |  | |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs:46` | class | `FikaPlugin` | public | BaseUnityPlugin | |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs:363` | enum | `EPingSound` | public |  | |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs:378` | enum | `EQuestSharingTypes` | public |  | |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs:389` | enum | `ELoadPriority` | public |  | |
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs:16` | class | `BaseInventoryController` | public | Player.PlayerOwnerInventoryController | |
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs:164` | class | `CustomAmmoLoader` | private sealed | Interface19 | |
| `Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs:333` | class | `CustomAmmoUnloader` | private sealed | Interface19 | |
| `Fika-Plugin/Fika.Core/Main/BotClasses/BotFirearmController.cs:7` | class | `BotFirearmController` | public sealed | FikaClientFirearmController | |
| `Fika-Plugin/Fika.Core/Main/BotClasses/BotHealthController.cs:11` | class | `BotHealthController` | public sealed |  | |
| `Fika-Plugin/Fika.Core/Main/BotClasses/BotInventoryController.cs:19` | class | `BotInventoryController` | public sealed | BaseInventoryController | |
| `Fika-Plugin/Fika.Core/Main/BotClasses/BotInventoryOperationHandlerBase.cs:9` | class | `BotInventoryOperationHandler` | public sealed | IDisposable | |
| `Fika-Plugin/Fika.Core/Main/BotClasses/BotPlayerBridge.cs:8` | class | `BotPlayerBridge` | public sealed | BodyPartCollider.IPlayerBridge | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientHealthController.cs:14` | class | `ClientHealthController` | public sealed | GClass3010(healthInfo, player, inventoryController, skillManager, aiHealth) | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientInventoryController.cs:22` | class | `ClientInventoryController` | public sealed | BaseInventoryController | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientInventoryController.cs:201` | struct | `ServerOperationStatus` | public readonly |  | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientInventoryOperationHandler.cs:9` | class | `ClientInventoryOperationHandler` | public sealed | IDisposable | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientMovementContext.cs:7` | class | `ClientMovementContext` | public | MovementContext | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientQuestController.cs:16` | class | `ClientQuestController` | public |  | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientRunddansController.cs:11` | class | `ClientRunddansController` | public | GClass2286 | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientStatisticsManager.cs:5` | class | `ClientStatisticsManager` | public sealed | LocationStatisticsCollectorAbstractClass | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientTransitController.cs:14` | class | `ClientTransitController` | public | GClass1906 | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/ClientViewFilter.cs:7` | class | `ClientViewFilter` | public sealed | ViewFilter | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientGameWorld.cs:20` | class | `FikaClientGameWorld` | public | ClientLocalGameWorld | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientGrenade.cs:5` | class | `FikaClientGrenade` | public | ObservedGrenade | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientGrenadeFactory.cs:5` | class | `FikaClientGrenadeFactory` | public | GrenadeFactoryClass | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientPhysical.cs:6` | class | `FikaClientPhysical` | public | PlayerPhysicalClass | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientSmokeGrenade.cs:3` | class | `FikaClientSmokeGrenade` | public | ObservedSmokeGrenade | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientStunGrenade.cs:3` | class | `FikaClientStunGrenade` | public | ObservedStunGrenade | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/FikaClientWorld.cs:13` | class | `FikaClientWorld` | public | World | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:17` | class | `FikaClientFirearmController` | public | Player.FirearmController | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:571` | class | `CylinderReloadOperation` | private | CylinderReloadOperationClass(controller) | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:593` | class | `AmmoPackReloadInternalOneChamberOperation` | private | AmmoPackReloadInternalOneChamberOperationClass(controller) | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:614` | class | `AmmoPackReloadInternalBoltOpenOperation` | private | AmmoPackReloadInternalBoltOpenOperationClass(controller) | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:635` | class | `DefaultFireOperation` | private | DefaultWeaponOperationClass(controller) | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:698` | class | `ReloadMagHandler` | private sealed |  | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:716` | class | `ReloadCylinderMagazineHandler` | private sealed |  | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:738` | class | `ReloadBarrelsHandler` | private sealed |  | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientFirearmController.cs:756` | class | `ReloadWithAmmoHandler` | private sealed |  | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientGrenadeController.cs:14` | class | `FikaClientGrenadeController` | public | Player.GrenadeHandsController | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientKnifeController.cs:17` | class | `FikaClientKnifeController` | public | Player.KnifeController | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientPortableRangeFinderController.cs:9` | class | `FikaClientPortableRangeFinderController` | public | PortableRangeFinderController | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientQuickGrenadeController.cs:12` | class | `FikaClientQuickGrenadeController` | public | EFT.Player.QuickGrenadeThrowHandsController | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientQuickKnifeController.cs:15` | class | `FikaClientQuickKnifeController` | public | Player.QuickKnifeKickController | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/HandsControllers/FikaClientUsableItemController.cs:9` | class | `FikaClientUsableItemController` | public | UsableItemController | |
| `Fika-Plugin/Fika.Core/Main/ClientClasses/NoInertiaMovementContext.cs:10` | class | `NoInertiaMovementContext` | public | ClientMovementContext | |
| `Fika-Plugin/Fika.Core/Main/Components/BTRViewSynchronizer.cs:11` | class | `BTRViewSynchronizer` | internal | ThrottledMono | |
| `Fika-Plugin/Fika.Core/Main/Components/Bleedout.cs:11` | class | `Bleedout` | internal sealed | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/Main/Components/BotStateManager.cs:13` | class | `BotStateManager` | public sealed | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs:24` | class | `CoopHandler` | public | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs:589` | enum | `EQuitState` | public |  | |
| `Fika-Plugin/Fika.Core/Main/Components/CoopHandler.cs:596` | class | `SpawnObject` | public sealed |  | |
| `Fika-Plugin/Fika.Core/Main/Components/CorpsePositionSyncer.cs:9` | class | `CorpsePositionSyncer` | internal | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaExfilManager.cs:15` | class | `FikaExfilManager` | public | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaExfilManager.cs:222` | class | `ExtractionPlayerHandler` | private |  | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHalloweenEventManager.cs:10` | class | `FikaHalloweenEventManager` | internal | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:22` | class | `FikaHealthBar` | public sealed | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaHealthBar.cs:668` | class | `HealthBarEffect` | private sealed |  | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaPing.cs:7` | class | `FikaPing` | internal | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/Main/Components/FikaTimeManager.cs:8` | class | `FikaTimeManager` | public | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/Main/Components/ItemPositionSyncer.cs:8` | class | `ItemPositionSyncer` | public | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/Main/Components/LocalFikaTriggersModule.cs:9` | class | `LocalFikaTriggersModule` | internal | LocalClientTriggersModule | |
| `Fika-Plugin/Fika.Core/Main/Components/PlayerPlateUI.cs:10` | class | `PlayerPlateUI` | public | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/Main/Components/ReviveInteractable.cs:15` | class | `ReviveInteractable` | internal sealed | InteractableObject | |
| `Fika-Plugin/Fika.Core/Main/Components/ViewFilter.cs:6` | class | `ViewFilter` | public abstract | IViewFilter | |
| `Fika-Plugin/Fika.Core/Main/Custom/BotDifficulties.cs:9` | class | `BotDifficulties` | public sealed | Dictionary<string, BotDifficulties.RoleData> | |
| `Fika-Plugin/Fika.Core/Main/Custom/BotDifficulties.cs:50` | class | `RoleData` | public | Dictionary<string, BotSettingsComponents> | |
| `Fika-Plugin/Fika.Core/Main/Custom/ThrottledMono.cs:7` | class | `ThrottledMono` | public abstract | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/Main/Factories/HandsControllerFactory.cs:16` | class | `HandsControllerFactory` | internal sealed |  | |
| `Fika-Plugin/Fika.Core/Main/Factories/PingFactory.cs:16` | class | `PingFactory` | public static |  | |
| `Fika-Plugin/Fika.Core/Main/Factories/PingFactory.cs:18` | enum | `EPingType` | public | byte | |
| `Fika-Plugin/Fika.Core/Main/Factories/PingFactory.cs:90` | class | `AbstractPing` | public abstract | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/Main/Factories/PingFactory.cs:226` | class | `InteractablePing` | public | AbstractPing | |
| `Fika-Plugin/Fika.Core/Main/Factories/PingFactory.cs:235` | class | `PlayerPing` | public | AbstractPing | |
| `Fika-Plugin/Fika.Core/Main/Factories/PingFactory.cs:244` | class | `LootContainerPing` | public | AbstractPing | |
| `Fika-Plugin/Fika.Core/Main/Factories/PingFactory.cs:253` | class | `DoorPing` | public | AbstractPing | |
| `Fika-Plugin/Fika.Core/Main/Factories/PingFactory.cs:262` | class | `PointPing` | public | AbstractPing | |
| `Fika-Plugin/Fika.Core/Main/Factories/PingFactory.cs:271` | class | `DeadBodyPing` | public | AbstractPing | |
| `Fika-Plugin/Fika.Core/Main/Factories/PingFactory.cs:281` | class | `LootItemPing` | public | AbstractPing | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.PlayerList.cs:7` | class | `FreeCamera` | public partial |  | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:21` | class | `FreeCamera` | public partial | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCamera.cs:813` | enum | `ECameraState` | private |  | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/FreeCameraController.cs:24` | class | `FreeCameraController` | public | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/DeathFade_Patch.cs:6` | class | `DeathFade_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/FadeBlackScreen_Patch.cs:10` | class | `FadeBlackScreen_Patch` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/FadeBlackScreen_Patch.cs:26` | class | `StartBlackScreenShow_Patch` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/FadeBlackScreen_Patch.cs:47` | class | `SetBlackImageAlpha_Patch` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/PlayEndGameSound_Patch.cs:8` | class | `PlayEndGameSound_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/PlayUISound_Patch.cs:8` | class | `PlayUISound_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/GameMode/BaseGameController.cs:39` | class | `BaseGameController` | public abstract |  | |
| `Fika-Plugin/Fika.Core/Main/GameMode/ClientGameController.cs:29` | class | `ClientGameController` | public |  | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs:42` | class | `CoopGame` | public sealed | BaseLocalGame<EftGamePlayerOwner>, IFikaGame, IClientHearingTable | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs:171` | class | `SetupGamePlayerOwnerHandler` | private |  | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs:1089` | class | `ExitManager` | private | Class1636 | |
| `Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs:1131` | class | `CancelExitManager` | private | Class1636 | |
| `Fika-Plugin/Fika.Core/Main/GameMode/HostGameController.cs:39` | class | `HostGameController` | public | BaseGameController, IBotGame | |
| `Fika-Plugin/Fika.Core/Main/GameMode/IFikaGame.cs:9` | interface | `IFikaGame` | public |  | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostGameWorld.cs:22` | class | `FikaHostGameWorld` | public | ClientLocalGameWorld | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostGrenade.cs:5` | class | `FikaHostGrenade` | public | Grenade | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostSmokeGrenade.cs:3` | class | `FikaHostSmokeGrenade` | public | SmokeGrenade | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostStunGrenade.cs:3` | class | `FikaHostStunGrenade` | public | StunGrenade | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostTransitController.cs:16` | class | `FikaHostTransitController` | public | LocalGameTransitControllerClass | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/FikaHostWorld.cs:15` | class | `FikaHostWorld` | public | World | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/HostGrenadeFactory.cs:5` | class | `HostGrenadeFactory` | public | GrenadeFactoryClass | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/HostInventoryController.cs:21` | class | `HostInventoryController` | public sealed | BaseInventoryController | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/HostInventoryOperationHandler.cs:7` | class | `HostInventoryOperationHandler` | public sealed | IDisposable | |
| `Fika-Plugin/Fika.Core/Main/HostClasses/HostRunddansController.cs:9` | class | `HostRunddansController` | public |  | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/FikaObservedGrenade.cs:5` | class | `FikaObservedGrenade` | public sealed | Grenade; | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedEmptyHandsController.cs:8` | class | `ObservedEmptyHandsController` | internal sealed | Player.EmptyHandsController | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:17` | class | `ObservedFirearmController` | public sealed | FirearmController | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:825` | class | `ObservedIdleOperation` | private | GClass2037(controller) | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:833` | class | `ObservedThrowPatronOperation1` | private | MutliBarrelReloadOperationClass(controller) | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:844` | class | `ObservedThrowPatronOperation2` | private | SingleBarrelReloadOperationClass(controller) | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:855` | class | `ObservedThrowPatronOperation3` | private | FixMalfunctionOperationClass(controller) | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedFirearmController.cs:866` | class | `ObservedThrowPatronOperation4` | private | RechamberOperationClass(controller) | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedGrenadeController.cs:12` | class | `ObservedGrenadeController` | internal sealed | Player.GrenadeHandsController | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedGrenadeController.cs:89` | class | `ObservedTripwireState` | public sealed | Player.GrenadeHandsController.TripwireStateManagerClass(controller) | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedKnifeController.cs:13` | class | `ObservedKnifeController` | internal | Player.KnifeController | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedMedsController.cs:14` | class | `ObservedMedsController` | internal sealed | Player.MedsController | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedMedsController.cs:127` | class | `ObservedMedsOperation` | private sealed | ObservedMedsControllerClass(controller) | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedQuickGrenadeController.cs:11` | class | `ObservedQuickGrenadeController` | internal sealed | Player.QuickGrenadeThrowHandsController | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedQuickKnifeController.cs:15` | class | `ObservedQuickKnifeController` | internal sealed | Player.QuickKnifeKickController | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedQuickKnifeController.cs:60` | class | `ObservedQuickKnifeOperation` | public sealed | Class1290(controller) | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedQuickUseItemController.cs:9` | class | `ObservedQuickUseItemController` | public sealed | Player.QuickUseItemController | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/HandsControllers/ObservedQuickUseItemController.cs:32` | class | `ObservedQuickUseItemControllerOperation` | public sealed | GClass2058(controller) | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedBreachDoorState.cs:7` | class | `ObservedBreachDoorState` | public | BreachDoorStateClass(movementContext) | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedDoorInteractionState.cs:7` | class | `ObservedDoorInteractionState` | public | DoorInteractionStateClass(movementContext) | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedIdleStateClass.cs:5` | class | `ObservedIdleStateClass` | public | IdleStateClass(movementContext) | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedIdleZombieStateClass.cs:5` | class | `ObservedIdleZombieStateClass` | public | IdleZombieStateClass(movementContext) | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedJumpState.cs:5` | class | `ObservedJumpState` | public | JumpStateClass(movementContext) | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedMountedState.cs:7` | class | `ObservedMountedState` | public | MovementState | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedMoveZombieStateClass.cs:5` | class | `ObservedMoveZombieStateClass` | public | MoveZombieStateClass(movementContext) | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedProneMoveStateClass.cs:5` | class | `ObservedProneMoveStateClass` | public | ObservedRunState(movementContext) | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedRunState.cs:7` | class | `ObservedRunState` | public | RunStateClass | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedSprintState.cs:7` | class | `ObservedSprintState` | public | SprintStateClass | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedStationaryState.cs:6` | class | `ObservedStationaryState` | public | StationaryStateClass(movementContext) | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/MovementStates/ObservedTransit2ProneStateClass.cs:5` | class | `ObservedTransit2ProneStateClass` | internal | ObservedIdleStateClass(movementContext) | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedCorpseCulling.cs:8` | class | `ObservedCorpseCulling` | public sealed | IDisposable | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedHealthController.cs:12` | class | `ObservedHealthController` | public sealed |  | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedHealthController.cs:126` | class | `EffectHandler` | private |  | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedInventoryController.cs:15` | class | `ObservedInventoryController` | public sealed | Player.PlayerInventoryController, Interface18 | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedMovementContext.cs:11` | class | `ObservedMovementContext` | public | MovementContext | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedMovementContext.cs:338` | class | `StationaryHandler` | private |  | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedQuestController.cs:12` | class | `ObservedQuestController` | public |  | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedQuestController.cs:245` | class | `QuestInformation` | public sealed |  | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedQuestController.cs:252` | class | `ZoneDropInformation` | public sealed |  | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedState.cs:3` | class | `ObservedState` | internal sealed |  | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedStatisticsManager.cs:13` | class | `ObservedStatisticsManager` | public sealed | IStatisticsManager | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/ObservedViewFilter.cs:7` | class | `ObservedViewFilter` | public sealed | ViewFilter | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/PlayerBridge/ObservedClientBridge.cs:8` | class | `ObservedClientBridge` | public sealed | BodyPartCollider.IPlayerBridge | |
| `Fika-Plugin/Fika.Core/Main/ObservedClasses/PlayerBridge/ObservedHostBridge.cs:8` | class | `ObservedHostBridge` | public sealed | BodyPartCollider.IPlayerBridge | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/BotPacketSender.cs:12` | class | `BotPacketSender` | public sealed | MonoBehaviour, IPacketSender | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/ClientPacketSender.cs:24` | class | `ClientPacketSender` | public | MonoBehaviour, IPacketSender | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/IPacketSender.cs:7` | interface | `IPacketSender` | public |  | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/ObservedPacketSender.cs:8` | class | `ObservedPacketSender` | public sealed | MonoBehaviour, IPacketSender | |
| `Fika-Plugin/Fika.Core/Main/PacketHandlers/ServerPacketSender.cs:24` | class | `ServerPacketSender` | public sealed | MonoBehaviour, IPacketSender | |
| `Fika-Plugin/Fika.Core/Main/Patches/AI/AIPlaceLogicPartisan_Dispose_Patch.cs:10` | class | `AIPlaceLogicPartisan_Dispose_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/AI/BotReload_method_1_Patch.cs:11` | class | `BotReload_method_1_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/AbstractGamePatches/AbstractGame_InRaid_Patch.cs:11` | class | `AbstractGame_InRaid_Patch` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Airdrops/OfflineAirdropServerLogicClass_UpdateOfflineClientLogic_Patch.cs:8` | class | `OfflineAirdropServerLogicClass_UpdateOfflineClientLogic_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Airdrops/OfflineAirplaneServerLogicClass_UpdateOfflineClientLogic_Patch.cs:8` | class | `OfflineAirplaneServerLogicClass_UpdateOfflineClientLogic_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Airdrops/SyncObjectProcessorClass_GetSyncObjectStrategyByType_Patch.cs:8` | class | `SyncObjectProcessorClass_GetSyncObjectStrategyByType_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/FikaPlayer_OnItemAddedOrRemoved_Transpiler.cs:14` | class | `FikaPlayer_OnItemAddedOrRemoved_Transpiler` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_CheckArmorHitByDirection_Transpiler.cs:13` | class | `Player_CheckArmorHitByDirection_Transpiler` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_IsShotDeflectedByHeavyArmor_Transpiler.cs:13` | class | `Player_IsShotDeflectedByHeavyArmor_Transpiler` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_ProceedDamageThroughArmor_Patch.cs:14` | class | `Player_ProceedDamageThroughArmor_Patch` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_RecalculateEquipmentParams_Transpiler.cs:14` | class | `Player_RecalculateEquipmentParams_Transpiler` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_TryGetArmorResistData_Transpiler.cs:13` | class | `Player_TryGetArmorResistData_Transpiler` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_method_95_Transpiler.cs:13` | class | `Player_method_95_Transpiler` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Artillery/ArtilleryServerProjectileClass_Constructor_Patch.cs:9` | class | `ArtilleryServerProjectileClass_Constructor_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Artillery/ServerShellingControllerClass_method_0_Patch.cs:13` | class | `ServerShellingControllerClass_method_0_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Artillery/ServerShellingControllerClass_method_28_Patch.cs:6` | class | `ServerShellingControllerClass_method_28_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRControllerClass_Init_Patch.cs:11` | class | `BTRControllerClass_Init_Patch` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRSide_Patches.cs:11` | class | `BTRSide_Patches` | public |  | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRSide_Patches.cs:15` | class | `BTRSide_AddPassenger_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRSide_Patches.cs:38` | class | `BTRSide_RemovePassenger_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRSide_Patches.cs:67` | class | `BTRSide_method_9_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRTurretView_AttachBot_Postfix.cs:15` | class | `BTRTurretView_AttachBot_Postfix` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRVehicle_method_38_Patch.cs:13` | class | `BTRVehicle_method_38_Patch` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRView_GoIn_Patch.cs:17` | class | `BTRView_GoIn_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRView_GoOut_Patch.cs:17` | class | `BTRView_GoOut_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRView_Start_Patch.cs:9` | class | `BTRView_Start_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/Player_UpdateBtrTraderServiceData_Patch.cs:9` | class | `Player_UpdateBtrTraderServiceData_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/BotCacher_Patch.cs:8` | class | `BotCacher_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Bugfixes/PartyInfoPanel_method_3_Patch.cs:13` | class | `PartyInfoPanel_method_3_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Camera/OpticRetrice_UpdateTransform_Patch.cs:7` | class | `OpticRetrice_UpdateTransform_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Camera/PlayerCameraController_LateUpdate_Transpiler.cs:13` | class | `PlayerCameraController_LateUpdate_Transpiler` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Camera/WeaponManagerClass_ValidateScopeSmoothZoomUpdate_Patch.cs:6` | class | `WeaponManagerClass_ValidateScopeSmoothZoomUpdate_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Camera/WeaponManagerClass_method_12_Patch.cs:7` | class | `WeaponManagerClass_method_12_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Cleanup/AnticheatMipMapChecker_Start_Patch.cs:7` | class | `AnticheatMipMapChecker_Start_Patch` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/DebugPatches/GClass1615_method_0_Patch.cs:10` | class | `GClass1640_method_0_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/DebugPatches/LabsKeycardDebugPatch.cs:13` | class | `LabsKeycardDebugPatch` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/DebugPatches/TestHalloweenPatch.cs:9` | class | `TestHalloweenPatch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/DebugPatches/UnityEngine_DebugLog_Patch.cs:8` | class | `TasksExtensions_HandleFinishedTask_Patches` | public static |  | |
| `Fika-Plugin/Fika.Core/Main/Patches/DebugPatches/UnityEngine_DebugLog_Patch.cs:11` | class | `TasksExtensions_HandleFinishedTask_Patch1` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/DebugPatches/UnityEngine_DebugLog_Patch.cs:31` | class | `TasksExtensions_HandleFinishedTask_Patch2` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/GClass2287_method_0_Patch.cs:7` | class | `GClass2287_method_0_Patch` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/GClass3585_ExceptAI_Patch.cs:10` | class | `GClass3585_ExceptAI_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/GameWorldPatches/GameWorld_Create_Patch.cs:11` | class | `GameWorld_Create_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/GameWorldPatches/GameWorld_ThrowItem_Patch.cs:11` | class | `GameWorld_ThrowItem_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/GameWorldPatches/GameWorld_method_2_Patch.cs:9` | class | `GameWorld_method_2_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/GrenadeClass_Init_Patch.cs:11` | class | `GrenadeClass_Init_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/BufferInnerZone_ChangePlayerAccessStatus_Patch.cs:11` | class | `BufferInnerZone_ChangePlayerAccessStatus_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/BufferInnerZone_ChangeZoneInteractionAvailability_Patch.cs:11` | class | `BufferInnerZone_ChangeZoneInteractionAvailability_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/BufferZoneControllerClass_SetPlayerInZoneStatus_Patch.cs:11` | class | `BufferZoneControllerClass_SetPlayerInZoneStatus_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/BufferZoneControllerClass_method_1_Patch.cs:10` | class | `BufferZoneControllerClass_method_1_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/LighthouseTraderZone_Patches.cs:13` | class | `LighthouseTraderZone_Patches` | public static |  | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/LighthouseTraderZone_Patches.cs:15` | class | `LighthouseTraderZone_AddPlayer_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/LighthouseTraderZone_Patches.cs:79` | class | `LighthouseTraderZone_RemovePlayer_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/LighthouseTraderZone_Patches.cs:123` | class | `LighthouseTraderZone_Awake_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/Zyriachy_Patches.cs:9` | class | `Zyriachy_Patches` | public static |  | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/Zyriachy_Patches.cs:14` | class | `ZyriachyBossLogicClass_Activate_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/BaseLocalGame_method_14_Patch.cs:12` | class | `BaseLocalGame_method_14_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/NonWaveSpawnScenario_Patch.cs:8` | class | `NonWaveSpawnScenario_Patch` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/TarkovApplication_LocalGameCreator_Patch.cs:28` | class | `TarkovApplication_LocalGameCreator_Patch` | public sealed | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/TarkovApplication_LocalGameCreator_Patch.cs:291` | class | `ScreenUpdater` | internal | IDisposable | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/TarkovApplication_LocalGamePreparer_Patch.cs:15` | class | `TarkovApplication_LocalGamePreparer_Patch` | public sealed | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/WaveSpawnScenario_Patch.cs:8` | class | `WaveSpawnScenario_Patch` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocaleClass_ReloadBackendLocale_Patch.cs:7` | class | `LocaleClass_ReloadBackendLocale_Patch` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Mines/MineDirectional_OnTriggerEnter_Patch.cs:7` | class | `MineDirectional_OnTriggerEnter_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Mines/Minefield_method_2_Patch.cs:19` | class | `Minefield_method_2_Patch` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/MovementContextPatches/MovementContext_PreviousRotation_Transpiler.cs:12` | class | `MovementContext_PreviousRotation_Transpiler` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/MovementContextPatches/MovementContext_RestorePreviousYaw_Transpiler.cs:12` | class | `MovementContext_RestorePreviousYaw_Transpiler` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/MovementContextPatches/MovementContext_Rotation_Transpiler.cs:12` | class | `MovementContext_Rotation_Transpiler` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/MovementContextPatches/MovementContext_method_11_Transpiler.cs:12` | class | `MovementContext_method_11_Transpiler` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/MovementContextPatches/MovementContext_method_9_Transpiler.cs:12` | class | `MovementContext_method_9_Transpiler` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Muzzle/MuzzleManager_Play_Patch.cs:12` | class | `MuzzleManager_Play_Patch` | public sealed | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/FixSavageInventoryScreenPatch_Override.cs:12` | class | `GetProfileAtEndOfRaidPatch_Override` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/FixSavageInventoryScreenPatch_Override.cs:31` | class | `FixSavageInventoryScreenPatch_Override` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/OfflineRaidSettingsMenuPatch_Override.cs:12` | class | `OfflineRaidSettingsMenuPatch_Override` | public sealed | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/PmcFoundInRaidEquipment_ConfigurePMCFindInRaidStatus_Patch.cs:8` | class | `PmcFoundInRaidEquipment_ConfigurePMCFindInRaidStatus_Patch` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/ScavProfileLoad_Override.cs:7` | class | `ScavProfileLoad_Override` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/BodyPartCollider_SetUpPlayer_Patch.cs:11` | class | `BodyPartCollider_SetUpPlayer_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_HasMarkOfUnknown_Patch.cs:8` | class | `Player_HasMarkOfUnknown_Patch` |  | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_Hide_Patch.cs:7` | class | `Player_Hide_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_ManageAggressor_Patch.cs:13` | class | `Player_ManageAggressor_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_OnDead_Patch.cs:13` | class | `Player_OnDead_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_SetDogtagInfo_Patch.cs:13` | class | `Player_SetDogtagInfo_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_SpawnInHands_Patch.cs:15` | class | `Player_SpawnInHands_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Revival/ClientHealthController_Kill_Patch.cs:9` | class | `ClientHealthController_Kill_Patch` | internal sealed | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Revival/GetActionsClass_GetAvailableActions_Patch.cs:10` | class | `GetActionsClass_GetAvailableActions_Patch` | internal sealed | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Rockets/RocketLauncherConeBlastClass_Initialize_Patch.cs:10` | class | `RocketLauncherConeBlastClass_Initialize_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Rockets/RocketProjectile_Launch_Patch.cs:13` | class | `RocketProjectile_Launch_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Rockets/RocketProjectile_method_6_Patch.cs:11` | class | `RocketProjectile_method_6_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Subsystems/CustomPlayerLoopSystemsInjector_InjectDataProviderSyncUpdate_Transpiler.cs:13` | class | `CustomPlayerLoopSystemsInjector_InjectDataProviderSyncUpdate_Transpiler` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Subsystems/CustomPlayerLoopSystemsInjector_InjectPostUNetUpdateSystem_Transpiler.cs:13` | class | `CustomPlayerLoopSystemsInjector_InjectPostUNetUpdateSystem_Transpiler` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Subsystems/CustomPlayerLoopSystemsInjector_MoveUNetUpdateSystemOnPreUpdate_Transpiler.cs:13` | class | `CustomPlayerLoopSystemsInjector_MoveUNetUpdateSystemOnPreUpdate_Transpiler` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Testing/TestPatchRundans.cs:10` | class | `TestPatchRundans` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/TransitController/TransitControllerAbstractClass_Exist_Patch.cs:9` | class | `TransitControllerAbstractClass_Exist_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/TransitInteractionControllerAbstractClass_method_11_Patch.cs:9` | class | `TransitInteractionControllerAbstractClass_method_11_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Tripwire/TripwireSynchronizableObject_method_11_Patch.cs:10` | class | `TripwireSynchronizableObject_method_11_Patch` | internal | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/Tripwire/TripwireSynchronizableObject_method_6_Patch.cs:9` | class | `TripwireSynchronizableObject_method_6_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/VOIP/BasicMicrophoneCapture_UpdateSubscribers_Transpiler.cs:13` | class | `BasicMicrophoneCapture_UpdateSubscribers_Transpiler` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/VOIP/DissonanceComms_Start_Patch.cs:8` | class | `DissonanceComms_Start_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Patches/VOIP/Player_IDissonancePlayerType_Patch.cs:9` | class | `Player_IDissonancePlayerType_Patch` |  | ModulePatch | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaBot.cs:29` | class | `FikaBot` | public sealed | FikaPlayer | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaBot.cs:395` | class | `BotFirearmControllerHandler` | private |  | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:49` | class | `FikaPlayer` | public | LocalPlayer | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2082` | class | `KeyHandler` | public sealed |  | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2093` | class | `LootableContainerInteractionHandler` | private sealed |  | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2113` | class | `EmptyHandsControllerHandler` | private sealed |  | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2163` | class | `FirearmControllerHandler` | private sealed |  | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2215` | class | `UsableItemControllerHandler` | private sealed |  | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2266` | class | `PortableRangeFinderControllerHandler` | private sealed |  | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2317` | class | `QuickUseItemControllerHandler` | private sealed |  | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2368` | class | `MedsControllerHandler` | private sealed |  | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2422` | class | `FoodControllerHandler` | private sealed |  | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2477` | class | `KnifeControllerHandler` | private sealed |  | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2528` | class | `QuickKnifeControllerHandler` | private sealed |  | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2579` | class | `GrenadeControllerHandler` | private sealed |  | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2630` | class | `QuickGrenadeControllerHandler` | private sealed |  | |
| `Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs:2681` | class | `ProceedCallbackHandler` | private sealed |  | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:41` | class | `ObservedPlayer` | public sealed | FikaPlayer | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:1878` | class | `ObservedSlotViewHandler` | private | IDisposable | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2281` | class | `RemoveHandsControllerHandler` | private |  | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2296` | class | `CreateHandsControllerHandler` | private |  | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2311` | class | `CreateFirearmControllerHandler` | private |  | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2322` | class | `CreateGrenadeControllerHandler` | private |  | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2333` | class | `CreateMedsControllerHandler` | private |  | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2347` | class | `CreateKnifeControllerHandler` | private |  | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2358` | class | `CreateQuickGrenadeControllerHandler` | private |  | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2369` | class | `CreateQuickKnifeControllerHandler` | private |  | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2380` | class | `CreateUsableItemControllerHandler` | private |  | |
| `Fika-Plugin/Fika.Core/Main/Players/ObservedPlayer.cs:2391` | class | `CreateQuickUseItemControllerHandler` | private |  | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaBackendUtils.cs:18` | enum | `EClientType` | public |  | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaBackendUtils.cs:25` | class | `FikaBackendUtils` | public static |  | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaBackendUtils.cs:311` | class | `FikaCustomRaidSettings` | public |  | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaGlobals.cs:24` | class | `FikaGlobals` | public static |  | |
| `Fika-Plugin/Fika.Core/Main/Utils/FikaModHandler.cs:23` | class | `FikaModHandler` | public |  | |
| `Fika-Plugin/Fika.Core/Main/Utils/LocaleUtils.cs:9` | class | `LocaleUtils` | public static |  | |
| `Fika-Plugin/Fika.Core/Main/Utils/MultiSelectInterop.cs:15` | class | `MultiSelect` | internal static |  | |
| `Fika-Plugin/Fika.Core/Main/Utils/WorldToScreen.cs:9` | class | `WorldToScreen` | public static |  | |
| `Fika-Plugin/Fika.Core/Modding/Events/AbstractGameCreatedEvent.cs:5` | class | `AbstractGameCreatedEvent` | public sealed | FikaEvent | |
| `Fika-Plugin/Fika.Core/Modding/Events/FikaEvent.cs:3` | class | `FikaEvent` | public abstract |  | |
| `Fika-Plugin/Fika.Core/Modding/Events/FikaGameCreatedEvent.cs:5` | class | `FikaGameCreatedEvent` | public sealed | FikaEvent | |
| `Fika-Plugin/Fika.Core/Modding/Events/FikaGameEndedEvent.cs:5` | class | `FikaGameEndedEvent` | public sealed | FikaEvent | |
| `Fika-Plugin/Fika.Core/Modding/Events/FikaNetworkManagerCreatedEvent.cs:5` | class | `FikaNetworkManagerCreatedEvent` | public sealed | FikaEvent | |
| `Fika-Plugin/Fika.Core/Modding/Events/FikaNetworkManagerDestroyedEvent.cs:5` | class | `FikaNetworkManagerDestroyedEvent` | public sealed | FikaEvent | |
| `Fika-Plugin/Fika.Core/Modding/Events/FikaRaidStartedEvent.cs:3` | class | `FikaRaidStartedEvent` | public sealed | FikaEvent | |
| `Fika-Plugin/Fika.Core/Modding/Events/GameWorldStartedEvent.cs:5` | class | `GameWorldStartedEvent` | public sealed | FikaEvent | |
| `Fika-Plugin/Fika.Core/Modding/Events/PeerConnectedEvent.cs:5` | class | `PeerConnectedEvent` | public sealed | FikaEvent | |
| `Fika-Plugin/Fika.Core/Modding/Events/PeerDisconnectedEvent.cs:5` | class | `PeerDisconnectedEvent` | public sealed | FikaEvent | |
| `Fika-Plugin/Fika.Core/Modding/FikaEventDispatcher.cs:9` | class | `FikaEventDispatcher` | public static |  | |
| `Fika-Plugin/Fika.Core/Networking/EFTSerializationExtensions.cs:13` | class | `EFTSerializationExtensions` | public static |  | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.Callbacks.cs:32` | class | `FikaClient` | public sealed partial |  | |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs:46` | class | `FikaClient` | public sealed partial | MonoBehaviour, INetEventListener, IFikaNetworkManager | |
| `Fika-Plugin/Fika.Core/Networking/FikaPingingClient.cs:20` | class | `FikaPingingClient` | public | INetEventListener, INatPunchListener, IDisposable | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:24` | class | `FikaSerializationExtensions` | public static |  | |
| `Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs:1315` | enum | `EFloatCompression` | public | byte | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.Callbacks.cs:35` | class | `FikaServer` | public sealed partial |  | |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs:54` | class | `FikaServer` | public sealed partial | MonoBehaviour, INetEventListener, INatPunchListener, GInterface279, IFikaNetworkManager | |
| `Fika-Plugin/Fika.Core/Networking/Http/FikaRequestHandler.cs:21` | class | `FikaRequestHandler` | public static |  | |
| `Fika-Plugin/Fika.Core/Networking/IFikaNetworkManager.cs:17` | interface | `IFikaNetworkManager` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/IFikaNetworkManager.cs:212` | enum | `ESendRate` | public | byte | |
| `Fika-Plugin/Fika.Core/Networking/InventoryOperationHandler.cs:15` | class | `InventoryOperationHandler` | public sealed | IDisposable | |
| `Fika-Plugin/Fika.Core/Networking/Models/AddPlayerRequest.cs:6` | struct | `AddPlayerRequest` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/Admin/CurrentSettingsResponse.cs:6` | struct | `CurrentSettingsResponse` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/Admin/SetSettingsRequest.cs:6` | struct | `SetSettingsRequest` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/Admin/SetSettingsResponse.cs:6` | struct | `SetSettingsResponse` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/CheckVersionResponse.cs:6` | struct | `CheckVersionResponse` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/ClientConfigModel.cs:8` | struct | `ClientConfigModel` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/ClientConfigModel.cs:103` | struct | `ClientReviveConfig` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/DownloadProfileResponse.cs:8` | record | `DownloadProfileResponse` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/GetHostRequest.cs:6` | struct | `GetHostRequest` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/GetHostResponse.cs:7` | struct | `GetHostResponse` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/GetHostStunRequest.cs:6` | struct | `GetHostStunRequest` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/GetHostStunResponse.cs:4` | struct | `GetHostStunResponse` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/Headless/AvailableHeadlessClientsRequest.cs:6` | struct | `AvailableHeadlessClientsRequest` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/Headless/StartHeadlessRequest.cs:10` | struct | `StartHeadlessRequest` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/Headless/StartHeadlessResponse.cs:6` | struct | `StartHeadlessResponse` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/MatchJoinRequest.cs:6` | struct | `MatchJoinRequest` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/MatchJoinResponse.cs:6` | struct | `MatchJoinResponse` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/ModValidationResponse.cs:6` | struct | `ModValidationResponse` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/NatPunchServerConfigModel.cs:8` | struct | `NatPunchServerConfigModel` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/PingRequest.cs:7` | struct | `PingRequest` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/PlayerLeftRequest.cs:7` | struct | `PlayerLeftRequest` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/PlayerSpawnRequest.cs:7` | struct | `PlayerSpawnRequest` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/Presence/FikaPlayerPresenceResponse.cs:9` | struct | `FikaPlayerPresence` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/Presence/FikaPlayerPresenceResponse.cs:37` | struct | `RaidInformation` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/Presence/FikaSetPresence.cs:8` | struct | `FikaSetPresence` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/RaidSettingsRequest.cs:7` | struct | `RaidSettingsRequest` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/RegisterPlayerRequest.cs:6` | struct | `RegisterPlayerRequest` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/RestartAfterRaidAmountModel.cs:6` | struct | `RestartAfterRaidAmountModel` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/SetHostRequest.cs:7` | struct | `SetHostRequest` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Models/SetStatusModel.cs:7` | struct | `SetStatusModel` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/NetManagerUtils.cs:19` | class | `NetManagerUtils` | public static |  | |
| `Fika-Plugin/Fika.Core/Networking/NetworkUtils.cs:8` | class | `NetworkUtils` | public static |  | |
| `Fika-Plugin/Fika.Core/Networking/NetworkUtils.cs:164` | enum | `EPacketType` | public | byte | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/InformationPacket.cs:8` | struct | `InformationPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/InraidQuestPacket.cs:7` | struct | `InRaidQuestPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/InraidQuestPacket.cs:73` | enum | `InraidQuestType` | public | byte | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/LoadingProfilePacket.cs:6` | class | `LoadingProfilePacket` | public sealed | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/LoadingScreenPacket.cs:3` | struct | `LoadingScreenPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/LoadingScreenPlayersPacket.cs:3` | struct | `LoadingScreenPlayersPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/NetworkSettingsPacket.cs:3` | struct | `NetworkSettingsPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/StashesPacket.cs:5` | struct | `StashesPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Backend/StatisticsPacket.cs:3` | struct | `StatisticsPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/BotStatePacket.cs:3` | struct | `BotStatePacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/BotStatePacket.cs:20` | enum | `EStateType` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/ClearSnapshotterPacket.cs:3` | struct | `ClearSnapshotterPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/EventControllerEventPacket.cs:6` | struct | `EventControllerEventPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/EventControllerEventPacket.cs:70` | enum | `EEventType` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/EventControllerInteractPacket.cs:5` | struct | `EventControllerInteractPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/FlareSuccessPacket.cs:3` | struct | `FlareSuccessPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/MessagePacket.cs:5` | struct | `MessagePacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/QuestConditionPacket.cs:5` | struct | `QuestConditionPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/QuestDropItemPacket.cs:5` | struct | `QuestDropItemPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/QuestItemPacket.cs:5` | struct | `QuestItemPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/QuestSyncPacket.cs:5` | struct | `QuestSyncPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/QuestSyncPacket.cs:63` | enum | `EQuestSyncType` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/ResyncInventoryIdPacket.cs:5` | struct | `ResyncInventoryIdPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/SyncEventPacket.cs:3` | struct | `SyncEventPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/TextMessagePacket.cs:3` | struct | `TextMessagePacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/TransitEventPacket.cs:7` | class | `TransitEventPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/TransitEventPacket.cs:188` | enum | `ETransitEventType` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Communication/TransitInteractPacket.cs:5` | struct | `TransitInteractPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Debug/CommandPacket.cs:3` | class | `CommandPacket` | public sealed | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Debug/CommandPacket.cs:61` | enum | `ECommandType` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Debug/SpawnItemPacket.cs:5` | struct | `SpawnItemPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/ERequestSubPacketType.cs:6` | enum | `ERequestSubPacketType` | public | byte | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/EFirearmSubPacketType.cs:6` | enum | `EFirearmSubPacketType` | public | byte | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/EGrenadePacketType.cs:6` | enum | `EGrenadePacketType` | public | byte | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/EReloadWithAmmoStatus.cs:6` | enum | `EReloadWithAmmoStatus` | public | byte | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/ProceedRequestPacket.cs:6` | struct | `ProceedRequestPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/ProceedResponsePacket.cs:3` | struct | `ProceedResponsePacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CancelGrenadePacket.cs:7` | class | `CancelGrenadePacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ChangeFireModePacket.cs:8` | class | `ChangeFireModePacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CheckAmmoPacket.cs:7` | class | `CheckAmmoPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CheckChamberPacket.cs:7` | class | `CheckChamberPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CheckFireModePacket.cs:7` | class | `CheckFireModePacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CompassChangePacket.cs:6` | class | `CompassChangePacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/CylinderMagPacket.cs:7` | class | `CylinderMagPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ExamineWeaponPacket.cs:7` | class | `ExamineWeaponPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/FirearmLootPacket.cs:6` | class | `FirearmLootPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/FlareShotPacket.cs:9` | class | `FlareShotPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/GrenadePacket.cs:9` | class | `GrenadePacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/KnifePacket.cs:8` | class | `KnifePacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/LeftStanceChangePacket.cs:7` | class | `LeftStanceChangePacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/LightStatesPacket.cs:7` | class | `LightStatesPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/QuickReloadMagPacket.cs:10` | class | `QuickReloadMagPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadBarrelsPacket.cs:9` | class | `ReloadBarrelsPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadBoltActionPacket.cs:7` | class | `ReloadBoltActionPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadLauncherPacket.cs:7` | class | `ReloadLauncherPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadMagPacket.cs:11` | class | `ReloadMagPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadWithAmmoPacket.cs:7` | class | `ReloadWithAmmoPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/RocketShotPacket.cs:9` | class | `RocketShotPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/RollCylinderPacket.cs:7` | class | `RollCylinderPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ScopeStatesPacket.cs:7` | class | `ScopeStatesPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ShotInfoPacket.cs:9` | class | `ShotInfoPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ToggleAimPacket.cs:7` | class | `ToggleAimPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ToggleBipodPacket.cs:7` | class | `ToggleBipodPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ToggleInventoryPacket.cs:7` | class | `ToggleInventoryPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ToggleLauncherPacket.cs:7` | class | `ToggleLauncherPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/UnderbarrelSightingRangeDownPacket.cs:7` | class | `UnderbarrelSightingRangeDownPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/UnderbarrelSightingRangeUpPacket.cs:7` | class | `UnderbarrelSightingRangeUpPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/WeaponPacket.cs:6` | class | `WeaponPacket` | public sealed | INetReusable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/EGenericSubPacketType.cs:6` | enum | `EGenericSubPacketType` | public | byte | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/GenericPacket.cs:10` | class | `GenericPacket` | public sealed | INetReusable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/BorderZoneEvent.cs:8` | class | `BorderZoneEvent` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/BtrSpawn.cs:8` | class | `BtrSpawn` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/CharacterSyncPacket.cs:9` | class | `CharacterSyncPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/ClientConnected.cs:8` | class | `ClientConnected` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/ClientDisconnected.cs:8` | class | `ClientDisconnected` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/ClientExtract.cs:11` | class | `ClientExtract` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/DisarmTripwire.cs:10` | class | `DisarmTripwire` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/ExfilCountdown.cs:10` | class | `ExfilCountdown` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/InventoryPacket.cs:7` | class | `InventoryPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/MineEvent.cs:9` | class | `MineEvent` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/MuffledState.cs:8` | class | `MuffledState` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/OperationCallbackPacket.cs:8` | class | `OperationCallbackPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/PingPacket.cs:8` | class | `PingPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SecretExfilFound.cs:7` | class | `SecretExfilFound` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SendCharacterPacket.cs:8` | class | `SendCharacterPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SendCharacterPacket.cs:73` | struct | `PlayerInfoPacket` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SpawnAI.cs:9` | class | `SpawnAI` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SyncableItemPacket.cs:11` | class | `SyncableItemPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/SyncableItemPacket.cs:119` | enum | `ESyncType` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/UpdateBackendData.cs:7` | class | `UpdateBackendData` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/INetReusable.cs:7` | interface | `INetReusable` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/IPoolSubPacket.cs:9` | interface | `IPoolSubPacket` | public | IDisposable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/IRequestPacket.cs:6` | interface | `IRequestPacket` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/IReusable.cs:7` | interface | `IReusable` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/ISubPacket.cs:8` | interface | `ISubPacket` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/CommonPlayerPacket.cs:6` | class | `CommonPlayerPacket` | public sealed | INetReusable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/ECommonSubPacketType.cs:6` | enum | `ECommonSubPacketType` | public | byte | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/EProceedType.cs:6` | enum | `EProceedType` | public | byte | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/EStationaryCommand.cs:6` | enum | `EStationaryCommand` | public | byte | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/ArmorDamagePacket.cs:7` | class | `ArmorDamagePacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/ContainerInteractionPacket.cs:10` | class | `ContainerInteractionPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/DamagePacket.cs:8` | class | `DamagePacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/DownedSyncPacket.cs:7` | class | `DownedSyncPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/DropPacket.cs:6` | class | `DropPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/HeadLightsPacket.cs:6` | class | `HeadLightsPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/HealthSyncPacket.cs:12` | class | `HealthSyncPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/HealthSyncPacket.cs:454` | struct | `CorpseSyncPackets` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/InteractionPacket.cs:5` | class | `InteractionPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/InventoryChangedPacket.cs:6` | class | `InventoryChangedPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/MountingPacket.cs:8` | class | `MountingPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/PhrasePacket.cs:6` | class | `PhrasePacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/ProceedPacket.cs:7` | class | `ProceedPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/RevivedPlayerPacket.cs:7` | class | `RevivedPlayerPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/RevivingPlayerPacket.cs:7` | class | `RevivingPlayerPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/StationaryPacket.cs:8` | class | `StationaryPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/UsableItemPacket.cs:6` | class | `UsableItemPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/VaultPacket.cs:8` | class | `VaultPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/Common/SubPackets/WorldInteractionPacket.cs:13` | class | `WorldInteractionPacket` | public sealed | IPoolSubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/PlayerStateData.cs:14` | struct | `PlayerStateSnapshot` | public readonly | ISnapshot | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/PlayerStateData.cs:39` | struct | `PlayerStateData` | public readonly |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/Player/SideEffectPacket.cs:5` | struct | `SideEffectPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/AirdropUpdatePacket.cs:6` | struct | `AirdropUpdatePacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/BTRInteractionPacket.cs:6` | struct | `BTRInteractionPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/BufferZonePacket.cs:5` | struct | `BufferZonePacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/CorpsePositionPacket.cs:3` | struct | `CorpsePositionPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/HalloweenEventPacket.cs:6` | struct | `HalloweenEventPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/HalloweenEventPacket.cs:64` | enum | `EHalloweenPacketType` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/InteractableInitPacket.cs:6` | struct | `InteractableInitPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/KnifeHitPacket.cs:5` | struct | `KnifeHitPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/LootSyncPacket.cs:3` | struct | `LootSyncPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/ReconnectPacket.cs:9` | class | `ReconnectPacket` | public sealed | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/ReconnectPacket.cs:107` | enum | `EReconnectDataType` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestPacket.cs:6` | class | `RequestPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestSubPackets.cs:13` | class | `RequestSubPackets` | public static |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestSubPackets.cs:15` | class | `SpawnPointRequest` | public | IRequestPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestSubPackets.cs:90` | class | `WeatherRequest` | public | IRequestPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestSubPackets.cs:166` | class | `ExfiltrationRequest` | public | IRequestPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestSubPackets.cs:271` | class | `TraderServicesRequest` | public | IRequestPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/RequestSubPackets.cs:359` | class | `RequestCharactersPacket` | public | IRequestPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SpawnSyncObjectPacket.cs:7` | class | `SpawnSyncObjectPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SpawnSyncObjectSubPackets.cs:13` | class | `SpawnSyncObjectSubPackets` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SpawnSyncObjectSubPackets.cs:15` | class | `SpawnTripwire` | public | ISubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SpawnSyncObjectSubPackets.cs:80` | class | `SpawnAirplane` | public | ISubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SpawnSyncObjectSubPackets.cs:120` | class | `SpawnAirdrop` | public | ISubPacket | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SyncTransitControllersPacket.cs:3` | struct | `SyncTransitControllersPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/SyncTrapsPacket.cs:3` | struct | `SyncTrapsPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/WorldLootPacket.cs:3` | class | `WorldLootPacket` | public | INetSerializable | |
| `Fika-Plugin/Fika.Core/Networking/Packets/World/WorldPacket.cs:5` | class | `WorldPacket` | public sealed | IReusable | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/ArraySegmentPooling.cs:11` | class | `ArraySegmentPooling` | internal static |  | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/BasePacketPoolManager.cs:15` | class | `BasePacketPoolManager<TEnum, TType>` | public abstract |  | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/BotInventoryOperationHandlerPool.cs:6` | class | `BotInventoryOperationHandlerPool` | internal sealed |  | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/ClientInventoryOperationHandlerPool.cs:6` | class | `ClientInventoryOperationHandlerPool` | internal sealed |  | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/CommonSubPacketPoolManager.cs:7` | class | `CommonSubPacketPoolManager` | internal sealed | BasePacketPoolManager<ECommonSubPacketType, IPoolSubPacket> | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/FirearmSubPacketPoolManager.cs:7` | class | `FirearmSubPacketPoolManager` | internal sealed | BasePacketPoolManager<EFirearmSubPacketType, IPoolSubPacket> | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/GenericSubPacketPoolManager.cs:7` | class | `GenericSubPacketPoolManager` | internal sealed | BasePacketPoolManager<EGenericSubPacketType, IPoolSubPacket> | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/HostInventoryOperationHandlerPool.cs:6` | class | `HostInventoryOperationHandlerPool` | internal sealed |  | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/InventoryOperationHandlerPool.cs:5` | class | `InventoryOperationHandlerPool` | internal sealed |  | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/PacketPool.cs:14` | class | `PacketPool<T>` | public | IDisposable | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/PoolUtils.cs:6` | class | `PoolUtils` | internal static |  | |
| `Fika-Plugin/Fika.Core/Networking/Pooling/WriterPoolManager.cs:11` | class | `WriterPoolManager` | public static |  | |
| `Fika-Plugin/Fika.Core/Networking/Snapshotting/AdaptiveJitterBuffer.cs:13` | struct | `AdaptiveJitterBuffer` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Snapshotting/Bufferstate.cs:3` | enum | `EBufferState` | public | byte | |
| `Fika-Plugin/Fika.Core/Networking/Snapshotting/ISnapshot.cs:6` | interface | `ISnapshot` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Snapshotting/NetworkTimeSync.cs:8` | class | `NetworkTimeSync` | public static |  | |
| `Fika-Plugin/Fika.Core/Networking/Snapshotting/PlayerSnapshotter.cs:17` | class | `PlayerSnapshotter<T>` | public sealed |  | |
| `Fika-Plugin/Fika.Core/Networking/Snapshotting/TimeSyncEMA.cs:7` | struct | `TimeSyncEMA` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaCommsNetwork.cs:12` | class | `FikaCommsNetwork` | public | BaseCommsNetwork<FikaVOIPServer, FikaVOIPClient, FikaVOIPPeer, Unit, Unit> | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPClient.cs:7` | class | `FikaVOIPClient` | public | BaseClient<FikaVOIPServer, FikaVOIPClient, FikaVOIPPeer>(network) | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:12` | class | `FikaVOIPController` |  | IPlayerVoipController, IDisposable | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:136` | class | `VOIPState` | public abstract |  | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:196` | class | `AbstractOffState` | public abstract | VOIPState | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:205` | class | `AbstractOffState2` | public abstract | AbstractOffState | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:226` | class | `OffState` | public | VOIPState | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:261` | class | `ReadyState` | public | AbstractOffState | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:304` | class | `TalkingState` | public | VOIPState | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:364` | class | `LimitedState` | public | AbstractOffState2 | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:381` | class | `BlockedState` | public | AbstractOffState2 | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:398` | class | `MicrophoneFailState` | public | AbstractOffState2 | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:427` | class | `BannedState` | public | AbstractOffState2 | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:653` | class | `LimitChecker` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:734` | struct | `TimeState` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPController.cs:749` | struct | `Struct510` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPPeer.cs:6` | struct | `FikaVOIPPeer` | public readonly | IEquatable<FikaVOIPPeer> | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPPeer.cs:41` | interface | `IPeer` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPPeer.cs:47` | class | `LocalPeer` | public | IPeer | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPPeer.cs:57` | struct | `RemotePeer` | public | IPeer | |
| `Fika-Plugin/Fika.Core/Networking/VOIP/FikaVOIPServer.cs:9` | class | `FikaVOIPServer` | public | BaseServer<FikaVOIPServer, FikaVOIPClient, FikaVOIPPeer> | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/EFikaHeadlessWSMessageType.cs:4` | enum | `EFikaHeadlessWSMessageType` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/EFikaNotification.cs:4` | enum | `EFikaNotification` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/FikaNotificationManager.cs:18` | class | `FikaNotificationManager` | internal |  | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/Headless/RequesterJoinRaid.cs:3` | class | `RequesterJoinRaid` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/Headless/StartRaid.cs:5` | class | `StartRaid` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/HeadlessRequesterWebSocket.cs:17` | class | `HeadlessRequesterWebSocket` | public |  | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/Notifications/HeadlessConnectedNotification.cs:8` | class | `HeadlessConnectedNotification` | public | NotificationAbstractClass | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/Notifications/OpenAdminMenuNotification.cs:6` | class | `OpenAdminMenuNotification` | internal | NotificationAbstractClass | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/Notifications/PushNotification.cs:6` | class | `PushNotification` | public | NotificationAbstractClass | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/Notifications/ReceivedSentItemNotification.cs:9` | class | `ReceivedSentItemNotification` | public sealed | NotificationAbstractClass | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/Notifications/ShutdownClientNotification.cs:3` | class | `ShutdownClientNotification` | public | NotificationAbstractClass | |
| `Fika-Plugin/Fika.Core/Networking/Websocket/Notifications/StartRaidNotification.cs:9` | class | `StartRaidNotification` | public | NotificationAbstractClass | |
| `Fika-Plugin/Fika.Core/TaskExtensions.cs:6` | class | `TaskExtensions` | public static |  | |
| `Fika-Plugin/Fika.Core/UI/Custom/AdminSettingsUI.cs:3` | class | `AdminSettingsUI` | public | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/UI/Custom/AdminSettingsUIScript.cs:9` | class | `AdminSettingsUIScript` | public | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/UI/Custom/ButtonHandler.cs:6` | class | `ButtonHandler` | public | MonoBehaviour, IPointerExitHandler, IPointerEnterHandler | |
| `Fika-Plugin/Fika.Core/UI/Custom/DebugUI.cs:10` | class | `DebugUI` | public | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/UI/Custom/FikaChatUI.cs:4` | class | `FikaChatUI` | public | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/UI/Custom/FikaChatUIScript.cs:15` | class | `FikaChatUIScript` | public | InputNode | |
| `Fika-Plugin/Fika.Core/UI/Custom/FikaChatUIScript.cs:247` | record | `ChatMessage` | public |  | |
| `Fika-Plugin/Fika.Core/UI/Custom/FreecamUI.cs:3` | class | `FreecamUI` | public | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/UI/Custom/IntUpDown.cs:6` | class | `IntUpDown` | public | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/UI/Custom/ListPlayer.cs:9` | class | `ListPlayer` | public | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/UI/Custom/LoadingScreenPlayer.cs:5` | class | `LoadingScreenPlayer` | public | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/UI/Custom/LoadingScreenUI.cs:7` | class | `LoadingScreenUI` | public | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/UI/Custom/MainMenuUI.cs:5` | class | `MainMenuUI` | public | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/UI/Custom/MainMenuUIPlayer.cs:6` | class | `MainMenuUIPlayer` | public | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/UI/Custom/MainMenuUIScript.cs:21` | class | `MainMenuUIScript` | public | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUI.cs:6` | class | `MatchMakerUI` | public | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/UI/Custom/MatchMakerUIScript.cs:24` | class | `MatchMakerUIScript` | public | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/UI/Custom/RaidAdminUI.cs:4` | class | `RaidAdminUI` | public | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/UI/Custom/RaidAdminUIScript.cs:12` | class | `RaidAdminUIScript` | public | InputNode | |
| `Fika-Plugin/Fika.Core/UI/Custom/SendItemUI.cs:6` | class | `SendItemUI` | public | MonoBehaviour | |
| `Fika-Plugin/Fika.Core/UI/FikaUIGlobals.cs:20` | class | `FikaUIGlobals` | public static |  | |
| `Fika-Plugin/Fika.Core/UI/FikaUIGlobals.cs:262` | enum | `EFikaPlayerPresence` | public |  | |
| `Fika-Plugin/Fika.Core/UI/FikaUIGlobals.cs:289` | enum | `EColor` | public |  | |
| `Fika-Plugin/Fika.Core/UI/Models/AvailableReceiversRequest.cs:6` | struct | `AvailableReceiversRequest` | public |  | |
| `Fika-Plugin/Fika.Core/UI/Models/FikaLocalization.cs:3` | class | `FikaLocalization` | public |  | |
| `Fika-Plugin/Fika.Core/UI/Models/LobbyEntry.cs:43` | enum | `ELobbyStatus` | public |  | |
| `Fika-Plugin/Fika.Core/UI/Patches/AchievementView_Show_Patch.cs:11` | class | `AchievementView_Show_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/UI/Patches/AchievementsScreen_Show_Patch.cs:10` | class | `AchievementsScreen_Show_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/UI/Patches/ChangeGameModeButton_Patch.cs:10` | class | `ChangeGameModeButton_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/UI/Patches/CoopSettingsWindow_Show_Patch.cs:9` | class | `CoopSettingsWindow_Show_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/UI/Patches/DisableInsuranceReadyButton_Patch.cs:13` | class | `DisableInsuranceReadyButton_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/UI/Patches/DisableMatchSettingsReadyButton_Patch.cs:13` | class | `DisableMatchSettingsReadyButton_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/UI/Patches/DisableReadyButton_Patch.cs:13` | class | `DisableReadyButton_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/UI/Patches/DisconnectButton_Patch.cs:10` | class | `DisconnectButton_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/UI/Patches/FikaVersionLabel_Patch.cs:14` | class | `FikaVersionLabel_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/UI/Patches/ItemContext_Patch.cs:24` | class | `ItemContext_Patch` | public sealed | ModulePatch | |
| `Fika-Plugin/Fika.Core/UI/Patches/ItemContext_Patch.cs:207` | class | `SendItemsPayload` | public sealed | GClass3472 | |
| `Fika-Plugin/Fika.Core/UI/Patches/LoadingScreen/LoadingLootPatch.cs:8` | class | `LoadingLootPatch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/UI/Patches/LoadingScreen/MapCachingPatch.cs:8` | class | `MapCachingPatch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/UI/Patches/LoadingScreen/MapLoadingPatch.cs:9` | class | `MapLoadingPatch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuControllerClass_method_55_Patch.cs:9` | class | `MainMenuControllerClass_method_55_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuUI/GClass3871_ShowAction_Patch.cs:11` | class | `GClass3871_ShowAction_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuUI/HideoutPlayerOwner_SetPointOfView_Patch.cs:8` | class | `HideoutPlayerOwner_SetPointOfView_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuUI/MenuScreen_Awake_Patch.cs:8` | class | `MenuScreen_Awake_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuUI/MenuScreen_method_9_Patch.cs:8` | class | `MenuScreen_method_9_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuUI/RagfairScreen_Show_Patch.cs:8` | class | `RagfairScreen_Show_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/UI/Patches/MatchmakerAcceptScreen/MatchmakerAcceptScreen_Awake_Patch.cs:8` | class | `MatchmakerAcceptScreen_Awake_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/UI/Patches/MatchmakerAcceptScreen/MatchmakerAcceptScreen_Show_Patch.cs:12` | class | `MatchmakerAcceptScreen_Show_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/UI/Patches/MatchmakerOfflineRaidScreen_Awake_Patch.cs:10` | class | `MatchmakerOfflineRaidScreen_Show_Patch` | public sealed | ModulePatch | |
| `Fika-Plugin/Fika.Core/UI/Patches/MatchmakerOfflineRaidScreen_Close_Patch.cs:8` | class | `MatchmakerOfflineRaidScreen_Close_Patch` | public sealed | ModulePatch | |
| `Fika-Plugin/Fika.Core/UI/Patches/MatchmakerPlayerControllerClass_GetCoopBlockReason_Patch.cs:10` | class | `MatchmakerPlayerControllerClass_GetCoopBlockReason_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/UI/Patches/MenuTaskBar_Patch.cs:17` | class | `MenuTaskBar_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/UI/Patches/PartyInfoPanel_Show_Patch.cs:8` | class | `PartyInfoPanel_Show_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/UI/Patches/RaidSettingsWindow_Show_Patch.cs:8` | class | `RaidSettingsWindow_Show_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/UI/Patches/RaidSettingsWindow_method_8_Patch.cs:12` | class | `RaidSettingsWindow_method_8_Patch` | public sealed | ModulePatch | |
| `Fika-Plugin/Fika.Core/UI/Patches/SessionResultExitStatus_Show_Patch.cs:11` | class | `SessionResultExitStatus_Show_Patch` | public | ModulePatch | |
| `Fika-Plugin/Fika.Core/UI/Patches/TarkovApplication_method_16_Patch.cs:11` | class | `TarkovApplication_method_16_Patch` | public | ModulePatch | |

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
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/DeathFade_Patch.cs:11` | `DeathFade_Patch` | alvo | `.GetMethod(nameof(DeathFade.DisableEffect))` | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/DeathFade_Patch.cs:14` | `DeathFade_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/FadeBlackScreen_Patch.cs:15` | `FadeBlackScreen_Patch` | alvo | `.GetMethod(nameof(PreloaderUI.FadeBlackScreen))` | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/FadeBlackScreen_Patch.cs:18` | `FadeBlackScreen_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/FadeBlackScreen_Patch.cs:30` | `StartBlackScreenShow_Patch` | alvo | `typeof(PreloaderUI).GetMethod(nameof(PreloaderUI.StartBlackScreenShow))` | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/FadeBlackScreen_Patch.cs:33` | `StartBlackScreenShow_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/FadeBlackScreen_Patch.cs:39` | `StartBlackScreenShow_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/FadeBlackScreen_Patch.cs:51` | `SetBlackImageAlpha_Patch` | alvo | `typeof(PreloaderUI).GetMethod(nameof(PreloaderUI.SetBlackImageAlpha))` | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/FadeBlackScreen_Patch.cs:54` | `SetBlackImageAlpha_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/FadeBlackScreen_Patch.cs:60` | `SetBlackImageAlpha_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/PlayEndGameSound_Patch.cs:13` | `PlayEndGameSound_Patch` | alvo | `.GetMethod(nameof(GUISounds.PlayEndGameSound), [typeof(EEndGameSoundType)])` | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/PlayEndGameSound_Patch.cs:16` | `PlayEndGameSound_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/PlayUISound_Patch.cs:13` | `PlayUISound_Patch` | alvo | `.GetMethod(nameof(GUISounds.PlayUISound), [typeof(EUISoundType)])` | |
| `Fika-Plugin/Fika.Core/Main/FreeCamera/Patches/PlayUISound_Patch.cs:16` | `PlayUISound_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/AI/AIPlaceLogicPartisan_Dispose_Patch.cs:15` | `AIPlaceLogicPartisan_Dispose_Patch` | alvo | `.GetMethod(nameof(AIPlaceLogicPartisan.Dispose))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/AI/AIPlaceLogicPartisan_Dispose_Patch.cs:18` | `AIPlaceLogicPartisan_Dispose_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/AI/BotReload_method_1_Patch.cs:16` | `BotReload_method_1_Patch` | alvo | `.GetMethod(nameof(BotReload.method_1))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/AI/BotReload_method_1_Patch.cs:19` | `BotReload_method_1_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/AbstractGamePatches/AbstractGame_InRaid_Patch.cs:15` | `AbstractGame_InRaid_Patch` | alvo | `typeof(AbstractGame).GetProperty(nameof(AbstractGame.InRaid)).GetGetMethod()` | |
| `Fika-Plugin/Fika.Core/Main/Patches/AbstractGamePatches/AbstractGame_InRaid_Patch.cs:18` | `AbstractGame_InRaid_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Airdrops/OfflineAirdropServerLogicClass_UpdateOfflineClientLogic_Patch.cs:13` | `OfflineAirdropServerLogicClass_UpdateOfflineClientLogic_Patch` | alvo | `.GetMethod(nameof(OfflineAirdropServerLogicClass.UpdateOfflineClientLogic))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Airdrops/OfflineAirdropServerLogicClass_UpdateOfflineClientLogic_Patch.cs:16` | `OfflineAirdropServerLogicClass_UpdateOfflineClientLogic_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Airdrops/OfflineAirplaneServerLogicClass_UpdateOfflineClientLogic_Patch.cs:13` | `OfflineAirplaneServerLogicClass_UpdateOfflineClientLogic_Patch` | alvo | `.GetMethod(nameof(OfflineAirplaneServerLogicClass.UpdateOfflineClientLogic))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Airdrops/OfflineAirplaneServerLogicClass_UpdateOfflineClientLogic_Patch.cs:16` | `OfflineAirplaneServerLogicClass_UpdateOfflineClientLogic_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Airdrops/SyncObjectProcessorClass_GetSyncObjectStrategyByType_Patch.cs:12` | `SyncObjectProcessorClass_GetSyncObjectStrategyByType_Patch` | alvo | `typeof(SyncObjectProcessorClass).GetMethod(nameof(SyncObjectProcessorClass.GetSyncObjectStrategyByType), BindingFlags.Static \| BindingFlags.Public)` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Airdrops/SyncObjectProcessorClass_GetSyncObjectStrategyByType_Patch.cs:15` | `SyncObjectProcessorClass_GetSyncObjectStrategyByType_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/FikaPlayer_OnItemAddedOrRemoved_Transpiler.cs:18` | `FikaPlayer_OnItemAddedOrRemoved_Transpiler` | alvo | `AccessTools.Method(typeof(FikaPlayer),` | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/FikaPlayer_OnItemAddedOrRemoved_Transpiler.cs:22` | `FikaPlayer_OnItemAddedOrRemoved_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_CheckArmorHitByDirection_Transpiler.cs:17` | `Player_CheckArmorHitByDirection_Transpiler` | alvo | `AccessTools.Method(typeof(Player),` | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_CheckArmorHitByDirection_Transpiler.cs:21` | `Player_CheckArmorHitByDirection_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_IsShotDeflectedByHeavyArmor_Transpiler.cs:17` | `Player_IsShotDeflectedByHeavyArmor_Transpiler` | alvo | `AccessTools.Method(typeof(Player),` | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_IsShotDeflectedByHeavyArmor_Transpiler.cs:21` | `Player_IsShotDeflectedByHeavyArmor_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_ProceedDamageThroughArmor_Patch.cs:18` | `Player_ProceedDamageThroughArmor_Patch` | alvo | `AccessTools.Method(typeof(Player),` | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_ProceedDamageThroughArmor_Patch.cs:22` | `Player_ProceedDamageThroughArmor_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_RecalculateEquipmentParams_Transpiler.cs:18` | `Player_RecalculateEquipmentParams_Transpiler` | alvo | `AccessTools.Method(typeof(Player),` | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_RecalculateEquipmentParams_Transpiler.cs:22` | `Player_RecalculateEquipmentParams_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_TryGetArmorResistData_Transpiler.cs:17` | `Player_TryGetArmorResistData_Transpiler` | alvo | `AccessTools.Method(typeof(Player),` | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_TryGetArmorResistData_Transpiler.cs:21` | `Player_TryGetArmorResistData_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_method_95_Transpiler.cs:17` | `Player_method_95_Transpiler` | alvo | `AccessTools.Method(typeof(Player),` | |
| `Fika-Plugin/Fika.Core/Main/Patches/ArmorSystem/Player_method_95_Transpiler.cs:21` | `Player_method_95_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Artillery/ArtilleryServerProjectileClass_Constructor_Patch.cs:13` | `ArtilleryServerProjectileClass_Constructor_Patch` | alvo | `typeof(ArtilleryServerProjectileClass).GetConstructors().Single()` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Artillery/ArtilleryServerProjectileClass_Constructor_Patch.cs:16` | `ArtilleryServerProjectileClass_Constructor_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Artillery/ServerShellingControllerClass_method_0_Patch.cs:18` | `ServerShellingControllerClass_method_0_Patch` | alvo | `.GetMethod(nameof(ServerShellingControllerClass.method_0))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Artillery/ServerShellingControllerClass_method_0_Patch.cs:21` | `ServerShellingControllerClass_method_0_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Artillery/ServerShellingControllerClass_method_28_Patch.cs:10` | `ServerShellingControllerClass_method_28_Patch` | alvo | `typeof(ServerShellingControllerClass).GetMethod(nameof(ServerShellingControllerClass.method_28))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Artillery/ServerShellingControllerClass_method_28_Patch.cs:13` | `ServerShellingControllerClass_method_28_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRControllerClass_Init_Patch.cs:16` | `BTRControllerClass_Init_Patch` | alvo | `.GetMethod(nameof(BTRControllerClass.method_0))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRControllerClass_Init_Patch.cs:19` | `BTRControllerClass_Init_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRSide_Patches.cs:19` | `BTRSide_AddPassenger_Patch` | alvo | `AccessTools.Method(typeof(BTRSide), nameof(BTRSide.AddPassenger), [typeof(Player), typeof(int)])` | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRSide_Patches.cs:22` | `BTRSide_AddPassenger_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRSide_Patches.cs:42` | `BTRSide_RemovePassenger_Patch` | alvo | `AccessTools.Method(typeof(BTRSide), nameof(BTRSide.RemovePassenger), [typeof(Player)])` | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRSide_Patches.cs:45` | `BTRSide_RemovePassenger_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRSide_Patches.cs:71` | `BTRSide_method_9_Patch` | alvo | `typeof(BTRSide).GetMethod(nameof(BTRSide.method_9))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRSide_Patches.cs:74` | `BTRSide_method_9_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRTurretView_AttachBot_Postfix.cs:20` | `BTRTurretView_AttachBot_Postfix` | alvo | `.GetMethod(nameof(BTRTurretView.AttachBot))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRTurretView_AttachBot_Postfix.cs:23` | `BTRTurretView_AttachBot_Postfix` | atributo | `[PatchTranspiler]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRVehicle_method_38_Patch.cs:17` | `BTRVehicle_method_38_Patch` | alvo | `typeof(BTRVehicle).GetMethod(nameof(BTRVehicle.method_38))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRVehicle_method_38_Patch.cs:20` | `BTRVehicle_method_38_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRView_GoIn_Patch.cs:21` | `BTRView_GoIn_Patch` | alvo | `typeof(BTRView).GetMethod(nameof(BTRView.GoIn))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRView_GoIn_Patch.cs:24` | `BTRView_GoIn_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRView_GoOut_Patch.cs:21` | `BTRView_GoOut_Patch` | alvo | `typeof(BTRView).GetMethod(nameof(BTRView.GoOut))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRView_GoOut_Patch.cs:24` | `BTRView_GoOut_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRView_Start_Patch.cs:14` | `BTRView_Start_Patch` | alvo | `.GetMethod(nameof(BTRView.Start))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/BTRView_Start_Patch.cs:17` | `BTRView_Start_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/Player_UpdateBtrTraderServiceData_Patch.cs:13` | `Player_UpdateBtrTraderServiceData_Patch` | alvo | `typeof(LocalPlayer).GetMethod(nameof(LocalPlayer.UpdateBtrTraderServiceData))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/BTR/Player_UpdateBtrTraderServiceData_Patch.cs:16` | `Player_UpdateBtrTraderServiceData_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/BotCacher_Patch.cs:13` | `BotCacher_Patch` | alvo | `.GetMethod(nameof(LocalBotSettingsProviderClass.LoadInternal),` | |
| `Fika-Plugin/Fika.Core/Main/Patches/BotCacher_Patch.cs:17` | `BotCacher_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Bugfixes/PartyInfoPanel_method_3_Patch.cs:17` | `PartyInfoPanel_method_3_Patch` | alvo | `typeof(PartyInfoPanel).GetMethod(nameof(PartyInfoPanel.method_3))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Bugfixes/PartyInfoPanel_method_3_Patch.cs:20` | `PartyInfoPanel_method_3_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Camera/OpticRetrice_UpdateTransform_Patch.cs:11` | `OpticRetrice_UpdateTransform_Patch` | alvo | `typeof(OpticRetrice).GetMethod(nameof(OpticRetrice.UpdateTransform))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Camera/OpticRetrice_UpdateTransform_Patch.cs:14` | `OpticRetrice_UpdateTransform_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Camera/PlayerCameraController_LateUpdate_Transpiler.cs:17` | `PlayerCameraController_LateUpdate_Transpiler` | alvo | `typeof(PlayerCameraController).GetMethod(nameof(PlayerCameraController.LateUpdate))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Camera/PlayerCameraController_LateUpdate_Transpiler.cs:20` | `PlayerCameraController_LateUpdate_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Camera/WeaponManagerClass_ValidateScopeSmoothZoomUpdate_Patch.cs:10` | `WeaponManagerClass_ValidateScopeSmoothZoomUpdate_Patch` | alvo | `typeof(WeaponManagerClass).GetMethod(nameof(WeaponManagerClass.ValidateScopeSmoothZoomUpdate))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Camera/WeaponManagerClass_ValidateScopeSmoothZoomUpdate_Patch.cs:13` | `WeaponManagerClass_ValidateScopeSmoothZoomUpdate_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Camera/WeaponManagerClass_method_12_Patch.cs:11` | `WeaponManagerClass_method_12_Patch` | alvo | `typeof(WeaponManagerClass).GetMethod(nameof(WeaponManagerClass.method_12))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Camera/WeaponManagerClass_method_12_Patch.cs:14` | `WeaponManagerClass_method_12_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Cleanup/AnticheatMipMapChecker_Start_Patch.cs:11` | `AnticheatMipMapChecker_Start_Patch` | alvo | `AccessTools.Method(typeof(AnticheatMipMapChecker),` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Cleanup/AnticheatMipMapChecker_Start_Patch.cs:15` | `AnticheatMipMapChecker_Start_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/DebugPatches/GClass1615_method_0_Patch.cs:15` | `GClass1640_method_0_Patch` | alvo | `.GetMethod(nameof(TransitControllerAbstractClass.method_0))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/DebugPatches/GClass1615_method_0_Patch.cs:18` | `GClass1640_method_0_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/DebugPatches/LabsKeycardDebugPatch.cs:18` | `LabsKeycardDebugPatch` | alvo | `.GetMethod(nameof(MainMenuControllerClass.method_53))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/DebugPatches/LabsKeycardDebugPatch.cs:21` | `LabsKeycardDebugPatch` | atributo | `[PatchTranspiler]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/DebugPatches/TestHalloweenPatch.cs:14` | `TestHalloweenPatch` | alvo | `.GetMethod(nameof(HalloweenEventVisual.Initialize))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/DebugPatches/TestHalloweenPatch.cs:17` | `TestHalloweenPatch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/DebugPatches/UnityEngine_DebugLog_Patch.cs:15` | `TasksExtensions_HandleFinishedTask_Patch1` | alvo | `AccessTools.Method(typeof(TasksExtensions), nameof(TasksExtensions.HandleFinishedTask), [typeof(Task)])` | |
| `Fika-Plugin/Fika.Core/Main/Patches/DebugPatches/UnityEngine_DebugLog_Patch.cs:18` | `TasksExtensions_HandleFinishedTask_Patch1` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/DebugPatches/UnityEngine_DebugLog_Patch.cs:35` | `TasksExtensions_HandleFinishedTask_Patch2` | alvo | `AccessTools.Method(typeof(TasksExtensions), nameof(TasksExtensions.HandleFinishedTask), [typeof(Task), typeof(object)])` | |
| `Fika-Plugin/Fika.Core/Main/Patches/DebugPatches/UnityEngine_DebugLog_Patch.cs:38` | `TasksExtensions_HandleFinishedTask_Patch2` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/GClass2287_method_0_Patch.cs:12` | `GClass2287_method_0_Patch` | alvo | `.GetMethod(nameof(GClass2287.method_0))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/GClass2287_method_0_Patch.cs:15` | `GClass2287_method_0_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/GClass3585_ExceptAI_Patch.cs:15` | `GClass3585_ExceptAI_Patch` | alvo | `.GetMethod(nameof(GClass3585.ExceptAI))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/GClass3585_ExceptAI_Patch.cs:18` | `GClass3585_ExceptAI_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/GameWorldPatches/GameWorld_Create_Patch.cs:16` | `GameWorld_Create_Patch` | alvo | `.GetMethod(nameof(GameWorld.Create), BindingFlags.Static \| BindingFlags.Public)` | |
| `Fika-Plugin/Fika.Core/Main/Patches/GameWorldPatches/GameWorld_Create_Patch.cs:20` | `GameWorld_Create_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/GameWorldPatches/GameWorld_ThrowItem_Patch.cs:18` | `GameWorld_ThrowItem_Patch` | alvo | `typeof(GameWorld).GetMethods()` | |
| `Fika-Plugin/Fika.Core/Main/Patches/GameWorldPatches/GameWorld_ThrowItem_Patch.cs:22` | `GameWorld_ThrowItem_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/GameWorldPatches/GameWorld_method_2_Patch.cs:14` | `GameWorld_method_2_Patch` | alvo | `.GetMethod(nameof(GameWorld.method_2))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/GameWorldPatches/GameWorld_method_2_Patch.cs:17` | `GameWorld_method_2_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/GrenadeClass_Init_Patch.cs:16` | `GrenadeClass_Init_Patch` | alvo | `.GetMethod(nameof(GrenadeFactoryClass.Create))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/GrenadeClass_Init_Patch.cs:19` | `GrenadeClass_Init_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/BufferInnerZone_ChangePlayerAccessStatus_Patch.cs:16` | `BufferInnerZone_ChangePlayerAccessStatus_Patch` | alvo | `.GetMethod(nameof(BufferInnerZone.ChangePlayerAccessStatus))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/BufferInnerZone_ChangePlayerAccessStatus_Patch.cs:19` | `BufferInnerZone_ChangePlayerAccessStatus_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/BufferInnerZone_ChangeZoneInteractionAvailability_Patch.cs:16` | `BufferInnerZone_ChangeZoneInteractionAvailability_Patch` | alvo | `.GetMethod(nameof(BufferInnerZone.ChangeZoneInteractionAvailability))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/BufferInnerZone_ChangeZoneInteractionAvailability_Patch.cs:19` | `BufferInnerZone_ChangeZoneInteractionAvailability_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/BufferZoneControllerClass_SetPlayerInZoneStatus_Patch.cs:16` | `BufferZoneControllerClass_SetPlayerInZoneStatus_Patch` | alvo | `.GetMethod(nameof(BufferZoneControllerClass.SetPlayerInZoneStatus))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/BufferZoneControllerClass_SetPlayerInZoneStatus_Patch.cs:19` | `BufferZoneControllerClass_SetPlayerInZoneStatus_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/BufferZoneControllerClass_method_1_Patch.cs:15` | `BufferZoneControllerClass_method_1_Patch` | alvo | `.GetMethod(nameof(BufferZoneControllerClass.method_1))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/BufferZoneControllerClass_method_1_Patch.cs:18` | `BufferZoneControllerClass_method_1_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/LighthouseTraderZone_Patches.cs:19` | `LighthouseTraderZone_AddPlayer_Patch` | alvo | `typeof(LighthouseTraderZone).GetMethod(nameof(LighthouseTraderZone.AddPlayer))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/LighthouseTraderZone_Patches.cs:22` | `LighthouseTraderZone_AddPlayer_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/LighthouseTraderZone_Patches.cs:83` | `LighthouseTraderZone_RemovePlayer_Patch` | alvo | `typeof(LighthouseTraderZone).GetMethod(nameof(LighthouseTraderZone.RemovePlayer))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/LighthouseTraderZone_Patches.cs:86` | `LighthouseTraderZone_RemovePlayer_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/LighthouseTraderZone_Patches.cs:127` | `LighthouseTraderZone_Awake_Patch` | alvo | `typeof(LighthouseTraderZone).GetMethod(nameof(LighthouseTraderZone.Awake))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/LighthouseTraderZone_Patches.cs:130` | `LighthouseTraderZone_Awake_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/Zyriachy_Patches.cs:19` | `ZyriachyBossLogicClass_Activate_Patch` | alvo | `.GetMethod(nameof(ZyriachyBossLogicClass.Activate))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Lighthouse/Zyriachy_Patches.cs:22` | `ZyriachyBossLogicClass_Activate_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/BaseLocalGame_method_14_Patch.cs:17` | `BaseLocalGame_method_14_Patch` | alvo | `.GetMethod(nameof(BaseLocalGame<EftGamePlayerOwner>.method_14))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/BaseLocalGame_method_14_Patch.cs:20` | `BaseLocalGame_method_14_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/NonWaveSpawnScenario_Patch.cs:10` | `NonWaveSpawnScenario_Patch` | alvo | `typeof(NonWavesSpawnScenario).GetMethod(nameof(NonWavesSpawnScenario.Run))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/NonWaveSpawnScenario_Patch.cs:12` | `NonWaveSpawnScenario_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/NonWaveSpawnScenario_Patch.cs:16` | `NonWaveSpawnScenario_Patch` | alvo | `typeof(NonWavesSpawnScenario).GetProperty(nameof(NonWavesSpawnScenario.Enabled)).SetValue(__instance, result)` | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/TarkovApplication_LocalGameCreator_Patch.cs:33` | `TarkovApplication_LocalGameCreator_Patch` | alvo | `.GetMethod(nameof(TarkovApplication.method_49))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/TarkovApplication_LocalGameCreator_Patch.cs:36` | `TarkovApplication_LocalGameCreator_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/TarkovApplication_LocalGamePreparer_Patch.cs:19` | `TarkovApplication_LocalGamePreparer_Patch` | alvo | `typeof(TarkovApplication).GetMethod(nameof(TarkovApplication.method_41))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/TarkovApplication_LocalGamePreparer_Patch.cs:22` | `TarkovApplication_LocalGamePreparer_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/WaveSpawnScenario_Patch.cs:10` | `WaveSpawnScenario_Patch` | alvo | `typeof(WavesSpawnScenario).GetMethod(nameof(WavesSpawnScenario.Run))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/WaveSpawnScenario_Patch.cs:12` | `WaveSpawnScenario_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocalGame/WaveSpawnScenario_Patch.cs:16` | `WaveSpawnScenario_Patch` | alvo | `typeof(WavesSpawnScenario).GetProperty(nameof(WavesSpawnScenario.Enabled)).SetValue(__instance, result)` | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocaleClass_ReloadBackendLocale_Patch.cs:14` | `LocaleClass_ReloadBackendLocale_Patch` | alvo | `.GetMethod(nameof(LocaleClass.ReloadBackendLocale))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/LocaleClass_ReloadBackendLocale_Patch.cs:17` | `LocaleClass_ReloadBackendLocale_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Mines/MineDirectional_OnTriggerEnter_Patch.cs:11` | `MineDirectional_OnTriggerEnter_Patch` | alvo | `typeof(MineDirectional).GetMethod(nameof(MineDirectional.OnTriggerEnter))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Mines/MineDirectional_OnTriggerEnter_Patch.cs:14` | `MineDirectional_OnTriggerEnter_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Mines/Minefield_method_2_Patch.cs:23` | `Minefield_method_2_Patch` | alvo | `typeof(Minefield).GetMethod(nameof(Minefield.method_2))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Mines/Minefield_method_2_Patch.cs:26` | `Minefield_method_2_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/MovementContextPatches/MovementContext_PreviousRotation_Transpiler.cs:21` | `MovementContext_PreviousRotation_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/MovementContextPatches/MovementContext_RestorePreviousYaw_Transpiler.cs:17` | `MovementContext_RestorePreviousYaw_Transpiler` | alvo | `.GetMethod(nameof(MovementContext.RestorePreviousYaw))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/MovementContextPatches/MovementContext_RestorePreviousYaw_Transpiler.cs:20` | `MovementContext_RestorePreviousYaw_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/MovementContextPatches/MovementContext_Rotation_Transpiler.cs:21` | `MovementContext_Rotation_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/MovementContextPatches/MovementContext_method_11_Transpiler.cs:17` | `MovementContext_method_11_Transpiler` | alvo | `.GetMethod(nameof(MovementContext.method_11))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/MovementContextPatches/MovementContext_method_11_Transpiler.cs:20` | `MovementContext_method_11_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/MovementContextPatches/MovementContext_method_9_Transpiler.cs:17` | `MovementContext_method_9_Transpiler` | alvo | `.GetMethod(nameof(MovementContext.method_9))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/MovementContextPatches/MovementContext_method_9_Transpiler.cs:20` | `MovementContext_method_9_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Muzzle/MuzzleManager_Play_Patch.cs:17` | `MuzzleManager_Play_Patch` | alvo | `.GetMethod(nameof(MuzzleManager.Play))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Muzzle/MuzzleManager_Play_Patch.cs:20` | `MuzzleManager_Play_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/FixSavageInventoryScreenPatch_Override.cs:18` | `GetProfileAtEndOfRaidPatch_Override` | alvo | `AccessTools.Method(typeof(CoopGame), nameof(CoopGame.Stop))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/FixSavageInventoryScreenPatch_Override.cs:21` | `GetProfileAtEndOfRaidPatch_Override` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/FixSavageInventoryScreenPatch_Override.cs:35` | `FixSavageInventoryScreenPatch_Override` | alvo | `AccessTools.Method(typeof(PostRaidHealthScreenClass), nameof(PostRaidHealthScreenClass.method_2))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/FixSavageInventoryScreenPatch_Override.cs:38` | `FixSavageInventoryScreenPatch_Override` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/OfflineRaidSettingsMenuPatch_Override.cs:16` | `OfflineRaidSettingsMenuPatch_Override` | alvo | `AccessTools.Method(typeof(RaidSettingsWindow),` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/OfflineRaidSettingsMenuPatch_Override.cs:23` | `OfflineRaidSettingsMenuPatch_Override` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/PmcFoundInRaidEquipment_ConfigurePMCFindInRaidStatus_Patch.cs:12` | `PmcFoundInRaidEquipment_ConfigurePMCFindInRaidStatus_Patch` | alvo | `AccessTools.Method(typeof(PmcFoundInRaidEquipment),` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/PmcFoundInRaidEquipment_ConfigurePMCFindInRaidStatus_Patch.cs:16` | `PmcFoundInRaidEquipment_ConfigurePMCFindInRaidStatus_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/ScavProfileLoad_Override.cs:11` | `ScavProfileLoad_Override` | alvo | `typeof(TarkovApplication).GetMethod(nameof(TarkovApplication.method_52))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/ScavProfileLoad_Override.cs:14` | `ScavProfileLoad_Override` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/BodyPartCollider_SetUpPlayer_Patch.cs:15` | `BodyPartCollider_SetUpPlayer_Patch` | alvo | `typeof(BodyPartCollider).GetMethod(nameof(BodyPartCollider.SetUpPlayer))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/BodyPartCollider_SetUpPlayer_Patch.cs:18` | `BodyPartCollider_SetUpPlayer_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_HasMarkOfUnknown_Patch.cs:12` | `Player_HasMarkOfUnknown_Patch` | alvo | `typeof(Player).GetMethod(nameof(Player.HasMarkOfUnknown))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_HasMarkOfUnknown_Patch.cs:15` | `Player_HasMarkOfUnknown_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_Hide_Patch.cs:12` | `Player_Hide_Patch` | alvo | `.GetMethod(nameof(LocalPlayer.Hide))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_Hide_Patch.cs:15` | `Player_Hide_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_ManageAggressor_Patch.cs:18` | `Player_ManageAggressor_Patch` | alvo | `.GetMethod(nameof(LocalPlayer.ManageAggressor))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_ManageAggressor_Patch.cs:21` | `Player_ManageAggressor_Patch` | atributo | `[PatchTranspiler]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_ManageAggressor_Patch.cs:28` | `Player_ManageAggressor_Patch` | alvo | `typeof(Player).GetMethod(nameof(Player.ManageAggressor)))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_OnDead_Patch.cs:18` | `Player_OnDead_Patch` | alvo | `.GetMethod(nameof(LocalPlayer.OnDead))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_OnDead_Patch.cs:21` | `Player_OnDead_Patch` | atributo | `[PatchTranspiler]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_OnDead_Patch.cs:27` | `Player_OnDead_Patch` | alvo | `typeof(Player).GetMethod(nameof(Player.OnDead)))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_SetDogtagInfo_Patch.cs:17` | `Player_SetDogtagInfo_Patch` | alvo | `typeof(Player).GetMethod(nameof(Player.SetDogtagInfo))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_SetDogtagInfo_Patch.cs:20` | `Player_SetDogtagInfo_Patch` | atributo | `[PatchTranspiler]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_SpawnInHands_Patch.cs:19` | `Player_SpawnInHands_Patch` | alvo | `typeof(Player).GetMethod(nameof(Player.SpawnInHands))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/PlayerPatches/Player_SpawnInHands_Patch.cs:22` | `Player_SpawnInHands_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Revival/ClientHealthController_Kill_Patch.cs:14` | `ClientHealthController_Kill_Patch` | alvo | `.GetMethod(nameof(ClientHealthController.Kill))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Revival/ClientHealthController_Kill_Patch.cs:17` | `ClientHealthController_Kill_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Revival/GetActionsClass_GetAvailableActions_Patch.cs:20` | `GetActionsClass_GetAvailableActions_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Rockets/RocketLauncherConeBlastClass_Initialize_Patch.cs:15` | `RocketLauncherConeBlastClass_Initialize_Patch` | alvo | `.GetMethod(nameof(RocketLauncherConeBlastClass.Initialize))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Rockets/RocketLauncherConeBlastClass_Initialize_Patch.cs:18` | `RocketLauncherConeBlastClass_Initialize_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Rockets/RocketProjectile_Launch_Patch.cs:18` | `RocketProjectile_Launch_Patch` | alvo | `.GetMethod(nameof(RocketProjectile.Launch))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Rockets/RocketProjectile_Launch_Patch.cs:21` | `RocketProjectile_Launch_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Rockets/RocketProjectile_method_6_Patch.cs:16` | `RocketProjectile_method_6_Patch` | alvo | `.GetMethod(nameof(RocketProjectile.method_6))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Rockets/RocketProjectile_method_6_Patch.cs:19` | `RocketProjectile_method_6_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Subsystems/CustomPlayerLoopSystemsInjector_InjectDataProviderSyncUpdate_Transpiler.cs:17` | `CustomPlayerLoopSystemsInjector_InjectDataProviderSyncUpdate_Transpiler` | alvo | `typeof(CustomPlayerLoopSystemsInjector).GetMethod(nameof(CustomPlayerLoopSystemsInjector.InjectDataProviderSyncUpdate))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Subsystems/CustomPlayerLoopSystemsInjector_InjectDataProviderSyncUpdate_Transpiler.cs:20` | `CustomPlayerLoopSystemsInjector_InjectDataProviderSyncUpdate_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Subsystems/CustomPlayerLoopSystemsInjector_InjectPostUNetUpdateSystem_Transpiler.cs:17` | `CustomPlayerLoopSystemsInjector_InjectPostUNetUpdateSystem_Transpiler` | alvo | `typeof(CustomPlayerLoopSystemsInjector).GetMethod(nameof(CustomPlayerLoopSystemsInjector.InjectPostUNetUpdateSystem))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Subsystems/CustomPlayerLoopSystemsInjector_InjectPostUNetUpdateSystem_Transpiler.cs:20` | `CustomPlayerLoopSystemsInjector_InjectPostUNetUpdateSystem_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Subsystems/CustomPlayerLoopSystemsInjector_MoveUNetUpdateSystemOnPreUpdate_Transpiler.cs:17` | `CustomPlayerLoopSystemsInjector_MoveUNetUpdateSystemOnPreUpdate_Transpiler` | alvo | `typeof(CustomPlayerLoopSystemsInjector).GetMethod(nameof(CustomPlayerLoopSystemsInjector.MoveUNetUpdateSystemOnPreUpdate))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Subsystems/CustomPlayerLoopSystemsInjector_MoveUNetUpdateSystemOnPreUpdate_Transpiler.cs:20` | `CustomPlayerLoopSystemsInjector_MoveUNetUpdateSystemOnPreUpdate_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Testing/TestPatchRundans.cs:14` | `TestPatchRundans` | alvo | `AccessTools.Method(typeof(RunddansControllerClass),` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Testing/TestPatchRundans.cs:18` | `TestPatchRundans` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/TransitController/TransitControllerAbstractClass_Exist_Patch.cs:14` | `TransitControllerAbstractClass_Exist_Patch` | alvo | `.GetMethod(nameof(TransitControllerAbstractClass.Exist))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/TransitController/TransitControllerAbstractClass_Exist_Patch.cs:18` | `TransitControllerAbstractClass_Exist_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/TransitInteractionControllerAbstractClass_method_11_Patch.cs:14` | `TransitInteractionControllerAbstractClass_method_11_Patch` | alvo | `.GetMethod(nameof(TransitInteractionControllerAbstractClass.method_11))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/TransitInteractionControllerAbstractClass_method_11_Patch.cs:17` | `TransitInteractionControllerAbstractClass_method_11_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Tripwire/TripwireSynchronizableObject_method_11_Patch.cs:14` | `TripwireSynchronizableObject_method_11_Patch` | alvo | `typeof(TripwireSynchronizableObject).GetMethod(nameof(TripwireSynchronizableObject.method_11))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Tripwire/TripwireSynchronizableObject_method_11_Patch.cs:17` | `TripwireSynchronizableObject_method_11_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Tripwire/TripwireSynchronizableObject_method_6_Patch.cs:14` | `TripwireSynchronizableObject_method_6_Patch` | alvo | `.GetMethod(nameof(TripwireSynchronizableObject.method_6))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Tripwire/TripwireSynchronizableObject_method_6_Patch.cs:17` | `TripwireSynchronizableObject_method_6_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/VOIP/BasicMicrophoneCapture_UpdateSubscribers_Transpiler.cs:18` | `BasicMicrophoneCapture_UpdateSubscribers_Transpiler` | alvo | `.GetMethod(nameof(BasicMicrophoneCapture.UpdateSubscribers))` | |
| `Fika-Plugin/Fika.Core/Main/Patches/VOIP/BasicMicrophoneCapture_UpdateSubscribers_Transpiler.cs:21` | `BasicMicrophoneCapture_UpdateSubscribers_Transpiler` | atributo | `[PatchTranspiler]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/VOIP/DissonanceComms_Start_Patch.cs:18` | `DissonanceComms_Start_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Patches/VOIP/Player_IDissonancePlayerType_Patch.cs:17` | `Player_IDissonancePlayerType_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/Main/Utils/MultiSelectInterop.cs:112` | `MultiSelect` | alvo | `AccessTools.Method(_multiSelectType, "GetCount")` | |
| `Fika-Plugin/Fika.Core/Main/Utils/MultiSelectInterop.cs:113` | `MultiSelect` | alvo | `AccessTools.Method(_multiSelectType, "GetItems")` | |
| `Fika-Plugin/Fika.Core/Main/Utils/MultiSelectInterop.cs:114` | `MultiSelect` | alvo | `AccessTools.Method(_multiSelectType, "Apply")` | |
| `Fika-Plugin/Fika.Core/UI/FikaUIGlobals.cs:138` | `FikaUIGlobals` | alvo | `.GetMethod("Show")` | |
| `Fika-Plugin/Fika.Core/UI/Patches/AchievementView_Show_Patch.cs:16` | `AchievementView_Show_Patch` | alvo | `.GetMethod(nameof(AchievementView.Show))` | |
| `Fika-Plugin/Fika.Core/UI/Patches/AchievementView_Show_Patch.cs:19` | `AchievementView_Show_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/AchievementsScreen_Show_Patch.cs:14` | `AchievementsScreen_Show_Patch` | alvo | `typeof(AchievementsScreen).GetMethod(nameof(AchievementsScreen.Show))` | |
| `Fika-Plugin/Fika.Core/UI/Patches/AchievementsScreen_Show_Patch.cs:17` | `AchievementsScreen_Show_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/ChangeGameModeButton_Patch.cs:14` | `ChangeGameModeButton_Patch` | alvo | `typeof(ChangeGameModeButton).GetMethod(nameof(ChangeGameModeButton.Show))` | |
| `Fika-Plugin/Fika.Core/UI/Patches/ChangeGameModeButton_Patch.cs:17` | `ChangeGameModeButton_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/CoopSettingsWindow_Show_Patch.cs:13` | `CoopSettingsWindow_Show_Patch` | alvo | `typeof(CoopSettingsWindow).GetMethod(nameof(CoopSettingsWindow.Show))` | |
| `Fika-Plugin/Fika.Core/UI/Patches/CoopSettingsWindow_Show_Patch.cs:16` | `CoopSettingsWindow_Show_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/DisableInsuranceReadyButton_Patch.cs:17` | `DisableInsuranceReadyButton_Patch` | alvo | `typeof(MatchmakerInsuranceScreen).GetMethod(nameof(MatchmakerInsuranceScreen.Awake))` | |
| `Fika-Plugin/Fika.Core/UI/Patches/DisableInsuranceReadyButton_Patch.cs:20` | `DisableInsuranceReadyButton_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/DisableMatchSettingsReadyButton_Patch.cs:17` | `DisableMatchSettingsReadyButton_Patch` | alvo | `typeof(MatchmakerOfflineRaidScreen).GetMethod(nameof(MatchmakerOfflineRaidScreen.Awake))` | |
| `Fika-Plugin/Fika.Core/UI/Patches/DisableMatchSettingsReadyButton_Patch.cs:20` | `DisableMatchSettingsReadyButton_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/DisableReadyButton_Patch.cs:17` | `DisableReadyButton_Patch` | alvo | `typeof(MatchMakerSelectionLocationScreen).GetMethod(nameof(MatchMakerSelectionLocationScreen.Awake))` | |
| `Fika-Plugin/Fika.Core/UI/Patches/DisableReadyButton_Patch.cs:20` | `DisableReadyButton_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/DisconnectButton_Patch.cs:14` | `DisconnectButton_Patch` | alvo | `typeof(MenuScreen).GetMethod(nameof(MenuScreen.method_11))` | |
| `Fika-Plugin/Fika.Core/UI/Patches/DisconnectButton_Patch.cs:17` | `DisconnectButton_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/FikaVersionLabel_Patch.cs:22` | `FikaVersionLabel_Patch` | alvo | `typeof(VersionNumberClass).GetMethod(nameof(VersionNumberClass.Create),` | |
| `Fika-Plugin/Fika.Core/UI/Patches/FikaVersionLabel_Patch.cs:26` | `FikaVersionLabel_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/ItemContext_Patch.cs:32` | `ItemContext_Patch` | alvo | `.GetMethod(nameof(SimpleContextMenu.method_0))` | |
| `Fika-Plugin/Fika.Core/UI/Patches/ItemContext_Patch.cs:36` | `ItemContext_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/LoadingScreen/LoadingLootPatch.cs:12` | `LoadingLootPatch` | alvo | `AccessTools.Method(typeof(CoopGame),` | |
| `Fika-Plugin/Fika.Core/UI/Patches/LoadingScreen/LoadingLootPatch.cs:16` | `LoadingLootPatch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/LoadingScreen/MapCachingPatch.cs:12` | `MapCachingPatch` | alvo | `AccessTools.Method(typeof(Class1505),` | |
| `Fika-Plugin/Fika.Core/UI/Patches/LoadingScreen/MapCachingPatch.cs:16` | `MapCachingPatch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/LoadingScreen/MapLoadingPatch.cs:13` | `MapLoadingPatch` | alvo | `AccessTools.Method(typeof(Class1505),` | |
| `Fika-Plugin/Fika.Core/UI/Patches/LoadingScreen/MapLoadingPatch.cs:17` | `MapLoadingPatch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuControllerClass_method_55_Patch.cs:14` | `MainMenuControllerClass_method_55_Patch` | alvo | `.GetMethod(nameof(MainMenuControllerClass.method_55))` | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuControllerClass_method_55_Patch.cs:17` | `MainMenuControllerClass_method_55_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuUI/GClass3871_ShowAction_Patch.cs:16` | `GClass3871_ShowAction_Patch` | alvo | `.GetMethod(nameof(GClass3871.ShowAction))` | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuUI/GClass3871_ShowAction_Patch.cs:19` | `GClass3871_ShowAction_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuUI/HideoutPlayerOwner_SetPointOfView_Patch.cs:13` | `HideoutPlayerOwner_SetPointOfView_Patch` | alvo | `.GetMethod(nameof(HideoutPlayerOwner.SetPointOfView))` | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuUI/HideoutPlayerOwner_SetPointOfView_Patch.cs:16` | `HideoutPlayerOwner_SetPointOfView_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuUI/MenuScreen_Awake_Patch.cs:13` | `MenuScreen_Awake_Patch` | alvo | `.GetMethod(nameof(MenuScreen.Awake))` | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuUI/MenuScreen_Awake_Patch.cs:16` | `MenuScreen_Awake_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuUI/MenuScreen_method_9_Patch.cs:13` | `MenuScreen_method_9_Patch` | alvo | `.GetMethod(nameof(MenuScreen.method_9))` | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuUI/MenuScreen_method_9_Patch.cs:16` | `MenuScreen_method_9_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuUI/RagfairScreen_Show_Patch.cs:13` | `RagfairScreen_Show_Patch` | alvo | `.GetMethod(nameof(RagfairScreen.Show))` | |
| `Fika-Plugin/Fika.Core/UI/Patches/MainMenuUI/RagfairScreen_Show_Patch.cs:16` | `RagfairScreen_Show_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/MatchmakerAcceptScreen/MatchmakerAcceptScreen_Awake_Patch.cs:13` | `MatchmakerAcceptScreen_Awake_Patch` | alvo | `.GetMethod(nameof(MatchMakerAcceptScreen.Awake))` | |
| `Fika-Plugin/Fika.Core/UI/Patches/MatchmakerAcceptScreen/MatchmakerAcceptScreen_Awake_Patch.cs:16` | `MatchmakerAcceptScreen_Awake_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/MatchmakerAcceptScreen/MatchmakerAcceptScreen_Show_Patch.cs:16` | `MatchmakerAcceptScreen_Show_Patch` | alvo | `typeof(MatchMakerAcceptScreen).GetMethods(BindingFlags.Public \| BindingFlags.Instance)` | |
| `Fika-Plugin/Fika.Core/UI/Patches/MatchmakerAcceptScreen/MatchmakerAcceptScreen_Show_Patch.cs:20` | `MatchmakerAcceptScreen_Show_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/MatchmakerAcceptScreen/MatchmakerAcceptScreen_Show_Patch.cs:31` | `MatchmakerAcceptScreen_Show_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/MatchmakerOfflineRaidScreen_Awake_Patch.cs:19` | `MatchmakerOfflineRaidScreen_Show_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/MatchmakerOfflineRaidScreen_Close_Patch.cs:13` | `MatchmakerOfflineRaidScreen_Close_Patch` | alvo | `.GetMethod(nameof(MatchmakerOfflineRaidScreen.Close))` | |
| `Fika-Plugin/Fika.Core/UI/Patches/MatchmakerOfflineRaidScreen_Close_Patch.cs:16` | `MatchmakerOfflineRaidScreen_Close_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/MatchmakerPlayerControllerClass_GetCoopBlockReason_Patch.cs:14` | `MatchmakerPlayerControllerClass_GetCoopBlockReason_Patch` | alvo | `typeof(MatchmakerPlayerControllerClass).GetMethod(nameof(MatchmakerPlayerControllerClass.GetCoopBlockReason))` | |
| `Fika-Plugin/Fika.Core/UI/Patches/MatchmakerPlayerControllerClass_GetCoopBlockReason_Patch.cs:17` | `MatchmakerPlayerControllerClass_GetCoopBlockReason_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/MenuTaskBar_Patch.cs:23` | `MenuTaskBar_Patch` | alvo | `typeof(MenuTaskBar).GetMethod(nameof(MenuTaskBar.Awake))` | |
| `Fika-Plugin/Fika.Core/UI/Patches/MenuTaskBar_Patch.cs:26` | `MenuTaskBar_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/PartyInfoPanel_Show_Patch.cs:13` | `PartyInfoPanel_Show_Patch` | alvo | `.GetMethod(nameof(PartyInfoPanel.Show))` | |
| `Fika-Plugin/Fika.Core/UI/Patches/PartyInfoPanel_Show_Patch.cs:16` | `PartyInfoPanel_Show_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/PartyInfoPanel_Show_Patch.cs:25` | `PartyInfoPanel_Show_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/RaidSettingsWindow_Show_Patch.cs:13` | `RaidSettingsWindow_Show_Patch` | alvo | `.GetMethod(nameof(RaidSettingsWindow.Show))` | |
| `Fika-Plugin/Fika.Core/UI/Patches/RaidSettingsWindow_Show_Patch.cs:16` | `RaidSettingsWindow_Show_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/RaidSettingsWindow_method_8_Patch.cs:17` | `RaidSettingsWindow_method_8_Patch` | alvo | `.GetMethod(nameof(RaidSettingsWindow.method_8))` | |
| `Fika-Plugin/Fika.Core/UI/Patches/RaidSettingsWindow_method_8_Patch.cs:20` | `RaidSettingsWindow_method_8_Patch` | atributo | `[PatchPrefix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/SessionResultExitStatus_Show_Patch.cs:15` | `SessionResultExitStatus_Show_Patch` | alvo | `typeof(SessionResultExitStatus).GetMethod(nameof(SessionResultExitStatus.Show), [typeof(Profile),` | |
| `Fika-Plugin/Fika.Core/UI/Patches/SessionResultExitStatus_Show_Patch.cs:24` | `SessionResultExitStatus_Show_Patch` | atributo | `[PatchPostfix]` | |
| `Fika-Plugin/Fika.Core/UI/Patches/TarkovApplication_method_16_Patch.cs:16` | `TarkovApplication_method_16_Patch` | alvo | `.GetMethod(nameof(TarkovApplication.method_16))` | |
| `Fika-Plugin/Fika.Core/UI/Patches/TarkovApplication_method_16_Patch.cs:19` | `TarkovApplication_method_16_Patch` | atributo | `[PatchPostfix]` | |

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
| `Fika-Plugin/Fika.Core/FikaConfig.cs:142` | `FikaConfig` | `return _config.Bind(section, key, defValue, configDescription);` | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:150` | `FikaConfig` | `return _config.Bind(section, fallback, defValue, configDescription);` | |
| `Fika-Plugin/Fika.Core/FikaConfig.cs:162` | `FikaConfig` | `LastVersion = _config.Bind("Hidden", "Last Version", "0",` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/OfflineRaidSettingsMenuPatch_Override.cs:69` | `OfflineRaidSettingsMenuPatch_Override` | `overloadCheckmark.GetComponent<UpdatableToggle>().Bind((value) => FikaBackendUtils.CustomRaidSettings.DisableOverload = value);` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/OfflineRaidSettingsMenuPatch_Override.cs:77` | `OfflineRaidSettingsMenuPatch_Override` | `legsStaminaCheckmark.GetComponent<UpdatableToggle>().Bind((value) => FikaBackendUtils.CustomRaidSettings.DisableLegStamina = value);` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/OfflineRaidSettingsMenuPatch_Override.cs:85` | `OfflineRaidSettingsMenuPatch_Override` | `armsStaminaCheckmark.GetComponent<UpdatableToggle>().Bind((value) => FikaBackendUtils.CustomRaidSettings.DisableArmStamina = value);` | |
| `Fika-Plugin/Fika.Core/Main/Patches/Overrides/OfflineRaidSettingsMenuPatch_Override.cs:132` | `OfflineRaidSettingsMenuPatch_Override` | `____randomWeatherToggle.Bind(ToggleWeather);` | |

## 6. Atributos BepInEx

| Arquivo:linha | Atributo | Coberto em |
|---|---|---|
| `Fika-Headless/Fika.Headless/FikaHeadlessPlugin.cs:45` | `[BepInPlugin("com.fika.headless", "Fika.Headless", HeadlessVersion)]` | |
| `Fika-Headless/Fika.Headless/FikaHeadlessPlugin.cs:46` | `[BepInDependency("com.fika.core", BepInDependency.DependencyFlags.HardDependency)]` | |
| `Fika-Headless/Fika.Headless/FikaHeadlessPlugin.cs:47` | `[BepInDependency("com.SPT.custom", BepInDependency.DependencyFlags.HardDependency)]` | |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs:40` | `[BepInPlugin("com.fika.core", "Fika.Core", FikaVersion)]` | |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs:41` | `[BepInProcess("EscapeFromTarkov.exe")]` | |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs:42` | `[BepInDependency("com.SPT.custom", BepInDependency.DependencyFlags.HardDependency)]` | |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs:43` | `[BepInDependency("com.SPT.singleplayer", BepInDependency.DependencyFlags.HardDependency)]` | |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs:44` | `[BepInDependency("com.SPT.core", BepInDependency.DependencyFlags.HardDependency)]` | |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs:45` | `[BepInDependency("com.SPT.debugging", BepInDependency.DependencyFlags.HardDependency)]` | |
