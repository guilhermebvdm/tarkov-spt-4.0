# 019 — Buffer estático de serialização de perfil não é limpo se a serialização falhar no meio · Code Review 03

**Mod:** FIKA
**Target / Fork:** `mods/FIKA/modded-V4/`
**Spec funcional:** [019-buffer-estatico-nao-limpo-em-excecao-01-spec.md](019-buffer-estatico-nao-limpo-em-excecao-01-spec.md)
**Spec técnica:** [019-buffer-estatico-nao-limpo-em-excecao-02-spec-tech.md](019-buffer-estatico-nao-limpo-em-excecao-02-spec-tech.md)
**Asbuild:** [019-buffer-estatico-nao-limpo-em-excecao-05-asbuild.md](019-buffer-estatico-nao-limpo-em-excecao-05-asbuild.md)
**Data:** 2026-10-14

> **Memória consultada:** topo de `mods/FIKA/memory/sessions.md` (snapshot Sessão 17, 2026-10-14) + grep por "019" nas entradas de sessão. Nenhuma pendência 🔴 do mod ou do item afeta esta rodada — item 019 só aparece em entradas históricas (Sessões 12/13, consolidação em `modded-V3-instavel`), sem menção a problema não resolvido.

## Resumo

> 🔴 Bloqueadores: 0 · 🟠 Fortes: 0 · 🟡 Médios: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 0 · Total: 0

Terceira entrega do mesmo fix (`modded-V2-instavel` → `modded-V3-instavel` → `modded-V4`), zero achados nas três rodadas de code-review. Código implementado em [`FikaSerializationExtensions.cs:191-205`](../../modded-V4/Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs#L191-L205) (`PutItemDescriptor`) e [`:290-302`](../../modded-V4/Fika-Plugin/Fika.Core/Networking/FikaSerializationExtensions.cs#L290-L302) (`PutProfile`) confere, linha a linha, com os stubs da §5 da spec técnica — nenhum desvio.

## Análise Crítica

1. **Defesa em Profundidade correta nos dois métodos.** `_bufferWriter.Reset()` roda incondicionalmente antes do `try` (descarta resíduo de uma chamada anterior que tenha lançado) e de novo no `finally` (garante buffer limpo pra próxima chamada, com sucesso ou exceção). Ordem semântica idêntica ao que a spec técnica §1 define — nenhuma diferença entre o stub e o código real.
2. **Nenhuma exceção é mascarada.** Não há `catch` em nenhum dos dois blocos `try/finally` — uma exceção real de `PutEFTItemDescriptor`/`PutEFTProfileDescriptor`/`CompressAndPutByteArray` continua propagando pro caller depois do `finally` rodar, sem alterar tipo nem stack trace.
3. **Caminho de sucesso funcionalmente idêntico ao original.** A sequência de chamadas (serializar no buffer → `CompressAndPutByteArray` → reset) não muda; só a posição textual do `Reset()` final (de "depois do bloco" para "dentro do `finally`") e a adição do reset de entrada. Nenhum comportamento observável novo no caminho feliz.
4. **Escopo de consumidores confirmado nesta rodada, não só herdado da spec.** Grep direto em `modded-V4/Fika-Plugin/Fika.Core/` (não apenas lido da spec técnica) mostra que `PutProfile` só é chamado em `Networking/Packets/Backend/LoadingProfilePacket.cs:35` e `Networking/Packets/World/ReconnectPacket.cs:90` — ambos no mesmo fluxo síncrono de dispatch de pacote já descrito pela spec. `PutItemDescriptor`, por sua vez, **não tem nenhum caller em `modded-V4`** fora da própria extensão — não é um problema introduzido por este item (método de extensão público, possivelmente usado por um consumidor externo ao fork ou reservado para uso futuro), e não muda a conclusão de risco: sem caller concorrente, não há cenário de corrida que o fix precise cobrir além do resíduo sequencial já tratado.
5. **Zero alocações, sem impacto de performance.** `Reset()` (`NetDataWriter`, LiteNetLib vendorizada) só zera `_dataSize`/posição interna — confirmado nas entregas anteriores e inalterado aqui.
6. **Versionamento consistente.** `FikaVersion` em `FikaPlugin.cs` e `<Version>` em `Fika.Core.csproj` ambos em `2.5.1`, batendo com o bump de patch (bug fix) planejado pela spec técnica §8. Build Release local confirmado 0 erros; `Fika.Headless` resincronizado e recompilado sem erros.

## Histórico

| Data | Evento |
| --- | --- |
| 2026-09-26 | Code review 01 criada via `/code-review` no fork `modded-V2-instavel` — 0 achados |
| 2026-09-27 | Code review 02 criada via `/code-review` no fork `modded-V3-instavel` — 0 achados, Defesa em Profundidade validada |
| 2026-10-14 | Code review 03 criada via `/code-review` no fork ativo `modded-V4` (terceira entrega) — 0 achados; escopo de consumidores (`PutProfile`/`PutItemDescriptor`) reconferido por grep direto no fork, não herdado da spec |
