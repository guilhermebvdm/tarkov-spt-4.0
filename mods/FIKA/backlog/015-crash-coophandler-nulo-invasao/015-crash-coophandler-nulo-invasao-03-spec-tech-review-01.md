# 015 — Crash em cadeia ao invadir raid em andamento (janela sem handler de sala pronto) · Review Técnica 01

**Mod:** FIKA
**Spec técnica revisada:** [015-crash-coophandler-nulo-invasao-02-spec-tech.md](015-crash-coophandler-nulo-invasao-02-spec-tech.md)
**Data:** 2026-09-26

> Análise crítica da spec técnica. Resolver até zerar bloqueadores antes de `/code-mod`.

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 1 · 🟢 Menores: 0 · ✅ Resolvidos: 1 · Total: 1

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| [PA-01-01](#pa-01-01--c--erro-de-lógica--🟡-importante) | C | 🟡 | Try/catch no case `PlayerState` é coarse-grained — uma falha isolada descarta snapshots válidos de outros jogadores no mesmo pacote | ✅ Resolvido 2026-09-26 |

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

### PA-01-01 · C — Erro de Lógica · 🟡 Importante · ✅ Resolvido em 2026-09-26

**Try/catch no case `PlayerState` é coarse-grained — uma falha isolada descarta snapshots válidos de outros jogadores no mesmo pacote**

**Problema:** O stub de `TryHandlePlayerState` (§5 da spec técnica) envolve o `for` inteiro (todas as snapshots do pacote, uma por jogador) num único try/catch. Um pacote `PlayerState` carrega a posição de **vários jogadores de uma vez** (`MemoryMarshal.Cast<byte, PlayerStateData>`, um `snapshot` por jogador no laço). Se o processamento de UM jogador específico lançar (ex.: `player.Snapshotter` nulo só pra aquele jogador específico, por qualquer motivo não coberto pela hipótese principal da §0), o catch aborta o laço inteiro — as posições de TODOS os outros jogadores nesse mesmo pacote, que processariam sem problema, são descartadas junto.

**Por que importa:** A spec funcional (critério de aceite 2) exige que "assim que a estrutura interna de controle da sala fica pronta, a posição de todos os jogadores já presentes é atualizada corretamente a partir das próximas mensagens recebidas". Um try/catch coarse-grained enfraquece essa garantia: mesmo depois da janela de inicialização passar, um pacote que contenha uma falha isolada (por qualquer causa futura, não só a do item 015) continuaria descartando dados de jogadores não relacionados ao problema, prolongando artificialmente a sensação de "não sincroniza direito" mesmo fora da janela de invasão.

**Sugestão:** Mover o try/catch pra **dentro do laço**, por iteração — cada snapshot de jogador processa (ou falha) independentemente das demais no mesmo pacote:

```csharp
private void TryHandlePlayerState(NetPacketReader reader)
{
    var remoteTime = reader.GetDouble();
    var localTime = NetworkTimeSync.NetworkTime;
    var remaining = reader.GetRemainingBytesSpan();
    var snapshots = MemoryMarshal.Cast<byte, PlayerStateData>(remaining);
    for (var i = 0; i < snapshots.Length; i++)
    {
        try
        {
            ref readonly var snapshot = ref snapshots[i];
            if (_coopHandler.Players.TryGetValue(snapshot.NetId, out var player))
            {
                var header = new PlayerStateSnapshot(in snapshot, remoteTime, localTime);
                player.Snapshotter.AddSnapshot(in header);
            }
        }
        catch (Exception ex)
        {
            _playerStateFailureCount++;
            if (_playerStateFailureCount == 1 || _playerStateFailureCount % 50 == 0)
            {
                _logger.LogWarning($"[CLIENT] Dropping PlayerState snapshot para NetId, provavelmente recebido antes da sala local estar pronta (#{_playerStateFailureCount} so far): {ex.Message}");
            }
        }
    }
}
```

`reader.GetDouble()`/`GetRemainingBytesSpan()` (leitura do cabeçalho do pacote, antes do laço) ficam **fora** do try/catch por iteração — se essas falharem, é corrupção do pacote inteiro, não de um jogador específico, e nesse caso realmente não há nada pra salvar do resto do pacote (comportamento correto continua sendo abortar tudo).

**Decisão:**
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Sugestão aplicada — stub da spec técnica (§5) atualizado com o try/catch por iteração.

---

## Histórico

| Data | Evento |
|---|---|
| 2026-09-26 | Review técnica 01 criada e achado PA-01-01 resolvido na mesma passada — sem bloqueadores pendentes |
