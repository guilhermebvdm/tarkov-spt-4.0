# 004 — Correr agachado · Spec Técnica

**Mod:** TRL-Mobility
**Spec funcional:** [004-correr-agachado-01-spec.md](004-correr-agachado-01-spec.md)
**Criado:** 2026-12-14

## 1. Estratégia

Mesma lógica do C6 (`mods/TRL-StancesAndMobility/modded/Patches/CrouchRunPatch.cs`), reescrita:

- **Tecla:** prefixo em `RunStateClass.EnableSprint` ([RunStateClass.cs:401-416](../../../../references/eft-decompiled/Assembly-CSharp/RunStateClass.cs#L401)): só para o próprio personagem (comparação por referência com o `MovementContext` guardado), abaixo do nível de postura, repete a parte "manter corrida" do original sem o `SetPoseLevel(1f)` e pula o original. `ProneMoveStateClass` herda esse método sem sobrescrever; deitado, segue o original.
- **Estado de corrida em pé:** `SprintStateClass.EnableSprint` sobrescreve sem chamar a base ([SprintStateClass.cs:97-100](../../../../references/eft-decompiled/Assembly-CSharp/SprintStateClass.cs#L97)); um postfix ressincroniza "tecla segurada" (defeito de 2026-09-09 do mod antigo).
- **Velocidade:** o postfix único em `MaxSpeed` (`Patches/SpeedPatches.cs`, compartilhado com o 003) chama `CrouchRun.OnMaxSpeed` só para o próprio personagem: decide pelo movimento real (tecla segurada, postura abaixo do nível, fora de prone, direção não nula) e devolve o multiplicador. Os efeitos por quadro (braços, `PlayerAnimatorEnableSprint`, MovementContext.cs:3832; sobretaxa pelo canal nativo de consumo, `GClass774.AddConsumption`, GClass774.cs:281) avançam uma vez por quadro.
- **Valores:** `crouchrun.speed` (×1,25), `crouchrun.pose` (0,5), `crouchrun.stamina` (0/s) do servidor, com ajuste do F12.

## 2. Pontos de patch

| Alvo | Tipo | Motivo |
|---|---|---|
| `RunStateClass.EnableSprint` (RunStateClass.cs:401) | Prefix | Manter a postura |
| `SprintStateClass.EnableSprint` (SprintStateClass.cs:97) | Postfix | Ressincronizar a tecla |
| `MovementContext.MaxSpeed` getter (:910) | Postfix compartilhado | Velocidade e efeitos por quadro |

## 3. Novas propriedades F12

| Seção | Nome (EN) | Tipo | Padrão | Faixa | Tooltip (pt-BR) |
|---|---|---|---|---|---|
| `4. Walk & Sprint` | `Crouch Run` | bool | `true` | — | Segurar a tecla de correr agachado mantém o personagem agachado e aumenta a velocidade, em vez de levantá-lo. Gasta a stamina de corrida do jogo. Desligada, segurar correr agachado levanta o personagem, como no jogo. Vale só para o seu personagem. |
| `4. Walk & Sprint` | `Crouch Run Speed Adjust` | float | `1` | 0,5–2 | Multiplica a velocidade base de correr agachado enviada pelo servidor (×1,25). 1 = a base. O servidor limita o resultado. |
| `4. Walk & Sprint` | `Crouch Run Pose Threshold Adjust` | float | `0` | −0,5–0,5 | Soma ao nível de postura base (0,5) abaixo do qual o correr agachado age. Acima dele, a tecla de correr levanta e corre normal, como no jogo. O servidor limita o resultado. |
| `4. Walk & Sprint` | `Crouch Run Stamina Surcharge` | float | `0` | 0–30 | Gasto extra de stamina por segundo ao correr agachado, somado ao gasto normal de corrida. 0 = só o gasto do jogo. O servidor limita o resultado. |
| `9. Debug` | `Debug Log M-004 (Crouch Run)` | bool | `false` | — | Linhas de depuração do item 004 (início e fim de cada corrida agachada). |

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `modded/Client/Features/CrouchRunFeature.cs` | CRIAR | Recurso, dois patches próprios, efeitos por quadro |
| `modded/Client/Patches/SpeedPatches.cs` | CRIAR | Postfix único de `MaxSpeed` e de limites, movidos do 003 |
| `modded/Client/Features/WalkSprintFeature.cs` | MODIFICAR | Usa os patches compartilhados |
| `modded/Client/Core/MobilityConfig.cs`, `Plugin.cs` | MODIFICAR | Chaves; 0.8.0 |
| `modded/Server/EssentialsCatalog.cs` | MODIFICAR | `crouchrun.*` |

## 7. Riscos

- A animação de braços abaixados é local; como os outros a veem no FIKA não foi verificado.
- O efeito por quadro depende de alguém ler `MaxSpeed` do próprio personagem a cada quadro (o jogo lê ao mover; leitura do código, não medido). Parado, ninguém precisa do efeito.

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle — AP-01 | ✅ | `CrouchRun.Reset` no `OnDisable` (braços, sobretaxa, tecla) |
| 2 | Filtro MainPlayer — AP-02 | ✅ | Referência na primeira linha dos três patches |
| 3 | Overrides — AP-03 | ✅ | `SprintStateClass` coberto por postfix próprio; `ProneMoveStateClass` não sobrescreve |
| 5 | Estado entre raids | ✅ | Estado estático zerado no `OnEnable` e `OnDisable` |
| 6 | ConfigEntry — AP-05 | ✅ | §3 |
| 9 | Membros no dump — AP-09 | ✅ | Linhas relidas em 2026-12-14 |

## Histórico

| Data | Evento |
|---|---|
| 2026-12-14 | Spec técnica criada junto com o código |
| 2026-12-14 | `Crouch Run` ligada por padrão (0.12.3) |
