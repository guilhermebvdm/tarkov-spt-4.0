# BodyCamera

**Versão base:** 1.1.0 · **Licença:** MIT
**Upstream:** https://github.com/RedSparrow1337/BodyCamera.git @ `246ba4e1414dd8f91edfde0dc30c3d09dbbfa8dd` (branch `main`; a tag `v1.1.0` aponta para o commit do 1.0.0)
**Forge:** — (mod de RedSparrow1337; sem Forge)

---

## O que é

Mod cliente (BepInEx) de RedSparrow1337 que transforma a visão em primeira pessoa numa câmera corporal presa ao peito: lente olho de peixe, borrão, vinheta, sobreposição com relógio e bateria, sons de respiração e de equipamento, e mira livre com zona morta (a câmera ou a arma fica atrás da mira). Configurável pelo menu F8.

Esta pasta é um port do 1.1.0 (feito para o SPT 4.1.6) para o SPT 4.0.13, só com troca de nomes do EFT. `modded/` é o port; `modded-V2/` é a cópia onde roda a auditoria. Detalhes em [backlog/001](backlog/001-port-spt-41-to-40/001-port-spt-41-to-40-05-asbuild.md).

## Estrutura desta pasta

| Pasta | Conteúdo |
|---|---|
| `original/` | Clone do repositório oficial, sem `.git`. **Não modificar.** Referência intocada usada para diff e atualizações. |
| `modded/` | Cópia de trabalho. Modificações vão aqui. |
| `assets/` | Imagens, prints, documentação externa. |
| `backlog/` | Ideias, bugs, próximos passos. |
| `builds/` | Builds geradas para distribuição. |
| `scripts/` | Scripts auxiliares específicos deste mod. |
| `mod.json` | Metadados machine-readable (alimenta o inventário de mods). |

## Workflow de desenvolvimento

Ciclo completo de backlog/specs/reviews/código/memória/grafos: ver [WORKFLOW.md](../../WORKFLOW.md).

## Mapa de código

Grafo do código deste mod (graphify): [`GRAPH_REPORT.md`](../../references/graphs/mods/BodyCamera/GRAPH_REPORT.md). Regenerar após mudanças: `/update-mod-graph BodyCamera` (ou `bash scripts/update-graphs.sh BodyCamera`).

## Comparar modificações com o original

```bash
diff -r mods/BodyCamera/original/ mods/BodyCamera/modded/
```

## Atualizar do upstream

Reclonar o repositório oficial e sobrescrever `original/` (sem tocar em `modded/`):

```bash
# TODO: criar /update-mod
```

Após atualizar, o diff acima mostrará suas modificações + drift do upstream.

## Build

(TODO: documentar processo de build — geralmente em `scripts/build.sh` gerando artefato em `builds/`)

---

_Adicionado em 2026-12-12T01:30:08Z_
