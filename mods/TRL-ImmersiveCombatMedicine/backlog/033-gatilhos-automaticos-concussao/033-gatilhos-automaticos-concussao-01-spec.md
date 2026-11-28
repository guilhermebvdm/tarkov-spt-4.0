# 033 — Gatilhos automáticos da concussão

**Mod:** TRL-ImmersiveCombatMedicine
**Status:** Backlog
**Criado:** 2026-11-11

## Visão geral

O efeito de concussão do ICM (visual e câmera nos itens 029/030, som no 031, movimento no 032) hoje só liga pela tecla de teste. Este item o liga **de verdade, pelos momentos de combate**: explosão de granada perto ou longe, tiro ou fragmento que o jogador sobrevive na cabeça, queda grande, golpe no capacete e o despertar do desmaio. Ele também resolve o principal risco de duplicar efeitos com o jogo vanilla, que **já aplica sua própria concussão nativa** (com borrão, balanço, visão dupla e zunido) em vários desses momentos.

A estratégia é **adotar o efeito nativo como "estado"**: o jogo continua criando a concussão (com o **ícone**, o tempo e a interação com **remédios**), e o ICM **troca só a apresentação** (some o visual e o zunido nativos, entram os do ICM). Tudo passa por um **medidor de choque** único, que dirige imagem, som e movimento. Os **remédios** passam a **atenuar** a concussão de forma realista, e não a apagá-la.

## Comportamento atual

- O jogo vanilla, ao aplicar a concussão nativa (explosão de granada até ~4 m, mina, granada ou tiro de luz e som, tiro na cabeça com dano absorvido de 10 ou mais, alguns estimulantes e zonas do mapa), mostra o **ícone de concussão**, aplica **borrão de movimento, balanço, visão dupla própria** e toca o **zunido nativo** (que não toca em quem usa headset). A concussão por granada vale só para **jogadores humanos** (não bots) e é **nula além de ~4 m**.
- O jogo vanilla marca vários itens como **removedores de concussão**: injetor de morfina, ibuprofeno, bálsamo Estrela Dourada, kit médico Grizzly e estimulantes (Propital, Trimadol, adrenalina, PNB/Product 16, eTG-change).
- O ICM não liga a concussão por evento algum. A concussão aparece por acaso, pelos gatilhos do vanilla, com a apresentação nativa; o usuário removeu o mod BringBackConcussion que antes cobria parte disso.
- O desmaio do ICM (027) quer uma concussão garantida ao acordar e não deve brigar com os gatilhos novos.

## Comportamento desejado

### Estado nativo, apresentação do ICM
- O efeito de concussão nativo do jogo continua sendo criado e removido pelo jogo: o **ícone**, o **tempo** e a **interação com remédios** são os do vanilla (com as regras realistas abaixo).
- Enquanto existir concussão (nativa ou do ICM), a **apresentação nativa é suprimida** (borrão, balanço, visão dupla e zunido do jogo) e entram os efeitos do ICM: imagem (030), som (031) e movimento (032), todos dirigidos pelo **nível de choque**.
- O **nível de choque** (0 a 1) é calculado a partir das concussões ativas e das fontes do ICM. Cada fonte tem seu próprio nível, que fica constante até os **últimos 5 s** dela e cai suavemente a zero nesse trecho; o nível total combina as fontes com **retorno decrescente** (duas fontes de 0,6 resultam em 0,84, nunca acima de 1: total = 1 − produto de (1 − nível de cada fonte)). Imagem, som e movimento sobem e descem juntos com o mesmo medidor.
- **Mirar não alivia:** o nível de choque é o mesmo em pé e mirando (decisão do usuário). **Dissipação gradual:** o nível cai suavemente a zero nos **últimos 5 s** de cada concussão (mesma opção "Dissipação final" do 030) e também quando um remédio atenua; nada termina de uma vez.
- Se o ICM for desligado no F12 ou o efeito visual estiver indisponível, o jogo volta à apresentação nativa (vanilla) sem nenhum efeito preso.

### Gatilhos
1. **Granada (3 zonas, só se o jogador sobrevive):** a intensidade e a duração caem **juntas** com a distância, usando os dados da **própria granada** (distâncias e duração máxima de cada tipo), de modo que vale para qualquer granada:
   - **Forte (0 a ~2 m):** intensidade máxima e duração máxima da granada (ex.: 14 s para a RGD-5, 15 s para a F-1).
   - **Média (~2 m até a distância em que o vanilla zera, ~4 m):** a intensidade cai de 100% para ~45% e a duração acompanha.
   - **Fraca (~4 m até o alcance de concussão da granada, 9 a 12 m conforme o tipo):** a intensidade cai de ~45% a zero; é o "zunido curto" de quem estava longe. **Exige linha de visão** (sem nenhum obstáculo sólido entre a granada e a cabeça do jogador; parede zera a zona fraca); nas zonas forte e média a parede reduz pela mesma regra do jogo.
   - **Bots** também recebem esse efeito (no vanilla a concussão de granada só vale para humanos).
2. **Tiro ou fragmento na cabeça que o jogador sobrevive:** qualquer tiro ou fragmento (inclusive de granada) que acerta a cabeça e **não mata** gera choque proporcional ao **dano total do golpe** (o que o capacete absorveu mais o que passou; um tiro leve gera pouco, um forte gera bastante), com limite por golpe. O **capacete** equipado (qualquer item de cabeça **com proteção balística**; bonés e chapéus sem proteção não contam) reduz esse choque (padrão: 25% a menos). Impactos de golpe corpo a corpo e ricochetes na cabeça entram na mesma regra. Hits no corpo **não** geram concussão. **Exceção (decisão do usuário, 2026-11-11):** fragmentos de granada e outros danos de explosão **não** geram esta concussão; a explosão já gera a sua pela distância (evita contar duas vezes).
3. **Queda grande:** dano de queda acima de um limiar gera choque proporcional ao dano.
4. **Gatilhos nativos do vanilla** (mina, granada e tiro de luz e som, estimulantes com efeito colateral, zonas do mapa, efeitos aplicados por outros mods): continuam disparando como no vanilla e passam a ser apresentados pelo ICM.
5. **Despertar do desmaio e revive:** a concussão de despertar do item 027 é aplicada como uma fonte deste medidor.

### Regras com desmaio e coma
- Se o golpe **faz o jogador desmaiar**, o **desmaio prevalece**: nenhuma concussão nova é aplicada naquele momento e qualquer concussão em curso termina; a concussão vem **ao acordar** (a de 15 s do item 027).
- Se o jogador **sobrevive consciente**, a concussão normal do gatilho se aplica.
- Se o jogador **já está desmaiado ou caído**, nenhum choque novo é acumulado.
- A chance de desmaio por golpe na cabeça (já existente) não muda; o gatilho de concussão só atua nos golpes em que **não houve desmaio**.

### Proteção por tipo de golpe (capacete e headset)
Cada fonte de choque carrega um **tipo**, e a proteção depende dele:

| Fonte (tipo) | Headset | Capacete |
|---|---|---|
| **Explosão** (granada, mina, luz e som) — acústica | Reduz a **parte sonora** em 40% (nunca zero) | Sem efeito próprio |
| **Tiro ou fragmento na cabeça** — impacto | **Não** reduz o som | Reduz o choque em 25% |
| **Queda** — impacto no corpo | **Não** reduz | **Não** reduz |
| **Tiro no corpo ou no colete** | Não gera concussão | Não gera concussão |

O headset **nunca** reduz a imagem nem o movimento (são o efeito neural da pancada). Fones comuns e protetores auditivos valem **igual** por enquanto (decisão do usuário), e nenhuma fonte anula o efeito por completo como faz o vanilla. O nível de "ouvido ferido" publicado para o SFT já vem com essa regra aplicada (o SFT não aplica uma segunda redução).

### Remédios (realista: atenuam, não curam)
Na vida real nenhum remédio previne nem cura concussão; só alivia sintomas ou mascara. Então:

| Remédio | Efeito |
|---|---|
| **Analgésicos** (ibuprofeno, bálsamo Estrela Dourada) | Reduzem ~25–30% da intensidade (imagem e som), sem encurtar a duração; o cambaleio não muda. |
| **Estimulantes** (adrenalina, PNB, Propital, Trimadol, eTG-change) | **Mascaram** ~50–70% da intensidade enquanto fazem efeito; ao acabar, **parte do choque volta** (rebote suave). |
| **Injetor de morfina** | Alivia ~25% da imagem e do som, mas **não cura** e o **cambaleio fica igual** (tonto continua tonto). |
| **Kit médico Grizzly** | **Não trata** concussão (é kit de trauma, não de cabeça). |
| **Capacete** (prevenção) | Reduz o choque de **impacto na cabeça** (padrão 25%); o **headset** reduz só o **som** e só em fonte **acústica** (ver "Proteção por tipo de golpe"). |

Como o jogo trata esses itens como removedores de concussão, o ICM **converte a remoção em atenuação** conforme a tabela; o **ícone** permanece enquanto houver choque.

### Bots
- Bots recebem os mesmos gatilhos: ficam **desorientados** (como no item 028) e **cambaleiam e tropeçam** (item 032), com duração e força proporcionais ao nível de choque e ao multiplicador de bots já existente; não têm imagem nem som.

### Parâmetros no F12 (seção `17. Concussão (Gatilhos)`)
Valores **provisórios para teste**, a calibrar em jogo; só viram definitivos após validação do usuário.

| Opção | Padrão | Faixa | Estado neutro |
|---|---|---|---|
| Gatilhos automáticos habilitados | ligado | liga/desliga | desligado = só a tecla de teste e o vanilla |
| Granada habilitada | ligada | liga/desliga | desligada = só o vanilla de granada |
| Zona forte (metros, mínimo) | 2 | 1 a 4 | — |
| Intensidade ao fim da zona média (%) | 45 | 0 a 100 | — |
| Granada: alcance fraco | do dado da granada | 3 a 20 m (ajuste do usuário) | — |
| Zona fraca exige linha de visão | ligado | liga/desliga | desligado = a zona fraca atravessa paredes (só reduzida pela regra do jogo) |
| Tiro/fragmento na cabeça habilitado | ligado | liga/desliga | desligado = nenhum gatilho de cabeça |
| Dano mínimo na cabeça para concussionar | 5 | 0 a 50 | — |
| Choque máximo por golpe | 0,8 | 0 a 1 | — |
| Redução pelo capacete (%) | 25 | 0 a 80 | 0 = capacete não reduz |
| Queda habilitada / dano mínimo de queda | ligada / 15 | 0 a 100 | — |
| Retorno decrescente das fontes (teto) | 1,0 | 0,5 a 1 | — |
| Remédios realistas (atenuação) habilitados | ligado | liga/desliga | desligado = o jogo remove a concussão como no vanilla |
| Atenuação analgésicos / estimulantes / morfina (%) | 28 / 60 / 25 | 0 a 100 | 0 = não atenua |
| Rebote do estimulante (% do choque que volta) | 40 | 0 a 100 | 0 = sem rebote |
| Gatilhos em bots habilitados | ligado | liga/desliga | desligado = bots só com o vanilla |

## Critérios de aceite

- [ ] **Sem efeito duplicado:** com um gatilho real (ex.: granada a 1 m sobrevivendo) o jogador vê **apenas** a imagem do ICM e ouve **apenas** o zunido do ICM: o borrão, o balanço, a visão dupla e o zunido **nativos não aparecem** (o log informa a supressão); o **ícone de concussão** do jogo aparece e **permanece enquanto houver choque**, sumindo quando o nível total chega a zero.
- [ ] **Granada, 3 zonas (RGD-5):** em teste com a granada a ~1 m, ~3 m, ~6 m e ~10 m do jogador (sobrevivendo, sem cobertura), o log informa o nível de choque e a duração: **forte** a 1 m (intensidade 1,0; ~14 s), **média** a 3 m (~0,7; ~10 s), **fraca** a 6 m (~0,3; ~4 s) e **nenhum efeito** a 10 m (RGD-5) ou 12 m (F-1); intensidade e duração caem juntas.
- [ ] **Cobertura:** com uma parede entre a granada e o jogador, as zonas forte e média reduzem pelo mesmo fator que o jogo usa e a zona fraca vira zero (o log informa a redução).
- [ ] **Tiro na cabeça que sobrevive:** um tiro leve gera choque pequeno e um forte gera choque maior, nunca acima do máximo por golpe; um tiro no **corpo** não gera concussão; com capacete equipado o choque é 25% menor que sem ele (comparação com o mesmo tipo de golpe, pelo log).
- [ ] **Proteção por tipo de golpe:** com headset equipado, uma explosão tem a parte sonora em 60% do valor sem headset, enquanto um tiro na cabeça de mesmo choque **não** tem o som reduzido; com capacete equipado, o tiro na cabeça tem o choque 25% menor e a explosão **não**; a imagem e o movimento não são alterados pelo headset (o log informa o tipo da fonte e os fatores).
- [ ] **Queda grande:** uma queda com dano abaixo do limiar (padrão 15) **não** gera concussão; com dano acima, o log informa o choque gerado, proporcional ao dano e limitado ao máximo por golpe.
- [ ] **Gatilhos nativos adotados (mina, granada ou tiro de luz e som):** o jogo continua aplicando a concussão nativa nesses casos (o ícone aparece) e a apresentação é a do ICM, sem o visual e o zunido nativos (o log informa a fonte e o nível).
- [ ] **Regras com o desmaio:** um golpe na cabeça que causa **desmaio** não aplica a concussão do gatilho e qualquer concussão ativa termina; ao acordar, a concussão de despertar (027) se aplica; um golpe sofrido **desmaiado** não acumula choque.
- [ ] **Remédios:** com concussão ativa, usar ibuprofeno reduz a intensidade em ~28% (log), um estimulante reduz ~60% **enquanto o estimulante faz efeito** (a duração do próprio item) e, ao acabar, ~40% do choque mascarado **volta** com suavidade (rebote), a morfina reduz ~25% **sem** reduzir o cambaleio e o kit Grizzly **não** altera a concussão; nenhum deles apaga a concussão de uma vez e o ícone permanece enquanto houver choque. Com "Remédios realistas" desligado, o jogo remove a concussão como no vanilla.
- [ ] **Medidor único:** com duas fontes seguidas (ex.: duas granadas), o nível de choque total combina com retorno decrescente (duas fontes de 0,6 resultam em 0,84) e nunca passa de 1; cada fonte fica constante até os últimos 5 s dela e cai suavemente a zero nesse trecho; imagem, som e movimento acompanham o mesmo nível (o log informa o nível total e o de cada fonte por segundo).
- [ ] **Bots:** um bot atingido pelas mesmas fontes fica desorientado, cambaleia e pode tropeçar (retenção no chão do item 032), sem imagem nem som; os gatilhos de bot desligados no F12 restauram o comportamento vanilla do bot.
- [ ] **Fika/multiplayer:** cada jogador recebe os gatilhos apenas para o **seu** personagem (o cliente aplica o próprio efeito e o host decide os bots); nenhum pacote novo; o cambaleio e a queda são visíveis aos outros (item 032), mas imagem e som não; funciona como host, como cliente e em jogo sem o FIKA. <!-- review: em coop, quem calcula o dano/explosão de cada jogador (cliente ou host) é definido na spec técnica; o critério vale em qualquer caso. -->
- [ ] **Estado entre raids:** ao sair da raid com choque ativo (extração, morte, MIA/abandono, troca de mapa), o medidor volta a zero, a apresentação nativa não fica suprimida e nenhum efeito do ICM permanece; na raid seguinte o vanilla funciona normalmente (o log do início da raid informa 0 resíduos); após 3 raids seguidas nada acumula.

## Corner cases

- [ ] **Várias granadas ou muitos fragmentos em sequência** (granada de fragmentos, tiro de espingarda na cabeça): o choque é limitado por golpe e por janela de tempo, não empilha 20 s inteiros e o custo de processamento não cresce com o número de fragmentos.
- [ ] **Explosão com o jogador desmaiado ou caído:** nenhum choque novo; só a concussão de despertar ao acordar.
- [ ] **Concussão aplicada por outro mod, por estimulante com efeito colateral ou por zona do mapa:** é adotada como qualquer outra e apresentada pelo ICM; se o efeito do ICM estiver indisponível, o vanilla toca normalmente.
- [ ] **Concussão contínua por várias fontes** (várias granadas, tiros seguidos, estimulante com rebote): o nível total tem teto 1, cada fonte decai e a concussão **nunca fica permanente**; o log informa a duração total contínua.
- [ ] **Muitas explosões com muitos bots:** o custo cresce só durante o efeito de cada bot e o FPS não cai de forma perceptível (o resumo do log informa `fps-durante` e `fps-antes`).
- [ ] **Remédio usado sem concussão ativa** ou com o efeito já no fim: nenhum efeito residual (sem "bônus" nem rebote sem choque).
- [ ] **Estimulante cujo rebote coincide com um novo golpe:** o rebote e o novo choque somam com o mesmo retorno decrescente, sem passar de 1.
- [ ] **Troca de capacete ou de headset durante o efeito:** o fator novo vale sem salto de imagem ou som.
- [ ] **Jogador morre, extrai ou o mapa muda no meio do efeito:** nada fica preso; a supressão da apresentação nativa é desfeita e o menu e o esconderijo ficam normais.
- [ ] **Concussão nativa de granada com bots no raio** (o vanilla não os afeta): o bot recebe o efeito do ICM e não quebra o comportamento de combate (sem ficar preso além dos tempos configurados).
- [ ] **PvP, PvE e coop:** os gatilhos valem igual nos três modos; o jogo sem FIKA funciona do mesmo jeito.
- [ ] **Efeito do jogo e efeito do ICM chegando no mesmo quadro:** apenas um nível de choque resulta (sem dupla aplicação), e o ícone mostra uma concussão.
- [ ] **Conforto:** o choque por golpe é limitado, a soma tem teto e cada gatilho pode ser desligado no F12.

## Fora de escopo

- [ ] Áudio, imagem e movimento da concussão: itens 031, 030 e 032 (aqui só se **dirigem** por este item).
- [ ] Som de impacto de capacete e visor (os três sons que o BringBackConcussion tinha): A definir.
- [ ] A definir: dano de queda ou de tropeção; atordoamento (a tela branca e o cegamento de granada de luz e som) e outros gatilhos de veículo ou arma fixa.
- [ ] A definir: protetores auditivos (tipo Peltor/Sordin) com redução maior que a de fones comuns.

## Referências

- Itens 027 (desmaio, concussão ao acordar), 028 (bot desorientado), 029/030 (efeito visual), 031 (áudio) e 032 (movimento). **Dependência:** o item 027 precisa ser ajustado para que a concussão de despertar seja uma **fonte deste medidor** (e não uma chamada direta ao efeito nativo), o que elimina os bloqueadores da review técnica do 027 (empilhamento de concussão e blur sem garantia).
- Auditoria de 2026-11-11: gatilhos nativos de concussão no vanilla (granada, mina, luz e som, tiro absorvido na cabeça, estimulantes, zonas); a apresentação nativa (borrão, balanço, visão dupla, zunido) depende do efeito nativo existir; dados por granada (RGD-5: forte até 1,5 m, zero a 4 m, 14 s, alcance de concussão 10 m; F-1: 1,5/4 m, 15 s, 12 m; M67: 2/4 m, 14 s, 11 m; VOG-25: 10 s; improvisada VOG-17: 1,5/3 m, 8 s, 9 m); itens que o jogo marca como removedores de concussão.
- Item 034 (esforço, agravante, sub-concussão e recaída): acrescenta tipos de fonte ao medidor (agravo, pulso, recaída).
- Memória do projeto: plano de efeitos colaterais de combate.

## Histórico

| Data | Evento |
|---|---|
| 2026-11-11 | Item criado via `/add-backlog-item` |
| 2026-11-11 | Spec funcional criada via `/create-spec` |
| 2026-11-11 | Decisão do usuário: valores provisórios confirmados |
| 2026-11-11 | Decisão do usuário: os itens 031, 032 e 033 são construídos em partes, mas o **build entregue** terá todos aplicados juntos (um único build/versão) |
| 2026-11-11 | Decisão do usuário: **mirar (ADS) não reduz o efeito** (visual, balanço, som e movimento se mantêm; o multiplicador em mira deixa de existir) e **dissipação gradual nos últimos 5 s** de cada concussão (nada termina de uma vez) |
| 2026-11-11 | Revisão `/review-spec` — 9 gaps + 2 corner cases corrigidos (fórmula do medidor, linha de visão, dano total e capacete definidos, critérios de queda e de gatilhos nativos, remédios com duração, ícone × nível, dependência do 027); 1 trecho marcado com `<!-- review: -->` (quem calcula o dano em coop) |
| 2026-11-11 | Decisão do usuário: o **headset** reduz só a parte **sonora** e só em fontes **acústicas** (explosão, mina, luz e som), 40% por padrão, nunca zero; **não** ajuda em tiro na cabeça nem em queda (quem ajuda no impacto é o capacete); fones e protetores auditivos **iguais** por enquanto; nenhuma fonte anula tudo como no vanilla |
| 2026-11-11 | Decisão do usuário: novo item **034** (esforço agrava a concussão; sub-concussão de 5 min com pulsos esporádicos; recaída sem zunido). No medidor de choque isso vira novos **tipos de fonte** (agravo, pulso, recaída); a recaída é uma fonte **sem a camada de zunido** |
| 2026-11-11 | Decisão do usuário (item 034): as concussões são **cumulativas** (multiplicadores por número da concussão, aplicados às fontes novas pelo medidor) e os **remédios** que agem na concussão também **protegem** da sub-concussão enquanto fazem efeito |
| 2026-11-11 | Decisões do usuário (revisão técnica 01): **mina e luz e som** são acústicas (headset reduz o som); **fragmento de granada na cabeça não gera concussão de cabeça** (a zona da explosão cobre); proteção da sub-concussão por remédio: ibuprofeno, morfina e estimulantes protegem, **bálsamo e kit Grizzly não** (o bálsamo continua atenuando como analgésico), eTG-change 2 min |