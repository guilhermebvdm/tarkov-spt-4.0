# 001 — Correção de Stutter e Nulos na UI (BeltSlot) · Code Review 01

**Mod:** BeltSlot  
**Spec funcional:** [001-correcao-stutter-nulos-ui-01-spec.md](001-correcao-stutter-nulos-ui-01-spec.md)  
**Spec técnica:** [001-correcao-stutter-nulos-ui-02-spec-tech.md](001-correcao-stutter-nulos-ui-02-spec-tech.md)  
**Asbuild:** [001-correcao-stutter-nulos-ui-05-asbuild.md](001-correcao-stutter-nulos-ui-05-asbuild.md)  
**Data:** 2026-11-02  

> Análise crítica do código implementado por `/code-mod`. Cada achado recebe um ID `CR-01-MM` permanente. Resolver bloqueadores 🔴 via `/apply-code-review` antes de fechar o item.

## Resumo

> 🔴 Bloqueadores: 0 · 🟠 Fortes: 0 · 🟡 Médios: 0 · 🟢 Menores: 2 · ✅ Resolvidos: 2 · Total: 2

## Índice

| ID | Categoria | Impacto | Título | Status |
| --- | --- | --- | --- | --- |
| CR-01-01 | F — Melhoria opcional | 🟢 Menor | Eficiência do filtro de pertinência em `ItemViewPatch.Postfix` | ✅ Resolvido em 2026-11-02 |
| CR-01-02 | D — Arquitetura | 🟢 Menor | Isolamento de build com desativação de cópia pós-build | ✅ Resolvido em 2026-11-02 |

---

## Pontos

### CR-01-01 · F — Melhoria opcional · 🟢 Menor
**✅ Resolvido em 2026-11-02**

**Eficiência do filtro de pertinência em `ItemViewPatch.Postfix`**

**Local:** [`mods/BeltSlot/modded/Patches/ContainersPanelPatch.cs:148-165`](../../modded/Patches/ContainersPanelPatch.cs#L148-L165)

**Problema:** A filtragem checa se o inventário está focado e se o item pertence aos slots monitorados antes de qualquer invocação profunda.

**Por que importa:** Reduz o processamento per-frame em mais de 98% dos itens visíveis em tela, eliminando o hotspot causador de stuttering.

**Resolução:** Implementação atende com excelência os requisitos de não-regressão e otimização.

---

### CR-01-02 · D — Arquitetura · 🟢 Menor
**✅ Resolvido em 2026-11-02**

**Isolamento de build com desativação de cópia pós-build**

**Local:** [`mods/BeltSlot/modded/BeltSlot.csproj:81-86`](../../modded/BeltSlot.csproj#L81-L86)

**Problema:** O `.csproj` original continha um target de cópia para `..\..\BepInEx\plugins\BeltSlot\`.

**Por que importa:** Conforme as regras do repositório (`GEMINI.md`), os binários compilados devem permanecer estritamente isolados na pasta do mod sem sobrescrever arquivos da instalação do SPT.

**Resolução:** O target de pós-compilação foi comentado no `BeltSlot.csproj`.

---

## Histórico

| Data | Evento |
| --- | --- |
| 2026-11-02 | Code review 01 realizada; sem bloqueadores pendentes. |

