# 002 — Dono da postura e teclas · As-Built

**Mod:** TRL-Handling
**Spec funcional:** [002-dono-postura-teclas-01-spec.md](002-dono-postura-teclas-01-spec.md)
**Spec técnica:** [002-dono-postura-teclas-02-spec-tech.md](002-dono-postura-teclas-02-spec-tech.md)
**Última review técnica:** [002-dono-postura-teclas-03-spec-tech-review-01.md](002-dono-postura-teclas-03-spec-tech-review-01.md)
**Build inicial:** 2026-12-14

> Documentação **pós-implementação**. Quando diverge da spec técnica, este documento ganha.

Versão 0.3.1 (cliente e servidor). Compilado sem instalar: cliente Release `builds/client/TRL-Handling.dll` (45568 bytes), servidor `builds/server/TRL-Handling.Server.dll` (20480 bytes, sem mudança de código), cliente Debug em `builds/debug/`. 0 erros e 0 avisos. **Nada testado em jogo** (T-002-01 a T-002-14 em `docs/03-testes-em-jogo.md`). Bônus de uso: `Enable Stances` entra (`posture`), `Block Active Mount In Stance` fica fora (Guilherme, 22:44).

## Arquivos alterados (build inicial)

| Ação | Path | Resumo |
| --- | --- | --- |
| CRIADO | `mods/TRL-Handling/modded/Core/PostureOwner.cs` | Dono da postura e travas |
| CRIADO | `mods/TRL-Handling/modded/Api/HandlingApi.cs` | Ponto público: versão, postura, evento de troca |
| CRIADO | `mods/TRL-Handling/modded/Features/StancesFeature.cs` | Mecânica de posturas, eventos, travas, Low Ready, leitura de teclas |
| CRIADO | `mods/TRL-Handling/modded/Features/ActiveMountBlockFeature.cs` | Bloqueio do apoio ativo nas posturas |
| CRIADO | `mods/TRL-Handling/modded/Patches/StancePatches.cs` | Apoio, bipé, velocidade pela roda, apoio ativo, escada |
| MODIFICADO | `mods/TRL-Handling/modded/Core/Feature.cs`, `HandlingPatch.cs`, `ThrottledLog.cs` | Correções da review 01 na base |
| MODIFICADO | `mods/TRL-Handling/modded/Core/HandlingConfig.cs`, `ItemLog.cs`, `HandlingSession.cs` | Chaves `2. Stances`, log H-002, postura inicial por raid |
| MODIFICADO | `mods/TRL-Handling/modded/Plugin.cs`, `TRL-Handling.csproj`, `Server/*` | 0.3.1; mecânicas registradas; patch da velocidade no `Awake` |
| MODIFICADO | `mods/TRL-Handling/README.md`, `CHANGELOG.md`, `PROPRIEDADES.md`, `docs/03-testes-em-jogo.md` | Documentação e testes |

## PA-NN-MM resolvidos durante o build

| ID | Categoria · Impacto | Resumo da resolução |
| --- | --- | --- |
| PA-01-01 | B · 🟡 | Patch da velocidade ligado no `Awake` |
| PA-01-02 | C · 🟡 | Desligar à prova de falha por patch |
| PA-01-03 | C · 🟡 | `ApiVersion` como propriedade |
| PA-01-04 a 13 | 🟢 | Aplicados (seção "Revisão 01 aplicada" da spec técnica) |

## Mudanças posteriores

(vazio inicialmente — preenchido por `/apply-code-review`)

## Histórico

| Data | Evento |
| --- | --- |
| 2026-12-14 | Build concluído via `/code-mod` |
