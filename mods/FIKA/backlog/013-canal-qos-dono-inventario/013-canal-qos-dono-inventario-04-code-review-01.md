# 013 — Roteamento de Canal QoS por Dono do Inventário · Code Review 01

**Mod:** FIKA  
**Target / Fork:** `mods/FIKA/modded-V3-instavel/`  
**Spec funcional:** [013-canal-qos-dono-inventario-01-spec.md](013-canal-qos-dono-inventario-01-spec.md)  
**Spec técnica:** [013-canal-qos-dono-inventario-02-spec-tech.md](013-canal-qos-dono-inventario-02-spec-tech.md)  
**Asbuild:** [013-canal-qos-dono-inventario-05-asbuild.md](013-canal-qos-dono-inventario-05-asbuild.md)  
**Data:** 2026-09-27  

> Análise crítica do código implementado por `/code-mod` no fork limpo `modded-V3-instavel`. Cada achado recebe um ID `CR-01-MM` permanente.

## Resumo

> 🔴 Bloqueadores: 0 · 🟠 Fortes: 0 · 🟡 Médios: 1 · 🟢 Menores: 3 · ✅ Resolvidos: 4 · Total: 4

## Índice

| ID | Categoria | Impacto | Título | Status |
| --- | --- | --- | --- | --- |
| [CR-01-01](#cr-01-01--b--bug-latente--🟡-médio) | B | 🟡 | Broadcast no Host para único peer concorrente usa Canal 0 por construção | `[x]` Aceito (por design) |
| [CR-01-02](#cr-01-02--d--arquitetura--🟢-menor) | D | 🟢 | Transição de `_dataWriter.AsReadOnlySpan()` para `_dataWriter` em `SendToAll` | `[x]` Aceito (validado) |
| [CR-01-03](#cr-01-03--c--gap-vs-spec--🟢-menor) | C | 🟢 | Escopo do seletor `GetChannelForSubPacket` restrito a `InventoryOperation` e `OperationCallback` | `[x]` Aceito (por design) |
| [CR-01-04](#cr-01-04--e--legibilidademanutenção--🟢-menor) | E | 🟢 | Preservação de rastreabilidade de código nos comentários inline | `[x]` Aceito (validado) |

## Categorias

- **A — Crítico** — bug grave, crash garantido, corrupção de estado, security issue.
- **B — Bug latente** — comportamento errado em cenário plausível, não acionado pelo caminho golden.
- **C — Gap vs. spec** — código não implementa critério de aceite, corner case, ou AC da spec.
- **D — Arquitetura** — viola padrões do repo, duplica código, leak de estado, abuso de reflection.
- **E — Legibilidade/manutenção** — nomes ruins, comentário "porquê" ausente, código morto, complexidade desnecessária.
- **F — Melhoria opcional** — refactor de qualidade, micro-otimização, simplificação.

## Impacto

- 🔴 **Bloqueador** — fix obrigatório antes de fechar o item.
- 🟠 **Forte** — fix recomendado; pode ser deferido para `06-fix-NN.md` futuro.
- 🟡 **Médio** — anotar, decidir caso a caso.
- 🟢 **Menor** — opcional.

---

## Pontos

### CR-01-01 · B — Bug latente · 🟡 Médio

**Broadcast no Host para único peer concorrente usa Canal 0 por construção**

**Local:** [`mods/FIKA/modded-V3-instavel/Fika-Plugin/Fika.Core/Networking/FikaServer.cs:621-634`](file:///d:/Projetos/GITHUB/TARKOV/tarkov-spt-4.0/mods/FIKA/modded-V3-instavel/Fika-Plugin/Fika.Core/Networking/FikaServer.cs#L621-L634)

**Problema:**
No método `FikaServer.SendGenericPacket`, a decisão de topologia é estática:
```csharp
var channel = NetworkChannels.GetChannelForSubPacket(type, isSinglePeerSend: false);
SendNetReusable(ref packet, DeliveryMethod.ReliableOrdered, channel, broadcast, peerToIgnore);
```
Em uma partida de apenas 2 jogadores (Host + 1 Convidado), o broadcast do servidor (`peerToIgnore = Convidado A`) para uma operação de bot no Host enviará para 1 único destinatário restante (Convidado A). Mesmo sendo tecnicamente um envio para um único peer na prática daquela sessão, ele é roteado pelo Canal 0.

**Por que importa:**
Isso é um comportamento desejado pela spec para garantir que replicações de bots nunca ultrapassem seus `SendCharacter`, mas vale notar: a latência de replicação para outros jogadores será a latência normal da fila do Canal 0. O canal prioritário (Canal 1) beneficia exclusivamente a resposta direta (ACK) do jogador que iniciou a ação.

**Sugestão:**
Manter como está. A decisão é correta e intencional, pois o objetivo principal é evitar o *Head-of-Line Blocking* do ACK do próprio operador (que causava o falso timeout de 5s no Watchdog) e prevenir a corrida com spawn de corpos para terceiros.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão (manter como está)
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar: _________________

---

### CR-01-02 · D — Arquitetura · 🟢 Menor

**Transição de `_dataWriter.AsReadOnlySpan()` para `_dataWriter` em `SendToAll`**

**Local:** [`mods/FIKA/modded-V3-instavel/Fika-Plugin/Fika.Core/Networking/FikaClient.cs:407`](file:///d:/Projetos/GITHUB/TARKOV/tarkov-spt-4.0/mods/FIKA/modded-V3-instavel/Fika-Plugin/Fika.Core/Networking/FikaClient.cs#L407) e [`FikaServer.cs:650`](file:///d:/Projetos/GITHUB/TARKOV/tarkov-spt-4.0/mods/FIKA/modded-V3-instavel/Fika-Plugin/Fika.Core/Networking/FikaServer.cs#L650)

**Problema:**
A sobrecarga antiga de `SendNetReusable` chamava `_netClient.SendToAll(_dataWriter.AsReadOnlySpan(), deliveryMethod);`. A nova sobrecarga com `channelNumber` invoca `_netClient.SendToAll(_dataWriter, channelNumber, deliveryMethod);`.

**Por que importa:**
No LiteNetLib ([NetManager.cs:255](file:///d:/Projetos/GITHUB/TARKOV/tarkov-spt-4.0/references/fika-plugin/Fika.Core/Networking/LiteNetLib/NetManager.cs#L255)), `SendToAll(NetDataWriter writer, ...)` delega internamente para `SendToAll(writer.Data, 0, writer.Length, ...)`, copiando imediatamente os bytes para as filas de pacote dos peers antes de retornar. A chamada é segura e alocação zero.

**Sugestão:**
Nenhuma alteração necessária; padrão perfeitamente compatível com o LiteNetLib nativo do FIKA.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão (validado)
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar: _________________

---

### CR-01-03 · C — Gap vs. spec · 🟢 Menor

**Escopo do seletor `GetChannelForSubPacket` restrito a `InventoryOperation` e `OperationCallback`**

**Local:** [`mods/FIKA/modded-V3-instavel/Fika-Plugin/Fika.Core/Networking/NetworkUtils.cs:185-210`](file:///d:/Projetos/GITHUB/TARKOV/tarkov-spt-4.0/mods/FIKA/modded-V3-instavel/Fika-Plugin/Fika.Core/Networking/NetworkUtils.cs#L185-L210)

**Problema:**
A implementação de `GetChannelForSubPacket` cobre estritamente:
```csharp
Packets.Generic.EGenericSubPacketType.InventoryOperation => isSinglePeerSend ? ChannelInventory : ChannelGeneral,
Packets.Generic.EGenericSubPacketType.OperationCallback => isSinglePeerSend ? ChannelInventory : ChannelGeneral,
_ => ChannelGeneral
```
Outros tipos de pacotes como `ItemPacket` ou requisições de stashes não foram incluídos no Canal 1.

**Por que importa:**
O escopo da spec técnica e funcional do item 013 (e 007) era focado estritamente nas operações que disparam o watchdog de 5 segundos (`FikaPlayer.WaitingForCallback`). Deixar outros tipos no Canal 0 evita fragmentação desnecessária de ordenação e é o comportamento mais conservador e estável possível.

**Sugestão:**
Manter a lista restrita conforme implementado. Caso novos gargalos apareçam em testes in-game com outros subpacotes, abrir novo item de backlog dedicado.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar: _________________

---

### CR-01-04 · E — Legibilidade/manutenção · 🟢 Menor

**Preservação de rastreabilidade de código nos comentários inline**

**Local:** [`NetworkUtils.cs`](file:///d:/Projetos/GITHUB/TARKOV/tarkov-spt-4.0/mods/FIKA/modded-V3-instavel/Fika-Plugin/Fika.Core/Networking/NetworkUtils.cs#L185), [`FikaClient.cs`](file:///d:/Projetos/GITHUB/TARKOV/tarkov-spt-4.0/mods/FIKA/modded-V3-instavel/Fika-Plugin/Fika.Core/Networking/FikaClient.cs#L398) e [`FikaServer.cs`](file:///d:/Projetos/GITHUB/TARKOV/tarkov-spt-4.0/mods/FIKA/modded-V3-instavel/Fika-Plugin/Fika.Core/Networking/FikaServer.cs#L628)

**Problema:**
Código modificado possui anotações `// ref: backlog/013-canal-qos-dono-inventario`.

**Por que importa:**
Conforme convenções do repositório, rastreabilidade explícita auxilia futuros desenvolvedores e assistentes a entenderem o motivo de cada método e constante.

**Sugestão:**
Aprovado sem ressalvas.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar: _________________
