# 002 — Mão visível para outros jogadores no FIKA · Review Técnica 01

**Mod:** Scope-Handjob
**Spec técnica revisada:** [002-sync-mao-fika-02-spec-tech.md](002-sync-mao-fika-02-spec-tech.md)
**Data:** 2026-12-06

> Análise crítica da spec técnica. Cada ponto recebe um ID `PA-01-MM` (review 01, ponto MM). Resolver até zerar bloqueadores antes de `/code-mod`.

**Contexto consultado:** memória do mod (snapshot 2026-12-06, Sessão 1; nenhuma pendência afeta o item); `spt-antipatterns.md` e `fika-packet-desync-prevention-plan.md`. Conferi no dump todas as linhas da §2 da spec técnica: batem (`Player.cs:27020`, `:27024`, `:27039-27042`, `:28518`; `ObservedPlayer.cs:278`, `:1944`, `:1948-1950`, `:1973`, `:1978-1982`; `EFTHardSettings.cs:197`; `ProceduralWeaponAnimation.cs:1751`, `:1796`; `NetPacketProcessor.cs:86-88`; `FikaServer.cs:931-936`). O servidor do grafo não conectou nesta sessão; os overrides de `method_20` não se aplicam, porque o método não é virtual.

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 8 · Total: 8

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| PA-01-01 | C — Erro de lógica | 🔴 | A lista `mods.required` do FIKA passa a barrar todo mod que não estiver listado | ✅ Resolvido |
| PA-01-02 | B — Edge case | 🟡 | Números da mão em `Sequenced` podem perder o último valor enquanto a mão está parada | ✅ Resolvido |
| PA-01-03 | C — Erro de lógica | 🟡 | `RemoteHands.Tick` só guarda o `GameWorld` com o dicionário cheio e apaga a primeira mão da raid seguinte | ✅ Resolvido |
| PA-01-04 | C — Erro de lógica | 🟡 | `PlanForRemote` monta a pose de alavanca diferente do `Begin` | ✅ Resolvido |
| PA-01-05 | A — Gap | 🟢 | Indicador "anel ou modo" do pacote de início ainda vem do tipo da peça no stub | ✅ Resolvido |
| PA-01-06 | A — Gap | 🟢 | Tempo máximo de espera em B usa `HoldSeconds`, mas o tempo real de soltar o anel é `LetGoAfter()` | ✅ Resolvido |
| PA-01-07 | B — Edge case | 🟢 | Um início novo com a mão remota ainda na mira faz a mão pular para a empunhadura por um frame | ✅ Resolvido |
| PA-01-08 | A — Gap | 🟢 | Falta a tabela de como calcular `Turn` para cada tipo de peça | ✅ Resolvido |

## Categorias

- **A — Gaps de Especificação:** informações ausentes que ambiguam a implementação
- **B — Edge Cases:** cenários válidos não cobertos
- **C — Erros de Lógica:** pressupostos errados, contradições, código incompatível com SPT 4.0+

## Impacto

- 🔴 **Bloqueador** — impede implementar ou causa bug/crash garantido
- 🟡 **Importante** — pode causar comportamento errado em cenário relevante
- 🟢 **Menor** — qualidade/clareza, não bloqueia

---

## Pontos

### PA-01-01 · C — Erro de lógica · 🔴 Bloqueador — ✅ Resolvido em 2026-12-06

**A lista `mods.required` do FIKA passa a barrar todo mod que não estiver listado**

**Problema:** a spec técnica (§7, PT-01, caminho a) e a spec funcional dizem que basta pôr `scopehandjob.spt416` na lista `mods.required` do servidor FIKA. O servidor do FIKA faz mais do que isso:
- Com qualquer item em `required` ou `optional`, a checagem de mods do cliente fica ligada (`ClientService.cs:26-29`).
- A partir daí, todo mod do cliente que não está em `required` nem em `optional` vai para a lista de proibidos (`ClientService.cs:104-110`). A lista de permitidos só contém os mods listados, mais o ConfigurationManager e o `com.fika.headless` (`ClientService.cs:16`, `:31-37`).
- Cada mod listado também passa a ter o arquivo conferido: o primeiro cliente que entra grava a assinatura de cada DLL, e quem entrar com uma DLL diferente é barrado (`ClientService.cs:113-122`).

**Por que importa:** pondo só o Scope Handjob na lista, todo jogador do grupo é barrado na entrada, porque todos têm outros mods de cliente (TRL-StancesAndMobility, ICM, SAIN...) que não estão listados.

**Sugestão:** escolher um dos dois caminhos e reescrever o PT-01 da spec técnica e o critério Fika da spec funcional com ele.
- **(a1) Recomendado: regra do grupo, sem configurar o servidor.** O README e o `PROPRIEDADES.md` dizem que o mod tem que estar em todos os PCs da raid, inclusive no headless, e na mesma versão. O critério da spec funcional passa a ser "todos os PCs da raid têm a mesma versão do mod; isso é regra do grupo, o servidor não confere". Custo: se alguém entrar sem o mod, os outros perdem pacotes daquele frame toda vez que A mexe na mira, e o efeito aparece como jogador patinando.
- **(a2) Lista completa no servidor.** Ligar `logClientModsInConsole` na configuração do servidor FIKA, entrar uma vez com cada PC do grupo, copiar do console a lista de mods de cliente e pôr todos em `required` ou `optional`. O servidor passa a barrar quem não tem o mod e também quem tem uma DLL diferente de qualquer mod listado. Custo: a lista precisa ser refeita a cada mod novo, e a conferência do arquivo trava a entrada sempre que um mod é atualizado num PC e não nos outros.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão (a1) — usuário, 2026-12-06
- `[ ]` Caminho alternativo: _________________

### PA-01-02 · B — Edge case · 🟡 Importante — ✅ Resolvido em 2026-12-06

**Números da mão em `Sequenced` podem perder o último valor enquanto a mão está parada**

**Problema:** a spec técnica envia os números da mão com `DeliveryMethod.Sequenced` (stub de `FikaHands.Pose`), que não reenvia pacote perdido. A só envia quando os números mudam. Se o último pacote antes de a mão parar se perder (chegou ao anel, terminou o giro), B fica com um valor intermediário até o próximo movimento ou até o fim, que pode demorar até "Let Go After No Zoom" (máximo 10 s, `Settings.cs:186`).

**Por que importa:** B vê a mão de A parada no meio do caminho ou com o punho girado pela metade durante segundos.

**Sugestão:** trocar para `DeliveryMethod.ReliableSequenced`, que o LiteNetLib do FIKA tem (`LiteNetPeer.cs:412`): só o mais novo vale e o mais novo é reenviado se se perder. O pacote tem 17 bytes de corpo, bem abaixo do limite desse modo (`LiteNetPeer.cs:673`). Atualizar o stub e a §6 da spec técnica.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão — usuário, 2026-12-06
- `[ ]` Caminho alternativo: _________________

### PA-01-03 · C — Erro de lógica · 🟡 Importante — ✅ Resolvido em 2026-12-06

**`RemoteHands.Tick` só guarda o `GameWorld` com o dicionário cheio e apaga a primeira mão da raid seguinte**

**Problema:** no stub, `Tick` sai na primeira linha quando `Hands.Count == 0`, antes de atualizar `world`. Sequência: na raid 1, a última mão é solta e o dicionário esvazia; `world` continua apontando para a raid 1. Na raid 2, chega o primeiro início e entra uma mão. No `Tick` seguinte, `now != world` e o `Clear()` apaga essa mão.

**Por que importa:** na raid 2, o primeiro gesto de cada jogador não aparece para os outros. É o critério "estado entre raids" da spec funcional. O check 1 da §9 da spec técnica afirma que a troca de raid está coberta, e com esse defeito não está.

**Sugestão:** em `RemoteHands.Start`, gravar `world = Singleton<GameWorld>.Instance` antes de inserir a mão. No `Tick`, manter a comparação. Assim, quem entra sempre pertence ao `world` guardado.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão — usuário, 2026-12-06
- `[ ]` Caminho alternativo: _________________

### PA-01-04 · C — Erro de lógica · 🟡 Importante — ✅ Resolvido em 2026-12-06

**`PlanForRemote` monta a pose de alavanca diferente do `Begin`**

**Problema:** o `Begin` escolhe a alavanca em que a pose foi feita procurando o nome da peça salva entre as alavancas da mira (`HandDriver.cs:935-942`: `poseLever` = a alavanca com `l.name == saved.Part`). O stub de `PlanForRemote` passa sempre `t.Part`. O stub também deixa de lado a pose de fechar do magnificador (marcada com "..."). Duas cópias da mesma montagem vão divergir com o tempo.

**Por que importa:** numa mira de alavanca vista pelo lado em que a pose não foi feita (Specter DR, ELCAN, PS-320), B mede o movimento na alavanca errada e a mão de A aparece fora da alavanca.

**Sugestão:** tirar do `Begin` (`HandDriver.cs:917-951`) uma função única, `BuildPlan(Player p, Player.FirearmController fc, ScopeTarget t, Transform view, HandRig rig, out bool closeFlip, out Transform poseLever)`, que acha a pose salva, a pose de fechar e a alavanca e devolve o `GripPlan`. O `Begin` e o `PlanForRemote` chamam a mesma função; só a vista (`ViewTransform` local × `CameraContainer` remoto) muda. Pôr essa função em `HandDraw.cs` na §4 da spec técnica.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão — usuário, 2026-12-06
- `[ ]` Caminho alternativo: _________________

### PA-01-05 · A — Gap · 🟢 Menor — ✅ Resolvido em 2026-12-06

**Indicador "anel ou modo" do pacote de início ainda vem do tipo da peça no stub**

**Problema:** a nota da §5 da spec técnica já diz que o indicador `knob` precisa vir de quem chama o `Begin` (`HandDriver.cs:228` = anel, `:375` = tecla de modo), mas o stub de `NetStart` usa `target.Kind == PartKind.Knob` e o checklist da §8 não tem essa tarefa.

**Por que importa:** no giro rápido pela tecla de modo, a peça também é um anel. B procuraria pelo caminho do anel e a chave pode não bater, e B fica sem a mão.

**Sugestão:** mudar a assinatura para `NetStart(string sightItemId, bool viaRing)`, chamada nas duas linhas citadas, e acrescentar a tarefa ao item 3 do checklist.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão — usuário, 2026-12-06
- `[ ]` Caminho alternativo: _________________

### PA-01-06 · A — Gap · 🟢 Menor — ✅ Resolvido em 2026-12-06

**Tempo máximo de espera em B usa `HoldSeconds`, mas o tempo real de soltar o anel é `LetGoAfter()`**

**Problema:** o pacote de início leva `Settings.HoldSeconds` para B calcular o tempo máximo sem pacote. O anel solta por `LetGoAfter()` (`HandDriver.Grip.cs:142-147`), que pode ser `ShortStockLetGo` ou `ZoomKeyLetGo` em vez de `HoldSeconds`.

**Por que importa:** só importa se uma dessas duas constantes for maior que `HoldSeconds` + 2 s; nesse caso B soltaria a mão antes de A. Não conferi os valores das constantes.

**Sugestão:** enviar `Mathf.Max(Settings.HoldSeconds, ShortStockLetGo, ZoomKeyLetGo)` no lugar de `Settings.HoldSeconds`.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão — usuário, 2026-12-06
- `[ ]` Caminho alternativo: _________________

### PA-01-07 · B — Edge case · 🟢 Menor — ✅ Resolvido em 2026-12-06

**Um início novo com a mão remota ainda na mira faz a mão pular para a empunhadura por um frame**

**Problema:** `RemoteHands.Start` chama `Drop(who)` antes de criar a mão nova. O `Drop` solta o alvo da mão e o peso na hora (`ReleaseRemote`), e a mão nova começa do peso 0. Isso acontece quando o fim do movimento anterior ainda não terminou em B e A já começou outro (ex.: magnificador apertado de novo, `HandDriver.cs:546-551`).

**Por que importa:** B vê a mão de A pular para a empunhadura e voltar à mira.

**Sugestão:** quando já existe mão para aquele jogador, reaproveitar a cópia dos dedos e começar a mão nova com o `Now.Weight` da anterior, sem soltar o alvo da mão no meio.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão — usuário, 2026-12-06
- `[ ]` Caminho alternativo: _________________

### PA-01-08 · A — Gap · 🟢 Menor — ✅ Resolvido em 2026-12-06

**Falta a tabela de como calcular `Turn` para cada tipo de peça**

**Problema:** a spec técnica define `Turn` em uma linha ("graus, metros ou 0..1") e diz que a matemática sai de `TargetPose` sem mudar o resultado. Cada tipo de peça monta o giro de um jeito (`HandDriver.cs:654-731`), e alguns passam por `Unwound`, que guarda estado no primeiro frame (`:740-749`).

**Por que importa:** é onde a implementação pode errar sem que o compilador avise. Um `Turn` calculado antes ou depois do `Unwound` dá uma mão diferente em B.

**Sugestão:** acrescentar à §5 uma tabela "tipo de peça → valor de `Turn` → linha":
- anel: `Unwound(Clamp(knobTwist, TwistMin, TwistMax))`, com `Lift = lift` (`:658-666`);
- alavanca empurrada: `Unwound(SteppedLeverAngle ou amount × throw01)` (`:680`);
- alavanca girada: `Unwound(LeverAngle × throw01)` (`:686`);
- botão giratório: o `angle` da linha `:692-694`;
- botão de apertar: `ButtonOffset(actProgress)` (`:706`);
- magnificador com a mão inteira: `Unwound(hand)` (`:727`);
- magnificador com o dedo: `hand` sem `Unwound`; B calcula o dedo como `Turn − posed` (`:720-723`).

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão — usuário, 2026-12-06
- `[ ]` Caminho alternativo: _________________

## Histórico

| Data | Evento |
|---|---|
| 2026-12-06 | Review 01 criada via `/review-technical-spec` |
| 2026-12-06 | Usuário: PA-01-01 caminho (a1), regra do grupo; PA-01-02 a 08 aceitos. Spec técnica e funcional atualizadas |
