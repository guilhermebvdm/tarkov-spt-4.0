# 010 — Tiro em cenário inicia a sondagem de corpo e produz frames lentos a cada 0,2 s

> **Data:** 2026-10-03
> **Tipo:** evidência + correção proposta (não aplicada). O VisceralCombat está em revisão por outra pessoa; este documento é a entrega para o autor.
> **Relatório completo:** [docs/performance/relatorio-quedas-fps-perto-de-ai-2026-10-03.md](../../../../docs/performance/relatorio-quedas-fps-perto-de-ai-2026-10-03.md)
> **Diagrama:** seção 3.2 do relatório completo ("Diagrama de sequência — tiro em cenário inicia a sondagem")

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
| 1 | `RagdollHelperClass.WakeCorpse` | Retornar `null` quando o colisor não pertence a um corpo: nem `Player` morto acima dele, nem `Corpse` (corpos colocados no mapa são criados sem `Player`), **nem ragdoll ativo de um corpo**. Atenção: `PuppetMaster.SetUpTo` cria um objeto "`<nome> Root`" e coloca o `Player` e o ragdoll do PuppetMaster como irmãos (`PuppetMaster.cs:3125`, `:3142`, `:3147`); os colisores do PuppetMaster não têm `Player` nem `Corpse` acima. Uma guarda que só olha para cima faria o corpo em ragdoll ativo deixar de reagir a tiro. Pelo mesmo motivo, trocar `transform.root` pelo transform do corpo tira os `Rigidbody` do PuppetMaster do conjunto acordado. | Tiro em cenário deixa de iniciar a corrotina e de ligar a física de objetos de cenário. |
| 2 | `BodiesImpulsePatch.ProcessImpulse` | Retornar cedo quando a camada do colisor não é de corpo. | Evita até a chamada a `WakeCorpse`. |
| 3 | `SleepCorpseWhenAtRest` e `IsPelvisCloseToGround` | Resolver a pélvis uma vez, antes do laço, e passar o `Transform`, conferindo a cada uso se o objeto foi destruído. Sem pélvis, retornar verdadeiro sem percorrer a hierarquia. **Só depois da correção 1**: sem ela, "sem pélvis = perto do chão" faria o código gravar `isKinematic = true` nos `Rigidbody` do cenário atingido. | Tira a busca da pélvis de cada conferência. Parte do custo pode estar em `IsCorpseAtRest`, que lê cada `Rigidbody` da raiz (o último frame mede 1,65 vez, não as 2,0 que duas buscas dariam). |
| 4 | Fim de `SleepCorpseWhenAtRest` | Reaproveitar o resultado da última conferência; não gravar `isKinematic = false` em raiz que não é corpo; no ramo "longe do chão", limitar o prazo, chamar `UnsupportRigidbody` e gravar `isKinematic = true` junto (sem isso o corpo volta a se mover quando outro corpo ligar a simulação, que é global). | Não deixa a simulação de física do jogo ligada sem prazo. Efeito não observado nas capturas de 2026-10-03: o passo de física ficou desligado depois do fim das cadeias. |

## O que muda no jogo

- Corpo continua acordando com tiro e com granada.
- Tiro e granada em cenário deixam de alterar `Rigidbody` de cenário.
- Coop: o cliente Fika e o headless executam o mesmo caminho para balas de bots e de outros jogadores (lido: `ObservedFirearmController.cs:551` e `:611` chamam `InitiateShot`, que chama `BallisticsCalculator.Shoot`, alvo do patch; nenhum ponto confere host, cliente ou headless). A correção só vale no processo que recebe a DLL nova: todos os jogadores e o headless.
- Outro efeito lido em `WakeCorpse`: todo `Rigidbody` com um objeto de escala (0,1; 0,1; 0,1) acima dele é tratado como parte desmembrada e recebe `isKinematic = true` e `detectCollisions = false` (`RagdollHelperClass.cs:498-516`, `:867-872`). Com a correção 1, isso deixa de alcançar objetos de cenário.

## Mitigação enquanto a correção não sai

`Visceral Combat Enabled = false` no F12 de cada jogador e no arquivo de configuração do headless. `ProcessImpulse` (`:67`) e `GrenadeDeadBodiesPatch.Postfix` (`:23`) leem o valor a cada bala e a cada explosão e retornam antes de `WakeCorpse`. Uma corrotina já iniciada segue até o fim (até 10 s). Desliga também o desmembramento, o sangue e o ragdoll do mod; a queda de arma e de capacete continua.

## Critério de aceite

1. Um tiro numa parede, parado, com captura de 30 s do profiler: nenhuma cadeia de frames lentos.
2. Um tiro num corpo deitado e um tiro num corpo em ragdoll ativo (logo depois da morte): os dois reagem e voltam a dormir como hoje.
3. Uma granada perto de cenário, longe de corpos: nenhuma cadeia.
