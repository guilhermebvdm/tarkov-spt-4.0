---
title: TRL-Mobility — Reanálise das partes de corpo do TRL-StancesAndMobility
date: 2026-12-14
status: ✅ Aprovado (Guilherme, 2026-12-14)
authors: [Guilherme, Claude]
---

# Reanálise das partes de corpo do TRL-StancesAndMobility

## 1. Resumo

O TRL-Mobility substitui a parte de **corpo** do TRL-StancesAndMobility (`mods/TRL-StancesAndMobility/modded/`, v2.29, SPT 4.0.13 / EFT 0.16.9): limites de velocidade, inércia, correr agachado, rastejar rápido, oxigênio ao prender a respiração e as sobretaxas de stamina de perna. A parte da **arma**, inclusive a stamina de braço (D1), vai para o TRL-WeaponHandling, em outra sessão.

Li cada arquivo de corpo e o histórico dos itens 001, 003, 005, 007, 011, 012, 018, 022, 024 e 025 do backlog dele. Os quatro achados que mudam o plano:

1. **A inércia de 3,0 não chega ao jogador local.** O `PhysicalInertiaPatch` mira `BasePhysicalClass.OnWeightUpdated`, mas o jogador local é um `PlayerPhysicalClass` (no FIKA, `FikaClientPhysical`, que herda dele), que sobrescreve o método **sem chamar a base** (`references/eft-decompiled/Assembly-CSharp/PlayerPhysicalClass.cs:951-990`). O patch só roda para os outros jogadores vistos no FIKA (`ObservedPlayer.CreatePhysical` cria um `BasePhysicalClass`, `references/fika-plugin/Fika.Core/Main/Players/ObservedPlayer.cs:417-419`). ⚠️ Conclusão por leitura de código; não medi em jogo. Consequência: a soma com o Weapon Inertia do BodyCamera, que a sessão anterior registrou, não acontece no jogador local hoje.
   - **Percepção do Guilherme (2026-12-14 23:26, por voz na sessão BodyCamera):** "eu sentia meu personagem mais lento, só os bots eu via que continuavam normais", com a inércia em 3,0. A lentidão nele tem explicação sem inércia: no `.cfg` instalado, o andar está em ×0,9 e o limite por postura em 80% na postura 0 e 90% na postura 1. Os dois se multiplicam, porque o limite da postura é calculado sobre a velocidade máxima já reduzida (`StanceManager.cs:1415`): 72% do jogo na postura 0 e 81% na postura 1. Isso é conta sobre código e configuração, não medição. As linhas 002-6 a 002-10 da [lista de testes](02-teste-em-jogo.md) separam velocidade máxima de arrancada.
2. **Mesmo que o patch rodasse, ele saturaria.** `Inertia` é um número de 0 a 1 (`BasePhysicalClass.CalculateValue`, linha 953) e todo leitor usa `Mathf.Lerp`, que corta em 1. Multiplicar por 3 a 9 (slider 3,0 × curva de peso 1 a 3) leva quase qualquer carga ao máximo.
3. **Os multiplicadores de andar (0,9) e correr (0,8) valem para todo mundo**, bots e outros jogadores inclusive: os postfixes em `MovementContext.MaxSpeed` e `SprintSpeed` não filtram o jogador local (`Patches/MovementContextSpeedPatch.cs`).
   - ⚠️ **Diverge da percepção do Guilherme** (mesma frase do achado 1): ele via os bots normais, e esta leitura diz que o andar ×0,9 também os alcança. Em aberto até as linhas 002-7 e 002-9. Uma explicação possível, lida no código e não medida: o ×0,9 abaixa só o **teto** de andar. O bot pede uma velocidade (`BotMover.cs:977-988`) e o jogo só corta o que passa do teto (`MovementContext.cs:2373-2377`); bot que pede menos que o teto anda igual, e bot correndo não passa por esse teto (achado 5). O limite por postura, que é a parte maior da lentidão, não vale para bots.
4. **A stamina de braço não tem chave de desligar.** Com os multiplicadores em 1,0, o `StaminaController` não escreve nada, mas os dois patches que bloqueiam o cálculo do jogo continuam ativos: a stamina de braço fica **congelada**. Para a troca por partes, o StancesAndMobility precisa de uma chave nova (alteração nele, a combinar com você). Pela decisão D1, essa parte vai para o TRL-WeaponHandling.
5. **O multiplicador de correr (0,8) provavelmente não chega aos bots, e o efeito dele no jogador é incerto.** `MovementContext.SprintSpeed` é uma propriedade com valor guardado (`MovementContext.cs:781-791`): o setter manda ao Animator o valor **guardado**, não o lido pelo getter que o mod altera. Os bots gravam esse valor direto (`BotMover.cs:843` e `:922`, que fixa 2,0), então o ×0,8 não alcança a animação de corrida deles. No jogador, a única leitura do jogo é a rampa de aceleração `MovementContext.SprintAcceleration` (`MovementContext.cs:2550`); se o patch pegasse essa leitura, a rampa travaria num valor muito baixo, o que não se vê em jogo. O mais provável é que essa leitura não passe pelo patch (getter de uma linha, que o compilador pode embutir em quem chama). ⚠️ Leitura de código, não medido. Encaixa no relato dos amigos de que os bots correm rápido.
6. **No FIKA, os bots rodam no host (headless), não no cliente.** O que o mod faz com bots depende de ele estar instalado no headless. ⚠️ Não conferi a lista de mods do headless.

## 2. Termos criados nesta reanálise

**Sessão de jogo**: raid ou hideout; o mod funciona nas duas (D9). Menu e telas de carregamento ficam fora.
**Patch de raid**: patch Harmony ligado ao entrar na sessão de jogo (raid ou hideout) e desligado ao sair, como o `SyncPatches` do BodyCamera (`mods/BodyCamera/modded-V2/Plugin.cs:563`).
**Filtro por referência**: comparar o objeto recebido pelo patch com o `MovementContext`/`Physical` do jogador local guardado no início da raid, em vez de buscar o jogador por reflection a cada chamada.
**M-NNN**: identificador do item do backlog do TRL-Mobility (M-001 a M-010) que aparece em cada linha de log do mod, `[TRL-Mobility][M-NNN]`; no TRL-Handling o mesmo papel é do `H-NNN`.
**Simulador dos bots**: a máquina que calcula os bots da raid: o próprio jogo no modo solo, o anfitrião do FIKA quando não há headless, ou o headless quando há.
**Canal nativo de consumo**: `PlayerPhysicalClass.GClass773` + `AddConsumption`, o mecanismo do próprio jogo para gastar stamina, já usado pela sobretaxa do correr agachado.

## 3. Decisões

| ID | Pergunta | Situação |
|---|---|---|
| D1 | A stamina de braço (15 cenários: postura, mira, apoio, prender a respiração) fica no Mobility ou no WeaponHandling? | ✅ **WeaponHandling** (Guilherme, 2026-12-14). Sai do Mobility o C1 inteiro, inclusive os cenários de prender a respiração. |
| D2 | Como o Mobility lê a postura do WeaponHandling (§6)? | ➖ **Não se aplica mais ao Mobility**: com D1 e D7, o Mobility não lê nada do WeaponHandling. Continua valendo para o CustomClasses ler o gancho de stamina de braço do WeaponHandling; decisão daquela sessão. |
| D3 | O gancho `ExternalHandsDrainMult` que o CustomClasses usa (perks Steady Arms/Tireless Arms). | ➡️ Vai com a stamina de braço para o WeaponHandling. O Guilherme não quer reflection; o mecanismo segue a resposta da D2. |
| D4 | Rastejar rápido entra na primeira versão? Com ou sem pacote próprio? | ✅ **Sim, na primeira versão, COM pacote próprio** (revisão final, 2026-12-14 ~21:05). Histórico: (1) "com o pacote FIKA"; (2) sem pacote, por causa do limite do §5.1.1, resposta por voz "Pode manter assim então"; (3) com a D10 (mod obrigatório para todos) o motivo de ficar sem pacote deixou de existir: a sessão BodyCamera recomendou voltar ao pacote próprio, para as pernas aparecerem certas para todos, e o Guilherme **não fez objeção** (não houve frase explícita de aprovação). |
| D5 | Velocidade e inércia valem para quem? | ✅ **Para todos, como hoje** (Guilherme, 2026-12-14), **depois de medir** se hoje chega mesmo aos bots: os amigos relatam bots correndo rápido, e os achados 5 e 6 indicam que a corrida não chega a eles. Com a D10, o headless terá o Mobility, então o efeito em bots passa a depender só da mecânica, não da instalação. Item 002 de §8. |
| D10 | O TRL-Mobility é obrigatório para quem está na raid? | ✅ **Sim, obrigatório para todos**: host/headless e todos os jogadores, pela lista de mods obrigatórios do FIKA (Guilherme, 2026-12-14, entre 21:02 e 21:05, por voz na sessão BodyCamera: "Sim. Obriga" e "a obrigatoriedade das 2 sessões é válida, já está confirmada"). As mecânicas continuam opcionais por jogador: "todos os jogadores que tiver na raid precisam usar esse mod, mas não obrigatoriamente usarão as mecânicas". **Como fica obrigatório** (Guilherme, 2026-12-14 22:02, por voz na sessão BodyCamera: "Vamos usar a lista"): pela lista do servidor FIKA. Quem hospeda põe o TRL-Mobility e o TRL-Handling em `client.mods.required` e os outros mods de cliente do grupo em `client.mods.optional`, todos com as mesmas DLLs distribuídas pelo launcher. Motivo de listar os outros mods: com a lista preenchida, o servidor FIKA passa a recusar todo mod de cliente fora de `required` e `optional`, e o hash de cada DLL tem de bater com o do primeiro cliente que conectou; a recusa é no boot, com o jogo fechando (`references/fika-server/FikaServer/Services/ClientService.cs:23-37, 86-126`, `references/fika-plugin/Fika.Core/Main/Utils/FikaModHandler.cs:76-100`; achado da sessão TRL-Handling). |
| D11 | Por que a velocidade de inclinar (Q/E) nunca mudou? | 🔎 Causa achada (§5.5); proposta no item 009. |
| D12 | Existe uma chave geral no F12? | ✅ **Sim: "Enable Mod (Global)"**, que desliga de uma vez todas as mecânicas do próprio personagem, além da chave de cada mecânica (Guilherme, 2026-12-14 21:35, por voz na sessão BodyCamera: "O geral também" para o Handling e "O mesmo vale para o mobility"). Com a chave geral desligada, o jogador continua vendo os outros usarem as mecânicas.. Nome trocado de "TRL-Mobility ligado" para **"Enable Mod (Global)"** (Guilherme, 2026-12-14 21:37, por voz na sessão BodyCamera: "Em vez de chamar a mecânica pelo nome próprio do mod, por que a gente não chama essa chave de enable mod?" e "vamos colocar enable global mod. Mas coloque em inglês certinho"; a forma em inglês foi escolhida pela sessão BodyCamera; mesmo nome no TRL-WeaponHandling). Nenhum caractere proibido em chave do BepInEx (`= \n \t \ " ' [ ]`, conferido em `BepInEx.Configuration.ConfigDefinition` do BepInEx instalado). |
| D13 | O mod tem parte de servidor? | ✅ **Sim, uma parte de servidor SPT própria do TRL-Mobility** (Guilherme, 2026-12-14 22:05, por voz na sessão BodyCamera). Ela guarda partes essenciais do mod, como valores e curvas de que as mecânicas dependem, e as envia ao cliente; quem copiar só a DLL de cliente não consegue usar o mod: "eu prefiro que o servidor só guarde as partes essenciais". Rejeitada a versão "só trava" (o servidor responde sim ou não), porque ela se remove fácil ao descompilar. Cada mod TRL tem a sua parte de servidor: "cada mod tem sua versão server, tá? Não quero um único mod server para isso". Sem resposta do servidor, o mod fica desligado e o jogo segue normal. Item 010, **logo depois da base (001) e antes das mecânicas** (Guilherme, 2026-12-14 22:09, por voz na sessão BodyCamera, à pergunta "a parte de servidor entra logo depois da base?": "Sim"). **Configuração do jogador** (Guilherme, 2026-12-14 22:08, por voz na sessão BodyCamera, depois de perguntar "como o jogador vai poder configurar a sua versão? ativar ou não o mod, ajuste fino, um valor personalizado"; aprovou com "pode passar isso então para os 2 mods"): (1) o servidor guarda o trabalho de ajuste do autor: curvas, valores-base e valores de fábrica; (2) o jogador continua usando o F12, e as escolhas dele são preferências locais, guardadas no cliente; (3) ligar ou desligar o mod (`Enable Mod (Global)`), cada mecânica e o `Debug Overlay` é só preferência local e não depende do servidor; (4) o ajuste fino de um valor é um deslocamento ou multiplicador que o cliente aplica sobre a base enviada pelo servidor; sem a base, o ajuste não tem efeito; (5) o servidor pode mandar também o mínimo e o máximo de cada ajuste, para limitar o quanto o jogador mexe. Vale para o TRL-Mobility e o TRL-Handling. |
| D6 | Tempo máximo de processamento que o Mobility pode gastar em cada quadro da raid (a 60 FPS, cada quadro tem 16,7 ms para o jogo inteiro). | ✅ **0,05 ms por quadro** em raid e no hideout, medido pelo cronômetro da tela de depuração; zero fora da raid (Guilherme, 2026-12-14, por chamada de voz na sessão BodyCamera). Com duas regras pedidas junto: guardar o que já buscou em vez de procurar de novo a cada quadro (regra 9) e rodar só dentro da sessão de jogo (regra 1). |
| D9 | O mod funciona no hideout? | ✅ **Sim, na raid e no hideout**, vale para o TRL-Mobility e o TRL-WeaponHandling (Guilherme, 2026-12-14 20:49, por chamada de voz na sessão BodyCamera: "tanto um mod quanto o outro que a gente vai construir, eles precisam funcionar em RAID e também no Hideout"). A meta da D6 vale também no hideout. |
| D8 | Como fica a barra de oxigênio (C12)? | ✅ **Parte do HUD nativo do jogo**, junto das barras de stamina de corrida e de braço, como se fosse original, **abaixo da barra de stamina de corrida** (Guilherme, 2026-12-14, por chamada de voz na sessão BodyCamera). Motivo: a barra atual é desenhada por cima da tela e sai do lugar conforme a resolução. ⚠️ Não conferido se o HUD nativo permite; verificar na spec técnica do item 007 e avisar se não der. |
| D7 | O limite de velocidade por postura (C2) fica em qual mod? | ✅ **WeaponHandling** (Guilherme, 2026-12-14). |

## 4. Inventário das partes de corpo

Veredito: ✅ manter como está · 🔧 manter com correção · ♻️ refazer · ❌ descartar · ⚠️ hipótese a provar.

| # | Parte | Onde está hoje | O que faz | Problemas encontrados | Veredito |
|---|---|---|---|---|---|
| C1 | Stamina de braço por cenário | `StaminaController.cs` (187 linhas), `Patches/StanceStaminaRecoveryPatch.cs`, `Plugin.BindStaminaManagement` (`Plugin.cs:1906`) | A cada quadro escolhe 1 de 15 cenários e escreve `HandsStamina.Current` com `AimDrainRate × (multiplicador − 1)`; bloqueia `GClass774.Process`/`Consume` só para a stamina de braço do jogador local; reenvia os eventos da barra e do tremor por reflection (`action_1`, `action_3`) | Roda todo quadro inclusive parado; reflection em campos ofuscados; ignora buffs e skills de braço (aceito no item 012, PA-01-03); sem chave de desligar; contrato externo com o CustomClasses | ➡️ **WeaponHandling** (D1). Sugestão repassada: testar o canal nativo de consumo antes de portar a escrita direta |
| C2 | Limite de velocidade por postura | `StanceManager.ApplyStaminaStance` e `EvaluateProneSuspensionTick` (`StanceManager.cs:1283-1426`), causa própria 9001 (`Plugin.cs:39`) | `AddStateSpeedLimit(% × MaxSpeed)` por postura; suspende em prone; reconfere a cada quadro porque `MaxSpeed` muda com a skill Strength | Conferência a cada quadro; depende da postura do mod de arma | ➡️ **WeaponHandling** (D7). Sugestão repassada: por evento (troca de postura, entrada/saída do prone, `SkillManager.Strength.SkillLevelChanged`, que o próprio `MovementContext` assina, `MovementContext.cs:1927`) |
| C3 | Multiplicadores globais de andar e correr | `Patches/MovementContextSpeedPatch.cs` | Postfix nos getters `MaxSpeed` (×0,9) e `SprintSpeed` (×0,8) | Filtro nenhum (D5 mantém para todos); o getter `MaxSpeed` tem **três** postfixes (este, correr agachado, rastejar rápido); o de `SprintSpeed` provavelmente não age (achado 5) | 🔧 Um único postfix em `MaxSpeed`; correr refeito num ponto que o jogo realmente usa (a definir na spec técnica, depois da medição do item 002) |
| C4 | Bloqueio de troca de velocidade com Ctrl+roda | `PlayerChangeSpeedPatch` (mesmo arquivo) | Impede a roda do mouse de mudar a velocidade quando o modificador de troca de postura está pressionado | É regra da tecla de postura | ❌ no Mobility → vai para o **WeaponHandling** (dono das teclas) |
| C5 | Inércia | `Patches/PhysicalInertiaPatch.cs` | Multiplica `Inertia` e `WalkSpeedLimit` | Não roda no jogador local (achado 1); saturaria (achado 2); também muda `WeaponFlipSpeed` (`MovementContext.cs:1937`) | ♻️ ⚠️ Ver §5.3 |
| C6 | Correr agachado | `Patches/CrouchRunPatch.cs` (199 linhas) | Segurar correr agachado mantém a postura e acelera; sobretaxa de stamina opcional | `Traverse.Create` a cada leitura de `MaxSpeed` (aloca memória, vários por quadro, por jogador); braços abaixados não resolvidos (limitação do Animator) | 🔧 Mesma lógica, com filtro por referência e dentro do postfix único de C3 |
| C7 | Rastejar rápido | `Patches/ProneRunPatch.cs` (450 linhas), `Networking/ProneRunSpeedSyncPacket.cs` | Acelera o rastejo mudando `Animator.speed` (alavanca global do Animator) e sincroniza no FIKA | Piso e reset obrigatórios; status 🟡; pendências P-17.1, P-17.2, P-17.4; `Traverse` a cada leitura de `MaxSpeed` | 🔧 Primeira versão, com pacote próprio (D4, D10) |
| C8 | Bloquear movimento em prone com a mão ocupada | `Patches/ProneHandsBusyMovementBlockPatch.cs` | Zera o movimento em prone enquanto a animação de mão roda (checar carregador, câmara) | Prefix em `MovementState.ApplyMotion`, chamado para todo jogador a cada quadro; `Traverse` para bots deitados; sem chave de desligar | 🔧 Filtro por referência antes de qualquer outra leitura; chave no F12 |
| C9 | Velocidade de agachar e inclinar | `Plugin.ApplyMovementSpeeds` (`Plugin.cs:1762`) | Grava `EFTHardSettings.POSE_CHANGING_SPEED` e `TILT_CHANGING_SPEED` | Configuração global do jogo: vale para bots; se o StancesAndMobility e o Mobility gravarem valores diferentes, vence o último. **A parte de inclinar nunca funcionou para Q/E** (§5.5) | 🔧 Agachar: mantém. Inclinar: refazer pelo §5.5 |
| C10 | Dreno extra de oxigênio ao prender a respiração | Dentro do patch de rotação da **arma** (`Patches/ApplyComplexRotationPatch.cs:272-287`) | Tira `Oxygen Drain / sec × dt` a cada quadro com a respiração presa | Lógica de corpo escondida num patch de arma | ♻️ ⚠️ Canal nativo de consumo no `Oxygen`, ligado e desligado pelo `HoldBreath`; sem código por quadro. O dreno de **braço** ao prender a respiração vai com o C1 para o WeaponHandling |
| C11 | Áudio de inspirar, expirar e batimento | `Patches/HoldBreathPatch.cs` (227 linhas) | Postfix em `PlayerPhysicalClass.HoldBreath`; OGG carregado no início da raid | `GameObject` com `DontDestroyOnLoad` nunca destruído; log a cada troca; o BodyCamera também tem respiração própria (`BodyCamBreath`), possível som duplicado | 🔧 Conferir com o BodyCamera antes de portar |
| C12 | Barra de oxigênio | `UI/OxygenUI.cs` | Barra branca ao prender a respiração | `OnGUI` ativo também no menu; `SetPixel`+`Apply` (envio de textura à GPU) duas vezes por chamada, e o `OnGUI` roda várias vezes por quadro; posição fixa em pixels, sai do lugar conforme a resolução | ♻️ Barra dentro do HUD nativo, abaixo da stamina de corrida (D8) |
| C13 | Telas de depuração | `SpeedLimitDebugUI.cs`, `StaminaDebugUI.cs`, `ProneRunDebugUI.cs` | Mostram causa de limite de velocidade, cenário de stamina e estado do rastejo rápido | Os três `OnGUI` ficam vivos o tempo todo, mesmo desligados | ♻️ Uma tela só, criada quando a chave de depuração liga. `ProneRunDebugUI` volta só com o C7 |

Fora do escopo: o resto de `StanceManager.cs` e `Plugin.cs` (postura, teclas, mira, Manual Chambering, apoio passivo) é do WeaponHandling.

## 5. Arquitetura proposta

### 5.1 Regras

1. **Patches de raid.** Só dois patches ficam sempre ligados: início (`GameWorld.OnGameStarted`) e fim (`GameWorld.OnDestroy`) da sessão de jogo, que disparam tanto na raid quanto no hideout (D9). Todos os outros ligam no início e desligam no fim, e cada recurso desligado no F12 desliga o próprio patch (modelo `SyncPatches` + `SetPatchActive` do BodyCamera).
2. **Nada por quadro sem motivo.** Sem `Plugin.Update`. O que precisa rodar por quadro (§5.4) vive em patch de raid ou num componente criado no início da raid e destruído no fim.
3. **Reagir a eventos.** Entrada e saída do prone, `HoldBreath`, mudança de peso (`Physical.WeightRelatedValuesUpdated`), mudança da skill Strength.
4. **Filtro por referência** em todo patch de método chamado para todos os jogadores. Nenhum `Traverse`/reflection no caminho quente.
5. **Orçamento medido** (D6): cronômetro de depuração em cada patch quente, ligado por chave, com média e pico na tela de depuração.
6. **Independente do WeaponHandling e em harmonia com o BodyCamera**: o Mobility não muda nada que o BodyCamera muda (câmera, movimento da arma, `WeaponFlipSpeed`).
7. **Dependência passiva entre mods** (princípio do Guilherme, 2026-12-14; alcance revisto pela D10): o Mobility funciona sem o WeaponHandling e sem qualquer outro mod TRL; quando houver ligação, é dependência fraca no BepInEx e uma classe de ligação tocada só depois de conferir que o outro plugin carregou, sem reflection. **Entre jogadores a regra não vale mais**: o Mobility é obrigatório para todos na raid (D10).
8. **Tudo opcional por jogador** (mesmo princípio): cada chave do F12 vale só para o próprio personagem; quem desliga continua vendo os amigos usarem a mecânica, e a config de um jogador nunca decide o personagem de outro. Há uma chave geral "Enable Mod (Global)" acima das chaves de cada mecânica (D12): desligada, nenhuma mecânica age no próprio personagem, mas o que serve para ver os outros (como receber o pacote do rastejar rápido) continua ligado.
9. **Guardar o que já buscou** (D6): referência ao jogador, componentes e valores de config ficam guardados no início da raid ou quando mudam; nenhuma busca repetida a cada quadro.
10. **Valores essenciais de uma fonte trocável** (D13): toda mecânica lê os valores e curvas de que depende de um único lugar do mod, preenchido hoje por padrões no próprio cliente e, depois do item 010, pela resposta da parte de servidor. Nenhuma mecânica embute esses valores no próprio código. As chaves do F12 de cada mecânica guardam só o ajuste do jogador (deslocamento ou multiplicador sobre a base) e as chaves de ligar e desligar; o valor final = base do servidor + ajuste do jogador, dentro do mínimo e do máximo enviados pelo servidor (D13).
11. **Log de depuração por item** (Guilherme, 2026-12-14 22:12: "para que o log mostre referente a cada parte construída, a cada item [...] quando alguma coisa quebrar, eu sei de onde veio"; mesmo desenho do TRL-Handling, §5.1 item 9 do documento dele). Regra para todo item, a partir da base:
    - toda linha de log do mod leva o item que a escreveu: `[TRL-Mobility][M-NNN]` (cliente e parte de servidor); a base é o M-001 e os valores do servidor, o M-010;
    - cada item tem uma chave própria no F12, seção `9. Debug` (avançada), `Debug Log M-NNN (<nome curto>)`, desligada por padrão; a chave `Debug Log (All)` liga todas;
    - erros, avisos, início e fim de sessão e cada liga/desliga de recurso saem sempre, com o ID; as linhas de depuração só com a chave;
    - desligada, o custo é ler um booleano guardado (`ItemLog.On`, atualizado pelo F12), e a mensagem nem é montada; nada a cada quadro sem limite (no item 008, por exemplo, a linha sai só quando o bloqueio muda de estado);
    - **um arquivo só, com prefixo, em vez de um arquivo por item.** Motivo (o mesmo do TRL-Handling): o prefixo basta para filtrar com um comando do PowerShell (roteiro em `docs/02-teste-em-jogo.md`), e o arquivo único do BepInEx mantém a ordem real entre os itens, que mostra qual parte disparou a outra quando algo quebra. Arquivo por item exigiria escrita própria em disco, com risco de perder as últimas linhas num fechamento forçado do jogo, e separaria eventos que precisam ser lidos juntos.
    - Implementação: `Core/ItemLog.cs` (0.5.0). Todo item novo cria o próprio log com `ItemLog.For("M-NNN", "<nome>")`.

### 5.1.1 Limite do FIKA para pacotes próprios

Um pacote de tipo que o receptor não registrou lança `ParseException` (`references/fika-plugin/Fika.Core/Networking/LiteNetLib/Utils/NetPacketProcessor.cs:84-89`), e o host lê todo pacote, inclusive os que só repassa aos outros (`references/fika-plugin/Fika.Core/Networking/FikaServer.cs:929-941`). Conferi as duas linhas no código; não conferi o que acontece com a sessão depois da exceção. Consequência: o pacote do rastejar rápido (C7) quebra a regra 7 se algum jogador ou o headless não tiver o Mobility.

Decisão para o item 005 (D4, revisão final): **rastejar rápido com pacote próprio**. Com a D10 todos na raid têm o Mobility, então o pacote não lança erro em ninguém e as pernas aparecem certas para todos. A versão sem pacote (pernas aceleradas localmente por quem vê) fica registrada como alternativa caso a D10 seja revertida.

### 5.2 Patches previstos

| Alvo do jogo | Tipo | Usado por | Frequência estimada |
|---|---|---|---|
| `GameWorld.OnGameStarted` / `GameWorld.OnDestroy` | Postfix | ciclo de raid | 1 vez por raid |
| `MovementContext.MaxSpeed` (getter) | Postfix | C3, C6 | várias vezes por quadro por jogador → filtro por referência na 1ª linha |
| `MovementContext.SprintSpeed` (getter) | Postfix | C3 | idem |
| `RunStateClass.EnableSprint`, `SprintStateClass.EnableSprint` | Prefix/Postfix | C6 | ao apertar/soltar correr |
| `MovementState.ApplyMotion` | Prefix | C8 | todo quadro por jogador → filtro por referência |
| `PlayerPhysicalClass.HoldBreath` | Postfix | C10, C11, C12 | ao prender/soltar |
| `Player.ToggleSprint`, `Player.EnableSprint`, `ProneMoveStateClass.ManualAnimatorMoveUpdate`, `ProneMoveStateClass.Exit` | Prefix/Postfix | C7 | ao apertar correr; todo quadro só rastejando |
| ⚠️ `MovementContext.Inertia` (getter) | Postfix | C5 | ao entrar em estados de movimento |

### 5.3 Inércia só no corpo (C5)

Quem lê a inércia no jogo:

| Leitor | Onde | É corpo? |
|---|---|---|
| `SprintAcceleration`, `PreSprintAcceleration`, `MoveSideInertia`, `MoveDiagonalInertia`, curva global `MovementAccelerationRange` | `PlayerPhysicalClass.OnWeightUpdated` (linhas 956-966) | sim |
| `WalkInertia`, `SprintBrakeInertia`, `TiltInertia` | `MovementContext.WeightRelatedValuesUpdated` (`MovementContext.cs:1940-1942`) | sim |
| `WeaponFlipSpeed` | idem, linha 1937, lê `_player.Physical.Inertia` direto | **não, é a arma** |
| tempos de diagonal, aceleração em prone, tempo sem comando, pulo, `Single_0`, `Single_2` | `RunStateClass.cs:179-302`, `JumpLandingStateClass.cs:35`, `MovementContext.cs:760-764`, lidos pelo getter `MovementContext.Inertia` | sim |
| curva de velocidade de corrida ao virar | `MovementContext.SprintAcceleration` (`MovementContext.cs:2548`), lê `_player.Physical.Inertia` direto | sim, mas **escapa do getter** |

Proposta: **não mexer em `Physical.Inertia`** (assim `WeaponFlipSpeed` fica intocado) e:
1. postfix em `PlayerPhysicalClass.OnWeightUpdated` (o alvo certo) recalcula os valores do corpo da linha 1 com a inércia ajustada;
2. postfix em `MovementContext.WeightRelatedValuesUpdated` recalcula os da linha 2;
3. postfix no getter `MovementContext.Inertia` devolve a inércia ajustada aos leitores da linha 4;
4. a linha 5 precisa de tratamento próprio ou fica vanilla (decidir na spec técnica).

Ajuste sem saturar: `ajustada = Lerp(nativa, 1, força)`, com força de 0 a 1 no F12 (0 = vanilla), em vez de multiplicar.

⚠️ Riscos a provar numa prova de conceito antes da spec técnica: (a) o getter `MovementContext.Inertia` é uma linha só e o compilador do Mono pode embuti-lo em quem chama, caso em que o patch não pega; (b) a curva `MovementAccelerationRange` é **global** e o jogo a regrava a cada `OnWeightUpdated` de qualquer jogador; (c) no FIKA com "Use Inertia" desligado, o jogador usa `NoInertiaMovementContext` (`references/fika-plugin/Fika.Core/Main/Players/FikaPlayer.cs:739-746`) e a inércia do Mobility deve se desligar.

### 5.4 O que roda a cada quadro

O Mobility não tem rotina própria por quadro (nem `Update`). Sobram três casos em que código dele roda a cada quadro, todos porque o próprio jogo chama o método naquele ritmo ou porque há algo visível na tela:

| Caso | Quando roda | Por que não dá para ser por evento | Custo esperado |
|---|---|---|---|
| Postfix no getter `MovementContext.MaxSpeed` (C3, C6) | sempre que o jogo lê a velocidade máxima, várias vezes por quadro por jogador | o valor é calculado na hora pelo jogo; não existe campo guardado para alterar uma vez | uma multiplicação e um teste de flag |
| Prefix em `MovementState.ApplyMotion` (C8) | todo quadro, por jogador | o jogo não avisa quando uma ação de mão começa e termina | um teste "está deitado?" antes de qualquer outra coisa |
| Rastejar rápido (C7) | só enquanto o jogador local rasteja com o boost | a velocidade da animação é aplicada no método que o jogo chama a cada quadro de rastejo; sem rampa, dá para gravar só na borda | perto de zero fora do rastejo |
| Barra de oxigênio (C12) | só enquanto a respiração está presa | desenhar na tela é por quadro enquanto ela aparece | uma barra desenhada |

Todo o resto reage a evento: tecla de correr, entrada e saída do prone, `HoldBreath`, mudança de peso, início e fim da raid. O orçamento da D6 serve para medir esses quatro casos.

### 5.5 Por que a velocidade de inclinar nunca funcionou (D11)

Leitura do código do jogo (`references/eft-decompiled/Assembly-CSharp/EFT/MovementContext.cs`); ⚠️ não testado em jogo.

- O jogo tem dois tipos de inclinação (`Player.LeanType`, `EFT/Player.cs:1578`): **normal**, das teclas Q/E (`Player.method_3`, `Player.cs:25669`), e **lenta**, da inclinação gradual (`Player.SlowLean`, `Player.cs:25687`) e da arma apoiada (`IdleWeaponMountingStateClass.cs:98`).
- `TILT_CHANGING_SPEED`, o valor que o StancesAndMobility multiplica, só é usado no caminho da inclinação **lenta** (`MovementContext.method_14`, linha 2733).
- A inclinação **normal** passa por outro caminho (`MovementContext.method_15`, linhas 2741-2765): a cada quadro a velocidade sobe de `TiltInertia` até um teto (`Single_2`, curva `TiltInertiaMaxSpeed` sobre a inércia do corpo), e o passo é `MaxTiltStep × essa velocidade` (`Single_1`, linha 762; aplicado em `method_16`, linha 2770). `TILT_CHANGING_SPEED` não aparece nesse caminho. Por isso mudar o valor nunca teve efeito em Q/E.

Proposta para o item 009:
- **Velocidade de Q/E**: multiplicar `MovementContext.MaxTiltStep` (padrão 25) do jogador local. É um campo do próprio jogador, que o jogo **nunca regrava** (só aparece na declaração, linha 369, e em duas leituras): basta gravar uma vez no início da sessão de jogo, sem patch e sem nada por quadro. Vale só para o próprio personagem (regra 8); os outros jogadores veem a inclinação pela rede.
- **Aceleração de Q/E** (quanto demora para chegar na velocidade máxima): depende de `TiltInertia`, que vem da inércia do corpo; fica com o item 006.
- **Inclinação lenta**: `TILT_CHANGING_SPEED` continua valendo para ela; como é configuração global do jogo, decidir na spec se o Mobility ainda mexe nisso.
- Observação: o aumento de `TiltInertia` é somado **por quadro**, não por tempo, então com FPS alto o lean acelera mais rápido. Comportamento do jogo, não do mod.

## 6. Relação com o TRL-WeaponHandling

Com D1 e D7, **o Mobility não lê nada do WeaponHandling**: postura, stamina de braço e limite de velocidade por postura ficam todos lá. O Mobility funciona igual com ou sem ele, e não há contrato entre os dois.

Pontos de convivência a respeitar:
- **Limites de velocidade se combinam sozinhos.** O jogo guarda os limites num dicionário por causa e aplica o menor (`MovementContext.SpeedLimits`). O limite por postura do WeaponHandling é calculado sobre `MaxSpeed`, que já inclui o multiplicador de andar do Mobility; os dois efeitos se somam sem um saber do outro.
- **Prender a respiração tem dois donos.** O dreno de braço é do WeaponHandling; oxigênio, áudio e barra são do Mobility. Os dois reagem ao mesmo `PlayerPhysicalClass.HoldBreath` do jogo, sem conversar.
- **Bloqueio da roda do mouse com o modificador de postura** (`PlayerChangeSpeedPatch`) é do WeaponHandling.

## 7. Troca por partes (StancesAndMobility instalado junto)

| Parte | Como desligar no StancesAndMobility | Precisa alterar o StancesAndMobility? |
|---|---|---|
| C1 stamina de braço (WeaponHandling) | não existe chave; multiplicadores em 1,0 congelam a stamina | **sim**: chave nova que desliga o `StaminaController` e os dois patches de bloqueio |
| C2 limite por postura (WeaponHandling) | `Stance N Modifies Movement Speed` = false nas 4 posturas | não |
| C3 andar/correr | multiplicadores em 1,0 | não |
| C5 inércia | já não age no jogador local; deixar 1,0 | não |
| C6/C7 correr agachado, rastejar rápido | `Enable Crouch Run` / `Enable Prone Run` = false | não (os postfixes continuam rodando, com custo) |
| C8 bloqueio em prone | **não existe chave**: a trava antiga vale sempre enquanto o StancesAndMobility estiver instalado. Quem usa os dois mods juntos fica com ela ativa, mesmo desligando a do Mobility (`Block Movement While Hands Busy`) | não: decisão do Guilherme, 2026-12-14 22:34 ("se no mod novo já vai ter, não precisa mexer com o StancesAndMobility, deixa ele quietinho") |
| C9 agachar/inclinar | multiplicadores em 1,0 nos dois mods, ou só em um | não |
| C10–C12 respiração | `Oxygen Drain / sec` = 0, `Enable Custom Breath Audio` = false, `Enable Oxygen UI Bar` = false | não |

## 8. Itens de backlog propostos para o TRL-Mobility

| Ordem | Item | Conteúdo | Depende de |
|---|---|---|---|
| 001 | Esqueleto | Identidade TRL (skill `trl-mod-publishing`), ciclo de raid, patches de raid, filtro por referência, tela de depuração única com cronômetro | — |
| 002 | Medir velocidade de bots e jogador | Tela de depuração mostra velocidade real (m/s) e `MaxSpeed`/`SprintSpeed` do jogador e do bot mais próximo; medir solo e FIKA, com e sem o StancesAndMobility, e conferir a lista de mods do headless. Responde à D5 antes de portar o C3 | 001 |
| 003 | Velocidade | C3 (multiplicadores de andar e correr) refeito pelo resultado do 002 | 002, 010 |
| 004 | Correr agachado | C6 | 003 |
| 005 | Rastejar rápido | C7 com pacote próprio (D4, D10) | 003, 004 |
| 006 | Inércia só no corpo | Prova de conceito §5.3, depois C5 | 001, 010 |
| 007 | Prender a respiração | C10, C11, C12 com a barra no HUD nativo (D8; conferir com o `BodyCamBreath`) | 001, 010 |
| 008 | Mão ocupada em prone | C8 | 001, 010 |
| 009 | Agachar e inclinar | C9; velocidade de inclinar Q/E pelo §5.5 | 001, 010 |
| 010 | Parte de servidor | Parte de servidor SPT própria que guarda e envia ao cliente curvas, valores-base, valores de fábrica e o mínimo e máximo de cada ajuste; sem resposta, o mod fica desligado. O jogador ajusta no F12 por deslocamento ou multiplicador sobre a base; ligar e desligar não depende do servidor (D13). Entra logo depois do 001 | 001 |

**Ordem de construção** (escolhida pelo Claude em 2026-12-14 22:20, a pedido do Guilherme, que deixou a escolha técnica e quer testar tudo no fim): 001 → 010 → 009 → 008 → 002 → 003 → 004 → 005 → 006 → 007. Motivos: **009** primeiro porque é o menor, a causa já está achada (§5.5) e é a primeira mecânica a usar o caminho completo (valor do servidor + ajuste do F12), o que valida a base e o 010 com pouco risco; **008** em seguida, pequeno e isolado (porta o C8); **002 → 003 → 004 → 005** formam a fila da velocidade: o 002 só mede e decide como o 003 é feito, e o 004 e o 005 dependem do 003; **006** (inércia) depois da velocidade, porque a inércia muda a aceleração e a velocidade, e é o de maior risco (começa por prova de conceito); **007** por último, porque depende de conferir se a barra de oxigênio cabe no HUD nativo e não bloqueia nada. O 002 fica depois do 010 (pergunta ao Guilherme sobre andarem juntos sem resposta; como tudo é construído um por vez, a ordem resolve). Escolhas que mudam o comportamento do jogo voltam ao Guilherme antes de codar.

O StancesAndMobility não é alterado por este backlog (Guilherme, 2026-12-14 22:34: "deixa ele quietinho"). A chave do C8, autorizada às 22:33 e cancelada às 22:34, foi desfeita. A do C1 continua com o H-025 do TRL-Handling.

## 9. Requisito futuro: bônus por mecânica difícil (não implementar agora)

O TRL-Mobility segue o padrão do repositório [docs/technical/trl-mechanic-usage-registry.md](../../../docs/technical/trl-mechanic-usage-registry.md) (decisões do Guilherme de 14/12/2026: registro por mecânica, guardado na parte de servidor, formato único para todos os mods TRL, bônus proporcional ao tempo com mínimo, e a pergunta "entra no bônus?" em cada mecânica).

No TRL-Mobility:
- **Ponto único de mudança:** `Feature.SetActive` (`modded/Client/Core/Feature.cs`), por onde passa todo liga/desliga de recurso, seja qual for a causa. O aviso ao servidor entra ali; a rota nova, no `EssentialsRouter` da parte de servidor (item 010).
- **Pergunta por mecânica:** registrada na spec funcional de cada item, na seção "Bônus". Uma mecânica do Mobility pode ter mais de uma chave de ligar (o 009 tem agachar e inclinar no mesmo recurso); nesse caso, cada chave que entrar no bônus vira um `mechanics[].id` próprio, e o aviso sai também quando a chave muda.
- Nada implementado.

## Histórico de Alterações

| Data | Autor | Alteração |
|---|---|---|
| 2026-12-14 | Claude | Criação: inventário, achados, arquitetura, contrato de postura e itens propostos |
| 2026-12-14 | Claude | Ordem de construção dos itens com motivos |
| 2026-12-14 | Claude | D13: item 010 logo depois do 001 e antes das mecânicas; dependências do §8 ajustadas |
| 2026-12-14 | Claude | D13: configuração do jogador (ajuste local sobre a base do servidor, limites do servidor); regra 10 ajustada |
| 2026-12-14 | Claude | D13: parte de servidor própria com os valores essenciais; regra 10; item 010 |
| 2026-12-14 | Claude | D10: obrigatoriedade pela lista `required`/`optional` do servidor FIKA, com os outros mods do grupo em `optional` |
| 2026-12-14 | Claude | D12: chave geral renomeada para "Enable Mod (Global)" |
| 2026-12-14 | Claude | D12: chave geral "TRL-Mobility ligado"; regra 8 ajustada |
| 2026-12-14 | Claude | D10 (mod obrigatório para todos), regra 7 restrita a mods, D4 revisão final com pacote próprio, D11 e §5.5 (causa do lean) |
| 2026-12-14 | Claude | D9: o mod funciona na raid e no hideout; regra 1 e D6 ajustadas |
| 2026-12-14 | Claude | D6 aprovada com as regras 1 e 9; D8 (barra de oxigênio no HUD nativo); documento aprovado pelo Guilherme por chamada de voz na sessão BodyCamera: "Pode aprovar o documento" |
| 2026-12-14 | Claude | D4 revista: rastejar rápido sem pacote próprio, com o efeito aceito em quem não tem o mod |
| 2026-12-14 | Claude | Princípios de dependência passiva e opção por jogador (regras 7 e 8); limite do FIKA para pacotes próprios e proposta de rastejar rápido sem pacote |
| 2026-12-14 | Claude | Respostas D2 e D7: o Mobility deixa de ler o WeaponHandling; seção 6 reescrita; item de fonte de postura removido |
| 2026-12-14 | Claude | Respostas D1, D3, D4, D5 do Guilherme; achados 5 e 6 (corrida e bots); item de medição; stamina de braço passa ao WeaponHandling |
| 2026-12-14 | Claude | Regra 11 (log por item, M-NNN) e §9 requisito futuro do bônus |
| 2026-12-14 | Claude | §9 passa a apontar para o padrão `docs/technical/trl-mechanic-usage-registry.md` |
| 2026-12-14 | Claude | §7: chave do C8 no StancesAndMobility 2.30.0 |
| 2026-12-14 | Claude | §7: chave do C8 no StancesAndMobility cancelada (22:34) e desfeita; trava antiga continua sem chave |
| 2026-12-14 | Claude | Achados 1 e 3: percepção do Guilherme (personagem mais lento, bots normais), divergência para os bots e medição 002-6 a 002-10 |
