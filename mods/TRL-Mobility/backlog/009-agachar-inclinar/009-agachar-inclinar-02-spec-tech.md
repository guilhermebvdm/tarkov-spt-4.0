# 009 — Agachar e inclinar · Spec Técnica

**Mod:** TRL-Mobility
**Spec funcional:** [009-agachar-inclinar-01-spec.md](009-agachar-inclinar-01-spec.md)
**Criado:** 2026-12-14

## 1. Estratégia

Dois recursos de mecânica em `modded/Client/Features/PoseSpeedFeature.cs`, sem patch:

- **Agachar/deitar:** o jogo lê, a cada troca de postura, `Physical.PoseLevelIncreaseSpeed.Value` e `PoseLevelDecreaseSpeed.Value` do próprio personagem ([MovementContext.cs:2227](../../../../references/eft-decompiled/Assembly-CSharp/EFT/MovementContext.cs#L2227)). São valores guardados (`GClass849<float>`, "Deferred" na tabela 4.1) cuja fórmula é o campo público `Func_0` ([GClass849-1.cs](../../../../references/eft-decompiled/Assembly-CSharp/GClass849-1.cs)), criados em [BasePhysicalClass.cs:803-804](../../../../references/eft-decompiled/Assembly-CSharp/BasePhysicalClass.cs#L803). O recurso troca a fórmula por outra que chama a original e multiplica o resultado, e marca o valor para ser recalculado (`SetDirty`). Ao desligar, devolve a fórmula original, só se a fórmula ainda for a nossa (o jogo zera `Func_0` ao descartar o personagem, `PlayerPhysicalClass.cs:573-574`).
- **Q/E:** `MovementContext.MaxTiltStep` (25, [MovementContext.cs:369](../../../../references/eft-decompiled/Assembly-CSharp/EFT/MovementContext.cs#L369)), que o jogo nunca regrava (§5.5 da reanálise). Guardado o original, gravado original × multiplicador, devolvido ao desligar.
- **Multiplicadores:** `pose.speed` e `lean.speed` da parte de servidor × ajuste do F12, limitados pelo servidor (`EssentialValue.Apply`, regra 10). Mudança do ajuste: recalcula e marca os valores para recálculo (`Reapply`). Mudança das chaves de ligar: reinicia os dois recursos.
- **Próprio personagem** (`PoseSpeedFeature`): o jogador local da sessão.
- **Bots** (`BotPoseSpeedFeature`, `NeedsLocalPlayer = false` para valer no headless): todos de `GameWorld.AllAlivePlayersList` ([GameWorld.cs:556](../../../../references/eft-decompiled/Assembly-CSharp/EFT/GameWorld.cs#L556)) ao ligar e os novos por `GameWorld.OnPersonAdd` (:991). Bot simulado aqui = personagem que não é o próprio e cujo `MovementContext` não é o `ObservedMovementContext` do FIKA (cópia recebida pela rede). `Player.IsAI` não serve: quando o jogo avisa a entrada do personagem, a marca de IA ainda não existe (review 02, PA-02-01). No convidado, os bots são cópias, então nada é tocado. Lista podada de bots mortos acima de 64.

Descartado: mudar `EFTHardSettings.POSE_CHANGING_SPEED` como o mod antigo (vale para todos os personagens, contra a regra 8 e a decisão do Guilherme).

## 2. Pontos de patch

Nenhum.

## 3. Novas propriedades F12 (BepInEx)

| Seção | Nome (EN) | Tipo | Padrão | Faixa | Tooltip (pt-BR) |
|---|---|---|---|---|---|
| `2. Crouch & Lean` | `Faster Crouch & Prone` | bool | `true` | — | Muda a velocidade de agachar, levantar e deitar do seu personagem. A velocidade base vem da parte de servidor; o ajuste abaixo multiplica a base. Vale só para o seu personagem; os outros jogadores veem a troca de postura na velocidade normal do jogo deles. |
| `2. Crouch & Lean` | `Crouch & Prone Speed Adjust` | float | `1` | 0,25–4 | Multiplica a velocidade base de agachar e deitar enviada pelo servidor. 1 = a base. O servidor limita o resultado. |
| `2. Crouch & Lean` | `Faster Lean (Q/E)` | bool | `true` | — | Muda a velocidade de inclinar o corpo com Q/E do seu personagem. A velocidade base vem da parte de servidor; o ajuste abaixo multiplica a base. Vale só para o seu personagem. |
| `2. Crouch & Lean` | `Lean Speed Adjust` | float | `1` | 0,25–5 | Multiplica a velocidade base de inclinar (Q/E) enviada pelo servidor. 1 = a base. O servidor limita o resultado. |
| `2. Crouch & Lean` | `Bots Too (Host/Headless)` | bool | `true` | — | Só tem efeito na máquina que simula os bots (jogo solo, anfitrião do FIKA sem headless, ou o headless). Ligada, os bots dessa máquina agacham, deitam e inclinam com as mesmas velocidades acima. Nunca muda o personagem de outro jogador; no convidado, não faz nada. |
| `9. Debug` | `Debug Log M-009 (Crouch & Lean)` | bool | `false` | — | Linhas de depuração do item 009. |

Valores no servidor (`EssentialsCatalog`): `pose.speed` base 1,5, ajuste 0,6667–3,3334 (final ×1 a ×5); `lean.speed` base 1,0, ajuste 1–5.

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `modded/Client/Features/PoseSpeedFeature.cs` | CRIAR | `PoseSpeed` (multiplicadores e `Handle` por personagem), recursos do próprio personagem e dos bots |
| `modded/Client/Core/MobilityConfig.cs` | MODIFICAR | Chaves da §3; eventos de mudança de chave e de ajuste |
| `modded/Client/Plugin.cs` | MODIFICAR | Registra os recursos; reinício e reaplicação; 0.6.0 |
| `modded/Server/EssentialsCatalog.cs` | MODIFICAR | `pose.speed`, `lean.speed` |

## 6. Fluxo de dados

```
Sync liga → Refresh (servidor × F12) → Handle por personagem: troca a fórmula, grava MaxTiltStep
F12 ajuste → Refresh → Handle.Reapply (SetDirty, MaxTiltStep)
F12 chave Faster... → os dois recursos desligam (Restore) → Sync liga de novo
Bot novo → OnPersonAdd → Handle
Fim da sessão → Restore em todos
```

## 7. Riscos

- Se o jogo recriar `Physical` ou o `MovementContext` de um personagem no meio da raid, o efeito some nele até a próxima sessão (não visto no código).
- Os outros veem a postura na velocidade do jogo deles (spec funcional); a inclinação aparece certa.
- Com o StancesAndMobility e o multiplicador dele, as velocidades se multiplicam.

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle — AP-01 | ✅ | `Restore` no `OnDisable`; evento `OnPersonAdd` desinscrito |
| 2 | Filtro MainPlayer — AP-02 | ✅ | Próprio personagem pela sessão; bots só os simulados aqui |
| 3 | Overrides — AP-03 | ✅ | `ObservedMovementContext.SmoothPoseLevel` do FIKA não lê os valores trocados (efeito só na máquina que calcula; registrado) |
| 5 | Estado entre raids | ✅ | Lista de bots limpa no `OnDisable` |
| 6 | ConfigEntry — AP-05 | ✅ | §3 |
| 8 | Caches — AP-08 | ✅ | Fórmula marcada para recálculo a cada mudança |
| 9 | Membros no dump — AP-09 | ✅ | Linhas relidas em 2026-12-14 |

## Histórico

| Data | Evento |
|---|---|
| 2026-12-14 | Spec técnica criada junto com o código |
| 2026-12-14 | Detecção de bot sem `IsAI` (review 02) |
