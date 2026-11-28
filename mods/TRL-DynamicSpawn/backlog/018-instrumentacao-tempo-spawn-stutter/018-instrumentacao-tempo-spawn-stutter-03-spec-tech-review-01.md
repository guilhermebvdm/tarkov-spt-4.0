# 018 — instrumentacao-tempo-spawn-stutter · Review Técnica 01

**Mod:** TRL-DynamicSpawn
**Spec técnica revisada:** [018-instrumentacao-tempo-spawn-stutter-02-spec-tech.md](018-instrumentacao-tempo-spawn-stutter-02-spec-tech.md)
**Data:** 2026-10-21

> Análise crítica da spec técnica. Cada ponto recebe um ID `PA-01-MM`. Resolver até zerar bloqueadores antes de `/code-mod`.

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 2 · Total: 2

Memória consultada: snapshot de 2026-09-04 (sessions.md) · pendências que afetam: nenhuma
Docs técnicos lidos (gatilho disparado): `docs/technical/spt-antipatterns.md` (obrigatório), checklist de `spt-mod-best-practices` (patches Harmony)

Reconferi as 7 citações de Assembly contra os arquivos reais (`BotCreatorClass.cs:151,193`, `LocalPlayer.cs:81`, `Player.cs:28592-28633`, `PlayerBody.cs:575-656`) e todas batem exatamente. Os predicados de assinatura dos dois patches (§5) foram checados linha a linha contra `method_0`/`method_1`/`method_4`/`method_5` da mesma classe pra confirmar que não colidem com nenhum outro método — estão corretos. Nenhum bloqueador; os dois pontos abaixo são importantes de resolver antes do `/code-mod`, mas são ajustes pequenos, não redesenho.

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| PA-01-01 | C | 🟡 Importante | Patches Harmony da spec não têm try/catch — contradiz regra já carregada de `spt-mod-best-practices` | ✅ Resolvido 2026-10-21 |
| PA-01-02 | A | 🟡 Importante | Não está confirmado que o Postfix de um método `async Task` dispara depois do trabalho síncrono real | ✅ Resolvido 2026-10-21 |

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

### PA-01-01 · C — Erro de Lógica · 🟡 Importante · ✅ Resolvido em 2026-10-21

**Patches Harmony da spec não têm try/catch — contradiz regra já carregada de `spt-mod-best-practices`**

**Problema:** `spt-mod-best-practices` §5 (carregada nesta mesma sessão) é explícita: *"Wrap every Harmony patch body in try/catch and log via BepInEx.Logging.ManualLogSource. An unhandled exception inside a prefix can prevent the original method from running and brick the raid."* Os quatro métodos de patch do stub em §5 da spec técnica (`PerfInstrBuildPhasePatch.Prefix`/`Postfix` e `PerfInstrRevealPhasePatch.Prefix`/`Postfix`) não têm nenhum `try/catch` — são só `Stopwatch.StartNew()`, a leitura de `__state` e uma chamada de log.

**Por que importa:** Isso é instrumentação cujo objetivo declarado (spec funcional, critério de aceite) é **nunca** ser a causa de um problema novo. Se qualquer coisa dentro do Prefix lançar (ex: `Settings.enablePerfInstrumentation` ainda não inicializado num timing raro de boot, ou um erro de log), por padrão um Prefix do Harmony que lança **impede o método original (`method_2`/`method_3`) de rodar** — ou seja, a instrumentação feita pra só observar passaria a **bloquear o spawn do bot de verdade**. É exatamente o oposto do que a spec funcional pede ("a instrumentação não pode, ela mesma, se tornar uma nova causa de engasgo" — e pior que engasgo, aqui seria um bot que nunca nasce).

**Sugestão:** Envolver o corpo de cada Prefix/Postfix em `try/catch (Exception ex) { Plugin.LogSource.LogError(...); }`, com o `catch` silenciando o erro (pra instrumentação nunca impedir o método original). No Prefix, isso significa inicializar `__state = null` dentro do `catch` antes de qualquer outra coisa, garantindo que o Postfix sempre recebe um valor seguro mesmo se o Prefix falhar parcialmente.

**Decisão:**
- `[x]` Aceitar sugestão

**Resolução:** Os 4 métodos de patch (`PerfInstrBuildPhasePatch`/`PerfInstrRevealPhasePatch`, Prefix e Postfix de cada) agora envolvem o corpo em `try/catch`, com `__state` inicializado em `null` antes do `try` no Prefix, garantindo que o método original (`method_2`/`method_3`) nunca é impedido de rodar por conta da instrumentação.

---

### PA-01-02 · A — Gap de Especificação · 🟡 Importante · ✅ Resolvido em 2026-10-21

**Não está confirmado que o Postfix de um método `async Task` dispara depois do trabalho síncrono real**

**Problema:** A §1 da spec técnica argumenta que, como `async: false` se propaga e nenhum `await` dentro da cadeia (`Player.Init` → `PlayerBody.Init`) chega a suspender de verdade, `method_2` (que é `async Task`) acaba executando tudo sincronamente antes de "retornar" — e por isso um Postfix do Harmony nele captura o custo real. Esse raciocínio é plausível e bem fundamentado na leitura do decompile, mas **não foi confirmado contra o comportamento real do Harmony com métodos `async`** — é uma área historicamente sutil (Harmony patcheia o método IL gerado pelo compilador pra iniciar a state machine; dependendo de como o JIT/compilador estrutura esse código, o Postfix pode disparar no instante em que a state machine é *criada e a primeira chamada a `MoveNext()` retorna*, não necessariamente só depois que ela *termina*). Se essa suposição estiver errada, a fase "BUILD" ficaria sistematicamente medindo perto de 0ms — exatamente o tipo de erro silencioso que só aparece lendo os números depois.

**Por que importa:** O item 018 existe especificamente pra conseguir um número confiável de "quanto custa montar". Se a medição de BUILD estiver estruturalmente errada (sempre ~0ms), a conclusão errada mais provável seria "montar é de graça, o custo está todo em outro lugar" — o que inverteria a prioridade dos próximos passos (itens futuros de otimização) com base num dado inválido.

**Sugestão:** Adicionar à spec técnica (checklist §8) um passo explícito de **validação da própria instrumentação** antes de confiar nos números: na primeira raid de teste, comparar a soma de `BUILD phase` + `REVEAL phase` de um bot contra o tempo total observado entre o início do pré-carregamento (`Pre-warm` já medido em §5) terminar e o bot efetivamente aparecer na tela (visualmente, cronometrado à parte ou pela diferença de timestamp até o primeiro log de `SQUAD LEADER READY`/equivalente). Se `BUILD phase` vier consistentemente abaixo de ~5-10ms pra bots com equipamento visivelmente pesado, é sinal de que o Postfix está disparando cedo demais e a medição precisa de outro ponto de patch (ex: patchear mais profundo, direto em `PlayerBody.Init` ou em `Player.Init`, em vez de `BotCreatorClass.method_2`).

**Decisão:**
- `[x]` Aceitar sugestão

**Resolução:** Adicionado item de checklist §8 na spec técnica pra validar a própria medição na primeira raid de teste (comparar `BUILD phase` de um bot pesado contra o tempo observado até ele aparecer na tela).
