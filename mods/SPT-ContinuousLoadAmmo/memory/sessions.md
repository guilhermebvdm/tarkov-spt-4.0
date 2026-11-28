# SPT-ContinuousLoadAmmo — Memória de Sessões

## Snapshot Delta
- **Versão:** 1.2.2 no código de `modded-V2` (SPT 4.0 / EFT 0.16.9). DLL **1.2.2** compilada em `builds/client/` (68608 bytes, 2026-11-13, não instalada); a 1.2.1 anterior tinha 68096 bytes.
- **Estado:** fork `modded-V2` com o item 001 (otimizações/estabilidade, 1.2.0) + **1.2.1** (`StopLoadingOnHandsChange` só ignora as trocas de mãos do próprio LoadAmmoAnim — comer/curar/granada cancelam a carga mesmo com a animação "ativa") + **1.2.2** (item 002: `IsAtReachablePlace` sempre termina; caixa do mapa/item solto = fora de alcance, sem congelar). Ver Sessão 7.
- **Pendências:** ver bloco abaixo.

## Pendências

- [P-6.1] (aberta 2026-10-28) 🟡 Item 001 em andamento — aguardando teste in-raid e aprovação explícita do usuário (regra mandatória: não fechar sem validação). _(ID retroativo; bullet legado.)_
- [P-7.1] (aberta 2026-11-13) 🟡 Validar **1.2.1 e 1.2.2** in-raid (AP-06): caixa militar — descarregar e carregar mag; regressão no inventário próprio e em corpo; `Reachable Places Only` ligado/desligado; convidado no FIKA; comer com a animação de carga rodando e voltar a carregar. Conferir no `LogOutput.log` a linha "reached its owner root" (prova do mecanismo) e a **ausência** de "exceeded 32 steps".
- [P-7.2] (aberta 2026-11-13) 🟡 **Instalar** a 1.2.2 para teste — compilada em `builds/client/ContinuousLoadAmmo.dll` (**68608 bytes**, 2026-11-13 21:35; cópia arquivada `ContinuousLoadAmmo-261113-2135.dll`), **não instalada**. Usuário copia manualmente e instala junto do LoadAmmoAnim 1.8.19 (o conserto da troca de mãos tem uma metade em cada mod).
- [P-7.3] (aberta 2026-11-13) 🟡 `modded-V2/` inteiro **não está no git** (`?? modded-V2/`): sem histórico/diff do 001 nem do 002. Commit é decisão do usuário (sugestão: commit do fork 1.2.0 e depois o fix 1.2.2, separados).
- [P-7.4] (aberta 2026-11-13) 🟢 `mod.json` declara 1.1.16 enquanto o plugin V2 está em 1.2.2 — divergência não tocada (fora do portão de versão do `/compile-mod`).
- [P-7.5] (aberta 2026-11-13) 🟢 Ramos mortos em `IsAtReachablePlace`: `container is IAmmoContainer` e `container is SearchableItemItemClass` nunca são verdadeiros; "só contêiner pesquisado" não é aplicado. Promover a item de backlog se o usuário quiser que valha.

---

## 2026-11-13 21:30 (GMT-3) — Sessão 7: Estado preso após troca de mãos (1.2.1) e freeze em caixa do mapa (item 002, 1.2.2)

**Tema central:** dois defeitos no V2 — (a) comer/curar com a carga rodando deixava a animação do LoadAmmoAnim sem voltar; (b) congelamento total ao carregar/descarregar mag dentro de caixa do mapa.

**Decisões-chave:**
- [1.2.1] `StopLoadingOnHandsChange` ([LoadAmmoController.cs](../modded-V2/Controllers/LoadAmmoController.cs)) agora ignora só o controlador do LoadAmmoAnim (ou a arma voltando enquanto ele está ativo); qualquer outro controlador cancela a carga — antes, `IsLoadAmmoAnimActiveOrPending` verdadeiro (flag presa no LAA) fazia o CLA ignorar a troca e a carga seguia durante o "comer". Par no LAA: patch `ClaStopOnHandsChangePatch` com o mesmo critério (LAA 1.8.19, ver memória do LoadAmmoAnim — **não gravada ainda**). DLL 68096 bytes, não instalada.
- [1.2.2 / item 002] `IsAtReachablePlace(Item)` reescrito: para em `container is IItemOwner` (raiz `OwnerItself`), em `ParentItem` nulo/igual ao atual, e no teto de 32 passos (aviso único por sessão); lê `CurrentAddress` em vez de `Parent`; uma linha de confirmação por raid. Por quê: a subida "O(1)" da Sessão 6 só saía pelo ramo `Slot`; sem `Slot` (caixa do mapa/item solto) `TraderControllerClass.ParentItem` devolve a própria raiz e o laço nunca termina ([TraderControllerClass.cs:410](../../../references/eft-decompiled/Assembly-CSharp/TraderControllerClass.cs#L410), [GClass3390.cs:12-16](../../../references/eft-decompiled/Assembly-CSharp/GClass3390.cs#L12-L16)). O EFT termina as próprias subidas pelo tipo do endereço ([GClass3380.cs:416,429](../../../references/eft-decompiled/Assembly-CSharp/GClass3380.cs#L416)). Artefatos em `backlog/002-freeze-mag-caixa-mapa/` (01–05).
- Sem build de verificação do teto (dívida aceita, CR-01-04): build final direto como 1.2.2.
- `V1 (modded/)` e `original/` **não** têm o defeito (`GetReachableItems` + `Contains`); `UIFixes` só patcheia o `IsAtReachablePlace` vanilla; `LoadAmmoAnim`, `Stances` e `TRL-Fixes` não copiam o código — nada alterado fora do CLA.

**Lições / hipóteses descartadas:**
- **Laço de subida por `Parent`/`ParentItem` precisa tratar a raiz `OwnerItself`:** `ParentItem` de um `IItemOwner` devolve o próprio item raiz — sem condição de parada por tipo de endereço, o laço não termina. A "otimização O(1) sem recursão" da Sessão 6 (decisão 6) trocou uma varredura por um laço sem prova de término. Ref: item 002 §1.
- **`Item.Parent` lança, não devolve `null`** ([Item.cs:481](../../../references/eft-decompiled/Assembly-CSharp/EFT.InventoryLogic/Item.cs#L481)) — `while (x.Parent != null)` é armadilha; usar `CurrentAddress`.
- **`Examined(item)` ≠ "pesquisado":** é "template na enciclopédia do jogador" ([Profile.cs:977-988](../../../references/eft-decompiled/Assembly-CSharp/EFT/Profile.cs#L977-L988)). A spec funcional afirmava que caixa não pesquisada era "fora de alcance como hoje" — falso: pesquisada ou não, ambas travavam (PA-01-01).
- Suspeitos descartados pelo investigador do travamento: `UIFixes` (`ReloadInPlacePatches`) e `LoadAmmoAnim` — lidos, sem laço.
- Evidência do freeze: 2× "Application Hang" do EscapeFromTarkov.exe (20:34 e 20:41 de 2026-11-13) e logs terminando sem exceção — coerente com laço infinito na thread principal; **causa confirmada só por leitura**, daí a linha de log como prova de mecanismo no teste.

**Atividade cronológica:**
1. Confirmação da hipótese relendo as classes do EFT e o código do V2 (4 elos) — confirmada.
2. `/add-backlog-item` 002 → `/create-spec` → `/review-spec` → `/create-technical-spec` → `/review-technical-spec` 01 (0 🔴, 5 pontos resolvidos) → `/code-mod` → `/code-review` 01 (0 🔴; 5 achados) → decisões aplicadas (CR-01-01 e 03 em código; 02/04/05 registrados).
3. Bump 1.2.1 → 1.2.2 em `ContinuousLoadAmmo.cs` e `.csproj`. **Nada compilado nem instalado** nesta fase.

**Pendências abertas nesta sessão:** P-7.1 a P-7.5 (ver topo).

**Cross-refs:**
- Item 001 (Sessão 6) introduziu o laço corrigido aqui — P-6.1 segue aberta e deve ser validada junto de P-7.1.
- Trabalho paralelo no mesmo chat em outros mods (sem memória gravada ainda): `LoadAmmoAnim` 1.8.19 (flag `IsOurAnimation` presa após troca de mãos), itens `TRL-StancesAndMobility/backlog/026` e `UIFixes/backlog/006` em fase de spec.

---

## 2026-10-28 22:15 (GMT-3) — Sessão 6: Diagnóstico IL, Criação do Fork modded-V2 e Refatoração Arquitetural (v1.1.16 → v1.2.0)

**Tema central:** Auditoria profunda do mod via `il-index` (EFT 0.16.9 / Assembly-CSharp), criação do fork isolado `modded-V2`, estruturação formal do backlog e implementação de pacote de otimizações de performance e resiliência.

**Decisões-chave:**
1. **Auditoria com `il-index`:** A ferramenta mapeou 225 métodos, 1.203 chamadas e confirmou 0 vazamentos em listeners de eventos (`added but never removed: 0`). Revelou gargalo crítico de CPU/GC em `IsLoadAmmoAnimActiveOrPending`, vulnerabilidade a soft-lock em `ScreensPatches._toSkip` e patches assíncronos desprotegidos.
2. **Criação do Fork `modded-V2`:** Todo o desenvolvimento foi isolado em `mods/SPT-ContinuousLoadAmmo/modded-V2/`, mantendo `modded/` intocado como referência.
3. **Resolução de Gargalo de Reflexão:** Criado lazy-caching estático via `Delegate.CreateDelegate(typeof(Func<bool>), anyMethod)` para `Manimal.LoadAmmoAnim.Patches.LoadAmmoAnimState.AnyIsOurAnimation()`, rodando a varredura de assemblies uma única vez.
4. **Proteção contra Soft-Lock em Abas de Inventário:** `_toSkip` substituído por contador de profundidade com `ScreensPatches.Reset()` integrado a `InventoryScreenClosePatch.Prefix`.
5. **Resiliência em Patches Assíncronos:** Inclusão de `try/catch/finally` em `LoadMagazineStartPatch` e `UnloadMagazineStartPatch`, garantindo que `OnLoadingEnd` sempre normalize a mobilidade do jogador.
6. **Otimização $O(1)$ de Acessibilidade:** `IsAtReachablePlace` agora sobe a cadeia de contêineres até o `Slot` raiz do equipamento local (`slot.ParentItem == equipment`), eliminando recursão e coleções intermediárias.
7. **Bump SemVer e Isolamento de Build:** Versão elevada para `1.2.0` no `.csproj` e `ContinuousLoadAmmo.cs`. Compilação Release final em `modded-V2/bin/Release/` com 0 erros e 0 avisos.

---

## 2026-09-08 03:01 (GMT-3) — Sessão 5: Dois bugs reais no Quick Load fora do inventário (v1.1.13 → v1.1.15)

**Tema central:** Usuário reportou que o atalho de Quick Load (tecla remapeada de K para H) falhava com `Comfort.Common.FailedResult` no console, enquanto o drag-and-drop manual de munição funcionava normalmente.

**Decisões-chave:**
- **Diagnóstico via decompiled source, não suposição:** traçamos a chamada real de `PlayerInventoryController.LoadMagazine` no jogo (`references/eft-decompiled/Assembly-CSharp/EFT/Player.cs:1250`) em vez de tentar fixes especulativos.
- **Logging melhorado primeiro:** `result.ToString()` numa falha só retornava o nome do tipo, sem detalhe. Criado `DescribeFailure()` ([LoadAmmoController.cs](../modded/Controllers/LoadAmmoController.cs)) que faz cast para `FailedResult` e expõe `.Error` — foi isso que revelou a causa real do bug #2 depois que o fix do bug #1 não resolveu o sintoma completo.
- **Bug #1 — carregador instalado em arma:** `GetMagazineForAmmo()` não excluía carregadores já instalados dentro de uma arma (ex.: pistola reserva no coldre, arma secundária na mochila). `MagazineItemClass.Apply()` (usado com `ignoreRestrictions:false`) rejeita incondicionalmente qualquer carregador cujo `Parent.Container is Slot`, antes de checar `weapon.SupportsInternalReload` (`MagazineItemClass.cs:479`). O drag-and-drop nativo não bate nisso porque a UI do jogo roteia ammo-sobre-mag-instalada para `LoadWeaponWithAmmo`, uma API diferente (`SlotView.cs:822`, `GridView.cs:904`) — o mod só chama `LoadMagazine`. Fix: `IsLoadableOutsideWeapon()` exclui esses carregadores da busca.
- **Bug #2 — trava "Next process is locked" (causa dominante do sintoma reportado):** `InventoryScreen.Close()` chama `SetNextProcessLocked(status: true)`, e só `InventoryScreen.Show()` desfaz isso (`InventoryScreen.cs:529,668`). O mod só desbloqueava esse flag em dois pontos pontuais (construtor do `LoadAmmoController`; `InventoryScreenClosePatch`, só se já houvesse carregamento ativo) — qualquer abre/fecha de inventário sem carregamento ativo deixava o flag travado pelo resto da raid, quebrando o atalho (que roda com inventário fechado, por definição) enquanto o drag-and-drop (inventário aberto) continuava funcionando. Fix: `PlayerInventoryController.SetNextProcessLocked(false)` chamado explicitamente logo antes de cada `LoadMagazine` real, em `LoadMagazineFireAndForgetAsync` e `LoadMagazineAsync`.
- **Bump em duas etapas:** v1.1.13 → v1.1.14 (bug #1 + logging), depois v1.1.14 → v1.1.15 (bug #2, só achado depois que o logging melhorado revelou a mensagem real "Next process is locked."). Compilado e instalado via `/compile-mod` em `E:/Tarkov Red Line/BepInEx/plugins/SPT-ContinuousLoadAmmo/`. Validado in-raid pelo usuário.

**Lições / hipóteses descartadas:**
- O fix do bug #1 parecia suficiente para explicar o sintoma completo, mas resolveu só uma fatia do problema — a causa dominante (bug #2) só apareceu depois que o log passou a expor `FailedResult.Error` em vez do nome do tipo. Lição: ao investigar uma falha de `IResult`/`Comfort.Common`, melhorar o log para expor `.Error` ANTES de tentar confirmar hipóteses — evita basear o diagnóstico em suposição quando o dado real está a uma linha de distância.
- Confirmado por leitura direta do decompiled: nem toda ação que parece equivalente ao drag-and-drop usa o mesmo caminho de código no jogo — a UI nativa tem atalhos especiais (aqui, `LoadWeaponWithAmmo`) que mods chamando a API "genérica" (`LoadMagazine`) não recebem de graça.

**Atividade cronológica:**
1. Usuário reportou atalho H falhando com `Comfort.Common.FailedResult`; investigação via decompiled source identificou dois pontos de checagem em `Player.LoadMagazine` (restrição de Slot em `Apply`, depois `Bool_2` em `method_30`).
2. Aplicado fix #1 (exclusão de carregadores instalados) + logging melhorado; build+install via `/compile-mod` → v1.1.14.
3. Usuário testou; novo erro apareceu ("Next process is locked.") — graças ao logging melhorado, a causa real ficou visível imediatamente, sem nova rodada de investigação às cegas.
4. Aplicado fix #2 (força `SetNextProcessLocked(false)` antes de cada `LoadMagazine`); build+install via `/compile-mod` → v1.1.15.
5. Usuário confirmou funcionamento em raid.

**Pendências abertas nesta sessão:** nenhuma.

---

## 2026-09-06 — Sessão 4: Harmonização de FSM de Mãos com LoadAmmoAnim e Release v1.1.12

**Tema central:** Eliminação da corrida assíncrona entre o `ContinuousLoadAmmo` e o `LoadAmmoAnim` durante o início do abastecimento contínuo de munição.

**Decisões-chave:**
1. **Verificação de Transição Dinâmica (`IsLoadAmmoAnimActiveOrPending`):**
   - Em `LoadAmmoController.cs`, criada a checagem que consulta se o `HandsController` é `LoadAmmoBundleController` ou se o estado `LoadAmmoAnimState.AnyIsOurAnimation()` está ativo via reflexão segura.
   - Usado em `SetPlayerStateRoutine` (evitando chamar `SetEmptyHands()` enquanto o LoadAmmoAnim estiver no drop da arma), em `StopLoading` e em `StopLoadingOnHandsChange`.
2. **Bump SemVer & Build:** Versão elevada para `1.1.12` sincronizada em `ContinuousLoadAmmo.cs`, `ContinuousLoadAmmo.csproj` e `mod.json`. Compilação Release em `mods/SPT-ContinuousLoadAmmo/builds/` com 0 erros e 0 avisos.

---

**Tema central:** Refinamento de interoperabilidade com o mod `Climbable Ladders` e consolidação de compatibilidade cruzada no ecossistema de mods.

**Decisões-chave:**
1. **Guarda de Escada no `LoadAmmoController`:** Em `CanLoadOutsideInventory()` e `TryQuickLoadAmmo()`, adicionada verificação dinâmica de `_player.gameObject.GetComponent("PlayerLadderController") != null`.
2. **Prevenção de FSM Desincronizada:** Impede que o jogador inicie o carregamento contínuo ou Quick Load fora do inventário enquanto escalando escadas de mão, evitando colisões entre o desarmamento do `PlayerLadderController` e o ciclo de abastecimento.
3. **Bump SemVer:** Versão elevada para `1.1.11` sincronizada em `ContinuousLoadAmmo.cs`, `ContinuousLoadAmmo.csproj` e `mod.json`.
4. **Compilação Release:** Compilado via MSBuild com 0 erros e 0 avisos.

---

## 2026-09-05 — Sessão 2: Resolução de Concorrência na Recarga de Armas (Tecla R), Coexistência com LoadAmmoAnim, Defensivas e Release v1.1.10

**Tema central:** Diagnóstico aprofundado e resolução definitiva do bug onde o jogador ficava impossibilitado de recarregar armas (tecla R) ou sofria travamento de interface ao fechar o inventário, conflito de mãos com o mod `LoadAmmoAnim` e aplicação de melhorias defensivas identificadas no Code Review 03.

**Decisões-chave:**
1. **Desbloqueio de Tecla R e Troca de Armas no InputNode:** Implementada a interceptação em `TranslateCommand` de `LoadAmmoComponent.cs` para `ECommand.ReloadWeapon`, `QuickReloadWeapon`, seletores de arma e slots rápidos 4 a 0 (`SelectFastSlot4` até `SelectFastSlot0`), cancelando o carregamento contínuo e repassando o comando nativo ao jogo (`Ignore`).
2. **Gating Estrito e Proteção Defensiva em `InventoryScreenClosePatch`:** Restringida a anulação de `___inventoryController_0` estritamente aos momentos em que o mod está ativamente abastecendo (`controller.IsActive`), protegido por bloco `try-catch`. Em qualquer outro fechamento de inventário normal, o mod não interfere, preservando o `StopProcesses()` vanilla do EFT. Se houver ações de mãos pendentes (`HasAnyHandsActionNonLinq()`), o carregamento contínuo é cancelado.
3. **Coexistência com `LoadAmmoAnim`:** Adicionada verificação dinâmica para o `LoadAmmoBundleController`. Se o mod de animação estiver ativo no controle das mãos, o `ContinuousLoadAmmo` não força `SetEmptyHands()` nem disputa `TrySetLastEquippedWeapon()`.
4. **Proteção de FSM e Estado Físico:** Implementada a limpeza explícita de `ESpeedLimit.BarbedWire` e `SprintDisabled` no cancelamento por `StopLoading()` e no `Dispose()`.
5. **Isolamento de Build:** Configurado o `Directory.Build.targets` para direcionar a saída unicamente para `mods/SPT-ContinuousLoadAmmo/builds/`.
6. **Bump SemVer:** Versão elevada de `1.1.8` $\rightarrow$ `1.1.9` $\rightarrow$ `1.1.10` sincronizada em `ContinuousLoadAmmo.cs`, `.csproj` e `mod.json`.
7. **Code Review Formal:** Gerado o relatório [docs/relatorio-code-review-03.md](../docs/relatorio-code-review-03.md) com 100% dos 4 achados aplicados e resolvidos. Compilação Release final executada com 0 erros e 0 avisos.

---

## 2026-08-27 / 2026-08-28 — Sessão 1: Documentação Técnica Modular, Auditoria Estática e Release v1.1.8

**Tema central:** Geração da documentação técnica e arquitetural completa do mod, auditoria estática rigorosa de código com base nas referências canônicas do EFT/SPT/FIKA e aplicação do pacote de estabilização v1.1.8.

**Decisões-chave:**
1. **Documentação Modular Estruturada:** Criada a suíte de documentação em `docs/` dividida em 5 artigos temáticos com diagramas Mermaid conceituais, tabelas comparativas e índice central `docs/README.md`.
2. **Eliminação de Memory Leak (`AUD-01-01` / `CR-02-01`):** Identificado que o encerramento de raid por extração ou abort não disparava `OnIPlayerDeadOrUnspawn`, retendo o `LoadAmmoController` e o `Player` em 5 eventos estáticos. Corrigido adicionando a chamada `Close()` e `_loadAmmoControllerController?.Dispose()` no `OnDestroy` do `LoadAmmoComponent`, tornando o `Dispose()` idempotente através de `_disposed`.
3. **Preservação de Estado da UI (`AUD-01-02` / `CR-02-02`):** Substituída a mutação destrutiva `___inventoryController_0 = null` no `InventoryScreenClosePatch` pelo padrão `__state` do Harmony, restaurando o ponteiro original no `Postfix` e evitando `NullReferenceException` em acessos subsequentes de interface.
4. **Desacoplamento de Classes Ofuscadas (`AUD-01-03` / `CR-02-03`):** Removida a referência volátil `MagazineBuildPresetClass.Class1023.String_0.Localized()` em `MagazinePresetLoader.cs`, adotando a chave canônica `"Preset missing ammo".Localized()`.
5. **Otimização Zero-Alloc (`AUD-01-04` / `CR-02-04`):** Implementado o scratch buffer `_allAmmoScratch` e o delegate estático `_ammoComparison` em `LoadAmmoController.GetAllAmmoForMagazine`, eliminando churn no GC.
6. **Prevenção de Concorrência (`AUD-01-06` / `CR-02-06`):** Adicionado cancelamento automático de presets assíncronos caso o jogador inicie um arrasto manual de munição no inventário.
7. **Bump SemVer:** Versão elevada de `1.1.7` para `1.1.8` sincronizada em `ContinuousLoadAmmo.cs` e `ContinuousLoadAmmo.csproj`.

**Atividade cronológica:**
1. Execução do `/document-mod` gerando 5 artigos modulares e o índice `docs/README.md`.
2. Execução do `/audit-mod-code` produzindo o [relatorio-auditoria-codigo-01.md](../docs/relatorio-auditoria-codigo-01.md) com 6 achados técnicos.
3. Elaboração e aprovação do Plano de Implementação para resolução dos achados.
4. Implementação do código corretivo em `LoadAmmoComponent.cs`, `LoadAmmoController.cs`, `InventoryScreenClosePatch.cs`, `MagazinePresetLoader.cs`, `ContinuousLoadAmmo.cs` e `.csproj`.
5. Compilação Release via MSBuild gerando binários `ContinuousLoadAmmo.dll` v1.1.8 e pacote `ozen-ContinuousLoadAmmo-1.1.8.zip` (0 erros, 0 avisos).
6. Execução do `/code-review` gerando o [relatorio-auditoria-codigo-02.md](../docs/relatorio-auditoria-codigo-02.md) com aprovação técnica final para produção.
