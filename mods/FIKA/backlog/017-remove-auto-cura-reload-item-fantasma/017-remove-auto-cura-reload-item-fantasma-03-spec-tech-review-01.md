# 017 — Remove auto-cura de slot no ReloadMagPacket (item fantasma) — volta ao passthrough nativo · Review Técnica 01

**Mod:** FIKA
**Spec técnica revisada:** [017-remove-auto-cura-reload-item-fantasma-02-spec-tech.md](017-remove-auto-cura-reload-item-fantasma-02-spec-tech.md)
**Data:** 2026-09-26

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 1 · 🟢 Menores: 0 · ✅ Resolvidos: 1 · Total: 1

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| [PA-01-01](#pa-01-01--c--erro-de-lógica--🟡-importante) | C | 🟡 | `using EFT.InventoryLogic.Operations;` fica órfão após a remoção do bloco | ✅ Resolvido 2026-09-26 |

## Pontos

### PA-01-01 · C — Erro de Lógica · 🟡 Importante · ✅ Resolvido em 2026-09-26

**`using EFT.InventoryLogic.Operations;` fica órfão após a remoção do bloco**

**Problema:** Diff real confirmado entre `mods/FIKA/original/.../ReloadMagPacket.cs` e a versão atual do fork mostra que, além do bloco de auto-cura (linhas 79-107), existe uma diferença adicional: `using EFT.InventoryLogic.Operations;` (linha 4), adicionado especificamente para suportar os tipos usados dentro do bloco de auto-cura (`InteractionsHandlerClass`, `GInterface428`). A spec técnica (§2, §5) não mencionava essa linha.

**Por que importa:** Depois de remover o bloco, esse `using` fica sem uso — não quebra a compilação, mas é código morto que confunde manutenção futura (por que esse namespace está importado se nada nele é usado?).

**Sugestão:** Remover também a linha `using EFT.InventoryLogic.Operations;` do topo do arquivo, junto com o bloco de auto-cura, deixando os `using`s idênticos ao FIKA original.

**Decisão:**
- `[x]` Aceitar sugestão

**Resolução:** Sugestão aplicada — checklist de implementação (§8) atualizado.

## Histórico

| Data | Evento |
|---|---|
| 2026-09-26 | Review técnica 01 criada e achado PA-01-01 resolvido na mesma passada — sem bloqueadores pendentes |
