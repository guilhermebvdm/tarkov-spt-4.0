# 021 — painel-configuracoes-trl-theme — Revisão Técnica 01

- **Mod:** `TRL-SpeakFromTarkov`
- **Target / Fork:** `mods/TRL-SpeakFromTarkov/modded-V4/`
- **Spec técnica:** [021-painel-configuracoes-trl-theme-02-spec-tech.md](./021-painel-configuracoes-trl-theme-02-spec-tech.md)
- **Data:** 2026-12-08

---

## Achados e Riscos Identificados

### [PA-01-01] Risco Alto — `Backdrop` cobrindo a mão esquerda durante `Calibração Mão`
- **Problema:** Um backdrop escuro centralizado (`1020×700`) tampa exatamente o centro/esquerda da tela onde o jogador segura o Walkie-Talkie R-12, impossibilitando calibrar os sliders de mão/pulso/dedos ao vivo.
- **Mitigação obrigatória:** Quando o usuário selecionar a aba **`CALIBRAÇÃO MÃO`**, reduzir a opacidade do backdrop para quase transparente (`alpha = 0.08f`) e deslocar a janela suavemente para a **metade direita da tela** (largura `540px`), deixando toda a mão esquerda e o R-12 100% visíveis ao vivo!

### [PA-01-02] Risco Médio — `ESC` abrindo o menu de pausa do EFT ao fechar o modal
- **Problema:** Se o jogador apertar `ESC` para fechar o painel em raid, o EFT também processa `KeyCode.Escape` no mesmo frame e abre o menu de pausa.
- **Mitigação:** Documentar que `F8` alterna sem conflito e que `ESC` fecha o modal imediatamente; no `Update()`, processar `Escape` e fechar limpando o estado do cursor sem vazar referências.

### [PA-01-03] Risco Médio — `Toggle` / `Slider` uGUI sem sprite padrão
- **Problema:** Em Unity uGUI criado via código sem prefab, `Slider` e `Toggle` precisam de `targetGraphic`, `fillRect` e `handleRect` explicitamente atribuídos (com `Image` de cor sólida, pois `sprite == null` renderiza retângulo branco puro perfeito para cantos retos R2 do TRL Design System!). Se `handleRect` não tiver `RectTransform` dentro de `Handle Slide Area`, o arraste do slider não funciona.
- **Mitigação:** Criar factory helpers dedicados (`AddSliderRow`, `AddToggleRow`, `AddCycleRow`, `AddActionRow`) com hierarquia uGUI validada (`Background` → `Fill Area/Fill` → `Handle Slide Area/Handle`) e teste de compilação limpo.

### [PA-01-04] Risco Baixo — Disparo de `OnMicrophoneChanged` e `ToggleModState`
- **Problema:** Alterar `EnableMod` ou `MicrophoneDevice` no `ConfigEntry` via painel precisa chamar os mesmos callbacks (`VoipController.Instance.ToggleModState` / `OnMicrophoneChanged`) que o F12 dispara via `SettingChanged`.
- **Mitigação:** Como o `VOIPPlugin.cs` já assina `SettingChanged` nesses `ConfigEntry<T>`, gravar `entry.Value = newValue` dispara automaticamente os handlers existentes, garantindo 100% de paridade com o F12.

---

## Veredito
**Aprovado para implementação** com as mitigações `[PA-01-01]` a `[PA-01-04]` incorporadas diretamente no código.
