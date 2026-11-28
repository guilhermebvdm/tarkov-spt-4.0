# 022 — Watchdog Passivo e Telemetria de Latência de Inventário · Code Review 01

**Mod:** FIKA  
**Target / Fork:** `mods/FIKA/modded-V3-instavel/`  
**Spec funcional:** [022-watchdog-passivo-telemetria-latencia-inventario-01-spec.md](022-watchdog-passivo-telemetria-latencia-inventario-01-spec.md)  
**Spec técnica:** [022-watchdog-passivo-telemetria-latencia-inventario-02-spec-tech.md](022-watchdog-passivo-telemetria-latencia-inventario-02-spec-tech.md)  
**Spec tech review:** [022-watchdog-passivo-telemetria-latencia-inventario-03-spec-tech-review-01.md](022-watchdog-passivo-telemetria-latencia-inventario-03-spec-tech-review-01.md)  
**Data:** 2026-09-28  

## Resumo

> 🔴 Bloqueadores: 0 · 🟠 Fortes: 0 · 🟡 Médios: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 0 · Total: 0

## Análise Crítica

1. **Eliminação do Desync Artificial Permanente:**
   - A remoção da drenagem agressiva de 5 segundos em `CleanupExpiredCallbacks()` garante que o cliente nunca force `EOperationStatus.Failed` prematuramente no EFT local enquanto o pacote de confirmação legítimo ainda está trafegando pela rede ou aguardando processamento na fila do Host.
   - A eliminação do branch de rejeição tardia em `HandleCallbackFromServer()` e `HandleCallbackResponse()` permite que respostas válidas com `Succeeded` do Host sejam entregues diretamente ao callback do inventário, destravando itens piscando naturalmente.

2. **Telemetria Eficiente e Silenciosa (Zero Overhead):**
   - Transações normais de inventário ocorrendo abaixo de `WarningLatencyThresholdSeconds` (3.0s) não emitem nenhuma mensagem em log, preservando performance e legibilidade do arquivo de logs.
   - Transações lentas (> 3.0s) emitem um único log de aviso deduplicado via `HashSet<uint>` (`_warnedOperationIds` / `_warnedProceedIds`) e, quando finalmente confirmadas, registram o tempo total decorrido com tag `[Fika-Inv] SUCESSO`, facilitando diagnóstico forense.

3. **Higiene de Recursos e Teardown:**
   - Todas as estruturas de telemetria e rastreamento são esvaziadas tanto quando o pool de callbacks fica vazio quanto de forma explícita no método [Dispose()](file:///d:/Projetos/GITHUB/TARKOV/tarkov-spt-4.0/mods/FIKA/modded-V3-instavel/Fika-Plugin/Fika.Core/Main/Players/FikaPlayer.cs#L2114) do jogador, prevenindo vazamentos de memória entre transições de raid.
   - Campos zumbis não utilizados (`_recentlyTimedOutOperationIds`, `_recentlyTimedOutProceedIds`, `CallbackTimeoutSeconds`) foram completamente expurgados do código.

4. **Isolamento de Compilação e SemVer:**
   - Versão SemVer incrementada com sucesso de `2.3.23` → `2.3.24` em [FikaPlugin.cs](file:///d:/Projetos/GITHUB/TARKOV/tarkov-spt-4.0/mods/FIKA/modded-V3-instavel/Fika-Plugin/Fika.Core/FikaPlugin.cs#L49) e [Fika.Core.csproj](file:///d:/Projetos/GITHUB/TARKOV/tarkov-spt-4.0/mods/FIKA/modded-V3-instavel/Fika-Plugin/Fika.Core/Fika.Core.csproj#L6).
   - Compilação limpa com `dotnet build -c Release` (0 erros). Binários gerados exclusivamente dentro do repositório/pasta do mod.

## Histórico

| Data | Evento |
| --- | --- |
| 2026-09-28 | Code review 01 criada e validada no fork `modded-V3-instavel` — 0 achados bloqueadores |
