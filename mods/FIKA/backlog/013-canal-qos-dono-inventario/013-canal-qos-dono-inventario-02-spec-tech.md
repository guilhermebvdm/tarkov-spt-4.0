# 013 — Roteamento de Canal QoS por Dono do Inventário · Spec Técnica

**Mod:** FIKA  
**Target:** `mods/FIKA/modded-V3-instavel/`  
**Versão Alvo:** `2.3.22` (SemVer patch sobre `2.3.21` de `modded-V3-instavel`)  
**Spec funcional:** [013-canal-qos-dono-inventario-01-spec.md](013-canal-qos-dono-inventario-01-spec.md)  
**Criado:** 2026-09-23  
**Revisado (V3):** 2026-09-27 — adaptação para o fork limpo `modded-V3-instavel` consolidando os itens 007 + 013  

> Fonte primária: código do FIKA no fork limpo ([`mods/FIKA/modded-V3-instavel/`](../../modded-V3-instavel/)). Como o `modded-V3-instavel` parte da base estável 2.3.21 (onde o item 007 ainda não havia sido aplicado), esta implementação consolida a infraestrutura de QoS (alocação e despacho no canal 1) e o roteamento por topologia de envio (1:1 no canal 1; broadcast no canal 0) diretamente de forma segura e atômica. Todas as referências de linha abaixo foram conferidas em `mods/FIKA/modded-V3-instavel/Fika-Plugin/Fika.Core/` nesta sessão.

## 1. Estratégia

**Revisão de abordagem (review 01, PA-01-01/PA-01-02):** a primeira versão desta spec técnica decidia o canal comparando o `NetId` do "dono" do inventário-alvo contra o `NetId` de quem enviou o pacote (`actor == target ⇒ canal rápido`). A review 01 encontrou dois casos reais em que essa comparação dá o resultado errado:

- O relay do servidor pros demais peers (`FikaServer.SendGenericPacket`) **nunca é um envio 1:1** — confirmado em [`FikaServer.cs:637-646`](../../modded-V3-instavel/Fika-Plugin/Fika.Core/Networking/FikaServer.cs#L637-L646), quem decide os destinatários é `peerToIgnore` passado pro `_netServer.SendToAll(..., peerToIgnore)` — ou seja, é sempre "todos os peers, menos no máximo um". Se o alvo da operação é o próprio ator que a originou (ex.: jogador A recarregando a própria arma), `actor == target` mandava esse relay pro canal rápido — mas o canal seguro pra cada destinatário depende de **ele já ter processado o `SendCharacter` daquela entidade**, não de quem a operou.
- O callback de volta pro peer que pediu a operação (`SendGenericPacketToPeer`) **é sempre 1:1**, mas carrega o `NetId` do alvo original (que pode ser um terceiro, ex.: um corpo sendo lootado) — `actor == target` dava falso nesse caso e mandava o ACK pro canal lento, mesmo esse envio sendo seguro (o peer só conseguiu pedir a operação porque já tinha aquele inventário carregado localmente).

**Abordagem revisada:** o canal correto depende da **topologia do envio**, não de quem é o dono do inventário-alvo:

- **Envio 1:1** (cliente → servidor via `FikaClient.SendGenericPacket`; servidor → o peer que originou o pedido via `FikaServer.SendGenericPacketToPeer`) — sempre seguro pro canal rápido (`ChannelInventory = 1`). O servidor é sempre autoritativo/completo (não tem "descoberta" pendente de nenhuma entidade); o peer que originou um pedido só conseguiu fazê-lo porque já tinha aquele inventário — próprio ou de terceiro — carregado localmente.
- **Envio pra múltiplos destinatários** (`FikaServer.SendGenericPacket`, broadcast pra todos os peers menos no máximo um) — sempre canal geral (`ChannelGeneral = 0`), incondicionalmente, pra `InventoryOperation`/`OperationCallback`. Qualquer um dos destinatários pode não ter processado ainda o `SendCharacter` da entidade-alvo — preserva a ordem relativa com esse `SendCharacter`, fechando a corrida relatada tanto pra corpos/bots quanto pra jogadores vivos.

Informação estruturalmente sabida por cada método:

- `FikaClient.SendGenericPacket` ([Networking/FikaClient.cs:392](../../modded-V3-instavel/Fika-Plugin/Fika.Core/Networking/FikaClient.cs#L392)) é sempre 1:1 (cliente só tem um peer: o servidor).
- `FikaServer.SendGenericPacketToPeer` ([Networking/FikaServer.cs:629](../../modded-V3-instavel/Fika-Plugin/Fika.Core/Networking/FikaServer.cs#L629)) é sempre 1:1 por definição (usa `SendNetReusableToPeer`, envia só pro `peer` recebido).
- `FikaServer.SendGenericPacket` ([Networking/FikaServer.cs:621](../../modded-V3-instavel/Fika-Plugin/Fika.Core/Networking/FikaServer.cs#L621)) é sempre potencialmente-múltiplo (usa `SendNetReusable` → `_netServer.SendToAll`).

## 2. Pontos de patch

Não há alvo no Assembly do EFT — a tabela abaixo lista os pontos de modificação no código do próprio FIKA no fork limpo `modded-V3-instavel`.

| Arquivo (FIKA, `modded-V3-instavel`) | Tipo | Motivo |
|---|---|---|
| [NetworkUtils.cs:L184](file:///d:/Projetos/GITHUB/TARKOV/tarkov-spt-4.0/mods/FIKA/modded-V3-instavel/Fika-Plugin/Fika.Core/Networking/NetworkUtils.cs#L184) | Nova classe | Adicionar `public static class NetworkChannels` com constantes `ChannelGeneral = 0`, `ChannelInventory = 1` e método `GetChannelForSubPacket(type, isSinglePeerSend)`. |
| [FikaClient.cs:L392-423](file:///d:/Projetos/GITHUB/TARKOV/tarkov-spt-4.0/mods/FIKA/modded-V3-instavel/Fika-Plugin/Fika.Core/Networking/FikaClient.cs#L392-L423) | Modificação direta | Adicionar sobrecarga de `SendNetReusable` recebendo `byte channelNumber`, preservando sobrecarga de compatibilidade; em `SendGenericPacket`, chamar `NetworkChannels.GetChannelForSubPacket(type, isSinglePeerSend: true)`. |
| [FikaServer.cs:L621-680](file:///d:/Projetos/GITHUB/TARKOV/tarkov-spt-4.0/mods/FIKA/modded-V3-instavel/Fika-Plugin/Fika.Core/Networking/FikaServer.cs#L621-L680) | Modificação direta | Adicionar sobrecargas de `SendNetReusable` e `SendNetReusableToPeer` recebendo `byte channelNumber`; em `SendGenericPacket`, usar `isSinglePeerSend: false`; em `SendGenericPacketToPeer`, usar `isSinglePeerSend: true`. |
| [FikaPlugin.cs:L41-49](file:///d:/Projetos/GITHUB/TARKOV/tarkov-spt-4.0/mods/FIKA/modded-V3-instavel/Fika-Plugin/Fika.Core/FikaPlugin.cs#L41-L49) | Modificação direta | Bump de versão SemVer patch: `2.3.21` → `2.3.22`. |
| [Fika.Core.csproj:L6](file:///d:/Projetos/GITHUB/TARKOV/tarkov-spt-4.0/mods/FIKA/modded-V3-instavel/Fika-Plugin/Fika.Core/Fika.Core.csproj#L6) | Modificação direta | `<Version>2.3.22</Version>`. |

`HostInventoryController.cs`, `ClientInventoryController.cs` e `BotInventoryController.cs` — auditados, **sem alteração** (chamam `SendGenericPacket` via interface `IFikaNetworkManager`).

## 3. Novas propriedades F12 (BepInEx)

N/A — este item não introduz `ConfigEntry` nova. A decisão de canal é puramente de transporte de rede por topologia de envio.

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `Fika-Plugin/Fika.Core/Networking/NetworkUtils.cs` | MODIFICAR | Introduzir classe `NetworkChannels` com roteamento por topologia `isSinglePeerSend`. |
| `Fika-Plugin/Fika.Core/Networking/FikaClient.cs` | MODIFICAR | Sobrecarga com `channelNumber` e chamada com `isSinglePeerSend: true`. |
| `Fika-Plugin/Fika.Core/Networking/FikaServer.cs` | MODIFICAR | Sobrecargas com `channelNumber` e chamadas com `isSinglePeerSend: false` (broadcast) e `true` (peer único). |
| `Fika-Plugin/Fika.Core/FikaPlugin.cs` | MODIFICAR | Bump de versão SemVer patch `2.3.21` → `2.3.22`. |
| `Fika-Plugin/Fika.Core/Fika.Core.csproj` | MODIFICAR | `<Version>` acompanha o bump acima (`2.3.22`). |

## 5. Stubs de código

```csharp
// Networking/NetworkUtils.cs
using System.Runtime.CompilerServices;

namespace Fika.Core.Networking;

public static class NetworkChannels
{
    public const byte ChannelGeneral = 0;
    public const byte ChannelInventory = 1;

    // Canal rápido (1) só em envio 1:1 (cliente→servidor, ou servidor→o peer que
    // originou o pedido) — nesses casos o destinatário já tem contexto garantido
    // sobre a entidade envolvida (é autoritativo, ou já carregou aquele inventário
    // localmente pra poder pedir a operação). Envio pra múltiplos peers (broadcast
    // do servidor) sempre cai no canal geral (0) — a mesma fila do SendCharacter
    // que estabelece cada entidade — porque qualquer um dos destinatários pode
    // ainda não ter processado o SendCharacter daquele alvo (item 010, catch-up de
    // raid em andamento). Ver review 01, PA-01-01/PA-01-02, pra evidência de código
    // de por que "dono do inventário" (comparação de NetId) não é o critério certo.
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static byte GetChannelForSubPacket(EGenericSubPacketType type, bool isSinglePeerSend)
    {
        switch (type)
        {
            case EGenericSubPacketType.InventoryOperation:
            case EGenericSubPacketType.OperationCallback:
                return isSinglePeerSend ? ChannelInventory : ChannelGeneral;
            default:
                return ChannelGeneral;
        }
    }
}
```

```csharp
// Networking/FikaClient.cs — trecho de SendGenericPacket (assinatura/corpo já existentes, só o cálculo do canal muda)
public void SendGenericPacket(EGenericSubPacketType type, IPoolSubPacket subpacket, bool broadcast = false, NetPeer peerToIgnore = null)
{
    var packet = _genericPacket;
    packet.Type = type;
    packet.SubPacket = subpacket;

    // Cliente só tem um peer (o servidor) — todo envio daqui é 1:1 por definição.
    var channel = NetworkChannels.GetChannelForSubPacket(type, isSinglePeerSend: true);

    SendNetReusable(ref packet, DeliveryMethod.ReliableOrdered, channel, broadcast, peerToIgnore);
}

// Networking/FikaClient.cs — sobrecargas de SendNetReusable com canal
public void SendNetReusable<T>(ref T packet, DeliveryMethod deliveryMethod, byte channelNumber, bool broadcast = false, NetPeer peerToIgnore = null) where T : INetReusable
{
    _dataWriter.Reset();
    _dataWriter.Put(broadcast);
    _dataWriter.PutEnum(EPacketType.Serializable);

    _packetProcessor.WriteNetReusable(_dataWriter, ref packet);
    _netClient.SendToAll(_dataWriter, channelNumber, deliveryMethod);

    packet.Clear();
}

public void SendNetReusable<T>(ref T packet, DeliveryMethod deliveryMethod, bool broadcast = false, NetPeer peerToIgnore = null) where T : INetReusable
{
    SendNetReusable(ref packet, deliveryMethod, 0, broadcast, peerToIgnore);
}
```

```csharp
// Networking/FikaServer.cs — trechos de SendGenericPacket/SendGenericPacketToPeer
public void SendGenericPacket(EGenericSubPacketType type, IPoolSubPacket subpacket, bool broadcast = false, NetPeer peerToIgnore = null)
{
    var packet = _genericPacket;
    packet.Type = type;
    packet.SubPacket = subpacket;

    // ref: Networking/FikaServer.cs:637-646 — SendNetReusable ignora o parâmetro
    // `broadcast` e envia sempre via SendToAll(..., peerToIgnore); ou seja, este método
    // é sempre "todos os peers, menos no máximo um" — nunca um envio 1:1 real.
    var channel = NetworkChannels.GetChannelForSubPacket(type, isSinglePeerSend: false);

    SendNetReusable(ref packet, DeliveryMethod.ReliableOrdered, channel, broadcast, peerToIgnore);
}

public void SendGenericPacketToPeer(EGenericSubPacketType type, IPoolSubPacket subpacket, NetPeer peer)
{
    var packet = _genericPacket;
    packet.Type = type;
    packet.SubPacket = subpacket;

    // Sempre 1:1 por definição (SendNetReusableToPeer manda só pro `peer` recebido)
    // — o peer só chega a pedir a operação porque já tinha aquele inventário
    // (próprio ou de terceiro) carregado localmente, então devolver rápido não
    // tem risco de corrida de descoberta (ver review 01, PA-01-02).
    var channel = NetworkChannels.GetChannelForSubPacket(type, isSinglePeerSend: true);

    SendNetReusableToPeer(ref packet, DeliveryMethod.ReliableOrdered, channel, peer);
}

// Networking/FikaServer.cs — sobrecargas de SendNetReusable / SendNetReusableToPeer com canal
public void SendNetReusable<T>(ref T packet, DeliveryMethod deliveryMethod, byte channelNumber, bool broadcast = false, NetPeer peerToIgnore = null) where T : INetReusable
{
    _dataWriter.Reset();
    _dataWriter.PutEnum(EPacketType.Serializable);

    _packetProcessor.WriteNetReusable(_dataWriter, ref packet);
    _netServer.SendToAll(_dataWriter, channelNumber, deliveryMethod, peerToIgnore);

    packet.Clear();
}

public void SendNetReusable<T>(ref T packet, DeliveryMethod deliveryMethod, bool broadcast = false, NetPeer peerToIgnore = null) where T : INetReusable
{
    SendNetReusable(ref packet, deliveryMethod, 0, broadcast, peerToIgnore);
}

public void SendNetReusableToPeer<T>(ref T packet, DeliveryMethod deliveryMethod, byte channelNumber, NetPeer peer) where T : INetReusable
{
    _dataWriter.Reset();
    _dataWriter.PutEnum(EPacketType.Serializable);

    _packetProcessor.WriteNetReusable(_dataWriter, ref packet);
    peer.Send(_dataWriter, channelNumber, deliveryMethod);

    packet.Clear();
}

public void SendNetReusableToPeer<T>(ref T packet, DeliveryMethod deliveryMethod, NetPeer peer) where T : INetReusable
{
    SendNetReusableToPeer(ref packet, deliveryMethod, 0, peer);
}
```

## 6. Fluxo de dados

```
Cenário A (jogador recarrega a própria arma — deve continuar no canal rápido pro ACK):
[A] ClientInventoryController → FikaClient.SendGenericPacket(InventoryOperation)
  → isSinglePeerSend=true → ChannelInventory (1) — sem concorrência com SendCharacter
    de bots (canal 0) no trecho cliente→servidor.
[Servidor] OnInventoryPacketReceived → SendGenericPacketToPeer(OperationCallback, peer=A)
  → isSinglePeerSend=true → ChannelInventory (1) — ACK de A chega rápido, watchdog
    (item 002/007) não drena a operação. Fix do item 007 preservado.

Cenário B (jogador A descarrega carregador do rig do corpo netId=42 — bug relatado):
[A] → FikaClient.SendGenericPacket(InventoryOperation{NetId=42}) → isSinglePeerSend=true
  → ChannelInventory (1) — só o trecho cliente→servidor, sem risco (servidor é autoritativo).
[Servidor] SendGenericPacketToPeer(OperationCallback{NetId=42}, peer=A) → isSinglePeerSend=true
  → ChannelInventory (1) — ACK de volta pra A também rápido (A já tinha o corpo 42
    carregado localmente pra poder pedir a operação — sem risco de corrida).
[Servidor] SendGenericPacket(InventoryOperation{NetId=42}, peerToIgnore=peerA) — broadcast
  pros demais peers (B, C, ...) → isSinglePeerSend=false → ChannelGeneral (0) — mesma
  fila ordenada do SendCharacter{NetId=42} que estabelece o corpo pra cada um deles →
  sem corrida, mesmo se B ou C ainda não tiverem processado esse SendCharacter.

Cenário C (jogador A recarrega a própria arma; jogador C acabou de invadir a raid — item 010):
[Servidor] SendGenericPacket(InventoryOperation{NetId=A}, peerToIgnore=peerA) — broadcast
  pros demais peers → isSinglePeerSend=false → ChannelGeneral (0), independente de o
  alvo ser o próprio A — protege C, que pode ainda não ter processado o
  SendCharacter{NetId=A} da rajada de catch-up (item 010). Corrige PA-01-01.
```

## 7. Riscos e dependências

- **Consolidação dos Itens `007` e `013`:** Como o fork `modded-V3-instavel` parte da base estável `2.3.21`, a classe `NetworkChannels` e as sobrecargas com `channelNumber` em `SendNetReusable` estão sendo introduzidas de uma só vez. Não há risco de estado legado nem de código intermediário inconsistente.
- **Risco de regressão no Canal 0:** Todas as outras mensagens que chamam `SendNetReusable` continuam caindo no overload de compatibilidade com `channelNumber = 0`, garantindo estrita integridade com o tráfego geral.
- **Compatibilidade de rede LiteNetLib:** O LiteNetLib em `FikaClient.cs:146` e `FikaServer.cs:161` já aloca `ChannelsCount = 2`. O canal 1 opera em paralelo com entrega `ReliableOrdered`.
- **Isolamento de invasão / AoI / Item 018:** Como decidido para a baseline V3, os itens 010 (Invasão), 011 (AoI multithreading) e 018 (Container órfão com bug de loot de corpos) estão totalmente isolados/descartados. O canal 1 será restrito a inventário 1:1 e o canal 0 a broadcast para todos os peers, blindando o tráfego de rede contra corridas sem qualquer dependência desses outros itens.

## 8. Checklist de implementação

- [x] Criar classe `NetworkChannels` em `NetworkUtils.cs` com constantes `ChannelGeneral = 0`, `ChannelInventory = 1` e `GetChannelForSubPacket(type, isSinglePeerSend)`.
- [x] Adicionar sobrecarga de `SendNetReusable` com `channelNumber` em `FikaClient.cs` e atualizar `SendGenericPacket` para passar `isSinglePeerSend: true`.
- [x] Adicionar sobrecargas de `SendNetReusable` e `SendNetReusableToPeer` com `channelNumber` em `FikaServer.cs`; atualizar `SendGenericPacket` com `isSinglePeerSend: false` e `SendGenericPacketToPeer` com `isSinglePeerSend: true`.
- [x] Preservar sobrecargas padrão de `SendNetReusable(..., channelNumber = 0)` para compatibilidade total de chamadas existentes.
- [x] Incrementar SemVer patch em `FikaPlugin.cs` e `Fika.Core.csproj` de `2.3.21` para `2.3.22`.
- [x] Compilação limpa via `dotnet build -c Release` em `mods/FIKA/modded-V3-instavel/Fika-Plugin/Fika.Core/` com 0 erros e 0 warnings novos (binários estritamente dentro da pasta do mod).

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid: start hook + stop hooks idempotentes — AP-01 | N/A | Não há hooks de lifecycle; canais são gerenciados diretamente nas instâncias de rede. |
| 2 | Filtro MainPlayer/Fika em todo patch — AP-02 | ✅ | O roteamento distingue explicitamente envio 1:1 de broadcast. |
| 3 | Alvos ofuscados/virtuais resolvidos por assinatura — AP-03 | N/A | Código interno do FIKA sem patches no EFT. |
| 4 | Mudança de estado via API canônica do EFT — AP-04 | N/A | Não altera estado interno de jogo. |
| 5 | Estado entre raids coberto | N/A | `isSinglePeerSend` é sem estado, estático por topologia de envio. |
| 6 | ConfigEntry sem ambiguidade — AP-05 | N/A | Sem novas configurações no F12. |
| 7 | Re-invocação de método com reentry-guard — AP-07 | N/A | Sem recursão. |
| 8 | Sem caches em mudança de contexto — AP-08 | N/A | Sem caches intermediários. |
| 9 | Patch-points conferidos no código do mod — AP-09 | ✅ | Todos os métodos e linhas conferidos diretamente em `mods/FIKA/modded-V3-instavel/`. |
| 10 | Skill EFT usada como lever confirmada não-inerte — AP-10 | N/A | Não utiliza skills EFT. |
| 11 | Pacote FIKA próprio: integridade e thread-safety — AP-11 | ✅ | Mantém integridade dos pacotes existentes sem alterar envelopes nem payloads. |

## Histórico

| Data | Evento |
|---|---|
| 2026-09-23 | Spec técnica original criada para o fork `modded-V2-instavel`. |
| 2026-09-23 | Revisão técnica 01 corrigiu o critério de decisão de dono para topologia de envio (`isSinglePeerSend`). |
| 2026-09-27 | Adaptação e reformulação para aplicação no fork limpo `mods/FIKA/modded-V3-instavel/` consolidando 007 e 013 na versão `2.3.22`. |
