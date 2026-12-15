---
title: TRL-Handling — Anexo do 01, inventário completo do Manual Chambering do StancesAndMobility
date: 2026-12-14
status: 🟡 Em revisão
authors: [Guilherme, Claude]
---

# Anexo do 01 — Manual Chambering, inventário completo

> **Data:** 2026-12-14<br>
> **Status:** 🟡 Em revisão<br>
> **Responsáveis:** Guilherme, Claude<br>
> **Referências:** [01-reanalise-e-arquitetura.md](./01-reanalise-e-arquitetura.md)<br>

---

**Decisão do Guilherme (22:50 de 14/12/2026, por chamada de voz): bots nunca executam o Manual Chambering.** "O
manual chambering, o bot não pode executar, é só apenas jogadores." Vale para todos os itens H-012 a H-023:
- a mecânica age só no personagem do jogador humano local (cada jogador no próprio cliente); não existe chave do host
  ou do headless para ligar em bots (diferente do "Bots Too" do TRL-Mobility);
- nenhum patch do Manual Chambering muda a arma de um bot: nem câmara vazia, nem ciclo manual, nem as correções do
  jogo (MC-26, MC-27 e MC-29, que hoje agem sem filtro e mudam bots no host);
- critério de aceite obrigatório em toda spec desses itens: com o mod ligado no host e no headless, o bot dispara e
  recarrega igual ao jogo original.

Leitura feita por subagente em 14/12/2026 sobre `mods/TRL-StancesAndMobility/modded/` (v2.29.1); o Claude conferiu
por amostra 5 afirmações de alto impacto, todas corretas. `MCP` = `Patches/ManualChamberingPatches.cs`.

Apelidos dos alvos ofuscados (declarados em `MCP:16-31`): `GClass2055` = sacar ou equipar; `GClass2016` = recarga de
carregador destacável; `GClass2006` = cálculo da recarga; `GClass2037` = arma parada nas mãos; `GClass2005` e
`GClass2039` = encaixar carregador pelo inventário; `DefaultWeaponOperationClass` = tiro de arma de ferrolho
(escolhida quando `Weapon.BoltAction` é verdadeiro, `Player.cs:14907`).

**Termos:** **ciclo pendente** = ferrolho, bomba ou cão retido depois do tiro até Shift+T
(`ManualChamberingState.PendingCycle`, um registro por arma). **Truque do animador** = informar `AmmoInChamber=1` e
`BoltCatch=false` com a câmara vazia para o jogo escolher o clipe de recarga sem puxar o ferrolho. **Remendo de
destravamento** = patch que encerra à força uma operação do jogo para o inventário não travar. **Sem filtro de
jogador** = age em bots, peers, host e headless. **Fora do interruptor** = age com `Enable Manual Chambering` desligado.

| ID | O que faz | Onde | Alvo | Frequência e custo | FIKA | Veredito |
|---|---|---|---|---|---|---|
| MC-01 | Sacar ou equipar com câmara vazia não coloca bala; clipe sem puxar ferrolho; ferrolho aberto volta aberto | MCP:753-908 | prefix de `GClass2055.Start(Action)` que substitui o método inteiro | por saque, só local; reproduz o método, com `PopTo` (:894) | A auditoria AUD-01-01 culpou este patch por travamento de inventário; a Sessão 17 o desligou; hoje está ligado (`Plugin.cs:1634`), sem registro do porquê | Reescrever: só suprimir a bala e ajustar o animador |
| MC-02 | Desfaz o truque do animador se o saque é interrompido | MCP:914-933 | prefix de `GClass2055.Reset` | por evento | sem filtro de jogador | Manter com MC-01 |
| MC-03 | Recarga com R e câmara vazia troca o carregador sem bala | MCP:941-1081 | prefix de `GClass2006.Run` que substitui o método | por recarga | age em humanos remotos: no host vale a config do host (🔶 divergência) | Reescrever, só local |
| MC-04 | Truque do animador na recarga; liga o modo ferrolho aberto | MCP:1083-1167 | prefix e postfix de `GClass2016.Start` | por recarga | humanos | Reescrever |
| MC-05 | Volta `AmmoInChamber=0` no idle; força o fim da recarga gravando `bool_1` | MCP:1173-1266 | postfix de `GClass2037/GClass2016.OnIdleStartEvent` | evento repetido durante o idle, todos os jogadores | fora do interruptor | Manter a restauração; descartar o fim forçado |
| MC-06 | Limpa o animador se a recarga é interrompida | MCP:1272-1304 | prefix de `GClass2016.Reset` | por evento | fora do interruptor | Manter |
| MC-07 | Encaixar pelo inventário com câmara vazia não coloca bala | MCP:1313-1400 | prefix de `GClass2005.Run` que substitui o método | por evento; :1371-1382 não fazem nada | mesmo risco do MC-03 | Reescrever |
| MC-08 | Truque do animador ao encaixar pelo inventário | MCP:1407-1469 | `GClass2039.Start` | por evento | humanos | Manter com MC-04 |
| MC-09 | Remendo: chama `method_5` para encerrar a operação | MCP:1477-1512 | postfix de `GClass2039.OnMagInsertedToWeapon` | por evento | fora do interruptor | Descartar |
| MC-10 | Remendo: chama `Callback.Succeed` no Reset | MCP:1518-1556 | prefix de `GClass2039.Reset` | por evento | fora do interruptor | Descartar ou reavaliar |
| MC-11 | Ferrolho e bomba retidos depois do tiro; no ponto de espera do clipe a mão volta ao idle | MCP:1563-1598, 2591-2620, 1776-1909 | `DefaultWeaponOperationClass.SetTriggerPressed` (pula o original), `.Start`; postfix de `GenericFireOperationClass.Update` | Update: todo quadro de toda operação de tiro; `Traverse` antes de saber se é local (:1833) | 🔶 o FIKA envia o pacote de ciclar no `Start`/`SetTriggerPressed` (`FikaClientFirearmController.cs:635-646`): os outros podem ver o ferrolho ciclar sozinho | Manter (validado), reescrever |
| MC-12 | Deixa ciclar quando a arma é guardada logo depois do tiro | MCP:1916-1941 | `DefaultWeaponOperationClass.HideWeapon` | por evento; marca estática global | sem filtro | Manter |
| MC-13 | Bloqueia o pacote de rede do ciclo | MCP:2626-2656 | prefix de `ClientFirearmController.Class1268.method_14` | por evento | 🔶 o FIKA não usa essa classe | Descartar |
| MC-14 | Faz `Weapon.BoltAction` responder "sim" para escopetas de bomba | MCP:159-173, 2955-2977 | postfix do getter `Weapon.BoltAction` | getter muito chamado, todas as armas de todos | muda a operação de tiro de bots e observados pela config local | Descartar o patch; lista vira dado |
| MC-15 | Ponto de corte por escopeta + ajuste do F12 | MCP:241-255 | — | por tiro | — | Tabela de dados |
| MC-16 | Shift+T com ciclo pendente: toca RECHAMBER, solta o gatilho no animador, arma o cão em 0,42, desiste em 2,5 s, troca o modelo da bala | MCP:538-660, 2749-2765 | `ManualChamberingComponent.Update` | todo quadro enquanto ativo; strings por quadro (:508-531) | sem pacote (🔶 os outros não veem) | Reescrever sem alocação |
| MC-17 | Ejeta o estojo no ciclo pendente | MCP:2037-2052 | postfix de `GClass2013.OnShellEjectEvent` | por evento | — | Manter |
| MC-18 | Alimentação adiada: a bala sai do carregador só no ciclo | MCP:208-233, 2060-2178 | `GenericFireOperationClass.method_7/10/12`, prefix de `StackSlot.PopTo`, `GClass2013.OnAddAmmoInChamber` | `PopTo` roda em todo movimento de bala; `Traverse` por tiro | `PopTo` direto, fora da operação de rede (:221); 🔶 contagem diverge do host | Decisão D-10 |
| MC-19 | Pane adiada para o ciclo, com o aviso visual | MCP:717-745, 1950-2031 | prefix de `method_11`; `PlayerOwnerInventoryController.ExamineMalfunction` | por tiro e por pane | 🔶 observadores recebem a pane em outro momento | Manter, reescrever |
| MC-20 | Revólver em ação simples: cão baixo depois do tiro, Shift+T engatilha, tambor gira só no engatilhar | MCP:1601-1765, 666-711, 2503-2558, 3004-3013 | postfix de `GenericFireOperationClass.Update`; `RevolverFireOperationClass.PrepareShot/method_14` | todo quadro de toda operação de tiro; `GetMethod/Invoke` com cache | só local | Manter (validado), reescrever |
| MC-21 | Shift+T com câmara vazia e carregador com bala: coloca a bala, toca RECHAMBER, envia pacote | MCP:2665-2702, 361-487 | dentro do MC-34 | por tecla; `PopTo` direto (:2678) | pacote ao host | Reescrever a rede |
| MC-22 | Dry Rack: puxa o ferrolho no seco, arma o cão em 0,42, trava atrás com carregador vazio em 0,45 | MCP:424-448, 497-504, 2797-2812 | idem | por tecla | só local | Reescrever (contém o defeito do item 026) |
| MC-23 | Recarregar com ferrolho travado não o fecha; Shift+T faz o gesto de soltar a trava | MCP:2187-2465, 577-591, 2564-2586 | postfix de `OnMagInsertedToWeapon` + `Tick` no `Plugin.Update` | até 20 s por recarga; 6 a 9 strings por quadro | só local | Manter (validado), reescrever |
| MC-24 | Trava do ferrolho persiste ao tirar carregador, trocar de arma ou recarregar | MCP:2379-2409, 2472-2496, 779-787, 181-189 | prefix de `FirearmsAnimator.SetBoltCatch` (todos) + consulta a 4 Hz | também no esconderijo | só local | Manter; trocar a consulta por evento |
| MC-25 | Shift+T com câmara ocupada descarrega e chama a postura de ação | MCP:2814-2822 | — | por tecla | — | Manter |
| MC-26 | Limpa o modelo de bala na câmara vazia; um dos patches arma o cão de todos | MCP:122-153, 2835-2896 | `GClass2037.CheckChamber`; `RechamberOperationClass.SwitchToIdle` | por evento | sem filtro, fora do interruptor | Manter, só local |
| MC-27 | Corrige defeito do jogo: esvaziar a câmara com carregador vazio não tirava a bala | MCP:2904-2949 | prefix de `RechamberOperationClass.OnShellEjectEvent` | por evento | sem filtro, fora do interruptor (muda bots no host) | Manter depois de confirmar o defeito; só local |
| MC-28 | Gatilho com ciclo pendente só faz clique seco | MCP:2984-3048 | prefix de `GClass2037.SetTriggerPressed` | por gatilho | só local | Manter o ciclo pendente; o trecho de câmara vazia só grava log |
| MC-29 | Checar a câmara não rearma o cão desarmado | MCP:3055-3087 | prefix de `FirearmController.IEventsConsumerOnArm` | evento de animação | sem filtro, fora do interruptor | Manter, só local |
| MC-30 | Pacote do convidado pedindo bala na câmara ao host | `Networking/FikaSyncManager.cs:133-162`, `:276-327` | — | por Shift+T de convidado | envio a todos; achados CR-05-01/02/03/05 pendentes | Redesenhar |
| MC-31 | Separa humanos de bots; `IsFikaGuestClient` não é chamado | MCP:260-340 | — | por evento | 🔶 cache de reflexão pelo tipo do primeiro jogador remoto | Reescrever |
| MC-32 | Marcas globais herdadas do RealismMod + registros por arma, zerados por raid | MCP:33-113 | início e fim de raid | por raid | só local | Reescrever como estado por arma |
| MC-33 | Distingue spawn do início de raid de troca de arma no meio | MCP:41-42, 790-797 | idem | por raid | — | Manter (imprecisão F3 conhecida) |
| MC-34 | Recebe o Shift+T e escolhe o modo | MCP:2658-2829 | prefix de `GamePlayerOwner.TranslateCommand` | por comando | só local | Reescrever |
| MC-35 | Interruptor geral (padrão desligado) + 15 opções avançadas, 7 de calibragem | `Plugin.cs:245-267, 318-461` | — | — | config diferente entre peers muda o resultado | Um interruptor; menos calibragens |
| MC-36 | Ligação com a postura de ação; ignora pedidos de fim nos primeiros 0,3 s | `StanceManager.cs:355-397` | — | por ação | — | Depende do dono da postura (H-002) |
| DB-01 | Insert liga pane em todo tiro | `ForcedMalfunctionDebug.cs:16-58` | postfix de `FirearmController.GetMalfunctionState` | tecla lida no menu | só local | Só em build de desenvolvimento |

## O que foi difícil de estabilizar

- **Port do RealismMod:** `CanLoadChamber` com padrão `true` e `method_18` inexistente no 0.16 (`010-…-06-fix-01`, CR-01-04).
- **Animador que vazava:** o `AmmoInChamber=1` falso ficava ligado ao interromper (CR-02-02/03); clique rápido ciclava no `Start` (CR-02-01).
- **Mãos e inventário travados:** operação de tiro mantida viva prendia a mão (MCP:1767-1772); a supressão exigiu os remendos (CR-06-06); no FIKA, erro `GClass1561` depois de 40 min (AUD-01-01, `sessions.md:71-74`).
- **Tempo de animação:** pontos de corte por arma; nomes de estado diferentes (M1911, MCP:2191); na M9A3 o `MagIn` vem depois da saída (`sessions.md:1175`); no revólver o corte se perdia (`sessions.md:1177, 1183`).
- **"Ferrolho travado"** tem de ser o estado real do animador, não "carregador e câmara vazios" (`sessions.md:1176`).
- **Disciplina de evidência:** vários "defeitos que voltaram" eram DLL antiga instalada (`sessions.md:1182`).

## Histórico de Alterações

| Data | Autor | Alteração |
|---|---|---|
| 2026-12-14 | Claude | Criação a partir da leitura do subagente, conferida por amostra |
| 2026-12-14 | Claude | Decisão: bots nunca executam o Manual Chambering (Guilherme, 22:50); MC-26, 27 e 29 deixam de mudar bots no host |
