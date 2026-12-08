# 022 — auditoria-bot-nao-ouve-voz-jogador — Diagnóstico & Spec Funcional

- **Mod:** `TRL-SpeakFromTarkov`
- **Target / Fork:** `mods/TRL-SpeakFromTarkov/modded-V4/`
- **Status:** ⚪ Auditoria concluída / Spec pronta para aprovação (nenhum código alterado)
- **Data:** 2026-12-08

---

## 1. Problema Relatado

Quando o jogador fala no microfone em raid, os bots não demonstram ter ouvido a voz nem investigam a posição de origem do som como uma ameaça/presença de perigo. Além disso, precisa-se esclarecer e garantir a paridade entre **Host** e **Convidados** no FIKA.

---

## 2. Resultado da Auditoria (100% Provado em Código)

| ID | Nível | Causa Raiz | Evidência (`arquivo:linha`) |
|---|---|---|---|
| **AUD-22-01** | 🔴 Crítico | **SAIN ignora `BotEventHandler.PlaySound`:** o `BotVoiceBridge` só dispara `BotEventHandler.PlaySound(..., AISoundType.step)` + `bot.GetPlayer.Say(...)`. Quando o **SAIN** está ativo, ele substitui o sensor de audição vanilla e **só processa sons injetados via `BotManagerComponent.Instance.BotHearing.PlayAISound(...)` / `PlayerTalked(...)`**. Sem alimentar o SAIN, o bot nunca recebe `SoundEvent`, nunca calcula `EstimatedPosition` e nunca executa `SquadInfo.AddPointToSearch` (não investiga o local da voz). | ✅ `BotVoiceBridge.cs:206`, `SAIN/Patches/BotHearing/HearingSensorPatch.cs:18-25`, `SAIN/Classes/BotManager/BotHearingClass.cs:27-102`, `SAIN/Classes/Bot/Sense/Hearing/SAINHearingSensorClass.cs:71-96` |
| **AUD-22-02** | 🔴 Crítico | **Convidados FIKA nunca disparam `ProcessVoiceFrame`:** `VoipController.Update()` exige `Singleton<IBotGame>.Instantiated` para chamar `botVoiceBridge.ProcessVoiceFrame(...)`. Em clientes convidados do FIKA (`IsClient == true`), `IBotGame` **não existe** (`ClientGameController`), bloqueando completamente o envio de `SftBotVoicePowerPacket` pelo microfone de convidados! | ✅ `VoipController.cs:331-340`, `BotVoiceBridge.cs:91-99` |
| **AUD-22-03** | 🟠 Alto | **Resposta forçada sem percepção de perigo real:** `ForceBotResponsesInRadius` chama apenas `bot.Memory.Spotted(byHit: false)` e `bot.GetPlayer.Say(...)`, sem informar ao bot a **posição** de onde veio o áudio (ele grita no lugar, mas não investiga a origem do som). | ✅ `BotVoiceBridge.cs:279-296` |

---

## 3. Como Funciona Host vs Convidado (FIKA)

- **Onde a IA roda:** 100% autoritativa no **Host** (ou servidor **Headless**). Convidados apenas recebem o estado visual dos bots.
- **Como distinguir quem falou:** `FikaBackendUtils.IsClient` diferencia convidado (`true`) de host/solo (`false`), e cada jogador tem um `ProfileId` único.
- **A IA ouve tanto o Host quanto os Convidados?**
  - **Sim.** Corrigindo `AUD-22-02`, o convidado envia `SftBotVoicePowerPacket(ProfileId, Power, Trigger)` para o Host → o Host resolve o `Player` real do convidado pelo `ProfileId` (com a posição autoritativa dele na raid) → e alimenta **SAIN** + **EFT Vanilla** com a posição e alcance exatos da voz daquele jogador.

---

## 4. Comportamento Desejado (Critérios de Aceite)

- [ ] Ao falar perto de um bot (sem linha de visão), o bot **ouve** a voz (sem ganhar visão mágica através de parede) e entende que existe alguém/perigo naquela **posição aproximada** (`EstimatedPosition` com dispersão natural do SAIN → `AddPointToSearch` / investigação).
- [ ] Funciona igualmente quando quem fala é o **Host**, um **Convidado** (FIKA coop) ou em servidor **Headless**.
- [ ] Respeita o raio gradual por volume de voz: Sussurro (`3–10m`), Voz Normal (`10–30m`), Grito (`30–60m`), e oclusão acústica natural do SAIN/EFT.
- [ ] Integração com **SAIN** via Reflection opcional (zero hard dependency — se SAIN não estiver instalado, o mod continua funcionando normalmente com `BotEventHandler.PlaySound`).
- [ ] Não dispara alarme de tiro (`AISoundType.gun` / `SAINSoundType.Shot`); usa tipo de voz/conversa (`SAINSoundType.Conversation` + `AISoundType.step`).
