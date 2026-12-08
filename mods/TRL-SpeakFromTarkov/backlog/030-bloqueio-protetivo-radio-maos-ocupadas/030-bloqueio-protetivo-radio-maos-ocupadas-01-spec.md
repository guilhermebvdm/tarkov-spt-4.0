# 030 — bloqueio-protetivo-radio-maos-ocupadas — Spec Funcional

- **Mod:** `TRL-SpeakFromTarkov`
- **Target / Fork:** `mods/TRL-SpeakFromTarkov/modded-V4/`
- **Status:** 🟡 Em progresso
- **Data:** 2026-12-08

---

## 1. Objetivo (Medida Protetiva)

Impedir qualquer conflito de animação ou "mãos travadas" bloqueando completamente o saque, a manutenção na mão e a transmissão do Walkie-Talkie R-12 sempre que **qualquer ação de mãos ou movimentação incompatível** já estiver em andamento:
- **Comer / beber** (`FoodDrinkItemClass`, `QuickUseItemController`);
- **Curar / usar medicamentos** (`MedsController`, `MedsItemClass`);
- **Mirar (ADS)** (`hands.IsAiming`);
- **Correr (Sprint)** (`IsSprintEnabled`, `EPlayerState.Sprint`);
- **Abrir / fechar / arrombar / destrancar portas, lootear, pegar item, plantar marcador** (`DoorInteraction`, `BreachDoor`, `Open`, `Close`, `Unlock`, `Approach`, `Loot`, `Pickup`, `Plant`, `hands.IsInInteractionStrictCheck()`);
- **Subir escadas (mod Climbable Ladders / `tarkin.ladders`)** (`PlayerLadderController`);
- **Recarregar, trocar/sacar arma, granadas, vaulting/escalada, arma estacionária/montada, blind fire, left stance**.

---

## 2. Comportamento Esperado

1. Se qualquer uma dessas ações já estiver rodando e o jogador apertar ou segurar `CapsLock`, **nada acontece** (não puxa o rádio, não inicia transmissão, não acumula estado de tecla).
2. Se o jogador já estiver com o rádio na mão e iniciar qualquer uma dessas ações (ex.: começar a correr, abrir uma porta, subir uma escada, curar), o rádio é **guardado automaticamente** (encerra TX se ativa, zera `_isRadioToggledInHand`, não re-saca sozinho ao terminar a ação).

---

## 3. Critérios de Aceite

- [ ] Apertar `CapsLock` durante cura, comida/bebida, ADS, sprint, abertura de porta, recarga ou subida em escada (`Climbable Ladders`) não puxa nem transmite no rádio.
- [ ] Iniciar qualquer uma dessas ações com o rádio na mão guarda o R-12 imediatamente sem travar a mão esquerda.
