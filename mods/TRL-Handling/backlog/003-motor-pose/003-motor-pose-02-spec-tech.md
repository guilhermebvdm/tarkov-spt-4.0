# 003 — Motor de pose · Spec Técnica

**Mod:** TRL-Handling
**Spec funcional:** [003-motor-pose-01-spec.md](003-motor-pose-01-spec.md)
**Criado:** 2026-12-14
**Versão-alvo:** SPT 4.0.13 / EFT 0.16.9 / mod 0.4.0

Os stubs são o código: ele foi escrito e compilado junto com esta spec e passa por revisão independente antes de fechar. Memória do mod: não existe. Docs lidos: `spt-antipatterns.md`. `PWA` = `EFT.Animations/ProceduralWeaponAnimation.cs`; caminhos do jogo relativos a `references/eft-decompiled/Assembly-CSharp/`.

## 1. Estratégia

Um postfix em `ProceduralWeaponAnimation.ApplyComplexRotation`, o método em que o jogo termina de montar a posição e o giro da arma no quadro. O postfix lê a pose pronta do osso da arma (`WeaponRootAnim`), soma a diferença da postura e escreve uma vez. Nada do que o jogo calculou é refeito. O postfix é mais barato e mais estável que um transpiler, e a escrita relativa preserva recuo, balanço e o alinhamento da mira.

## 2. Pontos de patch e ganchos

| Alvo | Tipo | Referência | Uso |
|---|---|---|---|
| `PWA.ApplyComplexRotation(float)` | postfix, `[HarmonyAfter("ApplyComplexRotationPatch")]`, `[HarmonyBefore("BodyCamWeaponKickPatch")]` | `PWA:1749-1776` | Soma a diferença da postura. Não virtual. Também roda para bot e observado em arma fixa (`StationaryStateClass.cs:105`): filtro por `ReferenceEquals` com a instância do jogador local |
| `Player.OnHandsControllerChanged` | evento | `EFT/Player.cs:25532` | Arma nova: diferença volta a zero |
| `TurnAwayEffector.LElbowShift_1/RElbowShift_1` | campos públicos | `TurnAwayEffector.cs:139-142`; lidos em `EFT/Player.cs:27116-27133` | Desvio dos cotovelos, sem patch no método de nome gerado |
| `PlayerSpring.CameraOffset` | campo público | lido em `PWA:1308`, `:2051`; nenhum código do jogo grava | Posição da câmera, sem patch |

**Ordem dos três mods.** O StancesAndMobility reescreve a pose inteira a cada quadro, mesmo na Stance 0 (`SAM/Patches/ApplyComplexRotationPatch.cs:395-396`), então precisa rodar **antes**; o BodyCamera soma a dele e precisa rodar **depois**. Prioridade alta no Harmony faria o StancesAndMobility apagar a postura. O `ModulePatch` respeita os atributos postos no método; a pesquisa testou a ordem com a `0Harmony.dll` do jogo, inclusive religando cada patch. Os nomes são os IDs do Harmony: nome curto da classe do patch.

## 3. Contas

`C` = rotação do `CameraContainer` (mesma rotação da raiz das mãos, `EFT/MovementContext.cs:554-562`; a câmera principal inclui olhar livre, inclinação e recuo). `P` = ponto de giro, vetor do osso ao ponto, no espaço do osso.

- giro em eixos da câmera: `L = AngleAxis(−tomba, frente) · AngleAxis(−sobe, direita) · AngleAxis(aponta, cima)`; em mundo: `T = C · L · C⁻¹`
- `rot' = T · rot`
- `pos' = pos + C · deslocamento + rot·P − T · (rot·P)`: o ponto de giro só se desloca pelo deslocamento

Conferido com um script de cálculo, fora do jogo: os três sinais batem com a spec funcional; em 2000 casos aleatórios o ponto de giro se moveu no máximo 1e-14 m; as três poses de fábrica dão a mesma pose do StancesAndMobility com diferença máxima de 0,7 mm e 0,0° (com o ponto de giro da AK-74M; em outras armas o ponto muda e a posição difere: mediana de 17,5 mm nas 163 armas do jogo, 64 mm em pistolas, 115 mm na UMP).

**Ponto de giro**, calculado no início de cada transição e congelado até a próxima (o do jogo muda ao mirar, `PWA:1221-1250`): coronha = `RotationCenter`, ou `RotationCenterWoStock` quando o jogo aproxima a arma sem coronha (`PWA:1755`); cano = `HandsContainer.Fireport`; mão direita = marcador `weapon_R_IK_marker` da arma (`TransformLinks.cs:97`; o osso da palma só é resolvido depois no quadro).

**Transição provisória:** `s = u²(3 − 2u)`, `u = tempo / duração`, com `Time.deltaTime` limitado a 0,1 s por quadro. O tempo que o jogo passa ao método não serve: soma mais que o tempo real acima de 60 FPS (`EFT/Player.cs:26255`). No fim, a diferença recebe o alvo exato.

**Cotovelos:** o jogo só zera os campos em quadro com passo de física (`TurnAwayEffector.cs:253`). O motor guarda o valor do jogo e o que escreveu; se o campo ainda tem o que escreveu, parte do valor guardado. Assim não acumula.

## 4. Valores do servidor

Escalares do H-034, sem mudança de código no servidor: `pose.sN.side|up|forward|muzzleUp|muzzleRight|rollCw|pivot|seconds`, `pose.sN.elbowL|elbowR.side|up|forward` (N = 1 a 3), `pose.s0.seconds`, `pose.aim.seconds`, `camera.side|up|forward`. `pivot`: 0 coronha, 1 mão direita, 2 cano. Valor ausente: o recurso não liga na sessão e o aviso diz qual falta.

De fábrica (as posturas do Guilherme no StancesAndMobility estão nos padrões dele; conferi o arquivo de config):

| Postura | Lado | Altura | Frente | Cano sobe | Cano aponta | Tomba | Giro |
|---|---|---|---|---|---|---|---|
| 1 High Ready | 0,035 | −0,158 | −0,022 | 34 | 10 | −5 | coronha |
| 2 Low Ready | 0,036 | 0,031 | −0,038 | −25 | −8 | 0 | coronha |
| 3 Custom | −0,050 | 0 | −0,013 | 0 | −30 | 0 | coronha |

Transição 0,35 s entre posturas e 0,20 s na mira. Câmera: 0 / 0,02 / 0.

## 5. Novas propriedades F12

| Seção | Chave | Tipo | Padrão | Faixa | Tooltip (pt-BR) |
|---|---|---|---|---|---|
| `2. Stances` | `Straighten Weapon On Canted Sights` | bool | `false` | — | Ver `PROPRIEDADES.md` |
| `3. Camera` | `Enable Camera Position` | bool | `true` | — | idem |
| `3. Camera` | `Camera Sideways Offset`, `Camera Up/Down Offset`, `Camera Forward/Backward Offset` | float | `0` | -0,1 a 0,1 m | idem |
| `9. Debug` | `Debug Log H-003 (Pose Engine)` | bool | `false` | — | idem |

## 6. Arquivos do mod

| Ação | Arquivo | Resumo |
|---|---|---|
| CRIAR | `modded/Core/PoseTable.cs` | Lê as poses do documento do servidor e aplica os batentes (±60°, ±0,5 m) |
| CRIAR | `modded/Core/PoseEngine.cs` | Alvo, transição provisória, contas da §3, cotovelos, valor inválido |
| CRIAR | `modded/Features/PoseFeature.cs` | Liga o motor com `Enable Stances`, depois do dono da postura |
| CRIAR | `modded/Features/CameraPositionFeature.cs` | Posição da câmera; guarda e devolve o valor do jogo |
| CRIAR | `modded/Patches/PosePatches.cs` | Postfix da §2 |
| MODIFICAR | `modded/Core/HandlingConfig.cs`, `Core/ItemLog.cs`, `Plugin.cs`, `Server/config/values.json` | Chaves, log H-003, registro, valores, versão 0.4.0 |

## 7. Fluxo de dados

tecla → `PostureOwner.Current` (H-002) → `PoseEngine.UpdateTarget` (mira e arma nas mãos) → `Advance` → postfix em `ApplyComplexRotation` → BodyCamera soma a dele → `AvoidObstacles` soma o recolhimento na parede (`PWA:1824-1836`) → câmera recalculada (`PWA:2257-2261`) → pose copiada para o corpo (`EFT/Player.cs:26256-26257`) → braços e mãos seguem a arma.

## 8. Riscos e dependências

- **Nada foi testado em jogo.** Sinal de **frente**: o eixo Y do osso aponta para trás (`PWA:1655`, `TurnAwayEffector.cs:253-270`), ao contrário do texto do F12 do StancesAndMobility. Conferir no T-003-02.
- **Arma no ombro esquerdo:** o jogo mistura a pose com outra e pode deformar a postura (`EFT/PlayerBones.cs:328-410`). Conferir no T-003-08.
- **Campo de visão alto:** o jogo muda a escala de profundidade do tórax (`EFT/Player.cs:26436-26440`). Conferir em 50 e 75.
- **Renomear** as classes de patch do StancesAndMobility ou do BodyCamera desfaz a ordem sem aviso.
- **`Straighten Weapon On Canted Sights` ligada nos dois mods** endireita duas vezes; registrado no guia de convivência.
- **Câmera com o StancesAndMobility:** os dois gravam o mesmo campo. Os valores de fábrica são iguais; o guia manda desligar a chave dele.
- **Apoio ativo:** a trava do H-002 leva a postura a 0, e o motor termina de levar a diferença a zero. **Arma fixa:** a diferença zera na troca de mãos, sem saída suave.
- **Câmera ao mirar:** entre o início da mira e a diferença chegar a zero, a câmera segue a mira ainda deslocada e mergulha por um instante (PA-01-02). Resolvido no H-004.

## 9. Checklist de implementação

- [x] `PoseTable`, valores no `values.json`
- [x] `PoseEngine`
- [x] `PoseFeature`, `WeaponPosePatch`, registro depois do `StancesFeature`
- [x] `CameraPositionFeature` e chaves
- [x] Versão 0.4.0; Release e Debug com 0 erros e 0 avisos
- [x] PROPRIEDADES, CHANGELOG, README, convivência, testes

## 10. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid — AP-01 | ✅ | `OnEnable`/`OnDisable` da base H-001; motor novo a cada ligação |
| 2 | Filtro MainPlayer/Fika — AP-02 | ✅ | `ReferenceEquals(__instance, engine.Pwa)` em `PosePatches.cs` |
| 3 | Alvos ofuscados/virtuais — AP-03 | ✅ | Alvo não virtual e sem nome gerado; cotovelo por campo público |
| 4 | API canônica — AP-04 | ✅ | Escreve só transform da arma, desvio de cotovelo e `CameraOffset`; não muda estado de jogo |
| 5 | Estado entre raids | ✅ | Estado só na instância do motor, descartada no `OnDisable`; câmera devolvida |
| 6 | Semântica de cada ConfigEntry — AP-05 | ✅ | §5; deslocamento sobre a base, limitado pelo servidor |
| 7 | Re-invocação de método patcheado — AP-07 | N/A | O postfix não chama o alvo |
| 8 | Caches validados contra o contexto — AP-08 | ✅ | Troca de arma zera o motor; osso relido por quadro; ponto de giro por transição |
| 9 | Patch-point reconfirmado — AP-09 | ✅ | `PWA:1749-1776` e `TurnAwayEffector.cs:253` lidos em 14/12/2026 |
| 10 | Skill EFT como lever — AP-10 | N/A | Nenhuma |
| 11 | Pacote FIKA próprio — AP-11 | N/A | Nenhum pacote (H-007) |

## Revisão 01 aplicada (2026-12-14)

Os 8 pontos da [review 01](003-motor-pose-03-spec-tech-review-01.md), versão 0.4.1. Mudam o código:
- ponto de giro da coronha: `CheckShouldMoveWeaponCloser` uma vez por transição, e transição refeita quando a coronha dobra ou abre (PA-01-01);
- a postura sai no tiro às cegas (`BlindfireBlender.Target`, PA-01-06).

## Histórico

| Data | Evento |
| --- | --- |
| 2026-12-14 | Spec técnica criada com o código 0.4.0 |
| 2026-12-14 | Review 01 aplicada (PA-01-01 a PA-01-08), 0.4.1 |
