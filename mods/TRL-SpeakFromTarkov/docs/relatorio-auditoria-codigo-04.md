---
title: "Relatório de Auditoria Técnica — Review 04 (modded-V4 v1.12.4)"
date: 2026-12-08
status: 🟢 Vivo
authors:
  - Antigravity
---

# Relatório de Auditoria Técnica — `TRL-SpeakFromTarkov` (`modded-V4/`, v1.12.4)

> **Escopo:** Auditoria estática integral (somente leitura — nenhum código alterado) de todos os arquivos C# em `mods/TRL-SpeakFromTarkov/modded-V4/` (`Audio/`, `Radio/`, `Core/`, `Network/`, `UI/`, `VOIPPlugin.cs`, `GameSessionPatcher.cs`).
> **Níveis de evidência:** `✅` provado diretamente no arquivo/linha · `🔶` inferido estruturalmente.
> **Convenção de IDs:** `AUD-04-01` a `AUD-04-15` (exclusivos deste relatório).

---

## Resumo Executivo

| Eixo | Status Geral | Principais Achados |
|---|---|---|
| **1. Bugs Funcionais Ocultos** | 🔴 2 achados | `AUD-04-01` (Canal 2/3 em 2D ainda sofre atenuação 3D até `(0,0,0)`), `AUD-04-02` (Mixer no `Alt+P` não dispara `FlushPendingSave` ao arrastar sliders) + `AUD-04-15` (`RNNoiseLatency.SettingChanged` passa nome de mic truncado). |
| **2. Código Morto** | 🟡 4 grupos | `VoiceCalibrationHUD` (472 linhas + 10 texturas) e camada IMGUI de `PlayerVolumeMixerHUD` (8 texturas + 9 `GUIStyle`) ainda instanciadas; `_audioSource` inativo em `MicrophoneCapturer`; campos/propriedades sem consumidor. |
| **3. Vazamento de RAM & Recursos** | 🟢 Saudável (com 3 ajustes pontuais) | Recursos principais (`_streamClip`, `_dummyClip`, RNNoise `_rnState`, props de pool, `SftSettingsModalView`) são liberados corretamente. Pendências pontuais: `micClip = null` em `StopCapture()`, `OnDestroy()` em `MenuVoipHUD` (7 texturas 1×1) e reuso de `HttpClient`. |
| **4. Fim de Raid (Lifecycle)** | 🟡 3 lacunas | Microfone/thread seguem ativos no menu após sair da raid; `SftSettingsModalView` (`DontDestroyOnLoad`) não fecha automaticamente no `GameWorldDisposePatch`; `_activeObservedCount` vulnerável se `ReturnToPool` falhar no teardown. |
| **5. Otimização de Hot Paths** | ⚡ 5 propostas de alto retorno | Cópia de 192 KB/frame (`48.000` floats) em `PollMicrophoneData`; alocação de `NoiseGateConfig` todo frame; thread-safety + hoisting em `RemoteSpeaker.OnAudioFilterRead`; busca dupla de `Player` + string por pacote em `SftNetwork`; `GetComponent` por frame em `ObservedRadioHandPosePatch` e `InRaidVoipHUD`. |

---

## 1. Bugs Funcionais Ocultos Encontrados na Auditoria

### `AUD-04-01` 🔴 — Modo 2D (`Canal 2` Mortos e `Canal 3` Rádio) ainda calcula distância 3D até `(0,0,0)`
- **Evidência (`✅`):** `Audio/RemoteSpeaker.cs:293-303, 479-548` + `Network/SftNetwork.cs:709, 727, 785`.
- **Causa:** `SetEmergency2DMode(true)` altera `audioSource.spatialBlend = 0f`, mas mantém `currentSpatialBlend = 1f`. Em `OnAudioFilterRead`, as checagens de distância, atenuação e panning testam `if (currentSpatialBlend > 0f)` sem verificar `!isEmergency2DMode`. Como speakers de rádio/espectador são movidos para `Vector3.zero`, se o jogador se afastar além de `MaxHearingDistance` do `(0,0,0)` do mapa, `distanceAttenuation` cai para `0f` e **silencia o rádio e o canal de mortos**.
- **Proposta:** Em `OnAudioFilterRead`, usar `bool is3D = !isEmergency2DMode && currentSpatialBlend > 0f;`.

### `AUD-04-02` 🔴 — Sliders do Mixer no painel `Alt + P` só salvam no encerramento do jogo
- **Evidência (`✅`):** `UI/PlayerVolumeMixerHUD.cs:141, 319-338` + `UI/SftSettingsModalView.cs:619`.
- **Causa:** `SetPlayerVolume` marca `_saveDirty = true`, mas `FlushPendingSave()` no `Update()` está protegido por `if (IsOpen)`. Como a janela IMGUI antiga nunca mais abre, o throttle nunca roda e o arquivo JSON só é salvo em `OnDestroy()` / `OnApplicationQuit()`.
- **Proposta:** Extrair a persistência para um serviço estático ou chamar `FlushPendingSave()` no `Update()` independentemente de `IsOpen` (e no `OnDestroy` do `SftSettingsModalView`).

### `AUD-04-15` 🟡 — `RNNoiseLatency.SettingChanged` passa nome truncado de microfone
- **Evidência (`✅`):** `VOIPPlugin.cs:212-215, 244, 503-509`.
- **Causa:** Passa `MicrophoneDevice.Value` (truncado em 40 chars) em vez de `GetSelectedMicrophone()`.

---

## 2. Código Morto & Redundante

### `AUD-04-06` 🟡 — `VoiceCalibrationHUD` inteira (472 linhas + 10 `Texture2D`) e camada IMGUI de `PlayerVolumeMixerHUD` (8 `Texture2D` + 9 `GUIStyle`)
- **Evidência (`✅`):** `Core/VoipController.cs:25-26, 103-107, 423-426`; `UI/VoiceCalibrationHUD.cs:133, 156, 162, 189`; `UI/PlayerVolumeMixerHUD.cs:32-33, 50-71, 281-604`.
- **Detalhes:** Com a migração para `SftSettingsModalView` (`Alt + P`), `VoiceCalibrationHUD` nunca mais é aberta e a camada IMGUI de `PlayerVolumeMixerHUD` não tem nenhum caller, mas ambas seguem instanciadas como `MonoBehaviour` rodando `Update()`/`OnGUI()` com early-return e alocando 18 `Texture2D`.
- **Proposta:** Remover `VoiceCalibrationHUD.cs` e extrair os métodos estáticos de `PlayerVolumeMixerHUD` para uma classe pura `PlayerVolumeStore` (sem `MonoBehaviour`, sem texturas, sem `OnGUI`).

### `AUD-04-07` 🟡 — `_audioSource` e `OnAudioFilterRead()` inativos + loop de `ClipCount` em `MicrophoneCapturer.cs`
- **Evidência (`✅`):** `Audio/MicrophoneCapturer.cs:7, 23, 38-40, 55-59, 126-128, 153, 333-338, 370-374`.
- **Detalhes:** `_audioSource.Play()` nunca é chamado (toda captura ocorre via `micClip.GetData`), tornando o componente `AudioSource` e `OnAudioFilterRead()` inativos. Além disso, `ProcessFrame()` percorre todo o buffer a cada frame só para contar `ClipCount`, que nunca é lido.

### `AUD-04-08` 🟡 — Campos e métodos residuais sem consumidor em `Audio/` e `Radio/`
- **Evidência (`✅`):**
  - `Radio/RadioSquelchPlayer.cs:33, 239-246`: `_remoteCarrierActive` / `SetRemoteCarrierActive` só são chamados com `false` (`SftNetwork.cs:188, 808`).
  - `Audio/RemoteSpeaker.cs:14-20, 39, 52-55, 99-111, 139`: `_occlusionHits`, `SetRadioCarrierMixEnabled` (só recebe `true`), `IsPlaying`, `PacketsEnqueued`, `FilterCalls`, `IsBuffering`, `BufferAvailable`, `UnderrunCount`, `GetRecentUnderruns()`.
  - `Audio/VoipProcessor.cs:30-31, 37, 210`: `botVoiceBridge` e `LastOpusBytes`.
  - `Audio/AudioFilter.cs:25-26, 59-60, 71, 74-75, 81-90, 116-117`: `rnnoise_get_frame_size`, `_attackRate`, `_releaseRate`, `CloseThreshold`, `RNNoiseVADThreshold`, `RNNoiseGateHold`.
  - `Audio/BotVoiceBridge.cs:273, 312`: variável `countResponding`.
  - `Radio/WalkieTalkieHandController.cs:68`: propriedade `IsRaised`.

### `AUD-04-09` 🔵 — Campos e corrotina sem efeito em `VOIPPlugin`, `VoipController` e `UI/`
- **Evidência (`✅`):**
  - `VOIPPlugin.cs:146, 150, 329, 498`: `EnableDebugLogs` e `MaxAudioLevel` nunca lidos.
  - `Core/VoipController.cs:227-239`: `DelayedStartVoipCaptureCo()` aguarda 3s apenas para logar.
  - `UI/InRaidVoipHUD.cs:25, 41, 51, 60, 117, 202-205`: `CurrentChannel`, `_cyanTex` e `_peakMax`.
  - `UI/VoipHUD.cs:11, 13, 29, 31, 41, 43`: `fillTexture` e `whiteTexture`.
  - `UI/SftSettingsModalView.cs:64, 893`: `_loudMin`.

---

## 3. Vazamento de RAM & Recursos Unity

- **Pontos já limpos (`✅`):** `RemoteSpeaker._streamClip`, `RadioSquelchPlayer._dummyClip`, RNNoise `_rnState`, props 3D do R-12 devolvidos ao `AssetPoolObject.ReturnToPool`, `TrlTheme._laserSprite` (singleton estático), `SftSettingsModalView` destruído ao fechar, eventos `OnTakeEvent`/`OnRemoveEvent` e `sceneLoaded` pareados.
- **`AUD-04-03` 🟡 — Pontos pontuais a melhorar:**
  - `Audio/MicrophoneCapturer.cs:143-160` (`✅`): `StopCapture()` não zera `micClip = null`, retendo referência ao último `AudioClip` até a próxima captura.
  - `UI/MenuVoipHUD.cs:64-70, 96-105` (`✅`): cria 7 `Texture2D(1,1)` sem `OnDestroy()` correspondente.
  - `UI/InRaidVoipHUD.cs:96-100` (`✅`): se `LoadImage` falhar em `LoadPNG`, não destrói o `Texture2D` temporário.
  - `Network/SftNetwork.cs:549-576` (`✅`): instancia `new HttpClient()` + `new StringContent()` (sem `using`) e bloqueia com `.Result` em `Task.Run` a cada 10s no menu. **Proposta:** usar um único `static readonly HttpClient` compartilhado + `await`.

---

## 4. Encerramento de Fim de Raid

- **`AUD-04-04` 🟠 — Microfone e `captureThread` continuam rodando no Menu após sair da raid**
  - **Evidência (`✅`):** `GameSessionPatcher.cs:211-218` → `Core/VoipController.cs:590-610`.
  - **Detalhes:** `SetGameStateChannel(false)` não chama `capturer.StopCapture()`. Se o jogador não estiver conectado a um canal de menu, a thread de captura e o polling de 192 KB/frame continuam ativos indefinidamente no menu.
  - **Proposta:** Chamar `capturer.StopCapture()` em `SetGameStateChannel(false)` quando `MenuVoipHUD.ConnectedChannelId == null` (e reabrir automaticamente ao entrar em canal de menu ou na próxima raid).

- **`AUD-04-05` 🟡 — Fechamento de modal + blindagem de `_activeObservedCount` + reset de `BotVoiceBridge`**
  - `UI/SftSettingsModalView.cs:105` + `Core/VoipController.cs:590-610` (`✅`): chamar `SftSettingsModalView.ForceCloseImmediate()` em `SetGameStateChannel(false)` para não deixar o modal sobreposto à tela pós-raid.
  - `Radio/ObservedRadioHandController.cs:397, 412-418` (`🔶`): mover `UpdateActiveCounter()` para antes de `ReleaseProp()` (ou em `try/finally`) e adicionar `ResetStaticCounters()` em `GameWorldDisposePatch`, garantindo que exceções no `PoolManager` durante unload nunca travem `HasAnyActiveObservedRadio == true`.
  - `Audio/BotVoiceBridge.cs:12-18` (`✅`): adicionar `Reset()` no fim da raid para zerar `isSampling`/`samplingTimer`/`accumulatedPeakLevel`.

---

## 5. Propostas de Otimização de Lógica (Hot Paths)

| ID | Local (`✅` provado) | Problema Atual | Proposta Otimizada |
|---|---|---|---|
| **AUD-04-10** | `Audio/MicrophoneCapturer.cs:43, 227-251, 267-318` | (1) `micClip.GetData(micPollBuffer, ...)` copia **48.000 floats (192 KB)** todo frame (2x no wrap) para ler ~500 samples; (2) `BuildNoiseGateConfig()` aloca `new NoiseGateConfig` todo frame. | (1) Usar buffer de leitura menor (ex.: `4096` floats = 16 KB, em loop se necessário) + unificar o `lock (bufferLock)` em helper único; (2) só recriar `NoiseGateConfig` quando alguma config/canal mudar. |
| **AUD-04-11** | `Audio/RemoteSpeaker.cs:311-327, 485-486, 535, 553-737` | (1) `OnAudioFilterRead` lê `transform.position` e `audioSource.minDistance` na audio thread; (2) recalcula `dist/drive/clipCeil/cVol` dentro do loop de ~1024 samples; (3) calcula RMS em todos os speakers (só usado no `echoSpeaker`); (4) `Update()` chama `Camera.main` 2x e recalcula `RefreshRadioDspConfig()` todo frame. | (1) Cachear `_cachedSpeakerPos`/`_cachedMinDistance` em `Update()`; (2) fazer hoisting das constantes de DSP para fora do `for`; (3) calcular RMS apenas quando `MeasureOutputLevel == true` (`echoSpeaker`); (4) atualizar coeficientes do Bandpass só quando `LowCut`/`HighCut` mudar. |
| **AUD-04-12** | `Network/SftNetwork.cs:181, 484-485, 628-641, 685, 700-748` | (1) No Canal 0, busca `senderPlayer` **2 vezes** por pacote; (2) no Canal 3, aloca string `$"{profileId}_radio"` em todo pacote (50 Hz); (3) chama `SetEmergency2DMode`/`SetRadioProfile`/`SetVolume` todo pacote; (4) `OnReceiveRadioState` usa LINQ `FirstOrDefault`. | (1) Reutilizar `senderPlayer`; (2) manter um `Dictionary<string, RemoteSpeaker> _radioSpeakers` separado (zero string alloc); (3) configurar o speaker na criação/mudança de volume; (4) trocar LINQ por `foreach`. |
| **AUD-04-13** | `GameSessionPatcher.cs:104-112`, `WalkieTalkieHandController.cs:122-163, 285`, `UI/InRaidVoipHUD.cs:151, 175, 277` | (1) `ObservedRadioHandPosePatch` chama `GetComponent` todo frame para todos os `ObservedPlayer`s quando 1 usa rádio; (2) `WalkieTalkieHandController.Update` roda 3x `SmoothDamp` mesmo ocioso; (3) `InRaidVoipHUD` chama `GetComponent<RectTransform>()` 2x/frame e `FindObjectsOfType<MonoBehaviour>()` a cada 2s. | (1) Cache estático `Dictionary<ObservedPlayer, ObservedRadioHandController>`; (2) early-return em `Update()` quando ocioso e cachear `Camera.main` 1x; (3) cachear `_battleStanceRect` uma vez e buscar pelo tipo `BattleStancePanel`. |
| **AUD-04-14** | `Audio/AudioFilter.cs:248, 286` + `Audio/VoipProcessor.cs:85, 211` + `Core/VoipController.cs:374` | (1) `GetRMS` roda até 3x sobre o mesmo frame de áudio; (2) `VoipController.Update()` executa `GetType().Name.IndexOf("Hideout")` todo frame. | (1) Passar o RMS já calculado pelo `AudioFilter` ao `VoipProcessor`; (2) cachear `_isHideoutGameWorld` 1x ao entrar na raid. |

---

## Próximos Passos Sugeridos (por prioridade)

1. **Prioridade 1 (Correção imediata de bugs):** `AUD-04-01` (2D no Rádio/Espectador), `AUD-04-02` (persistência do Mixer `Alt+P`) e `AUD-04-15` (mic truncado).
2. **Prioridade 2 (Fim de Raid & RAM):** `AUD-04-04` (parar microfone no menu), `AUD-04-05` (fechar modal + blindar `_activeObservedCount` + reset `BotVoiceBridge`) e `AUD-04-03` (`micClip = null`, `MenuVoipHUD.OnDestroy`, `HttpClient` estático).
3. **Prioridade 3 (Limpeza de Código Morto):** `AUD-04-06` a `AUD-04-09` (remover `VoiceCalibrationHUD` legada, converter `PlayerVolumeMixerHUD` em store estático, limpar `_audioSource` morto e campos sem uso).
4. **Prioridade 4 (Otimizações de Hot Path):** `AUD-04-10` a `AUD-04-14` (reduzir cópia de 192 KB/frame no mic, hoisting no `RemoteSpeaker`, zero-alloc no `SftNetwork` e caches de `GetComponent`).
