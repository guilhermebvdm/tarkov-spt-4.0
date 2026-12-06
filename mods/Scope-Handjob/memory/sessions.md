# Scope-Handjob — Memória de Sessões

## Estado atual (snapshot ao fim da última sessão)

- Mod vendorizado em 2026-12-05 via `/add-mod-repo-for-modding` (upstream `runrunromeo/Scope-Handjob` @ `cb6a513`, 1.3.0, alvo original SPT 4.1.6). `original/` = upstream; `modded/` = port para SPT 4.0.13.
- `modded/` = conversão do Antigravity + CR-01-01/02/03 + fix 01/02 (16 `Links` no `poses.json`). Compila: 0 erros, 0 avisos.
- Build atual: `builds/1.3.0-spt40-fix02/ScopeHandjob.dll`, 392.704 bytes, MD5 `db3d38f1…`. Não instalada por mim; o usuário instala manualmente em `BepInEx/plugins/ScopeHandjob/`.
- Validado em raid (2026-12-05): mod carrega, hooks do FIKA instalados, anel de zoom funciona numa luneta variável e na Leupold Mark 4 LR (fix 01). HHS-1 preto validado com o fix 02 (2026-12-06).
- Simulador de cobertura em `scripts/simulate.py`: 37 de 37 miras do jogo 4.0 que têm pose no mod acham a pose (resultado em `backlog/001-port-spt-41-to-40/pose-coverage-4.0.txt`).

## Pendências / próximos passos conhecidos

- ~~[P-1.1] (aberta 2026-12-05) 🔴 **Testar HHS-1 preto com a DLL do fix 02**~~ ✅ fechada 2026-12-06: usuário testou, funcionou. Encaixe fino da mão não relatado à parte. — mão deve ir ao magnificador, sem `no pose for` no log; conferir se a mão encaixa (pose feita para a lente `g33_glass` do modelo 4.1, aplicada ao magnificador inteiro `g33_pos_1` no 4.0).
- [P-1.2] (aberta 2026-12-05) 🟡 **Validar os critérios restantes da spec 01** — recarga/porta esperando a mão, zoom durante tiro automático (CR-01-02), FIKA com outro jogador, raid 1 → raid 2.
- ~~[P-1.3] (aberta 2026-12-05) 🟢 **CR-01-04**~~ ✅ aplicado 2026-12-06 (sem build ainda) — log de interação segurada mostra `vmethod_0`/`vmethod_1` em vez de `StartInteraction`/`ExecuteInteraction`; só texto.
- [P-2.1] (aberta 2026-12-06) 🟡 **Item 002 — mão visível para outros jogadores no FIKA**: código da 1.4.0 feito via `/code-mod` (compila 0 erros/0 avisos; pacotes 2429 e 41491 sem colisão). Falta: `/compile-mod`, raid solo confirmando a mão local idêntica (checklist 1 e 2), teste com dois jogadores (checklist 9), `/code-review`. Mod passa a ser obrigatório em todos os PCs, inclusive headless.
- [P-1.4] (aberta 2026-12-05) 🟢 **PA-01-01** — integrações com Stance Overhaul e PiP Disabler escritas para as versões 4.1 desses mods; não conferidas no 4.0 (falham com aviso e se desligam).

---

## 2026-12-05 02:01 (GMT-3) — Sessão 1: Revisão do port 4.1 → 4.0 do Antigravity e poses das lunetas

**Tema central:** O usuário pediu ao Antigravity a conversão do Scope Handjob (SPT 4.1.6) para o 4.0; esta sessão revisou a conversão nome a nome, montou a estrutura padrão do mod, corrigiu 3 defeitos de código e, após testes em raid, 2 rodadas de poses que não eram achadas nos modelos do jogo 4.0.

**Decisões-chave:**
- Reestruturar via `/add-mod-repo-for-modding` em vez de manter o clone solto do Antigravity — o workflow exige `original/` intocado para diff; a pasta dele foi movida para o scratchpad e o diff guardado em `backlog/001-port-spt-41-to-40/antigravity-conversion.patch`. Mesmo SHA base (`cb6a513`).
- Conferir cada troca pelo **corpo/assinatura** nos dois Assemblies (4.0 deste repo e 4.1 em `../RedLine-SPT-4.1/references/eft-decompiled/`), não pelo nome — o "0 erros" do Antigravity não prova nomes passados como texto nem pares de membros do mesmo tipo. Tabela de 36 trocas em `001-port-spt-41-to-40-02-spec-tech.md` §2.
- CR-01-01 a 03 aplicados no mesmo dia sem esperar marcação do usuário — defeitos com prova nos dois Assemblies. Ref: `001-port-spt-41-to-40-04-code-review-01.md`.
- Poses faltantes resolvidas por **dados** (`Links` no `poses.json`, mecanismo já existente no mod), não por código — mudança mínima e reversível. Ref: `06-fix-01.md`, `06-fix-02.md`.
- Manter a GUID `scopehandjob.spt416` — trocar renomearia o `.cfg` do BepInEx. Ref: PA-01-02.

**Lições / hipóteses descartadas:**
- **Conversão do Antigravity tinha 3 trocas erradas que compilam:** `"ExecuteInteraction"` em texto ficou sem trocar (`HandDriver.Grip.cs:260`, o 4.0 chama `vmethod_1`); `GenericFireOperationClass` é o `FireOperation` filho, não o `FireOperationBase` (= `GClass2028`), deixando o tiro automático (`GClass2029`) como "arma ocupada" (`HandTurns.cs:154`); `MinFov`/`MaxFov` invertidos (4.1 `MinFov = MinMaxFov.x` = 4.0 `Single_0`, prova `ScopeZoomHandler.cs:87` 4.1 × `:115` 4.0) — o anel desenhado girava ao contrário.
- **Hipótese descartada: "o port quebrou a busca de pose".** O código acha a peça certa; o que mudou foi o modelo 3D do jogo: a Battlestate renomeou o anel de zoom de 14 lunetas originais (`..._switch_LOD0` → `zoom_switch` / `switch_000_LOD0` / `switch`) e reestruturou o magnificador do HHS-1 (`g33_glass_LOD0` → `g33_pos_1_LOD0`/`g33_pos_2_LOD0`). Prova lida dos bundles do jogo instalado com UnityPy (`ScopeZoomHandler.ScopeSwitcher` via `read_typetree`).
- **Link criado só para um id de cor não basta:** a pose do HHS-1 é do tan (`5c0a2cec…`); o preto (`5c07dd12…`) dependia de `Poses.FindColourVariant`, que compara a peça gravada nas poses e **não consulta `Links`**. Todo link tem que existir para cada id de item que usa o modelo.
- Primeira varredura (peça da pose existe no modelo?) deixou passar a SIG Tango6T porque outra pose (item de mod) já usava `switch_001_LOD0`. Só o simulador que repete a escolha de peça do mod e a busca de pose pegou.

**Atividade cronológica:**
1. Diff do Antigravity lido (108 linhas, 11 arquivos); 36 trocas conferidas nos dois Assemblies; 3 defeitos achados.
2. `/add-mod-repo-for-modding` rodado; conversão copiada para `modded/`; CR-01-01/02/03 aplicados; build 1.3.0 (390.656 bytes).
3. `PROPRIEDADES.md` (22 opções F12), grafo do mod (487 nós), README, `mod.json` (`spt_version`), backlog 001 (01-spec, 02-spec-tech, 03-review-01, 04-code-review-01, 05-asbuild).
4. Teste 1 do usuário: uma luneta ok, Leupold Mark 4 LR e HHS-1 com `no pose for`. Varredura das 80 poses × modelos do jogo: 26 ok, 14 peça renomeada, 40 modelo ausente → fix 01 (14 `Links`, 392.704 bytes).
5. Teste 2: Leupold LR ok (`quick twist on zoom_switch`), HHS-1 preto não. Causa: colour variant não segue `Links`. Simulador `scripts/simulate.py` sobre todas as miras do banco de itens 4.0 + cache do servidor → fix 02 (+2 links: HHS-1 preto, Tango6T); 37/37 acham pose.

**Pendências abertas nesta sessão:**
- [P-1.1] 🔴 Testar HHS-1 preto com fix 02.
- [P-1.2] 🟡 Validar critérios restantes da spec 01.
- [P-1.3] 🟢 CR-01-04 (texto do log).
- [P-1.4] 🟢 PA-01-01 (Stance Overhaul / PiP Disabler no 4.0).

**Cross-refs:**
- Decompile 4.1 com nomes legíveis: `../RedLine-SPT-4.1/references/eft-decompiled/Assembly-CSharp/`.
- Mesmo padrão já visto com o Gemini (trabalho de outro agente que compila mas não foi conferido): candidato a lição em `docs/technical/spt-antipatterns.md` — "port 4.1→4.0: nome em texto e dados indexados por nome de peça de modelo não são conferidos pelo compilador". Não promovido; depende de aprovação.
