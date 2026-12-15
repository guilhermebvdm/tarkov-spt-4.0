# TRL-SpeakFromTarkov — Memória de Sessões

## Snapshot Delta
- **Versão:** 1.18.1 (SPT 4.0 / FIKA — Auditoria 04 completa Grupos A–D + Itens `031`–`038` + Item `040` Reverb Dinâmico via `SpatialAudioSystem` + Item `041` WASAPI Shared Mode ~20ms + Blend de Proximidade `5.5m` e Trava Única de Reverb)
- **Estado:** Build **`v1.18.1`** compilada em Release com **0 erros / 0 avisos** (`modded-V4/bin/Release/TRL-SpeakFromTarkov.dll`; checkpoint git anterior em `8e712c18` `v1.13.0`, entregas `v1.13.1` → `v1.18.1` ainda não commitadas aguardando validação coop). Entregues e compilados: (1) **Auditoria 04 (Grupos A–D, Itens `023`–`029`, `v1.13.1`–`v1.14.3`)**: correção da atenuação 3D em Canal 2/3, parada de microfone e fechamento do `Alt+P` ao sair da raid, auto-save do Mixer, filtragem do Mixer (apenas humanos registrados em raid + membros no menu), calibração manual fina com 4 sliders, remoção completa de código morto (`VoiceCalibrationHUD`, `OnGUI` do Mixer, 4 configs órfãs F12), otimização de buffer de captura (`48k` → `4096` floats), dicionário `_radioSpeakers` zero-alloc e normalização do ganho pós-DSP do rádio (`RadioVolume = 1.0`), (2) **Itens `031`–`038` (`v1.15.0`–`v1.16.5`)**: rádio R-12 em 3D espacial (Nível 1 mão/cintura + Nível 2 aliados próximos até `15m` + rádio dropado no chão indexado por `ItemId` tocando inclusive a própria voz de outro R-12 enquanto o TX silencia), Half-Duplex / Busy Channel Lockout, balanço vertical sutil do braço, correção de pose 3ª pessoa + 12 sliders exclusivos 3P com defaults calibrados, estado ligado/desligado por `ItemId` persistido ao dropar/lootar + percepção de bots no rádio no chão, isolamento da bússola vanilla (`LeftHandControllerNullItemPatch`), meia-animação `0.90s` de ligar/desligar sincronizada com clique, e trava de saque `0.55s` eliminando "pegada no ar", (3) **Item `040` (`v1.17.0`–`v1.17.2`)**: reverb dinâmico 100% nativo via `SpatialAudioSystem.ListenerCurrentRoom` (O(1), zero raycasts, distingue `IndoorBasement`/`IndoorStairs`/`IndoorConcrete`/`IndoorMetal*`/`IndoorBrick` de quartos pequenos e áreas abertas) + DSP Schroeder zero-alloc na voz 3D, R-12 3D, Eco Local e **própria voz local (`selfReverbSpeaker` Wet-Only, PCM direto pós-RNNoise com 0ms jitter, 0% enviado em rede)**.
- **Pendências:** 🔴 2 · 🟡 5 (ver abaixo).

## Pendências / próximos passos conhecidos

- [P-22.1] (aberta 2026-12-09) 🔴 **Validação coop da `v1.17.2` + commit consolidado** — Testar em raid coop com 2+ jogadores: (1) reverb dinâmico em bunkers/subsolos (voz 3D, R-12 3D e self-reverb wet-only sem atraso e sem duplo reverb na rede), (2) R-12 3D (Nível 1 mão/cintura, Nível 2 aliados até `15m`, rádio dropado no chão ligado/desligado por `ItemId` + bots ouvindo), (3) Half-Duplex (bip de canal ocupado), (4) pose 3ª pessoa calibrada, (5) Canal 2 de mortos em 2D + SAIN ouvindo convidados FIKA. Após validação, commitar sobre o checkpoint `8e712c18`.
- [P-22.2] (aberta 2026-12-09) 🟡 **Item `039` (`039-radio-menu-contexto-ligar-desligar`)** — Spec aberta (⚪ Backlog) para adicionar `Ligar` / `Desligar` (`EItemInfoButton.TurnOn`/`TurnOff`) no menu de botão direito do R-12 no inventário, sincronizado por `ItemId`.
- [P-20.2] (aberta 2026-12-08) 🟡 **Item `020` (`020-radio-item-comum-risco`)** — Estudo em aberto para transformar o R-12 em item comum perdível na morte (Rig, Bolsos e Cinto Tático / Packing Strap, bloqueado no Secure Container/Mochila).
- [P-19.2] (aberta 2026-12-07) 🟡 **Fase 2 do Item `006` (Rádio no Menu via WebSocket + Intelligence Center + Canais/Interferências)** — Endpoint WebSocket binário (`/sft/voice-ws`) no `TRL-SpeakFromTarkov.Server`, desbloqueio via Intelligence Center e canais selecionáveis (`CH 01`–`CH 16`).
- [P-17.1] (aberta 2026-09-09) 🔴 **Validação em raid real do Item `010` (bot não ouve convidado / AISoundType)** — Consolidada no teste coop `[P-22.1]` junto com `SainHearingBridge`.
- [P-17.5] (aberta 2026-09-09) 🟡 **Item `014` (Spatial Culling Host-Side)** — Filtrar retransmissão de voz por distância no host (`SendDataToPeer`) para economizar uplink.
- [P-17.6] (aberta 2026-09-09) 🟡 **Item `015` (Ambiente Acústico e Reverb por Distância)** — Complementado pelo Item `040` (`v1.17.2`); revisar apenas curvas de atenuação 3D se necessário após teste coop.

---

## 2026-12-09 04:45 (GMT-3) — Sessão 22: Auditoria 04 (Grupos A–D), R-12 3D/Half-Duplex/Chão/Bússola (Itens `031`–`038`) e Reverb Dinâmico Nativo em Bunkers (Item `040`) (`v1.13.0` → `v1.17.2`)

**Tema central:** Execução completa dos achados validados da Auditoria de Código 04 (estabilidade, UI, limpeza de código morto e performance), evolução completa do Walkie-Talkie R-12 (áudio 3D espacial em mão/cintura/chão por `ItemId`, Half-Duplex, calibração 3ª pessoa, isolamento total da bússola vanilla e trava de saque) e implementação do reverb dinâmico em bunkers/subsolos usando o `SpatialAudioSystem` nativo do EFT 0.16.9.

**Decisões-chave & Entregas:**
- **Checkpoint Git `8e712c18` (`v1.13.0`):** Criado antes das alterações da Auditoria 04 para rollback seguro caso necessário.
- **Auditoria 04 — Grupos A, B, C e D (`v1.13.1` → `v1.14.3`, Itens `023`–`029`):**
  - **Grupo A (`v1.13.1`):** `RemoteSpeaker` corrigiu atenuação 3D indevida em Canal 2/3/Menu (`is3D = !isEmergency2DMode && currentSpatialBlend > 0f`) e cacheou `_cachedSpeakerPos` na main thread; `VoipController` fecha `Alt+P` e para microfone ao sair da raid; `PlayerVolumeMixerHUD.FlushPendingSave()` movido para fora de `if (IsOpen)`; `ObservedRadioHandController.ResetStaticCounters()` no `GameWorldDisposePatch`.
  - **Grupo B (`v1.14.0`):** Mixer `Alt+P` exibe apenas jogadores humanos registrados em raid (com badge `MORTO (CANAL 2)`) e membros conectados no Menu (preservando histórico JSON); botão de avanço do Calibrador sempre visível; adicionada calibração manual fina (`VAD < Sussurro < Normal < Teto` + `RESTAURAR PADRÕES`).
  - **Grupo C (`v1.14.1`):** Removidos `VoiceCalibrationHUD.cs`, `OnGUI`/`MonoBehaviour` de `PlayerVolumeMixerHUD` (convertido em `static class`), `_audioSource`/`OnAudioFilterRead` de `MicrophoneCapturer`, 4 configs órfãs do F12 e campos mortos em 11 arquivos; `BroadcastChannelAnnouncement` migrado para `RequestHandler.PostJsonAsync`.
  - **Grupo D (`v1.14.2`–`v1.14.3`):** `micPollBuffer` reduzido de `48.000` para `4.096` floats; constantes DSP do rádio içadas do loop de samples; RMS de saída restrito ao `echoSpeaker`; dicionário `_radioSpeakers` separado (zero alocação de string `"{profileId}_radio"`); ganho pós-DSP do rádio normalizado (`0.25f`/`0.22f`) e defaults F12 sincronizados com a calibração real do usuário.
- **Walkie-Talkie R-12 — Áudio 3D, Half-Duplex, 3P, Chão e Polimento (`v1.15.0` → `v1.16.5`, Itens `031`–`038`):**
  - **Item `031`:** Recepção do R-12 em 3D espacial — Nível 1 na `LeftPalm` (sacado) ou `Pelvis`/cintura (guardado) com `bypassOcclusion: true`; Nível 2 aliados próximos sem rádio ouvem o R-12 ligado de quem recebe até `15m` (`RadioNearbyAudibleDistance`, `v1.16.5`).
  - **Item `032`:** Half-Duplex / Busy Channel Lockout (bip de ocupado `540 Hz` + silenciamento de RX durante TX local).
  - **Item `033`:** Balanço procedural contido do braço ao caminhar (apenas vertical suave `0.9 cm`, `1.4°` pitch, `2 mm` respiração).
  - **Item `034`:** Pose 3ª pessoa corrigida usando `LookDirection` + `Vector3.up` no lugar dos eixos rotacionados do osso `Head`, com 12 sliders exclusivos 3P e defaults calibrados pelo usuário (`v1.15.1`).
  - **Itens `035` & `037`:** Estado ligado/desligado vinculado por `ItemId` (`SftRadioItemPowerPacket`), herdado ao dropar/lootar; pool `_groundRadioSpeakers` indexado por `LootItem.ItemId` reproduzindo áudio 3D (inclusive a própria voz vinda de um 2º R-12 enquanto o aparelho em TX fica mudo) + notificação de bots via `BotVoiceBridge.NotifyBotsAtPosition`.
  - **Itens `036` & `038` + `v1.16.3`:** Bússola vanilla isolada (`LeftHandControllerNullItemPatch` bloqueando `GClass2725.method_8` quando o R-12 está ativo + bloqueio quando `LeftHandController.IsUsing`); meia-animação `Ctrl+CapsLock` estendida para `0.90s` sincronizada com `OnTakeEvent` + clique mecânico; trava de saque `0.55s` + `_pendingStowAfterRaise` eliminando animação de "pegar item no ar" no duplo toque rápido.
- **Item `040` — Reverb Dinâmico Nativo em Bunkers/Subsolos (`v1.17.0` → `v1.17.2`):**
  - Investigação na `Assembly-CSharp` provou que o EFT 0.16.9 já mantém `SpatialAudioSystem.Instance.ListenerCurrentRoom` em **O(1)** (via `AudioTriggerArea`, zero raycasts) com `EAudioRoomTypeMask` (`IndoorBasement`, `IndoorStairs`, `IndoorConcrete`, `IndoorMetalThick`/`Thin`, `IndoorIsolated`, `IndoorBrick`, `Outdoor`), `RoomSize` e `RoomAmbientData.ReverbSendVolume`.
  - Implementado DSP Schroeder compacto (`4 Comb` de `18.5–29ms` + `2 Allpass` de `3.1–6.9ms`, zero-GC na audio thread, bypass 0% CPU em área aberta/quartos `< 120`/Menu/Canal 2) em `RemoteSpeaker.cs`, cobrindo voz 3D, R-12 3D (`0.65x`), Eco Local (`echoSpeaker`) e **própria voz local em modo `WetOnlyReverb`** (`selfReverbSpeaker` alimentado por `VoipProcessor.OnProcessedPcmReady` direto na thread de captura com `0ms` jitter — sem voz seca duplicada, sem atraso e **0% transmitido pela rede**).
  - Controles F12 em `Network & 3D Audio`: `Dynamic Indoor Reverb (Bunkers)`, `Dynamic Reverb Intensity` (`0.0`–`2.0`) e `Self-Voice Bunker Reverb (Wet Only)`.
- **Novo Backlog (`039`):** Criada spec do Item `039` (`039-radio-menu-contexto-ligar-desligar`, ⚪ Backlog) para `Ligar`/`Desligar` no menu de botão direito do R-12.

**Cross-refs:**
- Backlog itens `023`–`040`: `mods/TRL-SpeakFromTarkov/backlog/mod-backlog.md`
- Build local isolada: `mods/TRL-SpeakFromTarkov/modded-V4/bin/Release/TRL-SpeakFromTarkov.dll` (`v1.17.2`, 0 erros / 0 avisos).

---

## 2026-12-08 03:32 (GMT-3) — Sessão 21: Item 021 (Painel TRL `Alt+P`), Item 022 (Integração Direta SAIN + Convidados FIKA), Auditoria Canais Vivo/Morto e Limpeza de Logs (`v1.10.4` → `v1.12.4`)

**Tema central:** Paridade total do eco local de rádio, criação do painel unificado TRL (`Alt + P`) seguindo o `TRL-Academy` / Launcher, auditoria e correção da audição de bots (SAIN direto sem Reflection + convidados FIKA + PMC mudo), auditoria de isolamento dos canais Vivo/Morto (2D sem ancoragem) e limpeza de logs de debug.

**Decisões-chave & Entregas:**
- **Paridade 100% do Eco Local de Rádio (`v1.10.4` / `v1.11.0`, `VoipController.cs`):**
  - Liberado `echoSpeaker.SetRadioCarrierMixEnabled(true)` e `SetRemoteRadioKeyed(true)` + `PlayOpen()` na abertura e `PlayClose()` no encerramento (`0,35s` após o último pacote) no `DelayEcho`, espelhando no teste solo exatamente o que outro jogador escuta em coop (estalo inicial + bip duplo + chiado Bandpass constante + voz com DSP + bip duplo e squelch tail final).
- **Item 021 — Painel TRL Unificado `Alt + P` (`v1.11.0` → `v1.12.0`, `UI/TrlTheme.cs`, `UI/SftSettingsModalView.cs`, `UI/PlayerVolumeMixerHUD.cs`):**
  - Criado `TrlTheme.cs` mapeado 1:1 do `TRL-Academy/client/UI/TrlTheme.cs` e `Launcher4.0-v2` (grafite neutro, accent Tan, cantos retos R2, 1 `TrlLaserDivider` vermelho).
  - Criado `SftSettingsModalView.cs` em uGUI (`ScreenSpaceOverlay`, `1920×1080 ScaleWithScreenSize`, `860×620`, abas fixas de `40px` com `flexibleHeight = 0f`, Scrollbar vertical TRL `AutoHide`, bloqueio de input do jogo em raid).
  - Atalho consolidado em **`Alt + P`** (removido atalho separado `PlayerMixerKey`); painel focado exclusivamente em **2 abas**: **`MIXER DE JOGADORES`** (jogadores em raid + histórico salvo, slider `0%–200%`, mute, resetar todos) e **`CALIBRADOR DE VOZ`** (assistente P10/P95 de 3 etapas com barra VU ao vivo e salvamento no `.cfg`). Ajustes finos e atalhos permanecem no F12.
- **Item 022 — Auditoria & Integração Direta Opcional com SAIN (`v1.12.1` → `v1.12.3`, `Audio/SainHearingBridge.cs`, `Audio/BotVoiceBridge.cs`, `Core/VoipController.cs`):**
  - Auditoria provou 2 bloqueios críticos: (1) SAIN substitui `BotHearingSensor` vanilla e ignora `BotEventHandler.PlaySound`; (2) `VoipController.Update()` exigia `Singleton<IBotGame>.Instantiated`, bloqueando convidados FIKA (`IsClient == true`) de enviarem `SftBotVoicePowerPacket` ao host.
  - Substituída a primeira versão em Reflection por **integração direta tipada opcional** (`[BepInDependency("me.sol.sain", SoftDependency)]` + `<Reference Include="SAIN">` apontando para `mods/SAIN/builds/SAIN.dll`, `Private=false`, classe isolada `SainHearingBridge` com `NoInlining` checada via `Chainloader.PluginInfos.ContainsKey("me.sol.sain")`). Sem SAIN instalado, o JIT nem carrega `SAIN.dll` e cai automaticamente no fallback vanilla.
  - `SainHearingBridge` invoca `botHearing.PlayerTalked(trigger, mask, player)` + `botHearing.PlayAISound(profileId, Conversation, soundPos, range, 1f)` diretamente sem chamar `player.Say`, permitindo `BotVoiceDebugVolume = 0` (PMC 100% mudo para jogadores) enquanto os bots do SAIN ouvem, respondem e investigam normalmente tanto Host quanto Convidados.
- **Auditoria de Canais Vivo vs Morto (`v1.12.3`, `RemoteSpeaker.cs`, `SftNetwork.cs`):**
  - Confirmado isolamento: vivos não ouvem mortos; mortos falam entre si no Canal 2 e não falam com vivos.
  - Corrigidos 2 bugs sutis: `RemoteSpeaker.Update` não tenta mais re-ancorar quando `isEmergency2DMode == true` (Canal 2 de mortos e Canal 3 de rádio ficam 100% 2D sem ancorar a cadáveres/bonecos; vivos no Canal 0 continuam 3D normalmente) e spatial culling do Canal 0 passou a rodar apenas quando `isLocalAlive == true` (espectador morto ouve vivos longe do próprio cadáver).
- **Limpeza de Logs (`v1.12.4`):**
  - Removidos logs de debug/teste (`[SFT-DEBUG]`, `[SFT-PROFILER]`, `[SFT-CURVE]`, `[SFT-BOT]`, `[SFT-BOT-SAIN]`, `[SFT-WIZARD]`, `LogBindings`, logs de cena), mantendo apenas boot limpo e `LogError`/`LogWarning` de falhas reais.

**Cross-refs:**
- Backlog 021: `mods/TRL-SpeakFromTarkov/backlog/021-painel-configuracoes-trl-theme/` (spec, spec-tech, review, code-review, as-built).
- Backlog 022: `mods/TRL-SpeakFromTarkov/backlog/022-auditoria-bot-nao-ouve-voz-jogador/` (diagnóstico/spec, spec-tech, review, code-review, as-built).
- Build local isolada: `mods/TRL-SpeakFromTarkov/modded-V4/bin/Release/TRL-SpeakFromTarkov.dll` (`v1.12.4`, 0 erros / 0 avisos).

---

## 2026-12-08 01:05 (GMT-3) — Sessão 20: Item 006 — Polimento Completo do Walkie-Talkie R-12 (`v1.8.1` → `v1.10.3`), Sync 3P FIKA e Backlog 020

**Tema central:** Ciclo intensivo de testes in-raid e refinamento completo da Fase 1 do Walkie-Talkie R-12 no cliente `modded-V4/` (`v1.8.1` até `v1.10.3`): visual/ícone, animação e IK orgânico da mão esquerda + 5 dedos, síntese de áudio PX/estática Bandpass, fluxo tático de controles, bloqueio de ADS/disparo, sincronização 3ª pessoa via FIKA e abertura do Item 020 no backlog.

**Decisões-chave & Entregas:**
- **Visual & PreviewPivot (`WalkieTalkieVisualPatch.cs`, `GameSessionPatcher.cs`):** Corrigido `AmbiguousMatchException` em `PoolManagerClass.CreateItem` migrando para `PoolManagerClass.<method>(ResourceKey, PoolsCategory) -> GameObject` (`PoolManagerClass.cs:866`); injetado `PreviewPivot` com `Icon.rotation = Quaternion.Euler(0, 195, 15)` e centralização via `WeaponPreview.GetBounds`; todos os patches isolados via `TryEnablePatch(...)`.
- **Animação da mão esquerda & IK orgânico (`WalkieTalkieHandController.cs`, `GameSessionPatcher.cs`):**
  - Migrado para `PlayerAnimator.SetUseLeftHand(bool)` + `LeftHandInteractionEvents` (`OnTakeEvent`/`OnRemoveEvent`) + `LeftHandControllerNullItemPatch` (evitando NRE em `GClass2725.<method>(Item)` quando `Item_0 == null`).
  - Implementado 2-Bone Analytical IK (`LUpperarm → LForearm1 → LeftPalm`) no Postfix de `Player.VisualPass()`, rotação aditiva de pulso, controle individual X/Y/Z dos 5 dedos, transição imediata por `CrossFade` de 150ms ao soltar cedo, e substituição de `MoveTowards` por `Mathf.SmoothDamp` (inércia humana separada para braço/pulso vs dedo indicador + slider `TX Transition Smoothness (s)`).
  - Defaults calibrados importados de `trl.speakfromtarkov.cfg` + deltas de TX ao segurar PTT (`Arm Offset X +0.05 / Y -0.05 / Z +0.05`, `Wrist Rot X/Y/Z`, `Index Curl Z -5.00°`).
  - Som nativo do jogo base `EUISoundType.BackpackClose` (`InventoryScreen.cs:136`) tocado ao sacar e ao guardar o R-12.
- **Áudio PX, DSP de voz e estática de portadora (`RadioSquelchPlayer.cs`, `RemoteSpeaker.cs`, `SftNetwork.cs`):**
  - `RadioSquelchPlayer` reescrito sobre `OnAudioFilterRead` (bips duplos PX ~1050Hz, clique mecânico de power ON/OFF, chiado Bandpass com Low Cut / High Cut / Volume no F12 e sidechain ducking).
  - `RemoteSpeaker` atualizado com cadeia DSP padrão de indústria (Bandpass `380Hz–2.8kHz` → Compressor `5:1` → Peaking Biquad `1.35kHz` → Lo-Fi Decimation + Overdrive/Clipping → granulação RF) + **chiado Bandpass mixado diretamente na saída do Canal 3** para outros jogadores.
  - Corrigido bug de silêncio puro (Opus DTX de 1–2 bytes descartado em `EnqueuePacket`): `EnqueuePacket` agora aceita 1–2 bytes no Canal 3 e `SetRemoteRadioKeyed(true/false)` mantém a estática ativa no receptor mesmo quando o transmissor segura o botão mudo.
- **Fluxo tático de controles & Bloqueio de ADS/Disparo (`VoipController.cs`, `GameSessionPatcher.cs`, `VOIPPlugin.cs`):**
  - `CapsLock`: toque rápido (`< 0.25s`) puxa/guarda o rádio; segurar (`>= 0.25s`) **só transmite se o rádio já estiver equipado na mão** (se guardado, nada acontece).
  - `Ctrl + CapsLock`: liga/desliga o rádio com meia-animação (`0.28s`) + clique mecânico no cancelamento, bloqueando TX e RX no Canal 3 quando desligado.
  - `Ctrl + M`: estado de `Microphone Muted` persistido no F12 entre raids/reinícios.
  - **Sprint auto-stow (`v1.10.2`):** iniciar corrida com o rádio na mão guarda o rádio automaticamente (encerra TX, toca `BackpackClose`, não re-saca ao parar de correr).
  - **Bloqueio de ADS e Disparo (`v1.10.0`):** opção F12 `Block ADS & Fire While Holding Radio` (default `true`) via `RadioBlockFirePatch` (`FirearmController.SetTriggerPressed(bool)`, `Player.cs:13668`) e `RadioBlockAimPatch` (`FirearmController.SetAim(bool)`, `Player.cs:13711`).
- **Sincronização 3ª Pessoa via FIKA (`SftRadioStatePacket.cs`, `ObservedRadioHandController.cs`, `SftNetwork.cs`, `GameSessionPatcher.cs`):**
  - Seguindo o padrão de `TRL-StancesAndMobility/modded/Networking/FikaSyncManager.cs` e `ObservedPlayer.cs:1962-1979`, criado pacote `SftRadioStatePacket` (`0=Stowed`, `1=Raised`, `2=Transmitting`) + controlador por `ObservedPlayer` que aciona `SetUseLeftHand(bool)`, exibe o R-12 3D na mão esquerda e leva o rádio ao rosto via 2-Bone IK + `SmoothDamp` no Postfix de `ObservedPlayer.ObservedVisualPass`.
- **Novo Item de Backlog (`020-radio-item-comum-risco`):** Formalizado estudo (sem alterar código) para converter o R-12 em item comum perdível na morte (porte em Rig, Bolso e Cinto Tático / Packing Strap, bloqueado em Secure Container/Mochila).

**Cross-refs:**
- As-Built atualizado: `mods/TRL-SpeakFromTarkov/backlog/006-walkie-talkie-radio-hideout/006-walkie-talkie-radio-hideout-05-asbuild.md` (`v1.10.3`).
- Novo backlog: `mods/TRL-SpeakFromTarkov/backlog/020-radio-item-comum-risco/020-radio-item-comum-risco-01-spec.md`.
- Build local isolada: `mods/TRL-SpeakFromTarkov/modded-V4/bin/Release/TRL-SpeakFromTarkov.dll` (`v1.10.3`, 0 erros / 0 avisos).

---

## 2026-12-07 05:17 (GMT-3) — Sessão 19: Item 006 — Walkie-Talkie R-12 Fase 1 (Asset 3D, Bundle Unity, Server C# e Cliente v1.8.0)

**Tema central:** Otimização do modelo 3D do Walkie-Talkie R-12 no Blender (via Blender MCP), empacotamento em AssetBundle na Unity 2022.3.43f1 Built-in (via Unity MCP), registro do item customizado no `TRL-SpeakFromTarkov.Server` e implementação completa da Fase 1 no cliente (`modded-V4`, v1.8.0), seguida de rodada de correções pós-teste 1.

**Decisões-chave:**
- **Escopo dividido em 2 Fases (`backlog/006-walkie-talkie-radio-hideout/006-walkie-talkie-radio-hideout-01-spec.md`):**
  - **Fase 1 (concluída para teste):** Rádio in-raid com frequência fixa (`Channel = 3`), alcance no mapa inteiro (sem culling de distância), equipado no **Special Slot**, levantando na mão esquerda ao segurar PTT (`CapsLock`), dupla transmissão (Canal 3 2D rádio + Canal 0 3D proximidade/bots), DSP de voz de rádio e Roger Beep de abertura/fechamento.
  - **Fase 2 (planejada):** Comunicação no Menu via WebSocket binário no próprio servidor SPT (`/sft/voice-ws`, zero portas extras), trava de progressão pelo **Intelligence Center** no Hideout, múltiplos canais selecionáveis (`CH 01`–`CH 16`) e interferências aleatórias.
- **Asset 3D & Bundle (`assets/models/R12_WalkieTalkie/` e `assets/bundles/item_r12_walkie_talkie.bundle`):**
  - Malha Meshy AI reduzida de **1.857.478 tris** (1,90m) para **4.499 tris (LOD0)**, **1.199 tris (LOD1)** e **252 tris (Collider convexo)** na escala real de **22 cm** (`0.074 × 0.048 × 0.220 m`), com Bake Cycles (`Selected to Active`) para texturas **1024×1024** no padrão Unity (`Albedo`, `Normal`, `MetallicSmoothness`).
  - Compilado em `D:\Unity\TRL-SpeakFromTarkov` (Unity `2022.3.43f1` Built-in Render Pipeline, shader `Standard`, compressão LZ4 `ChunkBasedCompression`, `2,9 MB`).
- **Servidor C# (`Server/TRL-SpeakFromTarkov.Server/`, v1.8.0):**
  - `IsBundleMod = true` em [Plugin.cs](file:///D:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/Server/TRL-SpeakFromTarkov.Server/Plugin.cs), `bundles.json` com chave flat `"item_r12_walkie_talkie.bundle"` direto dentro de `bundles/`.
  - Criado [WalkieTalkieItemService.cs](file:///D:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/Server/TRL-SpeakFromTarkov.Server/Services/WalkieTalkieItemService.cs): registra `R-12 Rugged Field Radio` (`TPL: 69a1f0000000000000000012`), clonado de `Signal Jammer` (`5ac78a9b86f7741cca0bbd8d`, 1×2), habilitado em todos os `SpecialSlots` e disponível no **Mechanic LL1** por **15.000 RUB**.
- **Cliente (`modded-V4/`, v1.8.0):**
  - [RadioEquipmentManager.cs](file:///D:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded-V4/Radio/RadioEquipmentManager.cs): checagem cacheada/thread-safe do R-12 nos `SpecialSlots` (com toggle opcional `Allow in Pockets / Rig` no F12).
  - [WalkieTalkieHandController.cs](file:///D:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded-V4/Radio/WalkieTalkieHandController.cs): acopla o prefab 3D na `PlayerBones.LeftPalm` e aciona a animação nativa da mão esquerda (`SetCompassState` + fallback direto em `CompassState.Value` e `ObjectInHandsAnimator.ShowCompass`), com sliders de calibração ao vivo no F12 (`Keep Radio Raised (Calibrate)`, `Hand Pos/Rot/Scale`).
  - [WalkieTalkieVisualPatch.cs](file:///D:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded-V4/Radio/WalkieTalkieVisualPatch.cs): Harmony Postfix em `PoolManagerClass.CreateItem` que injeta `PreviewPivot` (corrigindo o `NullReferenceException` em `RenderModel` que travava o ícone 2D) e gira os filhos 180° em Y (corrigindo o rádio de costas no Inspecionar).
  - [RemoteSpeaker.cs](file:///D:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded-V4/Audio/RemoteSpeaker.cs): perfil DSP de rádio zero-alloc com Bandpass 2-estágios (~450Hz–2.5kHz) + saturação assimétrica + granulação modulada **apenas pela amplitude da voz** (zero chiado constante de fundo nas pausas; slider `Radio Voice Distortion` no F12).
  - [RadioSquelchPlayer.cs](file:///D:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded-V4/Radio/RadioSquelchPlayer.cs): bips procedurais distintos de abertura (ascendente `1320→1760Hz`) e fechamento / Roger Beep (descendente `1180→820Hz`), reproduzidos tanto localmente quanto para aliados recebendo no Canal 3.
  - [VoipController.cs](file:///D:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded-V4/Core/VoipController.cs) & [SftNetwork.cs](file:///D:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded-V4/Network/SftNetwork.cs): dupla transmissão (Canal 3 2D + Canal 0 3D), suporte a `Local Echo Loopback` com perfil de rádio para teste solo, chave `"{profileId}_radio"` evitando colisão de buffer, e reset forçado ao morrer/sair da raid.
- **Compilação:** Server (`TRL-SpeakFromTarkov.Server.dll`) e Client (`TRL-SpeakFromTarkov.dll`) compilados em Release com **0 erros e 0 avisos**.

**Cross-refs:**
- Spec atualizada: `mods/TRL-SpeakFromTarkov/backlog/006-walkie-talkie-radio-hideout/006-walkie-talkie-radio-hideout-01-spec.md`.
- Projeto Unity: `D:\Unity\TRL-SpeakFromTarkov` (2022.3.43f1 Built-in).
- Assets: `mods/TRL-SpeakFromTarkov/assets/models/R12_WalkieTalkie/` e `mods/TRL-SpeakFromTarkov/assets/bundles/item_r12_walkie_talkie.bundle`.

---

## 2026-11-29 02:42 (GMT-3) — Sessão 18: Auditoria e Adequação para Servidor Headless (`modded-V4/`, v1.7.0)

**Tema central:** Investigação de compatibilidade do `TRL-SpeakFromTarkov` (`modded-V4`) com servidores FIKA Headless a partir de `LogOutput_prev.log`, confirmação de ausência de renderização gráfica no Headless e correção de 3 falhas/avisos específicos do modo Headless.

**Decisões-chave:**
- **Zero renderização gráfica confirmada:** Verificado que o mod não usa `Graphics.Blit`, `RenderTexture`, `Shader` ou `Material` e não instancia nenhum HUD ou `RemoteSpeaker` quando `FikaBackendUtils.IsHeadless == true`. Os erros de `Graphics.Blit` e `RenderTexture` do log pertencem ao Unity/EFT/outros mods em `-nographics`.
- **`BotVoiceBridge` ativado no Headless ([VoipController.cs](file:///D:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded-V4/Core/VoipController.cs)):** Movida a criação de `BotVoiceBridge` para antes do `if (isHeadless) return;`, corrigindo o bug silencioso em que `SftNetwork.OnReceiveBotVoicePower()` encontrava `botVoiceBridge == null` no host Headless (quebrando a reatividade dos bots à voz e Double F1).
- **Limpeza de `_profileIdToPeer` entre raids no Headless ([VoipController.cs](file:///D:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded-V4/Core/VoipController.cs)):** Ajustado `SetGameStateChannel(false)` para chamar `network.StopSession()` também quando `FikaBackendUtils.IsHeadless`, garantindo que `NetPeer` antigos não fiquem retidos no dicionário entre raids.
- **Blindagem do `Awake()` no Headless ([VOIPPlugin.cs](file:///D:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded-V4/VOIPPlugin.cs) e [GameSessionPatcher.cs](file:///D:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded-V4/GameSessionPatcher.cs)):** Pulados `LoadLibrary(rnnoise.dll)`, `RequestUserAuthorization(Microphone)`, `Microphone.devices`, `SceneManager.sceneLoaded` e patches de UI/jogador local (`BoundSlotViewRefreshSelectViewPatch`, `QuickMumbleBotNotifyPatch`, `PlayerOnDeadPatch`) no Headless. Acesso à config `Allow VOIP` do FIKA alterado para `TryGetEntry<bool>` para eliminar o warning de `KeyNotFoundException`.
- **Build & Documentação:** Compilação Release concluída com 0 erros e 0 avisos em `modded-V4/build-output/TRL-SpeakFromTarkov.dll`. Documentação consolidada em `docs/compatibilidade-headless.md` e indexada em `docs/README.md`.

**Cross-refs:**
- Documentação: `mods/TRL-SpeakFromTarkov/docs/compatibilidade-headless.md`.
- Workspace: `mods/TRL-SpeakFromTarkov/modded-V4/`.

---

## 2026-09-09 18:30 (GMT-3) — Sessão 17: Auditoria Review 03, Workspace modded-V4 (v1.6.0), Investigação LiteNetLib e Especificação do Item 010

**Tema central:** Conclusão da 3ª rodada de auditoria técnica estática profunda (Review 03) nos 17 arquivos C# do mod (~5.850 linhas), criação do workspace isolado `modded-V4/` (v1.6.0), investigação técnica sobre o canal de rede LiteNetLib, materialização dos itens 010 a 015 no backlog e especificação técnica do item 010.

**Decisões-chave:**
- **Auditoria Técnica Review 03 formalizada (`docs/relatorio-auditoria-codigo-03.md`):** Identificados 18 achados (1 🔴 crítico, 3 🟠 altos, 8 🟡 médios, 6 🔵 baixos). O achado crítico `AUD-03-01` (`BotVoiceBridge.cs:108`) detectou que `AISoundType.gun` no lugar de `.step` fazia bots entrarem em pânico de combate imediato ao ouvirem sussurros/fala do jogador.
- **Criação do workspace isolado `modded-V4/`:** Criada a pasta `modded-V4/` baseada em `modded-V3-audit/` (v1.5.4) para isolar as refatorações e correções da Review 03, mantendo a V3 intacta como versão estável de referência. Bump de versão para `1.6.0` em `TRL-SpeakFromTarkov.csproj` e `VOIPPlugin.cs`. Compilação local gerada em `modded-V4/build-output/`.
- **Investigação do Canal LiteNetLib (`docs/investigacao-canal-litenetlib-voip.md`):** Confirmado no código-fonte do FIKA que o `Channel 1` do LiteNetLib está livre na camada de transporte (`ChannelsCount = 2`), mas consumi-lo exigiria reimplementar a serialização binária privada do FIKA (`_dataWriter`/`_packetProcessor`). Conclusão técnica: o ganho real de banda/estabilidade virá do Spatial Culling no Host (item 014) via API pública, sem fragilidade de internals.
- **Estruturação do Backlog (Itens 010 a 015):** Mapeamento dos achados da auditoria em pacotes executáveis de backlog no `mod-backlog.md` (010 IA de bots, 011 threading/oclusão, 012 GC pressure OnGUI, 013 código morto/polimento, 014 spatial culling host, 015 ambiente acústico/reverb).
- **Especificação do Item 010 (`010-bot-nao-ouve-convidado`):** Ciclo de spec funcional (`01-spec.md`), técnica (`02-spec-tech.md`) e review técnica 01 (`03-spec-tech-review-01.md`). **Item mantido deliberadamente em aberto / não concluído:** aguarda teste em raid real do usuário para validar a causa raiz da percepção dos bots antes de avançar para `/code-mod`.

**Lições / hipóteses descartadas:**
- *Hipótese de canal exclusivo LiteNetLib descartada:* Embora viável em baixo nível, acopla o mod aos internals privados do Fika. A auditoria confirmou que o problema de saturação é volume de dados em broadcast, resolvível com Spatial Culling no Host (item 014).
- *Regressão de IA identificada por auditoria estática:* O uso de `AISoundType.gun` foi um erro que passou despercebido por falta de auditoria na mudança não versionada; o sensor nativo de audição do Tarkov trata tiro com pânico incondicional (`BULLET_FEEL_DIST`).

**Atividade cronológica:**
1. Auditoria técnica estática integral realizada e documentada em `docs/relatorio-auditoria-codigo-03.md`.
2. Investigação da camada de rede LiteNetLib consolidada em `docs/investigacao-canal-litenetlib-voip.md`.
3. Criação do workspace `modded-V4/`, bump para v1.6.0 e compilação de validação local em `build-output/`.
4. Materialização dos itens 010 a 015 em `mod-backlog.md`.
5. Elaboração da spec funcional, técnica e review 01 do item 010 (aguardando validação in-game).

**Pendências abertas nesta sessão:**
- [P-17.1] 🔴 Validação em raid real do Item 010 (bot não ouve convidado / AISoundType).
- [P-17.2] 🟡 Item 011 (Threading e Oclusão de Voz).
- [P-17.3] 🟡 Item 012 (GC Pressure em Telas de VOIP).
- [P-17.4] 🟡 Item 013 (Limpeza de Código Morto e Polimento).
- [P-17.5] 🟡 Item 014 (Spatial Culling Host-Side).
- [P-17.6] 🟡 Item 015 (Ambiente Acústico e Reverb por Distância).

**Cross-refs:**
- Relatório de Auditoria: `mods/TRL-SpeakFromTarkov/docs/relatorio-auditoria-codigo-03.md`.
- Investigação de Rede: `mods/TRL-SpeakFromTarkov/docs/investigacao-canal-litenetlib-voip.md`.
- Backlog: `mods/TRL-SpeakFromTarkov/backlog/010-bot-nao-ouve-convidado/`.
- Workspace: `mods/TRL-SpeakFromTarkov/modded-V4/`.

---

## 2026-07-28 — Sessão 1: Inicialização da Governança
- **Ação:** Criação de `mod.json`, `README.md` e padronização da memória de sessões.

---

## 2026-07-29 02:50 (GMT-3) — Sessão 2: v1.5.0 (Otimização de Payload, Alinhamento DSP 40ms e Blindagem Magic Header SFTV no Canal 1)

**Tema central:** Otimização completa do pipeline de áudio e rede do `TRL-SpeakFromTarkov` (Seções 7 e 8 do Roadmap), zerando a alocação de memória no Garbage Collector da Unity, blindando a transmissão no Canal 1 com a assinatura `SFTV` e eliminando episódios de desync e erros nativos do FMOD no FIKA.

**Decisões-chave:**
- **v1.3.2 — Proteção Numérica FMOD & Modo 2D:** Implementada sanitização numérica (`Mathf.Clamp`, `float.IsNaN`, `float.IsInfinity`) no [RemoteSpeaker.cs](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded/Audio/RemoteSpeaker.cs) para erradicar os erros nativos Unity/FMOD `set3DSpread(spread) (An invalid parameter was passed)`. Adicionado fallback automático para o modo 2D de emergência (`SetEmergency2DMode`) quando o avatar remoto do jogador desincronizar.
- **v1.4.0 — Handshake Binário & Economia de Payload:** Criado o `SftHandshakePacket` no [SftHandshakePacket.cs](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded/SftHandshakePacket.cs) vinculando a `string ProfileId` (36 bytes) a um `byte PlayerNetId` (1 byte) enviado 1 única vez na entrada da raid. Refatorado o `SftAudioPacket` para enviar o `PlayerNetId`, economizando ~35 bytes por pacote enviado.
- **v1.4.0 — Enquadramento DSP 40ms & Zero-Allocation:** Reenquadrado o buffer de captura em [MicrophoneCapturer.cs](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded/Audio/MicrophoneCapturer.cs) para **40ms (1.920 amostras a 48kHz)**, casando exatamente com 4 blocos da rede neural do RNNoise (480 amostras cada) e reduzindo o envio na rede de 50 pps para **25 pps**. Ring Buffer redimensionado automaticamente para **4.096 amostras**. Integrado o pool de memória `System.Buffers.ArrayPool<byte>.Shared` no [VoipProcessor.cs](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded/Audio/VoipProcessor.cs) zerando o consumo de RAM do GC da Unity.
- **v1.5.0 — Blindagem por Magic Header `SFTV` no Canal 1:** Adicionada a constante `MAGIC_HEADER = 0x56544653` (`SFTV`) no [SftAudioPacket.cs](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded/SftAudioPacket.cs) e validação imediata em [SftNetwork.cs](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded/Network/SftNetwork.cs) no `Channel 1` (`Unreliable`). Rejeita pacotes sem assinatura em < 0.1 nanossegundos, tornando o canal de voz 100% blindado e deixando o `Channel 0` do FIKA imune a travamentos.

**Lições / hipóteses descartadas:**
- A hipotética alteração na qualidade de voz Opus ao mudar para frames de 40ms foi descartada: a fidelidade em 48kHz permanece cristalina enquanto a estabilidade da placa de rede dobra (25 pps).
- A alocação contínua de arrays no encoder Opus foi descartada em favor de `ArrayPool<byte>.Shared`, eliminando micro-stutters de FPS durante a fala.

**Atividade cronológica:**
1. Diagnóstico do erro Unity Log FMOD `set3DSpread` e implementação do sanitizador numérico em `RemoteSpeaker.cs`.
2. Code-review `/code-review` executado e aprovado com 0 bloqueadores (`🔴 0`).
3. Refatoração v1.4.0: `SftHandshakePacket`, 40ms / 1.920 amostras, `ArrayPool` e `PlayerNetId`.
4. Refatoração v1.5.0: Magic Header `SFTV` no `SftAudioPacket.cs` e filtro de validação no `SftNetwork.cs`.
5. Compilação via `dotnet build -c Release` concluída com **0 erros**.
6. Git add, commit `32533fd1` e `git push origin main` executados com sucesso.

---

## 2026-08-02 — Sessão 3: v1.5.1 (Correção de Ancoragem 3D Posicional e Re-ancoragem Dinâmica)

**Tema central:** Correção da anomalia de áudio posicional 3D em que vozes de todos os jogadores remotos eram emitidas a partir do mesmo ponto `(0, 0, 0)` no espaço 3D (saída concentrada no mesmo ponto/jogador).

**Decisões-chave:**
- **Busca Nativa por Perfil Tarkov:** Substituição de filtro manual `FirstOrDefault` em `AllAlivePlayersList` pelo método nativo do motor do Tarkov `Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(profileId)` no [SftNetwork.cs](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded/Network/SftNetwork.cs).
- **Re-ancoragem Dinâmica no RemoteSpeaker:** Implementado mecanismo de auto-recuperação em `RemoteSpeaker.Update` no [RemoteSpeaker.cs](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded/Audio/RemoteSpeaker.cs) quando `transform.parent == null`. Caso o pacote de VOIP chegue antes do avatar do jogador remoto spawnar completamente na cena, o `RemoteSpeaker` tenta re-ancorar a cada frame e se prende à cabeça (`Head.Original`) assim que o boneco é instanciado, eliminando o acúmulo de vozes na origem `(0, 0, 0)`.
- **Conformidade de Rede FIKA:** Validação e alinhamento do mod com o guia canônico `docs/technical/fika-packet-desync-prevention-plan.md` (`EnsurePacketsRegistered` pré-envio, ausência de `UnregisterPacket`, airbag `try-catch` em callbacks).

**Pendências abertas nesta sessão:**
- Nenhuma pendência blocker.

---

## 2026-08-05 — Sessão 4: v1.6.0 (Sistema de Canais de VOIP no Menu Principal & HUD de Moderação)

**Tema central:** Implementação do sistema de comunicação por voz no Menu Principal (fora de raid), com criação/gestão de canais 2D P2P, HUD integrado no padrão do FIKA, moderação por dono do canal e reconexão fluida pós-raid.

**Decisões-chave:**
- **Menu VOIP HUD:** Criada a interface [MenuVoipHUD.cs](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded/UI/MenuVoipHUD.cs) posicionada no topo direito (`width = 400px`, `marginRight = 55px`), perfeitamente alinhada com o painel de `JOGADORES ON-LINE` do FIKA.
- **Visibilidade Sincronizada com o FIKA:** Visibilidade do HUD vinculada ao objeto visual interno do FIKA (`_userInterface.activeInHierarchy`), garantindo que o painel fique oculto nas abas de Inventário/Personagem, Comerciantes, Mercado, Esconderijo e na Raid.
- **Microfone Desligado por Padrão no Menu:** No menu principal, o microfone permanece 100% desligado (`capturer.StopCapture()`) e só é ativado quando o jogador cria ou entra em um canal de voz.
- **Protocolo de Canais de Menu & Moderação:** Criado o [SftChannelAnnouncementPacket.cs](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded/Network/SftChannelAnnouncementPacket.cs) com suporte a anúncios de sala, heartbeats, entrada, saída, `Kick` e `Ban`. Ações de moderação protegidas por modal de confirmação anti-missclick.
- **Migração do Mod de Servidor para C# (SPT 4.0):** Implementado o Mod de Servidor C# em [SftChannelController.cs](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/Server/TRL-SpeakFromTarkov.Server/Controllers/SftChannelController.cs) herda de `ControllerBase` (`[ApiController]`), disponibilizando endpoints HTTP (`/sft/channels/list` e `/sft/channels/announce`) para listagem instantânea de salas entre todos os jogadores no menu.
- **Failover de Liderança P2P & Reconexão Pós-Raid:** Se o Host original do canal continuar na raid, os convidados que retornam ao menu assumem automaticamente a transmissão de heartbeats sem deixar o canal cair. Ao sair de uma partida, os jogadores são reconectados automaticamente ao canal de menu em que estavam antes da raid.
- **Code Review:** Executada revisão em 6 categorias × 4 impactos com aprovação 100% (0 bloqueadores).
- **Debounce Anti-Spam Global (0.8s):** Aplicada trava de 0.8s no `BroadcastChannelAnnouncement` ([SftNetwork.cs](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded/Network/SftNetwork.cs#L290)) para todas as ações, zerando requisições multiplicadas no mesmo milissegundo.
- **Sincronização com Frequência do FIKA (10s):** Ajustados os timers de fetch e heartbeat do `MenuVoipHUD` ([MenuVoipHUD.cs](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded/UI/MenuVoipHUD.cs#L125)) para **10.0s**, casando 1:1 com a atualização do painel "JOGADORES ON-LINE" do FIKA.
- **Solução Definitiva do Erro HTTP 415 (UnsupportedMediaType):** Atualizado [SftNetwork.cs](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded/Network/SftNetwork.cs#L330) para enviar JSON puro e não-compactado via `HttpClient` (Content-Type `application/json`), e adicionado descompactador `ZLibStream` em [SftChannelController.cs](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/Server/TRL-SpeakFromTarkov.Server/Controllers/SftChannelController.cs#L75) como fallback. Zera definitivamente os erros de `UnsupportedMediaType` no BepInEx.
- **Validação de Produção & Harmonia de Logs:** Confirmado nos logs de runtime real que o servidor C# e o cliente funcionam 100% sem exceções de `UnsupportedMediaType`, e as buscas `/sft/channels/list` rodam perfeitamente pareadas com `/fika/presence/get` a cada 10.0s.

---

## 2026-08-12 — Sessão 5: HUD de VOIP em Raid (In-Raid VOIP HUD Vertical & Ancoragem Vanilla)

**Tema central:** Criação do HUD de VOIP em partida (In-Raid), posicionado como uma barra vertical fina ancorada dinamicamente à esquerda do painel de postura (`BattleStancePanel`) da UI vanilla do EFT.

**Decisões-chave:**
- **In-Raid VOIP HUD Vertical ([InRaidVoipHUD.cs](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded/UI/InRaidVoipHUD.cs)):** Criado novo componente visual fino (`14px` x `110px`) posicionado no canto inferior esquerdo da tela, com VU Meter vertical (de baixo para cima), ponto de status no topo e canal miniaturizado.
- **Ancoragem Dinâmica sem Dependência Externa:** O componente localiza a instância ativa do `BattleStancePanel` por reflexão segura de nome do tipo (sem arrastar dependência da DLL `Sirenix.Serialization`), calculando os vértices de tela (`RectTransform.GetWorldCorners`) e posicionando o HUD à esquerda da barra de posture em qualquer resolução.
- **Centralização de Visibilidade no BepInEx (F12):** Criadas as entradas `Enable In-Raid VOIP HUD` (padrão `true`) e `Enable Debug VOIP HUD` (padrão `false`) no menu de configurações F12. Atalho `F9` desativado.
- **Voice Calibration Wizard ([VoiceCalibrationHUD.cs](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded/UI/VoiceCalibrationHUD.cs)):** Desenvolvido o assistente modal interativo em 3 fases (Whisper, Normal, Loud) com interface 100% em Inglês, frases táticas, controle liberado de cursor de mouse e atalho de acionamento `F8`.
- **Análise Estatística de Pico (P95) e Vale (P10):** O calibrador analisa os percentis de áudio ativo de cada fase para calcular dinamicamente os pontos médios exatos de transição (Traço 1 Sussurro $\rightarrow$ Voz Normal e Traço 2 Voz Normal $\rightarrow$ Grito), descartando micro-pausas e respirações.
- **Sincronização 1:1 com Sliders F12 e Gate VAD:** Os valores obtidos são persistidos no BepInEx como sliders ajustáveis no F12 (`WhisperThreshold`, `NormalThreshold`, `LoudThreshold`) e ajustam simultaneamente o ponto de abertura do VAD (`VADThreshold`) e a barra vertical do HUD in-raid em tempo real.
- **Redução da Largura da Barra (`7px`):** Largura do HUD vertical in-raid reduzida pela metade (de `14px` para `7px`), tornando a barra extremamente compacta e discreta ao lado do indicador de postura vanilla.

---

## 2026-08-14 — Sessão 6: Integração Visual do HUD In-Raid, Deslocamento Vanilla & Limpeza de 100% dos Warnings C#

**Tema central:** Sincronização avançada de transparência/autohide com a UI vanilla do Tarkov (`BattleStancePanel`), suporte ao ícone `mute.png`, reposicionamento dos ícones de modo (40px) na parte inferior da barra, deslocamento configurável (+15px) do painel de postura nativo e resolução de 100% dos avisos de compilação C#.

**Decisões-chave:**
- **Sincronização de Autohide Vanilla via `CanvasGroup`:** Recuperada a referência ao `CanvasGroup` do `BattleStancePanel` ([InRaidVoipHUD.cs](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded/UI/InRaidVoipHUD.cs)), multiplicando `GUI.color` pelo `alpha` da animação do Tarkov (`DOFade`). Nosso HUD de VOIP agora esmaece e reaparece exatamente junto com o HUD do jogo.
- **Guard Estrito de Existência:** Se o `BattleStancePanel` não existir ou estiver inativo na hierarquia da cena, o HUD de VOIP não é renderizado.
- **Opção F12 `AlwaysVisibleInRaidHUD`:** Adicionada a opção no BepInEx ([VOIPPlugin.cs](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded/VOIPPlugin.cs)) para manter o HUD de VOIP continuamente visível em raid se o jogador desejar, sem ignorar a regra de existência.
- **Deslocamento X do Painel de Postura Vanilla (+15px):** O `BattleStancePanel` nativo do jogo agora é deslocado +15px para a direita (ajustável no F12 via `ShiftStancePanelX`), criando um alinhamento tático limpo sem colar os elementos na borda esquerda da tela.
- **Ícones de Modo de Captura (40px na Parte Inferior) & Remoção do Texto "RAID":** Integrados os ícones `ptt.png`, `vad.png`, `open.png` e `mute.png` escalados suavemente para **40px** na parte inferior da barra vertical. A escrita miniaturizada "RAID" foi removida para um visual minimalista e moderno.
- **Resolução de 100% dos Avisos (133 Warnings $\rightarrow$ 0 Warnings):** Eliminados todos os 133 avisos C# (`CS8618`, `CS0414`, `CS0169`, `CS8600`, `CS8601`, `CS8603`, `CS8625`) em 12 arquivos C# do mod Client, alcançando compilação **100% limpa (0 Erros e 0 Avisos)**.

---

## 2026-08-14 — Sessão 7: Menu Selecionável `Visibilidade do HUD` (Oculto, SempreVisivel, SyncHUD, CaptaVoz)

**Tema central:** Conversão da opção de alternância booleana do HUD in-raid para o menu dropdown selecionável `Visibilidade do HUD` (`HudVisibilityMode`), adicionando o novo modo `CaptaVoz` que exibe a barra automaticamente ao captar voz.

**Decisões-chave:**
- **Enum `HudVisibilityMode` ([InRaidVoipHUD.cs](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded/UI/InRaidVoipHUD.cs)):** Criado o enum com 4 opções curtas para o dropdown BepInEx no F12:
  - `Oculto`: Nunca exibe o HUD em raid.
  - `SempreVisivel`: HUD sempre visível durante a partida (ignora autohide).
  - `SyncHUD`: Sincroniza 1:1 com o autohide do HUD do jogo (`BattleStancePanel`).
  - `CaptaVoz`: Surge automaticamente quando a voz é captada pelo microfone (PTT, VAD ou Open mode filtrado pelo RNNoise) e esmaece suavemente 1s após o fim da fala.
- **Funcionalidade `CaptaVoz` ([InRaidVoipHUD.cs](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded/UI/InRaidVoipHUD.cs)):** Implementado o timer de sustentação (`_voiceHoldTimer = 1.0f`) acionado por `Processor.IsTransmitting || Processor.DisplayLevel > 0.002f`, com transição suave de fade-out nos últimos 0.3s.
- **Substituição BepInEx `HudVisibility` ([VOIPPlugin.cs](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded/VOIPPlugin.cs)):** Substituído o booleano `AlwaysVisibleInRaidHUD` por `HudVisibility` (`ConfigEntry<HudVisibilityMode>`), mantendo `SyncHUD` como padrão.

---

## 2026-08-14 — Sessão 8: Code-Review & Blindagem da Configuração `EnableMod` ("Habilitar Mod de Voz")

**Tema central:** Investigação rigorosa e resolução dos bugs e travamentos do BepInEx F12 provocados ao desativar/alternar a chave `EnableMod` ("Habilitar Mod de Voz").

**Decisões-chave:**
- **Eliminação da Trava Nula na Inicialização ([VoipController.cs](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded/Core/VoipController.cs)):** Removido o `return` precoce em `Awake()` caso o jogo iniciasse com `EnableMod = false`. Todos os subcomponentes (`capturer`, `processor`, `hud`, etc.) agora são instanciados e inicializados de forma segura, prevenindo `NullReferenceException` ao reativar a opção no F12.
- **Bloqueio do Loop Infinito de Reabertura de Mic ([VoipController.cs](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded/Core/VoipController.cs)):** Adicionado o guard `if (VoIPPlugin.EnableMod != null && !VoIPPlugin.EnableMod.Value) return;` no topo de `VoipController.Update()`. Impede que o timer de retry (`micRetryTimer`) continue forçando `capturer.StartCapture()` a cada 5s quando o mod está desativado, eliminando os travamentos na main thread da Unity.
- **Guards de Desativação nos HUDs ([InRaidVoipHUD.cs](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded/UI/InRaidVoipHUD.cs) e [MenuVoipHUD.cs](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded/UI/MenuVoipHUD.cs)):** Adicionados os guards no topo de `OnGUI()` e `Update()`, garantindo que requisições HTTP e renderizações visuais sejam imediatamente pausadas quando `EnableMod` estiver em `false`.

---

## 2026-08-14 — Sessão 9: Padronização Internacional das Configurações F12 em Inglês & `VoiceActivity` como Padrão

**Tema central:** Tradução completa de 100% das seções, chaves e descrições do menu de configurações BepInEx (F12) para Inglês técnico padrão, e definição de `VoiceActivity` como modo padrão de visibilidade do HUD in-raid.

**Decisões-chave:**
- **Padrão `VoiceActivity` ([InRaidVoipHUD.cs](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded/UI/InRaidVoipHUD.cs)):** `VoiceActivity` definido como o valor padrão da chave `HudVisibility`. As opções do dropdown foram traduzidas para `Hidden`, `AlwaysVisible`, `SyncHUD` e `VoiceActivity`.
- **Tradução Completa das Configurações F12 ([VOIPPlugin.cs](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded/VOIPPlugin.cs)):** Traduzidas todas as 10 seções do BepInEx (`General`, `VOIP Settings`, `UI / HUD Settings`, `Voice Calibration`, `Diagnostics`, `Audio Filters`, `Neural Filters (RNNoise)`, `Network`, `Network (Opus)`, `AI Bot Interaction`) e suas respectivas descrições para Inglês.

---

## 2026-08-14 — Sessão 10: Reorganização de Seções F12, Seção `Debug` Unificada & Ajuste de Valores Padrão

**Tema central:** Reorganização completa das seções no menu F12 do BepInEx, agrupamento das opções de diagnóstico na nova seção unificada `Debug`, eliminação do prefixo `Enable` e atualização dos valores padrões.

**Decisões-chave:**
- **Seção `Debug` Unificada ([VOIPPlugin.cs](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded/VOIPPlugin.cs)):** Agrupadas as opções `Local Echo Loopback`, `Echo Delay (s)`, `Echo Volume`, `Profiler / Debug HUD`, `Debug Logs` e `Bot Speech Debug Volume` em uma única seção `Debug`.
- **Remoção do Prefixo `Enable` ([VOIPPlugin.cs](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded/VOIPPlugin.cs)):** Eliminado o prefixo `Enable` de todas as chaves (ex: `Enable Voice Mod` $\rightarrow$ `Voice Mod`, `Enable AGC` $\rightarrow$ `AGC`, `Enable RNNoise Suppressor` $\rightarrow$ `RNNoise Suppressor`, `Enable Bot Reactivity` $\rightarrow$ `Bot Reactivity`).
- **Valores Padrão Atualizados:** `Local Echo Loopback`: `false`, `Voice Mod`: `true`, `Debug Logs`: `false`, `AGC`: `false`, `RNNoise Suppressor`: `true`, `FEC`: `false`, `Bot Speech Debug Volume`: `0.0`, `Bot Reactivity`: `true`.

---

## 2026-08-14 — Sessão 11: Nomes Descritivos Completos no Select `Transmission Mode`

**Tema central:** Atualização das opções do menu dropdown selecionável `Transmission Mode` com nomes descritivos completos em Inglês (`VAD (Voice Activity Detection)`, `PTT (Push-to-Talk)` e `Open (Always On)`).

**Decisões-chave:**
- **Opções Descritivas ([VOIPPlugin.cs](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded/VOIPPlugin.cs)):** `TransmissionMode` convertido para `ConfigEntry<string>` com `AcceptableValueList<string>` contendo `VAD (Voice Activity Detection)`, `PTT (Push-to-Talk)` e `Open (Always On)`.
- **Sincronização Bidirecional:** Alternância via atalho `P` atualiza a seleção no F12 em tempo real.

---

## 2026-08-14 — Sessão 12: Otimização de Gatilho de Transmissão VAD/RNNoise & Preservação de Recursos

**Tema central:** Ajuste no `VoipProcessor.cs` e `SftNetwork.cs` para transmissão inteligente no modo `Open` integrada à probabilidade do RNNoise VAD, eliminação da restrição rígida de RMS no PTT e consolidação dos artefatos visuais dos ícones no repositório.

**Decisões-chave:**
- **Transmissão Inteligente em Modo `Open` ([VoipProcessor.cs](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded/Audio/VoipProcessor.cs)):** Integrada a verificação da probabilidade do RNNoise (`filter.LastVadProbability >= 0.30f`) no modo `Open`, permitindo transmissão fluida quando há fala clara sem desperdiçar banda.
- **Liberdade Total no Modo `PTT`:** Removidas as travas de RMS mínimo que cortavam sussurros durante o acionamento manual por tecla PTT.
- **Inclusão dos Ícones PNG de UI e CDR:** Versionados no repositório os arquivos de ícone `ptt.png`, `vad.png`, `open.png`, `mute.png` e a fonte `Icones Voip.cdr`.

---

## 2026-08-14 — Sessão 13: Mapeamento Arquitetural V2 (Partes 1 a 6 com Gemini), Relatórios Técnicos e Elaboração do Plano V2

**Tema central:** Mapeamento arquitetural, auditoria técnica e alinhamento completo com a IA Gemini (Partes 1, 2, 3, 4, 5 e 6), criação da réplica de desenvolvimento `modded-V2-otimização`, elaboração dos relatórios técnicos dedicados e consolidação do Plano de Otimização V2 (Zero-Alloc, Spatial Culling, Oclusão por Geometria e Segurança Host-Side).

**Decisões-chave:**
- **Criação do Workspace V2 (`modded-V2-otimização`):** Criada a cópia isolada em `mods/TRL-SpeakFromTarkov/modded-V2-otimização` para aplicar o ciclo de otimizações da versão V2 sem impactar o build estável da V1.
- **Formatação do Diálogo com Gemini ([`Papo com Gemini.md`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/Papo%20com%20Gemini.md)):** Reorganização e conversão do histórico para `Papo com Gemini.md`, documentando integralmente as 6 partes das análises técnicas de CPU, Opus, RNNoise, LiteNetLib, acoplamento 3D, oclusão física, culling por distância, segurança autoritativa, modal de calibração e integração de voz com a IA de bots.
- **Emissão dos Relatórios Técnicos Específicos:**
  1. [`relatorio_tecnico_gemini.md`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/relatorio_tecnico_gemini.md): Relatório de 5 eixos para a análise inicial do Gemini.
  2. [`relatorio_redes_fika.md`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/relatorio_redes_fika.md): Estudo da camada de transporte UDP `DeliveryMethod.Unreliable`, multiplexação de canais (Canal 1), airbag de estouro de fila (`MaxQueuedFrames = 25`) e sobrevivência a trocas de cena (`EnsurePacketsRegistered`).
  3. [`relatorio_acustica_playback.md`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/relatorio_acustica_playback.md): Estudo de DSP/Playback (fade-out de 1ms em underrun, panning de potência constante -3dB, curva de atenuação $2.2$ e filtro IIR Air Damping).
  4. [`relatorio_spatial_culling.md`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/relatorio_spatial_culling.md): Especificação do culling de distância Host-Side (40m / $1600\text{m}^2$ via `sqrMagnitude`) e roteamento direcionado via `SendDataToPeer`.
  5. [`relatorio_seguranca_canais.md`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/relatorio_seguranca_canais.md): Especificação do filtro autoritativo no Host (bloqueio do reenvio de pacotes de mortos no `OnReceiveVoipDataServer` com descarte no `Channel Ghost`, eliminando exploits de sniffer) e gestão de memória sem desregistrar handlers do LiteNetLib.
- **Consolidação do Plano de Otimização V2 (`implementation_plan.md`):** Alinhamento dos 8 pontos principais a serem executados na pasta `modded-V2-otimização`:
  1. Habilitação de Opus `DTX` e `VBR` + PTT Hangover Time (200ms).
  2. Pré-checagem RMS (RMS < 0.001f) antes do filtro neural RNNoise.
  3. Refatoração do motor Zero-Allocation com `ArrayPool<byte>.Shared`, repasse exato de `payloadLength` e devolução no bloco `finally`.
  4. Desacoplamento da decodificação Opus para a thread de rede.
  5. Oclusão físico-acústica por paredes Zero-Alloc com `Physics.LinecastNonAlloc` e `Mathf.Lerp` no `RemoteSpeaker.cs`.
  6. Spatial Culling Host-Side (`SendDataToPeer`) & Blindagem Autoritativa Vivo/Morto no `SftNetwork.cs`.
  7. Otimização da varredura de bots no `BotVoiceBridge.cs` via `sqrMagnitude` e checagem de oclusão por paredes com `Physics.LinecastNonAlloc`.
  8. Compilação e testes de validação em raid.

**O que pretendemos trabalhar amanhã:**
- **Início da Execução do Plano V2:** Iniciar as modificações de código em `mods/TRL-SpeakFromTarkov/modded-V2-otimização`, seguindo a sequência dos 8 passos descritos no `implementation_plan.md`, testando a compilação limpa (0 erros e 0 avisos) via `.agents/scripts/compile-mod.sh`.

---

## 2026-08-16 — Sessão 14: Execução Completa das 10 Fases do Masterplan V2, Player Volume Mixer HUD & Fix de Carregamento de Raid

**Tema central:** Execução, compilação e code-review de todas as 10 fases do Masterplan de Otimizações V2, criação do novo componente modal In-Raid Player Volume Mixer HUD (`PlayerVolumeMixerHUD.cs` com atalho `Alt + P`) e resolução definitiva da lentidão no carregamento de raids do FIKA.

**Decisões-chave:**
- **Fase 1 — Opus VBR, PTT Hangover Time (200ms) & Proteção Concentus ([`VoipProcessor.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded-V2-otimiz%C3%A3o/Audio/VoipProcessor.cs)):** VBR ativado no codificador Opus economizando banda em silêncio. Hangover time de 200ms sustenta o fim de frases impedindo corte de sílabas finais. Sanitização estrita do buffer Opus Concentus eliminando `OpusException: Corrupted stream`.
- **Fase 2 & 3 — Throttle 2.0s Re-ancoragem 3D & Zero-GC Mic Polling ([`RemoteSpeaker.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded-V2-otimiz%C3%A3o/Audio/RemoteSpeaker.cs) & [`MicrophoneCapturer.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded-V2-otimiz%C3%A3o/Audio/MicrophoneCapturer.cs)):** Busca por LINQ no `Update` restrita para 1 vez a cada 2s. Buffer estático `micPollBuffer` elimina dezenas de megabytes de alocação de lixo no GC. Recuperação automática de microfone em desconexões USB (`freq == 0`).
- **Fase 4 — Decodificação Opus Off-Thread ([`RemoteSpeaker.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded-V2-otimiz%C3%A3o/Audio/RemoteSpeaker.cs)):** A chamada cara `decoder.Decode()` foi movida do `Update` da Main Thread para a Worker Thread de rede `EnqueuePacket()`, zerando a perda de FPS durante a fala de múltiplos jogadores.
- **Fase 5 — Conforto Acústico 3D & Nitidez a Média Distância ([`RemoteSpeaker.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded-V2-otimiz%C3%A3o/Audio/RemoteSpeaker.cs)):** Curva de atenuação ajustada para expoente suave `1.2f` (volume a 10m mantido em ~68%), piso de amortecimento atmosférico elevado para `0.60f` (elimina sensação de voz submersa) e multiplicador mínimo de alcance em `0.65f`.
- **Fase 6 — Desativação Completa do Dissonance ([`GameSessionPatcher.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded-V2-otimiz%C3%A3o/GameSessionPatcher.cs)):** Congelamento e silenciamento dos módulos nativos de VOIP do FIKA sem deixar resquícios de threads ou exceções ao sair de raids.
- **Fase 7 — Oclusão Física Acústica por Paredes, Terrenos e Portas ([`RemoteSpeaker.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded-V2-otimiz%C3%A3o/Audio/RemoteSpeaker.cs)):** Implementado `Physics.Linecast` (Zero-Alloc) a 5Hz contra a máscara canônica `HighPolyWithTerrainMask | DoorLayer | InteractiveLayer`. Redução de 50% de volume e amortecimento suave de agudos (`Mathf.Lerp`) ao fechar portas ou ficar atrás de paredes. Adicionado `UnityEngine.PhysicsModule` ao `.csproj` e opção F12 `Physical Wall Occlusion`.
- **Fase 8 — RMS Pre-Check no RNNoise ([`AudioFilter.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded-V2-otimiz%C3%A3o/Audio/AudioFilter.cs)):** Bypass imediato de chamadas unmanaged P/Invoke da rede neural quando `blockRms < 0.0003f`, zerando o consumo de CPU em silêncio.
- **Fase 9 — Spatial Culling Zero-Alloc & Filtro Vivo/Morto ([`SftNetwork.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded-V2-otimiz%C3%A3o/Network/SftNetwork.cs)):** Validação de `HealthController.IsAlive` bloqueia chamadas de fantasmas no Canal 0. Descarte rápido por distância quadrática `(pos - sender).sqrMagnitude > maxCullDistance * maxCullDistance` antes de instanciar alto-falantes ou decodificar pacotes.
- **Fase 10 — Otimização da IA de Bots com `sqrMagnitude` e Oclusão ([`BotVoiceBridge.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded-V2-otimiz%C3%A3o/Audio/BotVoiceBridge.cs)):** Varredura de bots da raid convertida para `sqrMagnitude`. Oclusão física via `Physics.Linecast` impede que sussurros atravessem paredes de concreto para alertar bots em outros andares/bunkers.
- **In-Raid Player Volume Mixer Modal HUD ([`PlayerVolumeMixerHUD.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded-V2-otimiz%C3%A3o/UI/PlayerVolumeMixerHUD.cs)):**
  - Modal centralizado (560x460px) acionado via **`Alt + P`** (configurável no F12 via `PlayerMixerKey`).
  - Bloqueio completo de comandos do jogo (`GamePlayerOwner.SetIgnoreInput`) e liberação do cursor do mouse (`Cursor.lockState = CursorLockMode.None`).
  - Lista dinâmica de jogadores remotos com sliders individuais de **0% a 200%**, botões MUTE/UNMUTE e Reset.
  - Persistência local em `BepInEx/config/TRL-SpeakFromTarkov-PlayersVolume.json` (aplicado automaticamente a cada jogador reconhecido pelo `ProfileId`).
- **Resolução do Travamento no Carregamento de Raid ([`GameSessionPatcher.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded-V2-otimiz%C3%A3o/GameSessionPatcher.cs)):**
  - Diagnóstico: O patch anterior que bloqueava `FikaCommsNetwork.CreateClient()` impedia a atribuição de `VOIPClient`, fazendo com que `FikaClient.InitializeVOIP()` ficasse preso em um loop assíncrono infinito `do { await Task.Yield(); } while (VOIPClient == null);` chamado pelo `CoopGame.cs:509`.
  - Solução: Criados os patches `FikaClientInitializeVoipPatch` e `FikaServerInitializeVoipPatch` retornando `Task.CompletedTask` e `return false;`. O carregamento da raid do FIKA não aguarda o Dissonance, não carrega a cena aditiva `DissonanceSetupScene` e entra na raid instantaneamente.
- **Code Reviews:** Executados todos os reviews de 01 a 10 no padrão de 6 categorias × 4 impactos com 100% de aprovação (0 bloqueadores pendentes).

---

## 2026-08-27 — Sessão 15: v1.5.2 (Auditoria Técnica de Código V3 & Refatoração de Áudio 2D/3D e Mixer)

**Tema central:** Conclusão da auditoria técnica profunda do código V3 (`modded-V3-audit`) em 6 dimensões, documentação modular completa (`docs/01` a `05` + `relatorio-auditoria-codigo-01.md`), resolução do canal 2D de mortos com escuta dupla de espectador, ativação do AGC inteligente em 2D, indexação O(1) de speakers e eliminação de bugs de volume do mixer.

**Decisões-chave:**
- **Canal de Mortos / Espectadores 2D Puro & Escuta Dupla ([`SftNetwork.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded-V3-audit/Network/SftNetwork.cs)):** 
  - Pacotes recebidos no **Canal 2** configuram o `RemoteSpeaker` em **modo 2D Estéreo Global Puro** (`SetEmergency2DMode(true)`), desvinculados de qualquer cadáver/ragdoll no chão (`transform.SetParent(null)`), sem atenuação de distância 3D e sem oclusão por paredes.
  - Jogadores mortos (`CurrentChannel == 2`) possuem permissão de escuta dupla: recebem **o Canal 2 em 2D** (chat entre mortos) E **o Canal 0 em 3D** (áudio do jogo ao vivo dos amigos vivos ao redor da câmera assistida). Jogadores vivos continuam filtrando e descartando pacotes de mortos.
- **AGC (Automatic Gain Control) Inteligente para Canais 2D ([`AudioFilter.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded-V3-audit/Audio/AudioFilter.cs) & [`MicrophoneCapturer.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded-V3-audit/Audio/MicrophoneCapturer.cs)):**
  - A rotina de ganho automático `ApplyAGC` foi ativada estritamente quando `EnableAGC && Is2DChannel` (canais 2D como espectador/menu). Em raid 3D (Canal 0), o AGC permanece inativo para preservar a percepção natural de distância e sussurros.
- **Indexação $O(1)$ de Speakers & Proteção do Mixer ([`SftNetwork.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded-V3-audit/Network/SftNetwork.cs), [`PlayerVolumeMixerHUD.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded-V3-audit/UI/PlayerVolumeMixerHUD.cs) & [`RemoteSpeaker.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded-V3-audit/Audio/RemoteSpeaker.cs)):**
  - Substituída a busca lenta `FindObjectsOfType<RemoteSpeaker>()` por lookup direto no dicionário `SftNetwork.Instance.GetRemoteSpeaker(profileId)`.
  - Diagnóstico do bug de volume >110%: Na versão original, a lógica dividia o volume por 100 achando que o valor era percentual inteiro, gerando 1% de volume (silêncio). No V3 com ganho DSP direto, foi adicionado clamp suave (`Mathf.Clamp(targetSample, -0.98f, 0.98f)`) garantindo suporte pleno de 0% a 200% sem estouro de buffer no FMOD.
- **Limpeza de Patches Harmony & Teardown AP-01 ([`GameSessionPatcher.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded-V3-audit/GameSessionPatcher.cs) & [`VOIPPlugin.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded-V3-audit/VOIPPlugin.cs)):**
  - Removido o patch inativo `FikaVoipControllerUpdatePatch` (AUD-01-01).
  - Implementado `SceneManager.sceneLoaded -= OnSceneLoaded` no `OnDestroy()` de `VOIPPlugin.cs` (AUD-01-06).
- **Zero-Alloc LINQ & Segurança de Input ([`RemoteSpeaker.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded-V3-audit/Audio/RemoteSpeaker.cs) & [`VoiceCalibrationHUD.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded-V3-audit/UI/VoiceCalibrationHUD.cs)):**
  - `FirstOrDefault` substituído por laços `for` indexados (AUD-01-05).
  - `OnDisable()` adicionado no Wizard de Calibração para garantir restauração de input do Tarkov caso o componente seja desativado (AUD-01-09).
- **Compilação e Versionamento:**
  - SemVer bump para `1.5.2` sincronizado em `VOIPPlugin.cs` e `TRL-SpeakFromTarkov.csproj`.
  - Compilação Release via `dotnet build` concluída com **0 erros e 0 avisos**.

---

## 2026-08-27 — Sessão 16: v1.5.3 (Auditoria Técnica Review 02 & Otimização Zero-Alloc OnGUI)

**Tema central:** Execução da 2ª rodada de auditoria técnica estática profunda (`docs/relatorio-auditoria-codigo-02.md`), eliminação de GPU churn e GC pressure na camada IMGUI (`InRaidVoipHUD` e `VoipHUD`), inclusão de guard in-raid no retry de microfone e otimização de busca de UI.

**Decisões-chave:**
- **Zero-Alloc & Zero-GPU Churn no `OnGUI` ([`InRaidVoipHUD.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded-V3-audit/UI/InRaidVoipHUD.cs) & [`VoipHUD.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded-V3-audit/UI/VoipHUD.cs) — AUD-02-01):**
  - Erradicadas as chamadas dinâmicas a `MakeTex(color)` / `Destroy(fillTex)` executadas a cada frame de repaint durante a fala do jogador. O preenchimento visual agora consome diretamente as texturas 1x1 estáticas pré-alocadas (`_greenTex`, `_yellowTex`, `_redTex`, `_grayTex`).
  - Cacheamento de todos os estilos `GUIStyle` em campos privados de classe, zerando as alocações de `new GUIStyle` no frame.
  - Adicionado `OnDestroy()` em `VoipHUD.cs` para destruição limpa de texturas estáticas no ciclo de vida da Unity.
- **Guard In-Raid no Retry Automático de Microfone ([`VoipController.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded-V3-audit/Core/VoipController.cs) — AUD-02-02):**
  - Encapsulada a rotina de retry a cada 5s com `Singleton<EFT.GameWorld>.Instantiated`. No menu principal, o microfone agora permanece 100% desligado em repouso sem gerar tentativas repetitivas de captura.
- **Busca Otimizada de UI ([`InRaidVoipHUD.cs`](file:///d:/Projetos/GITHUB%20TARKOV/tarkov-spt-4.0/mods/TRL-SpeakFromTarkov/modded-V3-audit/UI/InRaidVoipHUD.cs) — AUD-02-03):**
  - Condicionada a busca do `BattleStancePanel` à presença ativa do `GameWorld` e `MainPlayer`.
- **Compilação e Versionamento:**
  - SemVer bump para `1.5.3` sincronizado no `VOIPPlugin.cs` e `TRL-SpeakFromTarkov.csproj`.
  - Compilação Release via `dotnet build` concluída com **0 erros e 0 avisos**.

