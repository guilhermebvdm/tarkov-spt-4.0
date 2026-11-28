# 030 — Concussão com shader próprio (AssetBundle)

**Mod:** TRL-ImmersiveCombatMedicine
**Status:** Backlog
**Criado:** 2026-11-11

## Visão geral

O protótipo do item 029 mostrou que o balanço de câmera funciona bem, mas a visão dupla feita com **fotos antigas e pequenas** da tela ficou feia: a borda da foto aparece, ela não casa com a cor e a nitidez da imagem real e chega atrasada em relação ao mundo. Este item troca essa parte por um **efeito de tela feito com shader**, o método comum em jogos: uma pequena "receita gráfica" que a placa de vídeo aplica sobre a imagem **viva** do jogo, sem atraso, sem borda e com custo de um único passe. O shader é empacotado num arquivo (AssetBundle) feito a partir de um projeto Unity mínimo, e o mod o carrega e o aplica enquanto a concussão está ativa.

O efeito combina visão dupla (com zoom nas bordas para nunca aparecer a borda da imagem), ondulação da imagem, escurecimento das bordas, perda de cor e leve separação de cores, todos ajustáveis no F12. A tecla de teste, a entrada e saída suaves e o balanço de câmera do item 029 continuam. O item inclui um **passo a passo para quem nunca usou Unity**.

## Comportamento atual

- O protótipo do 029 (v1.17.x) liga a concussão por uma tecla de teste (padrão: ponto do teclado numérico) e combina balanço de câmera nos três eixos com cópias semitransparentes feitas a partir de fotos pequenas da tela tiradas ~10 vezes por segundo.
- No teste do usuário: o balanço de câmera funcionou; a visão dupla só apareceu depois de trocar o ponto de captura para "antes dos efeitos"; mesmo assim a borda das cópias ficava visível, as cópias pareciam "rápidas" e o resultado "não ficou legal".
- O custo de desempenho do protótipo ficou desprezível (FPS durante o efeito entre 58 e 60, contra 59 a 60 antes), sem erros no log; o HUD do jogo fica por cima do efeito.
- Não existe nenhum projeto Unity nem arquivo de shader no repositório, e o mod não carrega nenhum arquivo gráfico próprio.

## Comportamento desejado

- Existe, no repositório, em `mods/TRL-ImmersiveCombatMedicine/unity-shader-project/` (o projeto criado pelo Unity Hub fica na subpasta `My project`), um **projeto Unity mínimo** (editor **2022.3.43f1**, a mesma versão do jogo, pipeline padrão) que contém o shader da concussão e um comando de menu que gera o arquivo do bundle com um clique, para **Windows 64 bits / Direct3D 11**. A pasta de dados temporários do Unity (`Library` e similares) não é versionada.
- O bundle gerado se chama **`icm_concussion.bundle`** e é salvo em `mods/TRL-ImmersiveCombatMedicine/builds/shaders/` (a pasta `builds/` já não é versionada, como as DLLs). O usuário o copia, junto com a DLL, para a **pasta do plugin** (a mesma da DLL, `BepInEx/plugins/TRL-ImmersiveCombatMedicine/`). O mod nunca instala nada sozinho.
- Existe um **guia passo a passo em português para iniciantes** (abrir o projeto, gerar o bundle, conferir que o arquivo foi gerado, onde copiá-lo, como confirmar no log do jogo que ele foi carregado, como reconhecer erros comuns e como refazer o bundle se o shader mudar ou se o jogo trocar de versão do Unity), escrito sem pressupor conhecimento de Unity.
- O mod carrega o bundle **uma vez por sessão do jogo**, de preferência no início da primeira raid (para o carregamento não acontecer no meio do efeito) ou, se ainda não estiver carregado, na primeira ativação, e registra no log **uma linha** com o nome, o tamanho e o tempo de carregamento. <!-- review: decisão proposta — carregar no início da primeira raid; a alternativa é só na primeira ativação (pode causar um pequeno engasgo no momento do efeito). Confirmar. --> O bundle fica na memória pelo resto da sessão (é pequeno); o que o efeito cria a cada uso é liberado ao encerrar. O shader é aplicado sobre a imagem viva **só enquanto o efeito está ativo** (fora dele o custo é zero).
- O efeito visual tem estas camadas, cada uma com liga/desliga e intensidade no F12:
  1. **Visão dupla:** a imagem aparece duplicada com deslocamento que oscila em ritmo irregular (no máximo ~2 ciclos por segundo), com a cópia sempre alinhada ao mundo real (sem atraso).
  2. **Zoom nas bordas:** a imagem é ampliada o suficiente para que, somando **todos os deslocamentos possíveis** no valor configurado (visão dupla, ondulação e separação de cores), a imagem nunca precise de pixels fora da tela: **nenhuma borda, faixa preta, área vazia ou borda esticada aparece**. O fator de zoom aplicado é calculado a partir dos valores configurados e registrado no log ao ligar o efeito.
  3. **Ondulação:** a imagem ondula suavemente (efeito "bêbado/tonto").
  4. **Vinheta:** as bordas da tela escurecem.
  5. **Perda de cor:** a imagem dessatura.
  6. **Separação de cores:** leve aberração cromática, mais forte nas bordas.
- O efeito age **só na imagem do jogo** (o que inclui o cenário, a arma e as mãos do personagem), não na interface (HUD, mira, contagem de munição ficam nítidos e normais).
- **Mirando (ADS), o efeito não muda** (decisão do usuário, 2026-11-11): o efeito visual e o balanço de câmera se mantêm iguais ao mirar; o multiplicador em mira do 029 **deixa de existir** (a opção sai do F12). O efeito só **melhora com o tempo**.
- **Dissipação gradual (decisão do usuário):** nos **últimos 5 s** da duração (ajustável; no máximo metade da duração) todas as camadas diminuem **suavemente até zero**, de modo que o efeito **nunca termina de uma vez**: numa concussão de 15 s, o nível fica constante por 10 s e cai gradualmente nos 5 s finais. Ao **encerrar manualmente** (tecla durante o efeito) a saída é suave em 1 s.
- A tecla de teste (ponto do numérico), a entrada e a saída suaves, a duração, o balanço de câmera, as regras de bloqueio (não liga desmaiado, caído ou morto; encerra na hora se isso acontecer) e o resumo no log do item 029 continuam valendo.
- O sistema de **fotos** do 029 (fotos por segundo, divisor de resolução, número de cópias, transparência, fantasma preso ao mundo, ponto de captura, inverter vertical) é **removido**; essas opções somem do F12 e os critérios do 029 que falam de fotos ficam **substituídos** por este item. Valores dessas opções que já estejam gravados no arquivo de configuração do usuário são ignorados sem erro.
- Se o arquivo do bundle não existir, não puder ser carregado (por exemplo, feito com outra versão do Unity) ou o shader não for suportado pela placa de vídeo, o mod **não aplica a camada visual**, registra **um único aviso** no log e o resto do efeito (balanço de câmera) continua funcionando; nada de tela rosa/preta nem erros repetidos.

### Parâmetros no F12 (seção `14. Concussão (Protótipo)`)

Valores **provisórios para teste**, a calibrar em jogo; só viram definitivos após validação do usuário.

| Opção | Padrão | Faixa | Estado neutro |
|---|---|---|---|
| Visão dupla habilitada | ligada | liga/desliga | desligada = sem duplicação |
| Distância da visão dupla | 0,5 | 0 a 1 | 0 = sem duplicação |
| Velocidade da oscilação | 0,5 | 0 a 1 (0 = 0,2 ciclo/s; 1 = 2 ciclos/s, o limite de conforto) | — |
| Zoom nas bordas | ligado (automático: cobre a soma dos deslocamentos) | liga/desliga | desligado = pode aparecer borda (só para comparação) |
| Ondulação | 0,4 | 0 a 1 | 0 = sem ondulação |
| Vinheta | 0,5 | 0 a 1 | 0 = sem vinheta |
| Perda de cor | 0,4 | 0 a 1 | 0 = cor normal |
| Separação de cores | 0,3 | 0 a 1 | 0 = sem separação |
| Intensidade geral | 0,5 | 0 a 1 | 0 = nenhuma alteração visível |
| Qualidade (avançado) | alta | alta / baixa | baixa = menos leituras da imagem por pixel (mais leve, menos suave); alta = padrão |
| Dissipação final (s) | 5 | 0 a 30 (limitada à metade da duração) | 0 = termina de uma vez |
| Pausar em mudança de renderização (avançado) | ligada | liga/desliga | desligada = o efeito segue aplicado durante trocas de mira/resolução (pode piscar com upscaler) |
| Desligar com upscaler (avançado) | desligada | liga/desliga | ligada = a camada visual não é aplicada quando DLSS/FSR estão ligados (o balanço de câmera continua) |

(Os demais parâmetros do 029 que continuam: tecla de teste, tecla habilitada, duração, rampas de entrada e saída, balanço de câmera habilitado e suas amplitudes.)

## Critérios de aceite

- [ ] Seguindo apenas o guia, uma pessoa sem experiência em Unity abre o projeto, gera o bundle e o copia para a pasta do plugin em até 15 minutos, sem precisar de ajuda; o guia lista as mensagens de erro mais comuns e o que fazer, mostra como conferir que `icm_concussion.bundle` foi gerado (nome, local e tamanho maior que zero) e como confirmar no log do jogo a linha de carregamento do bundle.
- [ ] Com o bundle instalado, apertar a tecla de teste liga o efeito em até 0,2 s: a imagem aparece duplicada, ondulada, com vinheta, dessaturada e com leve separação de cores nas intensidades padrão, e sai com suavidade ao encerrar.
- [ ] A visão dupla acompanha o mundo sem atraso: ao girar a câmera 180° em até 0,5 s com o efeito ligado, em gravação quadro a quadro o deslocamento entre as duas imagens varia **apenas** pela oscilação configurada e **não aumenta com a velocidade do giro** (diferente das fotos do 029, em que a cópia ficava para trás).
- [ ] Com "Zoom nas bordas" ligado, em nenhuma combinação de "Distância da visão dupla", "Ondulação" e "Separação de cores" (cada uma de 0 a 1, inclusive todas no máximo) aparece borda, faixa preta, área vazia ou borda esticada nas laterais da tela, em gravação (16:9 e em uma proporção de tela diferente); o log informa o fator de zoom aplicado ao ligar o efeito.
- [ ] O HUD (mira, munição, painéis) permanece nítido e sem alteração de cor ou duplicação com o efeito no máximo.
- [ ] Todas as opções da tabela existem no F12 com os padrões, faixas e estados neutros indicados; intensidade geral 0 ou todas as camadas desligadas deixam a imagem sem nenhuma alteração visível; mudar valores durante o efeito aplica ao vivo; as opções de fotos do 029 não existem mais e valores antigos delas no arquivo de configuração não geram erro nem aviso.
- [ ] Desempenho: o FPS médio com o efeito ligado, medido durante 30 s na mesma cena (parado, mesmo mapa e resolução, 3 medições), cai no máximo 5 % em relação a 30 s sem o efeito (teto; o objetivo é ficar bem abaixo); o log do BepInEx ao encerrar traz o resumo com FPS durante × antes e o maior quadro durante o efeito; fora do efeito não há nenhum custo gráfico do mod (nenhum passe de tela ativo).
- [ ] Sem o arquivo do bundle (apagado ou renomeado), apertar a tecla liga só o balanço de câmera, o log registra **um único aviso** na sessão explicando o motivo e a tela não fica rosa, preta nem distorcida; repetir a tecla várias vezes, em uma ou várias raids, não gera mais avisos nem erros.
- [ ] O balanço de câmera, a tecla de teste, as rampas, o bloqueio por desmaio/queda/morte e o encerramento imediato do 029 continuam funcionando como antes (mesmos testes do 029 passam).
- [ ] **Dissipação gradual:** num efeito de 15 s com a dissipação final padrão (5 s), a intensidade fica constante até 10 s e cai suavemente a zero nos 5 s finais, sem degrau (o log informa o nível por segundo); com a dissipação em 0 o efeito termina de uma vez; encerrar manualmente sai em ~1 s.
- [ ] Com DLSS ou FSR ligados (cenário real do usuário), entrar e sair da mira com luneta com o efeito ativo não introduz piscada preta nem rastro novo: em gravação, a transição com o efeito **ligado** é igual à transição com o efeito **desligado** (inclusive com o mod SPT-Dynamic-External-Resolution instalado); qualquer piscada que também aconteça com o efeito desligado é pré-existente e não conta contra este item; o log registra cada suspensão temporária do visual.
- [ ] **Fika/multiplayer:** o efeito é exclusivamente local; nenhum pacote novo é enviado e, em teste com dois jogadores, o outro jogador não vê nenhuma alteração; a tecla funciona como host, como cliente e em jogo sem o FIKA.
- [ ] O carregamento do bundle (feito uma vez por sessão) não causa nenhum quadro acima de 200 ms durante a raid; o log informa o tempo de carregamento. <!-- review: limite de 200 ms é um valor inicial proposto — ajustar após medir. -->
- [ ] **Estado entre raids:** ao sair da raid com o efeito ligado (extração, morte, MIA/abandono, troca de mapa), a imagem volta ao normal e o efeito não reaparece na raid seguinte; os recursos gráficos criados pelo efeito (material, imagens temporárias, comandos de desenho) são liberados — o log informa 0 recursos alocados ao fim e ao início da raid; o bundle **permanece carregado** e não é contado como recurso do efeito; ele é carregado no máximo uma vez por sessão do jogo (o log mostra uma única linha de carregamento mesmo após 3 raids seguidas com o efeito acionado).

## Corner cases

- [ ] **Bundle de outra versão do Unity ou corrompido:** o mod trata como "bundle indisponível" (um aviso, sem erro repetido) e o balanço de câmera continua funcionando.
- [ ] **O jogo atualiza a versão do Unity:** o guia explica como descobrir a versão do Unity do jogo e que o bundle precisa ser refeito com a versão correta; até lá o mod cai no caso "bundle indisponível".
- [ ] **Qualidade baixa em placa de vídeo fraca ou resolução muito alta:** a opção "Qualidade: baixa" reduz o custo mantendo o efeito reconhecível; o teste registra o FPS nas duas qualidades.
- [ ] **Placa de vídeo ou API gráfica sem suporte ao shader:** o mod detecta que o shader não é suportado, não o aplica (nada de tela rosa) e registra um aviso.
- [ ] **Resolução, escala de renderização e upscalers (FSR/DLSS) alterados com o efeito ligado:** sem tela preta, imagem com tamanho errado ou erro no log; o efeito se suspende por um instante durante a troca e volta suavemente depois.
- [ ] **Mods que mudam a renderização na mira (ex.: SPT-Dynamic-External-Resolution, que troca supersampling/DLSS/FSR ao entrar e sair da mira com luneta e já causa uma piscada preta com upscaler):** o efeito do ICM nunca agrava essa piscada; se algo piorar, a opção "Desligar com upscaler" resolve e o problema fica registrado.
- [ ] **Mira óptica/ADS com ponto vermelho e com luneta:** o efeito não causa erro e **não é reduzido** ao mirar (o nível é o mesmo em pé e mirando); o teste registra como a imagem dentro da luneta se comporta (aceita, desde que sem erro).
- [ ] **Visão noturna/térmica ou outros efeitos de tela do jogo ligados ao mesmo tempo:** sem erro e sem inversão de ordem que deixe a tela inutilizável; o teste registra o resultado.
- [ ] **Desmaio do ICM, queda do FIKA ou morte durante o efeito:** o efeito encerra na hora (como no 029), a imagem volta ao normal e o escurecimento do desmaio não fica estranho.
- [ ] **Outros mods de câmera/tela (ex.: ActionPOV, BringBackConcussion, Realism):** o efeito não quebra nem é quebrado; se a concussão nativa estiver ativa ao mesmo tempo, os dois somam-se sem erro.
- [ ] **Bundle apagado ou trocado com o jogo aberto:** o mod continua usando o que já carregou e não trava; o novo arquivo só vale na próxima sessão do jogo.
- [ ] **Tecla acionada em sequência rápida e pausa/inventário aberto:** mesmas regras do 029 (estado final previsível, sem salto ao retomar).
- [ ] **Conforto:** a oscilação respeita o limite de 2 ciclos por segundo, sem piscadas bruscas; cada camada pode ser desligada para eliminar enjoo; a intensidade mínima elimina o efeito.

## Fora de escopo

- [ ] Zunido no ouvido e corte de sprint durante a concussão (peças separadas do futuro item de concussão do ICM).
- [ ] Gatilhos automáticos (tiro na cabeça, granada próxima, desmaio, despertar); o efeito continua sendo disparado só pela tecla de teste.
- [ ] Concussão de bots e remoção do BringBackConcussion.
- [ ] A definir: integração do efeito aprovado no item 027 e no futuro item de concussão (decidida depois da avaliação visual).

## Referências

- Item 029 (protótipo de concussão visual própria) e o log de teste do usuário (`E:\Tarkov Red Line\BepInEx\LogOutput.log`): captura funcionando, custo desprezível, HUD por cima do efeito, ponto "depois dos efeitos" sem imagem.
- Mod Climbable Ladders (já carrega AssetBundle de cena) e o SDK do EFT em `references/EscapeFromTushonka-SDK` (Unity 2022.3.43f1) como referência de infraestrutura Unity do repositório.

## Histórico

| Data | Evento |
|---|---|
| 2026-11-11 | Item criado via `/add-backlog-item` |
| 2026-11-11 | Spec funcional criada via `/create-spec` |
| 2026-11-11 | Pedido do usuário: cuidado com DLSS/FSR e mods de resolução (ex.: SPT-Dynamic-External-Resolution causa piscada preta) — critério, corner case e 2 opções avançadas acrescentados |
| 2026-11-11 | Revisão `/review-spec` — 9 gaps + 3 corner cases corrigidos; 3 trechos marcados com `<!-- review: -->` (carregamento no início da raid, multiplicador em mira estendido ao visual, limite de 200 ms) |
| 2026-11-11 | Decisão do usuário: **mirar (ADS) não reduz o efeito** (visual, balanço, som e movimento se mantêm; o multiplicador em mira deixa de existir) e **dissipação gradual nos últimos 5 s** de cada concussão (nada termina de uma vez) |