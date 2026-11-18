# 003 — Renomear para TRL-NoPunishment

**Mod:** TRL-NoPunishment
**Status:** Em progresso
**Criado:** 2026-11-18T00:36:00Z

## Visão geral

Renomear o mod de `TRL-InsuranceControl` para `TRL-NoPunishment`, refletindo seu papel real de remover as punições do SPT (`ClientLogCallbacks.HandleClientLog`), e remover o override fixo de `ReturnTimeOverrideSeconds = 120` para que o SVM controle livremente os tempos e chances de seguro sem interferência.

## Comportamento atual

- Pasta, `.csproj`, `ModGuid` (`com.trl.insurancecontrol`), `Name` (`TRL Insurance Control`), namespace (`TRLInsuranceControl`) e prefixo de log (`[InsuranceControl]`) remetem a controle de seguro.
- `OnLoad()` força `ReturnTimeOverrideSeconds = 120`, sobrescrevendo a configuração do usuário no SVM.

## Comportamento desejado

- Identidade completa atualizada para `TRL-NoPunishment` (`com.trl.nopunishment`, `TRL No Punishment`, `TRLNoPunishment`, `[NoPunishment]`, versão `1.0.0`).
- `HandleClientLogPatch` continua bloqueando todas as punições de `ClientLogCallbacks.HandleClientLog`.
- `RollForDeletePatch` e o log de diagnóstico de seguro continuam ativos apenas como observabilidade, sem alterar `ReturnTimeOverrideSeconds` nem `ReturnChancePercent`.

## Critérios de aceite

- [ ] DLL compilada com nome `TRL-NoPunishment.dll` e `ModGuid` `com.trl.nopunishment`.
- [ ] `ReturnTimeOverrideSeconds` não é sobrescrito pelo mod (preserva o valor do servidor / SVM).
- [ ] Logs exibem prefixo `[NoPunishment]`.
- [ ] **Fika/multiplayer:** Server-side, sem alterações de cliente.
- [ ] **Estado entre raids:** Configs gerenciadas pelo SVM permanecem intactas entre raids.

## Corner cases

- [ ] Usuário deve remover a DLL antiga `TRL-InsuranceControl.dll` da pasta de mods do servidor para evitar duplicidade de patches Harmony.

## Fora de escopo

- [ ] Alterações no código do SVM.

