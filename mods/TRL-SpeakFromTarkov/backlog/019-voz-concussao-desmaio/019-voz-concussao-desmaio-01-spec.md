# 019 — Voz sob concussão e desmaio

**Mod:** TRL-SpeakFromTarkov
**Status:** Backlog
**Criado:** 2026-11-11

## Visão geral

O TRL-ImmersiveCombatMedicine (ICM) está ganhando efeitos de concussão (imagem, som do mundo e movimento) e já tem o desmaio. Quem fala é o SFT, que **substitui o VOIP do FIKA** e toca cada voz numa fonte própria, **isolada dos filtros globais do ouvinte**. Por isso o tratamento da **voz** sob concussão e desmaio fica **no SFT** (decisão do usuário, 2026-11-11), e o ICM só **publica** dois dados: o **nível de "ouvido ferido"** e se o jogador está **desmaiado ou caído**.

O SFT passa a: (1) deixar o ouvinte concussionado ouvir os aliados **abafados, mas sempre inteligíveis**; (2) **cortar o microfone de quem está desmaiado ou caído** (inconsciente não fala); (3) opcionalmente, fazer a **voz do concussionado sair arrastada** para os outros. O VOIP do FIKA não é tocado.

## Comportamento atual

- O SFT toca a voz de cada jogador numa fonte de áudio própria que **ignora os filtros do ouvinte** e é processada por um filtro de passa-baixa e um ganho por voz (usados hoje para oclusão por parede e para o mixer de volume por jogador).
- Com o SFT ligado, o VOIP do FIKA nem é iniciado; com o SFT desligado, vale o do FIKA.
- O SFT não sabe nada de concussão nem de desmaio: um jogador desmaiado continua transmitindo o que o microfone captar, e quem está concussionado ouve os aliados com a mesma nitidez de sempre.
- O backlog do SFT tem o item 004 (abafamento da própria voz por máscara, eco interno e distorção sob dor grave), ainda não implementado, com pontos de contato com este item.

## Comportamento desejado

- **Contrato com o ICM (opcional):** se o ICM estiver instalado, o SFT lê dele, a cada quadro, o **nível de "ouvido ferido"** (0 a 1; já inclui a dissipação gradual e a redução do headset) e o estado **desmaiado/caído**. Se o ICM não estiver instalado, estiver desligado ou o dado não puder ser lido, o SFT trata como **zero** e **nada muda**, registrando **um único aviso** no log. O SFT não depende do ICM e o ICM não depende do SFT.
- **Ouvir os aliados (concussão):** proporcional ao nível de ouvido ferido, a voz ouvida fica **abafada** (agudos cortados) e **mais baixa**, mas com um **piso de volume**: nunca cai abaixo do piso (padrão **35%** do volume normal) e nunca fica muda, para o jogador ainda entender o aliado. A voz ouvida **não é distorcida** (nada de ruído que atrapalhe a compreensão). O nível sobe e desce suavemente, sem degraus (a dissipação gradual já vem do ICM; o SFT apenas suaviza).
- **Desmaiado ou caído não fala (ligado por padrão):** enquanto o jogador local está desmaiado ou caído, o **microfone é cortado**: nenhum áudio é capturado nem enviado, mesmo com o push-to-talk apertado ou o detector de voz ativo, e o outro lado não ouve nada. O corte e o retorno são suaves (sem estalo e sem rajada de áudio acumulado ao voltar).
- **Voz arrastada do concussionado (desligada por padrão):** se ligada, enquanto o jogador local estiver concussionado, a voz **que ele envia** aos outros sai levemente "arrastada" (um efeito suave, proporcional ao nível de ouvido ferido, sem tornar a fala ininteligível). Se o item 004 (distorção sob dor grave) já existir, os dois **reaproveitam o mesmo ponto de processamento**.
- **Não toca o VOIP do FIKA:** com o SFT ligado, o VOIP do FIKA continua **não iniciado**, como hoje; com o SFT desligado, nada deste item age.
- **Fora de raid** (menu, lobby, esconderijo) e para **espectador**, nada deste item age.
- **Tudo no F12 do SFT**, com opção de desligar cada parte; valores **provisórios para teste**.

### Parâmetros no F12 do SFT (seção `Concussão e Desmaio`)

Valores **provisórios para teste**, a calibrar em jogo; só viram definitivos após validação do usuário.

| Opção | Padrão | Faixa | Estado neutro |
|---|---|---|---|
| Voz sob concussão habilitada | ligada | liga/desliga | desligada = a voz ouvida nunca é alterada por concussão |
| Abafamento da voz ouvida | 0,7 | 0 a 1 | 0 = sem abafamento |
| Piso de volume da voz ouvida | 0,35 | 0 a 1 | 1 = o volume nunca cai |
| Desmaiado/caído não fala | ligado | liga/desliga | desligado = o microfone segue ativo mesmo desmaiado |
| Voz arrastada do concussionado | desligada | liga/desliga | desligada = a voz enviada nunca é alterada |
| Intensidade da voz arrastada | 0,3 | 0 a 1 | 0 = sem efeito |

## Critérios de aceite

- [ ] Com o ICM instalado e o efeito de concussão de teste ligado (tecla de teste do ICM) em uma sessão com dois jogadores, o jogador concussionado ouve o aliado **abafado e mais baixo** na proporção do nível de ouvido ferido (o log do SFT informa o nível lido e o fator aplicado por segundo), e o fator de volume **nunca fica abaixo do piso** configurado (35% por padrão), em nenhum nível.
- [ ] A voz ouvida sob concussão permanece **inteligível**: em teste de escuta com o nível máximo, o jogador consegue entender uma frase curta falada pelo aliado; não há distorção, estalo nem chiado adicionado à voz ouvida.
- [ ] O nível sobe e desce **sem degraus**: ao ligar e ao desligar a concussão de teste, o fator da voz muda de forma suave (o log informa o fator por segundo, sem variação maior que ~0,15 entre leituras consecutivas de 0,2 s).
- [ ] **Sem o ICM** instalado (ou com "Ativar Mod" do ICM desligado), a voz é idêntica à de hoje, o log registra **um único aviso** informando que o ICM não foi encontrado (ou está desligado) e nenhum erro se repete.
- [ ] **Desmaiado ou caído não fala:** ao desmaiar (ICM) ou cair (FIKA), o SFT corta o microfone em até **0,2 s** (nenhum pacote de voz é enviado; o log informa o corte) e o outro jogador não ouve nada, mesmo com push-to-talk apertado; ao acordar ou levantar, o microfone volta em até **0,3 s**, sem estalo e sem rajada de áudio acumulado.
- [ ] **Voz arrastada:** com a opção ligada, o outro jogador ouve a voz do concussionado levemente arrastada, mais forte quanto maior o nível, ainda compreensível; com a opção desligada a voz enviada é idêntica à de hoje.
- [ ] **Isolamento:** com o efeito do ICM ligado e o tratamento de voz do SFT desligado, a voz do aliado permanece normal (os filtros e o volume do mundo do ICM não a alteram); o VOIP do FIKA não é iniciado com o SFT ligado e, com o SFT desligado, nada deste item age.
- [ ] **Fika/multiplayer:** o abafamento é aplicado só no ouvinte concussionado (cada jogador trata o próprio nível), o corte de microfone é só do jogador desmaiado/caído e nenhum pacote novo de rede é criado (durante o corte simplesmente não há pacotes de voz); funciona como host e como cliente.
- [ ] **Estado entre raids:** ao sair da raid (extração, morte, MIA/abandono, troca de mapa), o microfone fica liberado, o nível lido volta a zero e nenhum filtro de voz permanece ativo; na raid seguinte a voz é normal; após 3 raids seguidas nada acumula.

## Corner cases

- [ ] **Dado do ICM indisponível no meio da raid** (ICM atualizado com o contrato alterado, falha de leitura): o SFT volta a tratar como zero sem erro repetido e sem deixar a voz abafada ou o microfone cortado.
- [ ] **Desmaio com push-to-talk apertado ou detector de voz falando:** o corte prevalece; ao acordar, o jogador precisa soltar e apertar de novo (ou o detector reinicia) sem transmitir ruído acumulado.
- [ ] **Troca rápida entre desmaiado e acordado** (revive, despertar curto): o microfone não oscila a cada quadro (há uma pequena histerese) e nunca fica cortado depois de acordar.
- [ ] **Jogador morto ou espectador:** o tratamento de concussão não age; as regras de canais de espectador (item 002) seguem como estão.
- [ ] **Rádio e outros canais do SFT** (walkie-talkie, canais de espectador, lobby): a regra de ouvinte concussionado vale para qualquer voz ouvida em raid; o corte de microfone vale para qualquer canal de saída em raid.
- [ ] **Vozes de bots e sons do jogo:** não são vozes do SFT; quem trata é o ICM (áudio do mundo); este item não as altera.
- [ ] **Jogador com headset ou fones:** o nível de ouvido ferido já vem do ICM com a regra de proteção por tipo de golpe aplicada (o headset só reduz a parte sonora e só em fontes acústicas); o SFT **não** aplica uma segunda redução por headset.
- [ ] **Sessão sem FIKA** (offline): o corte de microfone por desmaio e o abafamento funcionam do mesmo jeito sem erro.
- [ ] **Conforto:** o abafamento nunca silencia a voz (piso) e o corte de microfone só vale enquanto desmaiado/caído.

## Fora de escopo

- [ ] Efeitos do ICM no som do mundo, imagem e movimento: itens 030/031/032/033 do ICM.
- [ ] Item 004 do SFT (máscaras, eco interno, distorção sob dor grave): a voz arrastada só reaproveita o ponto de processamento quando ele existir.
- [ ] A definir: distorção da própria voz do concussionado mais forte que o "arrastar" leve; o jogador concussionado ouvir a **própria** voz alterada.

## Contrato publicado pelo ICM (definido na spec técnica do ICM 031, 2026-11-11)

Para a sessão do SFT: o ICM publica uma classe **pública e estática** (`IcmAudioContract`). Como ler, **sem reflexão por quadro** (padrão já usado no ICM com o FIKA e o BigBrain):

- **Dependência suave com referência direta:** o SFT referencia `TRLImmersiveCombatMedicine.dll` (`Private=false`, só para compilar), declara `[BepInDependency("com.trl.immersivecombatmedicine", BepInDependency.DependencyFlags.SoftDependency)]` e acessa a classe **somente** de uma classe isolada (ex.: `IcmLink`), chamada **depois** de `Chainloader.PluginInfos.ContainsKey("com.trl.immersivecombatmedicine")` e da checagem de versão. Sem o ICM o código dessa classe **nunca é executado** (o .NET só compila o método quando ele é chamado), então o SFT carrega normalmente. A leitura é um acesso estático direto (custo desprezível).
- **Tipo:** `TRLImmersiveCombatMedicine.Contract.IcmAudioContract`, no assembly `TRLImmersiveCombatMedicine`.
- **`const int Version`** = 1 (sobe se a assinatura mudar; versão desconhecida = tratar como "sem dado" e registrar um único aviso).
- **`float HearingLevel { get; }`**: nível de "ouvido ferido", 0 a 1, **já com** dissipação gradual, redução do headset (só em fonte acústica) e agravante por esforço; 0 com o áudio da concussão desligado.
- **`bool IsFaintedOrDowned { get; }`**: jogador local desmaiado (ICM) ou caído (FIKA).
- Atualizado **uma vez por quadro na thread principal** (ler no `Update`, nunca em `OnAudioFilterRead`).
- **Sem o ICM** (plugin ausente) ou com a versão desconhecida: tratar como zero/falso e **nada muda**; o ICM **não** depende do SFT.
- O ICM **não** mexe na voz do SFT: o abafamento e o volume do mundo da concussão passam pelo mixer do jogo (grupo de mundo), e a distorção/eco são filtros do ouvinte, que a voz do SFT ignora (`bypassListenerEffects`).
- *Alternativa se a referência direta não for desejada:* reflexão **uma vez** na inicialização, criando um delegate (`Delegate.CreateDelegate`) para cada propriedade; depois cada leitura custa o mesmo que uma chamada de delegate.

## Referências

- ICM 031 (áudio da concussão: o ICM publica o nível de ouvido ferido e o estado de desmaio) e 033 (nível de choque).
- SFT 004 (imersão por equipamento: abafamento de máscara e distorção sob dor) e 002 (canais e espectador).
- Memória do SFT: snapshot v1.6.0 (auditoria 03); pendência 🔴 P-17.1 (validação em raid do item 010) **não afeta** este item.

## Histórico

| Data | Evento |
|---|---|
| 2026-11-11 | Item criado via `/add-backlog-item` (decisão do usuário: a voz sob concussão/desmaio fica no SFT; o ICM só publica os dados) |
| 2026-11-11 | Spec funcional criada via `/create-spec` |
| 2026-11-11 | Decisão do usuário: o **headset** reduz só a parte **sonora** e só em fontes **acústicas** (explosão, mina, luz e som), 40% por padrão, nunca zero; **não** ajuda em tiro na cabeça nem em queda (quem ajuda no impacto é o capacete); fones e protetores auditivos **iguais** por enquanto; nenhuma fonte anula tudo como no vanilla |
| 2026-11-11 | Contrato do ICM definido (spec técnica do ICM 031): classe `IcmAudioContract`, versão 1, `HearingLevel` e `IsFaintedOrDowned`, leitura por reflexão na thread principal |
| 2026-11-11 | Leitura do contrato **sem reflexão por quadro**: dependência suave + referência direta isolada (como o ICM faz com FIKA/BigBrain); reflexão só como alternativa, uma vez, com delegate |
