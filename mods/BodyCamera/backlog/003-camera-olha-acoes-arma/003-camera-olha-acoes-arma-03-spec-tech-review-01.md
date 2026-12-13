# 003 — camera-olha-acoes-arma · Review Técnica 01

**Mod:** BodyCamera (fork `modded-V2`)
**Spec técnica revisada:** [003-camera-olha-acoes-arma-02-spec-tech.md](003-camera-olha-acoes-arma-02-spec-tech.md)
**Data:** 2026-12-13

> Análise crítica da spec técnica. Cada ponto recebe um ID `PA-01-MM` (review 01, ponto MM). Resolver até zerar bloqueadores antes de `/code-mod`.

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 5 · Total: 5

Memória consultada: sem memória prévia (`mods/BodyCamera/memory/` não existe). Docs técnicos lidos: `spt-antipatterns.md` (sempre) e `spt4-vs-spt41-gclass-deobfuscation.md` (a spec cita `GClassNNNN`). Grafo `graphify-eft` fora do ar nesta sessão; conferência por leitura do `.cs`.

**Conferido e sem achado:**

- Todas as linhas do Assembly citadas na §2 da spec batem com o `.cs` (classes, `Start`, `CurrentOperation`, `ControllerGameObject`, `Interface19_0`, `Class1204`, `ReloadMode`, `RevolverItemClass`).
- Os conceitos anexados aos `GClassNNNN` batem com `consolidated-mappings.txt` (linhas 3530-3583 e 3614).
- **Cliente local:** o `ClientFirearmController` troca três operações de recarga por subclasses próprias (`Class1265 : CylinderReloadOperationClass`, `Class1266 : AmmoPackReloadInternalOneChamberOperationClass`, `Class1267 : AmmoPackReloadInternalBoltOpenOperationClass`, [ClientFirearmController.cs:80-137](../../../../references/eft-decompiled/Assembly-CSharp/EFT/ClientFirearmController.cs#L80)). Todas descendem de `GClass2015`, então o teste `op is GClass2015` da spec as pega.
- **Ferrolho depois do tiro:** a arma de ferrolho atira com `Class1268 : DefaultWeaponOperationClass` ([ClientFirearmController.cs:14](../../../../references/eft-decompiled/Assembly-CSharp/EFT/ClientFirearmController.cs#L14), [ClientFirearmController.cs:976](../../../../references/eft-decompiled/Assembly-CSharp/EFT/ClientFirearmController.cs#L976)), uma operação de tiro. Confirma que o movimento do ferrolho depois do tiro fica fora, como a spec funcional pede.
- O stub principal compilou contra o `modded-V2` (registro no histórico da spec).

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| PA-01-01 | C | 🟡 | `mod_magazine` pode acompanhar o carregador na mão, não o encaixe | ✅ Resolvido |
| PA-01-02 | C | 🟡 | Centro da arma inclui feixe de laser e lanterna | ✅ Resolvido |
| PA-01-03 | C | 🟡 | `GetType().Name` a cada quadro parado cria texto novo | ✅ Resolvido |
| PA-01-04 | B | 🟢 | Pane conhecida vira "checar câmara" | ✅ Resolvido |
| PA-01-05 | A | 🟢 | Recarga sem `mod_magazine` fica sem olhar | ✅ Resolvido |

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

### PA-01-01 · C — Erro de lógica · 🟡 Importante · ✅ Resolvido em 2026-12-13

**`mod_magazine` pode acompanhar o carregador na mão, não o encaixe**

**Problema:** a spec (§2, linha "Recarga"; §5, `Resolve` → `SetPoint(Target.MagWell, FindByName(root.transform, "mod_magazine"))`) trata `mod_magazine` como o encaixe fixo na arma. O próprio mod usa esse objeto como **o carregador** (`BodyCamMagCheck.cs:330-333` pega os `Renderer` dele para achar o topo do carregador). Se a animação de recarga move esse objeto junto com a mão, `TryAim` lê a posição dele a cada quadro e a câmera segue o carregador velho caindo e o novo chegando, em vez de olhar o encaixe. Não verificado em jogo.

**Por que importa:** o critério de aceite da recarga pede o **encaixe** dentro do círculo central no meio da animação; seguir o carregador na mão falha o critério e dá um giro grande e brusco.

**Sugestão:** em `Resolve`, guardar a posição de `mod_magazine` **relativa ao modelo da arma** no início da ação (`_local = root.transform.InverseTransformPoint(mag.position)`) e, em `TryAim`, devolver `root.transform.TransformPoint(_local)`. O ponto passa a andar com a arma e não com a mão. Fazer o mesmo para `shellport` por segurança (o custo é igual). Acrescentar ao checklist da §8: "teste em jogo da recarga com captura no meio da animação".

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Spec técnica §5: `Resolve` guarda a posição do ponto no espaço do modelo da arma (`_local`); `TryAim` converte de volta a cada quadro. Vale para `mod_magazine`, `shellport` e o carregador do Load Ammo Anim.

### PA-01-02 · C — Erro de lógica · 🟡 Importante · ✅ Resolvido em 2026-12-13

**Centro da arma inclui feixe de laser e lanterna**

**Problema:** `SetCenter` (§5) pega `root.GetComponentsInChildren<Renderer>(false)` e `TryAim` junta os limites de todos. O modelo nas mãos também tem o feixe de laser e o cone da lanterna (`WeaponManagerClass.UpdateBeams`, [WeaponManagerClass.cs:924-930](../../../../references/eft-decompiled/Assembly-CSharp/WeaponManagerClass.cs#L924)), que se estendem por metros à frente. Peças de partícula (fumaça, clarão do cano) também são `Renderer`.

**Por que importa:** com laser ou lanterna ligados na inspeção, o "centro" vai para metros à frente do cano e a câmera quase não gira; o critério da inspeção falha só com acessório ligado.

**Sugestão:** em `SetCenter`, guardar só `MeshRenderer` e `SkinnedMeshRenderer`, e descartar o que tiver `bounds.size.magnitude > 1,5 m`. Trocar no stub:
`_renderers = Array.FindAll(root.GetComponentsInChildren<Renderer>(false), r => (r is MeshRenderer || r is SkinnedMeshRenderer) && r.bounds.size.magnitude < 1.5f);` (roda uma vez por ação, não por quadro).

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Spec técnica §5: `SetCenter` guarda só `MeshRenderer`/`SkinnedMeshRenderer` com tamanho abaixo de 1,5 m.

### PA-01-03 · C — Erro de lógica · 🟡 Importante · ✅ Resolvido em 2026-12-13

**`GetType().Name` a cada quadro parado cria texto novo**

**Problema:** `IsLoadingMagazine` (§5) roda a cada quadro em que a arma não está em nenhuma ação e compara `hands.GetType().Name == "LoadAmmoBundleController"`. No Mono do Unity, ler `Type.Name` monta o texto de novo a cada chamada.

**Por que importa:** a spec funcional tem o critério "Sem custo parado"; um texto novo por quadro gera lixo de memória contínuo mesmo sem ação nenhuma.

**Sugestão:** guardar o resultado por tipo, como `BodyCamHandling._reloadOps` já faz (`BodyCamHandling.cs:256`): `Dictionary<Type, bool> _loadAmmoHands`; o nome é lido uma vez por tipo de mãos. Ou guardar o último `Type` visto e o último resultado (duas variáveis), que já basta porque o tipo das mãos muda pouco.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Spec técnica §5: `IsLoadingMagazine` guarda o último tipo de mãos visto e o resultado.

### PA-01-04 · B — Edge case · 🟢 Menor · ✅ Resolvido em 2026-12-13

**Pane conhecida vira "checar câmara"**

**Problema:** com pane de falha de disparo já conhecida, o comando de esvaziar câmara chama `CheckChamber()` em vez de examinar a pane ([Class1730.cs:874-877](../../../../references/eft-decompiled/Assembly-CSharp/Class1730.cs#L874)). A ação vira `GClass2038` com `CheckChamber` e a spec a classifica como "checar câmara", com a força do "Chamber Check Look", não do "Malfunction Look".

**Por que importa:** quem desliga só o "Malfunction Look" ainda vê o olhar nesse caso. O ponto é o mesmo (janela de ejeção), então a diferença é só qual opção controla a força.

**Sugestão:** aceitar e registrar na §7 da spec: "pane de falha de disparo já conhecida usa o 'Chamber Check Look', porque o jogo transforma o comando em checagem de câmara". Detectar o caso exigiria ler `Weapon.MalfState` a cada quadro, sem ganho que valha.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Spec técnica §7: caso registrado como comportamento aceito.

### PA-01-05 · A — Gap · 🟢 Menor · ✅ Resolvido em 2026-12-13

**Recarga sem `mod_magazine` fica sem olhar**

**Problema:** em `Resolve`, arma com carregador destacável vai direto para `FindByName(..., "mod_magazine")`; se o modelo (arma de mod, por exemplo) não tiver esse nome, `SetPoint` recebe nulo e a ação fica sem ponto. As outras ações têm reserva (janela de ejeção → centro da arma); a recarga não.

**Por que importa:** recarga de arma de mod sem `mod_magazine` não olha para lugar nenhum, enquanto checar câmara na mesma arma olha.

**Sugestão:** na recarga, quando `mod_magazine` não existir, cair em `SetEjectionPortOrCenter(root, weapon)`, a mesma reserva das outras ações. O aviso de "ponto não encontrado" continua só quando nem o centro existe.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Spec técnica §5: recarga sem `mod_magazine` cai em `SetEjectionPortOrCenter`.

---

## Histórico

| Data | Evento |
|---|---|
| 2026-12-13 | Review 01 criada via `/review-technical-spec` — 0 🔴, 3 🟡, 2 🟢 |
| 2026-12-13 | Usuário aceitou as 5 sugestões; spec técnica atualizada |
