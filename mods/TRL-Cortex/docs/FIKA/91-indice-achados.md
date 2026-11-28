---
title: FIKA — Índice de achados
mod: Fika.Core 2.3.9 + Fika.Headless 1.4.15 (fork em uso: modded-V4 2.10.6)
date: 2026-11-18
authors: [Saraiva, Claude]
status: escrito pelo Claude (aguarda ok do usuário)
executor: Claude
---

# FIKA — Índice de achados

> Os achados de maior peso, com o ponto do código e o bloco. As 106 conclusões estão na [matriz de paridade](../matriz-de-paridade.md) (linhas "FIKA"). Os defeitos completos estão no item 034 do FIKA.

## Achados de maior peso

| # | Achado | Código | Bloco | Temas |
|---|---|---|---|---|
| A-01 | Só o bot do host se marca como IA; a cópia no convidado não. | `IsAI` (`FikaBot.cs:85`) | [F05a](F05a-personagem-observado.md) | rede, dano |
| A-02 | O FIKA não desliga bot por distância, e o convidado copia o ligado e desligado do host. | `OnBotStatePacketReceived` (`FikaClient.Callbacks.cs:357`) | [F03](F03-bots-host.md), [F09](F09-pacotes-mundo.md) | LOD |
| A-03 | Bala de bot em convidado é decidida no host, contra a cópia interpolada. | `ApplyShot` (`ObservedPlayer.cs:604`) | [F05a](F05a-personagem-observado.md) | dano |
| A-04 | Posição de bot: 40 bytes por envio, até 28 bots por pacote, um lote por frame no máximo. | `PacketSize` (`PlayerStateData.cs:44`); `_updatesPerTick` (`BotStateManager.cs:61`) | [F07](F07-rede.md) | rede, desempenho |
| A-05 | O convidado mostra tudo entre 50 e 250 ms atrás. | `_baseDelay` (`AdaptiveJitterBuffer.cs:16`); `_maxDelay` (`AdaptiveJitterBuffer.cs:19`) | [F07](F07-rede.md) | rede |
| A-06 | No original, erro num pacote perde todos os eventos de rede do frame. | `ProcessEvent` (`LiteNetManager.cs:1439`) | [F07](F07-rede.md) | defeito, rede |
| A-07 | Todo envio usa o canal 0; o host repassa tudo pelo canal 0. | `SendInternal` (`LiteNetPeer.cs:633`) | [F07](F07-rede.md) | rede |
| A-08 | Gesto pela mão não vai aos convidados; gesto pelo corpo vai. | `OnAnimatedInteraction` (`FikaPlayer.cs:1380`) | [F08](F08-pacotes-jogador-arma.md) | rede, comunicação |
| A-09 | Compactação de inteiro devolve um a menos. | `GetPackedInt` (`FikaSerializationExtensions.cs:1099`) | [F08](F08-pacotes-jogador-arma.md) | defeito |
| A-10 | Na morte, o convidado recebe o equipamento inteiro do host, cinto incluído. | `SerializeItem` (`FikaPlayer.cs:1511`); `ReplaceInventory` (`ObservedPlayer.cs:1385`) | [F09](F09-pacotes-mundo.md) | inventário |
| A-11 | Destrancar só na execução abre no convidado sem chave. | `Unlock` (`WorldInteractiveObject.cs:1230`) | [F09](F09-pacotes-mundo.md) | portas |
| A-12 | Queda do corpo não é sincronizada (código comentado). | `RagdollPackets` (`CorpsePositionSyncer.cs:52`) | [F09](F09-pacotes-mundo.md) | corpos |
| A-13 | Campo minado: erro de nulo no atordoamento de cópia e dano errado conforme quem pisa. | `DoContusion` (`Minefield.cs:128`); `SendNetReusable` (`Minefield_method_2_Patch.cs:88`) | [F10](F10-mundo.md) | defeito, minas |
| A-14 | Lightkeeper no FIKA: ferir Rogue na zona não marca agressor. | `MyPlayer` (`LighthouseTraderZone_Patches.cs:39`) | [F10](F10-mundo.md) | defeito, Lighthouse |
| A-15 | Perfil de bot comprimido a partir do buffer inteiro. | `CompressAndPutByteArray` (`FikaSerializationExtensions.cs:283`) | [F11](F11-serializacao-modelos.md) | defeito, desempenho |
| A-16 | No headless, a luz das lâmpadas não liga e os bots nunca dormem por padrão. | `Ret` (`LampController_TurnLights_Transpiler.cs:20`); `ShouldBotsSleep` (`FikaHeadlessPlugin.cs:116`) | [F13](F13-headless.md) | headless, luz |
| A-17 | O modo deus do FIKA é o fator de dano zero. | `SetDamageCoeff` (`FikaCommands.cs:200`) | [F12b](F12b-camera-voz-console.md) | imunidade |

## Onde está cada coisa

- **Regras do Cortex:** [90-conclusao](90-conclusao.md), seção "Regras do Cortex decorrentes".
- **Conclusões por bloco:** seção "Conclusões para o Cortex" de cada bloco, e linhas "FIKA" da matriz.
- **Defeitos para o fork:** item 034 do backlog do FIKA.
- **Ideias de design que surgiram na análise:** perguntas para depois, §20 a §28.
