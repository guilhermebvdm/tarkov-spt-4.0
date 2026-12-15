# Teste em jogo — lista única

> **Data:** 2026-12-14<br>
> **Status:** 🟢 Vivo<br>
> **Responsáveis:** Guilherme, Claude<br>
> **Referências:** [01-reanalise-corpo-stancesandmobility.md](./01-reanalise-corpo-stancesandmobility.md)<br>

---

Tudo o que foi construído e ainda não foi testado em jogo, item por item, para o teste final. O Guilherme decidiu testar só quando o mod estiver basicamente pronto (2026-12-14 22:12). Cada item acrescenta aqui o próprio roteiro quando é compilado; o roteiro detalhado fica no as-built de cada item.

Todas as velocidades e a inércia são **valores provisórios**: o Guilherme testa e decide se ficam (2026-12-14 23:44).

## Ordem

| Grupo | O que precisa | Linhas |
|---|---|---|
| 1 | Sozinho, na montagem principal | 51 |
| 2 | Sozinho, mudando a montagem | 12 |
| 3 | Outro jogador ou o headless | 10 |

O número da linha (006-1) é o item do backlog e não muda de lugar: é ele que aparece nos as-builts.

## Preparação

1. Instalar `builds/client/TRL-Mobility.dll` em `BepInEx/plugins/TRL-Mobility/` e `builds/server/TRL-Mobility.Server.dll` em `SPT/user/mods/TRL-Mobility-Server/`. Reiniciar o servidor e o jogo. Se existir `BepInEx/config/com.trl.mobility.cfg` de uma versão anterior, apagar antes: ele guarda os padrões antigos.
2. No F12, marcar "Advanced settings" e ligar `Debug Log (All)` (seção `9. Debug`); para olhar um item só, ligar a chave `Debug Log M-NNN (...)` dele.
3. Deixar o StancesAndMobility no estado que a linha pede:

| Estado | O que é |
|---|---|
| **Fora** | Pasta `BepInEx/plugins/TRL-StancesAndMobility/` fora do jogo |
| **Neutro** | Instalado, com as partes do corpo sem efeito: `Walk Speed Multiplier`, `Sprint Speed Multiplier`, `Inertia Multiplier`, `Crouch Speed Multiplier` e `Lean Speed Multiplier` em 1,0; `Stance 0`, `1`, `2` e `3 Modifies Movement Speed` desligadas; `Enable Crouch Run`, `Enable Prone Run`, `Enable Custom Breath Audio` e `Enable Oxygen UI Bar` desligadas; `Oxygen Drain / sec` em 0 |
| **Tanto faz** | Não interfere na linha |

4. Só para o grupo 3: `com.trl.mobility` em `client.mods.required` do servidor FIKA e os outros mods de cliente do grupo em `client.mods.optional`, todos (anfitrião, headless e amigos) com a mesma DLL.

## Como ler o log de cada item

O log do jogo fica em `BepInEx/LogOutput.log`, na pasta do jogo. Cada linha do mod começa com `[TRL-Mobility][M-NNN]`, onde M-NNN é o item do backlog. Para ver só um item (troque `M-009` pelo item):

```powershell
Select-String -Path "BepInEx\LogOutput.log" -Pattern "\[M-009\]"
```

Para ver todos os itens do mod em ordem, troque o padrão por `\[TRL-Mobility\]`. Erros e avisos aparecem sempre; as linhas de depuração só com a chave do item ou `Debug Log (All)`. A parte de servidor escreve no log do servidor SPT (`SPT/user/logs/`), com o mesmo prefixo `[TRL-Mobility][M-010]`. Itens: M-001 base, M-002 medir velocidade, M-003 andar e correr, M-004 correr agachado, M-005 rastejar rápido, M-006 inércia, M-007 respiração, M-008 mão ocupada em prone, M-009 agachar e inclinar, M-010 valores do servidor.

## 1. Sozinho, montagem principal (51 linhas)

### Instalação e padrões

| # | StancesAndMobility | O que fazer | O que conferir |
|---|---|---|---|
| 010-1 | Tanto faz | Subir o servidor SPT com a parte de servidor | Log do servidor: `TRL-Mobility-Server 0.12.4 ready at /trl/mobility/essentials` (pode sair só na primeira requisição) |
| 010-2 | Tanto faz | Abrir o jogo | Log do cliente: `Essential values loaded from server 0.12.4 (14 values, 1 curves)` |
| 001-1 | Fora | Abrir o jogo | F12 mostra a versão do mod, `Enable Mod (Global)` ligada, `Debug Overlay` desligada; `com.trl.mobility.cfg` criado |
| 003-8 | Fora ou neutro | Primeira raid com o mod, sem mexer no F12 | `Walk & Sprint Speed`, `Bots Too` (seção 4), `Crouch Run`, `Prone Run` e `Body Inertia` já ligadas; `Bots Too` da inércia desligada |

### ⭐ Inércia do corpo (006): sensação nova

Nunca agiu no personagem do Guilherme e agora vem **ligada**, leve. Testar com a chave `Body Inertia` ligada e desligada e dizer se gostou do peso do corpo.

| # | StancesAndMobility | O que fazer | O que conferir |
|---|---|---|---|
| 006-1 | Fora ou neutro | Com a chave ligada: arrancar, frear, trocar de direção, pular, inclinar | Corpo um pouco mais pesado que com a chave desligada; com `Debug Log M-006`, `inertia X -> Y` |
| 006-7 | Fora ou neutro | Gravar a tela: arrancada da corrida com 20, 28 e 40 kg, chave ligada e desligada (`Walk & Sprint Speed` desligada nas duas) | Pelo cálculo, cerca de 0,3 s a mais com a chave ligada (20 kg: 1,2 → 1,5 s; 28 kg: 1,3 → 1,5 s; 40 kg: 1,3 → 1,6 s) |
| 006-2 | Fora ou neutro | Virar a arma rápido para os lados, com a chave ligada e desligada | Igual nos dois |
| 006-3 | Fora ou neutro | Desligar no meio da raid; trocar mochila pesada por leve | Volta na hora; o peso novo muda a inércia |
| 006-4 | Fora ou neutro | `Inertia Strength Adjust` em 0,7 (força 1) | Bem pesado, mas a corrida chega à velocidade máxima |
| 006-6 | Fora ou neutro | Com a chave ligada, morrer e terminar a raid | Nenhuma linha `inertia recompute` no log |

### Andar e correr (003)

Ligar `Debug Overlay` e `Speed Readout`. Os 80% foram construídos pela leitura do código; estas linhas conferem a leitura.

| # | StancesAndMobility | O que fazer | O que conferir |
|---|---|---|---|
| 003-1 | Fora ou neutro | Raid solo com menos de 35 kg, sem colete que reduza a velocidade: andar em linha reta com `Walk & Sprint Speed` desligada e depois ligada | Pico de Me andando ligado ≈ 80% do desligado |
| 003-2 | Fora ou neutro | O mesmo correndo | Pico de Me correndo ligado ≈ 80% do desligado. Se não mudar, a leitura do código estava errada: avisar |
| 003-3 | Fora ou neutro | `Walk Speed Adjust` e `Sprint Speed Adjust` em 0,5 e 1,25, no meio da raid | Velocidades mudam na hora; em 1,25, iguais ao jogo; com `Debug Log M-003`, linha com os multiplicadores finais |
| 003-6 | Fora ou neutro | **Peso nativo.** `Body Inertia` desligada. Medir andar e correr com 20 kg e com 50 kg (anotar o peso exato), primeiro com `Walk & Sprint Speed` desligada, depois ligada: oito números | Dividir a velocidade com 50 kg pela de 20 kg: o resultado precisa ser igual com a chave ligada e desligada, no andar e no correr. Pelo cálculo com força 0: andar ≈ 0,67, correr ≈ 0,84 |
| 003-9 | Fora ou neutro | Andar mirando, chave ligada e desligada | Mesma velocidade nos dois: mirando, vale o limite fixo do jogo. Dizer se quer mais devagar também ali |
| 003-4 | Fora ou neutro | `Bots Too` ligada e desligada, perto de um bot correndo | Ligada, pico do bot correndo ≈ 80% do desligado; anotar os dois picos (se igual: avisar) |
| 003-11 | Fora ou neutro | Correr, pular correndo e continuar correndo, chave ligada e desligada | A perda de velocidade depois do pulo é parecida nos dois; com a chave ligada, o personagem não quase para |

### Agachar, deitar e inclinar (009)

| # | StancesAndMobility | O que fazer | O que conferir |
|---|---|---|---|
| 009-1 | Fora ou neutro | Raid solo: agachar, levantar e deitar com `Faster Crouch & Prone` ligada e depois desligada | Ligada, a troca é mais rápida (base ×1,5); log `[M-009] Own character: crouch/prone x1.50, lean x1.00` |
| 009-2 | Fora ou neutro | Q/E com `Lean Speed Adjust` em 1, depois 2 e 5, no meio da raid | Em 1, igual ao jogo; em 2 e 5, a inclinação chega ao fim mais rápido, na hora, sem sair da raid |
| 009-3 | Fora ou neutro | `Crouch & Prone Speed Adjust` em 0,25 e 4 | Mais lento e mais rápido; com `Debug Log M-009`, a linha com o multiplicador final (limitado pelo servidor a ×1 a ×5) |
| 009-4 | Fora ou neutro | Raid solo com `Bots Too (Host/Headless)` ligada, perto de um bot que agacha ou deita | Log `[M-009] Bots simulated here: N`; o bot troca de postura mais rápido. Desligar no meio da raid: log `Off: Crouch & Lean Speed (Bots)` e o bot volta ao normal |
| 009-8 | Fora ou neutro | Raid solo com `Bots Too` ligada: esperar bots nascerem depois do início | Com `Debug Log M-009`, uma linha `Bot ... gets the speeds.` para cada bot novo |
| 009-7 | Fora ou neutro | Sair da raid e entrar em outra | Log `Off:` dos dois recursos no fim; na raid seguinte, `On:` de novo |

### Mão ocupada em prone (008)

| # | StancesAndMobility | O que fazer | O que conferir |
|---|---|---|---|
| 008-1 | Fora (a trava de prone dele esconde o resultado) | Deitado, checar o carregador e apertar W | Não sai do lugar até a animação terminar; depois rasteja |
| 008-2 | Fora ou neutro | Agachado e em pé, checar o carregador e andar | Anda (vanilla) |
| 008-3 | Fora (a mesma trava, que não tem chave) | Desligar `Block Movement While Hands Busy` (e depois a chave geral) no meio da raid e repetir o 008-1 | Rasteja durante a ação (vanilla) |

### Respiração e oxigênio (007)

| # | StancesAndMobility | O que fazer | O que conferir |
|---|---|---|---|
| 007-1 | Fora ou neutro | Mirar e prender a respiração até o fim | O oxigênio cai mais rápido que com `Oxygen Drain` desligada; acabando, solta sozinho |
| 007-2 | Fora ou neutro | Soltar e esperar | O oxigênio recupera na velocidade normal |
| 007-3 | Fora ou neutro | Ouvir (com o BodyCamera ligado) | Inspirar, batimento, expirar; nada em dobro; no fim do oxigênio, o batimento para |
| 007-4 | Fora ou neutro | `Oxygen Bar` ligada; prender a respiração em duas resoluções | Barra logo abaixo da stamina de corrida, alinhada; some ao soltar. **Mandar o log**: a linha `Oxygen bar: copy of ...` diz qual objeto foi copiado |
| 007-8 | Fora ou neutro | `Oxygen Bar` ligada, stamina do jogo em "Autohide": mirar parado por 5 s e só então prender a respiração | A barra aparece, mesmo com a de stamina apagada |
| 007-5 | Fora ou neutro | Morrer com a respiração presa | Batimento e barra param na morte, sem som de expirar |
| 007-6 | Fora ou neutro | Desligar `Enable Mod (Global)` com a respiração presa | Gasto, som e barra param |
| 007-7 | Fora ou neutro | Entrar no hideout, sair e entrar numa raid sem fechar o jogo | Os três sons tocam na raid |

### Correr agachado (004)

`Crouch Run` já vem ligada.

| # | StancesAndMobility | O que fazer | O que conferir |
|---|---|---|---|
| 004-1 | Fora ou neutro | Agachado, segurar correr + W | Continua agachado, mais rápido (Speed Readout ≈ ×1,25 do andar agachado, também com `Walk & Sprint Speed` ligada), braços abaixados; soltar volta ao normal; com `Debug Log M-004`, `Crouch run started/stopped` |
| 004-2 | Fora ou neutro | Quase em pé (postura acima da metade), segurar correr | Levanta e corre normal |
| 004-3 | Fora ou neutro | Mirando parado, segurar correr (prender a respiração) | Não acelera nem gasta stamina extra |
| 004-4 | Fora ou neutro | Correr agachado → levantar correndo → soltar → tentar agachar andando | Agacha normal; não volta a correr em pé sozinho |
| 004-5 | Fora ou neutro | `Crouch Run Stamina Surcharge` em 10 e desligar `Crouch Run` no meio de uma corrida agachada | Stamina cai mais rápido; ao desligar, braços e gasto voltam ao normal na hora |
| 004-6 | Fora ou neutro | Correndo agachado, andar de lado; e trocar de colete no meio da raid com `Walk & Sprint Speed` ligada | De lado, a aceleração para; com colete, o andar fica ≈ 80% do andar sem o mod com o mesmo colete, também depois de correr agachado |

### Rastejar rápido (005)

`Prone Run` já vem ligada.

| # | StancesAndMobility | O que fazer | O que conferir |
|---|---|---|---|
| 005-1 | Fora ou neutro | Deitado, segurar correr + W | Rasteja mais rápido (Speed Readout ≈ ×1,25), stamina caindo; com `Debug Log M-005`, `Prone run started/stopped` |
| 005-2 | Fora ou neutro | Rastejar rápido até a stamina ficar vermelha | Volta ao rastejo normal; recuperada, acelera de novo |
| 005-3 | Fora ou neutro | Rastejar rápido, parar, levantar, recarregar e mirar | Nada fica acelerado nem em câmera lenta |
| 005-4 | Fora ou neutro | Rodinha do mouse para baixo deitado (chave ligada), rastejar, levantar | Rastejo lento; em pé, ritmo normal |
| 005-7 | Fora ou neutro | Correr em pé (modo alternar), deitar e rastejar sem apertar nada | Rastejo normal; acelera só ao apertar correr deitado |

### Funcionamento interno (001, 002, 010)

Usa as chaves `Dev Test`, sem efeito no jogo.

| # | StancesAndMobility | O que fazer | O que conferir |
|---|---|---|---|
| 001-2 | Tanto faz | Ligar `Dev Test Feature`; menu → hideout → menu → raid (sair) → raid (morrer) → hideout → raid | Log: `Session N (...) started`, `On: Dev Test Feature`, `Session N ended (...)`, `0 features on` em cada troca |
| 001-3 | Tanto faz | No meio da raid, desligar e religar `Enable Mod (Global)`, `Dev Test Feature` e `Debug Overlay` | Linhas `[M-001] Enable Mod (Global) OFF/ON`, `[M-001] On/Off: Dev Test Feature` e, com `Debug Log M-001`, `Debug overlay created/removed` e o motivo de cada recurso desligado; total da tela abaixo de 0,05 ms |
| 001-4 | Tanto faz | Ligar `Dev Test Feature Fails` e entrar numa raid | Um único aviso `failed to turn on`; a tela de depuração liga normalmente |
| 010-3 | Tanto faz | `Dev Test Feature` ligado, entrar numa raid | Log: `Dev test: devtest.sample = 1 (base 1, Multiplier), devtest.curve has 2 points` |
| 002-4 | Tanto faz | Desligar `Speed Readout` | Linhas somem do overlay e do log |
| 002-5 | Tanto faz | Sair da raid e entrar em outra | Picos começam do zero |

## 2. Sozinho, com uma montagem especial (12 linhas)

### De onde vem a lentidão do mod antigo (002)

**Desligar `Enable Mod (Global)` do Mobility em todas as linhas deste bloco**, senão as mecânicas dele misturam os números. Ligar `Debug Overlay` e `Speed Readout`: a leitura funciona com a chave geral desligada.

Origem: o Guilherme disse em 2026-12-14 23:26 que sentia o próprio personagem mais lento e os bots normais, jogando com o StancesAndMobility e a inércia em 3,0. As linhas 002-6 a 002-10 separam três coisas: velocidade máxima, arrancada (inércia) e velocidade do bot. Este bloco só explica o mod antigo; pode ficar por último.

Nas linhas 002-6 a 002-10: raid solo, mesmo mapa, mesmo trecho plano e reto, mesmo equipamento (mesmo peso), mesma postura da arma (a de número 0, salvo quando a linha disser outra), velocidade de andar no máximo pela rodinha. Anotar:

- **Velocidade máxima:** velocidade do Me andando, e depois correndo, com o número já estável.
- **Arrancada:** gravar a tela. Contar no vídeo o tempo entre o personagem começar a andar e chegar à velocidade estável, e o tempo para parar ao soltar a tecla. Três tentativas cada. A leitura do overlay muda só a cada 0,25 s, então ela sozinha não mostra diferença pequena.
- **Bot mais próximo:** nas linhas `speed` do log, a velocidade dele com `sprint off` (andando) e com `sprint on` (correndo), em separado. O pico do overlay mistura as duas.

Como ler: velocidade máxima menor com arrancada igual é limite de velocidade, não inércia. Arrancada mais longa com velocidade máxima igual é inércia.

| # | StancesAndMobility | O que fazer | O que conferir |
|---|---|---|---|
| 002-1 | Fora | Andar e correr em linha reta; ficar perto de um bot que corre | Anotar picos de Me andando e correndo, e o pico do bot correndo |
| 002-2 | Instalado, como ele joga | Repetir o 002-1 com o StancesAndMobility como ele joga | Anotar os mesmos números; se o bot corre igual, o multiplicador de corrida do mod antigo não chega a ele |
| 002-6 | Fora | Medir (ver acima) | Referência: o jogo normal |
| 002-7 | Instalado: `Walk Speed Multiplier` 0,9, `Sprint Speed Multiplier` 0,8, `Inertia Multiplier` 3, `Stance N Modifies Movement Speed` como ele joga | Medir | A soma de tudo |
| 002-8 | Instalado: os três multiplicadores em 1,0; `Stance N Modifies Movement Speed` ligada | Medir nas posturas 0, 1 e 2 | Quanto da lentidão vem da postura. Os bots devem ficar iguais à 002-6 |
| 002-9 | Instalado: `Walk Speed Multiplier` 0,9, os outros dois em 1,0; `Stance N Modifies Movement Speed` desligada nas quatro | Medir | Se o ×0,9 chega ao Me e ao bot |
| 002-10 | Instalado: `Inertia Multiplier` 3, os outros dois em 1,0; `Stance N Modifies Movement Speed` desligada nas quatro | Medir | Se a arrancada muda. Pela leitura do código, deve ficar igual à 002-6; se mudar, o achado 1 da reanálise está errado |

### Outras montagens

| # | StancesAndMobility | O que fazer | O que conferir |
|---|---|---|---|
| 008-5 | Instalado, neutro | Desligar `Block Movement While Hands Busy` (Mobility) e repetir o 008-1 | O bloqueio continua (é a trava do StancesAndMobility, que não tem chave); sem erro no log |
| 003-7 | Fora, ou neutro com as posturas pelo TRL-Handling | Com um TRL-Handling que já tenha o limite por postura (H-026), andar com menos de 35 kg em cada postura | Em relação ao jogo normal: 72% na Stance 0, 76% na Stance 1, 80% nas Stances 2 e 3 |
| 006-5 | Tanto faz | FIKA com "Use Inertia" desligado na configuração do servidor do FIKA; raid como anfitrião, sozinho | Nada muda; o log diz que a inércia do FIKA está desligada |
| 010-4 | Tanto faz | Tirar a parte de servidor, reiniciar servidor e jogo, entrar em duas raids | Um único aviso `... TRL-Mobility-Server is not installed ...` e nenhum pedido novo nas raids; `Dev Test Feature` não liga; `Debug Overlay` liga e mostra `Server values: no answer: ...` |
| 005-6 | Tanto faz | Raid solo sem FIKA instalado (se possível) | O mod carrega e o rastejo rápido funciona; nenhum erro de FIKA no log |

## 3. Com outro jogador ou com o headless (10 linhas)

### Uma raid cobre várias linhas

Usar a mesma raid FIKA com headless e um amigo para todas, trocando as chaves no meio.

| # | StancesAndMobility | O que fazer | O que conferir |
|---|---|---|---|
| 010-5 | Tanto faz | Raid FIKA | Host, headless e jogadores registram `Essential values loaded` |
| 003-5 | Fora ou neutro | FIKA com headless e um amigo: cada um com a própria chave; `Bots Too` só no headless | Cada um com a própria velocidade; bots pela escolha do headless |
| 003-10 | Fora ou neutro | Um anda no máximo com `Walk & Sprint Speed` ligada e depois desligada; o outro escuta os passos à mesma distância | Pela leitura do código, com a chave ligada o outro ouve mais baixo. Dizer se incomoda |
| 009-5 | Fora ou neutro | FIKA com headless: `Bots Too` ligada **no headless**; no anfitrião humano, desligada | Os bots usam a escolha do headless (o `.cfg` do headless decide); log do headless com `[M-009] Bots simulated here` |
| 009-6 | Fora ou neutro | FIKA com dois jogadores, um com `Faster Crouch & Prone` ligada e outro desligada | Cada um com a própria velocidade; o outro jogador vê a troca de postura na velocidade normal do jogo dele (conferido em código, ver as-built) |
| 008-4 | Fora, nos dois jogadores | FIKA com dois jogadores, um com a chave ligada e outro desligada | Cada um com o próprio comportamento; o outro vê o personagem parado; sem erro no log |
| 005-5 | Fora ou neutro | FIKA com um amigo: um rasteja rápido, o outro olha | Pernas no ritmo da posição, sem "patinar"; ao parar, ritmo normal. No log de quem olha: `Prone run packet registered` |
| 007-9 | Fora ou neutro | FIKA: morrer com a respiração presa e ficar assistindo aos amigos | Batimento e barra param na morte e não voltam enquanto assiste |
| 001-5 | Tanto faz | Raid FIKA com headless e um jogador com a chave geral desligada | Nenhum erro do TRL-Mobility no log de nenhum lado |
| 002-3 | No headless: uma raid fora, outra instalado | FIKA com headless, perto de um bot correndo; duas raids, com e sem o StancesAndMobility no headless | Anotar o pico do bot; mandar o `LogOutput.log` (linhas `[TRL-Mobility] speed`) |

## Roteiro detalhado de cada item

- 001 Esqueleto: [as-built](../backlog/001-esqueleto-mod/001-esqueleto-mod-05-asbuild.md)
- 002 Medir velocidade: [as-built](../backlog/002-medir-velocidade-bots-jogador/002-medir-velocidade-bots-jogador-05-asbuild.md)
- 003 Andar e correr: [as-built](../backlog/003-multiplicadores-andar-correr/003-multiplicadores-andar-correr-05-asbuild.md)
- 004 Correr agachado: [as-built](../backlog/004-correr-agachado/004-correr-agachado-05-asbuild.md)
- 005 Rastejar rápido: [as-built](../backlog/005-rastejar-rapido/005-rastejar-rapido-05-asbuild.md)
- 006 Inércia só no corpo: [as-built](../backlog/006-inercia-so-corpo/006-inercia-so-corpo-05-asbuild.md)
- 007 Respiração e oxigênio: [as-built](../backlog/007-prender-respiracao-oxigenio/007-prender-respiracao-oxigenio-05-asbuild.md)
- 008 Mão ocupada em prone: [as-built](../backlog/008-mao-ocupada-prone/008-mao-ocupada-prone-05-asbuild.md)
- 009 Agachar e inclinar: [as-built](../backlog/009-agachar-inclinar/009-agachar-inclinar-05-asbuild.md)
- 010 Parte de servidor: [spec](../backlog/010-parte-servidor/010-parte-servidor-01-spec.md)

## Histórico de Alterações

| Data | Autor | Alteração |
|---|---|---|
| 2026-12-14 | Claude | Criado com os roteiros dos itens 001 e 010 |
| 2026-12-14 | Claude | Itens 010 (0.3.0) e 008 |
| 2026-12-14 | Claude | Item 002 |
| 2026-12-14 | Claude | Como ler o log de cada item (M-NNN); item 009 |
| 2026-12-14 | Claude | 008-5: chave do C8 no StancesAndMobility 2.30.0 |
| 2026-12-14 | Claude | 008-5 refeito: trava do StancesAndMobility sem chave |
| 2026-12-14 | Claude | 009-8: bots nascidos depois do início |
| 2026-12-14 | Claude | Item 003 |
| 2026-12-14 | Claude | Item 004 |
| 2026-12-14 | Claude | Item 005 |
| 2026-12-14 | Claude | Linhas 004-6 e 005-7 (review 02) |
| 2026-12-14 | Claude | Itens 006 e 007 |
| 2026-12-14 | Claude | 002-6 a 002-10: separar velocidade máxima, arrancada e bot, com e sem o mod antigo; chave geral do Mobility desligada nas medições do 002 |
| 2026-12-14 | Claude | 006-6, 007-5, 007-7 e 007-8 (review 01 dos itens 006 e 007) |
| 2026-12-14 | Claude | Novo desenho dos itens 003 e 006 (0.12.0): 003-1 a 003-3, 003-6 a 003-8, 004-1, 004-6, 006-4, 006-7; inércia em destaque |
| 2026-12-14 | Claude | Item 003 em 80% com peso nativo (0.12.1): 003-1 a 003-3, 003-6 a 003-8, 004-6 |
| 2026-12-14 | Claude | Lista reordenada em três grupos (sozinho, montagem especial, com outros), com o estado do StancesAndMobility por linha; 007-9 separada da 007-5; 010-1 e 010-2 com a versão e a contagem atuais |
| 2026-12-14 | Claude | 003-9, 003-10 e 003-11 e versão 0.12.2 (revisão 03 do item 003) |
| 2026-12-14 | Claude | `Crouch Run` ligada por padrão (0.12.3): bloco do 004 e linha 003-8 |
| 2026-12-14 | Claude | `Prone Run` ligada por padrão (0.12.4): bloco do 005 e linha 003-8 |
