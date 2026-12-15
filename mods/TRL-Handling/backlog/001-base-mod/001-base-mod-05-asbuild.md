# 001 — Base do mod · As-Built

**Mod:** TRL-Handling
**Spec funcional:** [001-base-mod-01-spec.md](001-base-mod-01-spec.md)
**Spec técnica:** [001-base-mod-02-spec-tech.md](001-base-mod-02-spec-tech.md)
**Última review técnica:** [001-base-mod-03-spec-tech-review-01.md](001-base-mod-03-spec-tech-review-01.md)
**Build inicial:** 2026-12-14

> Documentação **pós-implementação**. Reflete o estado real do código entregue pelo `/code-mod` e atualizado por `/apply-code-review`. Quando o conteúdo aqui diverge da spec técnica, este documento ganha — a spec é planejamento, o asbuild é o que foi feito.

Compilado nas duas builds, sem instalar no jogo: Release pelo `/compile-mod` (`builds/client/TRL-Handling.dll`, 19968 bytes) e Debug por `dotnet build -c Debug -o mods/TRL-Handling/builds/debug/` (22016 bytes). As duas com 0 erros e 0 avisos. **Nada testado em jogo.**

## Arquivos alterados (build inicial)

| Ação | Path | Resumo |
| --- | --- | --- |
| CRIADO | `mods/TRL-Handling/mod.json` | Metadados do repo; licença a decidir no item de publicação |
| CRIADO | `mods/TRL-Handling/README.md` | O que o mod é; lista Required/Optional do FIKA; link para o guia |
| CRIADO | `mods/TRL-Handling/CHANGELOG.md` | 0.1.0 |
| CRIADO | `mods/TRL-Handling/PROPRIEDADES.md` | As quatro chaves do F12 (duas só na build Debug) |
| CRIADO | `mods/TRL-Handling/docs/02-convivencia-stancesandmobility.md` | Chaves do F12 do StancesAndMobility, valor que desliga cada parte e o item do Handling que a substitui |
| CRIADO | `mods/TRL-Handling/modded/TRL-Handling.csproj` | netstandard2.1, `Nullable` ligado, versão 0.1.0, sem Fika.Core |
| CRIADO | `mods/TRL-Handling/modded/Plugin.cs` | Registra a config primeiro (falha deixa o mod inerte), os recursos e os patches de ciclo |
| CRIADO | `mods/TRL-Handling/modded/Core/HandlingConfig.cs` | Chaves `Enable Mod (Global)`, `Cost Overlay` e, só na Debug, as de teste e o arquivo-sinal de falha |
| CRIADO | `mods/TRL-Handling/modded/Core/HandlingSession.cs` | Estado da sessão num objeto: tipo, mundo, jogador local |
| CRIADO | `mods/TRL-Handling/modded/Core/SessionLifecycle.cs` | Começo e fim idempotentes; liga e desliga só a diferença dos recursos |
| CRIADO | `mods/TRL-Handling/modded/Core/HandlingPatch.cs` | Base dos patches com ID do Harmony `com.trl.handling.<classe>` |
| CRIADO | `mods/TRL-Handling/modded/Core/Feature.cs` | Base dos recursos; falha ao ligar desfaz os patches aplicados |
| CRIADO | `mods/TRL-Handling/modded/Core/CostMeter.cs` | Medição por recurso sem alocar |
| CRIADO | `mods/TRL-Handling/modded/Core/ThrottledLog.cs` | Log de erro com limite de repetição |
| CRIADO | `mods/TRL-Handling/modded/Features/CostOverlayFeature.cs` | Cronômetro na tela; fecha o quadro no fim do quadro |
| CRIADO | `mods/TRL-Handling/modded/Features/DevTestFeature.cs` | Recurso de teste, só na Debug |
| CRIADO | `mods/TRL-Handling/modded/Patches/SessionPatches.cs` | Seis patches de ciclo: início da raid, descarte e destruição do mundo, abrir, fechar e descarregar o hideout |

## PA-NN-MM resolvidos durante o build

> Pontos da última review técnica que foram **aplicados como parte da implementação** (não como /apply-code-review posterior).

| ID | Categoria · Impacto | Resumo da resolução |
| --- | --- | --- |
| PA-01-01 | A/C · 🔴 | Lista Required/Optional do FIKA (decisão do Guilherme); explicada no README |
| PA-01-02 | C · 🔴 | Guia com `Stance 0 Modifies Movement Speed` = false |
| PA-01-03 | A · 🟡 | Guia com apoio passivo, atraso do painel de munição, Manual Chambering e stamina |
| PA-01-04 | C · 🟡 | `WorldDisposePatch` é o fim principal; `WorldDestroyPatch` fica de reserva |
| PA-01-05 | A · 🟡 | Jogador resolvido no início da sessão; sem gatilho de chegada tardia |
| PA-01-06 | B · 🟡 | Headless pelo plugin `com.fika.headless` carregado |
| PA-01-07 | C · 🟡 | `HandlingPatch` |
| PA-01-08 | A · 🟡 | `fail-config.flag` ao lado da DLL Debug |
| PA-01-09 | A · 🟡 | Build Debug em `builds/debug/` |
| PA-01-10 | C · 🟡 | `Feature.TurnOn`/`TurnOff` separados; falha de sessão zera no fim |
| PA-01-11 a 19 | 🟢 | Aplicados como na spec técnica |

## Mudanças posteriores

> Atualizado por `/apply-code-review` a cada rodada. Cada entrada lista os achados aplicados/rejeitados/pulados naquela rodada e os arquivos tocados.

(vazio inicialmente — preenchido por `/apply-code-review`)

## Histórico

| Data | Evento |
| --- | --- |
| 2026-12-14 | Build concluído via `/code-mod` |
