---
title: "032 — Rádio Walkie-Talkie R-12 em Half-Duplex (Via Única / Busy Channel Lockout)"
date: 2026-12-08
status: 🟢 Vivo
authors: [Antigravity]
target: mods/TRL-SpeakFromTarkov/modded-V4/
---

# 032 — radio-half-duplex-via-unica — Spec Funcional

- **Mod:** `TRL-SpeakFromTarkov`
- **Target / Fork:** `mods/TRL-SpeakFromTarkov/modded-V4/`
- **Status:** ⚪ Backlog
- **Data:** 2026-12-08

---

## 1. Contexto (`✅` provado)

Walkie-talkies reais de canal único (PX/UHF/VHF) operam em **Half-Duplex (via única)**: o transceptor alterna a antena entre **RX (receber)** e **TX (transmitir)** — nunca os dois ao mesmo tempo, e apenas um operador fala por vez.

Hoje no mod, o Canal 3 é **Full-Duplex**:
- Vários jogadores conseguem segurar `CapsLock` simultaneamente e falar uns por cima dos outros.
- Quem está segurando PTT para transmitir continua recebendo áudio de outros operadores no Canal 3 ao mesmo tempo.

---

## 2. Escopo

1. **Busy Channel Lockout (BCLO — canal ocupado):**
   - Enquanto outro aliado estiver transmitindo no Canal 3 (`_activeRadioSenders.Count > 0`), tentar iniciar TX com `CapsLock` **bloqueia a transmissão local** e dispara um **bip curto de canal ocupado (*busy tone*)** no `RadioSquelchPlayer`.
   - Assim que o canal liberar (`_activeRadioSenders.Count == 0` após timeout de fechamento), o jogador local pode transmitir normalmente.
2. **Chaveamento exclusivo TX / RX (via única real):**
   - Enquanto o jogador local estiver transmitindo no rádio (`IsRadioPTTActive == true` / `IsRadioTxOpen == true`), a **recepção do Canal 3** fica silenciada/bloqueada localmente (inclusive cobrindo empates de latência de rede quando dois jogadores apertam PTT no mesmo instante), pois o aparelho está em modo TX.
   - *(O Canal 0 de proximidade 3D continua funcionando normalmente — o jogador ainda ouve quem está falando ao lado dele fora do rádio.)*
3. **Toggle opcional no F12:**
   - `Radio Half-Duplex (Single-Channel Lockout)` (default `true`) para permitir comparação ou desativação caso algum grupo prefira Full-Duplex.

---

## 3. Critérios de Aceite

- [ ] Se o Jogador A está transmitindo no rádio, o Jogador B não consegue transmitir simultaneamente e ouve o bip de canal ocupado ao tentar segurar `CapsLock`.
- [ ] Assim que o Jogador A solta o PTT e o canal fecha, o Jogador B consegue transmitir normalmente.
- [ ] Enquanto o Jogador A segura o PTT do rádio, ele não ouve transmissões simultâneas do Canal 3 (chaveamento TX/RX), mas continua ouvindo normalmente vozes próximas em 3D (Canal 0).
- [ ] Em caso de empate simultâneo de PTT (latência de rede), nenhum jogador fica travado em estado inconsistente ao soltar o `CapsLock`.
