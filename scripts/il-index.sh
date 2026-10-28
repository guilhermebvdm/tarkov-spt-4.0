#!/bin/bash
# il-index.sh — wrapper for scripts/il-index (exact call index read from the IL of EFT + mod DLLs).
#
# Usage:
#   bash scripts/il-index.sh <query> [args] [options]      # e.g. callers EFT.BotOwner::UpdateManual
#   bash scripts/il-index.sh --help
#
# Builds the tool once (Release, into scripts/il-index/bin/tool/) and then runs the compiled DLL
# directly, so each query skips the `dotnet run` build check. Rebuilds automatically when a
# .cs/.csproj is newer than the build. Equivalent: dotnet run --project scripts/il-index -- <query> ...

set -euo pipefail

DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/il-index" && pwd)"
OUT="$DIR/bin/tool"
TOOL="$OUT/il-index.dll"

needs_build=0
if [[ ! -f "$TOOL" ]]; then
  needs_build=1
else
  for f in "$DIR"/*.cs "$DIR"/*.csproj; do
    if [[ "$f" -nt "$TOOL" ]]; then needs_build=1; break; fi
  done
fi

if [[ "$needs_build" == "1" ]]; then
  echo "building il-index ..." >&2
  dotnet build "$DIR/IlIndex.csproj" -c Release -o "$OUT" --nologo -v q -clp:NoSummary >&2
fi

exec dotnet "$TOOL" "$@"
