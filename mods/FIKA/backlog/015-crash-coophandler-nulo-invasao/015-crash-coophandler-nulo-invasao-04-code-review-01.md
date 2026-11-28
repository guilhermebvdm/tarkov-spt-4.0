# 015 — Crash em cadeia ao invadir raid em andamento (janela sem handler de sala pronto) · Code Review 01

**Mod:** FIKA
**Spec funcional:** [015-crash-coophandler-nulo-invasao-01-spec.md](015-crash-coophandler-nulo-invasao-01-spec.md)
**Spec técnica:** [015-crash-coophandler-nulo-invasao-02-spec-tech.md](015-crash-coophandler-nulo-invasao-02-spec-tech.md)
**Asbuild:** [015-crash-coophandler-nulo-invasao-05-asbuild.md](015-crash-coophandler-nulo-invasao-05-asbuild.md)
**Data:** 2026-09-26

> Análise crítica do código implementado por `/code-mod`.

## Resumo

> 🔴 Bloqueadores: 0 · 🟠 Fortes: 0 · 🟡 Médios: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 1 · Total: 1

## Índice

| ID | Categoria | Impacto | Título | Status |
| --- | --- | --- | --- | --- |
| [CR-01-01](#cr-01-01--e--legibilidademanutenção--🟢-menor) | E | 🟢 | Mensagem de log atribui toda falha à janela de inicialização, mesmo quando a exceção pode ter outra causa | ✅ Aplicado 2026-09-26 |

## Categorias

- **A — Crítico** · **B — Bug latente** · **C — Gap vs. spec** · **D — Arquitetura** · **E — Legibilidade/manutenção** · **F — Melhoria opcional**

## Impacto

- 🔴 Bloqueador · 🟠 Forte · 🟡 Médio · 🟢 Menor

---

## Pontos

### CR-01-01 · E — Legibilidade/manutenção · 🟢 Menor · ✅ Aplicado em 2026-09-26

**Mensagem de log atribui toda falha à janela de inicialização, mesmo quando a exceção pode ter outra causa**

**Local:** [`mods/FIKA/modded-V2-instavel/Fika-Plugin/Fika.Core/Networking/FikaClient.cs:560-566`](../../modded-V2-instavel/Fika-Plugin/Fika.Core/Networking/FikaClient.cs#L560-L566) e [`:583-590`](../../modded-V2-instavel/Fika-Plugin/Fika.Core/Networking/FikaClient.cs#L583-L590)

**Problema:** As duas mensagens de log throttled (`"...provavelmente recebido antes da sala local estar pronta..."` / `"...provavelmente recebido antes do BtrController local estar pronto..."`) presumem que qualquer exceção capturada é a mesma janela de inicialização investigada no item 015. Mas o try/catch em `TryHandlePlayerState` também cobre `reader.GetDouble()`/`GetRemainingBytesSpan()`/`MemoryMarshal.Cast` (fora do laço, não coberto por essa mensagem — esses ficam fora do try por design) e, dentro do laço, cobre também uma falha genuína de parsing de `PlayerStateSnapshot` não relacionada a timing. O mesmo vale pra `TryHandleBTR`: `reader.GetUnmanaged<BTRDataPacketStruct>()` pode falhar por payload corrompido, não só por `BTRControllerClass.Instance` ainda não existir.

**Por que importa:** Se esse contador subir de forma anormal numa raid SEM invasão (ex.: por causa de um bug de payload/versão em outro mod), o log throttled vai continuar dizendo "provavelmente antes da sala estar pronta" — um diagnóstico enganoso que atrapalha investigação futura, em vez de simplesmente descrever o sintoma sem presumir a causa.

**Sugestão:** Trocar a redação das duas mensagens pra não presumir a causa, deixando o sintoma falar por si (mesmo padrão neutro de `TryReadAllPackets`, que já não presume motivo — só diz "malformed/unknown packet"):

```csharp
_logger.LogWarning($"[CLIENT] Dropping PlayerState snapshot (#{_playerStateFailureCount} so far): {ex.Message}");
```
```csharp
_logger.LogWarning($"[CLIENT] Dropping BTR sync packet (#{_btrFailureCount} so far): {ex.Message}");
```

**Decisão:**
- `[x]` Aceitar sugestão

**Resolução:** Sugestão aplicada conforme proposto.
**Aplicação:** `mods/FIKA/modded-V2-instavel/Fika-Plugin/Fika.Core/Networking/FikaClient.cs:565,588` — as duas mensagens de log tiveram a atribuição de causa ("provavelmente recebido antes de...") removida, ficando neutras (mesmo padrão de `TryReadAllPackets`).

---

## Histórico

| Data | Evento |
| --- | --- |
| 2026-09-26 | Code review 01 criada via `/code-review` |
| 2026-09-26 | Aplicação automática de 1 achado via `/apply-code-review` — ID: CR-01-01 |
