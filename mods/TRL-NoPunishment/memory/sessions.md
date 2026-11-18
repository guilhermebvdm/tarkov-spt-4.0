# Memória de Sessões — TRL-NoPunishment

## 2026-11-18 — Criação, diagnóstico e entrega v1.0.0

### Contexto
- O servidor SPT sobrescrevia a chance de retorno de seguro (Prapor/Therapist) para `10%`, limitava `MaxBotCap` a `7`, degradava durabilidade de bots `assault` e limitava loot/peso de PMCs assim que a raid iniciava (`/singleplayer/log` recebendo `"-1"` após `[Warning: SPT.Core] Validation failed`).
- O mod começou como `TRL-InsuranceControl` (diagnóstico `0.1.0`), recebeu o bloqueio de `HandleClientLog` (`0.2.0`) e log de sorteios + override temporário `ReturnTimeOverrideSeconds = 120` para testes (`0.3.0`).

### Decisões
1. **Resolver via mod de servidor (Harmony `AbstractPatch`) em vez de clonar/recompilar `server-csharp`:** evita manter fork do servidor e sobrevive a updates do SPT.
2. **Remover `ReturnTimeOverrideSeconds = 120` e renomear para `TRL-NoPunishment` (`1.0.0`):** durante testes, descobriu-se que o SVM já gerenciava as chances (`80%`/`90%`) e tempos do seguro; manter override no mod gerava conflito desnecessário. O mod passou a apenas bloquear as punições e logar o estado/sorteio.
3. **`RollForDeletePatch` com `TryGetValue`:** protege `ProcessReturn()` contra `KeyNotFoundException` caso um trader customizado não esteja em `ReturnChancePercent`.

### Lições aprendidas
- Se `insurance.json` em disco divergir do log de `startup`, verificar mods de configuração como o SVM antes de assumir falha de carregamento.
- `runIntervalSeconds` controla apenas a frequência de checagem da fila (`ProcessReturn()`), não o tempo de devolução do seguro (`returnTimeOverrideSeconds`).
