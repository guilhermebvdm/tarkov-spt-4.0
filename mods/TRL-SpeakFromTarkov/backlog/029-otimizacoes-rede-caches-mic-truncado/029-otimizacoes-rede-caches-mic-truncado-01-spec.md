# 029 — Grupo D (Otimizações Rede & HUD) — Spec Funcional

- **Mod:** `TRL-SpeakFromTarkov`
- **Target / Fork:** `mods/TRL-SpeakFromTarkov/modded-V4/`
- **Achados de origem:** Grupo D da [conferência da auditoria 04](../../docs/relatorio-conferencia-auditoria-codigo-04.md): `AUD-04-12.2`, `AUD-04-13.3`, `AUD-04-14.2` (opcionais: `AUD-04-12.1`, `AUD-04-12.4`). *(Descartados pelo Grupo E: `AUD-04-12.3`, `AUD-04-13.1`, `AUD-04-13.2`, `AUD-04-14.1`; `AUD-04-15` movido para Grupo A / Item 023.)*
- **Status:** ⚪ Backlog
- **Data:** 2026-12-08

---

## 1. Escopo

1. **`AUD-04-12.2` (`Network/SftNetwork.cs`):**
   - Criar `Dictionary<string, RemoteSpeaker> _radioSpeakers` separado para o Canal 3 (elimina alocação de `$"{profileId}_radio"` em 50 Hz).
   - Cuidados obrigatórios: (1) destruir e limpar `_radioSpeakers` em `StopSession()`; (2) atualizar `UpdateRemoteRadioSquelchTimeouts` para ler de `_radioSpeakers`.
   - *(Opcional)* Reutilizar `senderPlayer` no Canal 0 (`AUD-04-12.1`) e trocar LINQ por `foreach` em `OnReceiveRadioState` (`AUD-04-12.4`).
2. **`AUD-04-13.3` (`UI/InRaidVoipHUD.cs`):**
   - Trocar `FindObjectsOfType<MonoBehaviour>()` por `FindObjectOfType<EFT.UI.BattleStancePanel>()` e cachear o `RectTransform` uma vez ao encontrar o painel.
3. **`AUD-04-14.2` (`Core/VoipController.cs`):**
   - Trocar `GetType().Name.IndexOf("Hideout", ...)` por `!(Singleton<EFT.GameWorld>.Instance is HideoutGameWorld)` (namespace global).

---

## 2. Critérios de Aceite

- [ ] Zero alocação de string no Canal 3 em `SftNetwork.HandleVoipPacket` e `_radioSpeakers` destruído em `StopSession()`.
- [ ] `InRaidVoipHUD` usa `FindObjectOfType<EFT.UI.BattleStancePanel>()` e `RectTransform` cacheado.
- [ ] `VoipController` usa `is HideoutGameWorld` sem reflexão de nome por frame.
