# 010 — Tiro em cenário inicia a sondagem de corpo e produz frames lentos a cada 0,2 s

> **Data:** 2026-10-03
> **Tipo:** evidência + correção proposta (não aplicada). O VisceralCombat está em revisão por outra pessoa; este documento é a entrega para o autor.
> **Relatório completo:** [docs/performance/relatorio-quedas-fps-perto-de-ai-2026-10-03.md](../../../../docs/performance/relatorio-quedas-fps-perto-de-ai-2026-10-03.md)
> **Diagrama:** [.diagramas.md](../../../../.diagramas.md), seção "Tiro em cenário inicia sondagem de 0,2 s"

## Pré-condição

A DLL instalada em `D:\SPT\BepInEx\plugins\VisceralCombat\VisceralCombat.dll` é a versão **3.13.1** (2026-09-28). O fonte em `modded/` é **3.12.9** e não contém `IsPelvisCloseToGround` (`git log --all -S"IsPelvisCloseToGround"` retorna vazio). **O fonte da 3.13.1 precisa entrar no repositório antes de qualquer correção.** As linhas abaixo são da DLL instalada decompilada com `ilspycmd`.

## Sintoma (medido em 2026-10-03, capturas do SPT Runtime Profiler)

- Depois de um impacto de bala em cenário, 2,7 s sem nada e então 38 frames lentos (35 a 85 ms) a cada ~0,2 s, por ~7,6 s. O último é ~1,65 vez maior.
- As cadeias ocupam 23,2% do tempo de uma captura de 30 s em combate e 12,5% da outra.
- Sem as cadeias, o pior 1% dos frames iria de 77,8 ms para 29,4 ms e de 55,1 ms para 20,8 ms.

## Mecanismo (lido no código)

| # | O que o código faz | Onde (DLL 3.13.1) |
|---|---|---|
| 1 | `BodiesImpulsePatch.ProcessImpulse` chama `RagdollHelperClass.WakeCorpse(hitCollider, 2.5f)` para toda bala que termina num colisor que não é de item largado nem de jogador vivo. Parede, chão e objeto passam. | `BodiesImpulsePatch.cs:55`, `:67`, `:71` |
| 2 | `GrenadeDeadBodiesPatch.Postfix` chama `WakeCorpse(col, 3f)` para cada raiz no raio da granada, com máscara que inclui camadas de cenário. | `GrenadeDeadBodiesPatch.cs:28`, `:43` |
| 3 | `WakeCorpse` não confere se o colisor é de um corpo. Usa `hitCollider.transform.root`, lê todos os `Rigidbody` abaixo, grava `isKinematic = false` nos cinemáticos, chama `SupportRigidbody` e inicia `SleepCorpseWhenAtRest(root, rbs, null, duration, 10f)`. | `RagdollHelperClass.cs:835-886` |
| 4 | `SleepCorpseWhenAtRest` chama `IsPelvisCloseToGround(root, player)` a cada 0,2 s, de 2,5 s a 10 s (38 vezes em precisão simples), e mais uma vez depois do laço. | `RagdollHelperClass.cs:759-833` |
| 5 | `IsPelvisCloseToGround`, com `player == null`, percorre `Utils.EnumerateHierarchyCore(root)` lendo `item.name` de cada `Transform` à procura de "pelvis". Em raiz de cenário não há pélvis: percorre tudo, toda vez. | `RagdollHelperClass.cs:734-744`, `Utils.cs:13-33` |
| 6 | Sem pélvis, o raio parte de `root.position + 0,5 m`; se o chão está a mais de 0,55 m o resultado é falso, `stillChecks` volta a zero e o laço vai até os 10 s. | `RagdollHelperClass.cs:745-756`, `:790-803` |
| 7 | No fim, com resultado falso, grava `isKinematic = false` em todos os `Rigidbody` da raiz e não chama `UnsupportRigidbody`. | `RagdollHelperClass.cs:816-831` |

**O que é inferência:** que cada chamada do passo 5 custa 22 a 61 ms. O profiler em `UpdateOnly` não instrumenta a função. O roteiro de teste da seção 9 do relatório mede isso (`Mode = Focused`, `AssemblyContains = VisceralCombat`).

## Correção proposta

| # | Onde | Mudança | Efeito |
|---|---|---|---|
| 1 | `RagdollHelperClass.WakeCorpse` | Retornar `null` quando o colisor não pertence a um corpo: nem `Player` morto acima dele, nem `Corpse` (para corpos colocados no mapa, que podem não ter `Player`; caso não verificado). Usar o transform do corpo como raiz, não `transform.root`. | Tiro em cenário deixa de iniciar a corrotina e de ligar a física de objetos de cenário. |
| 2 | `BodiesImpulsePatch.ProcessImpulse` | Retornar cedo quando a camada do colisor não é de corpo. | Evita até a chamada a `WakeCorpse`. |
| 3 | `SleepCorpseWhenAtRest` e `IsPelvisCloseToGround` | Resolver a pélvis uma vez, antes do laço, e passar o `Transform`. Sem pélvis, retornar verdadeiro sem percorrer a hierarquia. | Cada conferência passa a custar um raio. |
| 4 | Fim de `SleepCorpseWhenAtRest` | Reaproveitar o resultado da última conferência; não gravar `isKinematic = false` em raiz que não é corpo; no ramo "longe do chão", limitar o prazo e chamar `UnsupportRigidbody`. | Não deixa a simulação de física do jogo ligada sem prazo. |

## O que muda no jogo

- Corpo continua acordando com tiro e com granada.
- Tiro e granada em cenário deixam de alterar `Rigidbody` de cenário.
- Coop: as mudanças ficam na DLL do cliente. Todos os jogadores precisam receber a mesma DLL. Não foi verificado se o cliente Fika executa esse caminho para balas de outros jogadores e de bots.

## Mitigação enquanto a correção não sai

`Visceral Combat Enabled = false` no F12. `ProcessImpulse` (`:67`) e `GrenadeDeadBodiesPatch.Postfix` (`:23`) retornam antes de `WakeCorpse`. Desliga também o desmembramento e os demais efeitos do mod.

## Critério de aceite

1. Um tiro numa parede, parado, com captura de 30 s do profiler: nenhuma cadeia de frames lentos.
2. Um tiro num corpo: o corpo acorda e volta a dormir como hoje.
3. Uma granada perto de cenário, longe de corpos: nenhuma cadeia.
