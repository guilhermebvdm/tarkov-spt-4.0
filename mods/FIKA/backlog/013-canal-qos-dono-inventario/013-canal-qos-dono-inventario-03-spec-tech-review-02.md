# 013 — Roteamento de Canal QoS por Dono do Inventário · Review Técnica 02 (Target V3)

**Mod:** FIKA  
**Target:** `mods/FIKA/modded-V3-instavel/`  
**Versão Alvo:** `2.3.22` (SemVer patch sobre `2.3.21` de `modded-V3-instavel`)  
**Spec técnica revisada:** [013-canal-qos-dono-inventario-02-spec-tech.md](013-canal-qos-dono-inventario-02-spec-tech.md)  
**Data:** 2026-09-27  

> Análise crítica da spec técnica adaptada para a baseline limpa `modded-V3-instavel` (v2.3.21). Cada ponto recebe um ID `PA-02-MM` (review 02, ponto MM).

## Resumo

> 🔴 Bloqueadores: 1 · 🟡 Importantes: 2 · 🟢 Menores: 1 · Total: 4

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| [PA-02-01](#pa-02-01--c--erros-de-compatibilidade--🔴-bloqueador) | C | 🔴 | Baseline V3 não possui a infraestrutura do item 007 (`NetworkChannels` e overloads) | 🟡 Requer implementação atômica |
| [PA-02-02](#pa-02-02--b--edge-cases--🟡-importante) | B | 🟡 | Sobrecargas legadas de `SendNetReusable` devem garantir Canal 0 estrito | 🟡 Requer sobrecarga explícita |
| [PA-02-03](#pa-02-03--c--erros-de-lógica--🟡-importante) | C | 🟡 | Validação de tipos de buffer (`NetDataWriter` vs `ReadOnlySpan<byte>`) nas APIs do LiteNetLib | 🟡 Requer conformidade de assinatura |
| [PA-02-04](#pa-02-04--a--gaps-de-especificação--🟢-menor) | A | 🟢 | Sincronização estrita de SemVer (2.3.22) e isolamento de compilação sem leak para o jogo | 🟡 Requer bump pré-compilação |

## Categorias

- **A — Gaps de Especificação:** informações ausentes que ambiguam a implementação
- **B — Edge Cases:** cenários válidos não cobertos
- **C — Erros de Lógica / Compatibilidade:** pressupostos errados, contradições, quebras de build ou regressões

## Impacto

- 🔴 **Bloqueador** — impede a compilação ou causa quebra funcional garantida
- 🟡 **Importante** — pode causar comportamento incorreto em cenários de borda ou desordem de pacotes
- 🟢 **Menor** — qualidade/clareza, conformidade com regras do projeto

---

## Pontos Críticos

### PA-02-01 · C — Erros de Compatibilidade · 🔴 Bloqueador

**Baseline V3 não possui a infraestrutura do item 007 (`NetworkChannels` e overloads)**

- **Problema:** A spec técnica original (criada para o `modded-V2-instavel`) assumia que o item `007` já estava implementado e que `NetworkChannels` já existia em [`Networking/NetworkUtils.cs`](../../modded-V3-instavel/Fika-Plugin/Fika.Core/Networking/NetworkUtils.cs). No entanto, o `modded-V3-instavel` foi inicializado a partir da versão estável `2.3.21` de `modded`, onde:
  1. `NetworkChannels` **não existe** em `NetworkUtils.cs`.
  2. `FikaClient.cs` não possui nenhuma sobrecarga de `SendNetReusable` recebendo `byte channelNumber`.
  3. `FikaServer.cs` não possui nenhuma sobrecarga de `SendNetReusable` ou `SendNetReusableToPeer` recebendo `byte channelNumber`.
- **Risco:** Tentar aplicar apenas a alteração do roteamento por topologia (`isSinglePeerSend`) causará erro imediato de compilação (`CS0103: The name 'NetworkChannels' does not exist in the current context`).
- **Resolução obrigatória:** A implementação no V3 deve ser **atômica e consolidada**, criando a classe `NetworkChannels` em `NetworkUtils.cs` e os overloads de método com `channelNumber` em `FikaClient.cs` e `FikaServer.cs` antes de redirecionar as chamadas de `SendGenericPacket`.

---

### PA-02-02 · B — Edge Cases · 🟡 Importante

**Sobrecargas legadas de `SendNetReusable` devem garantir Canal 0 estrito**

- **Problema:** Diversos pontos do FIKA (ex.: replicação de portas, extrações, estados genéricos) invocam `SendNetReusable` sem passar canal explícito. Se a sobrecarga legada for removida ou se delegar para um canal arbitrário, tráfego geral será misturado no Canal 1 ou descartado.
- **Evidência no código:**
  - [`FikaClient.cs:400`](../../modded-V3-instavel/Fika-Plugin/Fika.Core/Networking/FikaClient.cs#L400): `public void SendNetReusable<T>(ref T packet, DeliveryMethod deliveryMethod, bool broadcast = false, NetPeer peerToIgnore = null) where T : INetReusable`
  - [`FikaServer.cs:637`](../../modded-V3-instavel/Fika-Plugin/Fika.Core/Networking/FikaServer.cs#L637): `public void SendNetReusable<T>(ref T packet, DeliveryMethod deliveryMethod, bool broadcast = false, NetPeer peerToIgnore = null) where T : INetReusable`
- **Resolução obrigatória:** Manter a assinatura legada sem parâmetro de canal como método inline que chama:
  ```csharp
  SendNetReusable(ref packet, deliveryMethod, NetworkChannels.ChannelGeneral, broadcast, peerToIgnore);
  ```
  Isso blinda 100% de qualquer outro tráfego do mod contra regressões de ordenação no Canal 0.

---

### PA-02-03 · C — Erros de Lógica · 🟡 Importante

**Validação de tipos de buffer (`NetDataWriter` vs `ReadOnlySpan<byte>`) nas APIs do LiteNetLib**

- **Problema:** O LiteNetLib em `references/fika-plugin/Fika.Core/Networking/LiteNetLib/NetManager.cs` possui:
  - `SendToAll(NetDataWriter writer, byte channelNumber, DeliveryMethod options)`
  - `SendToAll(NetDataWriter writer, byte channelNumber, DeliveryMethod options, LiteNetPeer excludePeer)`
  - E em `LiteNetLib/NetPeer.cs`:
  - `Send(NetDataWriter dataWriter, byte channelNumber, DeliveryMethod deliveryMethod)`
  Porém, as chamadas legadas em `FikaClient.cs:407` e `FikaServer.cs:618` passavam `_dataWriter.AsReadOnlySpan()`.
- **Risco:** Ao passar `_dataWriter` (instância de `NetDataWriter`) em vez de `_dataWriter.AsReadOnlySpan()`, deve-se garantir que o LiteNetLib não retenha o buffer interno após o envio, pois `_dataWriter.Reset()` é chamado em invocações subsequentes e `packet.Clear()` recicla o sub-pacote.
- **Evidência:** No código do LiteNetLib ([`NetManager.cs:255-275`](../../../../references/fika-plugin/Fika.Core/Networking/LiteNetLib/NetManager.cs#L255-L275)), `SendToAll(writer, ...)` copia imediatamente os bytes para as filas de pacote dos peers antes de retornar (`SendToAll(writer.Data, 0, writer.Length, ...)`). Portanto, o reuso de `_dataWriter` e a limpeza de `packet.Clear()` são seguros e não causam corrupção de payload.

---

### PA-02-04 · A — Gaps de Especificação · 🟢 Menor

**Sincronização estrita de SemVer (2.3.22) e isolamento de compilação sem leak para o jogo**

- **Problema:** O modded-V3-instavel atual está na versão `2.3.21`. Regra obrigatória do `GEMINI.md`:
  1. O SemVer deve ser incrementado (`2.3.21` → `2.3.22`) em sincronia em `FikaPlugin.cs` e `Fika.Core.csproj`.
  2. NUNCA copiar ou gerar binários na pasta `D:/SPT` ou do caminho de instalação do jogo. O build deve gerar `.dll` exclusivamente dentro de `mods/FIKA/modded-V3-instavel/Fika-Plugin/Fika.Core/bin/Release/`.
- **Resolução obrigatória:** Atualizar `FikaPlugin.FikaVersion = "2.3.22"` e `<Version>2.3.22</Version>` antes de compilar; e validar a ausência de scripts de pós-build que copiem arquivos para fora da pasta do mod.

---

## Conclusão da Review Técnica

- A consolidação dos itens 007 + 013 no fork limpo `modded-V3-instavel` é tecnicamente sólida e resolve a causa raiz de concorrência e Head-of-Line Blocking no inventário.
- Todos os 4 pontos (`PA-02-01` a `PA-02-04`) estão com resolução técnica mapeada e podem ser aplicados diretamente no Passo 6 (Implementação).
