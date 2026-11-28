# 023 — Fix 01 · Dois jogadores conseguiam descarregar o mesmo carregador ao mesmo tempo

**Mod:** FIKA
**Item raiz:** [023-item-travado-permanente-corpo-compartilhado-01-spec.md](023-item-travado-permanente-corpo-compartilhado-01-spec.md)
**Asbuild:** [023-item-travado-permanente-corpo-compartilhado-05-asbuild.md](023-item-travado-permanente-corpo-compartilhado-05-asbuild.md)
**Criado:** 2026-10-11
**Disparado por:** Feedback in-raid do usuário, testando o fix original do item 023 em raid real (2 jogadores): a trava permanente foi confirmada corrigida, mas apareceu um problema novo — os dois conseguiram descarregar o mesmo carregador ao mesmo tempo, esvaziando ele "duas vezes mais rápido" (fisicamente impossível).

## Contexto

Depois do fix original do item 023 (Prefix em `TraderControllerClass.method_19` tornando a trava nativa idempotente), o usuário reproduziu em raid real com um amigo e confirmou a trava permanente resolvida. Só que, testando mais a fundo, descobriu que agora os dois conseguem interagir com o MESMO carregador ao mesmo tempo — algo que não deveria ser fisicamente possível (duas pessoas não tiram munição do mesmo carregador simultaneamente). Pedido do usuário: "temos que colocar o bloqueador enquanto um estiver interagindo o outro não pode mexer, mas também não podemos deixar bloqueado para sempre como era antes."

## Causa raiz

Investigação nesta sessão (leitura direta do Assembly) confirmou que **nunca existiu proteção real contra dois jogadores diferentes agindo no mesmo item compartilhado ao mesmo tempo** — nem no jogo original, nem no FIKA:

- `Player.PlayerInventoryController.UnloadMagazine` (nativo, [`Player.cs:1276-1291`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L1276)) só checa `method_30()`/`Bool_2` ("Next process is locked") — uma trava **contra a própria concorrência do jogador** (não pode iniciar um segundo load/unload enquanto o primeiro ainda roda na MESMA instância de controller), nunca uma trava **entre jogadores diferentes**.
- `BaseInventoryController.UnloadMagazine` ([`BaseInventoryController.cs:107-120`](../../modded/Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs#L107) antes deste fix), a versão do FIKA que decide entre `UnloadAmmoInstantly`/`QuickUnloadMagazine`/`base.UnloadMagazine`, também não validava nada antes de começar.
- A trava nativa `List_0`/`CheckItemAction` que o item 023 original corrigiu só protege **por bala individual**, bala a bala, dentro da janela curta de cada `Begin`→`Succeed` — nunca existiu, em nenhuma camada, uma trava que cobrisse a sessão inteira de "descarregar o carregador" (do início ao fim). O "bloqueio" que o usuário via antes no FIKA original era um efeito colateral acidental dessas janelas curtas se sobrepondo por coincidência, não uma proteção desenhada de propósito.
- `List_0`/`CheckItemAction` também são **100% locais** a cada máquina — não existe nenhum aviso de rede hoje dizendo "fulano começou a usar este item", então mesmo se existisse uma trava mais ampla, ela não teria como saber da ação do outro jogador sem alguma forma de comunicação.

## Mudanças aplicadas

Implementada a "Opção 1" apresentada e aprovada pelo usuário: aviso otimista via rede (sem round-trip/espera de confirmação do host), fechando a maior parte da janela de corrida sem adicionar nenhum delay perceptível ao jogador. **Não é garantia de 100%** — dois cliques no exato mesmo instante, antes do aviso de rede chegar, ainda podem colidir; aceito conscientemente como trade-off da Opção 1 (ver troca de mensagens com o usuário nesta sessão).

| Arquivo | Mudança |
|---|---|
| `mods/FIKA/modded/Fika-Plugin/Fika.Core/Networking/Packets/Generic/EGenericSubPacketType.cs` | CRIADO (novo valor) `ItemLockNotify`, adicionado ao final do enum (não insere no meio, preserva os valores existentes). |
| `mods/FIKA/modded/Fika-Plugin/Fika.Core/Networking/Packets/Generic/SubPackets/ItemLockNotifyPacket.cs` | CRIADO — subpacote genérico (`IPoolSubPacket`, mesmo padrão de `PingPacket.cs`/`DisarmTripwire.cs`): `ItemId` + `Locked` (bool) + `LockerNickname`. Serialização com `TryGetString` (AP-11). |
| `mods/FIKA/modded/Fika-Plugin/Fika.Core/Networking/Pooling/GenericSubPacketPoolManager.cs` | MODIFICADO — registrada a factory `ItemLockNotifyPacket.CreateInstance` na posição correspondente ao novo valor do enum. |
| `mods/FIKA/modded/Fika-Plugin/Fika.Core/Main/Utils/RemoteItemLockRegistry.cs` | CRIADO — registro local (`ConcurrentDictionary<string, LockEntry>`), não-autoritativo, alimentado pelos pacotes recebidos. Entradas expiram sozinhas em 20s (sem hook de fim de raid — ver §9 check 1 abaixo). |
| `mods/FIKA/modded/Fika-Plugin/Fika.Core/Main/Utils/RemotelyLockedError.cs` | CRIADO — erro próprio (`InventoryError`), deliberadamente distinto do nativo `GClass1561`/`PlayerIsBusyError` pra não ser suprimido pelo patch do UIFixes (`FikaActiveWeaponMagSwapPatch`, que suprime `GClass1561` amplamente pra `MagazineItemClass`). **Nota:** essa classe foi criada mas o caminho final usa `FailedResult` diretamente (ver nota técnica abaixo) — mantida como referência documentada do erro conceitual; pode ser removida numa limpeza futura se não for consumida em nenhum outro ponto. |
| `mods/FIKA/modded/Fika-Plugin/Fika.Core/Main/BaseClasses/BaseInventoryController.cs` | MODIFICADO — `UnloadMagazine` agora: (1) checa `RemoteItemLockRegistry.TryGetLocker` antes de iniciar, rejeitando com `FailedResult` se outro jogador já estiver usando; (2) `BroadcastItemLock(..., locked: true)` antes de iniciar qualquer um dos 3 caminhos (`UnloadAmmoInstantly`/`QuickUnloadMagazine`/`base.UnloadMagazine`); (3) `BroadcastItemLock(..., locked: false)` num `finally`, garantindo que o aviso de liberação sempre saia (sucesso, falha ou exceção). Novo método `ResolveFikaPlayer()` (pattern match contra `ClientInventoryController`/`HostInventoryController` — `BotInventoryController` fora de escopo, ver comentário inline). |

**Nota técnica (desvio do design original):** a spec conceitual previa usar `RemotelyLockedError` como o tipo de erro retornado. Na implementação, `UnloadMagazine` acabou usando `FailedResult(string, int)` diretamente — o mesmo tipo já usado em outro ponto desta mesma classe (`BaseInventoryController.cs:67`, "Can not load 0 bullets.") — porque é o padrão já estabelecido no arquivo para rejeições deste método, e **o problema que `RemotelyLockedError` resolvia (conflito com o patch do UIFixes em `GClass1561`) não se aplica aqui**: o gate de `RemoteItemLockRegistry` roda **antes** de `CheckItemAction` sequer ser chamado, então nunca produz um `GClass1561` pro UIFixes interceptar. `RemotelyLockedError.cs` foi mantido no repositório como documentação do raciocínio, mas não está em uso — considerar removê-lo numa limpeza futura (ou reaproveitá-lo se um ponto futuro precisar rejeitar via `CheckItemAction` em vez de no gate de entrada).

## Checklist de validação (obrigatório antes de marcar o fix como entregue)

- [x] Compila via `/compile-mod` sem erros (`Fika.Core.dll` v2.3.26, build local)
- [ ] **In-raid:** dois jogadores tentam descarregar o mesmo carregador ao mesmo tempo (ou com poucos segundos de diferença) — confirmar que o segundo recebe a mensagem de rejeição e não consegue duplicar a velocidade de esvaziamento. **Pendente — in-game.**
- [ ] **Fika/multiplayer:** cenário é inteiramente sobre multiplayer — confirmar que o jogador que começou primeiro não é afetado (sem delay perceptível, sem rejeição da própria ação) e que o aviso de liberação chega corretamente quando ele termina. **Pendente — in-game.**
- [ ] **Falha no meio da ação:** se o carregador ficar vazio ou a ação falhar por qualquer motivo, confirmar que o aviso de "liberado" ainda é mandado (via `finally`) e o outro jogador não fica preso esperando. **Pendente — in-game.**
- [ ] **raid1 → exit → raid2:** sem estado vazado — `RemoteItemLockRegistry` não tem hook de limpeza de fim de raid (decisão consciente, ver §9 check 1), mas como a chave é o Id do item (globalmente único, nunca reutilizado entre raids), confirmar que isso não causa nenhum efeito observável na prática.
- [ ] **alt-F4 / morte / MIA:** se o jogador que travou o item desconectar/morrer/ficar MIA no meio da ação, confirmar que o outro consegue usar o item depois de, no máximo, ~20s (expiração automática) — sem precisar reconectar nem reabrir o inventário. **Pendente — in-game.**
- [ ] Memória do mod atualizada (`/update-memory`) com a lição deste fix.

## Conformidade com skills (auto-checklist, pontos relevantes)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 (AP-01) | Lifecycle de raid / estado entre raids | N/A, risco aceito | `RemoteItemLockRegistry` não tem hook explícito de limpeza em fim de raid — decisão consciente: a chave é o `Id` do item (MongoID, globalmente único, nunca reutilizado entre raids), então uma entrada esquecida de uma raid anterior **nunca pode colidir** com um item de uma raid nova (chaves diferentes). Cada entrada também expira sozinha em 20s. Crescimento ilimitado de baixíssimo risco (algumas dezenas de bytes por entrada) — mesmo padrão já aceito no item 003 (PA-01-05). |
| 2 (AP-02) | Filtro MainPlayer/Fika | ✅ | `BotInventoryController` explicitamente fora do escopo de `ResolveFikaPlayer()` (retorna `null`, `BroadcastItemLock` vira no-op) — `CustomAmmoUnloader`/`UnloadMagazine` só é relevante pro jogador humano local, confirmado por `_instantLoad`/`_fastLoad` virem de `FikaPlugin.Instance.Settings` (tela de configuração do jogador). |
| 3 (AP-03) | Alvos virtuais/overrides auditados | ✅ | Nenhum patch Harmony novo neste fix — toda a lógica está em código do próprio mod (`BaseInventoryController.UnloadMagazine`, já override existente editado diretamente) e em classes novas 100% nossas. Sem risco de AP-03. |
| 7 (AP-07) | Reentrância | N/A | Sem chamada de volta a método patcheado (não há patch Harmony neste fix). |
| 9 (AP-09) | Patch-point reconfirmado no `.cs` do dump | ✅ | `Player.cs:1276` (`UnloadMagazine` nativo), `FailedResult`, `GClass1561`/`InventoryError` (via item 023 original) confirmados por leitura direta nesta sessão. |
| 11 (AP-11) | Pacote FIKA próprio | ✅ | `ItemLockNotifyPacket` segue o padrão já estabelecido (`IPoolSubPacket`, pool manager, mesma estrutura de `PingPacket`/`DisarmTripwire`); leitura com `TryGetString` (não `GetString` cru) nos campos de string; `Execute()` com guarda de `string.IsNullOrEmpty`; envio só a partir de `BaseInventoryController.UnloadMagazine` (chamado no fluxo principal da UI, main thread); registrado por instância via pool (`GenericSubPacketPoolManager`), nunca via `bool` estático; sem `UnregisterPacket`; `BroadcastItemLock` envolvido em `try/catch` com log (airbag). |

## Histórico

| Data | Evento |
|---|---|
| 2026-10-11 | Fix criado e implementado — Opção 1 (aviso otimista via rede) aprovada pelo usuário após apresentação de duas alternativas (otimista vs. autoritativa com round-trip ao host). Compilado `Fika.Core.dll` v2.3.26 (0 erros). Validação in-game pendente. |
