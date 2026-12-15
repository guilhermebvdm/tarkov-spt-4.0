# 007 — Prender a respiração e oxigênio · Spec Técnica

**Mod:** TRL-Mobility
**Spec funcional:** [007-prender-respiracao-oxigenio-01-spec.md](007-prender-respiracao-oxigenio-01-spec.md)
**Criado:** 2026-12-14

## 1. Estratégia

- **Quando a respiração prende e solta:** um postfix em `PlayerPhysicalClass.HoldBreath` ([PlayerPhysicalClass.cs:1094](../../../../references/eft-decompiled/Assembly-CSharp/PlayerPhysicalClass.cs#L1094)). Quando o oxigênio acaba, o jogo solta a respiração **sem** chamar `HoldBreath`: `method_13` (:870) desliga direto os gastos que exigem oxigênio. Por isso um segundo postfix em `method_13`. Nada roda a cada quadro para detectar isso.
- **Gasto extra (C10):** um gasto próprio no canal nativo de oxigênio (`GClass774.AddConsumption`), ligado ao prender e tirado ao soltar. O valor por segundo lê o estado do jogo: 0 se a respiração não estiver presa, para nunca segurar a recuperação do oxigênio ([GClass774.cs:304-330](../../../../references/eft-decompiled/Assembly-CSharp/GClass774.cs#L304)).
- **Som (C11):** os três arquivos OGG do mod antigo vão embutidos na DLL e são gravados uma vez em `BepInEx/cache/TRL-Mobility` para o jogo decodificar. O objeto de áudio existe só com o recurso ligado (o antigo nunca era destruído).
- **Barra (C12, D8):** o HUD do jogo tem a barra de stamina de corrida em `EFT.UI.BattleStancePanel` ([BattleStancePanel.cs:133](../../../../references/eft-decompiled/Assembly-CSharp/EFT.UI/BattleStancePanel.cs#L133)). A barra de oxigênio é uma cópia do objeto dessa barra, filha do mesmo pai, logo abaixo, preenchida com o oxigênio a cada quadro **só enquanto aparece**.

## 2. Pontos de patch

| Alvo | Tipo | Frequência |
|---|---|---|
| `PlayerPhysicalClass.HoldBreath(bool)` (:1094) | Postfix | Ao prender e soltar |
| `PlayerPhysicalClass.method_13()` (:870) | Postfix | Quando o oxigênio acaba |

## 3. Propriedades F12 e servidor

| Seção | Nome (EN) | Tipo | Padrão | Faixa |
|---|---|---|---|---|
| `6. Hold Breath` | `Oxygen Drain` | bool | `true` | — |
| `6. Hold Breath` | `Oxygen Drain Adjust` | float | `0` | −5–45 |
| `6. Hold Breath` | `Breath Audio` | bool | `true` | — |
| `6. Hold Breath` | `Breath In Volume`, `Breath Out Volume`, `Heartbeat Volume` | float | `0,05` | 0–1 |
| `6. Hold Breath` | `Oxygen Bar` | bool | `false` | — |

Servidor: `breath.oxygen` base 5 por segundo (final 0 a 50). Som e barra não dependem do servidor.

## 4. Arquivos do mod

| Arquivo | Ação |
|---|---|
| `modded/Client/Features/HoldBreathFeature.cs` | CRIAR |
| `modded/Client/Resources/*.ogg` | CRIAR (cópia dos três sons do StancesAndMobility) |
| `modded/Client/TRL-Mobility.csproj` | MODIFICAR (sons embutidos, referências de áudio e de tela) |
| `modded/Client/Core/MobilityConfig.cs`, `Plugin.cs` | MODIFICAR |
| `modded/Server/EssentialsCatalog.cs` | MODIFICAR |

## 7. Riscos

- **Barra não verificada em jogo:** qual objeto do HUD contém a barra de corrida e se a cópia fica alinhada. O log ao ligar mostra o objeto copiado, o pai e o tamanho, para ajustar depois do teste.
- A DLL cresce cerca de 500 KB pelos sons embutidos.

## Histórico

| Data | Evento |
|---|---|
| 2026-12-14 | Spec técnica criada junto com o código |
