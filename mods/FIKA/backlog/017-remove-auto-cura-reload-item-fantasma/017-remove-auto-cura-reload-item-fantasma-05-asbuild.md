# 017 — Remove auto-cura de slot no ReloadMagPacket (item fantasma) — volta ao passthrough nativo · As-Built

**Mod:** FIKA
**Spec funcional:** [017-remove-auto-cura-reload-item-fantasma-01-spec.md](017-remove-auto-cura-reload-item-fantasma-01-spec.md)
**Spec técnica:** [017-remove-auto-cura-reload-item-fantasma-02-spec-tech.md](017-remove-auto-cura-reload-item-fantasma-02-spec-tech.md)
**Última review técnica:** [017-remove-auto-cura-reload-item-fantasma-03-spec-tech-review-01.md](017-remove-auto-cura-reload-item-fantasma-03-spec-tech-review-01.md)
**Build inicial:** 2026-09-26

> Documentação **pós-implementação**.

## Arquivos alterados (build inicial)

| Ação | Path | Resumo |
| --- | --- | --- |
| MODIFICADO | `mods/FIKA/modded-V2-instavel/Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadMagPacket.cs` | Removido o bloco de "Auto-Cura de Slot" do item 012 e o `using EFT.InventoryLogic.Operations;` órfão — arquivo confirmado por diff como idêntico ao FIKA original (`mods/FIKA/original/...`), exceto BOM e comentário de rastreabilidade `// ref: item 017`. |
| MODIFICADO | `mods/FIKA/modded-V2-instavel/Fika-Plugin/Fika.Core/FikaPlugin.cs` | Bump de versão `FikaVersion` 2.4.7 → 2.4.8 (patch, fix de bug). |
| MODIFICADO | `mods/FIKA/modded-V2-instavel/Fika-Plugin/Fika.Core/Fika.Core.csproj` | `<Version>` acompanha o bump acima (2.4.8). |

## PA-NN-MM resolvidos durante o build

| ID | Categoria · Impacto | Resumo da resolução |
| --- | --- | --- |
| PA-01-01 | C — Erro de Lógica · 🟡 | `using EFT.InventoryLogic.Operations;` (órfão após a remoção do bloco) também removido, confirmado por diff que essa era a única outra diferença além do bloco de auto-cura em si. |

## Mudanças posteriores

(vazio inicialmente — preenchido por `/apply-code-review`)

## Histórico

| Data | Evento |
| --- | --- |
| 2026-09-26 | Build concluído via `/code-mod` — `Fika.Core` v2.4.8 (fork `modded-V2-instavel`) — arquivo confirmado idêntico ao FIKA original por diff |
