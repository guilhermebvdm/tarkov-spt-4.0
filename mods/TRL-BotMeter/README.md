# TRL-BotMeter

**Versão base:** 0.1.0 · **Licença:** MIT · **SPT:** 4.0.13 · **EFT:** 0.16.9
**Tipo:** mod cliente (BepInEx / C#), **só de medição** (não altera o comportamento do jogo).

---

## O que é

Medidor de desempenho da IA dos bots. Em cada raid, registra em um arquivo local quanto tempo cada parte da IA gasta por frame (cérebro vanilla, SAIN, pathfinding, visão, audição, entre outras), junto com o número de bots, os maiores picos de frame e o uso de memória.

Os dados servem para decidir **o que construir primeiro no [TRL-Cortex](../TRL-Cortex/README.md)** (substituto do SAIN, com desempenho como meta principal) e para saber, com número, onde o custo da IA está. O medidor é distribuído a vários jogadores para cobrir mapas, hardwares e situações que um teste controlado não cobre.

É um mod **separado** do TRL-Cortex de propósito: quem só quer ajudar a medir instala só ele, e ele sai sem deixar rastro.

## O que ele registra e o que não registra

- **Registra:** tempos agregados por sistema (percentis a cada janela de 10 s), picos de frame com contexto (sistema ativo, número de bots, mapa), alocação de memória, contagem de bots, e o contexto da sessão (mapa, modo, versões dos mods, hardware).
- **Não registra:** nome, ID de perfil, conta ou qualquer dado pessoal. Usa só um identificador aleatório de instalação.
- **Não envia nada.** O arquivo fica na pasta do mod, e quem joga o envia manualmente, sabendo o que está nele.

> A especificação funcional do item `001` (em [`backlog/`](backlog/mod-backlog.md)) é a fonte de verdade sobre métricas, formato do arquivo e privacidade.

**Privacidade, sem rodeios:** o arquivo não leva nome de perfil, ID, nome da máquina, usuário do Windows nem endereço de rede. Leva, sim, a lista de mods instalados com a versão, o modelo de CPU e GPU, a RAM, a resolução e um identificador aleatório da instalação (que, junto com a lista de mods e o hardware, pode identificar uma instalação). Quem envia o arquivo deve saber disso.

## Instalação e uso

1. Copie a pasta `TRL-BotMeter` (com a DLL) para `BepInEx/plugins/`. A DLL é compilada com `/compile-mod TRL-BotMeter` e fica em `builds/`.
2. Jogue normalmente. Cada raid gera um arquivo em `BepInEx/plugins/TRL-BotMeter/metrics/` (padrão ligado; o F12 liga e desliga em `General > Enable Meter`).
3. Para enviar os dados, compacte a pasta `metrics` e mande à mão.

**Só funciona no build 0.16.9 (40087) do jogo.** Em outro build o medidor se desliga e avisa no log do BepInEx.

**Com o FIKA:** o FIKA envia ao servidor o nome e o hash de cada plugin. Se a configuração do servidor tiver alguma lista em `client.mods.required` ou `client.mods.optional` (arquivo `SPT/user/mods/fika-server/assets/configs/fika.jsonc`), o dono precisa pôr `com.trl.botmeter` em `optional`, e todos os jogadores que o usam precisam ter a mesma DLL. Com as duas listas vazias (o padrão), nada a fazer.

## Estrutura desta pasta

| Pasta / arquivo | Conteúdo |
|---|---|
| `modded/Client/` | Código do plugin BepInEx. |
| `tests/` | Testes das partes que não dependem do jogo (`dotnet run -c Release`), fora de `modded/` para não entrar no build do plugin. |
| `PROPRIEDADES.md` · `CHANGELOG.md` | Opções do F12 e histórico de versões. |
| `backlog/` | Itens numerados do ciclo de desenvolvimento (`NNN-<slug>/`) e o índice `mod-backlog.md`. |
| `builds/` | Binários compilados para distribuição local. |
| `memory/` | Memória viva de sessões. |
| `mod.json` | Metadados do mod para o inventário do repositório. |

Mod próprio: não tem `original/`, porque não vem de um repositório de terceiros.

## Workflow de desenvolvimento

Ciclo completo de backlog, specs, reviews, código e memória: ver [WORKFLOW.md](../../WORKFLOW.md).
