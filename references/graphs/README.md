# Grafos de código (graphify)

Grafos de conhecimento extraídos por [graphify](https://github.com/safishamsi/graphify) (AST via tree-sitter, **sem LLM** para código) das fontes de código do repo. **Esta pasta é VERSIONADA** — os dois PCs sincronizam via git sem regenerar.

> **Grafo = navegação, NÃO evidência.** O grafo aponta onde olhar (callers, overrides, cadeias); a prova é sempre a leitura do `arquivo.cs:linha`. Ver skill `graph-code-navigation` e `.agents/resources.md` § Hierarquia de evidência.

## Layout

| Pasta | Fonte | Conteúdo |
|---|---|---|
| `mods/<mod>/` | `mods/<mod>/modded/` (ou o fork indicado em `mods/<mod>/.active-fork`) | grafo do código do mod (evolui com `/code-mod`) |
| `eft-decompiled/` | `references/eft-decompiled/Assembly-CSharp/` | grafo do cliente EFT decompilado (~58k nós) |
| `fika-plugin/`, `fika-server/`, `fika-headless/` | `references/fika-*/` | grafos do FIKA |
| `spt-source/` | `references/spt-source/` | grafo do servidor SPT |
| `spt-bigbrain/` | `references/spt-bigbrain/` | grafo do mod DrakiaXYZ-BigBrain |
| `spt-waypoints/` | `references/SPT-Waypoints-1.8.2/` | grafo do mod DrakiaXYZ-Waypoints |

Cada pasta tem `graph.json` (dados, consumido pelo MCP e pela CLI), `GRAPH_REPORT.md` (resumo legível: comunidades, hubs) e — só para grafos pequenos — `graph.html` (visualização). O `update-graphs.sh` **não versiona `graph.html` acima de 1.5MB** (gere local com `graphify` se precisar da visualização de um grafo grande).

## Instalação (uma vez por PC — desktop `guime` e notebook `guimello`)

```bash
python -m pip install --user uv
python -m uv tool install "graphifyy[mcp]"  # pacote PyPI é "graphifyy"; o extra [mcp] é OBRIGATÓRIO p/ o graphify-mcp
                                            # (sem ele o server morre com "No module named 'mcp'" e o Claude Code mostra só "falha ao conectar")
python -m uv tool update-shell             # põe ~/.local/bin no PATH (reabrir shell)
```

Binários: `graphify` (CLI) e `graphify-mcp` (MCP server stdio).

## Regeneração — ponto único: `scripts/update-graphs.sh`

```bash
bash scripts/update-graphs.sh                       # todos os escopos
bash scripts/update-graphs.sh <mod>                 # um mod (ou via /update-mod-graph <mod>)
bash scripts/update-graphs.sh eft-decompiled        # uma reference
```

- Escopos de mods são **auto-descobertos** (`mods/<mod>/modded`) — mod novo via `/add-mod-repo-for-modding` entra sozinho. Mod com vários forks paralelos (ex.: FIKA) pode apontar qual é o ativo via `mods/<mod>/.active-fork` (uma linha com o nome da pasta, ex.: `modded-V4`) — sem isso, cai no padrão `modded/`.
- O working output fica em `<escopo>/graphify-out/` (gitignored); o script **publica** os artefatos aqui.
- Ignore rules: `.graphifyignore` na raiz (substitui o `.gitignore` para o graphify — necessário porque `spt-source`/`fika-*` são gitignored mas DEVEM entrar no grafo).
- **Quando regenerar:** após `/code-mod`/fixes num mod (→ `/update-mod-graph <mod>`); após mudança de pin no `references/manifest.json` (→ escopo da reference).
- **Regra de commit:** grafo regenerado entra **no mesmo commit (ou no imediatamente seguinte)** da mudança de código que o motivou.

## MCP (consulta estrutural nas sessões)

`.mcp.json` na raiz registra **um único** server stdio (`graphify-mcp <graph.json>`): `graphify-eft` (o grafo do EFT decompilado, estável e o mais consultado). Tools: `query_graph`, `get_node`, `get_neighbors`, `get_community`, `shortest_path`, `god_nodes`, `graph_stats`. **Grafos de mod não têm server MCP** — são consultados via CLI `graphify query/path/explain/affected --graph references/graphs/mods/<mod>/graph.json` (um pin fixo por mod apontava pro mod errado quando se trocava de mod e churnava commits entre os 2 PCs).

- **Primeiro uso em cada PC:** o Claude Code pede aprovação interativa do server do `.mcp.json` — aprovar uma vez; não é "MCP quebrado".
- **"Falha ao conectar" no `graphify-eft`:** (1) confirmar o extra `[mcp]` (`python -m uv tool install --force "graphifyy[mcp]==<versão>"`); (2) o grafo do EFT tem ~148 MB — subir o timeout de start com `setx MCP_TIMEOUT 120000` e reabrir o VS Code. Diagnóstico manual: rodar `graphify-mcp references/graphs/eft-decompiled/graph.json` e ler o stderr.
- **Limite conhecido no EFT decompilado:** chamadas para métodos de nome repetido (`ManualUpdate`, `Update`, `method_N`) ficam **parcialmente resolvidas**. Ex.: `BotOwner.UpdateManual` chama 27 subsistemas, mas o grafo mostra 10 arestas `calls` e não mostra o chamador `BotsClass.UpdateByUnity`. Ausência de aresta **não** prova ausência de chamada; confirmar com `scripts/il-index.sh` (abaixo) ou grep/leitura.
- **Trabalhando um mod específico?** Não há server MCP por mod — use o CLI `--graph references/graphs/mods/<mod>/graph.json` (a skill `graph-code-navigation` §3 documenta as queries).
- **Demais escopos** (fika, spt-source, outros mods): consultar sob demanda via CLI — `graphify query "<pergunta>" --graph references/graphs/<id>/graph.json` (também `path`, `explain`, `affected`) — ou ler o `GRAPH_REPORT.md`.
- **Cadeias entre escopos** (ex.: patch do mod → método do EFT): consultar cada grafo separadamente, ou gerar um grafo combinado com `graphify merge-graphs`.

## Grafo vs il-index (chamadas exatas)

O grafo vem do **código-fonte** (AST) e liga chamadas por nome — ótimo para **orientação** (comunidades, hubs, "onde fica o sistema X"), fraco para nomes repetidos. O [`scripts/il-index`](../../scripts/il-index/README.md) lê o **IL compilado** das DLLs (Assembly-CSharp + mods) e cada `call`/`callvirt`/`newobj`/`ldftn` aponta para o método exato:

| Use o grafo para | Use o il-index para |
|---|---|
| visão geral, comunidades, `god_nodes`, caminho conceitual A→B | `callers` / `callees` exatos (inclui chamadas entre assemblies, ex. mod → EFT) |
| achar candidatos por conceito/label | `overrides` de virtual/abstrato (AP-03), `field` (quem escreve/lê), `events` (`+=` sem `-=`), `cross` (o que um mod usa do EFT) |

```bash
bash scripts/il-index.sh callers EFT.BotOwner::UpdateManual        # → BotsClass::UpdateByUnity
bash scripts/il-index.sh overrides 'AICoreLayerClass`1::ShallUseNow'
```

Os dois **apontam**; a evidência continua sendo o `arquivo.cs:linha`.

## Notas

- Grafos de `spt-source`/`fika-*` referenciam fontes **gitignored** — num clone fresco, rode `node scripts/setup-references.js` antes de confiar nos paths apontados.
- `graph.json` do eft-decompiled tem ~46MB (<100MB do GitHub). Se algum grafo estourar 100MB, migrar para git LFS ou reduzir escopo.
- **Wiki:** fora dos grafos por ora — o pipeline de markdown do graphify usa LLM (requer API key, ex. `GEMINI_API_KEY`) e a wiki é CC BY-NC-ND (derivado versionado só se o repo for privado). Decisão pendente registrada na memória repo-wide. ⚠️ Ao rodar a amostra, lembrar que o `.graphifyignore` da raiz exclui `wiki/` e `*.md` — será preciso override pontual.
- **Mods sem código-fonte** (só DLL/configs em `modded/`, ex. RZCustomProfiles) não geram grafo — o `update-graphs.sh` pula a publicação quando a extração retorna 0 nós.
