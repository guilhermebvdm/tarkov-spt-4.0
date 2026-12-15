# 003 — Motor de pose · As-Built

**Mod:** TRL-Handling
**Spec funcional:** [003-motor-pose-01-spec.md](003-motor-pose-01-spec.md)
**Spec técnica:** [003-motor-pose-02-spec-tech.md](003-motor-pose-02-spec-tech.md)
**Última review técnica:** [003-motor-pose-03-spec-tech-review-01.md](003-motor-pose-03-spec-tech-review-01.md)
**Build inicial:** 2026-12-14

> Documentação **pós-implementação**. Quando diverge da spec técnica, este documento ganha.

Versão 0.4.1 (cliente e servidor). Compilado sem instalar: cliente Release `builds/client/TRL-Handling.dll` (55808 bytes), servidor `builds/server/TRL-Handling.Server.dll` (20480 bytes; só `config/values.json` mudou), cliente Debug em `builds/debug/`. 0 erros e 0 avisos. **Nada testado em jogo** (T-003-01 a T-003-18). O custo por quadro não foi medido.

Bônus de uso: o motor não tem chave própria e conta como `posture`; `Enable Camera Position` e `Straighten Weapon On Canted Sights` ficam fora (conforto).

## Arquivos alterados (build inicial)

| Ação | Path | Resumo |
| --- | --- | --- |
| CRIADO | `mods/TRL-Handling/modded/Core/PoseTable.cs` | Poses do servidor, com batentes |
| CRIADO | `mods/TRL-Handling/modded/Core/PoseEngine.cs` | Alvo, transição provisória, contas, cotovelos |
| CRIADO | `mods/TRL-Handling/modded/Features/PoseFeature.cs` | Liga o motor com `Enable Stances` |
| CRIADO | `mods/TRL-Handling/modded/Features/CameraPositionFeature.cs` | Posição da câmera em primeira pessoa |
| CRIADO | `mods/TRL-Handling/modded/Patches/PosePatches.cs` | Postfix da pose, entre o StancesAndMobility e o BodyCamera |
| MODIFICADO | `mods/TRL-Handling/modded/Core/HandlingConfig.cs`, `ItemLog.cs`, `Plugin.cs`, `TRL-Handling.csproj`, `Server/*` | Chaves, log H-003, registro, valores, versão |
| MODIFICADO | `mods/TRL-Handling/README.md`, `CHANGELOG.md`, `PROPRIEDADES.md`, `docs/02`, `docs/03` | Documentação e testes |

## PA-NN-MM resolvidos durante o build

| ID | Categoria · Impacto | Resumo da resolução |
| --- | --- | --- |
| PA-01-01 | C · 🟡 | Ponto de giro da coronha refeito por transição e ao dobrar a coronha |
| PA-01-02 | B · 🟡 | Mergulho da câmera ao mirar: vai para o H-004 |
| PA-01-06 | A · 🟢 | Postura sai no tiro às cegas |
| PA-01-03, 04, 05, 07, 08 | 🟢 | Registro em spec, testes ou no H-005 |

## Mudanças posteriores

(vazio inicialmente — preenchido por `/apply-code-review`)

## Histórico

| Data | Evento |
| --- | --- |
| 2026-12-14 | Build concluído via `/code-mod` |
