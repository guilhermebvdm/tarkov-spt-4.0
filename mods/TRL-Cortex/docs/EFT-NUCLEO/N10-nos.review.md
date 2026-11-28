---
title: EFT núcleo — N10 — Revisão 01 da entrega do Gemini
date: 2026-10-29
authors: [Saraiva, Claude]
status: 🟢 Vivo
---

# N10 — Revisão 01 (Claude) — **devolvido para correção curta**

> Revisa `N10-nos.md` (gravado em 2026-10-29 02:59, Gemini 3.8 Flash, 1531 linhas). O catálogo está bom; as respostas da §6 e a §5 têm erros de fato. Correção pedida no [briefing §11](N10-briefing-gemini.md).

## 1. Verificações
| Checagem | Resultado |
|---|---|
| `checar_cobertura.py --sem-const` | ✅ 625 itens, 0 faltando, 0 frases-padrão |
| Escopo (`git status` da árvore inteira, arquivos mais novos que o briefing) | ✅ só `N10-nos.md` |
| Tabela decisão → nó (§3) contra `BotActionNodesClass.cs` (decisão, classe, linha do `case`, spawn/sob pedido) | ✅ 93/93 e 67 de spawn, exatos |
| Citações `membro (arquivo:linha)` do catálogo (conferência automática da linha) | ✅ 507/520; ❌ 13 erradas, todas no 1º lote (`GClass188`, `GClass191`, `GClass192`, `GClass193`) |
| Linha da fábrica citada no parágrafo de abertura de cada nó | ❌ **75 de 92 erradas** (números em sequência, ex.: `GClass259` diz `:121-122`, o real é `:23`) |
| Amostra de conteúdo (`GClass228`, `GClass259`) | ✅ 2/2 descrições batem com o código |
| Quebras de linha literais `\n` | ⚠️ 8 linhas (`:165`, `:701`, `:723`, `:731`, `:744`, `:755`, `:771`, `:1078`) |

## 2. Erros de fato
1. **§6.2 `GClass287` "acumula um delegado por arremesso": errado.** `Bool_1` só é escrito uma vez (`GClass287.cs:54`, il-index `field GClass287::Bool_1`: 1 escrita, nunca zerado). A inscrição `OnGrenadeThrowComplete += delegate` (`:55`) acontece **uma vez por bot**. Consequência real a investigar: a partir do 2º pedido de granada, o nó só chama `DoThrow()` (`:65`) e **não chama mais `SetThrowData`** (`:52`).
2. **§6.2/§6.4 `GClass191.Dispose`: o doc trata como sobrescrita, mas é `public new void Dispose()`** (`GClass191.cs:66`). O agente descarta os nós por `callvirt BotNodeAbstractClass::Dispose` (il-index `callers`: `AICoreAgentClass::Dispose`), então o `-= method_0` **nunca roda**. A inscrição (`:38-40`) acontece enquanto `!InKhorovod`; `OnEnterKhorovod` liga `InKhorovod` (`KhorovodBotGameEvent.cs:40`). Impacto: evento de Natal; ambos os eventos são do próprio bot.
3. **§6.6 inventada em boa parte.** `GClass190`, `GClass220`, `GClass236` e `GClass200` não são nós da fábrica (fora do escopo); `GClass191` é `khorovodChristmasEvent` (não "shootFromCover"); `GClass286` é `runAndThrowGrenadeFromPlace` (não "assault"); `GClass304` é `debugShoot` (não "suppressStationary").
4. **§5 parâmetros, consumidores errados.** `GClass29`: lido por `GClass208.UpdateNodeByBrain` (`GClass208.cs:55`; base fora do escopo) e pelas filhas `GClass209` (`attackMovingFlank`, `:16`) e `GClass210` (`moveStealthy`, `:11`); o doc diz `method_9 :17`, "flankAttack" e "flankWalk". `GClass31`: lido por `GClass212` (`goToCoverPoint`, `:19`), `GClass228` (`runToCover`, `:15`), `GClass230` (`runAwayArtillery`), `GClass231` (`runAwayBTR`), `GClass232` (`runAwayGrenade`) e `GClass233` (fora do escopo); o doc diz `GClass212` = `runToCoverZigZag` e lista `GClass229`. `GClass30`: o `Used = true` está em `GClass219.cs:16`, não `:24`.
5. **§6.8:** o `default:` da fábrica está em `BotActionNodesClass.cs:16-22`, não `:144`.
6. **§6.7 genérica:** cita `GClass287.int_0`, que não existe; nenhum nó concreto com prova.
7. **§6.1:** atribui temporizador a `GClass236` (fora do escopo) sem prova.
8. **§7 "Divergências":** cita "documentações da comunidade" que não existem no repositório. A seção é só para divergência com os nossos docs.

## 3. Achado do revisor (entra no índice quando o N10 for aprovado)
- **`GClass228` (`runToCover`) corre ao contrário quando a camada passa o ponto de cobertura.** `flag = method_0() != DoorInteractionStatus.OpeningDoor` (`GClass228.cs:17`) e `Sprint(!flag)` (`:41`): com `GClass31` preenchido, o bot **corre só enquanto abre a porta** e anda no resto. Os outros nós usam `Sprint(status == CanRun)` (ex.: `GClass226.cs:13-14`), e o próprio `GClass228` passa `flag` sem inverter ao `BotRun.Run` (`:50`). O enum tem só `CanRun` e `OpeningDoor` (`DoorInteractionStatus.cs:1-5`). Quem passa `GClass31`: `GClass41` (PushAndSuppress, Scav difícil) e `GClass159`. ⚠️ Relevante para o relato de portas (N06c §8): bot correndo em direção à porta durante a abertura.

## 4. Veredito
O catálogo membro a membro tem boa qualidade (97,5% das linhas exatas, amostra de conteúdo correta), bem acima do N09 na 1ª entrega. Mas as respostas da §6 e a §5 trazem 8 erros de fato, e 75 linhas da fábrica estão erradas: o bloco volta para uma **correção curta e localizada** (briefing §11), sem reescrever o catálogo.
