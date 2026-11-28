# 031 — Áudio da concussão

**Mod:** TRL-ImmersiveCombatMedicine
**Status:** Backlog
**Criado:** 2026-11-11

## Visão geral

O efeito de concussão do ICM (itens 029 e 030) já tem imagem (visão dupla, ondulação, vinheta, cor) e balanço de câmera, mas é **mudo**. Este item cria o áudio da concussão, na mesma lógica do visual: **zunido**, **abafamento** (ouvido tampado), **distorção** com **eco curto** (o som também fica "duplicado", par da visão dupla) e uma **redução moderada do volume do mundo**. Tudo segue o mesmo nível de choque do efeito visual (por enquanto disparado pela tecla de teste; os gatilhos reais vêm no item 033) e é ajustável no F12.

O item também resolve dois cuidados: o volume geral do jogo passa a ter **um único dono** (para o abaixamento do desmaio e o da concussão não brigarem) e o **zunido nativo do jogo** é suprimido enquanto o nosso estiver no ar (para nunca haver dois zunidos).

## Comportamento atual

- O ICM só mexe no áudio em um caso: ao desmaiar, abaixa o **volume geral** do jogo (de 100% até ~5%) e o devolve ao acordar. Não existe zunido, abafamento, distorção nem eco da concussão.
- O efeito de concussão de teste (030) liga só a imagem e o balanço de câmera.
- O jogo vanilla, quando aplica sua concussão nativa, toca o **zunido nativo**: um apito com abafamento e queda de volume, que dura **no mínimo 15 s** e **não acontece para quem usa headset**. Se o efeito do ICM e o nativo ocorrerem juntos, haveria dois zunidos sobrepostos.
- O usuário removeu o mod BringBackConcussion, que antes controlava esse zunido nativo.

## Comportamento desejado

- Com o efeito de concussão ativo, o áudio aplica **camadas independentes**, cada uma proporcional ao **nível de choque** atual (o mesmo que dirige o visual):
  1. **Zunido:** o apito agudo da concussão, usando o **som de apito que o próprio jogo já tem** (nenhum arquivo de som novo), tocando de forma **contínua, sem emenda ou repetição audível**, durante todo o seu tempo. O volume sobe e desce com o choque e **respeita os controles de volume do próprio jogo** (não os ignora).
  2. **Abafamento:** os sons agudos do mundo são cortados (ouvido tampado); quanto maior o choque, mais abafado.
  3. **Distorção:** o som do mundo fica "sujo/quebrado" em grau proporcional ao choque.
  4. **Eco curto:** um eco de poucas dezenas de milissegundos duplica o som, par sonoro da visão dupla.
  5. **Volume do mundo:** o volume geral cai **moderadamente** (por padrão não chega ao silêncio): você ainda ouve passos e tiros, só mais baixos e abafados.
- **O zunido dura mais que o visual:** as camadas de **abafamento, distorção, eco e volume do mundo** seguem o **mesmo envelope do efeito visual** e terminam junto com ele; só o **zunido** tem uma **cauda**: depois que o visual acaba, ele continua e se dissipa por mais tempo (padrão: a duração total do zunido é **50% maior** que a do visual), como "o ouvido ainda não voltou". Exemplo com o padrão: um efeito visual de 10 s (5 s constante + 5 s de dissipação) tem zunido de 15 s (10 s constante + 5 s de dissipação final).
- **Headset (só fontes acústicas):** quem tem **qualquer headset equipado no slot de ouvido** tem a **parte sonora** do efeito (zunido, abafamento, distorção, eco e volume do mundo) **reduzida** (padrão: **40% a menos**, nunca anulada) **apenas quando a fonte do choque é acústica**: **explosão (granada, mina, granada ou tiro de luz e som)**. Em **tiro ou fragmento na cabeça** e em **queda** o headset **não reduz** o som (o zunido vem do impacto, não do ouvido; quem ajuda no impacto é o capacete, item 033). O headset **nunca** reduz a imagem nem o movimento. Fones comuns e protetores auditivos recebem a **mesma** redução por enquanto (decisão do usuário), e nenhuma fonte anula o efeito por completo como faz o vanilla. Se o jogador trocar de headset ou tirá-lo no meio do efeito, o fator passa a valer sem salto.
- **Volume geral com dono único:** o volume final do jogo é o **produto** do fator do desmaio pelo fator da concussão, calculado em um só lugar. Desmaio e concussão ao mesmo tempo nunca brigam nem deixam o volume preso. **Como (decisão técnica, 2026-11-11):** o volume do mundo da concussão passa pelo **mixer do jogo** (grupos de mundo e de armas), e não pelo volume global do Unity, para **não reduzir a voz do SFT**; o volume global continua carregando só o fator do desmaio. O produto dos dois fatores continua valendo e aparece no log.
- **Sem zunido nativo duplicado:** enquanto o efeito de concussão do ICM estiver ativo, o zunido nativo do jogo é **suprimido** (o do ICM é o único); o interruptor de supressão fica no F12 (avançado). Fora do efeito do ICM, o jogo se comporta como o vanilla.
- **Tudo ajustável no F12**, com opção de desligar o áudio da concussão por completo (aí o efeito continua só visual, como hoje).
- O áudio da concussão é **local**: nenhum outro jogador ouve nada de diferente e nenhum pacote novo é enviado.
- **Contrato com o SFT:** o ICM **publica**, para leitura por outros mods, o **nível de "ouvido ferido"** (0 a 1, o mesmo nível de choque do efeito, já com a dissipação gradual e a redução do headset aplicadas) e se o jogador está **desmaiado ou caído**. Se o SFT (ou outro mod) não estiver instalado, nada muda; se o ICM não estiver instalado, quem lê recebe zero. O ICM não depende do SFT.
- **Mirando (ADS), o áudio não muda** (decisão do usuário, 2026-11-11): o efeito sonoro se mantém igual ao mirar; nenhum multiplicador em mira afeta o áudio.
- **Dissipação gradual:** nos **últimos 5 s** do seu tempo (mesma opção "Dissipação final" do 030; no máximo metade da duração) cada camada sonora diminui **suavemente até zero**, cada uma ao fim do **seu** tempo (o zunido, ao fim da cauda); o áudio nunca termina de uma vez.

### Parâmetros no F12 (seção `15. Concussão (Áudio)`)

Valores **provisórios para teste**, a calibrar em jogo; só viram definitivos após validação do usuário.

| Opção | Padrão | Faixa | Estado neutro |
|---|---|---|---|
| Áudio da concussão habilitado | ligado | liga/desliga | desligado = o efeito fica só visual |
| Volume do zunido | 0,6 | 0 a 1 | 0 = sem zunido |
| Intensidade do abafamento | 0,6 | 0 a 1 | 0 = sem abafamento |
| Intensidade da distorção | 0,35 | 0 a 1 | 0 = sem distorção |
| Intensidade do eco | 0,3 | 0 a 1 | 0 = sem eco |
| Redução do volume do mundo | 0,35 | 0 a 0,7 | 0 = volume do mundo inalterado |
| Cauda do zunido (multiplicador da duração) | 1,5 | 1 a 3 | 1 = o zunido acaba junto com o visual |
| Redução pelo headset (fontes acústicas) | 0,4 | 0 a 0,8 | 0 = headset não reduz; o máximo (0,8) ainda deixa 20% do efeito |
| Suprimir zunido nativo (avançado) | ligado | liga/desliga | desligado = o zunido nativo do jogo pode tocar junto |

## Critérios de aceite

- [ ] Com a tecla de teste (ponto do numérico) em raid, o zunido e o abafamento ficam audíveis logo após ligar o efeito: o log informa o fator aplicado de cada camada e, em até **0,3 s**, cada fator passa de **50%** do seu valor alvo e sobe de forma suave até o nível configurado (intensidade geral do efeito multiplicada pela de cada camada).
- [ ] A distorção e o eco são audíveis na intensidade padrão e some cada um quando a respectiva opção vai a 0 (comparação ouvindo, com um som de tiro ou passo como referência), e todas as camadas desligadas deixam o áudio idêntico ao normal.
- [ ] **Cauda do zunido:** com a cauda em 1,5 e o efeito visual durando 10 s, o abafamento, a distorção, o eco e o volume do mundo acabam junto com o visual e o **zunido** continua por mais **5 s** (15 s no total), dissipando-se sem corte (o log informa o instante de fim do visual e o do fim do zunido).
- [ ] **Dissipação gradual:** nos últimos 5 s do tempo de cada camada (o zunido, ao fim da cauda), o fator da camada diminui suavemente a zero, sem degrau nem estalo (o log informa o fator das camadas por segundo).
- [ ] **Zunido contínuo:** em um efeito de 15 s o zunido toca do início ao fim sem falhas, estalos nem repetições audíveis (ouvindo) e o log informa uma única reprodução ativa do zunido por vez.
- [ ] **Controles de volume do jogo:** com o volume de efeitos do jogo reduzido, o zunido e as demais camadas ficam proporcionalmente mais baixos, e com o volume do jogo no mínimo o efeito não gera erro (comparação ouvindo e pelo log).
- [ ] **Desempenho:** com o áudio da concussão ligado o FPS não cai de forma perceptível (o resumo do log do efeito informa `fps-durante` e `fps-antes`), e fora do efeito o custo do áudio da concussão é zero (nenhum componente de áudio ativo).
- [ ] O volume do mundo cai de forma moderada: com a redução padrão, o volume geral mínimo durante o efeito não fica abaixo de 65% do normal (o log informa o fator mínimo aplicado) e devolve a 100% ao fim.
- [ ] **Headset por tipo de fonte:** com headset equipado, uma **explosão** (ex.: granada a 1 m) tem o fator das camadas sonoras em **60%** do valor sem headset (redução padrão 0,4), nunca zero; um **tiro na cabeça** ou uma **queda** com o mesmo nível de choque **não** tem o som reduzido pelo headset; a imagem e o movimento **nunca** são reduzidos pelo headset (o log informa a fonte, o tipo e o fator aplicado); trocar de headset durante o efeito não gera estalo nem salto.
- [ ] Com o desmaio e a concussão ativos ao mesmo tempo, o volume geral final é o produto dos dois fatores (o log informa os dois fatores e o produto), e ao fim dos dois volta a exatamente 100%.
- [ ] O zunido nativo do jogo **não toca** enquanto o efeito de concussão do ICM está ativo (o log informa quantas tentativas do zunido nativo foram suprimidas no efeito); com a supressão desligada no F12, o comportamento do jogo é o vanilla.
- [ ] Com o áudio da concussão desligado no F12, o efeito visual e o balanço de câmera funcionam como no 030 e nada muda no áudio.
- [ ] **Contrato com o SFT:** com o SFT instalado, o nível de "ouvido ferido" e o estado de desmaio publicados pelo ICM acompanham o efeito (o log informa o valor publicado por segundo e o SFT o lê); sem o SFT instalado o efeito do ICM funciona igual; a redução do volume do mundo e os filtros do ICM **não alteram a voz do SFT** (comparação ouvindo um aliado falar, com o efeito ligado e o tratamento de voz do SFT desligado: a voz permanece normal).
- [ ] **Fika/multiplayer:** o áudio da concussão é só do jogador dono do efeito; nenhum pacote novo é enviado e, em teste com dois jogadores, o outro jogador não ouve zunido, distorção nem eco do seu efeito; a tecla funciona como host, como cliente e em jogo sem o FIKA.
- [ ] **Estado entre raids:** ao sair da raid com o efeito ligado (extração, morte, MIA/abandono, troca de mapa), o volume volta a 100%, nenhum filtro de áudio permanece ativo, nenhum som do efeito continua tocando, e o log do início da raid seguinte informa 0 recursos de áudio alocados; após 3 raids seguidas com o efeito acionado nada fica acumulado.

## Corner cases

- [ ] **Desmaio durante a concussão:** o efeito visual e o sonoro da concussão **encerram na hora** (como no 030); o áudio do desmaio segue sozinho e volta ao normal quando o jogador acorda.
- [ ] **Morte, extração ou troca de mapa com o áudio ativo:** nada fica preso (volume, filtros, zunido); o menu e o esconderijo têm áudio normal.
- [ ] **Zunido nativo disparado por outra fonte** (outro mod, estimulante com efeito colateral, zona do mapa) enquanto o efeito do ICM está ativo: é suprimido como qualquer outro; quando o ICM não está ativo, vale o comportamento do jogo.
- [ ] **Jogo sem som, volume do jogo no mínimo ou ouvinte ausente:** o efeito não gera erro e o visual segue.
- [ ] **Tecla acionada em sequência rápida (liga/desliga):** o áudio acompanha a mesma regra do visual (estado final previsível), sem estalo e sem som residual.
- [ ] **Pausa, inventário ou menu aberto:** o áudio do efeito não avança nem estala; o volume volta ao ponto correto ao retomar.
- [ ] **Outros mods de áudio** (ex.: mods de ambiente, de abafamento ou de voz): o efeito não os quebra e não é quebrado por eles; os volumes somam sem acumular em 100% ou ficar preso.
- [ ] **Voz de jogadores (chat de voz) e sons de interface:** o **ICM não processa nenhuma voz**: o tratamento da voz sob concussão e desmaio é feito pelo **TRL-SpeakFromTarkov (SFT)**, que já isola a voz dos efeitos do ouvinte (decisão do usuário, 2026-11-11); o VOIP do próprio FIKA **não é tocado** (com o SFT ligado ele nem é iniciado). Os filtros e a redução do volume do mundo do ICM **não alteram a voz do SFT**; os sons de menu e de interface fora da raid também não são afetados.
- [ ] **Headset tirado ou colocado durante o efeito, e fones x protetores auditivos:** o fator muda sem salto; nesta versão todos os headsets reduzem igual (40% por padrão) e só em fontes acústicas.
- [ ] **Intensidade do efeito em 0 ou áudio desligado no meio do efeito:** o áudio some suavemente (sem estalo) e nada fica residual.
- [ ] **Conforto:** a distorção e o eco têm limite de intensidade e variam devagar (sem tremor rápido do som); o volume do mundo nunca vai a zero com os valores padrão.

## Fora de escopo

- [ ] Gatilhos automáticos (granada, tiro, queda, capacete) e o cálculo do nível de choque real: item 033; aqui o nível vem do efeito de teste do 030.
- [ ] Cambaleio, corte de sprint e tropeção: item 032.
- [ ] Tratamento da **voz** sob concussão e desmaio (abafamento da voz, piso de volume, microfone cortado ao desmaiar, voz arrastada): item novo no **TRL-SpeakFromTarkov** (`mods/TRL-SpeakFromTarkov/backlog`).
- [ ] A definir: sons novos (por exemplo, zunido personalizado em arquivo próprio) além do apito que o jogo já tem.
- [ ] A definir: reduzir **mais** o efeito para protetores auditivos (tipo Peltor/Sordin) do que para fones comuns (decisão do usuário: por enquanto todos iguais).
- [ ] A definir: som de impacto de capacete e visor (os três sons que o BringBackConcussion tinha) como item próprio.

## Referências

- Itens 029 e 030 (efeito de concussão visual e shader) e 027 (áudio do desmaio com atraso): este item depende apenas do **fator de volume do desmaio** (o atual e, quando o 027 for implementado, o com atraso de 1 s); o 027 mantém decisões próprias pendentes.
- Auditoria da sessão de 2026-11-11: o único controle de áudio do ICM hoje é o volume geral do desmaio; o zunido nativo do jogo dura no mínimo 15 s, não vale para headset e dispara quando uma concussão nativa é aplicada.
- Memória do projeto: plano de efeitos colaterais de combate (zunido sempre ativo, headset, três sons do BringBackConcussion).

## Histórico

| Data | Evento |
|---|---|
| 2026-11-11 | Item criado via `/add-backlog-item` |
| 2026-11-11 | Spec funcional criada via `/create-spec` |
| 2026-11-11 | Decisão do usuário: valores provisórios confirmados |
| 2026-11-11 | Decisão do usuário: os itens 031, 032 e 033 são construídos em partes, mas o **build entregue** terá todos aplicados juntos (um único build/versão) |
| 2026-11-11 | Decisão do usuário: **mirar (ADS) não reduz o efeito** (visual, balanço, som e movimento se mantêm; o multiplicador em mira deixa de existir) e **dissipação gradual nos últimos 5 s** de cada concussão (nada termina de uma vez) |
| 2026-11-11 | Revisão `/review-spec` — 8 gaps + 2 corner cases corrigidos; 1 trecho marcado com `<!-- review: -->` (voz de aliados) |
| 2026-11-11 | Decisão do usuário: a **voz** fica a cargo do TRL-SpeakFromTarkov (o ICM só publica o nível de ouvido ferido e o estado de desmaio); marcador da voz de aliados resolvido; item aberto no backlog do SFT |
| 2026-11-11 | Decisão do usuário: o **headset** reduz só a parte **sonora** e só em fontes **acústicas** (explosão, mina, luz e som), 40% por padrão, nunca zero; **não** ajuda em tiro na cabeça nem em queda (quem ajuda no impacto é o capacete); fones e protetores auditivos **iguais** por enquanto; nenhuma fonte anula tudo como no vanilla |
| 2026-11-11 | Decisão do usuário: item **034** inclui a **recaída** da concussão (nova concussão por esforço) **sem zunido**, mas com a distorção do som; a camada de zunido precisa poder ser desligada por fonte |
| 2026-11-11 | Alinhamento com a spec técnica: volume do mundo e abafamento pelo **mixer do jogo** (a voz do SFT fica intacta); desmaio segue no volume global; contrato com o SFT = classe pública `IcmAudioContract` (versão 1) |
