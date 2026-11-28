# 003 — Compatibilidade com FIKA e Resiliência em Rotinas de Loot · Code Review 01

**Mod:** ORBIT  
**Target:** modded-V2  
**Fork:** modded-V2  
**Spec funcional:** [003-compatibilidade-fika-resiliencia-loot-01-spec.md](003-compatibilidade-fika-resiliencia-loot-01-spec.md)  
**Spec técnica:** [003-compatibilidade-fika-resiliencia-loot-02-spec-tech.md](003-compatibilidade-fika-resiliencia-loot-02-spec-tech.md)  
**Asbuild:** [003-compatibilidade-fika-resiliencia-loot-05-asbuild.md](003-compatibilidade-fika-resiliencia-loot-05-asbuild.md)  
**Data:** 2026-11-02  

> Análise crítica e auditoria estática do código implementado no fork `modded-V2` do mod ORBIT (versão 1.2.3). Cada achado recebe um ID `CR-01-MM` permanente, categorizado em 6 categorias × 4 impactos.

## Resumo

> 🔴 Bloqueadores: 0 · 🟠 Fortes: 0 · 🟡 Médios: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 4 · Total: 4

## Índice

| ID | Categoria | Impacto | Título | Status |
| --- | --- | --- | --- | --- |
| CR-01-01 | B — Bug latente | 🟡 Médio | Janela assíncrona de 2,5s em `PostTransactionSettleMs` quando bot morre pós-transação | ✅ Aplicado em 2026-11-02 |
| CR-01-02 | B — Bug latente | 🟡 Médio | Limpeza de linhas em branco residuais em `BotLootState.Begin` | ✅ Aplicado em 2026-11-02 |
| CR-01-03 | D — Arquitetura | 🟡 Médio | Isolamento de build no `.csproj` sem target automático para pasta de builds versionada | ✅ Aplicado em 2026-11-02 |
| CR-01-04 | E — Manutenção | 🟢 Menor | Anotação de comentário de ref Assembly no rollback de `RigSwapper` | ✅ Aplicado em 2026-11-02 |

---

## Pontos

### CR-01-01 · B — Bug latente · 🟡 Médio · ✅ Aplicado em 2026-11-02

**Janela assíncrona de 2,5s em `PostTransactionSettleMs` quando bot morre pós-transação**

**Local:** [`mods/ORBIT/modded-V2/Orbit/Looting/WeaponSwap/WeaponSwapper.cs:395-398`](../../modded-V2/Orbit/Looting/WeaponSwap/WeaponSwapper.cs#L395)

**Problema:** Em `WeaponSwapper.RunGuardedTransactionAsync`, após uma transação de inventário bem-sucedida, o código aguarda `Task.Delay(PostTransactionSettleMs, ct)` (2500ms). Se o bot sofrer dano letal exatamente durante esses 2,5 segundos e o token de cancelamento não for acionado de imediato, a função retornava `true` para o chamador.

**Por que importa:** O chamador subsequente (por exemplo, a próxima iteração de strip de mods em `WeaponStrip` ou o próximo item em `TransferRigContentsAsync`) tentaria processar a transação seguinte. Embora a guarda `if (!player.HealthController.IsAlive) return false;` previna o despacho de novas operações na rede, um aviso de log poderia ser emitido desnecessariamente.

**Sugestão:** Logo após `await Task.Delay(PostTransactionSettleMs, ct);`, adicionar verificação ativa se o player ainda está vivo.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada conforme proposto.  
**Aplicação:** Inserida checagem `if (player == null || !player.HealthController.IsAlive) return false;` com comentário `// ref: CR-01-01` logo após a espera de acomodação em `WeaponSwapper.cs:397`.

---

### CR-01-02 · B — Bug latente · 🟡 Médio · ✅ Aplicado em 2026-11-02

**Limpeza de linhas em branco residuais em `BotLootState.Begin`**

**Local:** [`mods/ORBIT/modded-V2/Orbit/Tasks/Actions/LootContainerAction.cs:791-795`](../../modded-V2/Orbit/Tasks/Actions/LootContainerAction.cs#L791)

**Problema:** A remoção do antigo bloco de verificação gerou linhas em branco consecutivas entre a validação de `LootItem.Item == null` e o tratamento de contêineres trancados (`Locked`).

**Por que importa:** Prejudica a legibilidade e a aderência aos padrões de código limpo do repositório.

**Sugestão:** Compactar os blocos de guarda em `BotLootState.Begin` removendo os espaçamentos órfãos.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada conforme proposto.  
**Aplicação:** Linhas em branco órfãs removidas e anotado `// ref: CR-01-02` em `LootContainerAction.cs:792`.

---

### CR-01-03 · D — Arquitetura · 🟡 Médio · ✅ Aplicado em 2026-11-02

**Isolamento de build no `.csproj` sem target automático para pasta de builds versionada**

**Local:** [`mods/ORBIT/modded-V2/Orbit/Orbit.csproj:79-85`](../../modded-V2/Orbit/Orbit.csproj#L79)

**Problema:** O target original que copiava binários para `$(SptRoot)` foi removido conforme a regra de isolamento do `GEMINI.md`. O binário era gerado estritamente em `bin/Debug/netstandard2.1/ORBIT.dll`.

**Por que importa:** Scripts de empacotamento ou publicação que leem de `mods/ORBIT/builds/` precisariam de uma etapa manual de cópia se executados fora do comando `/compile-mod`.

**Sugestão:** Incluir um Target `AfterBuild` condicional no `.csproj` copiando exclusivamente para `..\..\builds\v1.2.3\ORBIT.dll`, mantendo 100% o isolamento do diretório do jogo (`SPT`).

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada conforme proposto.  
**Aplicação:** Adicionado target `StageModBuild` no `Orbit.csproj:80-84` copiando `ORBIT.dll` e `ORBIT.pdb` automaticamente para `mods/ORBIT/builds/v1.2.3/` a cada build, mantendo isolamento de `SPT`.

---

### CR-01-04 · E — Manutenção · 🟢 Menor · ✅ Aplicado em 2026-11-02

**Anotação de comentário de ref Assembly no rollback de `RigSwapper`**

**Local:** [`mods/ORBIT/modded-V2/Orbit/Looting/WeaponSwap/RigSwapper.cs:238-242`](../../modded-V2/Orbit/Looting/WeaponSwap/RigSwapper.cs#L238)

**Problema:** O método `RollbackRigContentsAsync` utiliza `InteractionsHandlerClass.QuickFindAppropriatePlace` mas não possuía comentário explícito com `// ref: Assembly-CSharp/...`.

**Por que importa:** Facilita a manutenção cruzada por outros agentes e desenvolvedores durante auditorias de código estático.

**Sugestão:** Adicionar `// ref: Assembly-CSharp/EFT/InteractionsHandlerClass.cs:QuickFindAppropriatePlace` acima da chamada do rollback.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada conforme proposto.  
**Aplicação:** Inserido comentário de rastreabilidade `// ref: CR-01-04 — ref: Assembly-CSharp/EFT/InteractionsHandlerClass.cs:QuickFindAppropriatePlace` em `RigSwapper.cs:240`.

---

## Histórico

| Data | Evento |
| --- | --- |
| 2026-11-02 | Code review 01 criada e consolidada via `/code-review`. 0 bloqueadores 🔴 identificados. |
| 2026-11-02 | Aplicação de 4 achados via `/apply-code-review` — IDs aplicados: `CR-01-01`, `CR-01-02`, `CR-01-03`, `CR-01-04`. Todos os achados resolvidos com êxito. |
