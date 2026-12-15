# Teste em jogo — lista única

> **Data:** 2026-12-14<br>
> **Status:** 🟢 Vivo<br>
> **Responsáveis:** Guilherme, Claude<br>
> **Referências:** [01-reanalise-corpo-stancesandmobility.md](./01-reanalise-corpo-stancesandmobility.md)<br>

---

Tudo o que foi construído e ainda não foi testado em jogo, item por item, para o teste final. O Guilherme decidiu testar só quando o mod estiver basicamente pronto (2026-12-14 22:12). Cada item acrescenta aqui o próprio roteiro quando é compilado; o roteiro detalhado fica no as-built de cada item.

## Preparação

1. Instalar `builds/client/TRL-Mobility.dll` em `BepInEx/plugins/TRL-Mobility/` e `builds/server/TRL-Mobility.Server.dll` em `SPT/user/mods/TRL-Mobility-Server/`.
2. FIKA: `com.trl.mobility` em `client.mods.required` do servidor FIKA e os outros mods de cliente do grupo em `client.mods.optional`, todos com as mesmas DLLs.
3. No F12, marcar "Advanced settings" para ver as chaves `Dev Test`.

## 001 — Esqueleto ([as-built](../backlog/001-esqueleto-mod/001-esqueleto-mod-05-asbuild.md))

| # | O que fazer | O que conferir |
|---|---|---|
| 001-1 | Abrir o jogo só com o TRL-Mobility | F12 mostra a versão do mod, `Enable Mod (Global)` ligada, `Debug Overlay` desligada; `com.trl.mobility.cfg` criado |
| 001-2 | Ligar `Dev Test Feature`; menu → hideout → menu → raid (sair) → raid (morrer) → hideout → raid | Log: `Session N (...) started`, `On: Dev Test Feature`, `Session N ended (...)`, `0 features on` em cada troca |
| 001-3 | No meio da raid, desligar e religar `Enable Mod (Global)`, `Dev Test Feature` e `Debug Overlay` | Linhas `Enable Mod (Global) OFF/ON`, `On/Off: Dev Test Feature`, `Debug overlay created/removed`; total da tela abaixo de 0,05 ms |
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
| 008-4 | FIKA com dois jogadores, um com a chave ligada e outro desligada | Cada um com o próprio comportamento; o outro vê o personagem parado; sem erro no log |

## 002 — Medir velocidade ([as-built](../backlog/002-medir-velocidade-bots-jogador/002-medir-velocidade-bots-jogador-05-asbuild.md))

Este item mede; o resultado decide como o 003 é feito. Ligar `Debug Overlay` e `Speed Readout` em todas as linhas.

| # | O que fazer | O que conferir / anotar |
|---|---|---|
| 002-1 | Raid solo **sem** o StancesAndMobility: andar e correr em linha reta; ficar perto de um bot que corre | Anotar picos de Me andando e correndo, e o pico do bot correndo |
| 002-2 | Repetir o 002-1 **com** o StancesAndMobility | Anotar os mesmos números; se o bot corre igual, o multiplicador de corrida do mod antigo não chega a ele |
| 002-3 | FIKA com headless, perto de um bot correndo (com e sem o StancesAndMobility no headless) | Anotar o pico do bot; mandar o `LogOutput.log` (linhas `[TRL-Mobility] speed`) |
| 002-4 | Desligar `Speed Readout` | Linhas somem do overlay e do log |
| 002-5 | Sair da raid e entrar em outra | Picos começam do zero |

## Histórico de Alterações

| Data | Autor | Alteração |
|---|---|---|
| 2026-12-14 | Claude | Criado com os roteiros dos itens 001 e 010 |
| 2026-12-14 | Claude | Itens 010 (0.3.0) e 008 |
| 2026-12-14 | Claude | Item 002 |
