# 002 — diag-maos-travadas-escada · As-Built

**Mod:** Climbable Ladders
**Spec funcional:** [002-diag-maos-travadas-escada-01-spec.md](002-diag-maos-travadas-escada-01-spec.md)
**Spec técnica:** [002-diag-maos-travadas-escada-02-spec-tech.md](002-diag-maos-travadas-escada-02-spec-tech.md)
**Última review técnica:** [002-diag-maos-travadas-escada-03-spec-tech-review-01.md](002-diag-maos-travadas-escada-03-spec-tech-review-01.md)
**Build inicial:** 2026-10-24

> Documentação **pós-implementação**. Quando o conteúdo aqui diverge da spec técnica, este documento ganha.

## Arquivos alterados (build inicial)

| Ação | Path | Resumo |
| --- | --- | --- |
| CRIADO | `mods/Climbable Ladders/modded/ladders.bep/LadderHandsDiag.cs` | Diagnóstico `[Hands-Diag:Ladders]`: snapshots, resultado do reequip/fallback, "MÃO VAZIA", timeout de 3 s, `DescribeQueue` |
| MODIFICADO | `mods/Climbable Ladders/modded/ladders.bep/PlayerLadderController.cs` | `MarkExit` nos pontos de saída, `diagEntryHeight`, `CreateHandsDiag`, snapshot `fim-acao` no `OnDestroy`, snapshot `pre-normalizacao`, logs do callback e fila/status nos avisos de normalização |
| MODIFICADO | `mods/Climbable Ladders/modded/ladders.bep/Plugin.cs` | versão `1.0.8` → `1.0.9` |
| MODIFICADO | `mods/Climbable Ladders/modded/ladders.bep/tarkin.ladders.bep.csproj` | `<Version>` `1.0.8` → `1.0.9` |

Nenhuma lógica existente mudou de ordem, condição ou tempo. Únicas alterações em linhas existentes: assinatura de `SafeRestoreWeapon`/`RestoreWeaponWhenReady` (parâmetro `diag`), `_ => { }` do fallback virou lambda que só loga, e o texto de dois avisos ganhou um sufixo (o prefixo original foi preservado).

## Diferenças em relação à spec técnica

- Helper `Item(...)` renomeado para `ItemName(...)` (PA-01-03).
- `OnReequipCallback`/`OnFallbackResult` ganharam `try/catch` próprio (o lambda do callback roda dentro do EFT).
- `Classify`: ação `caiu` = soltou com Space sem avançar ≥ 0,5 m; `subiu`/`desceu` = soltou com Space após avançar ≥ 0,5 m (regra na §1 da spec técnica).

## PA-NN-MM resolvidos durante o build

| ID | Categoria · Impacto | Resumo da resolução |
| --- | --- | --- |
| PA-01-01 | C — Erro de lógica · 🟡 | Nome do item via `Template._name` (já na spec) |
| PA-01-02 | B — Edge case · 🟡 | Todo log do diag usa `Plugin.Logger?.` dentro de `try/catch` |
| PA-01-03 | C — Qualidade · 🟢 | `ItemName` |

## Build

- `dotnet build -c Release`: **0 erros, 0 avisos** (`tarkin.ladders.shared` e `tarkin.ladders.bep`), saída em `mods/Climbable Ladders/builds/client/`. DLL `tarkin.ladders.bep.dll` com versão de arquivo `1.0.9.0`; as strings `[Hands-Diag:Ladders]` estão no binário.
- **Não instalado** no jogo (sem `--install`).
- Observação de infraestrutura: `.agents/scripts/compile-mod.sh` compila o `ladders.shared` mas aborta com "DLL não gerada em …$(MSBuildProjectName).dll" porque este mod usa `$(MSBuildProjectName)` como `AssemblyName` e os `.csproj` leem `$(SPTPath)`. O build foi concluído com `SPTPath="E:/Tarkov Red Line" dotnet build modded/ladders.bep/tarkin.ladders.bep.csproj -c Release -o builds/client`. O script não foi alterado (já tem modificações locais não commitadas do usuário).
- `ladders.fika` não foi recompilado nem alterado (dependência mínima `1.0.7` continua satisfeita).

## Validação (AP-06) — pendente, in-game pelo usuário

- [ ] Copiar `tarkin.ladders.bep.dll` (e `tarkin.ladders.shared.dll`, inalterada) para o jogo e confirmar `1.0.9` no F12.
- [ ] Subir/descer/sair de uma escada sem o bug: ver a sequência `fim-acao` → `pre-normalizacao` → `pos-reequip` → `resultado-reequip OK` → `+1.5s`, sem `MÃO VAZIA`.
- [ ] Reproduzir o bug: coletar o trecho do `BepInEx/LogOutput.log` com `[Hands-Diag:Ladders]`.
- [ ] Fika: nenhuma linha `[Hands-Diag:Ladders]` para jogadores observados; sem diferença de comportamento na escada.
- [ ] raid1 → raid2 / morte na escada / alt-F4: sem erro novo no log.

## Mudanças posteriores

(vazio inicialmente — preenchido por `/apply-code-review`)

## Histórico

| Data | Evento |
| --- | --- |
| 2026-10-24 | Build concluído via `/code-mod` |
