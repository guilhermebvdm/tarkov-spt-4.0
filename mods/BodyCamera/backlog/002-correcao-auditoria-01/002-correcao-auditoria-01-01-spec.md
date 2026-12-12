# 002 — correcao-auditoria-01

**Mod:** BodyCamera
**Status:** Backlog
**Criado:** 2026-12-11

## Visão geral

Corrigir no `modded-V2` os 27 achados aceitos da [auditoria de código 01](../../docs/relatorio-auditoria-codigo-01.md) (`AUD-01-01` a `AUD-01-27`). Decisões do usuário em 2026-12-11:
- **Lente:** reescrita como um único efeito de imagem (shader), em vez de vários desenhos.
- **Abrangência:** os três problemas altos de FIKA e de respiração entram, junto com todos os médios e baixos.
- **Suspeitas:** os três achados marcados como suspeita (`AUD-01-07`, `AUD-01-09`, `AUD-01-25`) só são corrigidos se o teste em jogo confirmar o defeito.

O objetivo é que o mod rode mais leve e funcione no FIKA. Fora o que cada achado corrige, a aparência e o comportamento devem continuar os do BodyCamera 1.1.0.

## Comportamento atual

Comportamento descrito pela leitura do código do port 1.1.0 (`modded-V2`). Nada disto foi observado em jogo ainda.

**Desempenho**
- Com "Lens Effects" ligado (padrão), a lente copia a tela inteira e redesenha a imagem cerca de 17 vezes por quadro. É o maior custo de FPS do mod.
- Também por quadro, o mod:
  - recria o texto do relógio da sobreposição;
  - lança até 11 raios de física para inclinar a arma nas quinas;
  - procura de novo a câmera ativa;
  - consulta propriedades do jogo por reflexão.
- Com o menu F8 aberto, o mod cria listas novas a cada evento de interface.
- Depois da primeira raid, 12 sons em loop (vento, roupa, tremor, respiração) continuam tocando com volume zero pelo resto da sessão, inclusive no menu.
- Todo início de raid relê do disco os arquivos de som na thread principal, o que pode causar um engasgo.

**FIKA / coop**
- Morrendo com o BodyCam ligado, a câmera de espectador e a câmera livre do FIKA ficam presas no peito do corpo.
- Levar tiro em coop não gera o tremor de impacto.
- A respiração ofegante do jogo deixa de ser enviada aos outros jogadores.

**Lógica**
- A respiração de susto dispara com qualquer bala do mapa, não só com as que passam perto.
- Esconder o contador de munição durante a checagem de pente também esconde a mensagem de troca de modo de disparo.

**Fim de raid e robustez**
- Ao sair da raid, o mod continua segurando o jogador, o mundo e partes do modelo da raid anterior até a próxima começar.
- As imagens da lente ficam ocupando memória de vídeo a sessão toda: ~25 MB em 1080p e ~100 MB em 4K.
- Os sons do bipe são recriados a cada raid sem liberar os anteriores.
- Um erro dentro do patch da câmera ou da arma grava uma linha de erro com o rastro completo a cada quadro.
- Se a ligação de um patch falhar, os patches seguintes da lista também deixam de ser ligados, sem aviso.
- Depois de qualquer erro, a câmera no cano e o ponto de mira ficam desligados até reiniciar o jogo.
- 27 tratamentos de erro descartam a falha sem registrar nada.
- Há código sem uso: a classe do antigo "Look Shake" e 6 funções e campos.

**Suspeitas (dependem de teste em jogo)**
- **`AUD-01-07`:** com o F8 aberto, o personagem pode continuar com a última ação, como andar ou atirar.
- **`AUD-01-09`:** o balanço da arma pode desviar o tiro em relação à mira.
- **`AUD-01-25`:** ao desligar o BodyCam encostado numa parede, a câmera pode travar por alguns quadros.

## Comportamento desejado

**Desempenho**
- A lente produz o mesmo visual de hoje em um único passe de efeito de imagem, sem copiar a tela por captura. Isso inclui olho de peixe, borrão radial, sujeira, vinheta e sobreposição, e os ajustes do F8 continuam valendo.
- O trabalho por quadro só acontece quando o resultado muda:
  - o relógio é remontado uma vez por segundo;
  - a câmera é procurada de novo só quando a anterior deixa de valer;
  - os raios de quina rodam em frequência reduzida.
- O menu aberto não cria listas a cada evento.
- Os sons em loop param de fato quando o volume chega a zero ou o mod está inativo, e voltam com fade quando necessário.
- Os arquivos de som são carregados uma vez por sessão, ou fora da thread principal.

**FIKA / coop**
- Ao morrer, extrair, virar espectador ou ligar a câmera livre do FIKA, o BodyCam se desliga sozinho e devolve a câmera ao jogo. Ao voltar a primeira pessoa com o jogador vivo, ele se religa.
- O tremor de impacto dispara em solo e em coop, apenas para dano que o jogo de fato aplicou.
- A respiração do jogo silenciada pelo BodyCam continua sendo enviada aos outros jogadores do FIKA.

**Lógica**
- A respiração de susto só reage a balas que o jogo considera passando perto do jogador, o mesmo critério do som de bala passando.
- Só o contador de munição é escondido durante a checagem de pente; a mensagem de modo de disparo continua aparecendo.

**Fim de raid e robustez**
- Ao fim da raid (extração, morte, MIA ou saída para o menu), o mod solta todas as referências à raid e libera as imagens da lente e os sons que criou.
- Um erro em código por quadro é registrado uma vez, ou com frequência limitada, e desliga só o subsistema afetado.
- A falha de um patch não impede os outros de serem ligados.
- Os subsistemas desligados por erro voltam a ser tentados na raid seguinte.
- Todo tratamento de erro registra a falha pelo menos uma vez com o registro de depuração ligado.
- O código sem uso é removido.

**Suspeitas:** cada uma só é corrigida se o teste em jogo confirmar o defeito. Se não confirmar, o achado é marcado como rejeitado no relatório, com a observação do teste.

## Critérios de aceite

- [ ] Medir o tempo de quadro no mesmo ponto do mapa, com a lente ligada, antes e depois. O custo da lente cai de forma mensurável.
- [ ] Comparar capturas de tela lado a lado: o visual da lente não muda de forma perceptível com os valores padrão e com os valores extremos de cada ajuste da aba "7. Lens".
- [ ] Atirar de longe, a mais de 100 m e sem passar perto do jogador, não aumenta a respiração de susto. Uma bala passando perto continua aumentando.
- [ ] Com o registro de depuração ligado e um erro forçado no patch da câmera, o `LogOutput.log` recebe no máximo uma linha por segundo desse erro, e os outros efeitos do mod continuam funcionando.
- [ ] Com o mod desligado ou fora da raid, nenhuma fonte de som do BodyCamera fica tocando, conferido pela lista de fontes de áudio ativas no registro de depuração.
- [ ] Na checagem de pente, só o contador de munição some; trocar o modo de disparo durante a checagem mostra a mensagem normalmente.
- [ ] **Fika/multiplayer:** numa raid FIKA com 2 jogadores e o BodyCam ligado:
  - ao morrer, a câmera de espectador se move livremente;
  - ligando a câmera livre do FIKA, ela se move livremente;
  - levando tiro de bot ou de outro jogador, o tremor de impacto aparece;
  - o outro jogador continua ouvindo a respiração ofegante do jogador com BodyCam.
- [ ] **Estado entre raids:**
  - Em raid 1 → extração → raid 2, os efeitos funcionam na raid 2 como na raid 1.
  - O mesmo vale após morte e após saída para o menu.
  - No menu entre as raids, o registro de depuração mostra que o mod não guarda o jogador nem o mundo da raid anterior.
  - Um erro forçado na câmera no cano na raid 1 não a deixa desligada na raid 2.

## Corner cases

- [ ] **Troca de resolução ou de modo de janela com a lente ligada:** o efeito da lente se ajusta sem imagem esticada nem tela preta.
- [ ] **Placa de vídeo ou configuração em que o efeito de imagem não carrega:** a lente se desliga sozinha com uma linha de aviso no log, e o resto do mod continua.
- [ ] **Morrer com o menu F8 aberto:** o menu fecha e o BodyCam se desliga sem prender a câmera do espectador.
- [ ] **Ligar e desligar o BodyCam (F8 ou tecla de atalho) várias vezes seguidas, inclusive em ADS e encostado numa parede:** a câmera volta sempre à posição do jogo, sem tremer nem travar.
- [ ] **Fim de raid por alt-F4 para o menu no meio de um tiroteio**, com sons e respiração tocando: nada continua tocando no menu.
- [ ] **Tiroteio intenso, com muitos bots atirando ao mesmo tempo:** a respiração de susto não satura sem bala perto, e o FPS não cai mais do que sem o BodyCam no mesmo cenário.
- [ ] **Tiro de mina ou de sniper no FIKA,** caminhos simulados de dano: o tremor de impacto aparece.
- [ ] **Primeira raid da sessão:** o primeiro carregamento dos sons não causa engasgo perceptível ao entrar na raid.

## Fora de escopo

- [ ] A definir

## Referências

- [Relatório de auditoria 01](../../docs/relatorio-auditoria-codigo-01.md): detalhe técnico de cada achado, com arquivo e linha.
- [Item 001 — port 4.1 → 4.0](../001-port-spt-41-to-40/001-port-spt-41-to-40-05-asbuild.md).

## Histórico

| Data | Evento |
|---|---|
| 2026-12-11 | Item criado via `/add-backlog-item` |
