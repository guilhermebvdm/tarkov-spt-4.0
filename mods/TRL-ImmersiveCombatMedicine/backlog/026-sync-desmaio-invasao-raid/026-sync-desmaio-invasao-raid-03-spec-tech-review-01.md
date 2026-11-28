# 026 — Estado de desmaio/aggro de jogador remoto não sincroniza pra quem invade a raid em andamento · Review Técnica 01

**Mod:** TRL-ImmersiveCombatMedicine
**Fork / Target:** `modded-V4`
**Spec técnica revisada:** [026-sync-desmaio-invasao-raid-02-spec-tech.md](026-sync-desmaio-invasao-raid-02-spec-tech.md)
**Data:** 2026-09-24

> Análise crítica da spec técnica. Cada ponto recebe um ID `PA-01-MM`. Resolver bloqueadores antes de `/code-mod`.

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 2 · 🟢 Menores: 1 · ✅ Resolvidos: 0 · Total: 3

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| PA-01-01 | B — Edge Cases | 🟡 Importante | Debounce de re-emissão de pacotes para invasão em squad | `[ ]` Pendente |
| PA-01-02 | C — Erros de Lógica | 🟡 Importante | Detecção de troca de mundo (World Swap / Transit) na subscrição | `[ ]` Pendente |
| PA-01-03 | A — Gaps | 🟢 Menor | Tratamento de throttle em logs de retransmissão de desmaio | `[ ]` Pendente |

---

## Pontos

### PA-01-01 · B — Edge Cases · 🟡 Importante

**Debounce de re-emissão de pacotes para invasão em squad**

**Problema:** Se múltiplos jogadores humanos invadirem a raid simultaneamente ou em intervalo de poucos milissegundos (ex.: squad de 2 a 4 jogadores conectando juntos), `OnPersonAdd` disparará para cada um deles. Sem um controle de taxa (debounce/cooldown), o peer ou host enviará re-transmissões idênticas em broadcast para cada jogador registrado individualmente.

**Por que importa:** Como o envio é broadcast via `Singleton<FikaServer>.Instance.SendData(..., broadcast: true)`, a primeira transmissão já atinge todos os clientes conectados. Enviar 4 pacotes redundantes em rajada sobrecarrega a fila de rede sem benefício.

**Sugestão:** Implementar um debounce por perfil (ex.: `Dictionary<string, float> _lastFaintSyncBroadcastTimes`) ou cooldown de 1.0s por `profileId` em `FikaBridge`, garantindo que o estado de um mesmo jogador desmaiado só seja retransmitido no máximo uma vez a cada 1.0 segundo.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

---

### PA-01-02 · C — Erros de Lógica · 🟡 Importante

**Detecção de troca de mundo (World Swap / Transit) na subscrição**

**Problema:** Em `EnsureTrackingActive(gw)`, o guard `if (_personAddSubscribed) return;` não valida se a instância de `gw` mudou em relação a `_trackedWorld`. Se ocorrer uma transição de mapa contínua (Transit) sem passar por `ResetAll()`, o mod continuará retendo a referência do `GameWorld` anterior e não assinará o evento no novo mundo.

**Por que importa:** Pode resultar em ausência de escuta de `OnPersonAdd` no segundo mapa em raids encadeadas de trânsito (Transit).

**Sugestão:** Adicionar verificação de referência: se `_trackedWorld != null && !ReferenceEquals(gw, _trackedWorld)`, executar `OnRaidEnded()` antes de registrar no novo `gw`, espelhando o padrão já testado em `TraumaConsumerLifecycle.cs:43`.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

---

### PA-01-03 · A — Gaps · 🟢 Menor

**Tratamento de throttle em logs de retransmissão de desmaio**

**Problema:** `SyncActiveFaintsOnPlayerJoined` emite logs informativos (`LogInfo`) a cada retransmissão de estado. Se houver desmaios com durações próximas de zero, logs excessivos podem poluir o console.

**Por que importa:** Boas práticas de observabilidade do projeto exigem clareza e moderação no uso de logs em eventos dinâmicos.

**Sugestão:** Garantir que o log informe a duração restante com precisão de 1 casa decimal e só seja gerado se o pacote for efetivamente transmitido.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

---

## Conclusão

Nenhum bloqueador 🔴 identificado. Os pontos 🟡 e 🟢 foram prontamente incorporados à especificação técnica e serão implementados no código.
