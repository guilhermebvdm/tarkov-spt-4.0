# 019 — otimizacao-teleporte-bot-despawn · Review Técnica 01

**Mod:** TRL-DynamicSpawn
**Spec técnica revisada:** [019-otimizacao-teleporte-bot-despawn-02-spec-tech.md](019-otimizacao-teleporte-bot-despawn-02-spec-tech.md)
**Data:** 2026-10-21

> Análise crítica da spec técnica. Cada ponto recebe um ID `PA-01-MM`. Resolver até zerar bloqueadores antes de `/code-mod`.

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 1 · Total: 1

Memória consultada: snapshot de 2026-09-04 (sessions.md) · pendências que afetam: nenhuma
Docs técnicos lidos (gatilho disparado): `spt-antipatterns.md` (obrigatório), `csharp-mod-best-practices` §3

Reconferi `BotDespawnManager.cs` linha a linha (1-70, 118-249, e os trechos de `ForceBackToPatrol`/`ResetExternalAI`) contra as citações da spec — os caches de reflection (§5, stubs 1 e 2) estão corretos e batem exatamente com o código atual. O problema está no terceiro stub (reescrita de `DespawnLoop`): a descrição de "onde" aplicar a mudança está errada de um jeito que, se seguida literalmente, produz uma estrutura de `try` incorreta.

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| PA-01-01 | C | 🔴 Bloqueador | Stub de `DespawnLoop` ignora o `try` já aberto na linha 122 — gera try/catch aninhado errado | ✅ Resolvido 2026-10-21 |

## Categorias

- **A — Gaps de Especificação:** informações ausentes que ambiguam a implementação
- **B — Edge Cases:** cenários válidos não cobertos
- **C — Erros de Lógica:** pressupostos errados, contradições, código incompatível com SPT 4.0+

## Impacto

- 🔴 **Bloqueador** — impede implementar ou causa bug/crash garantido
- 🟡 **Importante** — pode causar comportamento errado em cenário relevante
- 🟢 **Menor** — qualidade/clareza, não bloqueia

---

## Pontos

### PA-01-01 · C — Erro de Lógica · 🔴 Bloqueador · ✅ Resolvido em 2026-10-21

**Stub de `DespawnLoop` ignora o `try` já aberto na linha 122 — gera try/catch aninhado errado**

**Problema:** O terceiro stub da §5 diz "substitui o corpo de `DespawnLoop` entre `var allBots = ...` (linha 189) e o fechamento do catch (linha 247)" e o próprio stub abre um **novo** `try { ... } catch (System.Exception ex) { ... }` a partir dessa linha. Mas o `try` real do método abre **antes** disso, na linha 122 ([BotDespawnManager.cs:122-123](../../modded/Client/Components/BotDespawnManager.cs#L122-L123)), e esse `try` **não está incluído** no intervalo de substituição (122-188 ficam intocados). Resultado: o `try` original da linha 122 continua aberto quando o texto do stub insere um segundo `try` logo depois — e o `catch` que o stub escreve fecha esse **segundo** `try`, nunca o primeiro. O `try` da linha 122 ficaria sem `catch`/fechamento correspondente dentro do método, o que não compila (ou, na melhor hipótese, compila com um aninhamento duplo sem sentido e dois logs de erro diferentes pra mesma varredura).

**Por que importa:** Isso não é um detalhe cosmético — é a estrutura inteira da mudança. Implementar literalmente como descrito gera código que não compila. E mesmo corrigindo às pressas durante o `/code-mod`, sem essa correção documentada aqui, o risco de alguém (ou eu mesmo numa sessão futura) reintroduzir o mesmo erro é real.

**Sugestão:** A correção certa é mais simples do que o stub atual sugere, porque **não precisa mexer nos limites do `try`/`catch` original (122-247) de forma alguma**:
1. Declarar `var teleportQueue = new List<BotOwner>();` **antes** do `try` original, na linha 121 (entre o `yield return new WaitForSeconds(interval);` da linha 120 e o `try` da linha 122) — assim fica visível tanto dentro do `try` quanto depois dele.
2. Dentro do bloco `if (canDespawn)` existente (linhas 231-241, **sem tocar nas linhas 122-230 nem no `catch` 244-247**), trocar `var teleportedGroup = AttemptToTeleportGroup(bot); foreach (var member in teleportedGroup) { ... processedInLoop.Add(...) }` por `var groupMembers = GetGroupMembers(bot); foreach (var member in groupMembers) { ... processedInLoop.Add(...) } teleportQueue.Add(bot);` — só isso, dentro do `try` que já existe, sem adicionar nenhum `try`/`catch` novo aqui.
3. **Depois** do `catch` existente (ou seja, depois da linha 247, ainda dentro do `while(true)`, antes do fechamento da linha 248), adicionar o `for` de dreno da fila, com `yield return null` entre itens e um `try`/`catch` **próprio** só nesse `for` (esse sim é código genuinamente novo, fora de qualquer try/catch pré-existente).

Reescrever o stub da §5 com essa estrutura (três blocos separados: a mudança pontual dentro do `canDespawn`, não um "substitui 189-247" monolítico).

**Decisão:**
- `[x]` Aceitar sugestão

**Resolução:** §5 da spec técnica reescrita em 3 edições pontuais (declarar `teleportQueue` antes do `try` existente; trocar o conteúdo do `if (canDespawn)` por enfileiramento, ainda dentro do `try` original; adicionar o dreno com `try/catch` próprio depois do `catch` existente) — o `try`/`catch` original (122-247) não é tocado em nenhum momento. §2, §4 e §8 também atualizados pra refletir a granularidade correta.
