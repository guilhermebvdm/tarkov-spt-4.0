# UIFixes — Memória de Sessões

## Snapshot Delta
- **Versão:** 5.3.34 no fork `modded-V2` (SPT 4.0 / EFT 0.16.9)
- **Estado:** Fork `mods/UIFixes/modded-V2` atualizado para v5.3.34 consolidando:
  1. **Item `001-reload-swap-sem-espaco` (Fix 02):** `SwapIfNoSpacePatch.Prefix` (`ReloadInPlacePatches.cs:219-269`) agora usa `LocationsOverlap(currentMagazine, candidateAddress, magazine, magAddress)` (`CR-01-02`) em vez de `candidateAddress.Equals(magAddress)`, cobrindo bolsos `1x3`/`2x2` com sobreposição parcial ("meio espaço vazio") via `InteractionsHandlerClass.Swap` atômico e preservando a recarga nativa com animação completa quando a vaga encontrada é 100% livre sem interseção; removidos os logs `[UIFixes-Diag]` e `InsertMagDebugPatch` (resolve `P-9.1`).
  2. **Item `002-paineis-container-empilham-saque` (Fix 02):** removidos os logs `[UIFixes-Diag-002b]`, `InventoryScreenCloseDiagPatch` (`WindowPatches.cs`) e `DebugOpenWindowCount()` (`WindowManager.cs`), mantendo intacta a correção `CloseAllWindowsPatch` / `WindowManager.CloseAll()`.
  3. **Item `003-recarga-arrastar-trava-convidado-fika` (Fix 01):** removidos definitivamente a `ConfigEntry` `ConservativeGuestMagSwap` (`Settings.cs`), o helper `Plugin.FikaIsClient()` (`Plugin.cs`), as guardas de convidado em `ReloadInPlacePatches.cs` e `SwapPatches.cs` (que faziam amigos com `.cfg` antigo da v5.3.31 derrubarem o carregador no chão com rig cheio), além de `ActiveWeaponMagDropPatch` e `FikaActiveWeaponMagSwapPatch` (resolve `P-8.1`).
  4. **Item `004-otimizacao-hotpaths-correcao-leaks-ui`:** entregue e compilado em `modded-V2` — guards `!Input.anyKeyDown` / `Input.GetKeyDown(KeyCode.Return)` nos hot-paths de `Update()` (`ContextMenuShortcutPatches.cs`, `QuestKeysPatches.cs`, `ScrollPatches.cs`, `MultiSelectPatches.cs`), cache de `PropertyInfo` e guard `IsYourPlayer` no Sprint em `QueueInputPatches.cs`, `HoverTrigger.Init(...)` em `QuickAccessPanelPatches.cs`, reuso de `ScrollTrigger` em `PlayerModelViewPatches.cs` e `WeaponZoomPatches.cs`, `!InPatch` + `builds.Dictionary_0.TryGetValue` (`CR-01-01`) + `stockCheckbox != null` em `FilterStockPresetsPatches.cs`, delegate estático `Noop` em `RepairInteractions.cs` e remoção de instanciação dupla em `ContextMenuPatches.cs`.
  5. **Item `005-prevencao-race-condition-hideout-init`:** entregue e compilado em `modded-V2` — patches `HideoutSetInventoryControllerPatch` (adia `SetInventoryController` via delegate seguro auto-removível em `OnInited` caso o Hideout ainda esteja parseando áreas em background) e `HideoutMethod13SafetyPatch` (guarda nula em `method_13`), eliminando o crash `NullReferenceException` capturado pelo UIFixes na inicialização do menu principal durante multitarefa.
- **Pendências:** ver bloco abaixo.

## Pendências

- [P-8.2] (aberta 2026-09-06) **Validar in-game o fix do `EmptySlotMenuTrigger`** — corrigido em sessão anterior, ainda não testado pelo usuário em jogo. 🟡 Débito técnico (validação pendente, AP-06).
- [P-9.2] (aberta 2026-09-08) **Validar `001-reload-swap-sem-espaco` (Fix 01/02), `004` e `005` em raid1→raid2 e alt-F4/morte/MIA** — validar o build v5.3.34 (`modded-V2`) in-game (solo e Fika Host+Convidado). 🟡 Débito técnico.
- [P-9.3] (aberta 2026-09-08) **Acompanhar `mods/FIKA/backlog/004-colisao-cura-swap-magazine`** — causa raiz do "mão travada após curar aliado + arrastar carregador" já diagnosticada (ver Sessão 9b), fix ainda não implementado (usuário pediu pra parquear "pra ver mais tarde"). O código deste mod (`WeaponApplyPatch`) não precisa mudar — o fix é inteiramente do lado do FIKA. 🟡 Débito técnico / cross-mod.

---

## 2026-10-28 18:18 (GMT-3) — Sessão 12: Diagnóstico e entrega do item 005 — Prevenção de race condition na inicialização do Hideout (v5.3.34)

**Tema central:** Diagnosticar e eliminar a falha `NullReferenceException at HideoutClass.method_13 () [0x000c8] ... at MainMenuControllerClass.method_5 ()` capturada no callback assíncrono de `TacticalBindsPatches.InitQuickBindsPatch` durante a inicialização do jogo quando a máquina do usuário está sob carga de multitarefa (vídeos PIP no Opera, compilação de código, concorrência de CPU/disco).

**Decisões-chave:**
- [Causa Raiz nativa do EFT]: em `TarkovApplication.InitHideout` (`TarkovApplication.cs:2056`), o carregamento do Esconderijo é disparado em segundo plano de forma assíncrona (`hideoutClass.Init(base.Session).HandleExceptions()`). Paralelamente, a thread principal executa `MainMenuControllerClass.method_5()` (`MainMenuControllerClass.cs:705`), que chama `Singleton<HideoutClass>.Instance.SetInventoryController(...)`. Dentro dele, `method_13()` tenta iterar em `AreaTemplate_0.Length` (`HideoutClass.cs:1155-1156`). A BSG colocou uma guarda `if (AreaTemplate_0 == null) return;` em `method_14()` (L1171), mas esqueceu em `method_13()`. Quando há multitarefa na máquina, o parse de JSON de áreas atrasa milissegundos e `AreaTemplate_0` ainda é `null`, estourando `NullReferenceException` que cancela o carregamento do menu principal e é capturada pelo `await __result` do `InitQuickBindsPatch` do UIFixes.
- [Solução em 2 camadas em `HideoutInitPatches.cs`]:
  1. `HideoutSetInventoryControllerPatch` (`Prefix` em `HideoutClass.SetInventoryController`): se `AreaTemplate_0 == null || !__instance.Bool_1`, intercepta a execução prematura, desinscreve chamadas anteriores redundantes e registra um callback auto-removível em `__instance.OnInited` (`HideoutClass.cs:816`) para rodar `SetInventoryController` assim que a carga em segundo plano terminar com 100% dos dados íntegros, retornando `false` para que `MainMenuControllerClass.method_5` conclua sem erros imediatos.
  2. `HideoutMethod13SafetyPatch` (`Prefix` em `HideoutClass.method_13`): guarda de segurança contra `AreaTemplate_0 == null` que retorna `false` caso o método seja chamado fora de ordem.
- [Compilação e Versionamento]: incrementada versão SemVer em `Shared.props` (`5.3.33` → `5.3.34`), compilado com sucesso via script canônico sem cópia para o SPT (0 avisos, 0 erros).

**Atividade cronológica:**
1. Diagnóstico completo com rastreamento no `Assembly-CSharp` (`HideoutClass.cs`, `MainMenuControllerClass.cs`, `TarkovApplication.cs`).
2. Abertura do item de backlog `005-prevencao-race-condition-hideout-init` e atualização de `mod-backlog.md`.
3. Elaboração e revisão dos artefatos do workflow: `01-spec.md`, `02-spec-tech.md`, `03-spec-tech-review-01.md`, `04-code-review-01.md` e `05-asbuild.md`.
4. Implementação de `HideoutInitPatches.cs` e habilitação em `Plugin.cs` no fork `modded-V2`.
5. Compilação bem-sucedida em `mods/UIFixes/builds/` gerando `Tyfon.UIFixes.dll` (v5.3.34).

**Pendências abertas nesta sessão:**
- Nenhuma nova (validação consolidada em `P-9.2`).

---

## 2026-10-28 09:52 (GMT-3) — Sessão 11: Auditoria estrutural via il-index, criação do fork modded-V2, fixes definitivos de Swap (001/003), limpeza de diagnósticos (002) e entrega do item 004 (v5.3.33)

**Tema central:** Auditar a estrutura completa de `mods/UIFixes/modded` com `il-index`, diagnosticar por que o amigo do usuário (convidado no FIKA) continuava derrubando o carregador no chão com o rig cheio ao apertar `R`, e implementar no novo fork `mods/UIFixes/modded-V2` os fixes de swap, remoção de código/logs temporários e otimizações de hot-paths e leaks de UI (item `004`).

**Decisões-chave:**
- [Causa A do carregador caindo no chão no convidado — remoção total de `ConservativeGuestMagSwap`]: na v5.3.31 (item `003`), `ConservativeGuestMagSwap` havia nascido com padrão `true`; mesmo após a v5.3.32 trocar o padrão no código para `false`, o BepInEx persiste o valor `true` já gravado no arquivo `.cfg` local do jogador. Por isso, o amigo do usuário continuava caindo na guarda `Settings.ConservativeGuestMagSwap.Value && Plugin.FikaIsClient()` em `ReloadInPlacePatches.cs:253` e `SwapPatches.cs:847`, que forçava o retorno `true` com `itemAddress = null` (derrubando o carregador no chão). Como o fix raiz do lado do FIKA (item 030, `FastForward()`) já foi confirmado em jogo, o usuário determinou arrancar completamente a `ConfigEntry`, o helper `Plugin.FikaIsClient()` e as duas guardas. Ref: [`003-recarga-arrastar-trava-convidado-fika-06-fix-01.md`](../backlog/003-recarga-arrastar-trava-convidado-fika/003-recarga-arrastar-trava-convidado-fika-06-fix-01.md).
- [Causa B do carregador caindo no chão — sobreposição parcial ("meio espaço vazio") em `ReloadInPlacePatches.cs`]: `SwapIfNoSpacePatch.Prefix` só usava `InteractionsHandlerClass.Swap` atômico quando `candidateAddress.Equals(magAddress)` (mesma coordenada `(X, Y)`). Num bolso `1x3` com `(0,0)` livre e o carregador novo `1x2` em `(0,1)..(0,2)` (ou bolso `2x2` parcialmente ocupado), remover `magazine` temporariamente fazia `FindLocationForItem(currentMagazine)` retornar `(0,0)` != `(0,1)`. Com isso, `Equals` dava `false`, o patch caía no `ReloadMag` nativo (`GClass2006.Run`) e falhava com `GridSpaceTakenError` na célula sobreposta `(0,1)` antes de remover `magazine`. Corrigido com `LocationsOverlap(currentMagazine, candidateAddress, magazine, magAddress)` (`CR-01-02`), que testa interseção de retângulos no mesmo grid: qualquer sobreposição total ou parcial usa `InteractionsHandlerClass.Swap` atômico, enquanto vagas 100% livres sem interseção preservam o `ReloadMag` nativo com animação completa. Ref: [`001-reload-swap-sem-espaco-06-fix-02.md`](../backlog/001-reload-swap-sem-espaco/001-reload-swap-sem-espaco-06-fix-02.md), `ReloadInPlacePatches.cs:219-269`.
- [Limpeza definitiva de diagnósticos e patches mortos (`C-01` a `C-04`)]: removidos `ActiveWeaponMagDropPatch` e `FikaActiveWeaponMagSwapPatch` em `SwapPatches.cs` (`✅ Resolvido em 2026-10-28` para `[P-8.1]`), `InventoryScreenCloseDiagPatch`, logs `[UIFixes-Diag-002b]` e `DebugOpenWindowCount()` em `WindowPatches.cs`/`WindowManager.cs` ([`002-paineis-container-empilham-saque-06-fix-02.md`](../backlog/002-paineis-container-empilham-saque/002-paineis-container-empilham-saque-06-fix-02.md)), e `InsertMagDebugPatch` + logs `[UIFixes-Diag]` em `ReloadInPlacePatches.cs` (`✅ Resolvido em 2026-10-28` para `[P-9.1]`).
- [Otimização de hot-paths por frame (`P-01..P-05`) e correção de leaks de UI (`B-01..B-06`) — item `004`]:
  - Adicionado guard `!Input.anyKeyDown` antes de `__instance.R().ItemContext` em `ContextMenuShortcutPatches.cs:45`, `ScrollPatches.cs:37,92,197` e `MultiSelectPatches.cs:346`, e reordenado `QuestKeysPatches.ButtonListener.Update` (`QuestKeysPatches.cs:72`) para checar `Input.GetKeyDown(KeyCode.Return)` antes de `ItemUiContext.Instance.R().DelayTypeWindow` — elimina alocações por frame de wrappers `.R()` e chamadas `PropertyInfo.GetValue`.
  - Cacheado `_cachedPlayerOwnerProperty` por tipo concreto de `AbstractGame` em `QueueInputPatches.ReloadPatch.GetInputTranslator` (`QueueInputPatches.cs:175-185`) e adicionado filtro `IsYourPlayer` em `SprintPatch.Prefix` e `PreSprintPatch.Prefix` (`QueueInputPatches.cs:206,232`, `AP-02`).
  - Substituído `hoverTrigger.OnHoverStart +=` / `OnHoverEnd +=` por `hoverTrigger.Init(...)` (`EFT.UI/HoverTrigger.cs:78-82`) em `QuickAccessPanelPatches.cs:111`, evitando empilhar dezenas de tooltips repetidos na quickbar.
  - Substituído `AddComponent<ScrollTrigger>()` por `GetOrAddComponent<ScrollTrigger>()` em `PlayerModelViewPatches.cs:56` e adicionado guard `GetComponent<ScrollTrigger>() != null` + checagem dinâmica de `Settings.WeaponZoomScroll.Value` dentro do callback em `WeaponZoomPatches.cs:33,66` (`PA-01-01`).
  - Adicionado `!InPatch` em `BuildsCategoriesPanelPatch.Postfix`, `builds.Dictionary_0.TryGetValue` em `CloneAndFilter` (`CR-01-01`, pois `WeaponBuildsStorageClass.this[MongoID]` em `WeaponBuildsStorageClass.cs:71-72` lança `KeyNotFoundException` apesar da anotação `[CanBeNull]`) e `stockCheckbox != null` em `FilterStockPresetsPatches.cs:98,110,169`.
  - Usado delegate estático `Noop` com `-= Noop; += Noop;` em `RepairInteractions.cs:14,28-29` e removida instanciação descartada de `CurrentInsuranceInteractions` em `ContextMenuPatches.cs:282`. Ref: [`004-otimizacao-hotpaths-correcao-leaks-ui-05-asbuild.md`](../backlog/004-otimizacao-hotpaths-correcao-leaks-ui/004-otimizacao-hotpaths-correcao-leaks-ui-05-asbuild.md).

**Lições / hipóteses descartadas:**
- Armadilha da BSG em `WeaponBuildsStorageClass.this[MongoID id]` (`WeaponBuildsStorageClass.cs:71-72`): o indexador é decorado com `[CanBeNull]`, sugerindo que retornaria `null` quando a chave não existe, mas o corpo é `=> Dictionary_0[id];` (que lança `KeyNotFoundException`). Usar `builds[id]?.FromPreset` não protege contra ID ausente; é obrigatório consultar `builds.Dictionary_0.TryGetValue(id, out var build)` (`CR-01-01`).
- Em `ReloadInPlacePatches.SwapIfNoSpacePatch.Prefix`, substituir `if (candidateAddress.Equals(magAddress))` por `if (candidateAddress != null)` resolveria a colisão parcial ("meio espaço vazio"), mas perderia a animação nativa de recarga quando `candidateAddress` não tem interseção com `magAddress` (ex.: vaga livre separada na mochila ou bolso `2x2` livre com `AlwaysSwapMags` ligado). A condição exata é testar interseção geométrica dos retângulos via `LocationsOverlap(currentMagazine, candidateAddress, magazine, magAddress)` (`CR-01-02`).

**Atividade cronológica:**
1. Executado `il-index` (`patches`, `Lifecycle & State`, `Hotpaths`) sobre `mods/UIFixes/modded` e inspecionados os patches e alvos no Assembly (`Assembly-CSharp`).
2. Criado o fork `mods/UIFixes/modded-V2` a partir de `mods/UIFixes/modded`.
3. Formalizados os artefatos de pré-código seguindo `WORKFLOW.md`: `06-fix-02.md` dos itens `001` e `002`, `06-fix-01.md` do item `003`, e `01-spec.md`, `02-spec-tech.md`, `03-spec-tech-review-01.md` e `03-spec-tech-review-02.md` do novo item `004`.
4. Executados `/code-mod`, `/code-review` (`04-code-review-01.md` com `CR-01-01` e `CR-01-02`), `/apply-code-review` e `/compile-mod UIFixes --src modded-V2` (versão `5.3.32` → `5.3.33`, 0 avisos, 0 erros).

**Pendências abertas nesta sessão:**
- Nenhuma nova (pendências `P-8.1` e `P-9.1` fechadas no fork `modded-V2`; validação in-game consolidada em `P-9.2`).

**Cross-refs:**
- Resolve `[P-8.1]` (aberta em 2026-09-06, Sessão 8) e `[P-9.1]` (aberta em 2026-09-08, Sessão 9).
- Artefatos: [`001-reload-swap-sem-espaco-06-fix-02.md`](../backlog/001-reload-swap-sem-espaco/001-reload-swap-sem-espaco-06-fix-02.md), [`002-paineis-container-empilham-saque-06-fix-02.md`](../backlog/002-paineis-container-empilham-saque/002-paineis-container-empilham-saque-06-fix-02.md), [`003-recarga-arrastar-trava-convidado-fika-06-fix-01.md`](../backlog/003-recarga-arrastar-trava-convidado-fika/003-recarga-arrastar-trava-convidado-fika-06-fix-01.md), [`004-otimizacao-hotpaths-correcao-leaks-ui-05-asbuild.md`](../backlog/004-otimizacao-hotpaths-correcao-leaks-ui/004-otimizacao-hotpaths-correcao-leaks-ui-05-asbuild.md).

---

## 2026-10-12 02:34 (GMT-3) — Sessão 10: Estreitamento cross-mod do FikaActiveWeaponMagSwapPatch (pedido do FIKA, item 023 Fix 04)

**Tema central:** O mod FIKA (sessão paralela no mesmo dia, ver `mods/FIKA/memory/sessions.md` Sessão 15) estava implementando uma trava nativa compartilhada pra bloquear interações em carregadores dentro de corpos/contêineres enquanto outro jogador os usa (item 023, Fix 04). Essa trava depende de `TraderControllerClass.CheckItemAction` rejeitar a ação com `GClass1561` — mas esse mod já tinha um patch que apaga esse exato erro pra qualquer carregador, derrotando a trava nova silenciosamente.

**Decisões-chave:**
- [Conflito real identificado, não suposto]: `FikaActiveWeaponMagSwapPatch.Postfix` (`SwapPatches.cs:913-916`, antes desta sessão) incluía `item is MagazineItemClass` como cláusula OR isolada — sem exigir nenhuma `Weapon` envolvida — suprimindo `GClass1561` pra QUALQUER carregador, em qualquer contexto. Isso já era mais amplo do que o propósito original do patch (troca de carregador numa arma segurada na mão), e cegava a trava nova do FIKA.
- [Correção mínima, não remoção]: removida só a cláusula isolada; mantidas as duas cláusulas que já exigiam `Weapon` envolvida (`location?.Container?.ParentItem is Weapon || item?.Parent?.Container?.ParentItem is Weapon`) — o cenário original do patch (resolvido na Sessão 9/anteriores) continua coberto sem nenhuma mudança de lógica nessa parte.
- [P-8.1 não resolvida por completo]: a pendência original (patch inútil pro Headless, por despacho virtual não alcançar `ObservedInventoryController.CheckItemAction`) continua válida — só o escopo da supressão em si foi corrigido, não a questão de utilidade pro Headless.

**Lições / hipóteses descartadas:**
- Nenhuma — mudança direta, confirmada por leitura do código antes de editar (não foi preciso descartar hipóteses).

**Atividade cronológica:**
1. Mod FIKA (sessão paralela) pediu confirmação de que o arquivo lido era a versão ativa/modificada deste repositório (não upstream) — confirmado.
2. Condição estreitada, versão bumpada (`Shared.props`: `5.3.29` → `5.3.30`).
3. Compilado via `/compile-mod UIFixes` (0 erros, build local) — depende do build do FIKA (`FikaPath` em `Shared.props` aponta pro output do `Fika.Core`), compilado antes na mesma sessão paralela.

**Pendências abertas nesta sessão:**
- Nenhuma nova — ver atualização de P-8.1 acima.

**Cross-refs:**
- Trabalho disparado por e documentado em `mods/FIKA/backlog/023-item-travado-permanente-corpo-compartilhado/023-item-travado-permanente-corpo-compartilhado-06-fix-04.md` (Fix 04 do item 023 do FIKA) e `mods/FIKA/memory/sessions.md` Sessão 15.

---

## 2026-09-08 03:00 (GMT-3) — Sessão 9: Causa raiz real do swap-sem-espaço (0% de vaga) + fix atômico via Swap e Release v5.3.26

**Tema central:** O fallback CR-01-01 (Sessão 8, v5.3.22) resolvia "colete/bolsos cheios, mochila com vaga", mas o usuário reportou que "0% de espaço livre em qualquer lugar" continuava sem funcionar. Investigação revelou uma limitação de ordenação no próprio motor nativo do EFT, não coberta pela spec técnica original.

**Decisões-chave:**
- [Causa raiz real]: `Player.FirearmController.GClass2006.Run` (motor nativo de `ReloadMag`) move o carregador antigo pra `vestTargetAddress` **antes** de mover o carregador novo pra fora dali. Quando a única vaga possível é exatamente o espaço que o carregador novo ainda ocupa (inventário 100% cheio), esse `Move` colide consigo mesmo (`GridSpaceTakenError`) e o reload inteiro aborta silenciosamente — sem qualquer erro visível. Isso **refuta a premissa da spec técnica original** (`02-spec-tech.md`), que assumia que popular `itemAddress` bastava em qualquer cenário. Ref: `references/eft-decompiled` via `ilspycmd` (dump local não tinha o tipo nested; decompile direto autorizado) — `GClass2006.Run`, bloco `if (vestTargetAddress != null) { gStruct3 = InteractionsHandlerClass.Move(currentMagazine, vestTargetAddress, itemController); ... }` seguido do `Move(nextMagazine, magazineSlot.CreateItemAddress(), itemController)`.
- [Fix]: `SwapIfNoSpacePatch.Prefix` detecta quando `candidateAddress.Equals(magAddress)` (o caso "0% de espaço") e usa `InteractionsHandlerClass.Swap(magazine, weaponMagSlotAddress, currentMagazine, candidateAddress, controller, true)` + `controller.TryRunNetworkTransaction(swapResult, callback)` — troca atômica, sem o problema de ordenação sequencial — retornando `false` (pula o `ReloadMag` nativo só nesse caso específico). Para qualquer outro caso (vaga livre genuinamente diferente), mantém o `Move`/`return true` já existente. Ref: `ReloadInPlacePatches.cs:225-273` (ver `001-reload-swap-sem-espaco-06-fix-01.md` pro detalhamento completo).
- [Decisão de segurança Fika — por que Swap cru é seguro agora]: uma sessão anterior deste mod (v5.3.14-v5.3.21) havia **abandonado deliberadamente** o padrão "Swap cru numa arma empunhada" por causar `GClass1561`/travamento de mãos no FIKA Headless. Essa decisão é **anterior** ao fix `003-magazine-swap-inplace-fix` do FIKA (`ObservedInventoryController.IsSelfReferentialMagazineSwap`), que resolveu a causa raiz desse `GClass1561` de forma genérica (cobre qualquer troca entre dois `MagazineItemClass` na mesma arma, não importa qual UI disparou). Prova empírica: `WeaponApplyPatch` (`SwapPatches.cs:840`, drag-and-drop) já usa Swap cru com sucesso confirmado em Fika hoje. Testado in-game em sessão Fika Host + Headless real: log do Headless sem `GClass1561`/"currently being modified", `Swap result: Succeeded=True`. Cross-ref: `mods/FIKA/memory/sessions.md` Sessão 3.
- [Pacing da animação]: `ReloadMag` nativo chama `_player.RemoveLeftHandItem(3f)` + `AnimatedInteractions.ForceStopInteractions()` logo no início, antes de tocar em qualquer item — é essa chamada que dá a sensação de "recarga penalizada" (o motor real da animação, `GClass2016`, dispara eventos como `OnMagPuttedToRig` que incluem o passo extra de guardar o carregador velho no colete). Como nosso fix pula o `ReloadMag` nativo pra esse caso, replicamos essas duas chamadas manualmente antes do Swap — sem isso a troca acontecia instantânea, sem nenhum tempo/animação. Ref: decompile de `Player.FirearmController.ReloadMag` e `GClass2016.Start`/`OnMagPuttedToRig`.

**Lições / hipóteses descartadas:**
- Hipótese "o fallback CR-01-01 já cobre o caso de 0% de espaço" — descartada por evidência direta: os logs de diagnóstico mostraram `candidateAddress` sendo encontrado corretamente (a busca funciona), mas o motor nativo falhava silenciosamente ao tentar aplicá-lo. O gap não era na busca da vaga, era na aplicação.
- Hipótese "reescrever `GClass2006.Run` via transpiler pra manter a animação nativa 100% idêntica" — considerada e **rejeitada pelo usuário** por risco de regressão e fragilidade contra atualizações do jogo. Trade-off aceito: Swap atômico com pacing manual (`RemoveLeftHandItem`), sem os eventos intermediários do Animator (`OnMagPulledOutFromWeapon`/`OnMagAppeared`).
- Falso alarme do próprio investigador: achei inicialmente (antes de checar `original/`) que reverter pro padrão Swap cru reintroduziria a regressão do FIKA das sessões v5.3.14-21 — descartado ao confirmar que o fix `003` do FIKA (posterior àquelas sessões) já neutraliza a causa raiz de forma genérica.
- Usuário reportou inicialmente "recarga penalizada não voltou" após o fix de pacing — descartado como falso negativo (estava testando uma build antiga em cache); reteste confirmou que o pacing funciona corretamente.

**Atividade cronológica:**
1. Diagnóstico via logs `[UIFixes-Diag]` temporários adicionados em `SwapIfNoSpacePatch.Prefix` — confirmou que a busca de vaga funcionava mas o motor nativo falhava depois.
2. Decompile direto (`ilspycmd`, tipo nested ausente do dump local) de `GClass2006.Run` — confirmou a ordem de `Move`s e a causa raiz.
3. Comparação com `mods/UIFixes/original` a pedido do usuário — confirmou que o upstream usa Swap atômico pra esse exato cenário.
4. Cruzamento com `mods/UIFixes/memory/sessions.md` (sessões v5.3.14-21) — identificado o risco de regressão Fika do Swap cru, e depois descartado ao confirmar que o fix `003` do FIKA já resolve isso.
5. Implementado, compilado (v5.3.25) e validado in-game pelo usuário em raid Fika Host + Headless — sem `GClass1561`.
6. Usuário reportou perda da animação/tempo de "recarga penalizada" — decompile de `GClass2016` confirmou a causa; adicionado `RemoveLeftHandItem(3f)`/`ForceStopInteractions()`, recompilado (v5.3.26) e revalidado — confirmado funcionando.
7. Documentado em `001-reload-swap-sem-espaco-06-fix-01.md` (padrão `.agents/templates/fix.md.tmpl`) e atualizado o `05-asbuild.md`.

**Pendências abertas nesta sessão:**
- [P-9.1] Remover logs `[UIFixes-Diag]` quando o usuário não precisar mais deles (mantidos a pedido, coletando relatos de terceiros). Categoria: 🟡 débito técnico.
- [P-9.2] Validar o Fix 01 em raid1→raid2 e alt-F4/morte/MIA (só testado numa única raid até agora). Categoria: 🟡 débito técnico.

**Cross-refs:**
- Resolve, de fato, o item `001-reload-swap-sem-espaco` que a Sessão 8 havia marcado como fechado prematuramente (o fallback CR-01-01 não cobria o cenário real).
- Depende do fix `003-magazine-swap-inplace-fix` do FIKA (`mods/FIKA/memory/sessions.md` Sessão 3) para a segurança do Swap cru em arma empunhada — sem aquele fix, esta correção reintroduziria `GClass1561` no Headless.

---

## 2026-09-08 04:12 (GMT-3) — Sessão 9b: Diagnóstico de mão travada em terceiro (drag-and-drop de carregador colide com cura de aliado)

**Tema central:** Relato de um jogador da sessão do usuário (não o próprio usuário): depois de curar um aliado (`TRL-ImmersiveCombatMedicine`) e, em seguida, arrastar um carregador pra cima da própria arma equipada (`WeaponApplyPatch`, recurso já existente e confirmado funcionando em outros cenários), a arma "sumiu" e a mão ficou travada — nem trocar de slot nem o botão de emergência do `HandsAreNotBusy` (END) resolveram. Investigação por análise de código cruzada entre 3 mods (UIFixes, FIKA, TRL-ImmersiveCombatMedicine); log do lado do relator (cliente) disponível, log do lado do usuário (Host) **não continha essa raid** (mesmo o jogador aparecendo em outras raids do arquivo — sessão específica não capturada, possivelmente sobrescrita).

**Decisões-chave:**
- [Causa raiz — gap no fix `003` do FIKA, não bug do UIFixes]: `TRL-ImmersiveCombatMedicine` finaliza uma cura chamando `ForceFinishAnimation()` → `method_9` do `ObservedMedsControllerClass` (`BandAidController.cs:625`) — a limpeza nativa do jogo que devolve a arma pras mãos do médico, disparando um `inOutHandsProcess` (Begin) pra arma no Host. O item que abriu esse Begin é o item de cura (bandagem/CMS), não um carregador. `ObservedInventoryController.IsSelfReferentialMagazineSwap` (fix `003` do FIKA) só tolera a colisão quando `movedItem is MagazineItemClass` — como quem abriu foi o item de cura, a condição falha e o Host rejeita o swap do carregador (que veio logo em seguida) com `GClass1561` de verdade. O cliente já tinha aplicado a troca localmente (Swap otimista), gerando a mesma divergência client/server (`server status: Failed / client status: Succeeded`) já vista antes — e travando o "Default Inventory" do jogador no Host, por isso nem troca de slot nem END resolveram (ambos dependem de operação aceita pelo Host).
- [Escopo do fix — não é aqui]: o código deste mod (`WeaponApplyPatch`, `SwapPatches.cs:840`) não precisa de nenhuma mudança — ele já delega corretamente pro pipeline nativo de Swap. O fix correto é ampliar `IsSelfReferentialMagazineSwap` no FIKA pra tolerar qualquer transição de mãos recente na MESMA arma do MESMO jogador (não só quando aberta por um carregador), preservando a proteção real (bloquear colisão entre jogadores DIFERENTES). Registrado como `mods/FIKA/backlog/004-colisao-cura-swap-magazine` — pasta criada, spec ainda não escrita (usuário pediu pra parquear).

**Lições / hipóteses descartadas:**
- Hipótese "é uma incompatibilidade direta entre UIFixes e TRL-ImmersiveCombatMedicine" (levantada pelo usuário) — refinada: os dois mods não conflitam entre si diretamente; o problema é que uma proteção do FIKA (`IsSelfReferentialMagazineSwap`) foi escrita estreita demais (só cobre magazine-vs-magazine) e qualquer AÇÃO NÃO RELACIONADA A CARREGADOR que reequipe a arma logo antes de um swap de carregador vai disparar o mesmo sintoma — cura é só o primeiro caso observado, não a causa raiz isolada.
- Tentativa de correlacionar via log do Host descartada como caminho principal — o log fornecido (21k linhas, cobrindo várias raids do mesmo jogador) não continha os identificadores exatos da raid do incidente; a causa raiz foi confirmada por leitura de código nos 3 mods, não por correlação de log.

**Atividade cronológica:**
1. Lido o log do cliente do relator — identificado `[ReceiveStatusFromServer]: ... Client operation rejected by server: 91 - OperationType: SwapOperationClass` e `status mismatch: server status: Failed client status: Succeeded`, com timing logo após `HealRoutine: UseTime TERMINOU`.
2. Buscado o log do Host (`E:\Tarkov Red Line\BepInEx\LogOutput.log`, 21988 linhas) pelos mesmos identificadores (item/arma/profile IDs, `SwapOperationClass`, `currently being modified`) — zero ocorrências; jogador aparece em outras raids do arquivo, mas não nessa específica.
3. Lido `TRL-ImmersiveCombatMedicine/modded-V3(review)/Patches/Medical/BandAidController.cs` — confirmado que `ForceFinishAnimation()` chama `method_9` (cleanup nativo) ao fim da cura, que reequipa a arma.
4. Relido `ObservedInventoryController.IsSelfReferentialMagazineSwap` (fix `003` do FIKA) — confirmado que a checagem `movedItem is MagazineItemClass` exclui exatamente esse caso.
5. Explicado o achado ao usuário (resumo técnico + resumo leigo) e criado `mods/FIKA/backlog/004-colisao-cura-swap-magazine` a pedido do usuário — pasta registrada, sem spec (parqueado pra retomar depois).

**Pendências abertas nesta sessão:**
- [P-9.3] Acompanhar `mods/FIKA/backlog/004-colisao-cura-swap-magazine` até ter spec/fix — ver bloco de pendências no topo. Categoria: 🟡 débito técnico / cross-mod.

**Cross-refs:**
- Gap no fix `003-magazine-swap-inplace-fix` do FIKA (`mods/FIKA/memory/sessions.md` Sessão 3) — mesma família de proteção (`inOutHandsProcess`/`GClass1561`), colisão não coberta.
- Fix propriamente dito vive inteiramente em `mods/FIKA/`, não em `mods/UIFixes/` — registrado aqui só porque a investigação partiu de um recurso deste mod (`WeaponApplyPatch`).

---

## 2026-09-06 23:34 (GMT-3) — Sessão 8: Fix reload-swap sem espaço (item 001) + fix pontual do EmptySlotMenuTrigger e Release v5.3.23

**Tema central:** Dois problemas distintos resolvidos na mesma sessão: (1) troca de magazine no mesmo slot ao recarregar com "R" não funcionava quando o colete/bolsos estavam sem espaço livre (item de backlog `001-reload-swap-sem-espaco`); (2) busca por slot vazio (`EnableSlotSearch`) parou de responder ao botão direito, bug isolado sem relação com o item 001.

**Decisões-chave:**
- [Causa raiz item 001]: `GetPrioritizedGridsForUnloadedObject(false)` (`GClass3372.cs:136-152`, motor do EFT) **nunca considera a mochila** na busca de vaga pro carregador antigo. Se o carregador novo veio da mochila, ou colete+bolsos já estão sem espaço, a vaga que ele acabou de deixar livre nunca é vista pela busca — `SwapIfNoSpacePatch` (`ReloadInPlacePatches.cs`) cai no comportamento padrão do jogo (derruba no chão).
- [Fix item 001]: adicionado fallback checando `magAddress` (endereço exato de onde o carregador novo saiu) diretamente via `GridItemAddress.Grid.FindLocationForItem`, **só quando a busca ampla já falhou** — não muda a prioridade do caso que já funcionava (`AlwaysSwapMags` desligado + vaga livre em outro lugar). Ref: `ReloadInPlacePatches.cs:192-206`.
- [Confirmado com evidência — double-R preservado]: `Class1730.TranslateCommand` (`Class1730.cs:430-442`) despacha `ECommand.ReloadWeapon` (recarga simples, "R") e `ECommand.QuickReloadWeapon` (recarga rápida, double-R) para dois métodos completamente distintos (`ReloadMag` vs `QuickReloadMag`) — decidido pelo próprio sistema de input do jogo, antes de qualquer patch nosso rodar. `SwapIfNoSpacePatch` só intercepta `ReloadMag`; o double-R (derruba o carregador de propósito, pra reload mais rápido) continua garantidamente intocado.
- [Bug separado — `EmptySlotMenuTrigger`]: encontrado numa sessão anterior sem registro em memória, um código adicionando `enabled = false`/`enabled = true` ao componente (`Awake`/`Init` desligam, só `OnPointerEnter` religa). No Unity, um `MonoBehaviour` desabilitado não recebe `OnPointerEnter`/`OnPointerClick` do EventSystem — o componente nasce desligado e nunca mais liga, porque o único jeito de religar dependia do evento que só chega se já estiver ligado (deadlock circular). Corrigido revertendo pro comportamento do `original/` (sem a lógica de `enabled`).
- [Investigação de mods de terceiros — descartados como causa]: usuário achou que o bug do slot vazio era do mod `LetMeRightClick` (recém-adicionado ao repo). Investigação de código mostrou que **não é** — `LetMeRightClick` só remove a trava "can't open context menu while searching" via transpiler em `ItemUiContext.ShowContextMenu` (conferido IL a IL contra o assembly atual — bate exato, nada desatualizado). `WeaponCamoAndStickers` (também adicionado) só adiciona uma entrada "APPLY PAINT" via Postfix aditivo em `GetItemContextInteractions` — sem conflito com os outros mods que tocam o mesmo método.

**Lições / hipóteses descartadas:**
- Hipótese "checagem prioritária por `magAddress` antes da busca ampla" (1ª versão do fix do item 001) descartada na review técnica (`PA-01-01`) — mudaria a prioridade do caso que já funciona hoje. Corrigido pra fallback (só age quando a busca ampla já falhou).
- Hipótese "conflito entre os 3 mods que patcham `ItemUiContext.GetItemContextInteractions`" (LetMeRightClick, WeaponCamoAndStickers, MaterialEditor) descartada como causa do bug do slot vazio — nenhum deles é responsável; causa real era um bug isolado, não relacionado, dentro do próprio UIFixes modded.
- `graphify` (ferramenta de grafo de código) estava com um install órfão quebrado nesta máquina (executáveis presentes mas não registrados em `uv tool list`) — resolvido com `uv tool install graphifyy --force`. Não é um problema do repo, é ambiente local.

**Atividade cronológica:**
1. Ciclo completo de backlog (spec → spec técnica → review → `/code-mod` → `/code-review` → `/apply-code-review`) pro item `001-reload-swap-sem-espaco`.
2. Investigação e correção direta (fora do ciclo formal) do bug do `EmptySlotMenuTrigger`.
3. Adicionados ao repo 2 mods de terceiros (`LetMeRightClick`, `WeaponCamoAndStickers`) via `/add-mod-repo-for-modding`, usados na investigação do bug de botão direito.
4. `Tyfon.UIFixes.dll` v5.3.23 compilado localmente (`mods/UIFixes/builds/`), sem instalação automática no jogo — por pedido explícito do usuário, builds ficam só locais a partir de agora.

**Pendências abertas nesta sessão:**
- [P-8.1] Limpar `FikaActiveWeaponMagSwapPatch` (patch no alvo errado, hoje inútil). Categoria: 🟢 ideia.
- [P-8.2] Validar in-game o fix do `EmptySlotMenuTrigger`. Categoria: 🟡 débito técnico.

**Cross-refs:**
- Trabalho paralelo no mesmo dia: ver `mods/FIKA/memory/sessions.md` 2026-09-06 Sessão 3 (item `003-magazine-swap-inplace-fix` — causa raiz relacionada, mesma investigação de `GClass1561`/`inOutHandsProcess`, resolvida do lado do FIKA).

---

## 2026-09-06 — Sessão: Swap In-Place 1-para-1 Seguro com FIKA Headless e Release v5.3.21

**Tema central:** Viabilização do drag-and-drop de carregadores ocupando o mesmo slot de inventário (Swap 1-para-1) em armas empunhadas em partidas Coop com FIKA Headless sem causar rejeição de inventário ou travamento do gatilho.

**Decisões-chave:**
1. **Identificação da Causa Raiz no Headless:**
   - Descompilado `TraderControllerClass.CheckItemAction` e rastreado `GClass1561` ("Cannot apply {Item_0} because {Item_1} is currently being modified").
   - O Headless rejeitava `InventoryPacket` com `SwapOperationClass` porque o jogador estava com a arma ativa nas mãos (`inOutHandsProcess`).
2. **Patch Cirúrgico de Desbloqueio (`FikaActiveWeaponMagSwapPatch`):**
   - Intercepta `TraderControllerClass.CheckItemAction` em Postfix.
   - Quando `GClass1561` for acusado em uma operação envolvendo `MagazineItemClass` ou slot de arma, zera o erro (`__result = default`), permitindo que a transação de inventário seja executada e confirmada (`OperationCallbackPacket(Succeeded)`) no Headless e no Host.
3. **Pipeline Canônico de Swap no Mesmo Slot (`ActiveWeaponMagDropPatch`):**
   - Mantém o drop despachando através de `InteractionsHandlerClass.Swap`, garantindo que o carregador velho assuma com precisão o slot onde estava o carregador novo.
4. **SemVer & Build:**
   - Bump para `5.3.21` em `Shared.props`, `mod.json` e `sessions.md`.
   - Compilação de toda a solução (`UIFixes.sln`) em Release.

---

## 2026-09-06 — Sessão: Instrumentação Diagnóstica do Drag-and-Drop em Coop e Release v5.3.20

**Tema central:** Inclusão de logs diagnósticos detalhados para rastrear no console do BepInEx exatamente como o `ActiveWeaponMagDropPatch` está avaliando o estado das mãos e do controller no cliente FIKA durante partidas Coop com Headless.

**Decisões-chave:**
1. **Comparação Infalível por MongoID:**
   - Em vez de comparar ponteiros de instância (`!=`), utiliza `firearmController.Item.Id == targetWeapon.Id`, prevenindo falsos negativos decorrentes de clones de UI do Tarkov.
2. **Resolução de Endereço Seguro:**
   - `ItemAddress magAddress = magazine.CurrentAddress ?? magazine.Parent`.
3. **Delegação ao `ReloadMag` do Controller:**
   - Removido o `if (!firearmController.CanStartReload()) return false;` prévio, permitindo que o `firearmController.ReloadMag` execute o seu `ForceStopInteractions()` nativo e logando o estado de `CanStartReload` e `WaitingForCallback`.
4. **SemVer & Build:**
   - Bump para `5.3.20` em `Shared.props` e `mod.json`.
   - Compilação de toda a solução (`UIFixes.sln`) em Release.

---

## 2026-09-06 — Sessão: Correção de Desync no Drag-and-Drop de Magazine em Coop / Headless e Release v5.3.19

**Tema central:** Eliminação definitiva do desync silencioso de recarga por drag-and-drop de magazine em clientes conectados a servidores Headless / Coop no FIKA.

**Decisões-chave:**
1. **Causa Raiz Comprovada no FIKA:**
   - Ao executar `InteractionsHandlerClass.Swap` no drop em arma ativa nas mãos, o `SlotView.AcceptItem` chamava `ItemController.RunNetworkTransaction`, tentando desequipar/modificar a arma via pacote de inventário ao mesmo tempo que as mãos estavam ativas.
   - O servidor Headless travava o inventário com "Default Inventory is currently being modified". No cliente, o `FikaPlayer` ficava com `WaitingForCallback = true`, bloqueando o gatilho silenciosamente em `CanPressTrigger()`.
2. **Interceptação no Ponto de Drop (`ActiveWeaponMagDropPatch` em `SwapPatches.cs`):**
   - Intercepta `SlotView.AcceptItem` via Prefix.
   - Se o item for `MagazineItemClass` e o slot pertencer à arma ativa em mãos (`firearmController.Item == targetWeapon`):
     - Cancela o cursor visual de drag via `itemContext.DragCancelled()`.
     - Chama `firearmController.ReloadMag(magazine, magazine.CurrentAddress, null)` para iniciar a FSM canônica e transmitir o `ReloadMagPacket` oficial ao Headless.
     - Retorna `false` e define `__result = Task.CompletedTask`, suprimindo a chamada de `ItemController.RunNetworkTransaction`.
   - Se a arma for guardada (costas/coldre enquanto outra está em mãos) ou fora de raid no Stash: deixa o fluxo padrão rodar (`return true`), mantendo o swap de inventário instantâneo.
3. **SemVer & Build:**
   - Bump para `5.3.19` em `Shared.props` e `mod.json`.
   - Compilação de toda a solução (`UIFixes.sln`) em Release.

---

## 2026-09-06 — Sessão: Drag-and-Drop de Magazine nos 3 Slots de Armas e Release v5.3.18

**Tema central:** Habilitação do drag-and-drop de carregadores diretamente no corpo da arma nos três slots de armas do personagem (Bandoleira, Costas e Coldre), replicando o funcionamento canônico com animação e swap 1-para-1 testado com sucesso no Inspecionar.

**Decisões-chave:**
1. **Unificação com o fluxo do Inspecionar (`WeaponApplyPatch` em `SwapPatches.cs`):**
   - Removida a `NoopOperation` temporária (que retornava `CanExecute => false` e fazia `SlotView.AcceptItem` abortar imediatamente no drop).
   - `WeaponApplyPatch.Postfix` agora retorna diretamente o resultado de `InteractionsHandlerClass.Swap(item, currentMagAddress, magazineSlot.ContainedItem, itemAddress, itemController, simulate)`.
   - O `SlotView.AcceptItem` do EFT recebe uma `SwapOperationClass` válida com `CanExecute = true` tanto na simulação (hover verde) quanto no drop, encaminhando para `ItemController.RunNetworkTransaction`.
2. **Suporte Universal aos 3 Slots (`FirstPrimaryWeapon`, `SecondPrimaryWeapon` e `Holster`):**
   - Todas as armas equipadas nesses 3 slots herdam da classe `Weapon`, de modo que o `Weapon.Apply` unifica o tratamento para qualquer uma delas.
   - Se a arma do slot for a arma empunhada no momento (mãos), o EFT despacha a FSM canônica `FirearmInsertedMagState` (`GClass2039`) realizando a animação e o swap no colete/bolso.
   - Se a arma for guardada (costas/coldre enquanto outra está em mãos), realiza o swap silencioso e instantâneo no inventário.
3. **SemVer & Build:**
   - Bump para `5.3.18` em `Shared.props` e `mod.json`.
   - Compilação de toda a solução (`UIFixes.sln`) em Release.

---

## 2026-09-06 — Sessão: Reload In-Place FIKA Safe e Release v5.3.17

**Tema central:** Eliminação do desync / carregador piscando no FIKA Headless ao arrastar carregador sobre arma ativa no inventário e correção da ordenação de slots no reload in-place.

**Decisões-chave:**
1. **Eliminação de Swap cru em arma ativa (`WeaponApplyPatch` em `SwapPatches.cs`):**
   - Ao arrastar um magazine sobre arma empunhada (`player.HandsController is Player.FirearmController firearmController && firearmController.Item == __instance`), não despacha mais `InteractionsHandlerClass.Swap`.
   - Em vez disso, no `simulate = false`, aciona `firearmController.ReloadMag(magazine, itemAddress, null)`, utilizando o canal de animação canônico do jogo e o pacote `ReloadMagPacket` do FIKA.
   - Retorna uma `NoopOperation : IRaiseEvents` com `CanExecute(controller) => false`. Isso permite que o UI do EFT trate a operação como aceita visualmente (sem snapback com erro), mas faz o `TryRunNetworkTransaction` ignorar a execução de rede de inventário crua (`Can not execute`), prevenindo transações rejeitadas pelo Headless.
2. **Correção de Double-Sort em LINQ (`SwapIfNoSpacePatch` em `ReloadInPlacePatches.cs`):**
   - O código anterior executava dois `OrderBy` sucessivos, onde o segundo sobrescrevia o primeiro.
   - Ajustado para `OrderByDescending(address => Settings.AlwaysSwapMags.Value && address.Equals(magAddress)).ThenBy(address => address.Grid.GridWidth * address.Grid.GridHeight)`.
   - Garante que a vaga de onde o carregador novo saiu seja prioritária absoluta quando `AlwaysSwapMags` estiver ativado.
3. **SemVer & Build:**
   - Bump para `5.3.17` em `Shared.props` e `mod.json`.
   - Compilação de toda a solução (`UIFixes.sln`) em Release gerando `Tyfon.UIFixes.dll`, `Tyfon.UIFixes.Net.dll` e `Tyfon.UIFixes.Server.dll` em `mods/UIFixes/builds/` com 0 erros e 0 avisos.

---

## 2026-09-05 — Sessão: Swap In-Place via SlotView/GridView Prefix e Release v5.3.15

**Tema central:** Correção do problema onde nada acontecia ao soltar o carregador sobre a arma no inventário durante a raid (após remoção da mensagem de erro de slot).

**Decisões-chave:**
1. **Causa Raiz Comprovada (`SlotView.AcceptItem`):**
   - No EFT (`SlotView.AcceptItem:811-817`), o método avaliava `ItemController.CanExecute(operation.Value)`. Com a simulação retornando `operation.Value == null`, o método abortava imediatamente.
2. **Interceptação via Prefix (`SlotViewMagReloadPatch` & `GridViewMagReloadPatch`):**
   - Intercepta `SlotView.AcceptItem` e `GridView.AcceptItem` antes da verificação vanilla de `CanExecute`.
   - Executa diretamente `firearmController.ReloadMag(mag, targetAddress, null)`.
   - Cancela o drag e retorna `false`, suprimindo o fluxo vanilla do jogo e prevenindo desyncs de inventário.
3. **Garantia de Swap In-Place (Sem cair no chão):**
   - `QuickReloadMag` eliminado. O slot de origem do novo carregador (`mag.Parent`) fica imediatamente vago e é garantido como destino do carregador antigo.
4. **SemVer & Build:** Bump para `5.3.15` em `Shared.props`. Compilação Release em `mods/UIFixes/builds/` gerada com 0 erros e 0 avisos.

---

## 2026-09-05 — Sessão: Recarga de Carregador em Arma Ativa via Drag-and-Drop em Raid e Release v5.3.14

**Tema central:** Correção da regressão e incompatibilidade de rede no FIKA Headless onde arrastar um carregador para uma arma equipada em raid ou falhava com "não tem slot disponível" (quando havia pente inserido) ou deixava o pente piscando eternamente com erro `Unable to process descriptor ... Cannot merge` (quando a arma estava sem pente).

**Decisões-chave:**
1. **Diferenciação Canônica de Armas em Mãos vs Inventário Puro (`SwapPatches.cs` - `WeaponApplyPatch`):**
   - Quando `Plugin.InRaid()` está ativo e o jogador arrasta um `MagazineItemClass` sobre a arma atualmente empunhada (`player.HandsController is IFirearmHandsController firearmController && firearmController.Item == __instance`), a operação **NÃO** pode ser executada como um `InteractionsHandlerClass.Move` ou `InteractionsHandlerClass.Swap` cru de inventário.
   - Operações cruas de inventário sobre armas empunhadas violam a FSM de mãos do EFT e geram descritores rejeitados pelo FIKA Headless.
2. **Integração com `FirearmController` / FIKA Network FSM:**
   - Em hover (`simulate == true`): Se `slot.CanAccept(mag)` e `firearmController.CanStartReload()`, retorna sucesso (`new ItemOperation((IRaiseEvents)null)`) permitindo feedback visual verde no inventário.
   - Em soltura (`simulate == false`): Calcula o endereço de retorno para o pente antigo (`GetPrioritizedGridsForUnloadedObject` ou reaproveitamento do slot de onde veio o novo pente com roll-back defensivo). Executa `firearmController.ReloadMag(mag, targetAddress, null)` (ou `QuickReloadMag` caso não haja espaço e a arma suporte reload rápido).
   - Sobrescreve `__result = new ItemOperation((IRaiseEvents)null)` para suprimir a operação crua do EFT nativo.
3. **Armas Guardadas / Stash:**
   - Armas guardadas nas costas/coldre (não ativas nas mãos) ou fora de raid no Stash continuam utilizando a lógica padrão do UIFixes (`Move` vanilla se vazio, `Swap` se ocupado).
4. **SemVer & Build:** Bump para `5.3.14` em `Shared.props`. Compilação Release em `mods/UIFixes/builds/` gerada com 0 erros e 0 avisos.
