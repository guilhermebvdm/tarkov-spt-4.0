# Convivência com o TRL-StancesAndMobility

> **Data:** 2026-12-14<br>
> **Status:** 🟢 Vivo<br>
> **Responsáveis:** Guilherme<br>
> **Referências:** [01-reanalise-e-arquitetura.md](./01-reanalise-e-arquitetura.md)<br>

---

O TRL-Handling assume aos poucos a metade de arma do TRL-StancesAndMobility (decisão D-3: o StancesAndMobility continua instalado, e cada parte dele é desligada pelo F12). Este guia lista as chaves do F12 do StancesAndMobility 2.29.x e o valor que deixa cada parte igual ao jogo sem ele.

Regra de uso: só desligue uma parte quando o TRL-Handling tiver a parte que a substitui (coluna "Substituída por"). Até lá, a parte continua funcionando no StancesAndMobility.

Fonte: `mods/TRL-StancesAndMobility/modded/Plugin.cs` (linha do nome da chave). Seção = nome exibido no F12.

## Posturas (troca entre Stance 0 a 3)

| Seção | Chave | Padrão | Valor que desliga | Linha | Substituída por |
|---|---|---|---|---|---|
| Stance Cycle & Hotkeys | `Include Stance 0 - Vanilla in Cycle` | true | true | 539 | H-002 (dono da postura e teclas) |
| Stance Cycle & Hotkeys | `Enable Stance 1 - High Ready in Cycle` | true | false | 550 | idem |
| Stance Cycle & Hotkeys | `Enable Stance 2 - Low Ready in Cycle` | true | false | 558 | idem |
| Stance Cycle & Hotkeys | `Enable Stance 3 - Custom in Cycle` | true | false | 566 | idem |
| Stance Cycle & Hotkeys | `Stance Toggle Hotkey` | None | None | 574 | idem |
| Stance Cycle & Hotkeys | `Stance 0 - Vanilla Hotkey` · `Stance 1 - High Ready Hotkey` · `Stance 2 - Low Ready Hotkey` · `Stance 3 - Custom Hotkey` | None | None | 771, 782, 795, 807 | idem |
| Stance Cycle & Hotkeys | `Enable Mouse Wheel Stance Cycle` | true | false | 582 | idem |
| Stance Cycle & Hotkeys | `Start In Low Ready On Raid Begin` | true | false | 842 | idem |

Com as Stances 1 a 3 fora do ciclo e sem teclas, o personagem fica sempre na Stance 0 "Vanilla".

## Limite de velocidade

| Seção | Chave | Padrão | Valor que desliga | Linha | Substituída por |
|---|---|---|---|---|---|
| Stance 0 - Vanilla | `Stance 0 Modifies Movement Speed` | true (limita a 80%) | false | 1847 | H-026 |

A Stance 0 limita a velocidade a 80% por padrão (`Plugin.cs:54`). Sem esta chave em false, o personagem anda mais devagar que no jogo sem o mod, mesmo com as posturas desligadas.

## Movimento da arma

| Seção | Chave | Padrão | Valor que desliga | Linha | Substituída por |
|---|---|---|---|---|---|
| Stance Transition & Kick | `Stance Kick Intensity (Toward the Chest)` | -0.025 | 0 | 628 | H-006 |
| Stance Transition & Kick | `Straighten Weapon On Canted Sights` | false | false (ligada nos dois mods, endireita duas vezes) | 656 | H-003 |
| Camera Position | `Enable Camera Position` | true | false | 501 | H-003 |

O waypoint de mira (`Stance N ADS Waypoint`, nas seções de cada postura) só age a partir das Stances 1 a 3 e não existe na Stance 0: sem as posturas, não precisa mexer.

## Mira

| Seção | Chave | Padrão | Valor que desliga | Linha | Substituída por |
|---|---|---|---|---|---|
| Stance Transition & Kick | `ADS Speed Compression (%)` | 0 | 0 (ligada nos dois mods, comprime duas vezes) | 748 | H-004 |
| ADS Default Values (Advanced) | `Reset Positions When Aiming` | true | manter | 855 | — |
| ADS Default Values (Advanced) | `ADS Pitch`, `ADS Yaw`, `ADS Roll`, `ADS Forward/Backward`, `ADS Up/Down`, `ADS Sideways` | 0 | 0 | 863-903 | — |

Com `Reset Positions When Aiming` ligado e os seis valores de ADS em 0, a pose ao mirar é zero, igual à Stance 0 (`StanceManager.cs:818-820`, `:845-847`). Não precisa mexer se os valores estiverem no padrão.

## Outras partes de arma

| Seção | Chave | Padrão | Valor que desliga | Linha | Substituída por |
|---|---|---|---|---|---|
| Weapon Mount (Passive) | `Enable Passive Mount` | true | false | 1067 | H-010 |
| Weapon Inspection | `Enable Magazine Check Delay` | true | false | 479 | H-011 |
| Manual Chambering | `Enable Manual Chambering` | false | false | 320 | H-012 em diante |

## O que o guia não resolve

- **Stamina de braço:** a Stance 0 gasta stamina de braço com multiplicador 0,5 (`Plugin.cs:54`, seção `Stamina Management`). Continua assim até o H-025, que precisa de uma chave nova no código do StancesAndMobility (autorização pendente).
- **Custo por quadro:** o patch de pose do StancesAndMobility continua rodando a cada quadro (`Patches/ApplyComplexRotationPatch.cs:198-218`), mas na Stance 0 escreve a mesma pose do jogo (leitura de código, não medido em jogo). O guia desliga o comportamento, não o custo.
- **Entre raids:** a mola de pose do StancesAndMobility não volta a zero entre raids. Se a raid anterior terminou fora da Stance 0, pode haver um retorno breve da arma no início da próxima.
- **Câmera:** os dois mods gravam a mesma posição da câmera, e os valores de fábrica são iguais. Desligar a do StancesAndMobility antes de entrar na raid: mudada no meio dela, ele regrava a câmera por cima do TRL-Handling. Com o FOVFix instalado, nenhuma das duas chaves tem efeito: ele grava a posição da câmera a cada quadro.
- **Ordem dos patches de pose:** o StancesAndMobility reescreve a pose a cada quadro; o TRL-Handling foi registrado para rodar depois dele e antes do BodyCamera. Se uma postura não mover a arma com os dois instalados, conferir essa ordem primeiro.
- **Entrada na mira com o BodyCamera:** o balanço que ele soma à arma entra girado na conta da câmera enquanto a postura sai; pode haver um desvio pequeno e curto da câmera (não medido).
- **FOVFix:** com a velocidade de câmera dele diferente de 1 para lado e altura, a postura e a câmera deixam de terminar juntas ao mirar.

Nada deste guia foi testado em jogo ainda.

## Histórico de Alterações

| Data | Autor | Alteração |
|---|---|---|
| 2026-12-14 | Claude | Criado no H-001, a partir do `Plugin.cs` do StancesAndMobility 2.29.x |
| 2026-12-14 | Claude | H-003: câmera, mira lateral e ordem dos patches de pose |
| 2026-12-15 | Claude | H-004: compressão da mira nos dois mods; FOVFix e a posição da câmera |
| 2026-12-15 | Claude | Review do H-004: BodyCamera e FOVFix ao mirar |
