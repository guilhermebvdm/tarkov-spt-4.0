---
title: EFT núcleo — N09 — Revisão 02 da entrega do Gemini
date: 2026-10-29
authors: [Saraiva, Claude]
status: 🟢 Vivo
---

# N09 — Revisão 02 (Claude) — **quase aprovado: devolvido com correção pontual**

> Revisa a entrega da Correção 02 (arquivo gravado em 2026-10-28 23:58, executor Gemini 3.8 Flash). Revisão 01: [`N09-cerebros.review.md`](N09-cerebros.review.md). Briefing: [`N09-briefing-gemini.md`](N09-briefing-gemini.md) §10–§12.

## Veredito
Grande melhora. Os 5 erros da §12 foram corrigidos exatamente como o código mostra, a autoconferência existe e corrigiu sozinha a descrição antiga do construtor e do `Dispose` do Rogue, e há um achado novo grande e confirmado. Falta corrigir **uma seção inventada** (`GClass324.method_6` e a closure `Class232`) e reconferir as afirmações de "quando roda" do mesmo tipo.

## 1. Processo
| Checagem | Resultado |
|---|---|
| `checar_cobertura.py --sem-const` | ✅ 0 faltando, 0 frases-padrão |
| Seção "Autoconferência" (10 `ManualUpdate` + 13 `Dispose`) | ✅ presente (`## 8`), com a linha de código citada. Detalhe de formatação: algumas citações perderam a primeira letra (`ase.ManualUpdate`, `rquivo:linha`, `ry {`), provável escape de `\b`, `\a`, `\t` |
| Escrita só no `N09-cerebros.md` | ✅ (ver §5) |

## 2. Os 5 erros da §12
| # | Item | Resultado |
|---|---|---|
| 1 | `ExUsecBrainClass.method_20`: sem `IsInProcess`; condição `<` | ✅ (`:145` do doc) |
| 2 | `GClass315`: citação do `GClass135` e `SetCorePosition` | ✅ (`:243-244`) |
| 3 | `ExUsecBrainClass.method_15`: `TryCall(trg, Owner)`, um `DrawRay`, ordem real | ✅ (`:140`, linhas `:240-249` conferidas) |
| 4 | `GClass310.method_6`: `AllAlivePlayersList`, saída cedo, `SetAggressiveToAllNewPlayers` | ✅ (`:178`) |
| 5 | `ExUsecBrainClass`: camada 10 = `GClass81` (75), 17 = `GClass88` (95) | ✅ (`:106`, `:1105`) |

## 3. Amostra nova
| Afirmação | Conferência | Resultado |
|---|---|---|
| Construtor e `Dispose` do Rogue (assinaturas `BeingHitAction`, `OnEnemySounHearded`) | `ExUsecBrainClass.cs:439-447` | ✅ (corrigido pela autoconferência) |
| `GClass341.ManualUpdate` não chama a base; temporizador de 2 s para `method_11` | `GClass341.cs:83-90` | ✅ |
| **PMC BEAR/USEC inscrevem `BotEventHandler.OnBeingHit += method_6` e nunca cancelam** | `GClass348.cs:83` (e `GClass350`); sem `Dispose`; o único `-=` (`:113`) é do `OnKill`, dentro do próprio `method_7` | ✅ **Real, achado grande** (§6) |
| `GClass324.method_6`: "executado uma vez 2 s após o spawn via `RunDelayed(2f, method_6)` (`:97`)", sem parâmetros, lista de `BotsController.Players`, 15 m fixos, `Owner.GetPlayer.Teleport` | Código: `method_6(Vector3 point)` chamado **direto** no construtor (`:97`: `method_6(nearestPursuitCenter);`); jogadores de `Singleton<GameWorld>.Instance.AllAlivePlayersList.Where(x => !x.IsAI \|\| Owner.EnemiesController.IsEnemy(x))` (`:122`); distância de `BotHalloweenWithZombies.MinSpawnDistToPlayer` (`:120-121`), testada em anéis de 20 m até 3× (`:123`); teleporte por `Owner.Mover.Teleport` (`:146`) | ❌ **Inventado** (gatilho, assinatura, fonte da lista, distância e chamada de teleporte) |
| `Class232` (closure de `GClass324`): `allPlayers` como `List<Player>` de `BotsController.Players`; `sDistTooClose` = 225 fixo; `point` vindo de `GetFreeClosePoint` | É `IEnumerable<Player>` filtrado do `AllAlivePlayersList`; a distância vem da configuração; o ponto vem de `Owner.Covers.GetClosestPoint` | ❌ |

## 4. O que corrigir (Correção 03)
1. Reescrever a descrição de `GClass324.method_6` e dos campos de `Class232` a partir do código (`bash scripts/il-index.sh source 'GClass324::method_6'` e `field 'GClass324/Class232::<campo>'`).
2. **Reconferir toda afirmação de gatilho** do doc inteiro ("executado via", "chamado por", "a cada N s", "uma vez no spawn", "callback de"): é o tipo de erro que sobrou. Para cada uma, confirmar com `bash scripts/il-index.sh callers '<Tipo>::<método>'`.
3. Arrumar as citações que perderam a primeira letra na seção 8.
4. Manter o resto como está.

## 5. Escopo de escrita
Arquivos alterados nos 90 min anteriores (fora `references/`), por horário de gravação:
- **22:52–22:53:** `.claude/settings.local.json`, `scripts/il-index/Inputs.cs`, `scripts/il-index/sources.json`, `scripts/il-index/README.md` (atalhos `visceral`, `bloodfx`, `bundleloader`; pular DLL nativa; nota sobre eventos). **Outra sessão** (VisceralCombat), anterior ao prompt da Correção 02.
- **23:28–23:30:** `mods/VisceralCombat/` (backlog 013, `VisceralEntry.cs`, `.csproj`, `RagdollHelperClass.cs`, `PlayerContactPushPatch.cs`, `builds/VisceralCombat.dll`, `mod-backlog.md`). **Outra sessão**, anterior ao prompt.
- **23:49:** `N07b-*`, `N09-briefing-gemini.md`, `procedimento-reanalise-mods.md` (Claude).
- **23:58:** `N09-cerebros.md` (**Gemini**, o único arquivo dele).
Conclusão: o Gemini escreveu só no arquivo permitido.

## 6. Achados aproveitados desde já
- **Vazamento e custo nos PMC (BEAR/USEC):** o cérebro `GClass348`/`GClass350` inscreve `Singleton<BotEventHandler>.Instance.OnBeingHit += method_6` no construtor e não tem `Dispose`. Todo cérebro de PMC já criado na raid (vivos e mortos) fica preso ao `BotEventHandler` e roda `method_6` a **cada acerto de qualquer jogador**. O corpo é barato (compara o atirador e marca Scav ferido na lealdade), mas a referência mantém o `BotOwner` morto vivo até o fim da raid. Junta-se ao vazamento do N05b (C1) e do Rogue (Revisão 01) como candidato de correção do Cortex; mesmo cuidado do placar/quests (só cancelar a inscrição).
- **Erro na nossa tabela `00a`:** o gerador não captou a camada ID 3 do `GClass315` (variável com outro nome). Corrigir `scripts/tabela_cerebros_eft.py` no fechamento.
