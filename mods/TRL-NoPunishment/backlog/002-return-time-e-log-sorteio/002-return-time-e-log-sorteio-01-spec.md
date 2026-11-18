# 002 — ReturnTime 120s e log do sorteio

**Mod:** TRL-InsuranceControl
**Status:** Em progresso
**Criado:** 2026-11-18T00:29:00Z

## Visão geral

Definir `InsuranceConfig.ReturnTimeOverrideSeconds = 120` em memória no boot do servidor e registrar no log, a cada item sorteado no retorno de seguro, a chance real aplicada (`ReturnChancePercent[traderId]`) e o valor obtido no sorteio (`0` a `99`), além do resultado (`Keep` / `Delete`).

## Comportamento atual

- `TRL-InsuranceControl` bloqueia `ClientLogCallbacks.HandleClientLog` e loga apenas o snapshot de `InsuranceConfig` no startup e quando muda.
- `ReturnTimeOverrideSeconds` permanece no valor padrão do servidor (`0`, usando o tempo padrão dos traders).
- `InsuranceController.RollForDelete` só loga o sorteio quando `LogLevel.Debug` está habilitado, não aparecendo no log padrão do servidor.

## Comportamento desejado

- No `OnLoad()`, o mod define `InsuranceConfig.ReturnTimeOverrideSeconds = 120` antes de registrar o snapshot de `startup`.
- Durante o processamento de retorno de seguro (`InsuranceController.RollForDelete`), o mod loga em nível `Info`: item, trader, chance aplicada (`%`), número sorteado (`0..99`) e resultado (`Keep` ou `Delete`).

## Critérios de aceite

- [ ] No boot, `InsuranceDiagnostic` registra `returnTimeOverride=120s` no log `[InsuranceControl] insurance config (startup)`.
- [ ] Ao processar o retorno de seguro, cada item sorteado gera uma linha `[InsuranceControl]` em nível `Info` mostrando a chance aplicada (`%`), o número do sorteio e o resultado (`Keep`/`Delete`).
- [ ] A fórmula e distribuição do sorteio permanecem idênticas ao `InsuranceController.RollForDelete` original (`0..99`, `Delete` se `roll >= traderReturnChance`).
- [ ] **Fika/multiplayer:** Processado no servidor para todos os perfis; N/A lógica de cliente.
- [ ] **Estado entre raids:** Sem estado mutável por raid; `ReturnTimeOverrideSeconds = 120` permanece em memória durante toda a execução do servidor.

## Corner cases

- [ ] `traderId` não encontrado em `DatabaseService.GetTrader(traderId)`: retorna `null` sem exceção.
- [ ] `traderId` ausente em `InsuranceConfig.ReturnChancePercent`: tratar com fallback/log de aviso sem derrubar `ProcessReturn()`.
- [ ] `insuredItem` nulo: logar nome vazio ou `(null)` sem `NullReferenceException`.

## Fora de escopo

- [ ] Alterar `insurance.json` em disco (`SPT_Data/`).
- [ ] Alterar `RunIntervalSeconds`.

## Referências

- `references/spt-source/Libraries/SPTarkov.Server.Core/Controllers/InsuranceController.cs:690-716`
- `references/spt-source/Libraries/SPTarkov.Server.Core/Services/InsuranceService.cs:142-149`

## Histórico

| Data | Evento |
|---|---|
| 2026-11-18T00:29:00Z | Item criado e spec funcional redigida |

