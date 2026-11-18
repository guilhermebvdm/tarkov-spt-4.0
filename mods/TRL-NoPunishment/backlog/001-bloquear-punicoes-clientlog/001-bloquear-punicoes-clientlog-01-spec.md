# 001 — Bloquear punições ClientLog

**Mod:** TRL-InsuranceControl
**Status:** Em progresso
**Criado:** 2026-11-17T23:50:00Z

## Visão geral

Impedir que o servidor SPT sobrescreva em memória as configurações de seguro (Prapor/Therapist para 10%), limite de bots (`MaxBotCap = 7`), durabilidade de armas/armaduras de bots (`assault`) e loot/versão de PMCs quando a rota `/singleplayer/log` recebe a mensagem `"-1"`.

## Comportamento atual

- No boot, `InsuranceControlMod` (`InsuranceDiagnostic`) registra os valores configurados no `InsuranceConfig` (ex.: Prapor 80%, Therapist 90%).
- Ao iniciar a raid, o cliente envia `"-1"` para `/singleplayer/log`, acionando `ClientLogCallbacks.HandleClientLog()`.
- `HandleClientLog()` altera em memória:
  - `BotConfig.MaxBotCap` → `default = 7`
  - `BotConfig.Durability.BotDurabilities["assault"]` → `Armor.MaxDelta = 78`, `Weapon.LowestMax = 30`
  - `PmcConfig.LootSettings.Backpack.TotalRubByLevel` → `Min = 1, Max = 1000, Value = 20000`
  - `PmcConfig.GameVersionWeight["unheard_edition"]` → `44`
  - `InsuranceConfig.ReturnChancePercent` → Prapor (`54cb50c76803fa8b248b4571`) = `10` e Therapist (`54cb57776803fa99248b456e`) = `10`
- O log do `TRL-InsuranceControl` confirma a mudança via `OnUpdate` (`insurance config CHANGED`).

## Comportamento desejado

- O mod aplica um patch Harmony (`Prefix`) no boot do servidor bloqueando a execução de `ClientLogCallbacks.HandleClientLog()`.
- Nenhuma das alterações de punição (seguro, `MaxBotCap`, durabilidade, loot PMC, `GameVersionWeight`) é aplicada quando `/singleplayer/log` recebe `"-1"`.
- A rota `/singleplayer/log` continua respondendo normalmente (`NullResponse`) sem quebrar o cliente.
- O diagnóstico existente (`InsuranceDiagnostic`) continua ativo para comprovar que `InsuranceConfig` permanece intacto.

## Critérios de aceite

- [ ] No boot do servidor, o patch é aplicado com sucesso e registrado no log (`[InsuranceControl]`).
- [ ] Ao iniciar uma raid (quando `/singleplayer/log` recebe `"-1"`), `InsuranceConfig.ReturnChancePercent` mantém os valores configurados no servidor (sem cair para 10%).
- [ ] `BotConfig.MaxBotCap`, `BotConfig.Durability.BotDurabilities["assault"]`, `PmcConfig.LootSettings.Backpack.TotalRubByLevel` e `PmcConfig.GameVersionWeight["unheard_edition"]` permanecem inalterados.
- [ ] **Fika/multiplayer:** O bloqueio ocorre no servidor host para todas as sessões/clientes conectados; N/A lógica adicional no cliente.
- [ ] **Estado entre raids:** Como o patch impede a mutação em memória no servidor, raid1 → exit → raid2 e alt-F4/morte/MIA preservam os valores originais configurados no boot/por outros mods.

## Corner cases

- [ ] Múltiplas chamadas `"-1"` na mesma sessão ou entre raids: o `Prefix` bloqueia todas sem acumular estado nem logar em excesso (se logar bloqueio, manter enxuto).
- [ ] Método alvo ausente ou renomeado em versão futura do SPT: logar erro claro no `OnLoad` sem derrubar o servidor silenciosamente.
- [ ] Interação com outros mods que alteram `InsuranceConfig` ou `BotConfig` no `postDBLoad`/`OnLoad`: como o patch apenas impede a sobrescrita em `HandleClientLog()`, as alterações legítimas de outros mods são preservadas.

## Fora de escopo

- [ ] Modificar ou recompilar o binário do servidor (`SPT.Server` / `SP-Tushonka`).
- [ ] Remover ou alterar o `InsuranceDiagnostic` existente (ele continua útil como verificação em runtime).

## Referências

- `references/spt-source/Libraries/SPTarkov.Server.Core/Callbacks/ClientLogCallbacks.cs:27-99`
- `mods/TRL-InsuranceControl/modded/Server/InsuranceControlMod.cs`

## Histórico

| Data | Evento |
|---|---|
| 2026-11-17T23:50:00Z | Item criado e spec funcional redigida |

