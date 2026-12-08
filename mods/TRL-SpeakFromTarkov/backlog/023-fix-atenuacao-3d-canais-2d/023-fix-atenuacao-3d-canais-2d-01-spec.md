# 023 — fix-atenuacao-3d-canais-2d — Spec Funcional

- **Mod:** `TRL-SpeakFromTarkov`
- **Target / Fork:** `mods/TRL-SpeakFromTarkov/modded-V4/`
- **Achado de origem:** `AUD-04-01` ([relatorio-auditoria-codigo-04.md](../../docs/relatorio-auditoria-codigo-04.md))
- **Status:** ⚪ Backlog (aguardando spec técnica / implementação)
- **Data:** 2026-12-08

---

## 1. Problema (`✅` provado)

Em `Audio/RemoteSpeaker.cs:293-303, 479-548`:
- `SetEmergency2DMode(true)` zera `audioSource.spatialBlend = 0f`, mas mantém `currentSpatialBlend = 1f`.
- Em `OnAudioFilterRead`, o cálculo de distância, atenuação, absorção do ar e panning checa `if (currentSpatialBlend > 0f)` sem verificar `!isEmergency2DMode`.
- Como speakers do **Canal 2 (Espectador/Mortos)** e **Canal 3 (Walkie-Talkie R-12)** são posicionados em `Vector3.zero` (`SftNetwork.cs:709, 727`), quando o ouvinte se afasta além de `MaxHearingDistance` do `(0,0,0)` do mapa, `distanceAttenuation` cai para `0f`, **silenciando o rádio e o chat de mortos**.

---

## 2. Solução Proposta

- Em `RemoteSpeaker.OnAudioFilterRead`, substituir `currentSpatialBlend > 0f` por `bool is3D = !isEmergency2DMode && currentSpatialBlend > 0f;`.
- Tornar `isEmergency2DMode` `volatile` (lido na audio thread).
- Garantir que, quando `is3D == false` (Canal 2, Canal 3, Menu e Eco Local), `distanceAttenuation = 1.0f`, `airDampingAlpha = 1.0f` e `panLeftGain = panRightGain = 1.0f`.

---

## 3. Critérios de Aceite

- [ ] Jogador vivo a qualquer distância do `(0,0,0)` do mapa (ex.: 500m na Woods/Shoreline) escuta o Walkie-Talkie R-12 (Canal 3) em volume 100% constante, sem atenuação nem panning 3D.
- [ ] Jogador morto/espectador escuta outros mortos (Canal 2) em 2D estéreo puro em qualquer ponto do mapa.
- [ ] Jogadores vivos no Canal 0 continuam com espacialização 3D, atenuação por distância e panning intactos.
