---
title: "Handoff — Quedas de FPS perto de AI (investigação de 2026-10-03, para continuação)"
date: 2026-10-22
status: 🟢 Vivo
authors: Guilherme, Claude (sessão de 2026-10-03)
---

# Handoff — Quedas de FPS perto de AI

Documento de passagem para quem continua a investigação. Lê-se em três camadas: o **resumo executivo** (5 minutos), o **glossário** (o que é cada peça do Tarkov SPT e de cada mod citado) e o **roteiro de continuação** (o que fazer, em que ordem, com que ferramenta).

Documentos de detalhe, nesta ordem:

1. Este handoff.
2. [Relatório completo](./relatorio-quedas-fps-perto-de-ai-2026-10-03.md): parte gerencial, parte técnica, matriz de ações e protocolo de testes.
3. [Tabelas de apoio](./anexos-profiling-2026-10-03/tabelas-de-apoio.md): candidatas descartadas, configurações, scripts.
4. Itens de backlog com a correção proposta: [VisceralCombat 010](../../mods/VisceralCombat/backlog/010-tiro-cenario-inicia-sondagem/010-tiro-cenario-inicia-sondagem-00-evidencia.md) e [TRL-StancesAndMobility 024](../../mods/stancesAndCameraPositionSPT4.0.11/backlog/024-custo-fixo-stancemanager-update/024-custo-fixo-stancemanager-update-00-evidencia.md).
5. [Prompt inicial](./prompt-inicial-quedas-fps-perto-de-ai.md) para abrir uma sessão do Claude Code já com o contexto.

---

## 1. Resumo executivo

**O problema.** O servidor roda a ~120 FPS em momentos calmos e cai para 30–40 FPS em combate perto de bots. É a principal reclamação dos jogadores.

**O que foi medido.** Duas gravações de 30 s feitas em 03/10/2026, numa raid em Customs, com o profiler do jogo (SPT Runtime Profiler). Em combate, **um frame a cada 0,2 s trava por 22 a 61 ms**, cinco vezes por segundo, durante **~7,7 s**. Isso começa **~2,5 s depois de uma bala acertar o cenário** (parede, veículo, objeto). Cada sequência dessas, que chamamos de **cadeia**, tem sempre **38 travadas**. No pior segundo o jogo entrega 35 frames.

**A causa provável.** O mod **VisceralCombat**, que dá física realista a corpos (ragdoll, empurrão de bala, desmembramento), tem uma rotina que espera o corpo parar de se mexer para "desligar" a física dele e poupar processamento. Na versão instalada (3.13.1), essa rotina:

- é disparada **também quando a bala acerta cenário**, não só corpo;
- a cada 0,2 s, por ~7,7 s, procura a "pélvis" do alvo **lendo o nome de cada peça do objeto atingido**. Num prédio ou veículo isso são milhares de peças, e a pélvis nunca é achada, então ela lê tudo de novo 38 vezes.

Em linguagem de produto: **o mod confunde a parede com um corpo e passa 7 segundos revirando o prédio inteiro, cinco vezes por segundo, procurando uma bacia que não existe.**

**Quanto custa.** As travadas ocupam 23% do tempo de uma gravação com tiroteio contínuo e 12% de outra com dois tiroteios curtos. Sem elas, o pior 1% dos frames passaria de 78 ms (13 FPS) para 29 ms (34 FPS).

**Por que "perto de AI".** Perto de bot há tiro. E quem hospeda a raid calcula as balas de todos os bots do mapa, mesmo longe. Pela leitura do código do Fika, jogadores clientes e o servidor headless recalculam as balas dos outros e também rodam a rotina; isso ainda não foi medido.

**Outros custos encontrados, menores.**

| Custo | Tamanho | Mod |
|---|---|---|
| Rotina de postura da arma rodando todo frame | 0,5 ms por frame em toda máquina; era 0,002 ms em agosto | TRL-StancesAndMobility 2.25.3 |
| Cada bot ativo no mapa, em quem hospeda | 0,3 a 0,5 ms por bot (estimado com dois pontos) | Jogo base, SAIN, Fika |

**O grau de certeza.** O ritmo, a duração, o gatilho e o custo das travadas foram **medidos**. A rotina foi **lida** no código do mod instalado. O tempo exato da rotina **não foi medido**: o profiler, no modo usado, não enxerga essa rotina. Um teste de ~30 minutos em jogo confirma ou refuta (seção 4, etapa 1).

**O que fazer.**

| # | Ação | Quem | Esforço |
|---|---|---|---|
| 1 | Teste de confirmação em jogo | quem continua | ~0,5 h |
| 2 | Decidir se desliga o VisceralCombat até a correção (opções A/B/C no relatório) | Guilherme | — |
| 3 | Trazer ao repositório o código-fonte do VisceralCombat 3.13.1 (o repositório tem a 3.12.9) | autor do mod | ~0,5 h |
| 4 | Corrigir o VisceralCombat (item 010) | autor do mod | ~3 h |
| 5 | Corrigir o TRL-StancesAndMobility (item 024) | autor do mod | ~2 h |
| 6 | Medir o custo fixo: raid sem bots, com e sem bot à vista, e como cliente | quem continua | ~1,5 h |

**Situação em 22/10/2026:** nada do roteiro foi executado desde 03/10. Nenhuma captura nova em `D:\SPT\BepInEx\profiling`. Nada foi alterado em `D:\SPT`.

---

## 2. Glossário — Tarkov SPT e os mods citados

### 2.1 O jogo e a infraestrutura

| Termo | O que é |
|---|---|
| **Escape From Tarkov (EFT)** | O jogo. Versão 0.16.9. |
| **SPT** | Projeto que roda o Tarkov offline com servidor próprio. Versão 4.0.13. O jogo fica em `D:\SPT` e o servidor em `D:\SPT\SPT`. |
| **Fika** | Mod que transforma o SPT em coop: vários jogadores na mesma raid. |
| **Raid** | Uma partida num mapa (Customs, Woods...). |
| **Host** | O processo que hospeda a raid. Ele executa a inteligência dos bots, calcula as balas de todos e envia o estado aos outros. Nas gravações de 03/10, o host era a máquina do Guilherme. |
| **Cliente** | Jogador que entra na raid de outro. Vê os bots como personagens "observados", que recebem posição pela rede. |
| **Headless** | Processo do jogo sem tela, numa máquina servidora, que hospeda a raid no lugar de um jogador. Tira do jogador o custo dos bots. |
| **Bot / AI** | Inimigo controlado pelo computador. **Bot ativo**: bot vivo cujo cérebro roda em todo frame. |
| **BepInEx** | Carregador de mods do lado do jogo. Os mods ficam em `D:\SPT\BepInEx\plugins` e a configuração de cada um em `D:\SPT\BepInEx\config\<nome>.cfg`. A tecla **F12** abre essas configurações dentro do jogo. |
| **Frame** | Uma imagem desenhada. 120 FPS = 8,3 ms por frame; 60 FPS = 16,7 ms; 30 FPS = 33,3 ms. **Frame lento**: 33,3 ms ou mais. |
| **Pior 1% dos frames** | A duração que só 1 em cada 100 frames ultrapassa. É o que o jogador sente como "travada". |
| **Rigidbody / física** | Objeto que a física do jogo move (cai, rola, é empurrado). Corpo de personagem morto vira um conjunto de `Rigidbody`, um por osso. |
| **Ragdoll** | O corpo mole que cai e reage a impacto depois da morte. |

### 2.2 O profiler — SPT Runtime Profiler 0.1.1

Mod de diagnóstico em `D:\SPT\BepInEx\plugins\SPTProfiler`, com manual em `README.md` na mesma pasta. Ele **mede quanto tempo cada rotina do jogo e dos mods gasta em cada frame**, sem mudar o jogo.

| Tecla | O que faz |
|---|---|
| **F8** | Inicia uma gravação, que termina sozinha em 30 s. |
| **F11** | Exporta a gravação para uma pasta nova em `D:\SPT\BepInEx\profiling\<data_hora>\`. |
| **F9** | Mostra e esconde a janela do profiler. |
| **F10** | Grava em detalhe o próximo frame. |

O que ele grava em cada pasta: `frames.csv` (uma linha por frame, com a duração), `methods.csv` (custo por rotina), `timeline.csv` (custo por rotina a cada 250 ms), `capture.json` (tudo junto, ~100 MB).

**Modos** (chave `Mode` em `com.spt.runtimeprofiler.cfg`, exige reiniciar o jogo):

| Modo | O que mede | Custo próprio |
|---|---|---|
| `UpdateOnly` (usado em 03/10) | Só as rotinas chamadas a cada frame pelo motor (`Update`, `LateUpdate`, `FixedUpdate`). Rotinas que rodam por temporizador ficam de fora. Por isso a rotina do VisceralCombat não apareceu. | baixo |
| `Focused` | Só as rotinas que casam com um filtro (por exemplo, `AssemblyContains = VisceralCombat`). | baixo a médio |
| `ModAttribution` | As rotinas de todos os mods. | alto |

**Limite importante:** em `UpdateOnly` o profiler mediu só 25% a 28% do tempo de cada frame. O resto (desenho da imagem, animação, física nativa, rotinas por temporizador) não aparece.

### 2.3 Termos criados nesta investigação

| Termo | O que é |
|---|---|
| **Cadeia** | Sequência de travadas a cada 0,2 s, por cerca de 7,7 s, que começa ~2,5 s depois de uma bala acertar certos objetos de cenário. |
| **Frame de cadeia** | Frame pelo menos 12 ms mais longo que o frame mediano e que cai 0,2 s depois de outro igual. Cada cadeia completa tem 38. |
| **Frame mediano** | A duração do frame do meio, com todos os frames da captura ordenados. Representa o frame típico. |
| **Sondagem** | A rotina `SleepCorpseWhenAtRest` do VisceralCombat, que espera um corpo parar para desligar a física dele. |
| **Conferência** | Cada passo de 0,2 s da sondagem. |
| **Pélvis** | O osso da bacia do personagem; a sondagem o procura para saber se o corpo está deitado. |
| **Raiz do objeto atingido** | O objeto que contém todas as peças daquilo que a bala acertou. Numa parede, o prédio inteiro. |
| **Captura A / Captura B** | As gravações de 03/10: A às 21:44, 17 bots ativos, tiroteio contínuo; B às 21:47, 12 bots ativos, dois tiroteios curtos. |
| **Janela de 250 ms** | Fatia de tempo em que o profiler soma o custo de cada rotina. |
| **P1 a P4, A1 a A11, T1 a T4** | Parcelas do custo, ações da matriz e testes em jogo, definidos no relatório. |
| **Medido / lido / inferência / estimado / calculado** | Grau de certeza de cada afirmação: há número nas capturas / está no código / conclusão sem medida direta / conta sobre poucos pontos / conta sobre os dados medidos. |

### 2.4 Os mods envolvidos

| Mod | O que faz no jogo | Papel nesta investigação |
|---|---|---|
| **VisceralCombat** 3.13.1 | Física "visceral": ragdoll ativo, empurrão de bala em corpos, desmembramento, poças de sangue, corpos que acordam quando o jogador esbarra. | **Causa provável das cadeias.** A rotina `SleepCorpseWhenAtRest` (espera o corpo parar para desligar a física) é disparada por tiro em cenário e procura a pélvis lendo o nome de cada peça do objeto. |
| **TRL-StancesAndMobility** 2.25.3 | Posturas de arma (arma baixa, alta, encostada) e mobilidade. | Rotina de postura custa 0,5 ms por frame na 2.25.3 e custava 0,002 ms na 2.17.1 (medido). Causa provável: busca de componente pelo nome a cada frame, linha que entrou em 07/09/2026 (inferência). |
| **SAIN** 4.8.0 | Inteligência dos bots: visão, cobertura, decisões. | Custo cresce com o quadrado do número de bots (cada bot confere cada inimigo). Pequeno em tempo medido; roda só em quem hospeda. |
| **TRL-DynamicSpawn** 3.7.25 | Decide quando, onde e quantos bots nascem; limite de bots por mapa; limpeza de corpos. | Descartado como causa das cadeias. O teto de bots por mapa é uma alavanca de custo. |
| **ORBIT** 1.2.1 | Dá objetivos aos bots (saquear, caçar, extrair). | Medido: 0,07 ms por frame. Não é problema. |
| **HollywoodFX** | Efeitos de impacto, explosão e cápsulas. | Usado como marcador: a rotina dele que roda a cada impacto de bala mostrou **quando** houve tiro, o que permitiu ligar tiro e cadeia. |
| **Fika** 2.3.21 | Coop. | `BotStateManager.Update` executa o cérebro dos bots e envia o estado aos clientes. Pequeno em tempo medido. |

---

## 3. O que aconteceu na sessão de 03/10/2026

```mermaid
sequenceDiagram
    autonumber
    participant G as Guilherme
    participant C as Claude
    participant R as Revisores independentes

    G->>C: duas gravações do profiler, pedido de análise
    C->>C: mede o ritmo de 0,2 s nos frames lentos
    C-->>G: análise prévia, suspeita na rotina de contato do VisceralCombat (andar e parar)
    G->>C: pede revisão crítica do plano
    C-->>G: 18 problemas no plano, entre eles a pergunta sobre andar e parar, que induzia a resposta
    rect rgba(138, 180, 248, 0.12)
        C->>R: três agentes, cada um com uma premissa diferente e sem receber a suspeita
        R-->>C: agente 1 decompila 121 DLLs e acha a rotina SleepCorpseWhenAtRest na versão 3.13.1
        R-->>C: agente 2 refuta a própria premissa de física nativa e chega à mesma rotina
        R-->>C: agente 3 mede custo por bot e acha o custo da rotina de postura
    end
    C->>C: confere no código e nos dados: 38 conferências, início 2,5 s depois da bala
    rect rgba(253, 214, 99, 0.12)
        C->>R: dois revisores finais, riscos de cada ação e clareza para leitor não desenvolvedor
        R-->>C: cliente e headless também rodam a rotina; riscos novos em 9 de 11 ações; 38 problemas de clareza
    end
    C-->>G: relatório, matriz de ações, protocolo de teste, itens de backlog 010 e 024
```

Pontos que mudaram de rumo:

| Momento | Antes | Depois | Por quê |
|---|---|---|---|
| Análise prévia | Suspeita: rotina de contato do VisceralCombat, que roda a cada 0,2 s com o jogador andando | Rebaixada | Ela é uma rotina única; não produz cadeias de 38 nem duas cadeias ao mesmo tempo |
| Leitura do código | Código do VisceralCombat no repositório (3.12.9) | DLL instalada decompilada (3.13.1) | A rotina responsável só existe na 3.13.1 |
| Coop | "Cliente: não verificado" | Cliente e headless rodam o mesmo caminho (lido no código do Fika) | Revisor final de riscos |
| Hospedar no headless | Parecia resolver | Não remove as cadeias | O headless roda a mesma rotina |

---

## 4. Roteiro de continuação

Cada etapa tem o protocolo completo na **seção 9 do relatório**: arquivo, linha, valor, tecla e o que esperar.

### Etapa 1 — Confirmar a causa (sessão 1 do protocolo)

1. Com o jogo fechado, em `D:\SPT\BepInEx\config\`:
   - `com.fika.core.cfg`, linha 19: `No AI = true` (raid sem bots; tiro de bot também inicia cadeia).
   - `com.spt.runtimeprofiler.cfg`, linha 58: `MaxDeepFrames = 500`.
   - `BepInEx.cfg`, linha 92 (seção `[Logging.Disk]`): `Enabled = true`.
2. Raid solo em Customs. Parado, arma em tiro único.
3. **T1:** três gravações, um tiro por gravação, em três tipos de alvo (parede de construção, veículo, contêiner). F8, contar 3 s, um tiro, esperar 30 s, F11.
4. **T2:** esperar 15 s; F8; andar 30 s sem atirar; F11.
5. **T3:** esperar 15 s; F12 → Visceral Combat → `Visceral Combat Enabled` desmarcado; repetir T1 nos mesmos alvos.
6. Depois de cada F11, na raiz do repositório:

   ```
   python docs/performance/anexos-profiling-2026-10-03/check_chain.py
   ```

   Resposta `CADEIA: SIM` com 30 ou mais frames confirma. `CADEIA CURTA` e `CADEIA: NAO` têm leitura na seção 9.5 do relatório.
7. Desfazer as três alterações do passo 1 e remarcar o interruptor.

Ficha para preencher:

| Pasta exportada | Teste | Alvo | O que foi feito | Resultado do `check_chain.py` |
|---|---|---|---|---|
| | | | | |

### Etapa 2 — Fonte do VisceralCombat 3.13.1

A DLL instalada (`D:\SPT\BepInEx\plugins\VisceralCombat\VisceralCombat.dll`, de 28/09/2026) é a 3.13.1. O repositório tem só a 3.12.9 em `mods/VisceralCombat/modded/`, sem a rotina `IsPelvisCloseToGround`. Os commits do mod no repositório estão no nome Umbigo Preto. Sem o fonte da 3.13.1 não há como corrigir.

Enquanto o fonte não aparece, a decompilação reproduz o código lido nesta investigação:

```
ilspycmd -p -o <pasta-temporaria>/VisceralCombat-3.13.1 "D:\SPT\BepInEx\plugins\VisceralCombat\VisceralCombat.dll"
```

As linhas citadas no relatório (`RagdollHelperClass.cs:690-886`, `BodiesImpulsePatch.cs:46-71`, `GrenadeDeadBodiesPatch.cs:23-43`, `Utils.cs:13-33`) são dessa decompilação. A regra do `AGENTS.md` contra `ilspycmd -p` vale para o `Assembly-CSharp` do jogo, não para DLL de mod.

### Etapa 3 — Correções

| Item | O que muda | Cuidado lido no código |
|---|---|---|
| [VisceralCombat 010](../../mods/VisceralCombat/backlog/010-tiro-cenario-inicia-sondagem/010-tiro-cenario-inicia-sondagem-00-evidencia.md) | `WakeCorpse` retorna quando o alvo não é corpo; a pélvis é procurada uma vez, antes do laço; o fim da rotina não deixa física ligada sem prazo. | O ragdoll ativo (`PuppetMaster`) fica num ramo separado do personagem: a guarda precisa aceitá-lo, senão corpo recém-morto deixa de reagir a tiro. A correção vale em cada processo que recebe a DLL nova: todos os jogadores e o headless. |
| [TRL-StancesAndMobility 024](../../mods/stancesAndCameraPositionSPT4.0.11/backlog/024-custo-fixo-stancemanager-update/024-custo-fixo-stancemanager-update-00-evidencia.md) | Não procurar o componente de escada pelo nome a cada frame. | O componente de escada é criado e destruído durante a raid: não dá para guardar o resultado da busca. Há uma segunda busca igual por jogador observado. |

Os dois itens estão em ⚪ Backlog, só com o documento `-00-evidencia.md`. O ciclo do repositório começa em `/create-spec <mod> <NNN>` (ver [WORKFLOW.md](../../WORKFLOW.md)). Toda versão nova passa por `/code-review` antes de ir ao servidor.

### Etapa 4 — Medir o custo fixo e o cliente (sessões 2 e 4 do protocolo)

- Raid sem bots (`No AI = true`), parado: o frame "limpo" desta máquina.
- Raid com bots, `Visceral Combat Enabled` desmarcado, parado com e sem bot à vista.
- Como cliente numa raid hospedada pelo headless, **sem atirar**, enquanto outro jogador atira numa parede: responde se o cliente também tem cadeias.

### Etapa 5 — Validação

Depois de cada correção instalada: repetir T1 e uma gravação em combate perto de bots. Rodar `check_chain.py` e o `whatif_calc.py` da pasta de anexos para comparar com os números de 03/10.

---

## 5. Onde está cada coisa

| O quê | Onde |
|---|---|
| Relatório completo | [relatorio-quedas-fps-perto-de-ai-2026-10-03.md](./relatorio-quedas-fps-perto-de-ai-2026-10-03.md) |
| Página com os gráficos frame a frame | [pagina-relatorio.html](./anexos-profiling-2026-10-03/pagina-relatorio.html), abrir no navegador. Também publicada em https://claude.ai/artifact/HbXhgMqjyzFyA9ThcZnJxC (aberta a quem tem o link) |
| Dados das gravações de 03/10 e das 4 de agosto | [anexos-profiling-2026-10-03/capturas/](./anexos-profiling-2026-10-03/capturas/). Os `capture.json` completos (~100 MB) ficaram só em `D:\SPT\BepInEx\profiling`; a cópia guarda os primeiros 4 KB, com o diagnóstico |
| Scripts | [anexos-profiling-2026-10-03/](./anexos-profiling-2026-10-03/), descritos na seção D das tabelas de apoio |
| Itens de backlog | `mods/VisceralCombat/backlog/010-*` e `mods/stancesAndCameraPositionSPT4.0.11/backlog/024-*` |
| Investigação anterior (agosto) | [relatorio-profiling-comparativo-2026-08-22.md](./relatorio-profiling-comparativo-2026-08-22.md) |

**Reproduzir os números a partir do repositório**, sem acesso a `D:\SPT`:

```
cd docs/performance/anexos-profiling-2026-10-03
python rhythm_calc.py capturas
python chains_calc.py capturas
python impacts_calc.py capturas
python whatif_calc.py capturas
python verify_calc.py capturas
SPT_PROFILING_DIR=capturas python check_chain.py --all
```

O `rhythm_calc.py` regrava `rhythm-series.json` ao lado dele; descartar a alteração depois (`git checkout -- rhythm-series.json`).

## 6. Combinados e cuidados

- **Afirmar só o que foi medido ou lido.** O relatório marca cada afirmação como medido, lido, inferência ou estimado. Manter essa marcação.
- **A DLL instalada vence o fonte do repositório.** Antes de concluir algo sobre um mod, conferir a versão em `D:\SPT\BepInEx\plugins` contra o fonte em `mods/`.
- **Coop.** Toda conclusão de gravação feita como host precisa dizer se vale para cliente e headless.
- **Build de mod do cliente.** O sincronismo do launcher devolve a DLL do servidor quando o Dev Mode está desligado: ligar o Dev Mode para testar uma build local.
- **Alterações no ambiente `D:\SPT`.** Cada alteração de configuração do protocolo tem o passo de desfazer na seção 9.6 do relatório.

## Histórico de Alterações

| Data | Autor | Alteração |
|---|---|---|
| 2026-10-22 | Guilherme | Criado: resumo executivo, glossário, cronologia da sessão de 03/10, roteiro de continuação e mapa de arquivos. |
| 2026-10-22 | Guilherme | Glossário com os termos criados na investigação (seção 2.3); página com glossário destacado. |
| 2026-10-22 | Guilherme | docs(performance): apply the two final reviews to the FPS report and protocol |
| 2026-10-22 | Guilherme | docs(performance): handoff, starter prompt and capture data for the FPS-drop investigation |
| 2026-11-28 | rockettechnology-dev | chore: ignore scratch_* folders |
