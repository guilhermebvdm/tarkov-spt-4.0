# 013 — Roteamento de Canal QoS por Dono do Inventário · As-Built

**Mod:** FIKA  
**Target / Fork:** `mods/FIKA/modded-V3-instavel/`  
**Spec funcional:** [013-canal-qos-dono-inventario-01-spec.md](013-canal-qos-dono-inventario-01-spec.md)  
**Spec técnica:** [013-canal-qos-dono-inventario-02-spec-tech.md](013-canal-qos-dono-inventario-02-spec-tech.md)  
**Última review técnica:** [013-canal-qos-dono-inventario-03-spec-tech-review-02.md](013-canal-qos-dono-inventario-03-spec-tech-review-02.md)  
**Data da entrega V3:** 2026-09-27  

> Documentação **pós-implementação**. Reflete o estado real do código entregue pelo `/code-mod` e atualizado por `/apply-code-review`. Quando o conteúdo aqui diverge da spec técnica, este documento ganha — a spec é planejamento, o asbuild é o que foi feito.

## Arquivos alterados (Fork `modded-V3-instavel`)

| Ação | Path | Resumo |
| --- | --- | --- |
| MODIFICADO | [NetworkUtils.cs](file:///d:/Projetos/GITHUB/TARKOV/tarkov-spt-4.0/mods/FIKA/modded-V3-instavel/Fika-Plugin/Fika.Core/Networking/NetworkUtils.cs#L184) | Adicionada a classe estática `NetworkChannels` com constantes `ChannelGeneral = 0` e `ChannelInventory = 1`, e método inline `GetChannelForSubPacket(type, isSinglePeerSend)`. |
| MODIFICADO | [FikaClient.cs](file:///d:/Projetos/GITHUB/TARKOV/tarkov-spt-4.0/mods/FIKA/modded-V3-instavel/Fika-Plugin/Fika.Core/Networking/FikaClient.cs#L392) | `SendGenericPacket` configurado com `isSinglePeerSend: true` (Canal 1 para inventário); adicionada sobrecarga `SendNetReusable` com `byte channelNumber`; mantida sobrecarga padrão delegando para `ChannelGeneral = 0`. |
| MODIFICADO | [FikaServer.cs](file:///d:/Projetos/GITHUB/TARKOV/tarkov-spt-4.0/mods/FIKA/modded-V3-instavel/Fika-Plugin/Fika.Core/Networking/FikaServer.cs#L621) | `SendGenericPacket` configurado com `isSinglePeerSend: false` (Canal 0 em broadcast); `SendGenericPacketToPeer` configurado com `isSinglePeerSend: true` (Canal 1 em ACK 1:1); adicionadas sobrecargas de `SendNetReusable` e `SendNetReusableToPeer` com `byte channelNumber`; mantidas sobrecargas padrão para Canal 0. |
| MODIFICADO | [FikaPlugin.cs](file:///d:/Projetos/GITHUB/TARKOV/tarkov-spt-4.0/mods/FIKA/modded-V3-instavel/Fika-Plugin/Fika.Core/FikaPlugin.cs#L49) | Bump de versão SemVer patch `FikaVersion` de `2.3.21` → `2.3.22`. |
| MODIFICADO | [Fika.Core.csproj](file:///d:/Projetos/GITHUB/TARKOV/tarkov-spt-4.0/mods/FIKA/modded-V3-instavel/Fika-Plugin/Fika.Core/Fika.Core.csproj#L6) | `<Version>` acompanha o bump acima (`2.3.22`). |

`HostInventoryController.cs`, `ClientInventoryController.cs` e `BotInventoryController.cs` foram auditados e **não precisaram de alteração** — o roteamento de canal emerge transparentemente de qual método de rede (`FikaClient` vs `FikaServer`) é invocado.

## PA-NN-MM resolvidos durante o build (Review 02)

| ID | Categoria · Impacto | Resumo da resolução |
| --- | --- | --- |
| PA-02-01 | C — Erro de Compatibilidade · 🔴 | Implementação atômica consolidando a infraestrutura do 007 com o roteamento do 013: criação de `NetworkChannels` e dos overloads com `channelNumber` diretamente no fork limpo `modded-V3-instavel`. |
| PA-02-02 | B — Edge Cases · 🟡 | Sobrecargas legadas de `SendNetReusable` sem parâmetro de canal redirecionam explicitamente para `NetworkChannels.ChannelGeneral` (Canal 0), blindando o tráfego de animações de armas, granadas, meds e portas. |
| PA-02-03 | C — Erro de Lógica · 🟡 | Validação de buffers: o LiteNetLib copia o payload do `_dataWriter` para a fila interna antes de retornar, permitindo o reuso seguro com `packet.Clear()` e `_dataWriter.Reset()` sem risco de corrupção. |
| PA-02-04 | A — Gap de Especificação · 🟢 | Versionamento SemVer patch incrementado para `2.3.22` em `FikaPlugin.cs` e `.csproj`; isolamento de build garantido exclusivamente dentro da pasta do mod. |

## Binários Produzidos (Release)

- **Binário:** `Fika.Core.dll` (v2.3.22)
- **Path:** `mods/FIKA/modded-V3-instavel/Fika-Plugin/Fika.Core/bin/Release/netstandard2.1/Fika.Core.dll`
- **Deploy local:** `mods/FIKA/modded-V3-instavel/Fika-Plugin/Build/BepInEx/plugins/Fika.Core.dll`
- **Compilação:** `dotnet build -c Release` (0 erros).
- **Isolamento:** Nenhuma DLL foi copiada para a pasta do jogo (`D:/SPT`), cumprindo as regras de build.

## Mudanças posteriores

- **2026-09-28 (Revogação no fork `modded-V3-instavel` / Unificação no Canal 0):**  
  A segregação de canais foi revogada no fork `modded-V3-instavel` após testes práticos em raid multiplayer demonstrarem que dividir o inventário (Canal 1) e as animações de armas/mãos (Canal 0) causava corrida entre `Swap` e `ReloadMagPacket`, quebrando a recarga de carregadores volumosos (ex.: tambor 2x2). Com a introdução do Watchdog Passivo no Item 022 (que eliminou os timeouts arbitrários de 5s sob spawns de IA), a separação de canais tornou-se obsoleta. Os 3 arquivos de rede (`NetworkUtils.cs`, `FikaClient.cs`, `FikaServer.cs`) foram restaurados para o Canal 0 unificado nativo do FIKA.

## Histórico

| Data | Evento |
| --- | --- |
| 2026-09-23 | Build concluído via `/code-mod` — `Fika.Core` v2.4.5 (fork `modded-V2-instavel`) |
| 2026-09-27 | Build concluído via `/code-mod` — `Fika.Core` v2.3.22 (fork limpo `modded-V3-instavel`, consolidação atômica de 007 + 013) |
| 2026-09-28 | Revogado no fork `modded-V3-instavel` — código de canais desfeito em favor do Canal 0 unificado (v2.3.25) |
