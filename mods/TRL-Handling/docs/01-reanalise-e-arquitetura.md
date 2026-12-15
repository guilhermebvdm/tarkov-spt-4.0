---
title: TRL-Handling — Reanálise da parte de arma do StancesAndMobility e proposta de arquitetura
date: 2026-12-14
status: 🟡 Em revisão
authors: [Guilherme, Claude]
---

# TRL-Handling — Reanálise e arquitetura

> **Data:** 2026-12-14<br>
> **Status:** 🟡 Em revisão (aguarda o Guilherme)<br>
> **Responsáveis:** Guilherme, Claude<br>
> **Referências:** [procedimento de reanálise do Cortex](../../TRL-Cortex/docs/procedimento-reanalise-mods.md) · [backlog do StancesAndMobility](../../TRL-StancesAndMobility/backlog/mod-backlog.md)<br>

---

Níveis de prova (regra de `.agents/conventions.md`): ✅ provado (com `arquivo:linha`) · 🔶 inferido · ❓ suposição.
Caminhos curtos: `SAM/` = `mods/TRL-StancesAndMobility/modded/`; `BC/` = `mods/BodyCamera/modded-V2/`;
`EFT/` = `references/eft-decompiled/Assembly-CSharp/`.

## 0. Resumo

1. **Nome:** `TRL-Handling` (confirmado em 14/12/2026). Identidade pela skill `trl-mod-publishing`: GUID
   `com.trl.handling`, plugin, assembly e pasta `TRL-Handling`, config `com.trl.handling.cfg`.
2. **Por que o movimento atual parece linear** (✅, §2.3): a postura muda o alvo de uma vez e uma única mola leva os
   seis canais (3 de posição, 3 de rotação) com a mesma rigidez. Com a mesma rigidez, todos os canais começam e
   terminam juntos, e o caminho da arma é uma **reta** entre a pose de partida e a de chegada. O tempo tem
   suavização, mas a trajetória não faz arco. Além disso, a rotação gira em torno da origem do `WeaponRootAnim`
   (o ponto de onde o jogo posiciona a arma), não do ombro nem da coronha.
3. **O BodyCamera faz melhor?** (§3) Faz melhor **na forma de aplicar**: escreve por cima da pose que encontrou em
   vez de recalculá-la, gira cada efeito num ponto físico (mão direita, cano), usa os eixos da câmera e não usa
   reflexão. **Não resolve** a transição de postura: ele não troca postura nenhuma; a sensação orgânica dele vem de
   curvas gravadas tocadas em laço (parado, andando, tremor), com a mesma mola única por cima. Para a transição de
   postura, nenhum dos dois tem o que o design novo pede.
4. **Proposta** (§5): um único dono da postura; pose montada em camadas e aplicada **relativa** ao que o jogo deixou,
   num postfix de `ProceduralWeaponAnimation.ApplyComplexRotation` que roda **antes** do BodyCamera; transição por
   **curva por canal** com ponto de giro escolhível (coronha = `RotationCenter` da própria arma); mola só para
   reações (tranco, kick); editor de curvas dentro do jogo; tudo ligado só na raid e no hideout.
5. **Riscos que pedem decisão sua** (§7): licença do código herdado do autor original; o item 016 já testou
   transição por curvas (do Fontaine) e a sensação foi rejeitada; a convivência com o StancesAndMobility durante a
   troca por partes depende de ajustes no F12 dele.

### Termos criados nesta reanálise

- **Canal:** um dos seis números que descrevem a pose da arma: três de deslocamento (lado, cima/baixo,
  frente/trás) e três de giro (cano sobe/desce, cano aponta para o lado, arma tomba).
- **Pose-alvo:** os seis canais da postura escolhida (o que hoje são os sliders de cada Stance no F12).
- **Camada:** uma contribuição independente para a pose final (postura, mira, reação). As camadas se somam.
- **Escrita relativa:** aplicar a nossa camada sobre a posição e rotação em que a arma já está, sem recalcular a
  pose a partir dos valores internos do jogo. É o que deixa outro mod (BodyCamera) somar a dele sem ser apagado.
- **Ponto de giro:** o ponto em volta do qual a rotação da camada gira a arma.
- **Tranco:** o impulso curto da coronha batendo no peito no fim da subida da mira.
- **Camada de reação:** a camada que só reage a eventos (tranco, kick de troca de postura) e volta ao zero sozinha,
  movida por mola.
- **Itens H-NNN:** os itens de backlog propostos para o TRL-Handling (§6).

## 1. Escopo e fontes

| Parte | Arquivo | Linhas | Quem leu |
|---|---|---|---|
| Pose da arma (1ª pessoa) | `SAM/Patches/ApplyComplexRotationPatch.cs` | 399 | Claude, inteiro |
| Pose da arma (3ª pessoa) | `SAM/Patches/ApplySimpleRotationPatch.cs` | 211 | Claude, inteiro |
| Dono da postura | `SAM/StanceManager.cs` | 1.429 | Claude (pose, ciclo de raid, corrida tática); subagente (tiro e postura de ação) |
| Waypoint de mira | `SAM/AdsWaypoint.cs`, `SAM/TransitionSpeedTracker.cs` | 64 + 58 | Claude, inteiro |
| Régua de transição | `SAM/TransitionMetrics.cs` | 243 | Claude (cabeçalho e interface) |
| Mola analítica | `SAM/SpringMath.cs` | 70 | Claude, inteiro |
| Velocidade de mira | `SAM/Patches/AdsSpeedCompressionPatch.cs` | 109 | Claude, inteiro |
| Câmera | `SAM/Patches/PlayerSpringPatch.cs` | 43 | Claude, inteiro |
| Manual Chambering, checagens | `SAM/Patches/ManualChamberingPatches.cs`, `ChamberCheckAmmoPatch.cs`, `MagCheckDelayPatch.cs`, `HandsStateGuard.cs` | 3.088 + 82 + 145 + 51 | subagente; Claude conferiu por amostra (§4.6, §4.7) |
| Rede, postura de ação, tiro, apoio passivo, `Plugin.cs` | `SAM/Networking/`, `SAM/Patches/ActionStancePatches.cs`, `SnapFireTriggerPatch.cs`, `PassiveMount*`, `BlockActiveMountPatch.cs`, `SAM/Plugin.cs` | ~3.300 | subagente; Claude conferiu por amostra (§4.2 a §4.5) |
| BodyCamera | `BC/BodyCamRecoil.cs`, `BC/BodyCamGunMotion.cs`, `BC/Plugin.cs` (`SyncPatches`) | 1.397 + 175 + trechos | Claude |
| Jogo base | `EFT/EFT.Animations/ProceduralWeaponAnimation.cs`, `EFT/GClass909.cs` a `GClass912.cs`, `EFT/EFT/Player.cs` | trechos | Claude |
| Histórico | backlog `009`, `016`, `017`, `021`, `027` e os itens lidos pelos subagentes | — | Claude e subagentes |

## 2. Como o jogo monta a pose da arma, e onde o StancesAndMobility entra

### 2.1 Ordem dentro de um quadro (✅)

1. `Player.VisualPass` chama `ProceduralWeaponAnimation.ProcessEffectors` para o jogador em 1ª pessoa e, em 3ª
   pessoa, só para quem está visível e perto (`EFT/EFT/Player.cs:26247-26255`). Logo depois copia
   `WeaponRootAnim.localPosition/localRotation` para `PlayerBones.Offset/DeltaRotation` (`:26256-26257`): é por
   isso que **braços e arma andam juntos** — os braços seguem o `WeaponRootAnim`.
2. `ProcessEffectors` chama a estratégia ativa (`ProceduralWeaponAnimation.cs:2252-2262`). A estratégia é escolhida
   pelo ponto de vista: 1ª pessoa usa `GClass909`, 3ª pessoa usa `GClass910` (`:1838-1850`); arma montada usa
   `GClass912` (`EFT/EFT/MovementContext.cs:620`) e arma fixa do cenário usa `GClass911` (`:4261`).
3. `GClass909.ApplyTransformations` faz `ApplyPosition` → `ApplyComplexRotation` → `AvoidObstacles`
   (`EFT/GClass909.cs:73-76`). `GClass910` faz o mesmo com `ApplySimpleRotation` (`EFT/GClass910.cs:41-44`).
4. `ApplyComplexRotation` (`ProceduralWeaponAnimation.cs:1749-1776`): junta balanço (sway), recuo e alinhamento de
   mira em `_temporaryPosition/_temporaryRotation`, interpola `_scopeRotation` com `_aimingSpeed` e termina com
   `WeaponRootAnim.SetPositionAndRotation(_temporaryPosition, _temporaryRotation * _scopeRotation)` (`:1775`).
5. O giro nativo da mão usa como ponto de giro o `RotationCenter` (ou `RotationCenterWoStock` sem coronha) do
   `HandsContainer` (`:1754-1756`), que vem **do template de cada arma** (`:1139-1141`).

### 2.2 Onde o StancesAndMobility escreve (✅)

- `ApplyComplexRotationPatch.Postfix` (`SAM/Patches/ApplyComplexRotationPatch.cs:195-397`) roda depois do passo 4 e
  **reescreve a pose inteira** a partir dos campos internos:
  `SetPositionAndRotation(_temporaryPosition + _temporaryRotation * CurrentPosition, _temporaryRotation * scope * CurrentRotation)`
  (`:395-396`). Consequência: qualquer coisa que outro postfix tenha escrito **antes** dele é apagada.
- O deslocamento está no espaço local da arma, com eixos trocados (Y = ao longo do cano, Z = vertical): o
  comentário de `SAM/StanceManager.cs:743-751` registra que isso já confundiu uma revisão e inverteu dois eixos
  para o usuário (MP-01-02).
- A rotação é multiplicada à direita, sem deslocar a posição: gira em volta da **origem do `WeaponRootAnim`**
  (`:396`), não do ombro nem da coronha.
- `ApplySimpleRotationPatch` (`SAM/Patches/ApplySimpleRotationPatch.cs`) é cópia quase idêntica para a estratégia
  de 3ª pessoa. Só age no jogador local (`:139`), e o jogador local não fica em 3ª pessoa na raid normal: na
  prática **não tem efeito**, mas paga leitura por reflexão e um `Traverse.Create` (alocação) para cada jogador
  visível em 3ª pessoa, a cada quadro, antes de sair (`:132-142`). 🔶 Não medido; depende de o bot ter o animador
  procedural ligado (`Player.cs:26253`).

### 2.3 Por que parece linear (✅ pelo código, 🔶 a conta)

- Alvo: `StanceManager.GetTargetRotation/GetTargetPosition` devolvem os sliders da postura, em degrau
  (`SAM/StanceManager.cs:812-863`).
- Mola: rigidez `150 × velocidade` e amortecimento bruto do F12, **a mesma para posição e rotação**
  (`SAM/Patches/ApplyComplexRotationPatch.cs:364-369`). Com os padrões (velocidade de postura 0,6, de mira 0,9,
  amortecimento 15 — `SAM/Plugin.cs:610-650`) isso dá 🔶 cerca de 1,5 Hz com 1,7% de passagem do alvo na troca de
  postura e 1,8 Hz com ~7% na mira.
- Conta: um sistema de segunda ordem igual para os seis canais, saindo parado, leva cada canal pela mesma fração
  do caminho no mesmo instante. A trajetória no espaço é uma reta, só o ritmo muda. 🔶 Quebra um pouco quando o
  kick ou uma troca de alvo no meio do caminho injetam velocidade.
- A mola analítica correta (`SAM/SpringMath.cs`, oscilador amortecido com fórmula fechada) **não é usada em lugar
  nenhum** (busca por `SpringMath.` e `SpringDamp(` fora do próprio arquivo: zero resultados).

### 2.4 Inventário de movimento (MOV)

| ID | O que faz | Onde | Frequência | Custo | Veredito |
|---|---|---|---|---|---|
| MOV-01 | Pose de postura aplicada por mola | `ApplyComplexRotationPatch.cs:349-396` | todo quadro com arma | 6 leituras por reflexão (`FieldInfo.GetValue`, com boxing dos `Vector3/Quaternion/bool`) + `Traverse.Create` por quadro (`:198-218`) | **Reescrever.** Ideia fica (pose por postura); forma muda: escrita relativa, curva por canal, ponto de giro, acesso sem reflexão por quadro |
| MOV-02 | Proteções contra câmera de cabeça para baixo: sub-passos de no máximo 1/60 s, batente de ±60° e de 0,5 m, checagem de NaN | `:92-176`, `:224-238`, `:378-385` | todo quadro | baixo | **Manter a ideia.** Nasceu de defeito real (flip de câmera com FPS baixo). Com curva por canal o risco cai, mas os batentes continuam |
| MOV-03 | Kick de troca de postura e de mira ("Toward the Chest"): impulso de velocidade constante por 100 ms | `:26-30`, `:290-346` | por evento | baixo | **Reescrever** como camada de reação. O item 009 pedia intensidade pelo peso da arma; o código usa valor fixo `kick × 30` (`:243-244`): o peso nunca entrou |
| MOV-04 | Waypoint de mira: ao mirar de uma postura, a arma passa pela Stance 0 antes de subir, e o `_aimingSpeed` nativo é segurado (×0,001) | `SAM/AdsWaypoint.cs`; `ApplyComplexRotationPatch.cs:52-86`, `:246-270` | por evento + todo quadro | escrita por reflexão no `_aimingSpeed` | **Manter a ideia, reimplementar.** Resolveu o "super loop" do item 017 (validado em 01/08/2026). Com curvas por canal, vira uma curva de mira com atraso, sem segurar campo do jogo |
| MOV-05 | Velocidade separada para postura e mira | `SAM/TransitionSpeedTracker.cs` | todo quadro | baixo | **Absorvido** pela curva por transição (cada transição tem duração própria) |
| MOV-06 | Régua de transição (pico além do alvo, cruzamentos, tempo de assentamento) | `SAM/TransitionMetrics.cs` | todo quadro, desligada por padrão | só com a flag | **Manter.** É a ferramenta para validar as curvas novas |
| MOV-07 | Compressão da velocidade de mira entre armas leves e pesadas | `SAM/Patches/AdsSpeedCompressionPatch.cs:56-108` | por evento de arma | baixo | **Manter, com correção:** o patch não filtra o jogador; vale para todo `ProceduralWeaponAnimation`, inclusive bots (🔶 se o bot usa `_aimingSpeed`), e o `_lastPwa` reaplicado pelo F12 pode ser o de um bot |
| MOV-08 | Toggle de mira em trilho lateral (preserva ou zera o tombamento nativo) | `ApplyComplexRotationPatch.cs:387-392` | todo quadro | nenhum | **Manter** (item 021) |
| MOV-09 | Corrida tática por postura (arma alta ao correr: parâmetro do animador = 2), com limites de peso, tamanho e ergonomia | `SAM/StanceManager.cs:930-1166` | todo quadro com corrida | `weapon.TotalWeight` por quadro ao correr; nome da arma lido só na troca | **Manter**, disparado por evento de corrida |
| MOV-10 | Posição da câmera em 1ª pessoa (`PlayerSpring.CameraOffset`) | `SAM/Patches/PlayerSpringPatch.cs` | uma vez por raid | nenhum | **Manter** (veio do mod original) |
| MOV-11 | Caminho de 3ª pessoa | `SAM/Patches/ApplySimpleRotationPatch.cs` | todo quadro por jogador visível | reflexão + alocação por jogador | **Descartar** (§2.2) |
| MOV-12 | Dreno de oxigênio ao prender a respiração, dentro do patch de pose | `ApplyComplexRotationPatch.cs:272-288` | todo quadro | baixo | **Vai para o TRL-Mobility** |

## 3. BodyCamera × StancesAndMobility: quem faz melhor

O que o BodyCamera faz com a arma (✅): `BodyCamWeaponKickPatch` é um postfix do mesmo `ApplyComplexRotation`
(`BC/BodyCamRecoil.cs:1373-1396`) que chama `AfterWeaponPose` (`:571-614`). Ele guarda a pose que encontrou, aplica
`ApplyOffsets` (`:1312-1332`: zona morta, inércia, movimento de arma, inclinação em canto, subida ao atirar,
empurrão do cano) e grava a diferença (`_deltaRot/_deltaPos`). O `BodyCamOverlapPatch` desfaz essa diferença
enquanto o jogo confere se a arma atravessa parede (`FirearmController.WeaponOverlapping`) e a refaz depois
(`:1335-1371`). Os patches de arma só ligam com a câmera de bodycam ativa e a arma pronta (`BC/Plugin.cs:563-596`).

| Aspecto | StancesAndMobility | BodyCamera | Quem é melhor |
|---|---|---|---|
| Como escreve a pose | Recalcula do zero a partir de `_temporaryPosition` e apaga o que veio antes (`ApplyComplexRotationPatch.cs:395-396`) | Lê a pose atual, soma a sua e guarda a diferença (`BodyCamRecoil.cs:600-613`) | **BodyCamera** |
| Ponto de giro | Origem do `WeaponRootAnim`, fixo | Um por efeito: mão direita (`:648-650`, `:384-398`), cano (`:338-379`) | **BodyCamera** |
| Eixos | Locais da arma, Y ao longo do cano (gerou o defeito MP-01-02) | Da câmera: direita, cima, frente (`:657-662`) | **BodyCamera** (mais legível para calibrar) |
| Mola | Uma para os 6 canais, rigidez e amortecimento brutos | Seis canais com estado próprio, mas frequência (3,2 Hz) e amortecimento (0,3) iguais para todos (`:84-146`) | **Empate:** nenhuma dá tempo diferente por canal |
| De onde vem o movimento orgânico | Do kick fixo e da passagem da mola | De curvas gravadas de arma real (AK e Glock; 6 canais por quadro) tocadas em laço, sincronizadas com os passos (`BC/BodyCamGunMotion.cs:93-171`, `BC/BodyCamGunCurves.cs`) | **BodyCamera**, mas é outro problema: movimento parado e andando, não troca de postura |
| Inércia | Não tem | A arma atrasa em relação ao giro da câmera, com limite suave (`BodyCamRecoil.cs:247-273`, `:353-379`) | BodyCamera (já existe; o Handling não deve duplicar) |
| Custo por quadro | Reflexão e alocação (§2.4 MOV-01) | Acesso direto a `PlayerBones`, cache por quadro, sem reflexão (`:278-336`) | **BodyCamera** |
| Defesas | Batentes, NaN, log com orçamento | Limita `dt` e checa NaN | StancesAndMobility (por histórico) |

**Conclusão.** O BodyCamera é mais inteligente na mecânica de aplicar (relativo, ponto de giro físico, eixos da
câmera, sem reflexão) e o Handling deve copiar essas ideias com código próprio. Na transição de postura ele não muda
nada, porque não faz transição: a sensação não linear dele vem do ruído gravado. O que o design novo pede (tempo
por canal, giro na coronha, tranco pelo peso) não existe em nenhum dos dois.

## 4. Reanálise das demais partes

### 4.1 Dono da postura (`SAM/StanceManager.cs`)

| ID | O que faz | Onde | Frequência | Veredito |
|---|---|---|---|---|
| ST-01 | Estado da postura (0 a 3) com efeitos na troca (rede, limite de velocidade) | `:27-46`, `:1316-1336` | por evento | **Manter a ideia** como dono único. O limite de velocidade por postura (`ApplyStaminaStance`, `:1283-1310`) e a suspensão ao deitar (`:1386-1428`) **ficam no Handling** (D7 do Mobility, decidida pelo Guilherme em 14/12/2026) → item H-026 |
| ST-02 | Leitura de teclas, roda do mouse (linear ou ciclo), bloqueios | `:127-256`, `:258-353` | todo quadro, **inclusive no menu** (o `Plugin.Update` não tem guarda de raid — fato do enunciado) | **Manter o comportamento**, só na raid |
| ST-03 | Força a Stance 0 ao deitar, apoiar, arma fixa ou escada | `:143-175` | todo quadro | **Manter**, por evento. A escada é detectada com `GetComponent("PlayerLadderController")` **a cada quadro** (`:160`): causa provável dos 0,50 ms do item 024 |
| ST-04 | Reenvio da postura na rede ao mirar sem trocar de postura | `:1344-1372` | todo quadro (compara com o último envio) | **Manter**, por evento de mira |
| ST-05 | Reset de estado ao fim da raid (zera ~25 campos estáticos espalhados por 6 classes) | `:865-913` | por raid | **Reescrever:** estado da raid num objeto só, descartado inteiro |

### 4.2 Ciclo de vida e `Plugin.cs` (PL)

| ID | O que faz | Onde | Veredito |
|---|---|---|---|
| PL-01 | Registra a config antes dos patches; se falhar, o mod fica inerte | `SAM/Plugin.cs:286-306` | **Manter** (lição do incidente de 12/07/2026) |
| PL-02 | Liga cada patch com proteção própria (`SafeEnable`) | `:1753-1757` | **Manter** |
| PL-03 | 78 patches ligados no `Awake`, sem condição de raid (exceções: tiro de postura e FIKA) | `:1551-1675` | **Reescrever**: ligar na raid (§5.1) |
| PL-04 | `Plugin.Update` com 11 rotinas a cada quadro, inclusive no menu | `:1793-1829` | **Reescrever** por evento |
| PL-07 | Velocidade de agachar e inclinar gravada em `EFTHardSettings` (global), nunca restaurada | `:1762-1770` | **Mobility**; restaurar no fim da raid |
| PL-08 | Início e fim de raid por postfix em `GameWorld.OnGameStarted` e `GameWorld.OnDestroy` | `SAM/Patches/RaidLifecyclePatches.cs:14-58` | **Manter** como base do "só na raid". No fim, zerar a postura dispara um envio de rede (🔶 durante a destruição) |
| PL-09 | Começa a raid em Low Ready | `RaidLifecyclePatches.cs:36-37` | **Manter**; o envio sai antes de os outros jogadores existirem e é descartado (§4.3) |
| PL-10 | Tradução do F12 numa tarefa fora da thread principal; só 2 de 26 chaves ainda existem | `SAM/Patches/LocaleClassReloadPatch.cs:22-40` | **Descartar** (descrições já são bilíngues) |
| PL-11 | Log de erro com limite de repetição | `SAM/ThrottledLog.cs` | **Manter** |
| PL-13 | 5 componentes `OnGUI` (oxigênio e 4 depurações) sempre presentes, inclusive no menu | `:1592`, `:1689-1698` | **Reescrever**: componente só existe com a opção ligada |
| PL-14 | Tecla Insert que força pane em todo tiro, lida a cada quadro no menu | `SAM/Patches/ForcedMalfunctionDebug.cs:16-58` | **Manter só em build de desenvolvimento** |

### 4.3 Rede FIKA (NET)

| ID | O que faz | Onde | Veredito |
|---|---|---|---|
| NET-01 | Registra os pacotes conferindo o gerenciador de rede a cada quadro, no menu também | `SAM/Networking/FikaSyncManager.cs:65-95`; `SAM/Plugin.cs:1795-1798` | **Reescrever**: registrar no evento `FikaNetworkManagerCreatedEvent`, que já entrega o gerenciador |
| NET-02 | Envia postura e mira em toda troca (inclusive as automáticas); entrega confiável sem ordem e sem número de sequência; o host repassa | `FikaSyncManager.cs:99-126` | **Reescrever com sequência** |
| NET-03 | Reenvia ao mirar sem trocar de postura, conferindo a mira a cada quadro | `SAM/StanceManager.cs:1344-1361` | **Reescrever** por evento de mira |
| NET-04 | Recebe e procura o observado; **se ele ainda não existe, descarta em silêncio** | `FikaSyncManager.cs:241-269` (descarte em `:254`) | **Reescrever**: guardar o estado pendente por ProfileId. É a raiz do item 024 antigo (quem entra no meio vê postura neutra) |
| NET-05 | Recebe o formato antigo de pacote | `SAM/Networking/StanceSyncPacket.cs:24-50` | **Descartar** (o ID do pacote nasce do nome do tipo; tipos novos quebram a compatibilidade de qualquer jeito) |
| NET-06 | Envelope com tamanho e leitura que não lança | `StanceSyncPacket.cs:63-111` | **Manter** (um pacote ruim não derruba o lote de rede) |
| NET-07 | Aplica a postura remota com mola no observado; procura a escada por nome a cada quadro | `SAM/Networking/ObservedStanceAnimator.cs:48-83` (escada em `:53`) | **Reescrever**. Hoje a pose remota usa os sliders **de quem olha** (`StanceManager.cs:812-850`); o pacote leva só o número da postura. Decisão D-5 |
| NET-08 | Encaixa o deslocamento remoto antes do cálculo dos braços (`PlayerBones.ShiftWeaponRoot`, postfix) | `SAM/Patches/ObservedStanceShiftPatch.cs:27-48` | **Manter o gancho** (validado em 2 clientes depois de 3 tentativas, item 014); trocar o `GetComponent` por quadro por registro |
| NET-09 | Convidado pede ao host para colocar a bala na câmara | `FikaSyncManager.cs:133-163`, `:276-327` | **Redesenhar** com o Manual Chambering (§4.6) |
| NET-10 | Velocidade do rastejo rápido | `SAM/Networking/ProneRunSpeedSyncPacket.cs` | **Mobility** |

### 4.4 Postura de ação e tiro a partir de postura (ACT, SNAP)

| ID | O que faz | Onde | Veredito |
|---|---|---|---|
| ACT-01 a 05, 07, 08 | Sobe a arma para a Stance 0 ao checar carregador, câmara, modo de fogo, examinar, recarregar, tirar carregador e esvaziar a câmara | `SAM/Patches/ActionStancePatches.cs:11-222` | **Manter a ideia, reescrever.** Hoje é prefix: sobe **antes** de saber se o jogo aceitou a ação e só desce no idle ou no tempo limite de 6 s (`StanceManager.cs:194-198`). Alvos com nome ofuscado (`GClass2015`, `GClass2046`, `GClass2050`). O ACT-08 cai no `MainPlayer` quando não acha o dono (`:206-210`) e pode reagir à ação de outro jogador |
| ACT-06 | Devolve a postura anterior no fim da ação | `:125-143` (postfix de `FirearmController.method_45`) | **Manter a ideia**; resolver o alvo pela assinatura |
| SNAP-02 | Primeiro tiro numa postura diferente de 0: segura o tiro e volta à Stance 0 | `SAM/Patches/SnapFireTriggerPatch.cs:68-109` (prefix de `FirearmController.SetTriggerPressed`) | **Manter** (o alvo atual foi escolhido depois que 13 de 14 sobrescritas não chamavam o original, item 002 fix-01) |
| SNAP-03 | Reenvia o gatilho em dois quadros (aperta, solta) depois do snap | `:59-66` | **Manter a ideia**; chamar o original sem `MethodBase.Invoke` |
| HS-01 | Guarda que decide se a postura pode mudar; o ramo de remédio e comida nunca é verdadeiro | `SAM/HandsStateGuard.cs:13-48` | **Reescrever** dentro do dono da postura |

Divergência a decidir (D-9): a spec do item 008 pede High Ready na ação; o código e o F12 sobem para a Stance 0 (`SAM/Plugin.cs:1248`).

### 4.5 Apoio passivo da arma (PM)

| ID | O que faz | Onde | Veredito |
|---|---|---|---|
| PM-01 | Detecta a arma encostada com 3 linhas de teste (topo, esquerda, direita), a 10 Hz no jogador local | `SAM/Patches/PassiveMountDetectPatch.cs:25-98` (postfix de `FirearmController.method_11`) | **Manter a ideia.** Hoje lê um campo por reflexão **antes** de saber se é o jogador local, para todo jogador armado a cada quadro (`:41`) |
| PM-02 | Reduz o recuo enquanto apoiado | `SAM/Patches/PassiveMountBuffPatches.cs:18-35` (prefix de `NewRecoilShotEffect.AddRecoilForce`) | **Manter com filtro de dono.** ✅ Não filtra o jogador: com o local apoiado, qualquer chamada de recuo é reduzida. 🔶 Se bots e observados passam por esse método, o recuo deles cai junto |
| PM-03 | Reduz o balanço de respiração apoiado | `:38-58` | **Manter** |
| PM-05 | Ícone direcional, com tempo de soltura conferido a cada quadro, inclusive no menu, em posição fixa de tela | `SAM/PassiveMountUI.cs:45-76` | **Reescrever**: mostrar e esconder na mudança, ancorado. **Ícones novos:** `mounting.png`, `mountingleft.png` e `mountingright.png` (`SAM/Resources/`) são o desenho de `mods/RealismMod/Client/Realism/icons/mounting*.png` ampliado; o H-010 desenha ícones próprios do zero (proposta em SVG exportado para PNG, aprovada pelo Guilherme antes de usar) |
| PM-07 | Bloqueia o apoio ativo (tecla) nas Stances 1 a 3 sem mira | `SAM/Patches/BlockActiveMountPatch.cs:17-41` | **Manter** (item 015) |

### 4.6 Manual Chambering (MC)

**Fonte validada:** a v2.29.0 do fork de ferrolho aberto (commit `ac82e897`, tag `stances-v2.29.0-holdopen`; validação
em `mods/TRL-StancesAndMobility/memory/sessions.md:1188-1191`). O `modded/` atual é a v2.29.1: muda 17 linhas, só para
o interruptor geral valer sobre as sub-opções. A v2.29.1 não tem teste em raid registrado.

**Decisão do Guilherme (22:50 de 14/12/2026, por chamada de voz): bots nunca executam o Manual Chambering.** "O
manual chambering, o bot não pode executar, é só apenas jogadores." Vale para todos os itens H-012 a H-023:
- a mecânica age só no personagem do jogador humano local (cada jogador no próprio cliente); não existe chave do host
  ou do headless para ligar em bots (diferente do "Bots Too" do TRL-Mobility);
- nenhum patch do Manual Chambering muda a arma de um bot: nem câmara vazia, nem ciclo manual, nem as correções do
  jogo (MC-26, MC-27 e MC-29, que hoje agem sem filtro e mudam bots no host);
- critério de aceite obrigatório em toda spec desses itens: com o mod ligado no host e no headless, o bot dispara e
  recarrega igual ao jogo original.

Resumo dos 36 comportamentos; a tabela completa está no
[anexo 01a](./01a-anexo-manual-chambering.md), com os mesmos IDs:

| Grupo | IDs | O que faz | Veredito |
|---|---|---|---|
| Câmara vazia continua vazia | MC-01 a MC-10 | Ao sacar, no início da raid, na recarga e ao encaixar pelo inventário, o jogo não coloca a bala; truque no animador para escolher o clipe sem puxar ferrolho | **Manter a ideia, reescrever.** Hoje três patches **substituem métodos inteiros do jogo** (`ManualChamberingPatches.cs:823-904`, `:996-1073`, `:1356-1392`) e precisam de remendos que encerram operações à força para o inventário não travar (`:1477-1556`); um deles já travou a mão (`:1243-1246`) |
| Ciclo manual | MC-11, 12, 16, 17, 20, 28 | Ferrolho, bomba e cão do revólver ficam retidos depois do tiro até Shift+T | **Manter (validado), reescrever.** O postfix de `GenericFireOperationClass.Update` cria um `Traverse` a cada quadro para toda operação de tiro de ferrolho ou bomba, de qualquer jogador, antes de saber se é o local (`:1833`) |
| Shift+T | MC-21, 22, 25, 34 | Colocar bala, Dry Rack (puxar no seco), descarregar | **Reescrever** com limpeza garantida ao trocar de mãos: corrige o **item 026** (a marca do Dry Rack só é desligada se a arma ainda está nas mãos, `:416`, `:456-459`) |
| Ferrolho aberto | MC-23, 24 | Recarregar com o ferrolho travado não o fecha; a trava persiste | **Manter (validado), reescrever** por evento em vez de conferir 4 vezes por segundo |
| Adiamentos | MC-18, 19 | A bala só sai do carregador no ciclo; a pane aparece no ciclo | Pane: **manter**. Alimentação: move bala com `StackSlot.PopTo` direto, fora da operação de inventário da rede (`:221`); a auditoria AUD-01-01 ligou esse tipo de movimento a um travamento no FIKA. Decisão D-10 |
| Escopetas de bomba | MC-14, 15 | Faz `Weapon.BoltAction` responder "sim" para uma lista de escopetas | **Descartar o patch global** (vale para toda arma de todo jogador e muda a operação de tiro de bots e observados pela config local); manter a lista como dado |
| Correções do jogo | MC-26, 27, 29 | Corrigem defeitos do jogo base ao esvaziar e checar a câmara | **Manter só no jogador local e dentro do interruptor**, depois de confirmar que o defeito ainda existe |
| Rede | MC-13, MC-30 | Bloqueio de pacote que o FIKA não usa; pacote da bala com envio a todos | **Descartar e redesenhar** |

Fora do interruptor geral hoje (o F12 promete o contrário, `SAM/Plugin.cs:322`): MC-05, 06, 09, 10, 26, 27, 29.

### 4.7 Checagens (CC, MD)

| ID | O que faz | Onde | Veredito |
|---|---|---|---|
| CC-01 | Ao checar a câmara, mostra "Full" e o nome da bala, ou "Empty", no mesmo painel do carregador | `SAM/Patches/ChamberCheckAmmoPatch.cs:25-81` | **Manter** (validado em 01/08/2026); trocar o `Traverse` |
| MD-01 | Atrasa o painel de munição em N segundos (padrão 1,0) | `SAM/Patches/MagCheckDelayPatch.cs:22-145` (prefix de `EftBattleUIScreen.ShowAmmoDetails`) | **Manter a ideia.** Tempo fixo, sem ligação com a animação; atrasa também chamadas de outros mods; 4 de 5 testes pendentes (item 023). Decisão D-11 |

### 4.8 O que vai para o TRL-Mobility (registro para a outra sessão)

Oxigênio ao prender a respiração (MOV-12), velocidade de agachar e inclinar (PL-07), rastejo rápido (NET-10). O Handling precisa do Mobility
só para saber se o jogador corre (o correr agachado liga a mesma marca de corrida, o que já travou as teclas de
postura uma vez: `SAM/StanceManager.cs:177-190`).

**Vem para o Handling** (decisões D1 e D3 do Guilherme, registradas na sessão do Mobility em 14/12/2026,
`mods/TRL-Mobility/docs/01-reanalise-corpo-stancesandmobility.md` §3):
- a **stamina de braço inteira**: `SAM/StaminaController.cs` (15 cenários: postura, mira, apoio, prender a
  respiração), `SAM/Patches/StanceStaminaRecoveryPatch.cs` (bloqueia `GClass774.Process`/`Consume` só no braço do
  jogador local), o grupo F12 "Stamina Management" (`SAM/Plugin.cs:1906`) e `SAM/StaminaDebugUI.cs`;
- o **gancho do CustomClasses** (perks Steady Arms e Tireless Arms): hoje o CustomClasses acha
  `StaminaController.ExternalHandsDrainMult` por reflexão uma vez e grava um `Func<float>`
  (`mods/CustomClasses/modded/Client/StancesArmStaminaBridge.cs:40-46`). O Guilherme não quer reflexão: o mecanismo
  segue a decisão D2 do Mobility (referência de compilação com guarda × reflexão uma vez por raid);
- o **limite de velocidade por postura** (causa 9001 em `MovementContext.AddStateSpeedLimit`, `SAM/StanceManager.cs:1283-1310`) e a suspensão ao deitar (`:1386-1428`), com a config `Stance N Modifies Movement Speed`/`Speed Multiplier`/`Apply When Prone` (D7 do Mobility) → item H-026. Pelo princípio do §5.1 item 7, vale só para o personagem de quem ligou;
- `PlayerChangeSpeedPatch` (bloqueia a mudança de velocidade pela roda do mouse quando o modificador de postura está
  apertado): regra de tecla, entra no H-002.

Sugestão da sessão do Mobility, a avaliar no item: antes de portar a escrita direta em `HandsStamina.Current` com
reenvio de eventos por reflexão, testar o canal nativo de consumo (`PlayerPhysicalClass.GClass773` +
`AddConsumption`), já usado pela sobretaxa do correr agachado.

**Ponto público do Handling.** Com a D7, o Mobility não lê nada do Handling e não há contrato entre os dois. O ponto
público continua útil para o CustomClasses (perks na stamina de braço) e para mods futuros: classe estática com
`ApiVersion`, `Posture` (0 a 3), `IsPassiveBracing` e os eventos de troca, ligada por dependência passiva (§5.1 item 7).

### 4.9 Interromper as checagens (SPT-MagCheckInterrupt e checagem de câmara)

Pedido do Guilherme em 14/12/2026: durante a checagem do carregador, R vai direto para a recarga sem devolver o
carregador (mecânica do `mods/SPT-MagCheckInterrupt/`, ozen-m, MIT, **reescrita**); durante a checagem de câmara,
apertar a tecla de esvaziar a câmara executa a ação (e, com a câmara vazia, põe a primeira bala). **Tudo manual:** o
jogador decide se aperta a próxima tecla. Inventário completo (MCI-01 a MCI-17, DEF-01 a DEF-12) em
[01b-anexo-magcheckinterrupt.md](./01b-anexo-magcheckinterrupt.md). O essencial:

- Os dois pacotes do original obrigam o host e todos a ter o mod, e um deles impõe a config do host; descartar.
- ✅ Provado no código: quem observa **sem** o mod descarta a recarga que chega durante a checagem e fica com o
  carregador antigo. A **checagem silenciosa** (o próprio personagem checa sem avisar o FIKA) resolve sem dependência,
  ao custo de os outros não verem a animação de checagem. D-16.
- O painel de munição tem que ter um dono só: hoje o original e o `MagCheckDelayPatch` do StancesAndMobility somam o
  atraso e mostram o painel velho depois de interromper. Resolve também a D-11 (revelar pelo progresso da animação).
- Checagem de câmara: só local (a troca da bala já é replicada); a câmara vazia fica com o H-016.

## 5. Proposta de arquitetura

### 5.1 Princípios

1. **Só na raid e no hideout** (decisão do Guilherme em 14/12/2026, vale também para o TRL-Mobility). O `Awake` só
   registra a config e os patches de ciclo (início e fim da raid; entrada e saída do hideout). No início
   ligam os patches das partes ativas no F12, no padrão do `SyncPatches` do BodyCamera (`BC/Plugin.cs:563-620`,
   cada patch liga e falha sozinho). No fim desligam e o estado da raid é descartado inteiro. Nada de `Update` no
   menu. Os pontos de entrada e saída do hideout ficam para conferir no H-001.
2. **Um dono da postura.** Uma classe guarda a postura; todo o resto pede a troca com um motivo (tecla, tiro,
   recarga, deitar, apoiar, escada, rede) e o dono decide pela prioridade do motivo. Quem precisa saber assina o
   evento de troca. O ponto público serve ao CustomClasses e a mods futuros (o TRL-Mobility não lê nada do
   Handling desde a D7 dele).
3. **Reagir a eventos.** Teclas continuam sendo lidas por quadro (a Unity não avisa tecla), mas só a tecla: mira,
   troca de mãos, deitar, escada e corrida viram eventos ou patches nos métodos do jogo que mudam esses estados.
   Os ganchos exatos ficam para a spec técnica de cada item.
4. **Pose em camadas, escrita relativa.** Camadas: postura, mira, reação. O resultado é aplicado como diferença
   sobre a pose que o jogo deixou, no postfix de `ApplyComplexRotation`, sem reflexão por quadro (referências
   resolvidas uma vez por arma). Guarda a própria diferença, como o BodyCamera faz.
5. **Orçamento medido.** Proposta: pose ≤ 0,05 ms por quadro e entrada ≤ 0,01 ms, zero alocação por quadro, medido
   com cronômetro embutido (ligável no F12). Referência: o item 024 mediu 0,50 ms só no `StanceManager.Update`.
6. **FIKA.** O observado avalia as mesmas curvas a partir do estado recebido (postura, mira, instante da troca), e
   quem entra na raid no meio recebe o estado atual (corrige o item 024 do backlog antigo).

7. **Mod obrigatório na raid, mecânicas opcionais por jogador, dependência passiva entre mods** (decisões do
   Guilherme em 14/12/2026):
   - **Obrigatório para todos na raid** (chamada de voz das 20:58 às 21:05): host, headless e todos os jogadores têm o
     TRL-Handling, exigido pela lista de mods obrigatórios do FIKA (`references/fika-plugin/Fika.Core/Main/Utils/FikaModHandler.cs:39-100`).
     Palavras dele, sobre o Manual Chambering: "Esse realmente precisa obrigar todos a terem. Então, se esse vai ser
     obrigado, o outro também pode ser". O TRL-Mobility também é obrigatório.
   - **Mecânicas opcionais:** "Todos os jogadores que tiver na raid precisam usar esse mod, mas não obrigatoriamente
     usarão as mecânicas". Cada uma tem interruptor no F12.
   - **Entre mods:** cada mod funciona sozinho e muda de comportamento se o outro estiver instalado (Mobility,
     CustomClasses e Handling entre si). Mecanismo proposto: dependência fraca declarada no BepInEx (só ordem de
     carga) + uma classe de ligação que só é tocada depois de conferir que o outro plugin carregou. Sem reflexão.
   - **Entre jogadores:** cada mecânica tem interruptor próprio que vale **só para o personagem de quem o ligou**.
     Quem desliga as posturas fica com a arma do jogo base e sem custo de stamina por postura, mas continua vendo os
     amigos trocarem de postura. "Minhas mecânicas" e "ver os outros" são partes separadas.
   - **A escolha de um jogador nunca decide a arma do outro.** O host não aplica a config dele à arma de um
     convidado; vale a do dono. Isso fecha a classe de problema do MC-03, MC-07 e MC-14 (§4.6) e pede a pose remota
     calibrada por quem envia (D-5 a).
   - **Por que o mod tem de ser obrigatório (provado):** um jogador sem o mod não sabe ler o nosso pacote. O FIKA lança
     erro ao receber tipo não registrado (`references/fika-plugin/Fika.Core/Networking/LiteNetLib/Utils/NetPacketProcessor.cs:84-89`),
     e o host tenta ler todo pacote, inclusive os que só repassa (`Fika.Core/Networking/FikaServer.cs:929-941`). Com o
     mod obrigatório, o pacote de postura do H-007 vai para todos sem descobrir quem tem o mod, e o Manual Chambering
     conta com o mod no host. O pacote de cada jogador leva a config **dele** só para ser exibida; quem recebe nunca a
     aplica no próprio personagem.
     Alternativa considerada (ideia da sessão do Mobility para o rastejo rápido): dispensar o pacote e deduzir do
     estado que o jogo já sincroniza. Não serve para a postura: a pose da arma não faz parte do estado sincronizado
     pelo FIKA, então não há de onde deduzir. 🔶 Vale reavaliar no H-007 para a mira (que o jogo sincroniza).
8. **Parte de servidor SPT própria, com os valores essenciais** (D-17, decisão do Guilherme às 22:05 de 14/12/2026,
   por chamada de voz, repassada pela sessão BodyCamera). O TRL-Handling ganha uma parte de servidor SPT, só dele, que
   guarda as partes essenciais do mod (curvas de postura e valores finais das posições) e as envia ao cliente. Quem
   copiar só a DLL de cliente fica sem esses valores e não consegue usar o mod. Palavras dele: "eu prefiro que o
   servidor só guarde as partes essenciais".
   - **Rejeitado:** o servidor só responder sim ou não ("só trava"), porque essa conferência se remove fácil ao
     descompilar o cliente.
   - **Uma parte de servidor por mod**, nunca uma só para todos: "cada mod tem sua versão server, tá? Não quero um
     único mod server para isso". O TRL-Mobility terá a dele.
   - **Sem resposta do servidor, o mod fica desligado** e o jogo segue normal (mesmo efeito da config com defeito).
   - **Consequência para o desenho (vale desde já):** o motor de pose (H-003) e as curvas (H-004) leem os valores de
     postura e de curva de **uma fonte única**, que hoje pode ser um arquivo local e depois passa a ser a resposta do
     servidor, sem mudar quem lê. O editor de curvas (H-005) grava nessa mesma fonte. A base (H-001) não muda: ela não
     tem valores de postura.
   - **Configuração do jogador** (complemento aprovado às 22:08, "pode passar isso então para os 2 mods"; vale
     também para o TRL-Mobility):
     - o servidor guarda o trabalho de ajuste do autor: as curvas, as posições-base e os valores de fábrica;
     - o jogador continua usando o F12; as escolhas dele são preferências locais, guardadas no cliente;
     - ligar ou desligar o mod (`Enable Mod (Global)`) e cada mecânica é só preferência local e não depende do
       servidor;
     - o ajuste fino (por exemplo, a posição da mão) é um **deslocamento** que o cliente soma à base enviada pelo
       servidor; sem a base, o ajuste não tem efeito;
     - o servidor pode mandar também o mínimo e o máximo de cada ajuste, para limitar o quanto o jogador mexe.
   - **Item:** H-034, logo depois da base (D-18 ✅, Guilherme, 22:09 de 14/12/2026).
9. **Log de depuração por item** (pedido do Guilherme às 22:12 de 14/12/2026: "para que o log mostre referente a
   cada parte construída, a cada item [...] quando alguma coisa quebrar, eu sei de onde veio"). Regra para todo item,
   a partir da base:
   - toda linha de log do mod leva o ID do item que a escreveu: `[TRL-Handling][H-NNN]`;
   - cada item tem uma chave própria no F12, seção `9. Debug` (avançada), `Debug Log H-NNN (<nome curto>)`,
     desligada por padrão; a chave `Debug Log (All)` liga todas;
   - erros e avisos saem sempre, com o ID, mesmo com a depuração desligada; a linha de início e fim de sessão também;
   - com a depuração desligada, o custo é um teste de booleano guardado em campo (atualizado pelo F12), e a mensagem
     nem é montada (`if (Log.On) Log.Debug(...)`); nada a cada quadro sem limite de repetição;
   - **um arquivo só, com prefixo, em vez de um arquivo por item.** Motivo: o prefixo basta para filtrar (um comando
     no PowerShell, no roteiro de teste), e o arquivo único do BepInEx (`LogOutput.log`) mantém a ordem real entre os
     itens, que é o que mostra qual parte disparou a outra quando algo quebra. Arquivo por item exigiria escrita
     própria em disco, com risco de perder as últimas linhas num fechamento forçado do jogo, e separaria eventos que
     precisam ser lidos juntos;
   - entra no código junto do H-034 (complemento da base); cada item seguinte já nasce com o próprio ID e chave.
10. **Registro de uso das mecânicas por partida, para o bônus** (requisito futuro, aprovado pelo Guilherme às 22:24 de
   14/12/2026; regra do bônus às 22:26). Segue o padrão único de todos os mods TRL,
   [docs/technical/trl-mechanic-usage-registry.md](../../../docs/technical/trl-mechanic-usage-registry.md) (decisões R1
   a R6, formato do registro e pendências). O que vale para o TRL-Handling:
   - o ponto único de mudança é `Feature.TurnOn`/`TurnOff` (`modded/Core/Feature.cs`), marcado no código; nenhuma
     mecânica liga ou desliga patch por fora dele;
   - o aviso ao servidor e o registro por partida ficam na parte de servidor do H-034, no item H-035; nada implementado;
   - **a spec funcional de cada item de mecânica decide se ela entra no bônus**, pelo critério da R5 do padrão (entra o
     que é base do mod, muda muito o jeito de jogar e deixa o jogo mais difícil; fica fora o conforto e o que só garante
     o que outra mecânica já faz), registra a decisão e o motivo, e o relatório do item avisa o Guilherme, que pode mudar;
   - já decidido pelo Guilherme: a postura (`Enable Stances`, H-002, id `posture`) entra; o bloqueio do apoio nas
     posturas fica fora; o Manual Chambering (H-014 a H-022) entra, uma `mechanics[].id` por chave própria, e pesa mais
     que a postura (22:44 e 22:45 de 14/12/2026);
   - o peso de cada mecânica no bônus vem do padrão (tabela mantida lá), não deste documento.

### 5.2 Motor de movimento

- **Pose-alvo por postura:** seis canais com nomes por extenso (lado, cima/baixo, frente/trás, cano sobe/desce,
  cano aponta, tomba), nos eixos da câmera, para não repetir o MP-01-02.
- **Transição por curva por canal:** cada canal tem curva, duração e atraso próprios por tipo de transição
  (Stance 0→1, 1→mira, mira→1…). Ao trocar de alvo no meio do caminho, a partida é a pose visível naquele
  instante, sem velocidade acumulada (a causa do passar da mira no item 017).
- **Ponto de giro:** escolhível por transição: coronha (`RotationCenter` da arma, o mesmo que o jogo usa no giro
  da mão, `ProceduralWeaponAnimation.cs:1754`), mão direita (`PlayerBones.RightPalm`) ou cano
  (`PlayerBones.Fireport`). 🔶 Que o `RotationCenter` fica na coronha é inferência pelo nome e pelo uso; conferir
  no jogo desenhando o ponto.
- **Tranco:** no fim da subida da mira, a camada de reação recebe um impulso para trás e um leve giro do cano,
  com força proporcional ao peso da arma (calculado uma vez na troca de arma, como sugere a ideia 027). A camada
  de reação usa a mola analítica (fórmula fechada, estável em qualquer FPS).
- **Editor no jogo** (pedido do Guilherme em 14/12/2026, D-2): janela aberta por tecla, na raid e no hideout. Ajusta
  três coisas: (1) a **posição final** de cada postura (low ready, high ready etc.); (2) as **articulações dos
  braços**, isto é, onde fica cada cotovelo e o encaixe de cada mão; (3) as **curvas da transição**, canal por canal,
  com duração e atraso. Botão de repetir a transição no próprio personagem; grava em arquivo JSON na pasta de config.
  Fluxo: o Guilherme ajusta, salva e informa os valores; com eles se fecha a posição final de cada postura, que vira
  o padrão do mod. Fechada, não custa nada. As curvas usam o `AnimationCurve` da Unity para avaliar.
- **Cotovelos e mãos, conferido no jogo (✅ leitura do código, sem teste):** em primeira pessoa, a cada quadro o
  `Player` (`EFT/Player.cs:26311-26319`) primeiro posiciona a arma (`ShiftWeaponRoot`), depois aponta cada mão para
  um marcador que faz parte do modelo da arma (`method_20`, `:27020-27047`; marcadores `weapon_L_IK_marker` e
  `weapon_R_IK_marker`, `TransformLinks.cs:92-100`), depois põe o alvo de cada cotovelo (`method_24`,
  `:27116-27133`; vem de `Bend_Goal_Left/Right` da arma, mais um desvio e um peso que a animação controla) e só
  então resolve os dois braços (`method_19`, `:26772-26783`, componente `LimbIK` do FinalIK).
  - **Cotovelo:** viável. Um postfix no passo do cotovelo soma um desvio por postura ao alvo antes de o braço ser
    resolvido. Vale para os dois braços.
  - **Mão:** viável só como ajuste pequeno de encaixe (girar o pulso, deslizar a mão esquerda no guarda-mão). A mão
    vai para o marcador da arma; se o desvio for grande, a mão sai da empunhadura e fica flutuando. Para mudar onde
    a mão está no espaço, o caminho é mover a arma (a pose), e as mãos acompanham.
  - **Riscos:** os passos têm nome gerado (`method_20`, `method_24`) e mudam de nome entre versões do jogo; o cotovelo
    só é resolvido a até 300 m (esquerdo) e 70 m (direito) da câmera, então de longe o ajuste some (irrelevante em
    primeira pessoa). Confirmar em jogo no H-003.

### 5.3 Harmonia com o BodyCamera

1. **Ordem:** o postfix do Handling precisa rodar antes do `BodyCamWeaponKickPatch`. O BodyCamera liga o dele no
   meio da raid e pode religar ao mudar config (`BC/Plugin.cs:471-493`), então a ordem por registro não é garantida.
   Proposta: prioridade explícita no postfix. ❓ Conferir na spec técnica se o `ModulePatch` do SPT respeita
   `HarmonyPriority`/`HarmonyBefore`.
2. **Escrita relativa:** mesmo se a ordem inverter, o Handling não apaga o BodyCamera (só os pontos de giro dele
   passariam a ver a pose antes da postura).
3. **Parede:** o BodyCamera retira a parte dele durante `WeaponOverlapping`. Proposta: o Handling **mantém** a
   postura visível durante essa conferência, que é o comportamento de hoje. Decisão D-4. Correção da review do H-003: no
   ombro direito a conferência do jogo não olha a pose da arma (`EFT/Player.cs:12970-12971`), então a postura não a muda.
4. **Sem duplicar:** inércia de giro de câmera e balanço ao andar ficam com o BodyCamera.

### 5.4 Convivência com o StancesAndMobility durante a troca

O StancesAndMobility liga todos os patches no `Awake`, sem condição (`SAM/Plugin.cs:1551-1655`), e o postfix de pose
dele reescreve a pose a cada quadro mesmo na Stance 0. Como ele é registrado antes, roda antes do Handling e não o
apaga (🔶 ordem de registro do Harmony). Mas o kick dele age ao mirar em qualquer postura (`:295-310`). Para
desligar a parte de arma dele **sem mexer no código**: Stances 1 a 3 desligadas no ciclo, teclas de postura vazias,
kick 0, waypoint desligado, compressão de mira 0%. A lista exata entra no item H-001. Se não bastar, a alternativa é
um interruptor no StancesAndMobility (exige sua autorização, porque a sessão do Mobility também depende dele).

## 6. Itens de backlog propostos

Ordem: base → parte de servidor (H-034, D-18) → postura e movimento → resto → Manual Chambering → erro de manuseio sob estresse (H-036) e destravar a arma completo (H-037) (decisões de 14/12/2026). Cada item passa
pelo fluxo do repositório (`/add-backlog-item`, spec, review, spec técnica, review, código, code review).

| Item | Título | Cobre | Depende de |
|---|---|---|---|
| H-001 | Base do mod: identidade, patches ligados só na raid, estado da raid num objeto só, cronômetro de custo, ajustes do F12 do StancesAndMobility para a convivência | PL-01, 02, 03, 04, 08, 11, 13; §5.1; §5.4 | — |
| H-034 | Parte de servidor SPT própria: guarda e envia ao cliente as curvas de postura e os valores finais das posições; sem resposta, o mod fica desligado e o jogo segue normal; o editor do H-005 grava por ela. F12 e interruptores do jogador ficam no cliente; ajuste fino é deslocamento sobre a base, limitado pelo mínimo e máximo do servidor. | §5.1 item 8, D-17, D-18 | H-001 |
| H-035 | (Futuro) Registro de uso das mecânicas por partida, no padrão [trl-mechanic-usage-registry.md](../../../docs/technical/trl-mechanic-usage-registry.md): aviso do cliente à parte de servidor a cada liga e desliga de mecânica que entra no bônus, com horário; o servidor guarda por partida. O peso de cada mecânica vem do padrão. Entram até agora: `posture` (H-002) e as chaves do Manual Chambering (H-014 a H-022) | §5.1 item 10 | H-034 |
| H-002 | Dono da postura e teclas: estado único, pedidos com motivo e prioridade, roda do mouse, bloqueios por evento (deitar, apoiar, escada sem busca por nome, arma fixa), evento de troca e ponto público (CustomClasses e mods futuros) | ST-01 a ST-05, HS-01, PL-09, PM-07 | H-001 |
| H-003 | Motor de pose: camadas, escrita relativa, prioridade antes do BodyCamera, ponto de giro, pose-alvo em eixos da câmera, proteções contra flip | MOV-01, 02, 08, 10, 11 | H-002, H-034 |
| H-004 | Transição por curva por canal, incluindo a mira (substitui a mola e o waypoint); compressão da velocidade de mira só no jogador local; régua de transição. **Requisito da review do H-003 (PA-01-02):** ao mirar saindo de uma postura, a câmera não pode mergulhar e voltar (o "super loop" do item 017) | MOV-04 a MOV-07 | H-003, H-034 |
| H-005 | Editor de curvas no jogo, com pré-visualização e gravação em arquivo. Limite a tratar (H-003, PA-01-05): o ponto de giro "mão direita" é medido no início da transição e pode sair errado durante saque ou recarga | §5.2 | H-004 |
| H-006 | Camada de reação: tranco da coronha pelo peso e kick de troca de postura | MOV-03; ideia 027 (só o cálculo do peso) | H-003 |
| H-007 | Sincronização FIKA da postura: registro por evento, sequência, estado pendente por jogador, reenvio para quem entra no meio, observado avalia as curvas | NET-01 a 08 | H-004 |
| H-008 | Tiro a partir de postura e postura de ação (depois de a ação ser aceita) | SNAP-01 a 04, ACT-01 a 08 | H-002 |
| H-009 | Corrida tática por postura | MOV-09 | H-002 |
| H-010 | Apoio passivo da arma, com filtro de dono no recuo. **Ícones próprios** do indicador de apoio, desenhados do zero (os do StancesAndMobility são o desenho do Realism; pedido do Guilherme às 22:31 de 14/12/2026, D-1); o desenho é proposto e aprovado por ele antes de usar | PM-01 a 06, 08 | H-002 |
| H-011 | Checar câmara (painel) e painel de munição com dono único: revela pelo progresso da animação, cancela a revelação pendente quando a checagem termina, vale para arma fixa | CC-01, MD-01, MCI-07, MCI-08 | H-001 |
| H-027 | Prova em raid FIKA (2 jogadores + headless): sem correção, o observador descarta a recarga feita durante a checagem; com a correção no receptor, o inventário fica igual em todas as máquinas; medir a ordem de chegada do sinal "recarga interrompida" × recarga do FIKA | §4.9 | H-001 |
| H-028 | Interromper a checagem do carregador com R (manual): operação própria só no próprio personagem, janela de recarga, recarga normal e rápida, vigia de 2,5 s do jogo preservado, velocidade restaurada no fim, interruptor por jogador | MCI-01 a 04, 11; DEF-01 a 04 | H-001, H-013 |
| H-029 | Passagem da checagem para a recarga sem marca global (estados da animação por arma, resolvidos uma vez) | MCI-05; DEF-05, 12 | H-013, H-028 |
| H-030 | Rede das checagens: correção no receptor sempre ligada + sinal de "recarga interrompida" no canal do Handling para os outros verem a mesma animação (D-16) | MCI-12 a 14 | H-007, H-027 |
| H-031 | Interromper a checagem de câmara com a tecla de esvaziar a câmara (manual); câmara vazia entrega ao H-016; transição de animação se faltar | §4.9; anexo 01b §4 | H-013, H-016 |
| H-032 | Checagem lenta, opcional e só no próprio personagem | MCI-06 | H-028 |
| H-033 | (Se pedido depois) Troca de carregador pelo inventário durante a checagem, com o UIFixes, sem copiar operações do jogo | MCI-09; DEF-07 | H-028 |
| H-025 | Stamina de braço: 15 cenários, bloqueio do consumo nativo só no jogador local, F12 "Stamina Management", ponto de ligação do CustomClasses sem reflexão | §4.8 | H-002, H-010 |
| H-026 | Limite de velocidade por postura e suspensão ao deitar (só no próprio personagem), na troca de postura em vez de conferir a cada quadro. **Limites de fábrica** (Guilherme, 23:44 de 14/12/2026; substitui a regra das 23:42): Stance 0 = 90%, Stance 1 (High Ready) = 95%, Stances 2 e 3 = 100% (sem limite), no F12 e na parte de servidor. Agem por cima da velocidade geral de 0,8 do TRL-Mobility, que multiplica `MovementContext.MaxSpeed`: com ele, 72%, 76%, 80% e 80% (somar é interpretação da sessão BodyCamera, a confirmar com o Guilherme). Sem o Mobility, a postura limita sozinha a 90% e 95%. Como: limite na lista do jogo (`AddStateSpeedLimit`), com causa própria, diferente da 9001 do StancesAndMobility, valendo fração × `MaxSpeed`. Entre postura e peso o jogo aplica o menor (`MovementContext.cs:1798-1811`, `:1845`); o limite `Weight` não muda. 🔶 O limite fica guardado como número absoluto: quando `MaxSpeed` muda depois (corrida agachada do Mobility, nível de Força), ele precisa ser recalculado, senão corta o aumento. Definir na spec como o Handling percebe a mudança sem depender do Mobility. Bots: nada | ST-01 | H-002 |
| H-012 | Manual Chambering, estudo FIKA: como a bala colocada à mão é replicada; regra para peers com config diferente; o que observadores e headless veem | MC-18, 30, 31, 35; NET-09 | H-001 |
| H-013 | Camada de animador (estados resolvidos uma vez por arma, sem reflexão nem alocação por quadro) | MC-16, 20, 23 (infra) | H-001 |
| H-014 | Câmara vazia continua vazia ao sacar e no início da raid | MC-01, 02, 33 | H-012, H-013 |
| H-015 | Câmara vazia continua vazia na recarga e no encaixe pelo inventário, sem remendos | MC-03 a 10 | H-014 |
| H-016 | Shift+T: colocar bala e Dry Rack, com limpeza ao trocar de mãos (corrige o 026) | MC-21, 22, 25, 34 | H-013, H-015 |
| H-017 | Ciclo manual do ferrolho | MC-11, 12, 16, 17, 28 | H-012, H-013 |
| H-018 | Ciclo manual da bomba sem o patch global de `BoltAction` | MC-14, 15 | H-017 |
| H-019 | Engatilhar manual do revólver | MC-20 | H-017 |
| H-020 | Ferrolho aberto persistente e mantido na recarga, por evento | MC-23, 24 | H-015, H-016 |
| H-021 | Pane adiada | MC-19 | H-017 |
| H-022 | Alimentação adiada, só se o H-012 provar o FIKA | MC-18 | H-012, H-017 |
| H-023 | Correções de defeitos do jogo, só jogador local e dentro do interruptor | MC-26, 27, 29 | H-001 |
| H-024 | Pane forçada só em build de desenvolvimento | DB-01, PL-14 | H-001 |
| H-036 | (Depois) Erro de manuseio sob estresse: sob estresse ou adrenalina, errar o encaixe do carregador na recarga, errar o buraco ao inserir o cartucho na escopeta, a mão escapar ao puxar o ferrolho do bolt-action (o ferrolho não cicla e é preciso repetir). Por script sobre as animações originais (desviar mão e carregador, atrasar o evento de encaixe). **Começa por estudo de viabilidade só de leitura:** onde dá para desviar a animação; se precisa ajuste por arma; como os outros jogadores veem o erro no FIKA. Gatilho de estresse em aberto (dor, tremor ou concussão do jogo base). Ideia livre, implementação própria: não usar nem abrir arquivos do jogo Bodycam. Bots nunca executam. Bônus: candidato (R5), decidir na spec (Guilherme, 22:56 a 23:20 de 14/12/2026) | ideia nova | H-013, H-015, H-017 |
| H-037 | (Depois) Destravar a arma completo: depois de inspecionar e arrancar a cápsula, puxar o ferrolho umas duas vezes seguidas para conferir o mecanismo e olhar dentro da câmara para ver se não ficou outra munição presa. Estende por script a sequência de animações existente. **Começa por estudo de viabilidade.** Bots nunca executam. Bônus: candidato (R5), decidir na spec (Guilherme, 22:56 a 23:20 de 14/12/2026) | ideia nova | H-013, H-021 |

Descartados sem item: MOV-11, NET-05, PL-10, MC-09, MC-10, MC-13.

## 7. Decisões pendentes

D-1, D-2, D-3, D-12 e D-14 foram decididas em 14/12/2026 (chamada de voz, repassada pela sessão BodyCamera); o código
pode começar pelo H-001. As duas dependências entre jogadores (pacote de postura do H-007 e Manual Chambering no host)
fecharam às 21:05 com o mod obrigatório para todos (§5.1 item 7). A D-16 fechou às 21:09 (B+). Seguem abertas só as
decisões que esperam o item em que aparecem.

| # | Decisão | Opções | Recomendação |
|---|---|---|---|
| D-1 ✅ | **Licença.** O StancesAndMobility é fork do `stancesAndCameraPositionSPT4.0.11`, de shengzhanzhe, licença CC BY-NC 4.0 (`mods/TRL-StancesAndMobility/mod.json`; permissão em `publish/PERMISSION.md`). O `StanceManager`, o `Plugin` e o `PlayerSpringPatch` nascem do original (`original/` tem 626 e 807 linhas deles); o patch de pose (`ApplyComplexRotationPatch`) e o Manual Chambering não existem no original | (a) código próprio nas partes herdadas, crédito no README pela ideia; (b) copiar trechos herdados mantendo CC BY-NC e o crédito | ✅ **(a), decidido** (Guilherme, 14/12/2026: "Sim, quero 100%"): tudo que veio do mod original é reescrito do zero |
| D-2 ✅ | **Curvas × item 016.** Em 17/07/2026 você testou o Fontaine-StanceOverhaul (transição por curvas) e não achou melhor. O design novo também usa curvas | (a) seguir com curvas; diferenças: tempo por canal, giro na coronha, tranco e curvas desenhadas por você no editor; (b) mola por canal (frequência por canal) | ✅ **(a) sem comparação lado a lado, decidido** (Guilherme, 14/12/2026: "Não, eu quero trocar"). A postura passa direto para as curvas novas; o editor ajusta posição final, cotovelos e mãos e as curvas da transição (§5.2) |
| D-3 ✅ | **Convivência.** Desligar a parte de arma do StancesAndMobility durante a troca | (a) só ajustes no F12 dele (§5.4); (b) interruptor novo no código dele | **(a)** para postura, movimento e mira; a stamina de braço não tem chave no StancesAndMobility (multiplicadores em 1,0 a congelam), então o H-025 vai precisar de (b) para ela, com sua autorização. ✅ **Decidido** (14/12/2026): (a) aprovado; a chave da stamina fica para o Guilherme autorizar quando chegar o H-025 |
| D-12 ✅ | **Orçamento de custo** | pose ≤ 0,05 ms por quadro, entrada ≤ 0,01 ms, zero alocação por quadro | ✅ **Aprovado** (14/12/2026): 0,05 ms por quadro para a pose, sem alocar memória nova a cada quadro, guardando o resultado do que já buscou |
| D-4 | Postura durante a conferência de parede (`WeaponOverlapping`) | manter (como hoje) ou retirar (como o BodyCamera faz com a dele) | Manter |
| D-5 | Pose do jogador remoto | (a) a de quem envia (pacote leva a pose-alvo e a duração); (b) a de quem olha (hoje) | **(a)**: cada um vê o outro como o outro calibrou; é o que permite ver os amigos mesmo com as próprias posturas desligadas (§5.1 item 7) |
| D-6 | Quem entra no meio da raid | (a) o host guarda o último estado de cada um e reenvia quando um jogador aparece; (b) reenvio periódico de baixa frequência | **(a)**, mais o estado pendente no receptor |
| D-7 | Dono da stamina de braço | — | ✅ **Handling** (Guilherme, 14/12/2026, decisão D1 na sessão do Mobility) → item H-025 |
| D-8 | `Passive Stamina Save` | — | ✅ **Handling**, junto da stamina de braço |
| D-14 | Como o Mobility e o CustomClasses se ligam ao Handling | — | ✅ **Decidido** (Guilherme, 14/12/2026): dependência passiva, cada mod funciona sozinho (§5.1 item 7); o CustomClasses liga ao Handling por referência direta à DLL, com guarda, sem reflexão. Nome curto TRL-Handling confirmado |
| D-16 ✅ | Rede da interrupção da checagem (reavaliada às 21:05 com o mod obrigatório) | (A) checagem silenciosa: os outros não veem a checagem; (B) correção no receptor, sem pacote: os outros veem a checagem e depois a recarga **inteira**, mais longa do que a real; (B+) B mais um sinal "recarga interrompida" no canal do Handling: os outros veem a mesma recarga encurtada | **(B+)**. A correção no receptor fica sempre ligada e sem config, para a recarga nunca se perder, mesmo se o sinal chegar depois da recarga do FIKA (os dois vão por canais diferentes, 🔶 ordem a medir no H-027); o sinal só deixa a animação igual. A velocidade da checagem lenta de quem observa nunca se aplica ao outro. A (A) sai: existia para não exigir o mod dos outros. ✅ **Decidido (B+)** pelo Guilherme às 21:09 de 14/12/2026 ("Sim, aprovo"); a medição da ordem de chegada (sinal × recarga do FIKA) fica no H-027 |
| D-17 ✅ | Proteção do mod contra cópia só da DLL de cliente | (a) parte de servidor que só responde sim ou não; (b) parte de servidor que guarda e envia os valores essenciais | ✅ **(b)** (Guilherme, 22:05 de 14/12/2026): uma parte de servidor por mod; sem resposta, o mod fica desligado. Complemento às 22:08: F12 e interruptores ficam locais; ajuste fino é deslocamento sobre a base do servidor, com mínimo e máximo vindos dele (§5.1 item 8) → item H-034 |
| D-18 ✅ | Posição do H-034 no backlog | (a) logo depois da base (H-001); (b) mais tarde | ✅ **(a)** (Guilherme, 22:09 de 14/12/2026: "Sim"): o H-003 e o H-004 já nascem lendo os valores pela fonte que a parte de servidor responde |
| D-15 | Interruptores por jogador: quais mecânicas ganham interruptor próprio | posturas (inclui custo de stamina por postura), movimento por curvas, tranco, apoio passivo, Manual Chambering, checagens | Um interruptor por mecânica, todos desligáveis sem afetar o "ver os outros" |
| D-9 | Postura de ação | Stance 0 (código atual) ou High Ready (spec do 008) | Você decide pela sensação |
| D-10 | Alimentação adiada (MC-18) | entra só se o FIKA for provado no H-012, ou sai | Decidir depois do H-012 |
| D-11 | Atraso do painel de munição | tempo fixo (hoje) ou evento da animação de checagem | Progresso da animação de checagem (técnica do SPT-MagCheckInterrupt, MCI-07), com dono único do painel; confirmar no H-011 |
| D-13 | Fonte do Manual Chambering | v2.29.0 validada (tag `stances-v2.29.0-holdopen`) ou `modded/` 2.29.1 (difere só no interruptor) | Ler a 2.29.1, tratar a 2.29.0 como a referência de comportamento |

## Histórico de Alterações

| Data | Autor | Alteração |
|---|---|---|
| 2026-12-14 | Claude | Criação: reanálise da parte de arma, comparação com o BodyCamera, arquitetura e backlog proposto |
| 2026-12-14 | Claude | Stamina de braço e gancho do CustomClasses passam ao Handling (D1/D3 do Mobility); item H-025; D-7 e D-8 fechadas; D-14 nova |
| 2026-12-14 | Claude | D-16 fechada: B+ (Guilherme, 21:09); medição da ordem de chegada no H-027 |
| 2026-12-14 | Claude | Mod obrigatório para todos na raid, mecânicas opcionais por jogador (§5.1 item 7); H-007 e Manual Chambering no host fechados; D-16 reavaliada para B+ |
| 2026-12-14 | Claude | Decisões da chamada de voz (D-1, D-2, D-3, D-12, D-14 ✅; raid e hideout; editor com cotovelos e mãos; tudo manual); interrupção das checagens (§4.9, anexo 01b, H-027 a H-033, D-16) |
| 2026-12-14 | Claude | Limite de velocidade por postura fica no Handling (D7 do Mobility); item H-026; Mobility não depende mais do Handling |
| 2026-12-14 | Claude | Princípio do Guilherme: tudo opcional por jogador e dependência passiva (§5.1 item 7); D-14 fechada; D-15 nova; limite do FIKA com jogador sem o mod |
| 2026-12-14 | Claude | D-17 ✅: parte de servidor SPT própria com os valores essenciais (Guilherme, 22:05); §5.1 item 8; item H-034; D-18 nova (posição no backlog) |
| 2026-12-14 | Claude | D-17 complementada (Guilherme, 22:08): configuração do jogador local, ajuste fino como deslocamento sobre a base do servidor, limites vindos do servidor |
| 2026-12-14 | Claude | D-18 ✅: H-034 logo depois da base (Guilherme, 22:09); H-034 movido para depois do H-001 no backlog; H-003 e H-004 passam a depender dele |
| 2026-12-14 | Claude | §5.1 item 9: log de depuração por item (Guilherme, 22:12); prefixo num arquivo só em vez de arquivo por item |
| 2026-12-14 | Claude | §5.1 item 10: requisito futuro de registro de uso das mecânicas por partida (Guilherme, 22:24); item H-035 (futuro); ponto único de mudança em `Feature.TurnOn`/`TurnOff` |
| 2026-12-14 | Claude | Regra do bônus do H-035 decidida (Guilherme, 22:26): proporcional ao tempo, zero abaixo de um mínimo; peso do combate anotado |
| 2026-12-14 | Claude | Princípio 10 aponta para o padrão `docs/technical/trl-mechanic-usage-registry.md` (pergunta do bônus em cada spec de mecânica, 22:28); ícones próprios do apoio passivo como requisito do H-010 e do PM-05 (22:31) |
| 2026-12-14 | Claude | Bônus: postura entra (`posture`), bloqueio do apoio fora, Manual Chambering entra e pesa mais (Guilherme, 22:44 e 22:45); a decisão por critério passa para cada spec (R5) |
| 2026-12-14 | Claude | §4.6: bots nunca executam o Manual Chambering (Guilherme, 22:50), com critério de aceite para H-012 a H-023 |
| 2026-12-14 | Claude | Itens futuros H-036 (erro de manuseio sob estresse) e H-037 (destravar a arma completo), depois do Manual Chambering (Guilherme, 22:56 a 23:20) |
| 2026-12-14 | Claude | H-026: reduções de velocidade não se multiplicam; vale o menor limite da lista do jogo (Guilherme, 23:39) |
| 2026-12-14 | Claude | H-026: o Mobility passa a multiplicar `MaxSpeed` por 0,8; limite da postura calculado sobre a velocidade original (Guilherme, 23:42) |
| 2026-12-14 | Claude | H-026: limites de fábrica 90%, 95%, 100% e 100%, como fração de `MaxSpeed`, por cima do 0,8 do Mobility (Guilherme, 23:44; substitui a regra das 23:42) |
| 2026-12-14 | Claude | Review do H-003: D-4 corrigida, requisito da câmera no H-004, limite do ponto "mão direita" no H-005 |
