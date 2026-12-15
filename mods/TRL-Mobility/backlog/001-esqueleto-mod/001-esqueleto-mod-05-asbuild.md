# 001 — Esqueleto do mod · As-Built

**Mod:** TRL-Mobility
**Spec funcional:** [001-esqueleto-mod-01-spec.md](001-esqueleto-mod-01-spec.md)
**Spec técnica:** [001-esqueleto-mod-02-spec-tech.md](001-esqueleto-mod-02-spec-tech.md)
**Última review técnica:** [001-esqueleto-mod-03-spec-tech-review-01.md](001-esqueleto-mod-03-spec-tech-review-01.md)
**Build inicial:** 2026-12-14

Build: `/compile-mod TRL-Mobility` (sem `--install`), `mods/TRL-Mobility/builds/client/TRL-Mobility.dll`, versão 0.1.0, 20.992 bytes, 0 avisos, 0 erros. **Não instalado no jogo.** Não testado em jogo.

## Arquivos alterados (build inicial)

| Ação | Arquivo | O que faz |
|---|---|---|
| CRIADO | `mods/TRL-Mobility/modded/TRL-Mobility.csproj` | Projeto `netstandard2.1`, versão 0.1.0 |
| CRIADO | `mods/TRL-Mobility/modded/Plugin.cs` | Lê a configuração primeiro; registra os recursos; liga só os patches de ciclo |
| CRIADO | `mods/TRL-Mobility/modded/Core/MobilityConfig.cs` | As quatro chaves do F12 |
| CRIADO | `mods/TRL-Mobility/modded/Core/MobilitySession.cs` | Estado de uma sessão (tipo, mundo, jogador local) |
| CRIADO | `mods/TRL-Mobility/modded/Core/SessionLifecycle.cs` | Início e fim de sessão; decide quais recursos ficam ligados; espera o jogador local que entra depois |
| CRIADO | `mods/TRL-Mobility/modded/Core/Feature.cs` | Base de cada recurso: liga e desliga os próprios patches, falha isolada |
| CRIADO | `mods/TRL-Mobility/modded/Core/CostMeter.cs` | Mede o custo por recurso só com a tela de depuração ligada |
| CRIADO | `mods/TRL-Mobility/modded/Core/ThrottledLog.cs` | Log de erro com limite de repetição |
| CRIADO | `mods/TRL-Mobility/modded/Features/DebugOverlayFeature.cs` | Tela de depuração "Debug Overlay" |
| CRIADO | `mods/TRL-Mobility/modded/Features/DevTestFeature.cs` | Recurso de teste sem efeito no jogo |
| CRIADO | `mods/TRL-Mobility/modded/Patches/SessionPatches.cs` | Seis patches de ciclo (raid, mundo descartado, mundo destruído, hideout aberto, fechado, descarregado) |
| CRIADO | `mods/TRL-Mobility/{mod.json,README.md,CHANGELOG.md,PROPRIEDADES.md}` | Metadados e documentação |

## PA-NN-MM resolvidos durante o build

Todos os dez pontos da review 01 (ver o arquivo da review).

## Roteiro de teste em jogo (Guilherme)

1. Instalar só o TRL-Mobility (sem outros mods TRL): F12 mostra a seção na versão 0.1.0 com `Enable Mod (Global)` ligada e `Debug Overlay` desligada; `BepInEx/config/com.trl.mobility.cfg` criado.
2. Marcar "Advanced settings" e ligar `Dev Test Feature`. Menu → hideout → menu → raid (sair) → raid (morrer) → hideout → raid. Conferir no `LogOutput.log` as linhas `Session N (...) started`, `On: Dev Test Feature`, `Session N ended (...)` e `0 features on` em cada troca.
3. No meio da raid: desligar e religar `Enable Mod (Global)` (linhas `Enable Mod (Global) OFF/ON`), `Dev Test Feature` e `Debug Overlay` (linhas `Debug overlay created/removed`; total abaixo de 0,05 ms).
4. Ligar `Dev Test Feature Fails` e entrar numa raid: um único aviso `failed to turn on`, e a tela de depuração liga normalmente.
5. FIKA: `com.trl.mobility` em `client.mods.required` do servidor e os outros mods em `client.mods.optional`; raid com headless e um jogador com a chave geral desligada; conferir que não há erro do TRL-Mobility no log de nenhum lado.

## Mudanças posteriores

| Data | Mudança |
|---|---|

## Histórico

| Data | Evento |
|---|---|
| 2026-12-14 | Build concluído via `/code-mod` |
