# 004 — diag-etapa-pedido-maos-travado · Review Técnica 01

**Mod:** Climbable Ladders
**Spec técnica revisada:** [004-diag-etapa-pedido-maos-travado-02-spec-tech.md](004-diag-etapa-pedido-maos-travado-02-spec-tech.md)
**Data:** 2026-10-27

> Análise crítica da spec técnica. Cada ponto recebe um ID `PA-01-MM`. Resolver até zerar bloqueadores antes de `/code-mod`.

**Memória consultada:** `memory/sessions.md` (snapshot bep 1.0.7, sem pendência 🔴; sem entradas do item 004). **Docs técnicos:** `spt-antipatterns.md` (sempre); sem outro gatilho. **Skills:** `spt-mod-best-practices`, `csharp-mod-best-practices`, `repo-workflow-best-practices`. **Grafo:** `graphify-eft` não conectou; overrides auditados por Grep no dump.

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 7 · Total: 7

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| PA-01-01 | C — Erro de lógica | 🟡 Importante | Stub compara `oldHands` com `!= null` (operador do Unity) e perde o marco M2 | ✅ Resolvido em 2026-10-27 |
| PA-01-02 | C — Erro de lógica | 🟡 Importante | Pedido que termina no mesmo frame gera RESUMO falso de trava | ✅ Resolvido em 2026-10-27 |
| PA-01-03 | C — Erro de lógica | 🟡 Importante | `DropCurrentController` tem override em `ClientPlayer`; contagem "8 overrides" está errada | ✅ Resolvido em 2026-10-27 |
| PA-01-04 | A — Gap | 🟡 Importante | Confirmação do processo no caminho online/Fika (`ClientPlayer.Proceed`) não é observada nem identificada no log | ✅ Resolvido em 2026-10-27 |
| PA-01-05 | A — Gap | 🟡 Importante | Limite de 12 linhas ambíguo: conta as linhas do item 002? E as linhas de operação consomem o orçamento? | ✅ Resolvido em 2026-10-27 |
| PA-01-06 | C — Qualidade | 🟢 Menor | Stubs não compilam como estão (`m5Logged`, `Mark`, `Line`, `nextSample` sem declaração/uso) | ✅ Resolvido em 2026-10-27 |
| PA-01-07 | A — Gap | 🟢 Menor | Hipóteses H3 (exceção em `Drop`) e H4 (animador da arma inativo) não estão na spec | ✅ Resolvido em 2026-10-27 |

## Verificações feitas

- **Linhas do Assembly** (§2): relidas em `Player.cs` — `22444-22492` (`method_0`), `22494-22538` (`Execute`), `22540-22574`, `22648-22710`, `31649-31693`, `31800-31830`, `1735-1777`, `1870-1943`, `1945-2005`, `2007-2049`, `2051-2122`, `2165`, `2353-2391`, `17603`, `17733`, `20008`, `20912`. Batem com o afirmado. **Exceção:** a afirmação sobre overrides (PA-01-03).
- **Coerência das hipóteses:** `Class1259`/`Class1260` realmente não sobrescrevem `HideWeapon`; `Class1258.HideWeapon` (`:1814`) só chama `method_0()` e nunca o callback. A leitura de H1 está correta.
- **§9:** 11 checks preenchidos; os 5 N/A (4, 6, 7, 10, 11) têm razão concreta.
- **Não-regressão:** `PlayerLadderController.cs` não muda; nenhuma escrita em estado do jogo.
- **Fora do ritual:** o `errors.log` do jogo do host (`E:\Tarkov Red Line\Logs\...errors.log`) não tem exceção ligada a mãos; a única `NullReferenceException` é do `ErrorScreen` no menu. Há duas linhas relevantes: `Cant reset animator state: Game object with animator is inactive weapon_dt_mdr_762x51_container.bundle` (21:09:46 e 21:12:56). Não dá para ligar a nenhum instante da trava (o log do BepInEx não tem timestamp) — registrado como pista em PA-01-07.

## Pontos

### PA-01-01 · C — Erro de lógica · 🟡 Importante

**Stub compara `oldHands` com `!= null` (operador do Unity) e perde o marco M2**

**Problema:** o `Step` do §5 faz `oldHands != null && oldHands.Destroyed`, e o `Summarize` repete. `AbstractHandsController` é `MonoBehaviour` (`Player.cs:20000`); `DestroyController` chama `UnityEngine.Object.Destroy(HandsController)` (`Player.cs:31686`). Depois de destruído, o `!= null` do Unity devolve `false`. O §7 da própria spec manda usar `ReferenceEquals`, então stub e texto se contradizem.

**Por que importa:** no caminho saudável a dispensa acontece de forma síncrona dentro de `TrySetLastEquippedWeapon`; na primeira leitura do observador o controle antigo já está destruído, e o marco M2 e o campo `antigoDestruido` sairiam falsos. Isso embaralha justamente a distinção H1×H2.

**Sugestão:** trocar toda leitura de `oldHands` por `!ReferenceEquals(oldHands, null)` (e `ReferenceEquals(cur, oldHands)` como já está). Ler `Destroyed` num helper `OldDestroyed()` com `try/catch`.

**Decisão:**
- `[x]` Aceitar sugestão

**Resolução (✅ 2026-10-27):** stub do §5 reescrito com `OldDestroyed()` via `ReferenceEquals`.

---

### PA-01-02 · C — Erro de lógica · 🟡 Importante

**Pedido que termina no mesmo frame gera RESUMO falso de trava**

**Problema:** `Summarize` retorna cedo só se `m5 && m6`, e `m6` exige `m1` (`if (m1 && !m6 && …)`). Quando o jogo conclui o processo de forma síncrona (por exemplo o caminho `Skip` de `Player.cs:22457` ou uma dispensa e criação imediatas), `ProcessStatus` já voltou a `None` na primeira leitura, `m1` nunca é marcado, `m6` nunca é marcado, e depois de 3 s o resumo acusa "travou" com o callback já recebido.

**Por que importa:** viola o corner case da spec funcional ("processo encerrado cedo registra `pulado`, não acusa trava") e produziria um falso positivo justamente nos casos saudáveis.

**Sugestão:** marcar `m6` por `ProcessStatus == None` **depois** de `m5` (ou a qualquer momento depois do pedido, se `m1` nunca foi visto), e fazer `Summarize` retornar sem aviso quando `m5 && ProcessStatus == None`. Marcos não observados entram em `ausentes=` com o rótulo `pulado` quando `m5` já ocorreu.

**Decisão:**
- `[x]` Aceitar sugestão

**Resolução (✅ 2026-10-27):** §5 reescrito: `m6` independe de `m1`; `Summarize` só avisa se `!m5`; `Missing()` devolve `Mx(pulado)` quando o callback já chegou.

---

### PA-01-03 · C — Erro de lógica · 🟡 Importante

**`DropCurrentController` tem override em `ClientPlayer`; contagem "8 overrides" está errada**

**Problema:** §1 afirma que `DropCurrentController` é `virtual` com "8 sobrescritas" e lista linhas de `Player.cs`. As linhas listadas (`2369, 13506, 15496, 17503, 18279, 19967`) são sobrescritas de **`HandsController.Drop`**, não de `DropCurrentController`; são 6 no dump mais a abstrata (`Player.cs:20140`). O override real de `DropCurrentController` está em [`ClientPlayer.cs:3985`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/ClientPlayer.cs#L3985): grava `_handsChangePacket.OperationType/ItemId` (pacote de rede de troca de mãos) e chama `base`. O fluxo do §6 cita só `Player.cs:31690`.

**Por que importa:** AP-03 pede os overrides corretos do alvo. O erro não muda o observador (sem patch), mas distorce a justificativa de descarte do patch e omite que o jogador local passa por um caminho com pacote de rede.

**Sugestão:** corrigir §1/§2/§6: "`Player.DropCurrentController` (virtual, `:31690`) tem override em `ClientPlayer.cs:3985`; `HandsController.Drop` tem 6 overrides (`:2369, 13506, 15496, 17503, 18279, 19967`) + abstrato `:20140`". Manter a decisão de não usar patch.

**Decisão:**
- `[x]` Aceitar sugestão

**Resolução (✅ 2026-10-27):** textos do §1, §2, §6 e do check 3 do §9 corrigidos.

---

### PA-01-04 · A — Gap · 🟡 Importante

**Confirmação do processo no caminho online/Fika não é observada nem identificada no log**

**Problema:** `ClientPlayer.Proceed` ([`ClientPlayer.cs:3991-4005`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/ClientPlayer.cs#L3991)) monta o `Process` com callback de rede (`method_203(process.method_1)`, `CallbackId`). No `Process`, `CreateController` só chama `Complete()` com `Confirmation.Succeed` (`Player.cs:22564-22568`); com `Confirmation.Unknown` e conclusão síncrona o processo espera `method_1(succeed)` (`:22576-22606`), isto é, a confirmação vem do caminho de rede. A spec trata H1 e H2 (animação) mas não H5: **confirmação nunca chega**. Os dois logs (host e convidado) vêm de uma raid FIKA. A spec também não registra qual classe de jogador local está rodando.

**Por que importa:** responde diretamente à pergunta do usuário ("será que é rede?"). Se M4 ocorre e M5/M6 não, H2 e H5 têm a mesma assinatura no observador.

**Sugestão:** (a) incluir H5 na §1 como terceira hipótese e dizer que o observador **não** a distingue de H2 sozinho; (b) acrescentar `jogador=<GetType().Name>` e `fika=<sim|nao>` (presença do tipo do FIKA no nome, sem referenciar `Fika.Core`) no cabeçalho do RESUMO e da primeira linha de marco; (c) no RESUMO, acrescentar `confirmacao=desconhecida` quando M4 ocorrer e M5 não. A distinção H2×H5 fica para a rodada seguinte, só se o RESUMO apontar M4 sem M5.

**Decisão:**
- `[x]` Aceitar sugestão

**Resolução (✅ 2026-10-27):** H5 acrescentada ao §1; campos `jogador=` no RESUMO e na linha M1; `confirmacao=` no RESUMO. Sem referência a `Fika.Core` (só `GetType().Name`).

---

### PA-01-05 · A — Gap · 🟡 Importante

**Limite de 12 linhas ambíguo**

**Problema:** o critério funcional diz "no máximo 12 linhas `[Hands-Diag:Ladders]` por saída". O item 002 já emite até 7 linhas por saída (`fim-acao`, `pre-normalizacao`, `pos-reequip`, `+1.5s`, `resultado-reequip`, `MÃO VAZIA`, mais os avisos de normalização). Somadas às do observador (6 marcos + 3 fotos + operações + resumo) passa de 12. Além disso, as linhas de mudança de operação (`op-controle-antigo=…`) não têm orçamento próprio e podem consumir o limite antes dos marcos/fotos/resumo (o stub só diz que a última linha é reservada ao RESUMO).

**Por que importa:** implementação e validação discordariam sobre "passou ou não do limite"; marcos poderiam ser cortados.

**Sugestão:** interpretar o limite como **linhas novas do observador (item 004), além das do 002**, e corrigir a redação do critério e do comportamento desejado na spec funcional. Orçamento fixo: 6 marcos + 3 fotos + 2 linhas de operação + 1 RESUMO = **12**; linhas de operação acima de 2 são descartadas (contadas, sem log).

**Decisão:**
- `[x]` Aceitar sugestão

**Resolução (✅ 2026-10-27):** spec funcional (comportamento e critério) e §5 ajustados; orçamento por tipo de linha no stub.

---

### PA-01-06 · C — Qualidade · 🟢 Menor

**Stubs não compilam como estão**

**Problema:** o §5 usa `m5Logged` (não declarado), `Mark`, `Line`, `LineMarco`, `Missing`, `MarcoNome`, `Ms` sem corpo, e declara `nextSample` sem uso. A regra do comando é "stubs compiláveis".

**Sugestão:** declarar `m5Logged`; remover `nextSample`; incluir corpos mínimos dos helpers (ou "implementar no `/code-mod` com a assinatura: …"), com os tipos `Player.AbstractHandsController`, `Player.ItemHandsController` e `Player.EOperationState` qualificados (são aninhados em `Player`, `Player.cs:17603`, `:17610`, `:20000`).

**Decisão:**
- `[x]` Aceitar sugestão

**Resolução (✅ 2026-10-27):** stubs completados no §5.

---

### PA-01-07 · A — Gap · 🟢 Menor

**Hipóteses H3 e H4 ausentes**

**Problema:** além de H1/H2, duas causas plausíveis ficam fora da spec: **H3** — exceção dentro de `Drop`/`Execute` (por exemplo `Class1258_0` nulo ⇒ `NullReferenceException` em `Player.cs:2373/2381`), que deixaria `ProcessStatus` em `Scheduled` sem callback; **H4** — o objeto da arma está inativo e o animador não entrega o evento de "arma apareceu" (o `errors.log` do jogo do host tem `Cant reset animator state: Game object with animator is inactive weapon_dt_mdr_762x51_container.bundle`).

**Sugestão:** listar H3 e H4 no §1, dizer como se distinguem (H3 deixa o resumo em M1 e uma exceção no `errors.log` do jogo; H4 deixa M4 sem M5) e pedir ao usuário, junto do `LogOutput.log`, o `errors.log` da pasta `Logs\log_<data>` do mesmo momento. Acrescentar ao RESUMO `armaAtiva=<GameObject.activeInHierarchy do controle novo>` quando o controle novo existir.

**Decisão:**
- `[x]` Aceitar sugestão

**Resolução (✅ 2026-10-27):** §1 ganhou H3/H4/H5; RESUMO ganhou `armaAtiva=`; nota para coletar `errors.log`.

---

## Conclusão

Sem bloqueadores. Os 5 pontos 🟡 e os 2 🟢 foram resolvidos na spec técnica e na spec funcional (limite de 12 linhas). Pode iniciar `/code-mod`.
