# 022 — Watchdog Passivo e Telemetria de Latência de Inventário · As-Built

**Mod:** FIKA  
**Target / Fork:** `mods/FIKA/modded-V3-instavel/`  
**Versão Entregue:** `2.3.25`  
**Spec funcional:** [022-watchdog-passivo-telemetria-latencia-inventario-01-spec.md](022-watchdog-passivo-telemetria-latencia-inventario-01-spec.md)  
**Spec técnica:** [022-watchdog-passivo-telemetria-latencia-inventario-02-spec-tech.md](022-watchdog-passivo-telemetria-latencia-inventario-02-spec-tech.md)  
**Última review técnica:** [022-watchdog-passivo-telemetria-latencia-inventario-03-spec-tech-review-01.md](022-watchdog-passivo-telemetria-latencia-inventario-03-spec-tech-review-01.md)  
**Code review:** [022-watchdog-passivo-telemetria-latencia-inventario-04-code-review-01.md](022-watchdog-passivo-telemetria-latencia-inventario-04-code-review-01.md)  
**Data da entrega V3:** 2026-09-28  

> Documentação **pós-implementação**. Reflete o estado real do código entregue no fork limpo `modded-V3-instavel`.

## Arquivos alterados (Fork `modded-V3-instavel`)

| Ação | Path | Resumo |
| --- | --- | --- |
| MODIFICADO | [FikaPlayer.cs](file:///d:/Projetos/GITHUB/TARKOV/tarkov-spt-4.0/mods/FIKA/modded-V3-instavel/Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs) | **1.** Revogado o timeout ativo de 5s em `CleanupExpiredCallbacks()`: não descarta callbacks pendentes nem força `Failed`, permitindo que o LiteNetLib `ReliableOrdered` entregue a resposta e os itens parem de piscar sozinhos.<br>**2.** Adicionada telemetria passiva: se ultrapassar 3.0s (`WarningLatencyThresholdSeconds`), emite warning deduplicado (`_warnedOperationIds` / `_warnedProceedIds`).<br>**3.** No recebimento da confirmação (`HandleCallbackFromServer` e `HandleCallbackResponse`), calcula latência total e emite log de SUCESSO caso a operação tenha sido avisada por atraso.<br>**4.** Eliminado código de pacote tardio órfão (linhas antigas que descartavam confirmações válidas).<br>**5.** Adicionada limpeza completa das coleções em `Dispose()` e removidos campos legados órfãos (`_recentlyTimedOut*`, `CallbackTimeoutSeconds`). |
| MODIFICADO | [FikaPlugin.cs](file:///d:/Projetos/GITHUB/TARKOV/tarkov-spt-4.0/mods/FIKA/modded-V3-instavel/Fika-Plugin/Fika.Core/FikaPlugin.cs#L49) | Bump de versão SemVer patch `FikaVersion` para `2.3.25`. |
| MODIFICADO | [Fika.Core.csproj](file:///d:/Projetos/GITHUB/TARKOV/tarkov-spt-4.0/mods/FIKA/modded-V3-instavel/Fika-Plugin/Fika.Core/Fika.Core.csproj#L6) | Propriedade `<Version>` sincronizada para `2.3.25`. |

## Binários Produzidos (Release)

- **Binário:** `Fika.Core.dll` (v2.3.25)
- **Path:** `mods/FIKA/modded-V3-instavel/Fika-Plugin/Fika.Core/bin/Release/netstandard2.1/Fika.Core.dll`
- **Deploy local:** `mods/FIKA/modded-V3-instavel/Fika-Plugin/Build/BepInEx/plugins/Fika.Core.dll`
- **Compilação:** `dotnet build -c Release` (0 erros).
- **Isolamento:** Nenhuma DLL foi copiada para a pasta do jogo (`D:/SPT`), cumprindo estritamente as regras de build.

## Mudanças posteriores

- **2026-09-28 (Unificação de Canais / Reversão dos Itens 007 e 013):**  
  Restaurados [NetworkUtils.cs](file:///d:/Projetos/GITHUB/TARKOV/tarkov-spt-4.0/mods/FIKA/modded-V3-instavel/Fika-Plugin/Fika.Core/Networking/NetworkUtils.cs), [FikaClient.cs](file:///d:/Projetos/GITHUB/TARKOV/tarkov-spt-4.0/mods/FIKA/modded-V3-instavel/Fika-Plugin/Fika.Core/Networking/FikaClient.cs) e [FikaServer.cs](file:///d:/Projetos/GITHUB/TARKOV/tarkov-spt-4.0/mods/FIKA/modded-V3-instavel/Fika-Plugin/Fika.Core/Networking/FikaServer.cs) a partir do `modded` original. Toda a transmissão de inventário e armas voltou a operar no Canal 0 unificado nativo (`ReliableOrdered`), restabelecendo a garantia sequencial estrita entre o swap de carregadores no colete e a animação de recarga de armas (eliminando colisões com tambores 2x2). O Watchdog Passivo no `FikaPlayer.cs` permanece 100% ativo, garantindo tolerância a eventuais delays sem abortar operações. Versão elevada para `2.3.25`.

## Histórico

| Data | Evento |
| --- | --- |
| 2026-09-28 | Build concluído — `Fika.Core` v2.3.24 (fork limpo `modded-V3-instavel`, Watchdog Passivo e Telemetria de Latência) |
| 2026-09-28 | Build concluído — `Fika.Core` v2.3.25 (unificação de canais no Canal 0 vanilla, eliminando corrida de recargas) |
