# Teste em jogo — lista única

> **Data:** 2026-12-14<br>
> **Status:** 🟢 Vivo<br>
> **Responsáveis:** Guilherme, Claude<br>
> **Referências:** [01-reanalise-corpo-stancesandmobility.md](./01-reanalise-corpo-stancesandmobility.md)<br>

---

Tudo o que foi construído e ainda não foi testado em jogo, item por item, para o teste final. O Guilherme decidiu testar só quando o mod estiver basicamente pronto (2026-12-14 22:12). Cada item acrescenta aqui o próprio roteiro quando é compilado; o roteiro detalhado fica no as-built de cada item.

> ⭐ **Sensação nova: inércia do corpo (item 006).** Nunca agiu no personagem do Guilherme e agora vem **ligada**. Testar primeiro as linhas 006-1 e 006-7, com a chave `Body Inertia` ligada e desligada, e dizer se gostou do peso do corpo. A redução geral de velocidade (item 003, 80%) também vem ligada.

## Preparação

1. Instalar `builds/client/TRL-Mobility.dll` em `BepInEx/plugins/TRL-Mobility/` e `builds/server/TRL-Mobility.Server.dll` em `SPT/user/mods/TRL-Mobility-Server/`.
2. FIKA: `com.trl.mobility` em `client.mods.required` do servidor FIKA e os outros mods de cliente do grupo em `client.mods.optional`, todos com as mesmas DLLs.
3. No F12, marcar "Advanced settings" para ver as chaves `Dev Test` e as de log.
4. Para o teste final, ligar `Debug Log (All)` (seção `9. Debug`, avançada); para olhar um item só, ligar a chave `Debug Log M-NNN (...)` dele.

## Como ler o log de cada item

O log do jogo fica em `BepInEx/LogOutput.log`, na pasta do jogo. Cada linha do mod começa com `[TRL-Mobility][M-NNN]`, onde M-NNN é o item do backlog. Para ver só um item (troque `M-009` pelo item):

```powershell
Select-String -Path "BepInEx\LogOutput.log" -Pattern "\[M-009\]"
```

Para ver todos os itens do mod em ordem, troque o padrão por `\[TRL-Mobility\]`. Erros e avisos aparecem sempre; as linhas de depuração só com a chave do item ou `Debug Log (All)`. A parte de servidor escreve no log do servidor SPT (`SPT/user/logs/`), com o mesmo prefixo `[TRL-Mobility][M-010]`. Itens: M-001 base, M-002 medir velocidade, M-003 andar e correr, M-004 correr agachado, M-005 rastejar rápido, M-006 inércia, M-007 respiração, M-008 mão ocupada em prone, M-009 agachar e inclinar, M-010 valores do servidor.

## 001 — Esqueleto ([as-built](../backlog/001-esqueleto-mod/001-esqueleto-mod-05-asbuild.md))

| # | O que fazer | O que conferir |
|---|---|---|
| 001-1 | Abrir o jogo só com o TRL-Mobility | F12 mostra a versão do mod, `Enable Mod (Global)` ligada, `Debug Overlay` desligada; `com.trl.mobility.cfg` criado |
| 001-2 | Ligar `Dev Test Feature`; menu → hideout → menu → raid (sair) → raid (morrer) → hideout → raid | Log: `Session N (...) started`, `On: Dev Test Feature`, `Session N ended (...)`, `0 features on` em cada troca |
| 001-3 | No meio da raid, desligar e religar `Enable Mod (Global)`, `Dev Test Feature` e `Debug Overlay` | Linhas `[M-001] Enable Mod (Global) OFF/ON`, `[M-001] On/Off: Dev Test Feature` e, com `Debug Log M-001`, `Debug overlay created/removed` e o motivo de cada recurso desligado; total da tela abaixo de 0,05 ms |
| 001-4 | Ligar `Dev Test Feature Fails` e entrar numa raid | Um único aviso `failed to turn on`; a tela de depuração liga normalmente |
| 001-5 | Raid FIKA com headless e um jogador com a chave geral desligada | Nenhum erro do TRL-Mobility no log de nenhum lado |

## 010 — Parte de servidor ([spec](../backlog/010-parte-servidor/010-parte-servidor-01-spec.md))

| # | O que fazer | O que conferir |
|---|---|---|
| 010-1 | Subir o servidor SPT com a parte de servidor | Log do servidor: `TRL-Mobility-Server 0.3.0 ready at /trl/mobility/essentials` (pode sair só na primeira requisição) |
| 010-2 | Abrir o jogo | Log do cliente: `Essential values loaded from server 0.3.0 (1 values, 1 curves)` |
| 010-3 | `Dev Test Feature` ligado, entrar numa raid | Log: `Dev test: devtest.sample = 1 (base 1, Multiplier), devtest.curve has 2 points` |
| 010-4 | Tirar a parte de servidor, reiniciar servidor e jogo, entrar em duas raids | Um único aviso `... TRL-Mobility-Server is not installed ...` e nenhum pedido novo nas raids; `Dev Test Feature` não liga; `Debug Overlay` liga e mostra `Server values: no answer: ...` |
| 010-5 | Raid FIKA | Host, headless e jogadores registram `Essential values loaded` |

## 008 — Mão ocupada em prone ([as-built](../backlog/008-mao-ocupada-prone/008-mao-ocupada-prone-05-asbuild.md))

| # | O que fazer | O que conferir |
|---|---|---|
| 008-1 | Deitado, checar o carregador e apertar W | Não sai do lugar até a animação terminar; depois rasteja |
| 008-2 | Agachado e em pé, checar o carregador e andar | Anda (vanilla) |
| 008-3 | Desligar `Block Movement While Hands Busy` (e depois a chave geral) no meio da raid e repetir o 008-1 | Rasteja durante a ação (vanilla) |
| 008-5 | Com o StancesAndMobility instalado junto, desligar `Block Movement While Hands Busy` (Mobility) e repetir o 008-1 | O bloqueio continua (é a trava do StancesAndMobility, que não tem chave); sem erro no log |
| 008-4 | FIKA com dois jogadores, um com a chave ligada e outro desligada | Cada um com o próprio comportamento; o outro vê o personagem parado; sem erro no log |

## 002 — Medir velocidade ([as-built](../backlog/002-medir-velocidade-bots-jogador/002-medir-velocidade-bots-jogador-05-asbuild.md))

Este item mede; o resultado decide como o 003 é feito. Ligar `Debug Overlay` e `Speed Readout` em todas as linhas. **Desligar `Enable Mod (Global)` do Mobility em 002-1, 002-2, 002-3 e 002-6 a 002-10**: as mecânicas do Mobility (o andar ×0,8 do item 003, por exemplo) misturariam os números. A leitura continua funcionando com a chave geral desligada.

| # | O que fazer | O que conferir / anotar |
|---|---|---|
| 002-1 | Raid solo **sem** o StancesAndMobility: andar e correr em linha reta; ficar perto de um bot que corre | Anotar picos de Me andando e correndo, e o pico do bot correndo |
| 002-2 | Repetir o 002-1 **com** o StancesAndMobility | Anotar os mesmos números; se o bot corre igual, o multiplicador de corrida do mod antigo não chega a ele |
| 002-3 | FIKA com headless, perto de um bot correndo (com e sem o StancesAndMobility no headless) | Anotar o pico do bot; mandar o `LogOutput.log` (linhas `[TRL-Mobility] speed`) |
| 002-4 | Desligar `Speed Readout` | Linhas somem do overlay e do log |
| 002-5 | Sair da raid e entrar em outra | Picos começam do zero |

### De onde vem a lentidão do mod antigo

Origem: o Guilherme disse em 2026-12-14 23:26 que sentia o próprio personagem mais lento e os bots normais, jogando com o StancesAndMobility e a inércia em 3,0. Este bloco separa três coisas: velocidade máxima, arrancada (inércia) e velocidade do bot.

Em todas as linhas: raid solo, mesmo mapa, mesmo trecho plano e reto, mesmo equipamento (mesmo peso), mesma postura da arma (a de número 0, salvo quando a linha disser outra), velocidade de andar no máximo pela rodinha. Anotar:

- **Velocidade máxima:** velocidade do Me andando, e depois correndo, com o número já estável.
- **Arrancada:** gravar a tela. Contar no vídeo o tempo entre o personagem começar a andar e chegar à velocidade estável, e o tempo para parar ao soltar a tecla. Três tentativas cada. A leitura do overlay muda só a cada 0,25 s, então ela sozinha não mostra diferença pequena.
- **Bot mais próximo:** nas linhas `speed` do log, a velocidade dele com `sprint off` (andando) e com `sprint on` (correndo), em separado. O pico do overlay mistura as duas.

| # | StancesAndMobility | O que a linha isola |
|---|---|---|
| 002-6 | Fora (DLL removida) | Referência: o jogo normal |
| 002-7 | Como ele joga: `Walk Speed Multiplier` 0,9, `Sprint Speed Multiplier` 0,8, `Inertia Multiplier` 3, limite de velocidade por postura ligado | A soma de tudo |
| 002-8 | Só o limite por postura: os três multiplicadores em 1,0. Medir nas posturas 0, 1 e 2 | Quanto da lentidão vem da postura. Os bots devem ficar iguais à 002-6 |
| 002-9 | Só o andar: `Walk Speed Multiplier` 0,9, os outros dois em 1,0, `Stance N Modifies Movement Speed` desligada nas quatro posturas | Se o ×0,9 chega ao Me e ao bot |
| 002-10 | Só a inércia: `Inertia Multiplier` 3, os outros dois em 1,0, limite por postura desligado | Se a arrancada muda. Pela leitura do código, deve ficar igual à 002-6; se mudar, o achado 1 da reanálise está errado |

Como ler: velocidade máxima menor com arrancada igual é limite de velocidade, não inércia. Arrancada mais longa com velocidade máxima igual é inércia.

## 003 — Andar e correr ([as-built](../backlog/003-multiplicadores-andar-correr/003-multiplicadores-andar-correr-05-asbuild.md))

Construído pela leitura do código, sem medição: este bloco confere a leitura. Ligar `Debug Overlay` e `Speed Readout` (item 002); StancesAndMobility fora ou com os multiplicadores dele em 1,0.

| # | O que fazer | O que conferir |
|---|---|---|
| 003-1 | Raid solo com menos de 35 kg, sem colete que reduza a velocidade: andar em linha reta com `Walk & Sprint Speed` desligada e depois ligada | Pico de Me andando ligado ≈ 80% do desligado |
| 003-2 | O mesmo correndo | Pico de Me correndo ligado ≈ 80% do desligado. Se não mudar, a leitura do código estava errada: avisar |
| 003-3 | `Walk Speed Adjust` e `Sprint Speed Adjust` em 0,5 e 1,25, no meio da raid | Velocidades mudam na hora; em 1,25, iguais ao jogo; com `Debug Log M-003`, linha com os multiplicadores finais |
| 003-4 | `Bots Too` ligada e desligada, perto de um bot correndo | Ligada, pico do bot menor; anotar os dois picos (se igual, a IA grava depois da rampa: avisar) |
| 003-5 | FIKA com headless e um amigo: cada um com a própria chave; `Bots Too` só no headless | Cada um com a própria velocidade; bots pela escolha do headless |
| 003-6 | **Peso nativo.** `Body Inertia` desligada. Medir andar e correr com 20 kg e com 50 kg (anotar o peso exato), primeiro com `Walk & Sprint Speed` desligada, depois ligada: oito números | Dividir a velocidade com 50 kg pela de 20 kg: o resultado precisa ser igual com a chave ligada e desligada, no andar e no correr. Pelo cálculo com força 0: andar ≈ 0,67, correr ≈ 0,84 |
| 003-7 | Com o TRL-Handling instalado (limite por postura ligado), andar com menos de 35 kg em cada postura | Em relação ao jogo normal: 72% na Stance 0, 76% na Stance 1, 80% nas Stances 2 e 3 |
| 003-8 | Primeira raid com o mod, sem mexer no F12 | `Walk & Sprint Speed`, `Bots Too` (seção 4) e `Body Inertia` já ligadas; `Bots Too` da inércia desligada |

## 004 — Correr agachado ([as-built](../backlog/004-correr-agachado/004-correr-agachado-05-asbuild.md))

Ligar `Crouch Run` (desligada por padrão). StancesAndMobility fora ou com `Enable Crouch Run` desligada.

| # | O que fazer | O que conferir |
|---|---|---|
| 004-1 | Agachado, segurar correr + W | Continua agachado, mais rápido (Speed Readout ≈ ×1,25 do andar agachado, também com `Walk & Sprint Speed` ligada), braços abaixados; soltar volta ao normal; com `Debug Log M-004`, `Crouch run started/stopped` |
| 004-2 | Quase em pé (postura acima da metade), segurar correr | Levanta e corre normal |
| 004-3 | Mirando parado, segurar correr (prender a respiração) | Não acelera nem gasta stamina extra |
| 004-4 | Correr agachado → levantar correndo → soltar → tentar agachar andando | Agacha normal; não volta a correr em pé sozinho |
| 004-5 | `Crouch Run Stamina Surcharge` em 10 e desligar `Crouch Run` no meio de uma corrida agachada | Stamina cai mais rápido; ao desligar, braços e gasto voltam ao normal na hora |
| 004-6 | Correndo agachado, andar de lado; e trocar de colete no meio da raid com `Walk & Sprint Speed` ligada | De lado, a aceleração para; com colete, o andar fica ≈ 80% do andar sem o mod com o mesmo colete, também depois de correr agachado |

## 005 — Rastejar rápido ([as-built](../backlog/005-rastejar-rapido/005-rastejar-rapido-05-asbuild.md))

Ligar `Prone Run` (desligada por padrão). StancesAndMobility fora ou com `Enable Prone Run` desligada.

| # | O que fazer | O que conferir |
|---|---|---|
| 005-1 | Deitado, segurar correr + W | Rasteja mais rápido (Speed Readout ≈ ×1,25), stamina caindo; com `Debug Log M-005`, `Prone run started/stopped` |
| 005-2 | Rastejar rápido até a stamina ficar vermelha | Volta ao rastejo normal; recuperada, acelera de novo |
| 005-3 | Rastejar rápido, parar, levantar, recarregar e mirar | Nada fica acelerado nem em câmera lenta |
| 005-4 | Rodinha do mouse para baixo deitado (chave ligada), rastejar, levantar | Rastejo lento; em pé, ritmo normal |
| 005-5 | FIKA com um amigo: um rasteja rápido, o outro olha | Pernas no ritmo da posição, sem "patinar"; ao parar, ritmo normal. No log de quem olha: `Prone run packet registered` |
| 005-6 | Raid solo sem FIKA instalado (se possível) | O mod carrega e o rastejo rápido funciona; nenhum erro de FIKA no log |
| 005-7 | Correr em pé (modo alternar), deitar e rastejar sem apertar nada | Rastejo normal; acelera só ao apertar correr deitado |

## 006 — Inércia só no corpo ([as-built](../backlog/006-inercia-so-corpo/006-inercia-so-corpo-05-asbuild.md))

⭐ **Em destaque: sensação nova para o Guilherme.** Chave `Body Inertia` ligada por padrão, leve.

| # | O que fazer | O que conferir |
|---|---|---|
| 006-1 | Com a chave ligada: arrancar, frear, trocar de direção, pular, inclinar | Corpo um pouco mais pesado que com a chave desligada; com `Debug Log M-006`, `inertia X -> Y` |
| 006-2 | Virar a arma rápido para os lados, com a chave ligada e desligada | Igual nos dois |
| 006-3 | Desligar no meio da raid; trocar mochila pesada por leve | Volta na hora; o peso novo muda a inércia |
| 006-4 | `Inertia Strength Adjust` em 0,7 (força 1) | Bem pesado, mas a corrida chega à velocidade máxima |
| 006-5 | FIKA com "Use Inertia" desligado | Nada muda; o log diz que a inércia do FIKA está desligada |
| 006-6 | Com a chave ligada, morrer e terminar a raid | Nenhuma linha `inertia recompute` no log |
| 006-7 | Gravar a tela: arrancada da corrida com 20, 28 e 40 kg, chave ligada e desligada (`Walk & Sprint Speed` desligada nas duas) | Pelo cálculo, cerca de 0,3 s a mais com a chave ligada (20 kg: 1,2 → 1,5 s; 28 kg: 1,3 → 1,5 s; 40 kg: 1,3 → 1,6 s) |

## 007 — Respiração e oxigênio ([as-built](../backlog/007-prender-respiracao-oxigenio/007-prender-respiracao-oxigenio-05-asbuild.md))

StancesAndMobility fora ou com o dreno de oxigênio, o áudio e a barra dele desligados.

| # | O que fazer | O que conferir |
|---|---|---|
| 007-1 | Mirar e prender a respiração até o fim | O oxigênio cai mais rápido que com `Oxygen Drain` desligada; acabando, solta sozinho |
| 007-2 | Soltar e esperar | O oxigênio recupera na velocidade normal |
| 007-3 | Ouvir (com o BodyCamera ligado) | Inspirar, batimento, expirar; nada em dobro; no fim do oxigênio, o batimento para |
| 007-4 | `Oxygen Bar` ligada; prender a respiração em duas resoluções | Barra logo abaixo da stamina de corrida, alinhada; some ao soltar. **Mandar o log**: a linha `Oxygen bar: copy of ...` diz qual objeto foi copiado |
| 007-5 | Morrer com a respiração presa (no FIKA, ficar assistindo aos amigos) | Batimento e barra param na morte, sem som de expirar |
| 007-6 | Desligar `Enable Mod (Global)` com a respiração presa | Gasto, som e barra param |
| 007-7 | Entrar no hideout, sair e entrar numa raid sem fechar o jogo | Os três sons tocam na raid |
| 007-8 | `Oxygen Bar` ligada, stamina do jogo em "Autohide": mirar parado por 5 s e só então prender a respiração | A barra aparece, mesmo com a de stamina apagada |

## 009 — Agachar e inclinar ([as-built](../backlog/009-agachar-inclinar/009-agachar-inclinar-05-asbuild.md))

Para comparar, rodar com o StancesAndMobility fora, ou com `Crouch Speed Multiplier` e `Lean Speed Multiplier` dele em 1,0 (senão as velocidades se multiplicam).

| # | O que fazer | O que conferir |
|---|---|---|
| 009-1 | Raid solo: agachar, levantar e deitar com `Faster Crouch & Prone` ligada e depois desligada | Ligada, a troca é mais rápida (base ×1,5); log `[M-009] Own character: crouch/prone x1.50, lean x1.00` |
| 009-2 | Q/E com `Lean Speed Adjust` em 1, depois 2 e 5, no meio da raid | Em 1, igual ao jogo; em 2 e 5, a inclinação chega ao fim mais rápido, na hora, sem sair da raid |
| 009-3 | `Crouch & Prone Speed Adjust` em 0,25 e 4 | Mais lento e mais rápido; com `Debug Log M-009`, a linha com o multiplicador final (limitado pelo servidor a ×1 a ×5) |
| 009-4 | Raid solo com `Bots Too (Host/Headless)` ligada, perto de um bot que agacha ou deita | Log `[M-009] Bots simulated here: N`; o bot troca de postura mais rápido. Desligar no meio da raid: log `Off: Crouch & Lean Speed (Bots)` e o bot volta ao normal |
| 009-5 | FIKA com headless: `Bots Too` ligada **no headless**; no anfitrião humano, desligada | Os bots usam a escolha do headless (o `.cfg` do headless decide); log do headless com `[M-009] Bots simulated here` |
| 009-6 | FIKA com dois jogadores, um com `Faster Crouch & Prone` ligada e outro desligada | Cada um com a própria velocidade; o outro jogador vê a troca de postura na velocidade normal do jogo dele (conferido em código, ver as-built) |
| 009-8 | Raid solo com `Bots Too` ligada: esperar bots nascerem depois do início | Com `Debug Log M-009`, uma linha `Bot ... gets the speeds.` para cada bot novo |
| 009-7 | Sair da raid e entrar em outra | Log `Off:` dos dois recursos no fim; na raid seguinte, `On:` de novo |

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
