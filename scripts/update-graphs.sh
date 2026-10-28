#!/bin/bash
# update-graphs.sh — single source of truth for (re)generating code graphs via graphify.
#
# Usage:
#   bash scripts/update-graphs.sh             # all scopes (mods + references)
#   bash scripts/update-graphs.sh <mod>       # one mod (folder name under mods/)
#   bash scripts/update-graphs.sh <ref-id>    # one reference: eft-decompiled,
#                                             #   fika-plugin, fika-server, fika-headless, spt-source,
#                                             #   spt-bigbrain, spt-waypoints
#
# How it works:
#   1. Runs `graphify update <path>` per scope (AST-only, no LLM, incremental).
#      Working output lands at <path>/graphify-out/ (gitignored).
#   2. Copies graph.json / GRAPH_REPORT.md / graph.html to references/graphs/<id>/
#      — the VERSIONED location consumed by .mcp.json and the graph-code-navigation skill.
#   Ignore rules come from .graphifyignore at repo root (overrides .gitignore so the
#   vendored, gitignored references/spt-source and fika-* ARE extracted).
#
# Commit rule: regenerated graphs are committed together with the code change that
# motivated them (see references/graphs/README.md).

set -euo pipefail

REPO_ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$REPO_ROOT"

# graphify lives in ~/.local/bin when installed via `uv tool install graphifyy`
export PATH="$HOME/.local/bin:$PATH"

GRAPHIFY_CMD="graphify"
if ! command -v graphify >/dev/null 2>&1 || ! graphify --version >/dev/null 2>&1; then
  if command -v uv >/dev/null 2>&1; then
    GRAPHIFY_CMD="uv tool run --from graphifyy graphify"
  else
    echo "❌ graphify não encontrado no PATH."
    echo "   Instale com: python -m pip install --user uv && python -m uv tool install graphifyy"
    echo "   (binários vão para ~/.local/bin — rode 'python -m uv tool update-shell' uma vez)"
    exit 1
  fi
fi

GRAPHS_DIR="references/graphs"
FILTER="${1:-}"

# scope <id> <path> — extract one scope and publish artifacts to references/graphs/<id>/
scope() {
  local id="$1" path="$2"
  if [ ! -d "$path" ]; then
    echo "⏭️  $id — pasta ausente ($path), pulando. (references gitignored: rode 'node scripts/setup-references.js')"
    return 0
  fi
  echo "▶ $id ($path)"
  local result
  result="$($GRAPHIFY_CMD update "$path" 2>&1 | grep -E "Rebuilt|No code" || true)"
  echo "$result"
  if echo "$result" | grep -qE "Rebuilt: 0 nodes|No code files found"; then
    echo "⏭️  $id — sem código-fonte (mod binário/configs?), pulando publicação."
    rm -rf "$GRAPHS_DIR/$id"  # remove publicação antiga se existir (grafo vazio é ruído)
    return 0
  fi
  local out="$path/graphify-out"
  if [ ! -f "$out/graph.json" ]; then
    echo "⚠️  $id — extração não produziu graph.json, pulando publicação."
    return 0
  fi
  # Grafo vazio (mod binário/só configs) = ruído — não publicar (checa o conteúdo, não o log,
  # porque o caminho incremental imprime "No topology changes" mesmo para grafos vazios)
  local nodes
  nodes="$(python -c "import json,sys;g=json.load(open(sys.argv[1],encoding='utf-8'));print(len(g.get('nodes') or []))" "$out/graph.json" 2>/dev/null || echo -1)"
  if [ "$nodes" = "0" ]; then
    echo "⏭️  $id — grafo com 0 nós (sem código-fonte), pulando publicação."
    rm -rf "$GRAPHS_DIR/$id"
    return 0
  fi
  mkdir -p "$GRAPHS_DIR/$id"
  cp "$out/graph.json" "$GRAPHS_DIR/$id/graph.json"
  [ -f "$out/GRAPH_REPORT.md" ] && cp "$out/GRAPH_REPORT.md" "$GRAPHS_DIR/$id/GRAPH_REPORT.md"
  # graph.html é só para grafos pequenos (visualização); acima de ~1.5MB não versiona
  # (cresce o tree sem ganho — o GRAPH_REPORT.md + graph.json cobrem a navegação).
  if [ -f "$out/graph.html" ]; then
    HTML_KB=$(du -k "$out/graph.html" | cut -f1)
    if [ "${HTML_KB:-0}" -le 1536 ]; then
      cp "$out/graph.html" "$GRAPHS_DIR/$id/graph.html"
    else
      rm -f "$GRAPHS_DIR/$id/graph.html"
      echo "  (graph.html ${HTML_KB}KB > 1.5MB — não versionado; gere local se precisar)"
    fi
  fi
  echo "  ✓ publicado em $GRAPHS_DIR/$id/"
}

matches() { [ -z "$FILTER" ] || [ "$FILTER" = "$1" ]; }

RAN=0

# Mods — auto-discovered by glob (no manual registration; /add-mod-repo-for-modding just works).
# Default fork scoped is the literal "modded/" folder. A mod that keeps several parallel
# forks (ex.: FIKA — modded, modded-V2-instavel, modded-V4, ...) can override which one
# counts as ITS graph by dropping a one-line mods/<mod>/.active-fork file with the fork's
# folder name (ex.: "modded-V4"). No rename needed, no change to any other mod's behavior.
for moddir in mods/*/; do
  mod="$(basename "$moddir")"
  matches "$mod" || continue
  fork="modded"
  if [ -f "${moddir}.active-fork" ]; then
    override="$(tr -d '[:space:]' < "${moddir}.active-fork")"
    [ -n "$override" ] && fork="$override"
  fi
  path="mods/$mod/$fork"
  [ -d "$path" ] || continue
  scope "mods/$mod" "$path"
  RAN=1
done

# References — fixed list (ids are stable for .mcp.json and the skill)
matches "eft-decompiled" && { scope "eft-decompiled" "references/eft-decompiled/Assembly-CSharp"; RAN=1; }
matches "fika-plugin"    && { scope "fika-plugin"    "references/fika-plugin";    RAN=1; }
matches "fika-server"    && { scope "fika-server"    "references/fika-server";    RAN=1; }
matches "fika-headless"  && { scope "fika-headless"  "references/fika-headless";  RAN=1; }
matches "spt-source"     && { scope "spt-source"     "references/spt-source";     RAN=1; }
matches "spt-bigbrain"   && { scope "spt-bigbrain"   "references/spt-bigbrain";   RAN=1; }
matches "spt-waypoints"  && { scope "spt-waypoints"  "references/SPT-Waypoints-1.8.2"; RAN=1; }

if [ "$RAN" = "0" ]; then
  echo "❌ Escopo '$FILTER' não encontrado. Use um nome de mod (pasta em mods/) ou:"
  echo "   eft-decompiled · fika-plugin · fika-server · fika-headless · spt-source · spt-bigbrain · spt-waypoints"
  exit 1
fi

echo "✓ Grafos atualizados. Commitar references/graphs/ junto com a mudança de código que motivou."
