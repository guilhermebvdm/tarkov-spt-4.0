# 018 — Container dropado/órfão não sincroniza entre host e convidado (item fantasma travado) · Code Review 01

**Mod:** FIKA
**Spec técnica:** [018-container-orfao-dropado-sem-refresh-02-spec-tech.md](018-container-orfao-dropado-sem-refresh-02-spec-tech.md)
**As-built:** [018-container-orfao-dropado-sem-refresh-05-asbuild.md](018-container-orfao-dropado-sem-refresh-05-asbuild.md)
**Criado:** 2026-09-26

> Memória consultada: `mods/FIKA/memory/sessions.md`, snapshot + Sessão 8-10 (nada específico ao item 018; lição da Sessão 8 sobre "nunca destruir/recriar `ObservedPlayer`" é sobre entidade de JOGADOR com perfil/saúde persistentes — não se aplica a `LootItem`, que não tem identidade além do próprio `Item`; considerada e descartada como achado). Pendências que afetam: nenhuma.
> Docs técnicos lidos (gatilho disparado): `spt-antipatterns.md` (obrigatório) + `docs/technical/fika-packet-desync-prevention-plan.md` (gatilho: pacote `INetSerializable` novo, `OrphanedContainerSyncPacket`).

## Resumo

> 🔴 Bloqueadores: 0 · 🟠 Fortes: 0 · 🟡 Médios: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 3 · Total: 3

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| [CR-01-01](#cr-01-01--a--crítico--🔴-bloqueador--✅-aplicado-em-2026-09-26) | A | 🔴 | Broadcast disparado ANTES da operação executar/suceder — sincroniza estado errado (ou nem deveria ter sincronizado) | ✅ Aplicado 2026-09-26 |
| [CR-01-02](#cr-01-02--d--arquitetura--🟡-médio--✅-aplicado-em-2026-09-26) | D | 🟡 | `OrphanedContainerSyncPacket.Deserialize` usa `GetBytesWithLength` (lança exceção) em vez de `TryGetBytesWithLength` | ✅ Aplicado 2026-09-26 |
| [CR-01-03](#cr-01-03--e--legibilidademanutenção--🟢-menor--✅-aplicado-em-2026-09-26) | E | 🟢 | `excludePeer: null` no broadcast — autor da operação recebe o próprio broadcast e sofre destruir/recriar desnecessário | ✅ Aplicado 2026-09-26 |

## Pontos

### CR-01-01 · A — Crítico · 🔴 Bloqueador · ✅ Aplicado em 2026-09-26

**Broadcast disparado ANTES da operação executar/suceder — sincroniza estado errado (ou nem deveria ter sincronizado)**

**Local:** [`mods/FIKA/modded-V2-instavel/Fika-Plugin/Fika.Core/Main/Patches/InventoryPatches/MoveOperationDescriptorPatch.cs:56-77`](../../modded-V2-instavel/Fika-Plugin/Fika.Core/Main/Patches/InventoryPatches/MoveOperationDescriptorPatch.cs#L56-L77) e o mesmo padrão em [`SplitOperationDescriptorPatch.cs:56-75`](../../modded-V2-instavel/Fika-Plugin/Fika.Core/Main/Patches/InventoryPatches/SplitOperationDescriptorPatch.cs#L56-L75)

**Problema:** A chamada de `BroadcastOrphanedContainerSync` está dentro do bloco `if (!fromAddress.Value.Equals(itemResult.Value.Parent))` (detecção de divergência), que executa **antes** de `InteractionsHandlerClass.Move(...)` (linha 77) rodar, e antes de checar `moveResult.Failed` (linha 83-87):

```csharp
if (!fromAddress.Value.Equals(itemResult.Value.Parent))
{
    FikaGlobals.LogWarning($"...");

    if (FikaBackendUtils.IsServer)
    {
        var resolution = InventoryPatchDiagnostics.ResolveOwner(fromAddress.Value);
        if (resolution.IsOrphaned)
        {
            Singleton<FikaServer>.Instance.BroadcastOrphanedContainerSync(resolution.RootItem, null); // ← aqui, ANTES do Move
        }
    }
}

var moveResult = InteractionsHandlerClass.Move(...);   // ← Move só acontece DEPOIS
if (moveResult.Failed) { ... }                          // ← e pode falhar
```

O objetivo inteiro do item 018 é transmitir o estado **corrigido/atual** do container pra outros peers. Do jeito que está:
1. Se o Move for bem-sucedido, o broadcast carrega o estado **pré-Move** (o item ainda na posição antiga) — os peers que recebem reconstroem o container com a árvore DESATUALIZADA, exatamente o problema que o item 018 existe pra resolver.
2. Se o Move **falhar** (`moveResult.Failed`, linha 83-87 — cenário plausível, é exatamente o tipo de situação que gera essa divergência em primeiro lugar), o broadcast já foi disparado mesmo assim, propagando um estado que nem é o resultado de uma operação real.

**Por que importa:** O código compila e roda, mas não implementa o comportamento que a spec técnica descreve (§1, §6[D]: "host serializa o estado ATUAL do container inteiro **pós-operação**"). Na prática, isso pode fazer OUTROS peers substituírem uma cópia local eventualmente correta por uma desatualizada — o oposto do que o item 018 deveria entregar. Sem esse fix, o bug original (item fantasma, container travado) pode continuar acontecendo, só que agora com um mecanismo de sync que roda e não corrige nada.

**Sugestão:** Mover a chamada de `BroadcastOrphanedContainerSync` pra **depois** de `moveResult.Failed`/`splitResult.Failed` serem checados com sucesso (logo antes do `__result = new MoveOperationClass(...)`/`new SplitOperationClass(...)`). Capturar `resolution` (ou só o booleano `IsOrphaned` + `resolution.RootItem`) no branch de divergência como já está, mas **disparar o broadcast só depois do Move/Split ter sucesso confirmado**:

```csharp
if (!fromAddress.Value.Equals(itemResult.Value.Parent))
{
    FikaGlobals.LogWarning($"...");
}

var moveResult = InteractionsHandlerClass.Move(...);
if (moveResult.Failed)
{
    __result = moveResult.Error;
    return false;
}

// ref: item 018 — broadcast só depois do Move confirmado bem-sucedido, com o item já
// na posição final. resolution.RootItem continua válido (mesma referência, mutada in-place).
if (FikaBackendUtils.IsServer)
{
    var resolution = InventoryPatchDiagnostics.ResolveOwner(fromAddress.Value);
    if (resolution.IsOrphaned)
    {
        Singleton<FikaServer>.Instance.BroadcastOrphanedContainerSync(resolution.RootItem, null);
    }
}

__result = new MoveOperationClass(...);
```

Como `fromAddress.Value` não muda entre o branch de divergência e o fim do método, dá pra manter a checagem de "houve divergência" como o gatilho (evita chamar `ResolveOwner` de novo sem necessidade), só adiando a CHAMADA do broadcast pra depois do sucesso confirmado. Mesmo tratamento em `SplitOperationDescriptorPatch.cs`.

**Decisão:**
- `[x]` Aceitar sugestão

**Resolução:** Sugestão aplicada conforme proposto, em ambos os arquivos.

**Aplicação:** `MoveOperationDescriptorPatch.cs`/`SplitOperationDescriptorPatch.cs` — a checagem de divergência (`hadDivergence`) continua no mesmo lugar (só como log), mas a chamada de `BroadcastOrphanedContainerSync` foi movida pra depois do `if (moveResult.Failed)`/`if (splitResult.Failed)` confirmarem sucesso, logo antes do `__result = new MoveOperationClass(...)`/`new SplitOperationClass(...)`. Aproveitado pra já aplicar CR-01-03 na mesma edição (exclusão do autor da operação do broadcast).

### CR-01-02 · D — Arquitetura · 🟡 Médio · ✅ Aplicado em 2026-09-26

**`OrphanedContainerSyncPacket.Deserialize` usa `GetBytesWithLength` (lança exceção) em vez de `TryGetBytesWithLength`**

**Local:** [`mods/FIKA/modded-V2-instavel/Fika-Plugin/Fika.Core/Networking/Packets/World/OrphanedContainerSyncPacket.cs:35`](../../modded-V2-instavel/Fika-Plugin/Fika.Core/Networking/Packets/World/OrphanedContainerSyncPacket.cs#L35)

**Problema:**

```csharp
public void Deserialize(NetDataReader reader)
{
    IsRequest = reader.GetBool();
    RootItemId = reader.GetMongoID();
    if (!IsRequest)
    {
        Data = reader.GetBytesWithLength();   // ← lança em payload truncado/malformado
    }
}
```

O doc canônico `docs/technical/fika-packet-desync-prevention-plan.md` (gatilho: qualquer pacote `INetSerializable` novo, resumido na skill `spt-mod-best-practices` §9) documenta que `NetDataReader.GetBytesWithLength()` **lança exceção** em payload truncado, e que essa exceção acontece **dentro** de `Deserialize` — um ponto que o `try/catch` do callback de recepção **não protege** (roda antes, dentro do dispatcher de pacotes da FIKA). Uma exceção não tratada ali derruba a fila de eventos de rede do frame inteiro pra **todos os peers e todos os outros mods**, não só pra este pacote. O par seguro já existe no vendorizado `NetDataReader.cs:978` (`TryGetBytesWithLength(out byte[] result)`), mas não é o que o pacote usa.

**Por que importa:** Malformação do payload é rara em condições normais (não é um bug ativo hoje), mas o blast radius de quando acontece é desproporcional — trava o processamento de pacotes de TODO MUNDO na sessão, não só desse recurso. É exatamente o cenário que o doc descreve como causa raiz de "jogador patinando" (`player skating`) quando QUALQUER pacote de QUALQUER mod tem esse problema.

**Nota de contexto:** Esse padrão (`GetX` sem `Try`) já é usado amplamente no resto do fork — inclusive no pacote que serviu de modelo pro nosso (`InteractableInitPacket.cs:14-18`, que usa `GetBool()`/`GetByteArray()` sem `Try`) e em `GetMongoID()` (sem variante `Try` disponível, usado em dezenas de lugares). Não é uma regressão introduzida por este diff especificamente — é a convenção predominante no fork. Ainda assim, como o par seguro *existe* pra `BytesWithLength` especificamente e o doc pede pra usá-lo, vale corrigir aqui.

**Sugestão:**

```csharp
public void Deserialize(NetDataReader reader)
{
    IsRequest = reader.GetBool();
    RootItemId = reader.GetMongoID();
    if (!IsRequest)
    {
        if (!reader.TryGetBytesWithLength(out var data))
        {
            Data = null; // deserialização falhou — handler já trata Data nulo/vazio como "nada a fazer"? confirmar
            return;
        }
        Data = data;
    }
}
```

Confirmar durante a aplicação que `OnOrphanedContainerSyncPacketReceived` (cliente) não quebra com `Data == null` — hoje `reader.GetItemDescriptor()` seria chamado com um `NetDataReader` vazio/nulo se isso acontecer; considerar early-return explícito no handler também.

**Decisão:**
- `[x]` Aceitar sugestão

**Resolução:** Sugestão aplicada conforme proposto.

**Aplicação:** `OrphanedContainerSyncPacket.cs:Deserialize` — `Data = reader.TryGetBytesWithLength(out var data) ? data : null;`. `FikaClient.Callbacks.cs:OnOrphanedContainerSyncPacketReceived` — early-return explícito adicionado logo no topo quando `packet.Data == null`.

### CR-01-03 · E — Legibilidade/manutenção · 🟢 Menor · ✅ Aplicado em 2026-09-26

**`excludePeer: null` no broadcast — autor da operação recebe o próprio broadcast e sofre destruir/recriar desnecessário**

**Local:** [`mods/FIKA/modded-V2-instavel/Fika-Plugin/Fika.Core/Main/Patches/InventoryPatches/MoveOperationDescriptorPatch.cs:72`](../../modded-V2-instavel/Fika-Plugin/Fika.Core/Main/Patches/InventoryPatches/MoveOperationDescriptorPatch.cs#L72) (e equivalente em `SplitOperationDescriptorPatch.cs:70`)

**Problema:** `BroadcastOrphanedContainerSync(resolution.RootItem, null)` passa `null` pra `excludePeer`, já sinalizado como `TODO confirmar durante /code-mod` na spec técnica (§5) mas nunca resolvido — o comentário do TODO nem sobreviveu pro código final. O jogador que originou a operação bem-sucedida recebe o próprio broadcast de volta e sofre o destruir/recriar do `LootItem` local (flicker visual) logo após ver sua própria ação já ter funcionado.

**Por que importa:** Puramente cosmético (o dado reconstruído é idêntico ao que o autor já tem) — não é bug funcional, mas é um "piscar" evitável na experiência de quem acabou de interagir com o próprio item.

**Sugestão:** Resolver o `NetPeer` de `player` (parâmetro do Prefix) — `player` é `IPlayer`; verificar se `FikaServer` expõe algo como `GetPeerById(int netId)` a partir de `player.NetId` (já confirmado existir em `FikaServer.cs:1190` pra outro propósito) e passar isso como `excludePeer` em vez de `null`. Se `player` puder ser um `ObservedPlayer`/bot sem `NetPeer` direto associado, manter fallback pra `null` nesse caso.

**Decisão:**
- `[x]` Aceitar sugestão

**Resolução:** Sugestão aplicada conforme proposto, na mesma edição do CR-01-01 (o código de `excludePeer` já fica no ponto onde o broadcast acontece, movido pelo fix daquele achado).

**Aplicação:** `MoveOperationDescriptorPatch.cs`/`SplitOperationDescriptorPatch.cs` — `var excludePeer = (player is FikaPlayer fikaPlayer) ? Singleton<FikaServer>.Instance.GetPeerById(fikaPlayer.NetId) : null;` passado como segundo argumento de `BroadcastOrphanedContainerSync`. Fallback pra `null` (broadcast pra todos) se `player` não for `FikaPlayer`.

## Histórico

| Data | Evento |
|---|---|
| 2026-09-26 | Code review 01 criada — 3 achados (1🔴/0🟠/1🟡/1🟢) |
| 2026-09-26 | Aplicação automática de 3 achados via `/apply-code-review` — IDs aplicados: CR-01-01, CR-01-02, CR-01-03. Build local validado (0 erros). |
