# 026 — Proteção temporária (godmode) ao spawnar invadindo/reconectando/início de raid · Review Técnica 01

**Mod:** FIKA
**Target:** `mods/FIKA/modded-V4/`
**Spec técnica:** [026-godmode-temporario-spawn-invasor-02-spec-tech.md](026-godmode-temporario-spawn-invasor-02-spec-tech.md)
**Criado:** 2026-10-14

> **Memória consultada:** `mods/FIKA/memory/sessions.md`, topo + Sessão 16. Nenhuma pendência 🔴.
>
> **Docs técnicos:** `docs/technical/spt-antipatterns.md` (AP-01/02/04/05/07/08/09 conferidos contra §9 da spec técnica).
>
> **Grafo de código:** `graphify-eft` indisponível nesta sessão (mesma limitação já registrada na review do item 016) — análise de callers feita por leitura direta. Risco baixo: `CreateLocalPlayer`/`MovementContext`/`ActiveHealthController` não são alvos de patch Harmony (sem dispatch virtual a auditar, AP-03 N/A, já justificado na spec).

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 1 · Total: 1

## Índice

| ID | Categoria | Impacto | Título | Status |
| --- | --- | --- | --- | --- |
| [PA-01-01](#pa-01-01--c--erro-de-lógica--🟢-menor) | C | 🟢 | `Velocity` vem de `ICharacterController.velocity` (interface), não de `UnityEngine.CharacterController` direto — comentário do stub imprecisa o tipo | ✅ Resolvido 2026-10-14 |

---

## Pontos

### PA-01-01 · C — Erro de Lógica · 🟢 Menor

**`Velocity` vem de `ICharacterController.velocity` (interface), não de `UnityEngine.CharacterController` direto — comentário do stub imprecisa o tipo**

**Problema:** A spec técnica (§0, Descoberta 2, e o comentário do stub em §5) descreve `MovementContext.Velocity` como vindo de `CharacterController.velocity`, dando a entender que é o componente nativo `UnityEngine.CharacterController`. Conferindo [`MovementContext.cs:622`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/MovementContext.cs#L622) e [`:1110`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/MovementContext.cs#L1110):

```csharp
public Func<ICharacterController> CharacterControllerGetter;
public ICharacterController CharacterController => CharacterControllerGetter();
...
public Vector3 Velocity => CharacterController.velocity;
```

`CharacterController` aqui é do tipo `ICharacterController` ([interface própria do EFT](../../../../references/eft-decompiled/Assembly-CSharp/ICharacterController.cs), não `UnityEngine.CharacterController`) — uma abstração que espelha quase 1:1 a API do componente nativo (`velocity`, `isGrounded`, `Move`, `SimpleMove`, etc., mesmos nomes), resolvida via um `Func<ICharacterController>` (provavelmente injetando a implementação real da Unity por trás, mas isso não foi confirmado nesta sessão).

**Por que importa:** Não muda a conclusão prática (a propriedade `Velocity` ainda reflete deslocamento físico real, já que a interface espelha a semântica do componente nativo) — mas citar o tipo errado num comentário de código que vai ficar no fork é uma fonte de confusão futura (alguém procurando `UnityEngine.CharacterController` no objeto não vai achar; é `ICharacterController`, atrás de um getter). Impacto é só de precisão/manutenção, não de comportamento.

**Sugestão:** Ajustar o comentário do stub (§5, campo `MovementVelocitySqrEpsilon`) de `// ref: Assembly-CSharp/EFT/MovementContext.cs:1110 (Velocity = CharacterController.velocity)` pra `// ref: Assembly-CSharp/EFT/MovementContext.cs:1110 (Velocity = ICharacterController.velocity, interface própria do EFT que espelha a API do CharacterController nativo da Unity — EFT/ICharacterController.cs)`.

**Decisão:**
- `[x]` Aceitar sugestão

**Resolução:** Corrigido diretamente na spec técnica (§0 e §5, mesma sessão).

---

## Histórico

| Data | Evento |
| --- | --- |
| 2026-10-14 | Review técnica 01 criada via `/review-technical-spec` — 1 achado menor (PA-01-01, precisão de tipo num comentário), sem bloqueadores. Spec aprovada pra `/code-mod` |
