# 001 — Medidor de desempenho da IA dos bots · Code Review 01

**Mod:** TRL-BotMeter
**Spec funcional:** [001-medidor-desempenho-ia-bots-01-spec.md](001-medidor-desempenho-ia-bots-01-spec.md)
**Spec técnica:** [001-medidor-desempenho-ia-bots-02-spec-tech.md](001-medidor-desempenho-ia-bots-02-spec-tech.md)
**As-built:** [001-medidor-desempenho-ia-bots-05-asbuild.md](001-medidor-desempenho-ia-bots-05-asbuild.md)
**Data:** 2026-10-30

> Análise crítica do código implementado pelo `/code-mod` (DLL 0.1.0 de 51712 bytes, compilada em `builds/`). Cada ponto recebe um ID `CR-01-MM`. Reviews são imutáveis: só ganham anotações de resolução.

## Resumo

> 🔴 Bloqueadores: 0 · 🟠 Fortes: 0 · 🟡 Médios: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 5 · Total: 5

**Contexto de execução:** o DLL 0.1.0 já foi entregue a 2 jogadores. Qualquer correção exige um DLL novo (0.1.1), e quem usa o 0.1.0 continua gravando com os defeitos abaixo até trocar. Com FIKA, o hash do DLL só importa se o servidor tiver lista de mods (o de teste não tem).

**Memória consultada:** sem memória prévia do mod (pasta `memory` vazia).

**Conferido e correto (não vira ponto):**

- O build do jogo confere: `FileVersionInfo.GetVersionInfo(...).FilePrivatePart` lido nos dois executáveis (`E:\Tarkov Red Line` e `E:\Tarkov Red Line - SERVER TEST`) dá **40087**, igual a `SupportedEftBuild` (`BotMeterPlugin.cs`). O medidor não se desliga por versão nessas instalações.
- `Span<byte>`/`stackalloc` no `LineBuilder.Int` tem precedente em código que roda no jogo (`Fika.Core`, `FikaSerializationExtensions.cs`, `FikaServer.cs`), então não é risco de runtime.
- Sandbox: tudo em `modded/Client/` e `tests/`; `original/` não existe (mod próprio); nenhuma DLL do jogo foi copiada para `References/` à mão (o `/compile-mod` as resolveu, e o git as ignora).
- Os arquivos do repositório são idênticos aos blocos da seção 5 da spec técnica; as referências ao EFT e ao FIKA citadas nos comentários `// ref:` batem com o dump (conferido na spec técnica, 58 links, 0 problemas).
- Sem vazamento entre raids: `Session.Current` solto no `End`, mapa dos donos de camada refeito por sessão, gravador encerrado no `Dispose`, nada preso a `GameWorld` depois do `End`. Sem alocação por frame nos caminhos quentes (`Probe`, `Window`, `SessionPacer`, `BotCensus.Sample`, gravação de linha).
- Checklist C# da skill: patches em `try/catch` onde há lógica (`Hooks.cs`), reflexão cacheada em `static readonly`, nenhum `GClassNNNN` hardcoded (campos ofuscados achados pelo tipo), `Singleton<T>` conferido contra `null` antes de usar, logs sem `LogInfo` por frame.
- Grafo do mod: não existe grafo para o TRL-BotMeter (mod novo); a análise de impacto foi feita pela leitura direta, já que o mod não é chamado por nenhum outro.

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| CR-01-01 | B — Bug latente | 🟠 Forte | `retained_dead` não conta os bots cujo objeto já foi destruído (null do Unity) | ✅ Aplicado |
| CR-01-02 | B — Bug latente | 🟡 Médio | Lista estática ausente sai como `0`, indistinguível de lista vazia, e a busca varre todos os tipos do jogo | ✅ Aplicado |
| CR-01-03 | B — Bug latente | 🟡 Médio | Um alvo que lança na resolução desliga o medidor inteiro, contra o que a spec promete | ✅ Aplicado |
| CR-01-04 | B — Bug latente | 🟢 Menor | `incl` conta em dobro quando o mesmo sistema aninha nele mesmo | ✅ Aplicado |
| CR-01-05 | C — Gap vs. spec | 🟢 Menor | O log de início tem uma linha onde a spec funcional pede duas | ✅ Aplicado |

## Categorias

- **A — Crítico:** bug grave, crash garantido, corrupção de estado, security issue.
- **B — Bug latente:** comportamento errado em cenário plausível, não acionado pelo caminho golden.
- **C — Gap vs. spec:** código não implementa um critério de aceite ou corner case da spec.
- **D — Arquitetura:** viola padrões do repo, duplica código, leak de estado entre raids.
- **E — Legibilidade/manutenção.**
- **F — Melhoria opcional.**

## Impacto

- 🔴 **Bloqueador** — fix obrigatório antes de fechar o item
- 🟠 **Forte** — fix recomendado; pode ser deferido para `06-fix-NN.md`
- 🟡 **Médio** — anotar, decidir caso a caso
- 🟢 **Menor** — opcional

---

## Pontos

### CR-01-01 · B — Bug latente · 🟠 Forte · ✅ Aplicado em 2026-10-30

**`retained_dead` não conta os bots cujo objeto já foi destruído (null do Unity)**

**Local:** [`mods/TRL-BotMeter/modded/Client/Core/BotCensus.cs:66-71`](../../modded/Client/Core/BotCensus.cs#L66-L71)

**Problema:** O censo percorre a lista estática do jogo e conta os mortos assim:

```csharp
foreach (BotPersonalStats s in _retained)
{
    if (s.Owner != null && s.Owner.IsDead) c.RetainedDead++;
}
```

`BotPersonalStats.Owner` é um `BotOwner` ([`BotPersonalStats.cs:79`](../../../../references/eft-decompiled/Assembly-CSharp/BotPersonalStats.cs#L79)), e `BotOwner` é um `MonoBehaviour` ([`EFT/BotOwner.cs:14`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/BotOwner.cs#L14)). Nesse tipo, `!= null` usa o operador do Unity: um bot cujo objeto já foi destruído (o caso depois do fim da raid, quando o jogo limpa os bots) dá `s.Owner != null == false` e **não entra na contagem**, mesmo que a referência ainda exista. A lista nunca é esvaziada (`GClass628.cs:48`, `List_0.Add(stat)` sem remoção), então as entradas de raids anteriores continuam lá com `Owner` destruído.

**Por que importa:** O motivo do item 7 da spec funcional é medir o crescimento dessa lista entre raids (achado I-17, relevante para o headless). `retained` (o tamanho) está certo, mas `retained_dead` e `retained_dead1` vão subestimar justamente as entradas "zumbis" (donos destruídos), e a análise vai concluir que poucos bots da lista estão mortos quando quase todos os das raids anteriores estão. Os 2 jogadores que já têm o DLL 0.1.0 estão gravando esse número com o erro.

**Sugestão:** Contar três grupos separados, usando `object.ReferenceEquals` para enxergar a referência por baixo do operador do Unity:

```csharp
foreach (BotPersonalStats s in _retained)
{
    BotOwner? o = s.Owner;
    if (ReferenceEquals(o, null)) c.RetainedNoOwner++;          // nunca teve dono (não deve acontecer)
    else if (o == null) c.RetainedGone++;                        // objeto destruído: entrada zumbi
    else if (o.IsDead) c.RetainedDead++;                         // dono vivo no mundo, bot morto
}
```

Acrescentar `RetainedGone` ao `BotCounts` e gravá-lo como `retained_gone` na janela (`Window.cs:112`), no cabeçalho (`retained_gone0`) e na linha de fim (`retained_gone1`, `LineWriters.cs:99-100`), mantendo `retained_dead` com o sentido "mortos com objeto ainda no mundo". Atualizar os testes de JSON (`Program.cs`), o exemplo da §6, `PROPRIEDADES`/spec funcional (item 7) e o `CHANGELOG`. Subir a versão para 0.1.1.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada com uma simplificação: `RetainedGone` conta o dono nulo **ou** destruído (`o == null`, no operador do Unity, cobre os dois casos); o grupo `RetainedNoOwner` que a sugestão separava não existe na prática e não foi criado.
**Aplicação:** `Core/BotCounts.cs` (campo `RetainedGone`), `Core/BotCensus.cs` (contagem), `Core/Window.cs` (`retained_gone` na janela), `Core/LineWriters.cs` (`retained_gone0` no cabeçalho e `retained_gone1` na linha de fim), `Core/Session.cs` (preenche os dois); testes de JSON ajustados.

---

### CR-01-02 · B — Bug latente · 🟡 Médio · ✅ Aplicado em 2026-10-30

**Lista estática ausente sai como `0`, indistinguível de lista vazia, e a busca varre todos os tipos do jogo**

**Local:** [`mods/TRL-BotMeter/modded/Client/Core/BotCensus.cs:25`](../../modded/Client/Core/BotCensus.cs#L25) e [`:42-58`](../../modded/Client/Core/BotCensus.cs#L42-L58)

**Problema:** `_retained = ResolveRetained()` roda no inicializador estático, na primeira chamada de `BotCensus.Sample()` (dentro do `TryBegin`, no primeiro frame do mundo). `ResolveRetained` faz `typeof(BotPersonalStats).Assembly.GetTypes()` e `GetFields(...)` em cada tipo para achar o campo `List<BotPersonalStats>`. Se `GetTypes()` lançar (por exemplo, `ReflectionTypeLoadException`) ou nenhum campo casar, o `catch (Exception)` devolve `null` **sem log**, e o valor fica em cache para a vida do processo. Em `Sample()`, `_retained == null` deixa `Retained = 0`, e o cabeçalho grava `"retained0":0`.

**Por que importa:** (1) `0` é uma resposta válida (lista vazia na primeira raid de uma sessão do jogo), então um arquivo de um jogador cujo campo não foi achado parece "sem crescimento" e contamina a conclusão do piloto. (2) A varredura de todos os tipos de `Assembly-CSharp` (milhares) roda uma vez, na thread principal, no frame em que a sessão abre (estimativa: de centenas de ms; não medida), junto do carregamento mas fora da fase medida, e sem registro de quanto custou.

**Sugestão:** (a) `Retained` passa a ser `-1` quando a lista não foi achada (e `retained_gone`/`retained_dead` também), e o cabeçalho grava `"retained0":-1`; documentar em `PROPRIEDADES`/spec que `-1` significa "campo não achado nesta versão do jogo". (b) Trocar `GetTypes()` por `AccessTools.GetTypesFromAssembly(...)`, que devolve os tipos carregáveis mesmo com `ReflectionTypeLoadException`. (c) Logar uma vez, em `LogInfo`, `retained list: found|not found (N ms)`. (d) Opcional: restringir a busca aos tipos que têm um método estático com parâmetro `BotPersonalStats` (a lista está em `GClass628`, que tem `AddBot(BotPersonalStats)`, `GClass628.cs:45`), o que reduz a varredura a uma consulta quase imediata.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada nos itens (a), (b) e (c); o (d), opcional, não foi aplicado. **Achado extra corrigido junto:** a `Window.Reset` zerava `retained*` a cada janela, então uma janela de 1 s sem censo gravava `0`, igual a lista vazia; agora vale o último valor conhecido, e `-1` antes do primeiro censo.
**Aplicação:** `Core/BotCensus.cs` (`-1` quando a lista não é achada, `AccessTools.GetTypesFromAssembly`, log único `retained list: found|not found (N ms)`), `Core/Window.cs` (valores iniciais `-1`, `Reset` não zera mais o estado do censo); 4 verificações novas de JSON (106 no total).

---

### CR-01-03 · B — Bug latente · 🟡 Médio · ✅ Aplicado em 2026-10-30

**Um alvo que lança na resolução desliga o medidor inteiro, contra o que a spec promete**

**Local:** [`mods/TRL-BotMeter/modded/Client/Patches/PatchRegistry.cs:45-58`](../../modded/Client/Patches/PatchRegistry.cs#L45-L58) e [`:92-120`](../../modded/Client/Patches/PatchRegistry.cs#L92-L120), `Declared` em [`:131-134`](../../modded/Client/Patches/PatchRegistry.cs#L131-L134)

**Problema:** A spec técnica (§7, TODO do Harmony) diz que "o `PatchRegistry` isola cada patch em `try/catch`; um alvo que falha vira `patch_missing`". O `try/catch` do `Measure` cobre só o `H.Patch`. A **resolução** do alvo acontece antes, como argumento da chamada:

```csharp
Measure("brain", AccessTools.Method(typeof(BotsClass), nameof(BotsClass.UpdateByUnity)), ...);
Measure("sain_bot", Declared("SAIN.Components.BotComponent", "LateUpdate"), ...);
```

`AccessTools.Method(tipo, nome)` e `AccessTools.DeclaredMethod(tipo, nome)` lançam `AmbiguousMatchException` se o nome tiver mais de uma sobrecarga. Essa exceção sobe por `ApplyAll`, cai no `catch` do `Awake` e liga `SelfDisabled`: o medidor inteiro deixa de funcionar, e não só o sistema afetado.

**Por que importa:** Nos alvos do EFT isso não acontece no build 40087 (cada nome tem uma declaração, conferido na spec). Mas os alvos do SAIN e do BigBrain vêm de mods de terceiros em versões e forks diferentes (os amigos podem ter outro SAIN), e uma sobrecarga nova num deles desligaria tudo e só deixaria uma linha de aviso no log.

**Sugestão:** Resolver dentro do `try`. Trocar a assinatura por `Measure(string label, Func<MethodBase?> resolve, ...)` e chamar `Measure("brain", () => AccessTools.Method(...), ...)`, com o `catch` registrando `Missing.Add(label + ": " + e.GetType().Name)`. Para os alvos por nome (`Declared`, `All`), o mesmo `try`. Acrescentar uma verificação ao checklist in-game: com um SAIN em outra versão, `patch_missing` lista só os sistemas dele e o resto grava normalmente.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada: a resolução do alvo passou para dentro do `try` (`Measure` e `MeasureAll` recebem um `Func`), e o patch em si ficou em `Patch`.
**Aplicação:** `Patches/PatchRegistry.cs`: `Measure(label, Func<MethodBase?>, ...)`, `MeasureAll(label, Func<IEnumerable<MethodBase>>, ...)`, novo `Patch(...)`; as 14 chamadas de `ApplyAll` viraram lambdas. A verificação com um SAIN em outra versão fica para o piloto.

---

### CR-01-04 · B — Bug latente · 🟢 Menor · ✅ Aplicado em 2026-10-30

**`incl` conta em dobro quando o mesmo sistema aninha nele mesmo**

**Local:** [`mods/TRL-BotMeter/modded/Client/Core/Probe.cs:86-91`](../../modded/Client/Core/Probe.cs#L86-L91)

**Problema:** `Exit` soma `InclTicks[sys] += dt` em toda saída. Quando um método do mesmo sistema chama outro (por exemplo, `GoToPosition` chama `CalculatePathFull`, os dois em `path`), os dois intervalos entram em `incl`, e o tempo do filho é contado duas vezes. O `self` está certo (o do pai desconta o do filho), e a spec já testa isso.

**Por que importa:** `incl` e `n` ficam fáceis de ler como "tempo total do sistema", e para `path` o valor sai maior que o real. O cérebro e o SAIN não aninham neles mesmos, então o efeito é nos sistemas que se chamam entre si (`path`, e `layer_*` se uma camada chamar outra).

**Sugestão:** Documentar na §6 e no `PROPRIEDADES`/README que `incl` pode contar em dobro quando o sistema aninha nele mesmo e que a análise deve usar `sum` (soma do tempo próprio) como custo do sistema. Alternativa de código, se quiserem corrigir: um vetor `int[] _open` por sistema na thread principal e somar `dt` em `InclTicks` só quando `_open[sys] == 0` na saída mais externa.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Aplicada a parte de documentação; a alternativa de código (contar `incl` só na saída mais externa) não foi aplicada.
**Aplicação:** Comentário `// ref: CR-01-04` em `Core/Probe.cs`; nota na §6 da spec técnica e no `CHANGELOG.md` dizendo para usar `sum` como custo do sistema.

---

### CR-01-05 · C — Gap vs. spec · 🟢 Menor · ✅ Aplicado em 2026-10-30

**O log de início tem uma linha onde a spec funcional pede duas**

**Local:** [`mods/TRL-BotMeter/modded/Client/BotMeterPlugin.cs:61-62`](../../modded/Client/BotMeterPlugin.cs#L61-L62)

**Problema:** O comportamento 1 da spec funcional pede "uma linha de status (versão, ligado ou desligado, pasta) e uma linha curta dizendo o que é gravado e que nada é enviado". O código escreve as duas frases numa única `LogInfo`:

```csharp
Log.LogInfo($"{Name} {Version} {(MeterConfig.Enabled.Value ? "ON" : "OFF")}; files in '{rel}'. " +
            "It records only timings, counts and technical context (no player name or ID) and sends nothing.");
```

**Por que importa:** É só forma, mas o aviso de privacidade é o que os amigos veem no log, e uma linha comprida demais é a que mais se corta ao copiar e colar.

**Sugestão:** Dividir em duas chamadas: `Log.LogInfo($"{Name} {Version} {ON/OFF}; files in '{rel}'")` e `Log.LogInfo("Records only timings, counts and technical context (no player name or ID); sends nothing.")`.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada conforme proposto.
**Aplicação:** `BotMeterPlugin.cs`: duas chamadas de `LogInfo` (status; o que grava e que nada é enviado).

## Histórico

| Data | Evento |
|---|---|
| 2026-10-30 | Aplicação de 5 achados via `/apply-code-review` — IDs aplicados: CR-01-01, CR-01-02, CR-01-03, CR-01-04, CR-01-05; rejeitados: nenhum. Versão do mod: 0.1.0 → 0.1.1 |
