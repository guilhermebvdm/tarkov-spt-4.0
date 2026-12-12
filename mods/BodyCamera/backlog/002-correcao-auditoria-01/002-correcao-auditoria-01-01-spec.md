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
- Ao morrer, extrair, virar espectador ou ligar a câmera livre do FIKA, o BodyCam se desliga sozinho e devolve a câmera ao jogo. Ao voltar à primeira pessoa com o jogador vivo, ele se religa.
- A terceira pessoa do próprio BodyCam (tecla "Third Person" e câmera no cano) **não** conta como troca de visão: continua funcionando como hoje. Só a visão controlada pelo jogo ou pelo FIKA desliga o BodyCam.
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

**Diagnóstico (novo, só com "Debug Logging" ligado)**
- Ao sair da raid, o mod grava no log uma linha com:
  - quantas fontes de som próprias estão tocando;
  - se ainda guarda referência ao jogador ou ao mundo da raid encerrada;
  - quanta memória de vídeo a lente mantém.

  É a base dos critérios de fim de raid e de sons abaixo.
- Uma opção de teste na seção "99. Debug" força um erro no patch da câmera, para verificar o limite de log e o desligamento do subsistema. Com a opção desligada (padrão), nada muda. Decisão 2026-12-11: criar a opção.

**Identidade do build**
- O plugin do `modded-V2` sai com versão própria, para você distinguir no F12 e no log qual DLL está instalada: **2.0.0** (decisão 2026-12-11). GUID e nome continuam "BodyCamera", então só uma das DLLs (`modded` ou `modded-V2`) pode ficar instalada por vez.

**Suspeitas: registro do teste**
- Para `AUD-01-07`, `AUD-01-09` e `AUD-01-25`, o resultado do teste em jogo é registrado no relatório de auditoria (confirmado ou não, com a observação). Se confirmado, a correção entra neste item; se não, o achado é marcado como rejeitado.

## Critérios de aceite

- [ ] **Custo da lente:** medir o tempo médio de quadro por 30 s, parado no mesmo ponto do mesmo mapa e com a mesma resolução, em três situações: lente ligada antes da correção, lente ligada depois e lente desligada. A diferença entre "lente ligada" e "lente desligada" cai, medida pelo mesmo método. Sem meta fixa: você julga o ganho (decisão 2026-12-11).
- [ ] **Visual da lente:** comparar capturas de tela lado a lado, antes e depois, no mesmo ponto: valores padrão, cada ajuste da aba "7. Lens" no mínimo e no máximo, e a terceira pessoa do BodyCam. O critério é a sua aprovação: nenhuma diferença que você aponte como regressão.
- [ ] **Respiração de susto:** atirar de mais de 100 m sem a bala passar perto do jogador não aumenta a respiração de susto, conferido pela linha de depuração da respiração. Uma bala passando a menos de 2 m continua aumentando.
- [ ] **Limite de log:** com "Debug Logging" e a opção de erro forçado ligados, o `LogOutput.log` recebe no máximo uma linha desse erro por segundo. A sobreposição, os sons e a respiração continuam funcionando.
- [ ] **Sons parados:** com o mod desligado pelo F8, e também no menu depois de sair da raid, a linha de diagnóstico de fim de raid mostra 0 fontes de som do BodyCamera tocando.
- [ ] **Contador de munição:** na checagem de pente, só o contador de munição some; trocar o modo de disparo durante a checagem mostra a mensagem normalmente.
- [ ] **Fika/multiplayer:** numa raid FIKA com 2 jogadores e o BodyCam ligado:
  - ao morrer, a câmera de espectador se move livremente;
  - ligando a câmera livre do FIKA, ela se move livremente;
  - levando tiro de bot ou de outro jogador, o tremor de impacto aparece;
  - o outro jogador continua ouvindo a respiração ofegante do jogador com BodyCam.
- [ ] **Estado entre raids:**
  - Em raid 1 → extração → raid 2, os efeitos funcionam na raid 2 como na raid 1.
  - O mesmo vale após morte e após saída para o menu (alt-F4 para o menu).
  - No menu entre as raids, a linha de diagnóstico mostra que o mod não guarda o jogador nem o mundo da raid encerrada, e que a lente não mantém memória de vídeo.
  - Com a opção de erro forçado ligada na raid 1, o subsistema afetado volta a funcionar na raid 2 com a opção desligada.

## Corner cases

- [ ] **Troca de resolução ou de modo de janela com a lente ligada:** o efeito da lente se ajusta sem imagem esticada nem tela preta.
- [ ] **O efeito de imagem não carrega** (arquivo ausente, placa de vídeo sem suporte): a lente se desliga sozinha com uma linha de aviso no log, e o resto do mod continua.
- [ ] **Upscaler ligado (DLSS ou FSR, inclusive pelo mod de resolução dinâmica) — obrigatório, você joga com upscaler:** a lente é aplicada uma única vez sobre a imagem final, sem corte nem duplicação, e a sobreposição fica legível. Precisa ser testado com upscaler ligado e desligado. O histórico do repositório mostra que efeitos aplicados no fim da imagem falham com o upscaler; isso pesa na spec técnica do shader.
- [ ] **Terceira pessoa do BodyCam e câmera no cano:** continuam funcionando, com a lente aplicada, e não desligam o BodyCam como se fossem a câmera livre do FIKA.
- [ ] **Morrer com o menu F8 aberto:** o menu fecha e o BodyCam se desliga sem prender a câmera do espectador.
- [ ] **Ligar e desligar o BodyCam várias vezes seguidas** (F8 ou tecla de atalho), inclusive em ADS e encostado numa parede: a câmera volta sempre à posição do jogo, sem tremer nem travar.
- [ ] **Sair da raid para o hideout:** o BodyCam fica inativo no hideout, sem sons tocando, e volta na raid seguinte.
- [ ] **Fim de raid por alt-F4 para o menu no meio de um tiroteio**, com sons e respiração tocando: nada continua tocando no menu.
- [ ] **Tiroteio intenso, com muitos bots atirando ao mesmo tempo:** a respiração de susto não satura sem bala perto. O custo do BodyCam (FPS com ele ligado menos FPS com ele desligado) não aumenta em relação ao mesmo lugar sem tiroteio.
- [ ] **Tiro de mina ou de sniper no FIKA,** caminhos simulados de dano: o tremor de impacto aparece. Dano que o jogo bloqueou ou aplicado a jogador já morto não gera tremor.
- [ ] **Mod instalado no host headless do FIKA,** sem câmera nem jogador local: nenhum erro repetido no log do headless.
- [ ] **Primeira raid da sessão:** carregar os sons não causa engasgo perceptível ao entrar na raid.

## Fora de escopo

- [x] Alterar `original/` (código do autor) ou `modded/` (port puro do 1.1.0). Toda a correção fica no `modded-V2`.
- [x] Reportar os achados ao autor no GitHub (decisão 2026-12-11).
- Mudar valores padrão do F8 **não** foi excluído: pode entrar se a spec técnica justificar, mas nenhuma mudança de padrão está prevista hoje.

## Referências

- [Relatório de auditoria 01](../../docs/relatorio-auditoria-codigo-01.md): detalhe técnico de cada achado, com arquivo e linha.
- [Item 001 — port 4.1 → 4.0](../001-port-spt-41-to-40/001-port-spt-41-to-40-05-asbuild.md).

## Histórico

| Data | Evento |
|---|---|
| 2026-12-11 | Item criado via `/add-backlog-item` |
| 2026-12-11 | Revisão `/review-spec` — 6 gaps + 5 corner cases corrigidos; 5 trechos aguardam decisão |
| 2026-12-11 | Decisões: sem meta fixa de desempenho; upscaler obrigatório; reportar ao autor fora de escopo |
| 2026-12-11 | Decisões: criar a opção de erro forçado; versão 2.0.0. Nenhum trecho pendente |
