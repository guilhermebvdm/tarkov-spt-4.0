# 034 — Parte de servidor · As-Built

**Mod:** TRL-Handling
**Spec funcional:** [034-parte-servidor-01-spec.md](034-parte-servidor-01-spec.md)
**Spec técnica:** [034-parte-servidor-02-spec-tech.md](034-parte-servidor-02-spec-tech.md)
**Última review técnica:** [034-parte-servidor-03-spec-tech-review-01.md](034-parte-servidor-03-spec-tech-review-01.md)
**Build inicial:** 2026-12-14

> Documentação **pós-implementação**. Reflete o estado real do código entregue pelo `/code-mod` e atualizado por `/apply-code-review`. Quando o conteúdo aqui diverge da spec técnica, este documento ganha — a spec é planejamento, o asbuild é o que foi feito.

Versão 0.2.0. Compilado sem instalar: cliente Release `builds/client/TRL-Handling.dll` (28672 bytes), servidor `builds/server/TRL-Handling.Server.dll` (20480 bytes), cliente Debug em `builds/debug/`. Todos com 0 erros e 0 avisos. Na DLL Release não há as chaves de desenvolvimento (`Dev Probe Offset`, `Dev Test`); na Debug, há. **Nada testado em jogo nem no servidor SPT** (testes T-034 em `docs/03-testes-em-jogo.md`).

## Arquivos alterados (build inicial)

| Ação | Path | Resumo |
| --- | --- | --- |
| CRIADO | `mods/TRL-Handling/modded/Core/ItemLog.cs` | Log por item `[TRL-Handling][H-NNN]` com chave de depuração própria e `Debug Log (All)` |
| CRIADO | `mods/TRL-Handling/modded/Core/HandlingValues.cs` | Fonte de valores: escalares (base, mínimo e máximo do ajuste), curvas e ajuste fino limitado |
| CRIADO | `mods/TRL-Handling/modded/Core/ValuesClient.cs` | Pedido em segundo plano, aviso aos 5 s, validação, publicação e nova tentativa por sessão |
| MODIFICADO | `mods/TRL-Handling/modded/Plugin.cs` | 0.2.0; `Instance`; `ItemLog.Init` |
| MODIFICADO | `mods/TRL-Handling/modded/Core/HandlingConfig.cs` | Chave Debug `Dev Probe Offset` |
| MODIFICADO | `mods/TRL-Handling/modded/Core/Feature.cs` | `NeedsServerValues`, `Log` por item; ponto único marcado para o H-035 |
| MODIFICADO | `mods/TRL-Handling/modded/Core/SessionLifecycle.cs` | Pedido no início da sessão; mecânica só liga com os valores |
| MODIFICADO | `mods/TRL-Handling/modded/Core/ThrottledLog.cs` | Recebe o log do item |
| MODIFICADO | `mods/TRL-Handling/modded/Patches/SessionPatches.cs` | Logs pelo item H-001 |
| MODIFICADO | `mods/TRL-Handling/modded/Features/DevTestFeature.cs` | Loga o valor de prova com o ajuste limitado |
| MODIFICADO | `mods/TRL-Handling/modded/TRL-Handling.csproj` | 0.2.0; `SPT.Common`, `Newtonsoft.Json`; exclui `Server/**` |
| CRIADO | `mods/TRL-Handling/modded/Server/TRL-Handling.Server.csproj` | net9.0, pacotes SPT 4.0.2 |
| CRIADO | `mods/TRL-Handling/modded/Server/HandlingServerMetadata.cs` | `com.trl.handling.server` 0.2.0 |
| CRIADO | `mods/TRL-Handling/modded/Server/HandlingValuesStore.cs` | Carga e validação de `config/values.json`; resposta pronta; único (Singleton) |
| CRIADO | `mods/TRL-Handling/modded/Server/HandlingValuesRouter.cs` | `GET /trl/handling/values` |
| CRIADO | `mods/TRL-Handling/modded/Server/config/values.json` | Documento com o valor de prova `debug.probe` |
| MODIFICADO | `mods/TRL-Handling/README.md`, `CHANGELOG.md`, `PROPRIEDADES.md` | Instalação em duas partes; 0.2.0; chaves de log e de prova |
| MODIFICADO | `mods/TRL-Handling/docs/03-testes-em-jogo.md` | Testes T-034 e leitura do log por item |

## PA-NN-MM resolvidos durante o build

| ID | Categoria · Impacto | Resumo da resolução |
| --- | --- | --- |
| PA-01-01 | C · 🔴 | `HandlingValuesStore` Singleton |
| PA-01-02 | C · 🟡 | Texto da spec corrigido; pré-requisito registrado para o H-005 |
| PA-01-03 | B · 🟡 | Pedido em `Task.Run` |
| PA-01-04 | C · 🟡 | Aviso de falha único por execução; roteiro explica as linhas do SPT |
| PA-01-05 a 13 | 🟢 | Aplicados (seção "Revisão 01 aplicada" da spec técnica) |
| PA-01-14 | A · 🟡 | `ItemLog` |
| PA-01-15 | A · 🟢 | Ponto único marcado em `Feature.SetActive` |

## Mudanças posteriores

(vazio inicialmente — preenchido por `/apply-code-review`)

## Histórico

| Data | Evento |
| --- | --- |
| 2026-12-14 | Build concluído via `/code-mod` |
