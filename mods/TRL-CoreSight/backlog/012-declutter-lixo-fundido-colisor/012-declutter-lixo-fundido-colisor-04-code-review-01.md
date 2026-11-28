# 012 — Declutter: lixo fundido pelo jogo e Collider residual · Code Review 01

**Mod:** TRL-CoreSight
**Spec funcional:** [012-declutter-lixo-fundido-colisor-01-spec.md](012-declutter-lixo-fundido-colisor-01-spec.md)
**Spec técnica:** [012-declutter-lixo-fundido-colisor-02-spec-tech.md](012-declutter-lixo-fundido-colisor-02-spec-tech.md)
**Asbuild:** [012-declutter-lixo-fundido-colisor-05-asbuild.md](012-declutter-lixo-fundido-colisor-05-asbuild.md)
**Data:** 2026-11-23

## Resumo

> 🔴 Bloqueadores: 0 · 🟠 Fortes: 0 · 🟡 Médios: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 3 · Total: 3

## Índice

| ID | Categoria | Impacto | Título | Status |
| --- | --- | --- | --- | --- |
| CR-01-01 | C — Gap vs. spec | 🟠 Forte | Nunca confirmado em jogo se `GClass1042.Add` realmente dispara durante a raid, ou só em tempo de criação do mapa | ✅ Resolvido em 2026-11-23 |
| CR-01-02 | B — Bug latente | 🟠 Forte | Checagem de altura/volume do objeto fundido reusa heurística feita pra peça única — bounding box do objeto fundido é a união de todas as peças já fundidas naquele material | ✅ Resolvido em 2026-11-23 |
| CR-01-03 | D — Arquitetura | 🟢 Menor | `OnPieceBaked` sem proteção contra chamada duplicada pro mesmo objeto — pode criar entrada repetida em `_trackedItems` | ✅ N/A — `OnPieceBaked`/patch removidos (confirmado que o evento nunca ocorre em runtime) |

## Categorias

- **A — Crítico** · **B — Bug latente** · **C — Gap vs. spec** · **D — Arquitetura** · **E — Legibilidade** · **F — Melhoria opcional**

## Impacto

- 🔴 Bloqueador · 🟠 Forte · 🟡 Médio · 🟢 Menor

---

## Pontos

### CR-01-01 · C — Gap vs. spec · 🟠 Forte · ✅ Resolvido em 2026-11-23

**Nunca confirmado em jogo se `GClass1042.Add` realmente dispara durante a raid, ou só em tempo de criação do mapa**

**Local:** [`mods/TRL-CoreSight/modded/Patches/GarbageBakePatch.cs`](../../modded/Patches/GarbageBakePatch.cs) (todo o arquivo depende dessa premissa)

**Problema:** `GarbageEmitter.Update()` (`references/eft-decompiled/Assembly-CSharp/GarbageEmitter.cs:18-27`) reage a `Input.GetMouseButton(0)` — é claramente uma ferramenta de autoria de cena (clique do artista no Editor da Unity pra espalhar lixo), não um sistema que roda durante uma raid jogável. Isso deixa aberta a possibilidade de que o lixo dos mapas já venha **pré-fundido** desde a criação do mapa (a fusão aconteceu uma vez, em tempo de desenvolvimento do jogo, e o resultado foi salvo na cena) — nesse caso, `GClass1042.Add` **nunca** executa durante uma raid de verdade, e `GarbageBakePatch` nunca dispara.

**Por que importa:** Se for esse o caso, o item inteiro — patch, `OnPieceBaked`, desativação de `Collider`/`Renderer` do objeto fundido — simplesmente nunca executa em jogo nenhum. O mod compila, não dá erro, mas não faz nada. Isso não foi verificado nem no diagnóstico original nem durante esta implementação — é puramente inferido da leitura do decompilado.

**Sugestão:** Antes de instalar/validar este item, adicionar um log temporário de debug dentro do `Postfix` do `GarbageBakePatch` (`Plugin.LogSource?.LogInfo($"[Declutter] GClass1042.Add disparou para {obj.name}")`) e confirmar em uma raid real se essa linha aparece no log. Se nunca aparecer, o item precisa ser redesenhado em torno da varredura (aceitando o custo já identificado) ou abandonado — o patch não tem como ajudar um sistema que não roda em tempo de execução.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Confirmado em raid real (log `E:\Tarkov Red Line\BepInEx\LogOutput.log`, build de diagnóstico 0.4.21): zero disparos de `GClass1042.Add` numa raid completa, com **3.356** peças descartadas por falta de `Renderer` (fusão já consolidada antes da raid). `GarbageBakePatch.cs` removido — nunca executaria. A correção foi redesenhada em torno da varredura já existente (`TimeSlicedScanRoutine`), que já encontra peça original e objeto fundido naturalmente, sem precisar de nenhum ponto de patch.

---

### CR-01-02 · B — Bug latente · 🟠 Forte · ✅ Resolvido em 2026-11-23

**Checagem de altura/volume do objeto fundido reusa heurística feita pra peça única — bounding box do objeto fundido é a união de todas as peças já fundidas naquele material**

**Local:** [`DeclutterManager.cs:179`](../../modded/Core/DeclutterManager.cs#L179) (`EvaluateGameObject(baked, out EClutterType bakedCategory)`), checagem de bounds em [`DeclutterManager.cs:552-563`](../../modded/Core/DeclutterManager.cs#L552)

**Problema:** `OnPieceBaked` chama `EvaluateGameObject(baked, ...)` pro objeto `"Baked_mesh_..."` — a mesma função usada pra avaliar peças individuais de lixo. Essa função inclui uma checagem de volume (`DeclutterManager.cs:556-563`): rejeita o objeto se `combined.size.y > DeclutterScaleLimit` ou se tiver volume 3D grande em todos os eixos — regra pensada pra distinguir "lixo pequeno no chão" de "móvel/estrutura grande". O problema: `GClass1042.smethod_3` (`GClass1042.cs:132-196`) acumula a geometria de **todas** as peças já fundidas pra aquele `Material` num único `Mesh` compartilhado — o `Bounds` combinado do objeto fundido é a união espacial de peças que podem estar espalhadas pelo mapa inteiro, não o tamanho de uma peça só.

**Por que importa:** Num mapa com lixo do mesmo material espalhado numa área grande (o próprio diagnóstico original citou Streets/Interchange como os casos de maior ganho), o `Bounds` do objeto fundido facilmente passa de `DeclutterScaleLimit` só pela dispersão geográfica — fazendo `EvaluateGameObject` rejeitar como "estrutura grande" um objeto que é, na real, um monte de lixo cosmético pequeno espalhado. O fix silenciosamente deixaria de funcionar exatamente nos mapas onde mais importa.

**Sugestão:** Pro objeto fundido, pular as checagens de bounds/altura (seção 5 e 6 de `EvaluateGameObject`) e usar só nome/categoria + blindagem de componente protegido (seções 1-4). Mais simples: extrair um método `EvaluateByNameAndProtection(GameObject obj, out EClutterType category)` com só as seções 1-4, chamado tanto pelo fluxo de peça única (que ainda roda as seções 5-6 depois) quanto por `OnPieceBaked` pro objeto fundido (que não roda 5-6 nunca).

**Decisão:**
- `[ ]` Pendente
- `[ ]` Aceitar sugestão
- `[x]` Aceitar com modificação: pular bounds/altura direto por nome (`"Baked_mesh_"`), sem extrair método novo
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** `EvaluateGameObject` (`DeclutterManager.cs:552-567`) agora detecta `obj.name.StartsWith("Baked_mesh_", ...)` e pula a checagem de altura/volume (seção 6) pra esses objetos — mesma solução da sugestão, sem precisar extrair um método novo (um `bool isBakedMesh` adicional na mesma condição já existente de `isDecalOrParticle`).

---

### CR-01-03 · D — Arquitetura · 🟢 Menor · ✅ Resolvido em 2026-11-23

**`OnPieceBaked` sem proteção contra chamada duplicada pro mesmo objeto**

**Local:** [`DeclutterManager.cs:143-199`](../../modded/Core/DeclutterManager.cs#L143)

**Problema:** `AdditiveMeshBaker` se auto-destrói após a primeira fusão bem-sucedida (`GClass1042.cs:94-99`, `Destroy(component)` inclui o próprio `AdditiveMeshBaker`), então `Add()` roda uma vez por peça no caminho normal. Mas `Destroy()` da Unity é adiado pro fim do frame — se mais de um `FixedUpdate` rodar no mesmo frame (framerate baixo com `fixedDeltaTime` pequeno, cenário raro mas possível), `Add()` poderia disparar duas vezes pra mesma peça antes do componente sumir de fato. `OnPieceBaked` não verifica se `obj` já está em `_trackedItems` antes de adicionar uma nova entrada.

**Por que importa:** Não é crash — só cria uma entrada duplicada (mesmo `GameObject`, novo snapshot de `Collider[]`) que é processada duas vezes em varreduras completas futuras (`ApplyDeclutterStates`/`RestoreAll`). Redundância pequena, não afeta corretude visível.

**Sugestão:** Guarda simples no início de `OnPieceBaked`: `if (_trackedItems.Any(i => i.GameObject == obj)) return;` antes do passo 1 (custo aceitável, já que `OnPieceBaked` não roda em hot path de frame).

**Decisão:**
- `[ ]` Pendente
- `[ ]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[x]` Rejeitar (deferir / aceitar como dívida): N/A — `OnPieceBaked`/`GarbageBakePatch` removidos por completo (confirmado em raid que `GClass1042.Add` nunca dispara em runtime, CR-01-01); a varredura única (`TimeSlicedScanRoutine`) já é naturalmente livre de duplicação (cada objeto da árvore é visitado uma vez por scan).

---

## Histórico

| Data | Evento |
| --- | --- |
| 2026-11-23 | Code review 01 criada |
