# 012 — Declutter: lixo fundido pelo jogo e Collider residual · Review Técnica 01

**Mod:** TRL-CoreSight
**Spec técnica revisada:** [012-declutter-lixo-fundido-colisor-02-spec-tech.md](012-declutter-lixo-fundido-colisor-02-spec-tech.md)
**Data:** 2026-11-23

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 3 · Total: 3

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| PA-01-01 | C — Erro de Lógica | 🔴 Bloqueador | Chamar `GClass1042.Reset()` como mitigação causaria exceção garantida na próxima fusão | ✅ Resolvido em 2026-11-23 |
| PA-01-02 | B — Edge Case | 🟡 Importante | Cache estático do jogo entre raids pode fazer a busca pelo objeto fundido nunca encontrar nada, em raids além da primeira | ✅ Resolvido em 2026-11-23 |
| PA-01-03 | C — Erro de Lógica | 🟢 Menor | Prefix lê `GetComponent<Renderer>()`; o jogo verifica especificamente `MeshRenderer` | ✅ Resolvido em 2026-11-23 |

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

### PA-01-01 · C — Erro de Lógica · 🔴 Bloqueador · ✅ Resolvido em 2026-11-23

**Chamar `GClass1042.Reset()` como mitigação causaria exceção garantida na próxima fusão**

**Problema:** A spec técnica atual não chama `GClass1042.Reset()` em nenhum lugar — mas é a correção "óbvia" que alguém (eu mesmo, numa rodada futura, ou outra sessão) tenderia a tentar diante do achado `PA-01-02` abaixo (cache entre raids nunca limpo). Registrando aqui, **antes** que isso aconteça: `Reset()` (`GClass1042.cs:65-68`) só limpa `Dictionary_0` (cache de `Mesh`), não `Dictionary_1` (cache de dados de vértice, `Class739`). Em `Add()` (`GClass1042.cs:37`), o teste de cache exige **as duas** (`Dictionary_0.ContainsKey(...) && Dictionary_1.ContainsKey(...)`). Depois de um `Reset()`, a primeira fusão de qualquer material já visto numa raid anterior cai no ramo `else` (`GClass1042.cs:42-48`), que executa `Dictionary_1.Add(sharedMaterial, @class)` — e `Dictionary<K,V>.Add` **lança `ArgumentException`** quando a chave já existe. Como `Dictionary_1` nunca foi limpo, a chave já está lá.

**Por que importa:** Essa exceção aconteceria dentro de `GClass1042.Add`, chamado a partir de `AdditiveMeshBaker.FixedUpdate` — ou seja, dentro do próprio ciclo de física do jogo, não dentro de um patch nosso protegido por `try/catch`. Um `Reset()` "corretivo" quebraria a fusão de lixo pra qualquer material repetido entre raids na mesma sessão do jogo — o oposto do que este item quer entregar.

**Sugestão:** Deixar explícito na spec (seção "Riscos e dependências") que `GClass1042.Reset()`/`Dictionary_0`/`Dictionary_1` **nunca** devem ser chamados ou limpos pelo mod — nem agora, nem como "melhoria" futura. A mitigação do cache entre raids (`PA-01-02`) é só documentar a limitação, não tentar resetar o estado do jogo.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Aviso explícito adicionado na seção "Riscos e dependências" da spec técnica, marcado 🔴, nomeando `GClass1042.cs:42-48` como o ramo que quebraria.

---

### PA-01-02 · B — Edge Case · 🟡 Importante · ✅ Resolvido em 2026-11-23

**Cache estático do jogo entre raids pode fazer a busca pelo objeto fundido nunca encontrar nada, em raids além da primeira**

**Problema:** `Dictionary_0`/`Dictionary_1` (`GClass1042.cs:22-25`) são `static` e sobrevivem entre raids dentro do mesmo processo do jogo (nunca limpos — ver `PA-01-01`). Se um `Material` já foi fundido numa raid anterior (nesta mesma sessão do jogo), a próxima vez que uma peça desse material fundir, `Add()` entra no ramo de cache-hit (`GClass1042.cs:37-41`) e **não chama `smethod_0`** — ou seja, **nenhum objeto `"Baked_mesh_..."` novo é criado nesta raid** pra esse material. A seção 1/5 da spec técnica assume que `GameObject.Find("Baked_mesh_" + obj.name)` vai encontrar algo na primeira vez que o `Material` aparece **nesta instância do `DeclutterManager`** — mas "primeira vez nesta raid" não é o mesmo que "primeira vez no processo do jogo".

**Por que importa:** Em qualquer raid que não seja a primeira da sessão, materiais já vistos antes podem nunca gerar um objeto fundido visível pra esconder — a busca por nome retorna nulo, e o item simplesmente não é tratado. Isso não é um crash, mas é um resultado incompleto que a spec não documenta — alguém testando só a primeira raid da sessão veria o fix funcionando 100%; testando a segunda raid, parcialmente.

**Sugestão:** Documentar como limitação conhecida na spec funcional (corner cases) e nesta spec técnica (seção 7): "objeto fundido pode não existir nesta raid se o Material já foi fundido numa raid anterior da mesma sessão do jogo — nesse caso, o mod não tem nada visível pra esconder, e isso é esperado." Não propor correção agora — a correção envolveria tocar no cache estático do jogo, que `PA-01-01` já mostra ser perigoso.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Documentado como limitação conhecida na seção "Riscos e dependências" da spec técnica e no corner case correspondente da spec funcional (`01-spec.md`). Nenhuma correção de código proposta — concordância com `PA-01-01`.

---

### PA-01-03 · C — Erro de Lógica · 🟢 Menor · ✅ Resolvido em 2026-11-23

**Prefix lê `GetComponent<Renderer>()`; o jogo verifica especificamente `MeshRenderer`**

**Problema:** O stub do Prefix (seção 5) usa `obj.GetComponent<Renderer>()`. `GClass1042.Add` (`GClass1042.cs:29-31`) verifica especificamente `obj.GetComponent<MeshRenderer>()` e `obj.GetComponent<MeshFilter>()` — só funde se ambos existirem. `GetComponent<Renderer>()` também encontraria outros tipos de `Renderer` (ex.: `SkinnedMeshRenderer`) que o jogo **não** trataria como fundível, levando o Prefix a capturar um `Material` que na verdade não vai ser usado por `Add()` (porque a condição do jogo não bate).

**Por que importa:** Baixo risco prático (peças de lixo cosmético normalmente não usam `SkinnedMeshRenderer`), mas é uma divergência de precisão desnecessária entre o que o patch lê e o que o jogo realmente verifica.

**Sugestão:** Trocar `GetComponent<Renderer>()` por `GetComponent<MeshRenderer>()` no Prefix, espelhando exatamente a condição de `GClass1042.Add`.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Stub do Prefix (seção 5 da spec técnica) corrigido para `GetComponent<MeshRenderer>()`.
