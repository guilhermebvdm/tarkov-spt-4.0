# Project FIKA — Ecossistema Cooperativo para SPT 4.0

Repositório unificado de desenvolvimento, auditoria e engenharia do **Project FIKA** para Escape From Tarkov / SPT 4.0.

O **FIKA** é a suíte definitiva para jogabilidade cooperativa no Single Player Tarkov, fornecendo infraestrutura de rede ponto-a-ponto/host-client e cliente dedicado headless, sincronização de física e balística em tempo real via UDP (LiteNetLib), compartilhamento de missões, marcação tática, reanimação e suporte a múltiplos jogadores simultâneos.

---

## 🧩 Componentes do Ecossistema

O mod FIKA é estruturado em 4 pilares modulares:

| Componente | Função Primária | Tecnologia | Localização | Versão |
| :--- | :--- | :--- | :--- | :--- |
| [**Fika-Plugin**](original/Fika-Plugin/) | Plugin Client BepInEx (`Fika.Core`), patches Harmony, HUD e rede in-game | C# / Unity / .NET 9 | `modded/Fika-Plugin/` | `v2.3.9` |
| [**Fika-Server-CSharp**](original/Fika-Server-CSharp/) | Módulo de servidor SPT para rotas HTTP, WebSockets, gerenciamento de sessões e perfis | C# / SPT Server | `modded/Fika-Server-CSharp/` | `v2.3.5` |
| [**Fika-Headless**](original/Fika-Headless/) | Cliente headless dedicado para hosting sem renderização gráfica de cliente | TypeScript / Node.js | `modded/Fika-Headless/` | `v1.4.15` |
| [**Fika Wiki**](wiki/) | Documentação técnica oficial de APIs, fluxos de rede e configurações | Markdown / GitBook | `wiki/` | `Snapshot` |

---

## 📁 Estrutura do Diretório e Estratégia de Forks

```
mods/FIKA/
├── original/                      # Snapshot oficial intocado (referência estrita upstream)
│   ├── Fika-Plugin/               # Release v2.3.9
│   ├── Fika-Server-CSharp/        # Release v2.3.5
│   └── Fika-Headless/             # Release v1.4.15
├── modded/                        # [PRODUÇÃO ESTÁVEL] Versão consolidada em uso ativo nas raids
│   ├── Fika-Plugin/               # Builds estáveis (v2.3.x)
│   ├── Fika-Server-CSharp/
│   └── Fika-Headless/
├── modded-V2-instavel/            # [HISTÓRICO] Fork abandonado — bug confirmado de item fantasma/rig
│   │                              # duplicado ao destruir/recriar GameObject na sincronização (item 018)
├── modded-V3-instavel/            # [HISTÓRICO] Fork parado na v2.3.25 — Watchdog Passivo (item 022) do
│   │                              # Gemini, nunca validado em raid, desatualizado vs. modded atual
├── modded-V4/                     # [DESENVOLVIMENTO] Fork ativo (Fika.Core 2.10.6): invasão de raid
│   │                              # (Join In Progress, item 010) + itens 027–032, isolado do modded
│   │                              # até validação. Absorveu o modded-V4-teste-sync em 2026-11-17
├── wiki/                          # Documentação e especificações de rede/API oficiais
├── assets/                        # Diagramas de arquitetura e recursos visuais
├── backlog/                       # Gestão de tarefas, issues e melhorias numeradas
├── builds/                        # Binários compilados isolados do mod
├── docs/                          # Relatórios detalhados de auditoria técnica de código
│   ├── original/                  # Auditorias sobre a base original
│   ├── modded/                    # Auditorias e validações das otimizações
│   ├── README.md                  # Índice da documentação técnica
│   └── ROADMAP.md                 # Roteiro de auditoria e desenvolvimento
├── scripts/                       # Scripts utilitários de suporte e validação
├── mod.json                       # Metadados do mod e versões upstream
├── PROPRIEDADES.md                # Catálogo completo das opções BepInEx F12
└── README.md                      # Este documento
```

> ⚠️ **Decisão Arquitetural de Coexistência de Forks (atualizado 2026-10-13):**
> - `modded/` permanece como o **workspace de produção estável** em uso nas sessões de jogo e deve continuar sendo mantido. Estado atual: v2.3.31, com todos os fixes do item 023 (trava permanente + concorrência de Load/Unload + desempate + trava nativa compartilhada) e o item 024 (desync visual de busca em corpo compartilhado).
> - `modded-V2-instavel/` e `modded-V3-instavel/` são **histórico, não desenvolvimento ativo** — mantidos como referência do que foi tentado e por que foi abandonado/superado (ver `mods/FIKA/memory/sessions.md`).
> - `modded-V4/` é o **fork ativo de desenvolvimento**, criado como cópia limpa do `modded` estável (v2.3.31) especificamente para a próxima grande feature: invasão de raid / Join In Progress (item 010 family), isolado do `modded` até validação empírica exaustiva em raids reais. Lição do histórico V2 (item 018): nunca destruir/recriar `Item`/`GameObject` ao sincronizar conteúdo compartilhado — mutar a árvore existente via operações canônicas (Move/Add/Remove).
> - **2026-11-17:** o fork de teste `modded-V4-teste-sync` (itens 027–032, v2.10.6) foi migrado inteiro para `modded-V4/` copiando os 17 arquivos que diferiam (sem apagar nada). `modded-V4/` agora é a versão mais recente (2.10.6, `Fika.Core` compila com 0 erros). A pasta `modded-V4-teste-sync/` ficou idêntica e pode ser apagada quando o usuário quiser. Pendência P-19.1 (validar o item 032 em jogo) continua aberta.
> - `modded-V4/` **NÃO substitui `modded/`** até validação completa. Todo item de backlog novo voltado a essa feature deve explicitar no cabeçalho `Target / Fork: modded-V4` ou `modded` para garantir rastreabilidade.

---

## ⚙️ Configurações e Parâmetros (F12)

Para a relação completa de todas as configurações do BepInEx ConfigurationManager expostas pelo `Fika.Core`, consulte:
👉 [**PROPRIEDADES.md**](./PROPRIEDADES.md)

---

## 📚 Documentação Técnica e Auditorias

Para acompanhar a auditoria técnica de código, análise de desempenho de rede UDP, testes de garbage collection e sincronização de entidades:
👉 [**docs/README.md**](./docs/README.md) & [**docs/ROADMAP.md**](./docs/ROADMAP.md)

Para consultar a especificação completa de rede e APIs do Fika:
👉 [**wiki/advanced-features/fika-api.md**](./wiki/advanced-features/fika-api.md)
👉 [**wiki/faqandguides/advanced-how-fika-establishes-raid-connections.md**](./wiki/faqandguides/advanced-how-fika-establishes-raid-connections.md)

---

## 🛠️ Regras de Compilação e Isolamento

1. **Bump Obrigatório de Versão (SemVer):** Incrementar versão em `Plugin.cs`, `.csproj` e `package.json` antes de compilar melhorias.
2. **Isolamento Total de Builds:** Binários compilados devem ser gerados **exclusivamente** em `mods/FIKA/builds/` ou `mods/FIKA/modded/bin/Release/`. **Nunca** copie diretamente para o diretório de instalação do jogo.
