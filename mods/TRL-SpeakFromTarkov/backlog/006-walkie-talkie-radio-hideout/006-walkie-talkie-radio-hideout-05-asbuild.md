# 006 — walkie-talkie-radio-hideout — As-Built (v1.10.3 — Rodada 18)

- **Mod:** `TRL-SpeakFromTarkov`
- **Target / Fork:** `mods/TRL-SpeakFromTarkov/modded-V4/`
- **Versão compilada:** `1.10.3` (`modded-V4/bin/Release/TRL-SpeakFromTarkov.dll`, 0 erros / 0 avisos)
- **Spec técnica:** [006-walkie-talkie-radio-hideout-02-spec-tech.md](./006-walkie-talkie-radio-hideout-02-spec-tech.md)
- **Data:** 2026-12-08

---

## Mudanças Aplicadas

| Arquivo | Resumo |
|---|---|
| `modded-V4/Radio/RadioEquipmentManager.cs` | Exposta constante única `WalkieTalkieBundlePath = "item_r12_walkie_talkie.bundle"`. |
| `modded-V4/Radio/WalkieTalkieVisualPatch.cs` | Alvo alterado de `PoolManagerClass.CreateItem` (ambíguo) para o método único `(ResourceKey, PoolManagerClass.PoolsCategory) -> GameObject` (`PoolManagerClass.cs:866`, `AP-03`). Removido `_trl_rotated_180`. Injetado `PreviewPivot` com `Icon.rotation = Quaternion.Euler(0, 195, 15)` (frente + 15° lateral + 15° diagonal, 0° vertical), `boundsScale = 0.92f` e `pivotPosition` calculado via `WeaponPreview.GetBounds` (`PA-01-02`, `PA-01-03`). |
| `modded-V4/GameSessionPatcher.cs` | Adicionado `TryEnablePatch(...)` (`AP-09`), `WalkieTalkieHandPosePatch` (`Player.VisualPass()`, `PA-03-01`), `ObservedRadioHandPosePatch` (`ObservedPlayer.ObservedVisualPass`, `ObservedPlayer.cs:1936`, 3ª pessoa FIKA), `LeftHandControllerNullItemPatch`, `RadioBlockFirePatch` (`FirearmController.SetTriggerPressed(bool)`, `Player.cs:13668`) e `RadioBlockAimPatch` (`FirearmController.SetAim(bool)`, `Player.cs:13711`). |
| `modded-V4/Network/SftRadioStatePacket.cs`, `modded-V4/Radio/ObservedRadioHandController.cs` | Novo pacote FIKA `SftRadioStatePacket` (`0=Stowed`, `1=Raised`, `2=Transmitting`) + controlador por `ObservedPlayer` que sincroniza `SetUseLeftHand(bool)`, exibe o modelo 3D do R-12 em `LeftPalm` (`OnTakeEvent`/`OnRemoveEvent` + fallback) e leva o rádio suavemente ao rosto em 3ª pessoa (2-Bone IK + `SmoothDamp`) durante TX. |
| `modded-V4/Radio/WalkieTalkieHandController.cs` | `PlayerAnimator.SetUseLeftHand(bool)` + eventos nativos `OnTakeEvent`/`OnRemoveEvent` (tocando `EUISoundType.BackpackClose` ao sacar e guardar o R-12 — `InventoryScreen.cs:136`) + 2-Bone Analytical IK (`LUpperarm → LForearm1 → LeftPalm`, `PA-03-02`), rotação aditiva do pulso, flexão dos 5 dedos (3 eixos cada), transição imediata (`CrossFade` de 150ms + `REMOVE_LEFT_HAND_SPEED = 3.0f`, `PA-06-01`), delta de pose de TX ao segurar PTT (`Arm Offset X/Y/Z`, `Wrist Rot X/Y/Z`, `Index Curl Z`), transição orgânica via `Mathf.SmoothDamp`, sync de estado FIKA e flag `IsLocalRadioInHand`. |
| `modded-V4/Core/VoipController.cs` | `IsShortcutHeld` tolerante a `Shift`/`Ctrl`; `Local Echo Loopback` multiplica `EchoVolume * RadioVolume` no rádio; `CapsLock` toque curto (`< 0.25s`) puxa/guarda o rádio na mão e segurar (`>= 0.25s`) **só transmite se o rádio já estiver na mão**; **acionar sprint guarda o rádio automaticamente** (encerra TX, toca `BackpackClose` e não re-saca ao parar de correr); `Ctrl + CapsLock` liga/desliga o rádio com meia-animação (`0.28s`) + clique mecânico; `Microphone Muted` (`Ctrl + M`) persistido no F12. |
| `modded-V4/Radio/RadioSquelchPlayer.cs` | Máquina de estados unificada (`BeginTransmission`/`EndTransmission`/`IsRadioTxOpen`), `PlayPowerClick(bool)` e suporte a portadora remota (`SetRemoteCarrierActive(bool)`): toca chiado de fundo Bandpass também quando outros jogadores transmitem no Canal 3 (além do TX local), zerando estado em `ResetState()`. |
| `modded-V4/Network/SftNetwork.cs` | Ativa `SetRemoteCarrierActive(true)` ao receber pacotes de áudio no Canal 3 e desativa (`false`) quando `_activeRadioSenders` esvazia por timeout (`0.35s`) ou em `StopSession()`. |
| `modded-V4/Audio/RemoteSpeaker.cs` | Cadeia DSP padrão de indústria (FMOD/Wwise, zero-alloc, pré-volume `PA-02-02`): Bandpass `380Hz–2.8kHz` → Compressor rápido `5:1` → Peaking Biquad `~1.35kHz` → Lo-Fi Decimation leve + Overdrive/Hard-Soft Clipping assimétrico → granulação RF acoplada à fala + **chiado de portadora Bandpass mixado diretamente na voz recebida no Canal 3** (ativo via `SetRemoteRadioKeyed(true)` mesmo em silêncio puro / pacotes Opus DTX de 1-2 bytes, sem descartar em `EnqueuePacket`, com sidechain ducking real da voz do remetente + sliders F12 `Low Cut`/`High Cut`/`Volume`) → ganho pós-DSP `RadioVolume`. |
| `modded-V4/VOIPPlugin.cs`, `TRL-SpeakFromTarkov.csproj`, `Properties/AssemblyInfo.cs` | Nova opção F12 `Block ADS & Fire While Holding Radio` (default `true`), defaults calibrados, `TX Talk Offset Wrist Rot X/Y/Z` + `TX Transition Smoothness (s)`, e bump sincronizado para `1.10.3` (`1.10.3.0`). |

---

## Checklist de Validação In-Game (`AP-06`)

- [x] Compila em Release com 0 erros e 0 avisos (`modded-V4/bin/Release/TRL-SpeakFromTarkov.dll`).
- [ ] Boot limpo no `LogOutput.log` (sem `AmbiguousMatchException`; `WalkieTalkiePreviewPivotPatch` e `GameWorldDisposePatch` habilitados; `[SFT] Mod carregado!` impresso).
- [ ] Ícone do R-12 no inventário/Mechanic carrega normalmente (sem spinner infinito).
- [ ] Tela de Inspecionar abre o R-12 de frente e centralizado.
- [ ] Em raid, segurar `CapsLock` (com R-12 no Special Slot) transmite áudio no Canal 3 + 0, toca squelch, e levanta a mão esquerda com o R-12 (inclusive mantendo áudio ao correr/recarregar e ocultando o prop se o EFT baixar a mão).
- [ ] Ciclo `raid 1 → extract/morte → raid 2` sem erros de pool ou estado preso.
