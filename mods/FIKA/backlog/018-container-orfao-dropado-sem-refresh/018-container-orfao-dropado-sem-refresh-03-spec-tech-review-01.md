# 018 — Container dropado/órfão não sincroniza entre host e convidado (item fantasma travado) · Review Técnica 01

**Mod:** FIKA
**Spec técnica revisada:** [018-container-orfao-dropado-sem-refresh-02-spec-tech.md](018-container-orfao-dropado-sem-refresh-02-spec-tech.md)
**Data:** 2026-09-26

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 1 · 🟢 Menores: 0 · ✅ Resolvidos: 1 · Total: 1

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| [PA-01-01](#pa-01-01--c--erro-de-lógica--🟡-importante) | C | 🟡 | Stubs de §5 usam duas APIs com assinatura/nome errados — não compilariam como estavam | ✅ Resolvido 2026-09-26 |

## Pontos

### PA-01-01 · C — Erro de Lógica · 🟡 Importante · ✅ Resolvido em 2026-09-26

**Stubs de §5 usam duas APIs com assinatura/nome errados — não compilariam como estavam**

**Problema:** Verificação direta contra o código (não só a spec) achou duas divergências:
1. `EFTItemSerializerClass.SerializeItem(rootContainerItem)` foi escrito com 1 argumento, mas a assinatura real (`EFTItemSerializerClass.cs:103`) exige 2: `SerializeItem(Item item, ISearchController searchController)`. Já existe precedente exato no próprio fork (`Main/Players/FikaPlayer.cs:1643`): `EFTItemSerializerClass.SerializeItem(Inventory.Equipment, FikaGlobals.SearchControllerSerializer)`.
2. `SendDataToAll(...)` não existe em `FikaServer.cs` — o método real com a assinatura certa ("manda pra todos os peers exceto um") é `SendData<T>(ref T packet, DeliveryMethod deliveryMethod, NetPeer peerToIgnore) where T : INetSerializable` (`FikaServer.cs:683`), que já bate exatamente com `OrphanedContainerSyncPacket : INetSerializable` proposto em §5.

**Por que importa:** Os stubs, como escritos, não compilariam — teriam que ser corrigidos ad-hoc durante o `/code-mod`, sem o registro formal de qual era o erro nem por que a correção é a certa.

**Sugestão:** Corrigir os dois stubs em §5 pra usar as assinaturas reais confirmadas.

**Decisão:**
- `[x]` Aceitar sugestão

**Resolução:** Sugestão aplicada — stubs corrigidos em §5.

## Histórico

| Data | Evento |
|---|---|
| 2026-09-26 | Review técnica 01 criada e achado PA-01-01 resolvido na mesma passada — sem bloqueadores pendentes |
