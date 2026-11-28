# 019 — Buffer estático de serialização de perfil não é limpo se a serialização falhar no meio · Review Técnica 03

**Mod:** FIKA
**Target / Fork:** `mods/FIKA/modded-V4/`
**Spec técnica:** [019-buffer-estatico-nao-limpo-em-excecao-02-spec-tech.md](019-buffer-estatico-nao-limpo-em-excecao-02-spec-tech.md)
**Data:** 2026-10-14

> **Memória consultada:** `mods/FIKA/memory/sessions.md`, topo + Sessão 17. Nenhuma pendência 🔴.
>
> **Docs técnicos:** `docs/technical/spt-antipatterns.md` (AP-01/02/04/05/07/08/09/11 conferidos contra §9 da spec técnica — mesmos checks já aprovados duas vezes nas entregas anteriores deste item).

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 0 · Total: 0

## Análise crítica

Pontos verificados especificamente nesta rodada (não apenas herdados das duas revisões anteriores, já que o alvo mudou de fork):

1. **Linhas reconferidas diretamente no `modded-V4`** (não copiadas da versão `modded-V3-instavel`): `FikaSerializationExtensions.cs:191-196` (`PutItemDescriptor`) e `:280-285` (`PutProfile`) lidos nesta sessão — batem exatamente com o que a spec técnica §2 afirma, incluindo a ausência total de `try/finally` hoje (bug ainda presente, não corrigido por acaso por nenhum dos itens já entregues no V4).
2. **`NetDataReader.SetSource(byte[])`** — relido em `modded-V4/.../NetDataReader.cs:147-153`, mesmas linhas e mesmo comportamento (reinicialização incondicional) da versão anterior. Escopo de leitura permanece corretamente fora deste fix.
3. **Premissa de ausência de concorrência (`sem necessidade de locks`) revalidada para o V4 especificamente, não só herdada:** o item 011 (AoI Culling + multithreading de sockets), único item deste backlog que introduziria dispatch de pacote em thread separada, **não está presente no `modded-V4`** (confirmado no levantamento desta mesma sessão sobre itens ainda não portados do V2/V3) — a premissa de despacho síncrono na thread do jogo, que já valia pros forks anteriores, vale com ainda mais segurança aqui.
4. **Nenhum item exclusivo do `modded-V4` introduz um novo consumidor do buffer ou um novo caminho de chamada atípico:** item 016 (fila de replay de operações de inventário) opera sobre descritores já desserializados recebidos da rede — nunca chama `PutItemDescriptor`/`PutProfile` (lado de escrita); item 026 (`SpawnProtectionController`) só toca `ActiveHealthController`/`MovementContext`, sem relação com serialização. Confirmado por leitura dos próprios arquivos desses itens (já lidos nesta sessão em trabalho anterior).
5. **Terceira entrega do mesmo fix, zero achados nas duas rodadas anteriores (`modded-V2-instavel`, `modded-V3-instavel`)** — nenhum motivo novo pra esperar comportamento diferente; o código-alvo é estruturalmente idêntico nos três forks (mesma declaração de `_bufferWriter`, mesmo corpo dos dois métodos antes do fix).

Nenhum achado nesta rodada — spec técnica aprovada pra `/code-mod` sem ressalvas.

## Histórico

| Data | Evento |
| --- | --- |
| 2026-09-26 | Review técnica 01 (`modded-V2-instavel`) — achado PA-01-01 resolvido |
| 2026-09-27 | Review técnica 02 (`modded-V3-instavel`) — 0 achados |
| 2026-10-14 | Review técnica 03 (`modded-V4`) — 0 achados. Pontos específicos do novo fork (ausência do item 011, nenhum consumidor novo introduzido pelos itens 016/026) verificados, não só herdados das rodadas anteriores |
