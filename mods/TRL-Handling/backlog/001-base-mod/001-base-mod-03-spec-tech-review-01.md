# 001 — Base do mod · Review Técnica 01

**Mod:** TRL-Handling
**Spec técnica revisada:** [001-base-mod-02-spec-tech.md](001-base-mod-02-spec-tech.md)
**Data:** 2026-12-14

> Análise crítica da spec técnica. Cada ponto recebe um ID `PA-01-MM`. Resolver até zerar bloqueadores antes de `/code-mod`.

Revisão feita por um subagente independente, que não escreveu a spec. Ele leu o jogo decompilado, o FIKA (plugin, servidor e headless) e o `SPT.Reflection.dll` decompilado. O Claude conferiu por amostra os pontos de maior impacto: a lista branca do FIKA (`references/fika-server/FikaServer/Services/ClientService.cs:23-37, 86-126`), o bloqueio por hash (`references/fika-plugin/Fika.Core/Main/Utils/FikaModHandler.cs:76-100`) e a ordem do fim da raid (`EFT/TarkovApplication.cs:3076-3078`). Memória do mod: não existe.

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 19 · Total: 19
>
> Os pontos PA-01-02 a PA-01-19 são técnicos; o Claude aceitou as sugestões e as aplicou na spec técnica em 2026-12-14 (o Guilherme pode contestar qualquer um). O PA-01-01 é decisão do Guilherme.

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| PA-01-01 | A/C | 🔴 | Lista de mods obrigatórios do FIKA vira lista branca de todos os mods | ✅ Resolvido em 2026-12-14 |
| PA-01-02 | C | 🔴 | Guia: Stance 0 do StancesAndMobility ainda limita a velocidade a 80% | ✅ Resolvido em 2026-12-14 |
| PA-01-03 | A | 🟡 | Guia: partes de arma com chave no F12 que ficaram de fora | ✅ Resolvido em 2026-12-14 |
| PA-01-04 | C | 🟡 | `OnDestroy` roda depois de o mundo descartar os jogadores; no hideout nem roda | ✅ Resolvido em 2026-12-14 |
| PA-01-05 | A | 🟡 | Jogador local já existe no início da sessão: fechar o TODO | ✅ Resolvido em 2026-12-14 |
| PA-01-06 | B | 🟡 | Headless: `isBatchMode` não é prova | ✅ Resolvido em 2026-12-14 |
| PA-01-07 | C | 🟡 | ID do Harmony = nome curto da classe: `Disable` pode remover patch de outro mod | ✅ Resolvido em 2026-12-14 |
| PA-01-08 | A | 🟡 | Critério "config com defeito deixa o mod inerte" sem jeito de testar | ✅ Resolvido em 2026-12-14 |
| PA-01-09 | A | 🟡 | `/compile-mod` só faz Release | ✅ Resolvido em 2026-12-14 |
| PA-01-10 | C | 🟡 | `Feature.SetActive`: falha permanente demais e prefix órfão | ✅ Resolvido em 2026-12-14 |
| PA-01-11 | C | 🟢 | `GClass2301` está na tabela 4.1 | ✅ Resolvido em 2026-12-14 |
| PA-01-12 | C | 🟢 | O pré-carregamento não cria o mundo do hideout | ✅ Resolvido em 2026-12-14 |
| PA-01-13 | A | 🟢 | Listas de chamadores e overrides incompletas | ✅ Resolvido em 2026-12-14 |
| PA-01-14 | B | 🟢 | Usar o mundo do próprio controle do hideout | ✅ Resolvido em 2026-12-14 |
| PA-01-15 | A | 🟢 | Contrato para "não roda no hideout" e "jogador morto" | ✅ Resolvido em 2026-12-14 |
| PA-01-16 | C | 🟢 | Cronômetro mede a si mesmo, divide quadros e guarda média velha | ✅ Resolvido em 2026-12-14 |
| PA-01-17 | C | 🟢 | Guia: linhas deslocadas; waypoint em outro lugar; custo continua | ✅ Resolvido em 2026-12-14 |
| PA-01-18 | C | 🟢 | `.csproj` sem `<Nullable>` | ✅ Resolvido em 2026-12-14 |
| PA-01-19 | B | 🟢 | Roteiro sem transição entre raids do FIKA e sem espectador | ✅ Resolvido em 2026-12-14 |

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

### PA-01-01 · A/C — Gap e erro de lógica · 🔴 Bloqueador · ✅ Resolvido em 2026-12-14

**Lista de mods obrigatórios do FIKA vira lista branca de todos os mods**

**Problema:** a spec (§7) diz que o mod entra em `config.Client.Mods.Required` do servidor FIKA. Ao preencher essa lista (ou a `Optional`), o servidor passa a **recusar todo mod de cliente que não esteja numa das duas** (`ClientService.cs:23-37` liga a checagem; `:113-118` marca como proibido o que não está listado). Sem lista nenhuma, todos os mods passam (`:86-89`). Além disso, o hash de cada DLL é comparado com o do primeiro cliente que conectou (`:120-126`), e divergência também é erro de instalação (`FikaModHandler.cs:76-80`). A recusa acontece **no boot do jogo**, com a tela de erro de instalação, e o jogo fecha (`FikaModHandler.cs:98-100`). A memória do projeto registra que o servidor de teste não tem lista de mods.

**Por que importa:** pôr o TRL-Handling em `Required` obriga quem hospeda a listar **todos** os outros mods de cliente do grupo (inclusive os do headless), e todos precisam da DLL idêntica, byte a byte. A build de desenvolvimento tem hash diferente da publicada. O critério da spec funcional ("recusado ao entrar na raid") está errado: a recusa é no boot.

**Sugestão:** decisão do Guilherme entre:
- (a) **usar a lista do FIKA**: o host lista em `Required` os mods que o grupo exige e em `Optional` os demais de cliente; todos usam as mesmas DLLs (o launcher do TRL já distribui). Reescrever o critério para "recusado no boot";
- (b) **não usar a lista do FIKA**: o mod é obrigatório por combinação do grupo. A partir do H-007, quando houver pacote, um aperto de mão do Handling avisa (sem derrubar) quem estiver sem o mod. Fica o risco de erro no host se alguém entrar sem o mod.

Recomendo **(a)**: o grupo já recebe os mods pelo launcher do TRL, então a lista e as DLLs idênticas já são o caso normal, e a proteção é completa. A mesma decisão vale para o TRL-Mobility (D10 dele).

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão (Guilherme, 22:02 de 14/12/2026: "Vamos usar a lista")
- `[ ]` Caminho alternativo: _________________

### PA-01-02 · C — Erro de lógica · 🔴 Bloqueador

**Guia: Stance 0 do StancesAndMobility ainda limita a velocidade a 80%**

**Problema:** o guia da §7 desliga só as Stances 1 a 3, as teclas e a roda do mouse. Na Stance 0 "Vanilla" o StancesAndMobility limita a velocidade a 80% (`mods/TRL-StancesAndMobility/modded/Plugin.cs:54`, `:1847-1856`; `StanceManager.cs:1300-1305`).

**Por que importa:** o critério "igual ao jogo sem ele" falha.

**Sugestão:** acrescentar ao guia `Stance 0 Modifies Movement Speed` = false, na seção da Stance 0. Esse limite passa ao Handling no H-026.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

### PA-01-03 · A — Gap · 🟡 Importante

**Guia: partes de arma com chave no F12 que ficaram de fora**

**Problema:** faltam `Enable Passive Mount` (`Plugin.cs:1065-1071`), `Enable Magazine Check Delay` (`:477-483`), `Enable Manual Chambering` (`:318-324`) e `Straighten Weapon On Canted Sights` (`:654`). A stamina na Stance 0 (multiplicador 0,5) continua alterada.

**Sugestão:** listar cada uma com o valor que a desliga e a parte do Handling que a substitui; escrever que a stamina continua alterada até o H-025.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

### PA-01-04 · C — Erro de lógica · 🟡 Importante

**`OnDestroy` roda depois de o mundo descartar os jogadores; no hideout nem roda**

**Problema:** na raid, o fim chama `method_51` (`TarkovApplication.cs:3076-3078`), que descarta os recursos em ordem: primeiro `GameWorld.Dispose()`, que descarta os jogadores (`GameWorld.cs:2179-2190`), e só depois `Destroy(gameObject)` (`TarkovApplication.cs:2739`); o `OnDestroy` vem no fim do quadro. No hideout, `UnloadHideout` só chama `Dispose` (`:309-313`, `:434`).

**Por que importa:** recursos futuros desligariam com o jogador já descartado.

**Sugestão:** prefix em `GameWorld.Dispose` (virtual; os overrides do FIKA chamam a base: `FikaClientGameWorld.cs:121-123`, `FikaHostGameWorld.cs:109-111`) como fim principal, com o mesmo filtro por referência; manter `OnDestroy` como reserva. Corrigir a §2.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

### PA-01-05 · A — Gap · 🟡 Importante

**Jogador local já existe no início da sessão: fechar o TODO**

**Problema:** o TODO da §2 e o "gap conhecido" da §7 supõem que o jogador possa surgir depois. Pela leitura: solo, `localGame.method_4` termina antes de `OnGameStarted` (`TarkovApplication.cs:3061-3066`); FIKA, `CreateLocalPlayer` (`CoopGame.cs:350`) roda antes (`TarkovApplication_LocalGameCreator_Patch.cs:216-220`), também na reconexão (`:345-348`); hideout, `MainPlayer` é gravado (`GameWorld.cs:2275-2277`) antes de `method_10` (`TarkovApplication.cs:184-213`); headless não cria jogador local (`HeadlessGame.cs:271-330`).

**Sugestão:** trocar o TODO por essa evidência, remover a proposta de `OnPersonAdd`, manter a tolerância a `null` e a conferência em jogo no roteiro.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

### PA-01-06 · B — Edge case · 🟡 Importante

**Headless: `isBatchMode` não é prova**

**Problema:** nada nas referências mostra que o headless roda em batch mode (HIPÓTESE).

**Sugestão:** somar `Chainloader.PluginInfos.ContainsKey("com.fika.headless")` (GUID em `mods/FIKA/modded/Fika-Headless/.../FikaHeadlessPlugin.cs:45`), sem depender do Fika.Core.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

### PA-01-07 · C — Erro de lógica · 🟡 Importante

**ID do Harmony = nome curto da classe**

**Problema:** no `SPT.Reflection` decompilado, `ModulePatch` cria `new Harmony(name ?? GetType().Name)` e `Disable()` remove todos os patches do alvo com esse ID. Duas classes de mesmo nome em mods diferentes (o TRL-Mobility vai copiar esta forma) no mesmo alvo: o `Disable` de uma remove a outra.

**Sugestão:** classe base `HandlingPatch : ModulePatch` com `base("com.trl.handling." + GetType().Name)`.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

### PA-01-08 · A — Gap · 🟡 Importante

**Critério "config com defeito deixa o mod inerte" sem jeito de testar**

**Sugestão:** na build de desenvolvimento, um arquivo-sinal `fail-config.flag` ao lado da DLL faz o `HandlingConfig` registrar uma chave com `=`; documentar no roteiro.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

### PA-01-09 · A — Gap · 🟡 Importante

**`/compile-mod` só faz Release**

**Problema:** `.claude/commands/compile-mod.md:87` só compila `-c Release`.

**Sugestão:** build de desenvolvimento por `dotnet build -c Debug -o mods/TRL-Handling/builds/debug/`; ela é só para o Guilherme testar sozinho, nunca para amigos ou headless (hash diferente, PA-01-01).

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

### PA-01-10 · C — Erro de lógica · 🟡 Importante

**`Feature.SetActive`: falha permanente demais e prefix órfão**

**Problema:** `_broken` vale até reiniciar, inclusive em falha no `OnDisable`; a mensagem diz sempre "ao ligar". Se o `Enable` falha no meio, `IsActive` fica false e o patch aplicado fica sem dono.

**Sugestão:** no `catch`, chamar `Disable()` sempre; mensagens separadas para ligar e desligar; `_broken` permanente só quando o alvo não existe; falha do `OnEnable` zera no fim da sessão.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

### PA-01-11 · C — Erro de lógica · 🟢 Menor

**`GClass2301` está na tabela 4.1** (`docs/files-from-4.1/consolidated-mappings.txt:4022`, `HideoutController`). **Sugestão:** corrigir o texto.

**Decisão:** `[ ]` Pendente · `[x]` Aceitar sugestão · `[ ]` Caminho alternativo

### PA-01-12 · C — Erro de lógica · 🟢 Menor

**O pré-carregamento não cria o mundo do hideout** (só cenas e bundles, `TarkovApplication.cs:247-263`, `:2044`; o mundo nasce em `method_3`). **Sugestão:** corrigir a frase.

**Decisão:** `[ ]` Pendente · `[x]` Aceitar sugestão · `[ ]` Caminho alternativo

### PA-01-13 · A — Gap · 🟢 Menor

**Listas incompletas:** chamadores de `UnloadHideout` também em `TarkovApplication.cs:973`, `:1643`, `:2299` e `MainMenuControllerClass.cs:1006-1007`; segundo override de `OnDestroy` em `ClientNetworkGameWorld.cs:61-65` (chama a base). **Sugestão:** completar.

**Decisão:** `[ ]` Pendente · `[x]` Aceitar sugestão · `[ ]` Caminho alternativo

### PA-01-14 · B — Edge case · 🟢 Menor

**Usar o mundo do próprio controle do hideout:** o campo `GameWorld_0` (`TarkovApplication.cs:165`, `:469`) em vez do singleton global. **Sugestão:** `__instance.GameWorld_0` no postfix (por injeção de campo do Harmony).

**Decisão:** `[ ]` Pendente · `[x]` Aceitar sugestão · `[ ]` Caminho alternativo

### PA-01-15 · A — Gap · 🟢 Menor

**Contrato para "não roda no hideout" e "jogador morto"** (corner cases da spec funcional). **Sugestão:** `virtual bool AllowedIn(SessionKind)` na `Feature` e `HandlingSession.IsLocalAlive`.

**Decisão:** `[ ]` Pendente · `[x]` Aceitar sugestão · `[ ]` Caminho alternativo

### PA-01-16 · C — Erro de lógica · 🟢 Menor

**Cronômetro:** o overlay ocupa uma linha que sempre mostra 0; fechar o quadro em `LateUpdate` divide o trabalho de recursos que rodam depois dele; religar mostra média velha. **Sugestão:** o overlay não se registra; `Reset` ao ligar; fechar o quadro numa corrotina com `WaitForEndOfFrame` em cache; `useGUILayout = false`.

**Decisão:** `[ ]` Pendente · `[x]` Aceitar sugestão · `[ ]` Caminho alternativo

### PA-01-17 · C — Erro de lógica · 🟢 Menor

**Guia:** as linhas citadas estão de 1 a 3 abaixo do nome da chave; o waypoint é por postura (`Plugin.cs:1863-1876`) e não age sem as Stances 1 a 3; o postfix de pose do StancesAndMobility continua rodando por quadro (`ApplyComplexRotationPatch.cs:198-218`), mas escreve a mesma pose do jogo (`:343-396` × `ProceduralWeaponAnimation.cs:1774-1775`). **Sugestão:** corrigir as linhas e escrever no guia que ele anula o comportamento, não o custo.

**Decisão:** `[ ]` Pendente · `[x]` Aceitar sugestão · `[ ]` Caminho alternativo

### PA-01-18 · C — Erro de lógica · 🟢 Menor

**`.csproj` sem `<Nullable>`:** os stubs usam `?`. **Sugestão:** `<Nullable>enable</Nullable>`; `UnityEngine.Object.Destroy` explícito.

**Decisão:** `[ ]` Pendente · `[x]` Aceitar sugestão · `[ ]` Caminho alternativo

### PA-01-19 · B — Edge case · 🟢 Menor

**Roteiro:** faltam a transição entre raids do FIKA (novo `OnGameStarted` após `method_52`) e a entrada como espectador (`TarkovApplication_LocalGameCreator_Patch.cs:223-226`, `:269-291`). O código já cobre. **Sugestão:** acrescentar ao roteiro.

**Decisão:** `[ ]` Pendente · `[x]` Aceitar sugestão · `[ ]` Caminho alternativo
