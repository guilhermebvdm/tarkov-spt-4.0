# 006 — Inércia só no corpo · Spec Técnica

**Mod:** TRL-Mobility
**Spec funcional:** [006-inercia-so-corpo-01-spec.md](006-inercia-so-corpo-01-spec.md)
**Criado:** 2026-12-14

## 1. Estratégia

O plano da reanálise (§5.3) tinha três patches, um deles num getter que o compilador poderia embutir. A leitura do código mostrou um caminho com **um patch só**, sem esse risco:

- `PlayerPhysicalClass.OnWeightUpdated` ([PlayerPhysicalClass.cs:951-990](../../../../references/eft-decompiled/Assembly-CSharp/PlayerPhysicalClass.cs#L951)) calcula a inércia a partir do peso, calcula os valores do corpo e, **antes de terminar**, avisa o `MovementContext` (`method_3`), que calcula a velocidade de virar a arma (`WeaponFlipSpeed`) e os valores de inclinar, andar e frear ([MovementContext.cs:1931-1942](../../../../references/eft-decompiled/Assembly-CSharp/EFT/MovementContext.cs#L1931)).
- Um postfix nesse método roda depois de a arma já ter sido calculada com a inércia do jogo: grava a inércia ajustada e refaz só os valores do corpo (arrancada de corrida, arrancada, troca de direção lateral e diagonal, inclinar, andar e frear). A arma fica com o valor do jogo.
- Os outros leitores do corpo (aceleração em prone, pulo, virada na corrida) leem a inércia na hora de usar, então já recebem a ajustada, sem patch no getter.
- Ajuste (0.12.0): `max(I, I + força × (teto − I))`. O teto fica abaixo de 1 porque a aceleração da corrida no jogo é 1 menos a inércia (`SprintAccelerationLimits`, [MovementContext.cs:2544](../../../../references/eft-decompiled/Assembly-CSharp/EFT/MovementContext.cs#L2544)). Até a 0.11.1 era `Lerp(I, 1, força)`. Ligar, desligar e mudar a força chamam `OnWeightUpdated` para cada personagem afetado.
- Personagem com "Use Inertia" desligado no FIKA (`NoInertiaMovementContext`): ignorado (§5.3, risco c).

## 2. Pontos de patch

| Alvo | Tipo | Frequência |
|---|---|---|
| `PlayerPhysicalClass.OnWeightUpdated` (:951) | Postfix | Quando o peso muda (equipamento), não por quadro |

## 3. Propriedades F12 e servidor

| Seção | Nome (EN) | Tipo | Padrão | Faixa | Efeito |
|---|---|---|---|---|---|
| `5. Inertia` | `Body Inertia` | bool | `true` | — | Liga a inércia do corpo |
| `5. Inertia` | `Inertia Strength Adjust` | float | `0` | −0,3–0,7 | Soma à força base |
| `5. Inertia` | `Inertia Cap Adjust` | float | `0` | −0,6–0,2 | Soma ao teto base |
| `5. Inertia` | `Bots Too (Host/Headless)` | bool | `false` | — | Bots de quem os simula |

Servidor: `inertia.strength` base 0,3 (final 0 a 1); `inertia.cap` base 0,7 (final 0,1 a 0,9).

## 4. Arquivos do mod

| Arquivo | Ação |
|---|---|
| `modded/Client/Features/InertiaFeature.cs` | CRIAR |
| `modded/Client/Core/MobilityConfig.cs`, `Plugin.cs` | MODIFICAR |
| `modded/Server/EssentialsCatalog.cs` | MODIFICAR |

## 7. Riscos

- Leitura do código, não medido. O teste 006-1 a 006-5 confere.
- A curva global de aceleração `MovementAccelerationRange` fica a do jogo: cada personagem a regrava ao mudar de peso (risco b da §5.3).

## Histórico

| Data | Evento |
|---|---|
| 2026-12-14 | Spec técnica criada junto com o código; troca os três patches do §5.3 por um |
| 2026-12-14 | Conta com força e teto; padrão ligado; bots desligados (0.12.0) |
