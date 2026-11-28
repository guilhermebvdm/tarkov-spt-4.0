# TRL-VolumetricSmoke

**Versão base:** 1.0.0 · **Licença:** MIT
**Origem:** Mod próprio da suíte TRL (desenvolvido do zero)

---

## O que é

Overhaul completo do sistema de fumaça para Escape from Tarkov (SPT 4.0 / Fika):
- **Modo Volumétrico (CS2 style):** Simulação de densidade em grid 3D com raymarching, interativo com vento e projéteis (para GPUs médias e fortes).
- **Modo Clássico Otimizado:** Partículas 2D suaves e graduais com física de vento para placas de entrada (ex: GTX 1050 Ti).
- **Consistência de IA e Co-op:** Visão dos bots e envelope da fumaça perfeitamente sincronizados no Fika.

## Estrutura desta pasta

| Pasta | Conteúdo |
|---|---|
| `original/` | Código fonte e projeto C# BepInEx. |
| `assets/` | Shaders, textures e recursos visuais (AssetBundles). |
| `backlog/` | Itens de backlog, especificações funcionais e técnicas. |
| `builds/` | DLLs e bundles compilados. |
| `docs/` | Documentação técnica e relatórios de arquitetura. |
| `scripts/` | Scripts auxiliares de build e teste. |
| `mod.json` | Metadados do mod. |

## Documentação Técnica e Arquitetura

- 📘 [Arquitetura Técnica — Sistema Híbrido de Fumaça Volumétrica](docs/arquitetura-fumaca-volumetrica-hibrida.md): Diagnóstico aprofundado do Assembly EFT, pipeline de shaders sem Blender, física de vento, mitigação de performance e sincronia no Fika.
- ⚙️ [Propriedades de Configuração (Menu F12)](PROPRIEDADES.md): Tabela de opções expostas no BepInEx ConfigurationManager com tooltips traduzidos.

## Workflow de desenvolvimento

Ciclo completo de backlog/specs/reviews/código/memória/grafos: ver [WORKFLOW.md](../../WORKFLOW.md).

