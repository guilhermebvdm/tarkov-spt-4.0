# 004 — Transição por curvas · As-Built

**Mod:** TRL-Handling
**Spec funcional:** [004-transicao-curvas-01-spec.md](004-transicao-curvas-01-spec.md)
**Spec técnica:** [004-transicao-curvas-02-spec-tech.md](004-transicao-curvas-02-spec-tech.md)
**Última review técnica:** [004-transicao-curvas-03-spec-tech-review-01.md](004-transicao-curvas-03-spec-tech-review-01.md)
**Build inicial:** 2026-12-15

> Documentação **pós-implementação**. Quando diverge da spec técnica, este documento ganha.

Versão 0.5.1 (cliente e servidor). Compilado sem instalar: cliente Release `builds/client/TRL-Handling.dll` (68608 bytes), servidor `builds/server/TRL-Handling.Server.dll` (20480 bytes; só `config/values.json` mudou), cliente Debug em `builds/debug/`. 0 erros e 0 avisos. **Nada testado em jogo** (T-004-01 a T-004-11). O custo por quadro no jogo não foi medido.

Bônus de uso: as curvas não têm chave própria e contam como `posture`; `ADS Speed Compression (%)` fica fora.

## Arquivos alterados (build inicial)

| Ação | Path | Resumo |
| --- | --- | --- |
| CRIADO | `mods/TRL-Handling/modded/Core/MonotoneCurve.cs` | Curva de um canal |
| CRIADO | `mods/TRL-Handling/modded/Core/CurveTable.cs` | Conjuntos de curvas e duração da mira |
| CRIADO | `mods/TRL-Handling/modded/Core/PoseMotion.cs` | Movimento dos canais, testável fora do jogo |
| CRIADO | `mods/TRL-Handling/modded/Core/TransitionRuler.cs` | Régua no log |
| CRIADO | `mods/TRL-Handling/modded/Features/AdsSpeedFeature.cs` | Compressão da velocidade de mira |
| MODIFICADO | `mods/TRL-Handling/modded/Core/PoseEngine.cs`, `PoseTable.cs`, `Patches/PosePatches.cs`, `Features/PoseFeature.cs`, `Features/CameraPositionFeature.cs` | Curvas, câmera ao mirar, patches, aviso do FOVFix |
| MODIFICADO | `mods/TRL-Handling/modded/Core/HandlingConfig.cs`, `ItemLog.cs`, `Plugin.cs`, `TRL-Handling.csproj`, `Server/*` | Chave, log H-004, registro, valores, versão |
| MODIFICADO | `mods/TRL-Handling/README.md`, `CHANGELOG.md`, `PROPRIEDADES.md`, `docs/02`, `docs/03` | Documentação e testes |

## PA-NN-MM resolvidos durante o build

| ID | Categoria · Impacto | Resumo da resolução |
| --- | --- | --- |
| PA-01-01 | C · 🟡 | Câmera no ombro esquerdo |
| PA-01-02, 03 | C/B · 🟡 | Sem parada seca nem engasgo ao interromper |
| PA-01-04, 05, 06, 08, 09, 11 | 🟢 | Parede, relógio, ordem dos patches, compressão, validação e régua |
| PA-01-07, 10 | 🟢 | Limites com BodyCamera e FOVFix registrados |

## Mudanças posteriores

(vazio inicialmente — preenchido por `/apply-code-review`)

## Histórico

| Data | Evento |
| --- | --- |
| 2026-12-15 | Build concluído via `/code-mod` |
