# 002 — Medir velocidade de bots e jogador · Spec Técnica

**Mod:** TRL-Mobility
**Spec funcional:** [002-medir-velocidade-bots-jogador-01-spec.md](002-medir-velocidade-bots-jogador-01-spec.md)
**Criado:** 2026-12-14

## 1. Estratégia

Recurso de diagnóstico `SpeedReadoutFeature` (não é mecânica, sem patch). O `DebugOverlay` chama `Sample` a cada reconstrução do texto (4 por segundo, já existente). `Sample` lê `Player.Position` ([Player.cs:24637](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L24637)) do próprio personagem e do mais próximo em `GameWorld.AllAlivePlayersList` ([GameWorld.cs:556](../../../../references/eft-decompiled/Assembly-CSharp/EFT/GameWorld.cs#L556)) e calcula a velocidade horizontal pela diferença de posição sobre o tempo. Limites lidos do `MovementContext`: `MaxSpeed` (:910), `SprintSpeed` (:781), `CharacterMovementSpeed` (:1014), `IsSprintEnabled` (:1167). Bot = `Player.IsAI` (:25135; no cliente do FIKA pode vir falso para bots do anfitrião, por isso o nome também aparece).

Descartado: `MovementContext.Velocity` (`CharacterController.velocity`, :1110), que pode não refletir o movimento de personagens recebidos pela rede.

## 2. Pontos de patch

Nenhum.

## 3. Novas propriedades F12 (BepInEx)

| Seção | Nome (EN) | Tipo | Padrão | Avançado | Tooltip (pt-BR) |
|---|---|---|---|---|---|
| `9. Debug` | `Speed Readout` | bool | `false` | — | Mostra no Debug Overlay a velocidade real (m/s) do seu personagem e do personagem mais próximo, e os limites de velocidade que o jogo informa para cada um. Também grava uma linha no log a cada 2 segundos. Só mede; não muda nada no jogo. Precisa do Debug Overlay ligado. |

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `modded/Client/Features/SpeedReadoutFeature.cs` | CRIAR | Leitura e linha de log |
| `modded/Client/Features/DebugOverlayFeature.cs` | MODIFICAR | Chama `Sample`; total soma só mecânicas; área de texto maior |
| `modded/Client/Core/MobilityConfig.cs` | MODIFICAR | Chave da §3 |
| `modded/Client/Plugin.cs` | MODIFICAR | Registra o recurso; 0.4.0 |

## 5. Stubs de código

O próprio código, compilado em 2026-12-14 22:25 (cliente 0.4.0, 32.768 bytes; servidor 0.4.0, 0 avisos).

## 6. Riscos

- Custo: varredura de `AllAlivePlayersList` 4 vezes por segundo, só com a chave ligada; medido no próprio slot.
- A linha de log a cada 2 s aloca uma string; aceitável para chave de diagnóstico desligada por padrão.

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle — AP-01 | ✅ | Referências soltas no `OnDisable`; picos zerados no `OnEnable` |
| 2 | Filtro MainPlayer — AP-02 | N/A | Sem patch |
| 3 | Overrides — AP-03 | N/A | Sem patch |
| 5 | Estado entre raids | ✅ | `Active` nulo fora da sessão |
| 6 | ConfigEntry — AP-05 | ✅ | §3 |
| 9 | Membros no dump — AP-09 | ✅ | Linhas relidas em 2026-12-14 |

## Histórico

| Data | Evento |
|---|---|
| 2026-12-14 | Spec técnica criada junto com o código |
