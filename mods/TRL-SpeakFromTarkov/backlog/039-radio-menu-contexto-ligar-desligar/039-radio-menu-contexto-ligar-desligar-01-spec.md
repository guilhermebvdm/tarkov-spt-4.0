---
title: "039 — Menu de Contexto (Botão Direito) Ligar / Desligar no Walkie-Talkie R-12"
date: 2026-12-09
status: 🟢 Vivo
authors: [Antigravity]
target: mods/TRL-SpeakFromTarkov/modded-V4/
---

# 039 — radio-menu-contexto-ligar-desligar — Spec Funcional

- **Mod:** `TRL-SpeakFromTarkov`
- **Target / Fork:** `mods/TRL-SpeakFromTarkov/modded-V4/`
- **Status:** ⚪ Backlog
- **Data:** 2026-12-09

---

## 1. Contexto (`✅` provado)

Atualmente só é possível ligar/desligar o R-12 via atalho `Ctrl + CapsLock`, que atua sobre o rádio equipado ativo. Com o Item `035` (estado por `ItemId`), o jogador pode carregar mais de um R-12 (ex.: um no Special Slot e outro na mochila para dropar no chão) e precisar ligar/desligar uma instância específica diretamente no inventário.

O EFT já possui os botões nativos `EItemInfoButton.TurnOn = 24` e `EItemInfoButton.TurnOff = 25` (`Assembly-CSharp/EFT.InventoryLogic/EItemInfoButton.cs:29-30`), já localizados e presentes nas tabelas de interação de inventário (`GClass3757`, `GClass3758`, `GClass3759`).

---

## 2. Escopo

1. **Injeção de `TurnOn` / `TurnOff` no menu de botão direito para o R-12:**
   - Patch em `ContextInteractionsAbstractClass` (`IsActive`, `IsInteractive`, `ExecuteInteractionInternal`) filtrado exclusivamente para `item.TemplateId == RadioEquipmentManager.WalkieTalkieTplId`.
   - Exibe **`Desligar`** (`TurnOff`) quando `RadioEquipmentManager.GetItemPowerState(item.Id) == true`, ou **`Ligar`** (`TurnOn`) quando `false`.
2. **Ação sincronizada:**
   - Ao clicar, chama `RadioEquipmentManager.SetItemPowerState(item.Id, newState, broadcast: true)` (sincronizando via `SftRadioItemPowerPacket` na raid), atualiza o redraw do item e toca o clique mecânico (`radioSquelch.PlayPowerClick(newState)`).

---

## 3. Critérios de Aceite

- [ ] Clicar com o botão direito em qualquer R-12 no inventário (Special Slot, Bolsos, Rig ou Mochila) mostra `Desligar` se ligado ou `Ligar` se desligado.
- [ ] Funciona de forma independente para múltiplos R-12 no mesmo inventário (por `ItemId`).
- [ ] Ao desligar um 2º rádio na mochila pelo botão direito e dropá-lo no chão, ele permanece mudo no chão sem afetar o rádio equipado no Special Slot.
