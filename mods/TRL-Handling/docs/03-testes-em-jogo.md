# Testes em jogo pendentes

> **Data:** 2026-12-14<br>
> **Status:** 🟢 Vivo<br>
> **Responsáveis:** Guilherme<br>
> **Referências:** [01-reanalise-e-arquitetura.md](./01-reanalise-e-arquitetura.md)<br>

---

Lista única do que ficou para testar em jogo, item por item, para o teste final. Decisão do Guilherme às 22:12 de 14/12/2026: testar só quando o mod estiver basicamente pronto; até lá, os itens são construídos sem instalar nada no jogo.

Cada item, ao ser codado, acrescenta aqui os testes dele. Cada teste tem um código **T-NNN-MM** (NNN = item H-NNN). Ao testar, marcar `[x]` e anotar a data; falha vira linha nova no histórico do item.

**Builds:** Release em `mods/TRL-Handling/builds/client/` (a que vai para os amigos e para o headless); Debug em `mods/TRL-Handling/builds/debug/` (só para teste solo; DLL diferente, o FIKA recusa em grupo).

**Como ler o log de cada item:** o log do jogo fica em `BepInEx/LogOutput.log`, na pasta do jogo. Cada linha do mod começa com `[TRL-Handling][H-NNN]`. Para ver só um item (troque `H-034` pelo item):

```powershell
Select-String -Path "BepInEx\LogOutput.log" -Pattern "\[H-034\]"
```

Para ver todos os itens do mod em ordem: troque o padrão por `\[TRL-Handling\]`. Para ter as linhas de depuração, ligue no F12 (seção `9. Debug`, avançada) a chave do item (`Debug Log H-NNN ...`) ou `Debug Log (All)`. Erros e avisos aparecem sempre, mesmo com a depuração desligada. O log do servidor SPT fica em `SPT/user/logs/spt/` (configuração `sptLogger.json` do servidor); as linhas da parte de servidor também começam com `[TRL-Handling][H-NNN]`.

**Montagem do teste FIKA:** na config do servidor FIKA, `com.trl.handling` em `Client.Mods.Required` e todos os outros mods de cliente do grupo em `Required` ou `Optional`; todos com as mesmas DLLs.

## H-001 — Base do mod (0.1.0)

Critérios completos na [spec funcional](../backlog/001-base-mod/001-base-mod-01-spec.md); roteiro no checklist da [spec técnica](../backlog/001-base-mod/001-base-mod-02-spec-tech.md) §8.

| Código | Build | O que fazer | O que confere | Resultado |
|---|---|---|---|---|
| T-001-01 | Release | Instalar só o TRL-Handling e abrir o jogo | F12 mostra TRL-Handling 0.1.0; `BepInEx/config/com.trl.handling.cfg` criado; sem as chaves `Dev Test` | [ ] |
| T-001-02 | Release | Menu → hideout → menu → raid (sair) → raid (morrer) → hideout → raid | Log: 0 recursos no menu; sessão começa e termina uma vez por tela; jogador local aparece no início de cada sessão | [ ] |
| T-001-03 | Release | Ligar `Cost Overlay` na raid e no hideout; ligar e desligar várias vezes | Tela com custo por recurso e total contra 0,05 ms; nenhuma tela duplicada | [ ] |
| T-001-04 | Debug + servidor | Desligar e religar `Enable Mod (Global)` e `Dev Test Resource` no meio da raid | Log informa na hora o desligamento e o religamento | [ ] |
| T-001-05 | Debug + servidor | Ligar `Dev Test Resource Fails` e entrar na raid | Aviso no log; os outros recursos ligam | [ ] |
| T-001-06 | Debug | Criar `fail-config.flag` ao lado da DLL e abrir o jogo | Jogo abre; log diz que o TRL-Handling não ligou; nenhum recurso na raid | [ ] |
| T-001-07 | Release | Raid terminada por morte, MIA, saída pelo menu e desconexão do host | Sessão termina em todos; a raid seguinte começa limpa | [ ] |
| T-001-08 | Release | Raid FIKA com headless e um jogador com tudo desligado no F12 | Headless sem erro e sem tela do cronômetro; jogador com tudo desligado sem erro | [ ] |
| T-001-09 | Release | FIKA: transição entre raids e entrada como espectador | Sessão nova a cada raid; espectador sem erro | [ ] |
| T-001-10 | Release | FIKA com a lista montada: um jogador sem o TRL-Handling, ou com a DLL Debug | Recusado no boot com a tela de erro de instalação do FIKA | [ ] |
| T-001-11 | Release | Junto do TRL-StancesAndMobility e do TRL-Mobility | Os três carregam sem erro | [ ] |
| T-001-12 | Release | Aplicar o [guia de convivência](./02-convivencia-stancesandmobility.md) | Arma e velocidade iguais ao jogo sem o StancesAndMobility | [ ] |

A partir do H-034, o recurso de teste é de mecânica e só liga com a parte de servidor instalada (por isso T-001-04 e T-001-05 pedem "+ servidor").

## H-034 — Parte de servidor (0.2.0)

Instalação: o cliente em `BepInEx/plugins/TRL-Handling/`; a parte de servidor (`TRL-Handling.Server.dll` e a pasta `config/`) em `SPT/user/mods/TRL-Handling/` do servidor SPT (no FIKA, o do host). Critérios na [spec funcional](../backlog/034-parte-servidor/034-parte-servidor-01-spec.md).

| Código | Build | O que fazer | O que confere | Resultado |
|---|---|---|---|---|
| T-034-01 | Release + servidor | Subir o servidor SPT e entrar na raid | Log do servidor: documento carregado (formato 1); log do cliente: valores recebidos, com o tempo em ms | [ ] |
| T-034-02 | Debug, sem servidor | Servidor SPT sem a parte de servidor; entrar na raid | Jogo normal; aviso único `[H-034]` de valores indisponíveis (as 4 linhas ERROR da fonte "Client" antes dele são as tentativas do próprio SPT); `Dev Test Resource` não liga; `Cost Overlay` liga | [ ] |
| T-034-03 | Release + servidor | Trocar `formatVersion` para 2 no `values.json` do servidor e reiniciar o servidor | Log do servidor: erro de formato; cliente: valores indisponíveis com as duas versões | [ ] |
| T-034-04 | Release + servidor | Deixar o `values.json` ilegível (apagar uma chave `}`) | Servidor sobe com erro no log; cliente sem valores; ninguém cai | [ ] |
| T-034-05 | Debug + servidor | `Dev Probe Offset` em 0, 0,3 e 2; religar `Dev Test Resource` a cada valor | Resultado 1,0 / 1,3 / 1,5 (deslocamento limitado ao máximo 0,5) | [ ] |
| T-034-06 | Release + servidor | Raid 1 → sair → raid 2 → hideout | Um pedido só na execução; nenhum arquivo novo do TRL-Handling no BepInEx além do `.cfg` e do log | [ ] |
| T-034-07 | Debug, sem servidor | Raid 1 → sair → raid 2, sem a parte de servidor | O log mostra um pedido novo no início da raid 2 (nova tentativa depois da falha), e o jogo segue normal | [ ] |
| T-034-08 | Release + servidor | FIKA com headless e amigo remoto | Todos recebem os valores do servidor do host; ninguém recusado nem desconectado | [ ] |
| T-034-09 | Release + servidor | Junto da parte de servidor do TRL-Mobility | As duas carregam no servidor sem erro | [ ] |

## H-002 — Dono da postura e teclas (0.3.1)

A arma ainda **não se move** neste item: a postura aparece só no log. Ligar `Debug Log H-002 (Stance Owner)` no F12 (seção `9. Debug`, avançada) e filtrar com `Select-String -Path "BepInEx\LogOutput.log" -Pattern "\[H-002\]"`. No StancesAndMobility, desligar a roda, as teclas e as posturas (guia de convivência). Critérios na [spec funcional](../backlog/002-dono-postura-teclas/002-dono-postura-teclas-01-spec.md).

| Código | Build | O que fazer | O que confere | Resultado |
|---|---|---|---|---|
| T-002-01 | Release + servidor | Entrar na raid | Log: `Postura 0 → 2 (início)`; no hideout, sem essa linha | [ ] |
| T-002-02 | Release + servidor | Alt + roda para cima e para baixo, várias vezes | Linhas `Postura` com motivo tecla, no eixo 1 ↔ 0 ↔ 2; a velocidade de andar não muda enquanto segura Alt | [ ] |
| T-002-03 | Release + servidor | Configurar `Stance 3 - Custom Hotkey`; apertar duas vezes | 0 → 3 e depois 3 → 0 | [ ] |
| T-002-04 | Release + servidor | Na Stance 2, deitar; girar a roda deitado; levantar | `Postura 2 → 0 (trava)`; deitado, `Tecla de postura ignorada: deitado` ou trava; ao levantar, continua 0 | [ ] |
| T-002-05 | Release + servidor | Repetir o T-002-04 com apoio ativo, bipé aberto, arma fixa do cenário e escada (Climbable Ladders) | Mesma trava, com o nome dela na linha `Trava … ligou` | [ ] |
| T-002-06 | Release + servidor | Mirando, girar a roda e apertar a tecla da Stance 3 | A postura não muda | [ ] |
| T-002-07 | Release + servidor | Na Stance 1, sem mirar, apoiar numa parede; depois na Stance 0 | Na 1 não apoia (`Apoio ativo bloqueado`); na 0 apoia; com `Block Active Mount In Stance` desligada, apoia na 1 | [ ] |
| T-002-08 | Release + servidor | Desligar `Enable Stances` no meio da raid; Alt + roda; religar | `Postura … → 0 (desligar)`; Alt + roda muda a velocidade como no jogo base; religar não repete o Low Ready | [ ] |
| T-002-09 | Release, sem servidor | Entrar na raid; Alt + roda | Nada de postura; Alt + roda muda a velocidade como no jogo base | [ ] |
| T-002-10 | Release + servidor | `Cost Overlay` ligado, andar e trocar de postura | Linha "Posturas" até 0,01 ms | [ ] |
| T-002-11 | Release + servidor | FIKA com amigo e headless | Postura de um não aparece no log do outro; bots andam normal; nenhum erro `[H-002]` no headless | [ ] |
| T-002-12 | Release + servidor | Raid 1 apoiado → morrer → raid 2 | Raid 2 começa sem trava (Alt + roda funciona) e em Low Ready | [ ] |
| T-002-13 | Release + servidor | `Enable Stances` desligada; entrar na raid; andar e apertar teclas; ligar `Enable Stances`; Alt + roda | A velocidade de andar não muda com Alt + roda depois de ligar (patch ligado desde o carregamento) | [ ] |
| T-002-14 | Release + servidor, sem o Climbable Ladders | Entrar na raid | Nenhuma linha de aviso sobre `PlayerLadderController` no log | [ ] |

## H-003 — Motor de pose (0.4.1)

StancesAndMobility com a parte de arma desligada pelo guia de convivência. Para ver o passo a passo no log: `Debug Log H-003 (Pose Engine)`.

| ID | Build | Passos | Esperado | OK |
|---|---|---|---|---|
| T-003-01 | Release + servidor | Raid e hideout: Stances 1, 2, 3 e 0 | High Ready com cano alto, Low Ready com cano baixo, Custom com cano para a esquerda; Stance 0 igual ao jogo. Repetir com uma pistola e uma SMG: a pose pode diferir da do StancesAndMobility (até cerca de 6 cm em pistolas e 11 cm na UMP); anotar as que ficarem ruins | [ ] |
| T-003-02 | Release + servidor | No `values.json` do servidor, mudar um valor por vez da Stance 3 (`side`, `up`, `forward` em 0.2; `muzzleUp`, `muzzleRight`, `rollCw` em 20), reiniciar servidor e jogo | Direita, cima, para longe, cano sobe, cano para a direita, tomba no sentido horário | [ ] |
| T-003-03 | Release + servidor | Stance 3 com `pivot` 0, 1 e 2 e só `muzzleUp` 20 | Fica parado na tela: a coronha, a mão direita, a boca do cano | [ ] |
| T-003-04 | Release + servidor (com o H-004) | Mirar e soltar a partir de cada postura, com mira de ferro e luneta | Retículo alinhado como no jogo; volta à postura ao soltar | [ ] |
| T-003-05 | Release + servidor | Girar Alt + roda rápido, invertendo no meio do caminho | Nenhum salto da arma | [ ] |
| T-003-06 | Release + servidor + BodyCamera | Em postura, ligar e desligar o BodyCamera na raid | O balanço dele aparece por cima; a postura não some | [ ] |
| T-003-07 | Release + servidor | FPS travado em 20; trocar de postura por 30 s | Câmera não vira; nenhum aviso de valor inválido | [ ] |
| T-003-08 | Release + servidor | Arma no ombro esquerdo em cada postura; campo de visão 50 e 75 | Anotar se a pose deforma ou muda de distância | [ ] |
| T-003-09 | Release + servidor | Trocar entre duas armas, faca, granada e remédio em postura | A arma nova entra sem salto e assume a postura; sem pose nos outros itens; sem erro no log | [ ] |
| T-003-10 | Release + servidor | Deitar, apoiar, usar arma fixa vindo da Stance 1 | Deitar e apoiar: a postura sai suavemente; arma fixa: sai na troca de mãos; os três ficam como no jogo | [ ] |
| T-003-11 | Release + servidor | Desligar e ligar `Enable Stances` em postura | Arma volta ao jogo base; religada, responde às teclas | [ ] |
| T-003-12 | Release + servidor | `Enable Camera Position` desligada e ligada; mexer nos três ajustes | A câmera muda na hora e volta à do jogo | [ ] |
| T-003-13 | Release + servidor | Mira lateral com `Straighten Weapon On Canted Sights` desligada e ligada | Tomba como no jogo; fica reta com a mira alinhada | [ ] |
| T-003-14 | Release + servidor | `Cost Overlay` por 60 s trocando de postura | "Pose da arma" até 0,05 ms na média | [ ] |
| T-003-15 | Release + servidor, FIKA | Dois jogadores em postura, com bots | Cada um vê a arma do outro na pose do jogo base (até o H-007); arma de bots sem mudança | [ ] |
| T-003-16 | Release + servidor | Terminar a raid em postura; começar outra | Nenhum movimento de volta da arma no início | [ ] |
| T-003-17 | Release + servidor | AK com coronha dobrada na Stance 1: mirar e correr; depois mirar e soltar; dobrar e abrir a coronha em postura | A postura termina sempre no mesmo lugar para a mesma coronha; ao dobrar ou abrir, a arma desliza até a pose nova | [ ] |
| T-003-18 | Release + servidor | Tiro às cegas por cima e pelo lado, vindo da Stance 1 | Pose do tiro às cegas igual à do jogo; a postura volta depois | [ ] |

## H-004 — Transição por curvas (0.5.1)

Ligar `Debug Log H-004 (Transition Curves)`: cada transição escreve uma linha com duração, giro máximo, quanto passou do alvo e quanto a câmera saiu da faixa.

| ID | Montagem | O que fazer | O que deve acontecer | OK |
|---|---|---|---|---|
| T-004-01 | Release + servidor | Ir e voltar entre a Stance 0 e cada postura, devagar | Ao voltar, o cano parte primeiro e a coronha chega por último; ao entrar, a coronha sai primeiro. Movimento natural, sem engasgo | [ ] |
| T-004-02 | Release + servidor, log H-004 | Mirar a partir das Stances 1, 2 e 3 com pistola, fuzil e metralhadora; repetir com a arma no ombro esquerdo, durante a troca de ombro e encostado numa parede | A câmera vai direto à mira, sem mergulhar; no log, "fora da faixa" até 5 mm; a pistola termina antes da metralhadora | [ ] |
| T-004-03 | Release + servidor | Mirar da Low Ready com AK e MP5, olhando a parte de baixo da tela | O interior da arma não aparece durante a subida | [ ] |
| T-004-04 | Release + servidor | Mirar de cada postura com mira de ferro, colimador, luneta e mira lateral, também no ombro esquerdo e recarregando mirando | No fim, retículo alinhado como no jogo | [ ] |
| T-004-05 | Release + servidor | Trocar de postura e de mira várias vezes seguidas, sem esperar terminar | Sem salto, sem parada seca e sem engasgo | [ ] |
| T-004-06 | Release + servidor, log H-004 | Trocar de postura com o FPS limitado a 30, 60 e 144 | Mesma duração no log, com diferença de até um quadro | [ ] |
| T-004-07 | Release + servidor | `ADS Speed Compression (%)` em 0, 50 e 0 de novo, com pistola e metralhadora | Em 50 os tempos se aproximam; em 0 voltam ao do jogo sem reiniciar a raid | [ ] |
| T-004-08 | Release + servidor, `Cost Overlay` | Trocar de postura e mirar sem parar por um minuto | "Pose da arma" em até 0,05 ms na média | [ ] |
| T-004-09 | Release + servidor, dois jogadores | Um usa posturas, mira e compressão; o outro observa, com bots por perto | Nada muda no outro jogador nem nos bots | [ ] |
| T-004-10 | Release + servidor | Sair da raid no meio de uma transição e entrar em outra | A arma começa na pose certa | [ ] |
| T-004-11 | Servidor com uma curva terminando em 0,9 no `values.json` | Entrar na raid | Aviso no log com o nome da curva; a arma fica na pose do jogo; o resto funciona | [ ] |

## Histórico de Alterações

| Data | Autor | Alteração |
|---|---|---|
| 2026-12-14 | Claude | Criado com os testes do H-001 |
| 2026-12-14 | Claude | Testes do H-034; T-001-04 e T-001-05 passam a pedir a parte de servidor |
| 2026-12-14 | Claude | Como ler o log de cada item |
| 2026-12-14 | Claude | Testes do H-002 |
| 2026-12-14 | Claude | Testes do H-003 |
| 2026-12-15 | Claude | Testes do H-004 |
