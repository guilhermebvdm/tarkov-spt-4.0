# Protocolo de teste A/B/C — quanto o SAIN pesa no desempenho

Data: 2026-10-31 · Ferramenta: TRL-BotMeter 0.1.3 · Decisão que alimenta: go/no-go do TRL-Cortex (ver `procedimento-reanalise-mods.md`).

## 1. Pergunta

O jogo de hoje já está otimizado (DynamicSpawn com teto de bots vivos e bolha em volta dos jogadores; SAIN em fork `modded-multithread` 4.7.x). Os 3 arquivos já coletados mostram a IA em **1,9 a 2,5%** do tempo de frame, mas isso mede o jogo otimizado, não o SAIN de fábrica. Este teste separa o efeito do SAIN trocando **só ele** e deixando o resto igual.

| Variante | SAIN | Responde |
|---|---|---|
| **A** | fork atual (`modded-multithread`) | linha de base (3 arquivos já coletados, pasta `TRL-SAIN`) |
| **B** | SAIN original (4.4.3, o do repositório; o fork é 4.8.0) | quanto o seu fork ganhou: B − A |
| **C** | nenhum (bots vanilla) | quanto o SAIN custa: A − C e B − C |

Opcional, depois: repetir C com o DynamicSpawn desligado, para medir o que o controle de bots entrega sozinho.

## 2. O que muda no jogo em cada variante (conferido no código e nas DLLs)

**Mods que dependem do SAIN** (leitura dos atributos `BepInDependency` nas DLLs instaladas):

| Mod | Dependência | Efeito sem SAIN (C) |
|---|---|---|
| **ORBIT** | **hard** | **não carrega**: o BepInEx pula o plugin e avisa no log. Em C, ORBIT some junto (a camada `layer_c` deixa de existir). |
| MoreBotsAPI, UNTARG, CustomClasses, TRL-BotMeter | soft | carregam normal |
| TRL-Fixes (flashbang de bot) | por reflexão | loga `SAIN não detectado`, a correção da flashbang não é aplicada (inofensivo) |
| TRL-ImmersiveCombatMedicine | por reflexão | usa o caminho `vanilla` nas poses e na agressão |
| **TRL-DynamicSpawn** | por reflexão | **muda de comportamento**: com SAIN ele desliga a dificuldade por onda ("SAIN controls AI difficulty"); sem SAIN ele aplica a sua própria. Os bots em C podem ter dificuldade diferente de A e B. Para CPU o efeito deve ser pequeno, mas existe. |

**Servidor:** o `SAINServerMod` (original) tem rotas, configuração e apelidos de personalidade; pelos arquivos não mexe em spawn. O servidor real fica em outra máquina (`BackendUrl` 100.106.152.7), então nada muda nele.

**Medidor:**
- Em **B**, o SAIN original não tem o `LateUpdate` do `BotComponent`: `sain_bot` aparece em `patch_missing` no cabeçalho. É esperado. O que importa (tempo de frame e os sistemas vanilla `brain`, `vision`, `path`, `hearing`) não depende desses ganchos.
- Em **C**, `sain_*` e `layer_a` ficam ausentes.
- O medidor só enxerga a thread principal. O trabalho do SAIN em jobs (multithread) aparece na coluna `off`, que veio zerada: o custo total de CPU do fork é maior do que o medido, mas o **tempo de frame** é o que importa aqui.

## 3. Condições fixas (não mudar nada além do SAIN)

- Mesmo mapa (Customs), mesma hora do dia na raid, você como host.
- DynamicSpawn com a **mesma configuração** nas três variantes.
- Nenhuma outra mudança de mod, de configuração gráfica ou de resolução durante o teste.
- Não corrigir o vazamento da lista estática (`GClass628.List_0`) até o fim; ele é um teste à parte.
- Sem outros programas pesados abertos (o PC deve ficar parecido de uma variante para outra).

## 4. Procedimento (repetir para B e C)

1. Feche o jogo.
2. Mova os arquivos da variante anterior da raiz de `BepInEx\plugins\TRL-BotMeter\metrics\` para a pasta da variante (por exemplo, `TRL-SAIN`). **Deixe o `install.id` na raiz.**
3. Troque o SAIN:
   - **B:** mova a pasta `BepInEx\plugins\SAIN` inteira (fork) para fora de `plugins` (por exemplo, `plugins-disabled`), crie uma pasta `BepInEx\plugins\SAIN` vazia e copie para ela só `mods/SAIN/builds/original/SAIN.dll` (SAIN **4.4.3**, compilado em 2026-10-31 a partir de `mods/SAIN/original`, 928256 bytes). Não copie presets nem JSON do fork: o SAIN original cria os arquivos de configuração dele na primeira abertura (o código gera `Presets` e `Default Bot Config Values` quando faltam).
   - **C:** mova a pasta `BepInEx\plugins\SAIN` inteira para `plugins-disabled`.
4. Abra o jogo e confira no `LogOutput.log`:
   - **B:** o `Loading [SAIN ...]` mostra a versão do original; se ORBIT ou outro mod der erro com o SAIN original, anote.
   - **C:** o ORBIT aparece como não carregado por falta de dependência; sem erros novos além dos esperados.
5. Faça **3 raids seguidas em Customs, sem fechar o jogo entre elas**. Cada uma com pelo menos **10 minutos de raid** depois do carregamento. Saia para o menu entre uma e outra (extração ou sair da raid).
6. Feche o jogo (Alt+F4 é ok).
7. Mova os 3 arquivos novos da raiz de `metrics` para a pasta da variante (por exemplo, `SAIN-ORIGINAL` ou `VANILLA`).
8. Avise "terminei B" (ou "C"). Eu leio as pastas e comparo.

Os arquivos antigos que ficarem soltos na raiz entram na contagem do limite de 30 arquivos; por isso o passo 2. As subpastas não são lidas nem apagadas pelo medidor (conferido no código: a retenção e a reconexão só olham arquivos da raiz de `metrics`).

## 5. O que será comparado

- Tempo de frame na raid: p50, p95, p99, e a média por frame.
- Custo da IA por sistema (`brain`, `vision`, `path`, `hearing`, `mover`, e `layer_*`/`sain_*` onde existirem), em % do frame e em ms por frame.
- Os mesmos números **por bot acordado**, para não confundir mais bots com SAIN mais pesado.
- Picos dominados pela IA por raid (quantos, qual sistema, quantos ms).
- GC: coletas e alocação por frame. Memória gerenciada no início e no fim de cada raid.
- Variação entre as 3 raids da mesma variante: diferença menor que cerca de 10% não conta (com a mesma configuração, o p50 já variou de 25,0 para 27,3 ms entre raids).

## 6. Como ler o resultado

| Resultado | Leitura |
|---|---|
| C ≈ A (dentro do ruído) | o SAIN não pesa no tempo de frame; o motivo para o Cortex é qualidade de comportamento, não desempenho |
| C bem mais rápido que A | o SAIN pesa; o Cortex tem espaço; a coluna dos sistemas mostra onde |
| B bem mais lento que A | o seu fork já capturou boa parte do ganho; o Cortex tem que bater o A, não o B |
| B ≈ A | o fork multithread não ganhou nada mensurável |

Limites que continuam valendo: uma máquina forte (Ryzen 7 3800X, 32 GB), host, ~15 bots acordados. A decisão final do Cortex ainda precisa dos arquivos de máquinas mais fracas e de outros mapas.

## 7. Ressalvas da variante B

- O original do repositório é a versão **4.4.3**; o fork é a **4.8.0**. B − A mistura as otimizações do fork (multithread, LOD) com tudo o mais que mudou entre as duas versões.
- A DLL do original foi compilada contra as referências que acompanham `mods/SAIN/original/References` (`hollowed.dll` etc.). Se o build do jogo (40087) for diferente do usado por elas, o SAIN pode falhar ao carregar ou em tempo de execução (`MissingMethodException`). O `LogOutput.log` mostra isso na abertura do jogo; se acontecer, a variante B precisa de outra abordagem antes de seguir.

## 8. Resultados parciais (2026-10-31)

| | A: fork 4.8.0 (3 raids) | B: original 4.4.3 (**1 raid**, jogador morreu aos 1066 s) |
|---|---|---|
| FPS na raid | 35,9 / 38,5 / 35,9 | **28,2** |
| Frame p50 / p95 / p99 | 25–27 / 32–35 / 48 ms | **34,5 / 48,7 / 75,9 ms** |
| Frames acima de 50 ms | 0,6% a 3,0% | **5,1%** |
| Janelas de raid com p95 > 50 ms | 0, 4 e 5 | **36 de 90** |
| Bots acordados (média / máx.) | 14–16 / 19–20 | **18,1 / 23** |
| IA medida (% do frame) | 1,9 a 2,5% (0,5–0,7 ms) | 2,2% (0,77 ms) |
| Congelamento na fase de início (60 s) | 3,8 s e 4,4 s em 2 de 3 raids | 4,2 s |

Leitura: o custo dos métodos de IA é o mesmo; a piora de frame acompanha mais bots acordados e em combate (dentro da raid B, p50 foi de 26 para 40 ms quando os bots acordados foram de 15 para 21). O congelamento do início também aparece no fork, então não é exclusivo do original. Ressalvas: B tem uma raid só; o SAIN original gerou configuração nova na primeira abertura (45 erros `Failed to Import EFT Bot Settings` no log), então rodou com preset padrão. A variante C (sem SAIN) ainda não foi feita.

## 9. Cenário de rede (ainda não testado)

Todas as medições até aqui são **host sozinho**. Com convidados o custo muda por mais de um motivo (conferido no código do FIKA 2.10.5 e do EFT):

- **Um jogador remoto por convidado no host:** cada convidado vira um `ObservedPlayer` (`Fika.Core/Main/Components/CoopHandler.cs:468`), com `ManualUpdate` e `LateUpdate` próprios (`ObservedPlayer.cs:1700` e `:1602`). O medidor já mede isso em `fika_remote` e conta os remotos na coluna `remote`.
- **Sincronização dos bots:** cada bot tem um `BotPacketSender` (`Fika.Core/Main/PacketHandlers/BotPacketSender.cs`) que envia o estado dele pela rede; o volume cresce com bots × convidados. O medidor ainda **não** mede o tempo de envio.
- **IA por jogador (hipótese, não medida):** o jogo registra cada jogador humano para os bots (`BotSpawner.AddPlayer`, `BotsController.cs:684`), então a visão e a audição de cada bot tendem a crescer com o número de jogadores. Os dados dirão (campo `n` de `vision` por frame e `sain_enemy`).
- **No convidado:** a IA não roda, mas ele recebe e desenha os bots e os outros jogadores. O arquivo do convidado (`mode: client`) mostra esse custo.

Teste proposto (com a variante A, depois com B se valer a pena): host sozinho (já feito), host + 1 convidado e host + 2 convidados, mesma raid em Customs, 10 minutos ou mais, com o BotMeter 0.1.3 no host **e** nos convidados. Os arquivos de uma mesma raid têm o mesmo campo `raid` no cabeçalho, o que permite juntar o lado do host com o do convidado. Comparar: p50/p95/p99 no host e no convidado, `vision`/`hearing`/`sain_*` por bot acordado, `fika_remote`, bots acordados e alocação por frame.
Medidor 0.1.4: já tem `fika_send` (`BotStateManager.SendBatchStates`, só no host: serializa e envia o estado de todos os bots) e `fika_net` (`FikaServer.Update`/`FikaClient.Update`: poll de pacotes, callbacks e estado dos remotos; host e convidado). Assim o custo de rede aparece separado do custo da IA. O `BotPacketSender` por bot não é gancho: o envio real é em lote pelo `BotStateManager`.

## 10. Primeira raid em rede (2026-10-31): host + 1 convidado, SAIN original 4.4.3, medidor 0.1.3

Só o arquivo do host (o do convidado não veio). Raid curta: 202 s de raid (o protocolo pede 10 min); o convidado esteve presente em 130 s (`remote` 1 de t=201 a t=331 s, depois 0) e o host morreu aos 372,7 s. O medidor era a **0.1.3**, então `fika_net` e `fika_send` não existem neste arquivo: o custo de envio **não foi medido**.

| Mesma raid | Com convidado (130 s) | Sem convidado (72 s) | B solo (898 s) |
|---|---|---|---|
| FPS | 33,8 | 34,0 | 28,2 |
| Frame p50 / p95 / p99 | 27,6 / 40,4 / 68,4 ms | 27,6 / 35,9 / 52,2 ms | 34,5 / 48,7 / 75,9 ms |
| Bots acordados | 12,2 | 14,0 | 18,1 |
| Chamadas de visão por bot por frame | **1,41** | 1,11 | 1,08 |
| IA medida | 0,62 ms/frame | 0,61 ms/frame | 0,77 ms/frame |

Leitura: o jogador remoto no host é barato (`fika_remote` ≈ 0,06 ms/frame com o convidado). A cauda (p95/p99) piora com o convidado e a visão por bot sobe cerca de 27%, o que combina com a hipótese de a IA crescer com o número de jogadores, mas a amostra é pequena e confundida (menos bots acordados, janelas curtas). Memória gerenciada ao fim: 7004 MB (5020 MB acima do início), a maior até aqui; nesta raid curta não houve nenhuma coleta de GC, então pode ser lixo ainda não coletado, não vazamento. Repetir com a 0.1.4 no host e no convidado, 10 min ou mais, convidado vivo até o fim.


## 11. Raid em rede completa (2026-10-31): host + 1 convidado, SAIN original 4.4.3, medidor 0.1.4 nos dois lados

Primeira raid com os dois arquivos (mesmo campo `raid` = `7360e89f...`), Customs, 2666 s de raid (44 min), convidado presente do começo ao fim (`remote` 1 no host). O host morreu aos 2829 s; o convidado saiu vivo. `fika_net` e `fika_send` agora existem. Máquinas diferentes: host = Ryzen 7 3800X + RX 6800 XT, 2560x1080; convidado (Sivan) = Ryzen 7 7800X3D + RTX 5070, 2560x1440. A lista de mods difere em 6 itens: só o host tem `hollywoodfx`, `hollywoodgraphics`, `nvgmasks` e `speakfromtarkov`; só o convidado tem `pipdisabler` e `careerlog`.

| | Host | Convidado |
|---|---|---|
| FPS na raid | 30,0 | 115,2 |
| Frame p50 / p95 / p99 | 32,0 / 41,9 / 61,3 ms | 8,4 / 9,9 / 12,4 ms |
| Frames acima de 50 ms (toda a sessão) | 1575 de 82942 (1,9%) | 171 de 313969 (0,05%) |
| Bots acordados / remotos vistos | 11,4 / 1,0 | n/d (sem dados de bot) / 12,7 |
| IA medida (brain+mover+path+vision+hearing) | 0,45 ms/frame (1,3% do frame) | 0 (a IA não roda no convidado) |
| `fika_net` (poll de rede) | 0,048 ms/frame | 0,070 ms/frame |
| `fika_send` (lote dos bots) | 0,028 ms/frame (0,66 chamadas/frame) | n/d |
| `fika_remote` | 0,120 ms/frame (1 remoto) | 0,145 ms/frame (12,7 remotos, 70 chamadas/frame) |
| Rede + remotos na thread principal | 0,195 ms/frame (**0,6% do frame**) | 0,215 ms/frame (2,5% do frame) |
| Pior chamada de `fika_net` | 136,8 ms | 126,4 ms |
| Memória gerenciada início → fim | 1751 → 6726 MB | 1496 → 4922 MB |
| Coletas de GC / alocação por frame | 51 / 123 KB | 43 / 25 KB |
| Lista estática `retained` | 18 → 93 (ao fim todas `gone`) | 0 |

Leituras:

1. **A rede não é o gargalo medido.** Com 1 convidado e ~11 bots acordados, o envio e o poll no host custam 0,075 ms por frame, e com os remotos 0,195 ms (0,6%). Isso é pouco maior que a IA (0,45 ms) e ambos são pequenos perto dos 33 ms do frame. A hipótese "mais jogadores derruba o desempenho por causa dos pacotes" **não aparece** com 1 convidado. Vale só para a thread principal: threads de rede do LiteNetLib, serialização fora dos métodos medidos e o custo de 2 ou mais convidados continuam sem medida.
2. **O custo do frame do host está fora da IA e da rede.** Ajustando frame médio contra bots acordados por janela: `27,5 ms + 0,50 ms × bots` (R² 0,07). Em raids anteriores a base foi de 12 a 27 ms e a inclinação de 0 a 1 ms por bot, com R² de 0,00 a 0,53. A contagem de bots explica pouco do frame; a base do host é alta mesmo com poucos bots. O medidor não vê GPU, animação, física nem a thread de renderização.
3. **O host não é comparável ao convidado.** 115 contra 30 fps mistura máquina (CPU mais rápido, outra GPU), mods gráficos só no host (HollywoodFX e HollywoodGraphics) e o papel de host (bots simulados, balística). Não dá para atribuir a diferença ao papel. Troca de papéis (o Sivan como host e você como convidado, mesmos mods) separaria máquina de papel, e uma raid sua sem os mods gráficos separaria o efeito deles.
4. **Hitches do host são "other".** Dos 42 picos gravados na raid, 41 foram `other` (< 1 ms nos sistemas medidos) e 1 foi `brain` (280 ms, bots 18). Cuidado: o orçamento de 50 picos gravados acabou aos 671 s; os outros 1475 (93%) foram só contados, então a distribuição de causas cobre apenas os primeiros 11 minutos da raid. No convidado, 43 de 44 também foram `other`; o único dominado por rede foi uma chamada de `fika_net` de 126 ms aos 267 s (início da raid), possivelmente a mesma que aparece de 137 ms no host (sincronização inicial dos bots).
5. **Tendência na raid longa.** O `retained` do host cresceu de 18 a 93 em 44 min (a lista estática nunca é limpa, e as entradas são os `BotOwner` que morreram e foram destruídos); o heap do host terminou 1,8 GB acima do convidado (6726 contra 4922 MB), mas as máquinas e o papel diferem. O fps do host não degradou com o tempo (39, 30, 27, 28, 29, 31, 27, 31, 36, 29 em blocos de 5 min; o primeiro bloco é o mais alto, causa não investigada), então a retenção não se mostrou como queda de desempenho em 44 min.
6. **SAIN original em 44 min não piorou com o tempo** e a IA medida ficou em 0,2 a 0,6 ms/frame conforme os bots acordados (14,8 → 5,5 → 11,5).

O que falta: 2 convidados; o papel trocado; uma raid sem os mods gráficos do host; a variante C; e um medidor da thread de renderização ou de animação para localizar onde estão os ~27 ms de base.

## 12. Fork 4.8.0 com a config padrão (2026-11-01): a passividade vinha da config, não do código

Teste do usuário: SAIN 4.8.0 (`modded-multithread`) com as **configs padrão** no lugar da config personalizada, host solo, Customs, 1919 s de raid, medidor 0.1.4 (`raid_20261101_011720_147`). Observação do usuário em jogo: os bots responderam como no SAIN original (agressivos, responsivos). A hipótese anterior ("a otimização do fork tornou a IA passiva") fica **refutada**: o código do fork se comporta como o original; o que deixava a IA passiva era a config personalizada.

| | A: fork, config personalizada (3 raids) | A2: fork, config padrão | B: original 4.4.3 solo / coop |
|---|---|---|---|
| FPS | 35,9 / 38,5 / 35,9 | **32,6** | 28,2 / 30,0 |
| Frame p50 / p95 / p99 | 25–27 / 32–34 / 46–48 ms | **29,3 / 38,6 / 58,6 ms** | 33,7 / 46,9 / 72,5 e 32,0 / 41,9 / 61,3 ms |
| Bots acordados | 13,7–15,8 | 12,9 | 18,1 / 11,4 |
| IA medida | 0,44–0,62 ms | 0,52 ms | 0,62 / 0,45 ms |
| `layer_a` (SAIN) | 0,03–0,07 ms | 0,053 ms | 0,135 / 0,069 ms |

Leitura: a config padrão custa alguns FPS contra a personalizada (cerca de 3 a 6, mesmo com menos bots acordados, o que sugere bots mais ativos em combate; "acordado" não mede combate), mas o fork com config padrão fica entre a personalizada e o original, e o custo dos métodos de IA é o mesmo. Uma raid só, host solo: indicativo, não conclusivo. Consequência de projeto: o motivo "o SAIN do fork perdeu o comportamento" some; ver a reabertura do go/no-go do Cortex.

## 13. Variante C (sem SAIN e sem ORBIT) e o custo do SAIN (2026-11-01)

Raid vanilla do usuário: host solo, Customs, medidor 0.1.4, `raid_20261101_025117_960` (pasta `VANILLA`). Mods de IA ativos: só BigBrain, ICM e DynamicSpawn. O jogo travou e fechou ao fim (saque de corpo + descarregar munição, sem relação provada com a IA); por isso o arquivo **não tem a linha `e`** (sem `mem1`), mas as janelas até 10 s antes do fim foram gravadas. 1342 s de raid.

| Host solo, Customs | C: vanilla | A2: fork, config padrão | A: fork, config personalizada |
|---|---|---|---|
| FPS | **45,0** | 32,6 | 35,9–38,5 |
| Frame p50 / p95 / p99 | 21,2 / 26,9 / 41,0 ms | 29,3 / 38,6 / 58,6 ms | 25–27 / 32–34 / 46–48 ms |
| Bots acordados | 9,6 | 12,9 | 13,7–15,8 |
| IA medida (brain+mover+path+vision+hearing) | 0,49 ms | 0,52 ms | 0,44–0,62 ms |
| Alocação por frame | 115 KB | n/d (host coop: 123 KB) | n/d |
| `retained` no fim da raid | 37 (11 no início) | n/d | n/d |

FPS por faixa de bots acordados (mesma máquina, solo):

| Bots acordados | C: vanilla | A2: fork, config padrão | Diferença |
|---|---|---|---|
| 6–10 | 46,9 | 39,2 | −7,7 (−16%) |
| 10–14 | 43,1 | 33,5 | −9,6 (−22%) |
| 14 ou mais | 38,7 | 29,7 | −9,0 (−23%) |

Ajuste frame médio × bots acordados: vanilla `16,8 ms + 0,57 ms/bot` (R² 0,54); fork com config padrão `18,1 ms + 0,97 ms/bot` (R² 0,34). A base é parecida; a inclinação por bot quase dobra com o SAIN.

Leituras:
1. **O SAIN custa FPS de verdade**: cerca de 8 a 10 FPS (16 a 23%) com o mesmo número de bots acordados, e ~0,4 ms por bot acordado a mais. A memória do usuário estava certa; a conclusão anterior de que "a IA é barata" valia só para os métodos medidos.
2. **Esse custo não está nos métodos medidos**: `brain`, `vision`, `hearing` etc. somam o mesmo (0,49 contra 0,52 ms) e `layer_a` do SAIN é 0,05 ms. O custo extra está fora do que o medidor enxerga: `sain_cover` nunca foi gancheado (`patch_missing` em todas as variantes), trabalho em threads de jobs (coluna `off` sempre 0), outros componentes do SAIN, ou efeito indireto (bots mais ativos em combate: tiro, balística, animação e os efeitos do HollywoodFX). Não dá para separar custo do código do SAIN de custo do comportamento mais agressivo.
3. **A alocação de lixo e a lista estática não são do SAIN**: 115 KB/frame sem SAIN contra 123 KB com; `retained` cresce de 11 para 37 também sem SAIN e sem ORBIT, confirmando a lista `GClass628.List_0` como problema do jogo base.
4. **Confundidores**: uma raid vanilla, bots acordados menores (o DynamicSpawn aplica dificuldade própria sem o SAIN), posição no mapa varia. A base de ~17 ms do vanilla, bem abaixo dos 27 ms vistos no coop, mostra que a base também varia entre raids.
5. **O fim da raid**: nas duas últimas janelas (20 s) o pior frame foi de 250 e 281 ms, antes do arquivo parar. O medidor sobreviveu ao fechamento forçado.
