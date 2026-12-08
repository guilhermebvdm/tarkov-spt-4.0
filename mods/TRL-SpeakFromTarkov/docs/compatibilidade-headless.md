# Compatibilidade com Servidor Headless (FIKA / SPT 4.0)

**Escopo:** `modded-V4/` (`v1.7.0`) · **Data:** 2026-11-29 · **Status:** 🟢 Aplicado e compilado (0 erros, 0 avisos)

---

## 1. Contexto e Diagnóstico do Log (`LogOutput_prev.log`)

Durante a análise de um servidor Headless FIKA/SPT 4.0 (executado sem renderização gráfica / `-nographics`), investigou-se se o `TRL-SpeakFromTarkov` tentava renderizar elementos gráficos ou executar rotinas incompatíveis com Headless.

### Classificação dos eventos observados no log

| Log observado | Origem | Diagnóstico |
|---|---|---|
| `Texture ... too large (4096x4096)` / `RenderTexture.Create failed` / `Invalid pass number (0) for Graphics.Blit (Material "Hidden/BlitCopy" with 0 passes)` | **Unity / EFT / outros mods** | **Não é do SFT.** O `TRL-SpeakFromTarkov` não possui chamadas a `Graphics.Blit`, `RenderTexture`, `Shader` ou `Material`, e não instancia nenhum componente de UI/HUD no Headless. |
| `[Warning:TRL-SpeakFromTarkov] Falha ao carregar rnnoise.dll via LoadLibrary (Erro: 126)` | **SFT (`VOIPPlugin.Awake`)** | O mod tentava carregar `rnnoise.dll` antes de checar `FikaBackendUtils.IsHeadless`. Desnecessário no Headless (não há captura de microfone). |
| `[Warning:TRL-SpeakFromTarkov] Não foi possível ajustar 'Allow VOIP' no FIKA: The given key 'Network.Allow VOIP' was not present` | **SFT (`VOIPPlugin.Awake`)** | Acesso direto via indexador `Config["Network", "Allow VOIP"]` sem `TryGetEntry`, disparando `KeyNotFoundException` quando a chave não existe na config do FIKA. |
| `[Warning:FixPluginTypesSerialization] Excluding 'Concentus.dll' from Serialization Fix` | **BepInEx** | Aviso cosmético padrão sobre a DLL do codec Opus (`Concentus.dll`); inofensivo. |

---

## 2. Arquitetura no Modo Headless vs Cliente

Quando `Fika.Core.Main.Utils.FikaBackendUtils.IsHeadless == true`, o `TRL-SpeakFromTarkov` opera exclusivamente como **nó de rede (relay por distância) e ponte autoritativa de IA (`BotVoiceBridge`)**:

| Subsistema | Cliente / Host Jogável | Servidor Headless |
|---|---|---|
| `SftNetwork` (registro de pacotes + relay Canal 0 por distância) | ✅ Ativo | ✅ Ativo |
| `BotVoiceBridge` (recebe `SftBotVoicePowerPacket` e notifica IA/bots) | ✅ Ativo | ✅ Ativo *(corrigido)* |
| `MicrophoneCapturer` / `VoipProcessor` / `RemoteSpeaker` | ✅ Ativo | ❌ Não instanciado |
| `rnnoise.dll` (`LoadLibrary`) e `Microphone.devices` | ✅ Ativo | ❌ Ignorado *(corrigido)* |
| HUDs (`VoipHUD`, `InRaidVoipHUD`, `MenuVoipHUD`, `VoiceCalibrationHUD`, `PlayerVolumeMixerHUD`) | ✅ Ativo | ❌ Não instanciado |
| Patches FIKA VOIP (desativação do Dissonance) | ✅ Ativo | ✅ Ativo |
| `GameWorldDisposePatch` (limpeza de sessão e `_profileIdToPeer`) | ✅ Ativo | ✅ Ativo *(corrigido)* |
| Patches de UI/jogador local (`BoundSlotViewRefreshSelectViewPatch`, `QuickMumbleBotNotifyPatch`, `PlayerOnDeadPatch`) | ✅ Ativo | ❌ Ignorado *(corrigido)* |
| `SceneManager.sceneLoaded` (`OnSceneLoaded`) | ✅ Ativo | ❌ Ignorado *(corrigido)* |

> **Garantia zero-renderização:** Nenhum `OnGUI`, `Canvas`, `Texture2D`, `AudioSource` ou `Microphone` é instanciado ou acessado no Headless. Em `SftNetwork.DispatchVoipPacket`, o guard `if (FikaBackendUtils.IsHeadless) return;` também impede a criação de `RemoteSpeaker` ao receber pacotes de áudio.

---

## 3. Correções Aplicadas em `modded-V4/`

### 3.1. Reatividade dos bots à voz no Headless (`Core/VoipController.cs`)
- **Problema:** Em `VoipController.Awake()`, o `if (isHeadless) return;` retornava **antes** de `botVoiceBridge = gameObject.AddComponent<BotVoiceBridge>();`. Como o servidor Headless é o host autoritativo dos bots, pacotes `SftBotVoicePowerPacket` recebidos em `SftNetwork.OnReceiveBotVoicePower()` caíam em `VoipController.Instance?.botVoiceBridge?.NotifyBotsOfVoice(...)` com `botVoiceBridge == null`, quebrando silenciosamente a reatividade dos bots (`EnableBotInteraction`) e o Double F1.
- **Solução:** `botVoiceBridge = gameObject.AddComponent<BotVoiceBridge>();` movido para **antes** do `if (isHeadless) return;`. O componente não utiliza gráficos, UI nem microfone (apenas `BotEventHandler`, `Physics.Linecast` e `BotOwner`).

### 3.2. Limpeza de `_profileIdToPeer` entre raids no Headless (`Core/VoipController.cs`)
- **Problema:** No Headless, `network.InitFikaSession()` nunca é chamado (pois `VoipController.Update()` retorna cedo sem `capturer`), mantendo `network.IsSessionActive == false`. Ao encerrar a raid, `GameWorldDisposePatch` chamava `SetGameStateChannel(false)`, que só executava `network.StopSession()` quando `network.IsSessionActive` era `true`. Assim, `_profileIdToPeer.Clear()` nunca rodava entre raids no Headless, retendo `NetPeer` desconectados de raids anteriores.
- **Solução:** Em `VoipController.SetGameStateChannel(bool inRaid)`, a condição de encerramento foi ajustada para `else if (!inRaid && (network.IsSessionActive || FikaBackendUtils.IsHeadless))`, garantindo `network.StopSession()` (e consequente limpeza de `_profileIdToPeer`) ao fim de toda raid no Headless.

### 3.3. Blindagem da inicialização no Headless (`VOIPPlugin.cs` e `GameSessionPatcher.cs`)
- **`VOIPPlugin.Awake()`:**
  - Detecta `bool isHeadless = Fika.Core.Main.Utils.FikaBackendUtils.IsHeadless;` logo no início.
  - No Headless, **pula** `LoadLibrary(rnnoise.dll)`, `Application.RequestUserAuthorization(UserAuthorization.Microphone)` e `Microphone.devices`, populando um placeholder seguro (`"Headless (No Microphone)"`).
  - Substitui `fikaPlugin.Instance.Config["Network", "Allow VOIP"]` por `fikaPlugin.Instance.Config.TryGetEntry<bool>("Network", "Allow VOIP", out var allowVoipEntry)`, eliminando o `KeyNotFoundException` nos logs.
  - Não habilita `BoundSlotViewRefreshSelectViewPatch`, `QuickMumbleBotNotifyPatch` nem `SceneManager.sceneLoaded` no Headless, e omite o `LogBindings()`.
- **`GameSessionPatcher.Init(bool isHeadless = false)`:**
  - Habilita `PlayerOnDeadPatch` apenas quando `!isHeadless`, mantendo `GameWorldDisposePatch` ativo em todos os modos.

---

## 4. Validação de Build

Compilação executada via:
```powershell
dotnet build "D:\Projetos\GITHUB TARKOV\tarkov-spt-4.0\mods\TRL-SpeakFromTarkov\modded-V4\TRL-SpeakFromTarkov.csproj" -c Release -o "D:\Projetos\GITHUB TARKOV\tarkov-spt-4.0\mods\TRL-SpeakFromTarkov\modded-V4\build-output"
```
- **Resultado:** `Compilação com êxito — 0 Aviso(s), 0 Erro(s)`.
- **Artefato atualizado:** `modded-V4/build-output/TRL-SpeakFromTarkov.dll`.
