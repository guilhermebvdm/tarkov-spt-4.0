# 021 — painel-configuracoes-trl-theme — Spec Técnica

- **Mod:** `TRL-SpeakFromTarkov`
- **Target / Fork:** `mods/TRL-SpeakFromTarkov/modded-V4/`
- **Spec funcional:** [021-painel-configuracoes-trl-theme-01-spec.md](./021-painel-configuracoes-trl-theme-01-spec.md)
- **Referência visual:** `mods/TRL-Academy/client/UI/TrlTheme.cs` e `mods/TRL-Academy/client/UI/AcademyModalView.cs`
- **Data:** 2026-12-08

---

## 1. Arquitetura uGUI

- **Referência `.csproj`:** adicionar `<Reference Include="UnityEngine.UI">` apontando para `References/UnityEngine.UI.dll` (já presente na pasta `References/` do `modded-V4/`, `<Private>false</Private>`).
- **Novo `UI/TrlTheme.cs`:** portado 1:1 da paleta oficial de `TRL-Academy/client/UI/TrlTheme.cs` (`GroundDeep`, `BgApp`, `BgPanel`, `BgRaised`, `Surface3`, `BgHover`, `BgActive`, `BgOverlay`, `Edge*`, `Fg*`, `Accent*`, `Success/Warning/Danger`, `CreateLaserDivider`).
- **Novo `UI/SftSettingsModalView.cs` (`MonoBehaviour`):**
  - Instanciado sob demanda via `SftSettingsModalView.Toggle()` / `Show()` / `Close()` (destruído ao fechar para zero overhead quando fechado — `AP-01`).
  - `Canvas` (`RenderMode.ScreenSpaceOverlay`, `sortingOrder = 25100`) + `CanvasScaler` (`ScaleWithScreenSize`, `1920x1080`, `matchWidthOrHeight = 0.5f`) + `GraphicRaycaster`.
  - Garante `EventSystem` ativo se não houver um na cena (em raid ou menu o EFT já possui `EventSystem.current`, mas checamos defensivamente).
  - Resolução de fonte idêntica à `AcademyModalView`: `Font.CreateDynamicFontFromOSFont` (`Segoe UI` / `Arial` / `Bender`) com cache estático.
  - Layout estrutural:
    - Backdrop modal (`BgOverlay` `0.72f`, ou semi-transparente `0.35f` na aba `Calibração Mão` para permitir ver o R-12 na mão ao vivo enquanto ajusta sliders!).
    - Janela central (`1020 × 700` com borda `1px EdgeStrong` e fundo `BgApp`), ou encostada à direita na aba `Calibração Mão` para não tampar a mão esquerda do personagem!
    - Cabeçalho (`72px`, `BgRaised`) com título `TRL // SPEAK FROM TARKOV`, subtítulo com versão (`v1.11.0`) e botão `×` no canto direito.
    - `TrlTheme.CreateLaserDivider(windowPanel, 2f)` (única linha laser vermelha da janela).
    - Barra de 5 abas (`42px`) com indicador inferior `Accent` na aba ativa.
    - `ScrollRect` vertical (`scrollSensitivity = 36f`) reconstruído apenas ao trocar de aba (zero alocação por frame!).
    - Rodapé (`52px`, `BgRaised`) com dica de atalho (`F8 / ESC para fechar`) e botão `FECHAR`.

## 2. Integração com `VOIPPlugin.cs` e `VoipController.cs`

- `VOIPPlugin.cs`:
  - Nova `ConfigEntry<KeyboardShortcut> OpenSettingsKey` em `"UI & HUD"` (`"Open Settings Panel Key"`, default `new KeyboardShortcut(KeyCode.F8)`).
  - Bump SemVer para **`1.11.0`** (`1.11.0.0`).
- `VoipController.cs`:
  - Em `HandleKeys()`: checa `IsShortcutDown(VoIPPlugin.OpenSettingsKey.Value)` e chama `UI.SftSettingsModalView.Toggle()`.
  - Em `SetGameStateChannel(false)` / `OnDestroy()`: chama `UI.SftSettingsModalView.ForceCloseImmediate()` (`AP-01`).

## 3. Gerenciamento de Cursor e Input

- Ao abrir (`Show`): salva `_prevLockMode = Cursor.lockState` e `_prevCursorVisible = Cursor.visible`, e aplica `Cursor.lockState = CursorLockMode.None; Cursor.visible = true;`.
- Em `LateUpdate()` enquanto aberto: se em raid, mantém o cursor visível/destravado (EFT pode tentar re-travar no `Update` de câmera).
- Ao fechar (`Close` / `OnDestroy`): restaura `_prevLockMode` e `_prevCursorVisible` (em raid sem inventário aberto, volta para `Locked`/`false`).
