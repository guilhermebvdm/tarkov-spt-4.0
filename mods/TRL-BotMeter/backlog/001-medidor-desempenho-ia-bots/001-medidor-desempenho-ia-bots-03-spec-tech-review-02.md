# 001 — Medidor de desempenho da IA dos bots · Review Técnica 02

**Mod:** TRL-BotMeter
**Spec técnica revisada:** [001-medidor-desempenho-ia-bots-02-spec-tech.md](001-medidor-desempenho-ia-bots-02-spec-tech.md)
**Data:** 2026-10-30

> Análise crítica da spec técnica. Cada ponto recebe um ID `PA-02-MM` (review 02, ponto MM). Resolver até zerar bloqueadores antes de `/code-mod`.
> Segunda rodada, depois de aplicar a [review 01](001-medidor-desempenho-ia-bots-03-spec-tech-review-01.md). As linhas "spec:NNNN" são do arquivo `…-02-spec-tech.md` na versão atual.

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 5 · Total: 5

**Pontos da review 01:** os 12 estão resolvidos na spec, e a correção foi conferida no código novo, não só no texto da resolução:

- ✅ PA-01-01 fechado: `RollWindow` não chama mais `End`; `End` é protegido por `_ending`; o único caminho para `End("sink_failed")` é `CheckSinkFailure`, chamado de fora de `RollWindow` e de `End`.
- ✅ PA-01-02 fechado: o tempo do frame vem de `SessionPacer.FrameMs`, na mesma base do `Probe`.
- ✅ PA-01-03 a PA-01-12 fechados: os stubs da seção 5 são idênticos aos arquivos compilados (conferido por script) e os links novos da §2 batem com o código (53 links, 0 problemas).

**Conferido nesta rodada e correto (não vira ponto):**

- A calibração do gancho (`CalibrateHooks`) usa o mesmo caminho dos ganchos reais, com método sem inlining e aquecimento, e desfaz o patch no `finally`.
- Nenhuma alocação por frame nos caminhos novos: `Probe.Enter/Exit`, `SessionPacer`, `BotCensus.Sample` (enumeradores de struct e `IsInstanceOfType`) e a gravação de linhas.
- Os dois métodos do `ObservedPlayer` e o `RegisterPlayer` batem com o código (`ObservedPlayer.cs:1722`, `:1624`; `GameWorld.cs:2260`).
- A instalação do cliente no `/compile-mod` só copia as DLLs (`install_own_dlls`), então a pasta `metrics` do jogo não é apagada por uma reinstalação.
- O `/compile-mod` resolve `BepInEx.dll`, `0Harmony.dll`, `Assembly-CSharp.dll`, `Comfort.dll` e `UnityEngine.CoreModule.dll` em `References/`; o `.csproj` da §5.1 usa só essas.
- O fluxo de `OnGameStarted` com sessão aberta depois (F12) e o descarte do arquivo vazio estão coerentes com o `SessionPacer` testado.

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| PA-02-01 | C — Erro de lógica | 🟡 Importante | O `Tests.csproj` da §5.17 não compila no layout do repositório | ✅ Resolvido |
| PA-02-02 | B — Edge case | 🟡 Importante | O mapa pode estar vazio quando a sessão abre, e o pico não leva o mapa | ✅ Resolvido |
| PA-02-03 | A — Gap | 🟡 Importante | Servidor do FIKA com lista de mods: o medidor precisa estar na lista e todos precisam ter a mesma DLL | ✅ Resolvido |
| PA-02-04 | A — Gap | 🟡 Importante | O formato do arquivo (cabeçalho, janela, pico) não tem nenhum teste de JSON válido | ✅ Resolvido |
| PA-02-05 | B — Edge case | 🟢 Menor | Colisão de nome, descarte do arquivo e o interruptor do F12 | ✅ Resolvido |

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

### PA-02-01 · C — Erro de lógica · 🟡 Importante

**✅ Resolvido em 2026-10-30 — O `Tests.csproj` da §5.17 não compila no layout do repositório**

**Problema:** A §4 põe os testes em `tests/Tests.csproj` e `tests/Program.cs`, "fora de `modded/`", ou seja, em `mods/TRL-BotMeter/tests/`. O plugin fica em `mods/TRL-BotMeter/modded/Client/`. Mas o `Tests.csproj` da §5.17 inclui os arquivos com `<Compile Include="../Core/Sys.cs" />` e semelhantes (spec:2303-2306 e seguintes), caminhos que valem na pasta de rascunho onde foram testados (`tests/` ao lado de `Core/`), não no repositório. Copiado como está, o projeto não acha nenhum arquivo.

**Por que importa:** A regra da skill é "stubs devem compilar se copiados", e o item do checklist §8 ("Criar `tests/` (5.17) e rodar `dotnet run -c Release`: 72 verificações") falha no primeiro passo. O `/code-mod` perderia tempo achando o motivo, ou pior, seguiria sem os testes.

**Sugestão:** No `Tests.csproj` da §5.17, trocar o prefixo de cada `Compile Include` de `../` para `../modded/Client/` (por exemplo, `../modded/Client/Core/Sys.cs`, `../modded/Client/Output/FileSink.cs`), e acrescentar a linha de `Window.cs`/`FrameRing`, `LineBuilder` e do tipo de contagem se o PA-02-04 for aceito. Refazer a verificação: copiar os arquivos 5.1 a 5.19 para uma pasta com o layout `mods/TRL-BotMeter/{modded/Client,tests}` e rodar `dotnet run -c Release` na pasta `tests`, antes de marcar o ponto como resolvido.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** `Tests.csproj` passou a usar os caminhos `../modded/Client/...` (5.17). Verificado copiando os arquivos para um layout `mods/TRL-BotMeter/{modded/Client,tests}` e rodando `dotnet run -c Release` nele: 102 verificações, 0 falhas.

---

### PA-02-02 · B — Edge case · 🟡 Importante

**✅ Resolvido em 2026-10-30 — O mapa pode estar vazio quando a sessão abre, e o pico não leva o mapa**

**Problema:** (1) O `TryBegin` lê o mapa com `string map = gw.LocationId ?? "";` (spec:963) no primeiro frame em que o mundo existe, e a spec parte da premissa de que isso acontece **durante o carregamento** (§7, TODO do momento do `GameWorld`). Mas o `LocationId` só é atribuído tarde: no jogo online em `NetworkGame-1.cs:551`, depois de `await ...LoadBundlesAndCreatePools` (`:536`); no jogo local em `BaseLocalGame-1.cs:574`, dentro de `method_4` (a ordem em relação ao carregamento das bundles, `:963`, não foi provada). Se a premissa da spec vale, o cabeçalho sai com `"map":""`, o nome do arquivo sem mapa (`raid_<data>__<inst>.jsonl`), e a `Continuation` compara `"map":""` com `"map":""`. (2) A spec funcional pede que o evento de pico traga "duração, sistema dominante, número de bots, **mapa**" (comportamento 6 e critério de aceite 4), mas a linha `k:"s"` (spec:1234) não tem o campo do mapa; ele só existe no cabeçalho.

**Por que importa:** O mapa é a chave para agrupar os arquivos do piloto de amigos e cruzar host e convidados. Um lote de arquivos com mapa vazio inutiliza metade da análise, e ninguém percebe até abrir os arquivos.

**Sugestão:**
1. Guardar `_map` na sessão. A cada censo de 1 s (e no `OnGameStarted`), se `_map` está vazio e `_world.LocationId` não está, preencher `_map` e gravar uma linha `{"k":"m","t":<s>,"map":"<id>"}` uma única vez.
2. O nome do arquivo usa o mapa quando já é conhecido, e `unk` quando não é (`raid_<data>_unk_<inst>.jsonl`); o mapa deixa de ser parte da identidade do arquivo.
3. `Continuation.TryFind` lê o mapa do cabeçalho **ou** da linha `m`, procurando nas 5 primeiras linhas do arquivo (hoje só lê a primeira linha); acrescentar um teste em 5.17 com o mapa na linha `m`.
4. Acrescentar `"map":"..."` à linha de pico (`k:"s"`), com o `_map` atual (cerca de 20 bytes por pico).
5. Registrar na §7 que o ponto de atribuição do `LocationId` foi lido, e acrescentar ao checklist §8: "o cabeçalho de uma raid offline e a de um cliente do FIKA têm o mapa, ou a linha `m` o traz na primeira janela".

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** A `Session` guarda `_map`, grava a linha `m` quando o mapa aparece (censo de 1 s, `OnGameStarted` e fim) e o pico passou a levar `map`; o nome do arquivo usa o mapa ou `unk`; a `Continuation` lê o mapa do cabeçalho ou da linha `m` (nas 5 primeiras linhas) e só compara quando os dois lados o conhecem (5.9, 5.9b e 5.9c). 5 verificações novas da `Continuation`. §1, §2, §7 e checklist §8 atualizados; spec funcional ajustada.

---

### PA-02-03 · A — Gap · 🟡 Importante

**✅ Resolvido em 2026-10-30 — Servidor do FIKA com lista de mods: o medidor precisa estar na lista e todos precisam ter a mesma DLL**

**Problema:** O objetivo do item é distribuir o medidor a amigos que jogam em um servidor com FIKA. No início, cada cliente do FIKA envia ao servidor o GUID e o CRC32 do arquivo de cada plugin carregado (`FikaModHandler.VerifyMods`, `FikaModHandler.cs:39-67`). No servidor (`ClientService.cs:82-117`): se a configuração do cliente tem alguma lista `required` ou `optional` (`client.mods.required` e `client.mods.optional` na configuração do servidor do FIKA, `FikaConfigClient.cs:68-74`), todo plugin que **não** está em `required` ou `optional` volta como `Forbidden`, e um plugin cuja DLL tem hash diferente do registrado pelo primeiro cliente volta como `HashMismatch`. O cliente então mostra a tela "INSTALLATION ERROR" com só o botão de sair (`FikaModHandler.cs:99-140`), inclusive para `HashMismatch`. Sem nenhuma lista configurada, tudo é permitido. A §7 não menciona isso, e o `com.trl.botmeter` e as versões futuras do medidor entram nessa conta.

**Por que importa:** Num servidor com lista, o medidor impede os amigos de entrar (eles saem do jogo na tela de erro), ou, depois de uma atualização do medidor, quem ainda tem a versão antiga é barrado. Para o piloto, isso é a diferença entre dar certo e ninguém conseguir jogar.

**Sugestão:** Acrescentar à §7 um risco "Distribuição com FIKA" e, no `README.md` do mod (seção de instalação, escrita no `/code-mod`):
- Se o servidor usa lista de mods, o dono precisa pôr `com.trl.botmeter` em `client.mods.optional` (ou `required`) da configuração do FIKA, antes de distribuir.
- Todos os amigos têm de usar exatamente o mesmo arquivo `TRL-BotMeter.dll` (o hash é do arquivo); uma nova versão exige trocar para todos ao mesmo tempo.
- O headless também carrega o medidor e conta como cliente na validação.
Registrar também, no checklist §8: "FIKA com lista de mods ligada: o cliente entra com o medidor na lista `optional` e é barrado sem ele". Não é preciso mudar o código.

**Decisão:**
- `[ ]` Pendente
- `[ ]` Aceitar sugestão
- `[x]` Caminho alternativo: sem lista `optional` (instalação manual em poucos jogadores); só conferir a lista do servidor e anotar no README

**Resolução:** Aceito com mudança, a pedido do usuário: o medidor é instalado à mão em poucos jogadores, então nenhuma lista `optional` é exigida. Conferido na configuração do servidor de teste (`fika.jsonc`) que `client.mods.required` e `optional` estão vazios: o FIKA não valida plugin ali. Risco 11 da §7 e item no checklist §8 (conferir a lista antes de usar em outro servidor); a nota para o README fica para o `/code-mod`.

---

### PA-02-04 · A — Gap · 🟡 Importante

**✅ Resolvido em 2026-10-30 — O formato do arquivo (cabeçalho, janela, pico) não tem nenhum teste de JSON válido**

**Problema:** Os 72 testes cobrem as partes puras, mas nenhum confere que as linhas que o medidor grava são JSON válido. `Window.Write`, `FrameRing.Dump` e o cabeçalho montam o JSON à mão (`Raw`, `Ch`, `Int`, `Ms`). `Window.cs` não entra no `Tests.csproj` porque depende de `BotCensus.Counts`, um tipo aninhado de uma classe que usa tipos do jogo; o cabeçalho e as linhas `s`, `own`, `r` e `e` estão na `Session` (Unity).

**Por que importa:** Uma vírgula a mais ou a menos numa linha só aparece quando alguém abre o arquivo no jogo, depois da raid, e nesse caso todo arquivo do piloto sai ilegível para a ferramenta de agregação. É o produto inteiro do mod.

**Sugestão:**
1. Mover `BotCensus.Counts` para um arquivo próprio, `Core/BotCounts.cs` (struct sem dependência do jogo), e usar `BotCounts` em `BotCensus` e em `Window.AddBots`. Com isso `Window.cs`, `FrameRing` e `LineBuilder` entram no `Tests.csproj`.
2. Em `tests/Program.cs`, validar com `System.Text.Json.JsonDocument.Parse` (o projeto de teste é net9.0): uma linha de janela com e sem bots, com valores `NaN` e muito grandes, nas três fases; um `FrameRing.Dump` cheio e vazio; conferir as chaves principais (`k`, `ph`, `frame`, `bots`, `sys`, `meter`).
3. Extrair o texto do cabeçalho e das linhas `s`, `own`, `r` e `e` para um `LineWriters` estático que receba dados simples (strings e números), sem Unity, e testar da mesma forma. A `Session` só preenche os dados.
4. Acrescentar à spec, depois dos stubs, um exemplo real de cada tipo de linha (`h`, `w`, `s`, `own`, `m`, `r`, `e`) gerado pelo teste, para a ferramenta de agregação (outro item) ter o formato fixado.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** `BotCensus.Counts` virou `BotCounts` (arquivo próprio) e o texto do cabeçalho e das linhas `own`, `m`, `r`, `s` e `e` foi para `LineWriters`; `Window.cs` e `LineWriters.cs` entram no `Tests.csproj`. 25 verificações novas validam cada tipo de linha com `System.Text.Json` (as três fases, NaN e infinito, caixa-preta cheia e vazia, estouro do buffer, texto com aspas, barra e caractere fora do ASCII). Exemplo de cada linha na §6, gerado pelo teste.

---

### PA-02-05 · B — Edge case · 🟢 Menor

**✅ Resolvido em 2026-10-30 — Colisão de nome, descarte do arquivo e o interruptor do F12**

**Problema:**
1. `NewName` tem resolução de 1 segundo (`yyyyMMdd_HHmmss`) e o arquivo é aberto com `FileMode.CreateNew` (spec:987, 1016 e 1752). Se o medidor for desligado e religado no F12 dentro do mesmo segundo, ou duas instâncias do jogo na mesma pasta abrirem a raid juntas, o segundo `new FileSink` lança `IOException`; no `TryBegin` isso cai no `catch` geral, que liga `SelfDisabled` até reiniciar o jogo.
2. `DiscardIfEmpty` apaga o arquivo de uma sessão que terminou na fase `c`. Se o `GameWorld.OnGameStarted` nunca disparar em algum modo (por exemplo, no headless, não verificado), uma raid de menos de 10 min perde todos os dados.
3. Desligar `Enable Meter` no F12 não remove os ganchos do Harmony: o jogo continua pagando o trampolim de cada chamada (cerca de 100 ns, estimado) até reiniciar. O tooltip da §3 diz só "Desligar fecha o arquivo da raid atual".

**Por que importa:** Os três são raros, mas o 1 desliga o medidor sem aviso, o 2 pode perder dados e o 3 contradiz a expectativa de "desligado = sem custo".

**Sugestão:**
1. Nome com milissegundos ou contador (`..._HHmmss_fff`) e, em caso de `IOException` no `CreateNew`, uma segunda tentativa com sufixo `_2`; só então desistir.
2. Descartar só se a sessão ficou na fase `c` **e** durou menos de 120 s; acima disso, manter o arquivo (as janelas de carregamento têm valor).
3. Acrescentar ao tooltip de `Enable Meter` (§3 e `MeterConfig`): "Desligar não remove os ganchos: para custo zero, reinicie o jogo." e repetir em `PROPRIEDADES.md`.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** (1) nome do arquivo com milissegundos e sufixo `_2`, `_3`... em caso de colisão (`OpenNew`); (2) `DiscardIfEmpty` só descarta a sessão que ficou no carregamento por menos de 120 s ou que ficou sem nenhuma janela nem pico; (3) o tooltip de `Enable Meter` avisa que desligar não remove os ganchos (5.3 e §3). O `PROPRIEDADES.md` leva o mesmo texto no `/code-mod`.

