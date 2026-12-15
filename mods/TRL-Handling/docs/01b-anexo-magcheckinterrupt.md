---
title: TRL-Handling — Anexo do 01, reanálise do SPT-MagCheckInterrupt e da interrupção da checagem de câmara
date: 2026-12-14
status: 🟡 Em revisão
authors: [Guilherme, Claude]
---

# Anexo do 01 — SPT-MagCheckInterrupt e checagem de câmara

> **Data:** 2026-12-14<br>
> **Status:** 🟡 Em revisão<br>
> **Responsáveis:** Guilherme, Claude<br>
> **Referências:** [01-reanalise-e-arquitetura.md](./01-reanalise-e-arquitetura.md)<br>

---

## Resumo

O Guilherme decidiu em 14/12/2026 trazer para o TRL-Handling a mecânica do `mods/SPT-MagCheckInterrupt/` (ozen-m,
licença MIT, fork 1.0.4 em `modded/`): durante a checagem do carregador, apertar R vai direto para a recarga, sem
devolver o carregador. O código vai ser **reescrito**, não copiado, com atenção a custo, defeitos e RAM. A mesma ideia
vale para a checagem de câmara: apertar a tecla de esvaziar a câmara durante a checagem executa a ação. **Tudo é
manual:** o jogador decide se aperta a próxima tecla; nada acontece sozinho.

- **Rede (✅ provado no código):** um jogador que observa e **não** tem o mod descarta a recarga que chega durante a
  checagem. A checagem do jogo (`GClass2038`, `references/eft-decompiled/Assembly-CSharp/EFT/Player.cs:11399-11570`)
  não encerra no `FastForward` (o da base é vazio, `:3727-3729`) e o `ReloadMag` dela é vazio (`:11482-11484`). A
  troca de carregador é aplicada pelas mãos em cada máquina (`:8790-8830`), então o observador fica com o carregador
  antigo. Conferido por amostra pelo Claude.
- **Pacotes do original:** o `ReloadCalledPacket` só serve para o observador repetir a mesma animação (cosmético); o
  `ConfigPacket` faz o host impor a config dele a todos, o que fere a regra "por jogador" (§5.1 item 7 do 01). Os
  dois obrigam o host e todos a ter o mod. **Descartar os dois.**
- **Caminho escolhido** (revisto às 21:05, com o mod obrigatório para todos): correção no receptor sempre ligada e um
  sinal de "recarga interrompida", para os outros verem a checagem e a mesma recarga encurtada (§2).
- **Checagem de câmara:** a troca da bala na câmara é operação de inventário que o FIKA já replica, então a
  interrupção é só local. Colocar a primeira bala com a câmara vazia não tem caminho no jogo; já é o H-016 (Manual
  Chambering).

### Termos criados nesta análise

**MCI-NN** — cada comportamento do SPT-MagCheckInterrupt, na tabela 1.<br>
**DEF-NN** — cada defeito ou ponto frágil do original, na tabela 3.<br>
**Janela de recarga** — o trecho da animação de checagem (padrão de 10% a 60% do tempo) em que o R vale.<br>
**Checagem silenciosa** — opção A: o jogador com o mod faz a checagem do carregador sem mandar ao FIKA o aviso de que
está checando; os outros nunca entram na checagem e recebem só a recarga, que roda normal.<br>
**Correção no receptor** — opção B: um patch em toda máquina faz a checagem de um jogador observado terminar quando
chega a recarga dele.

## 1. Comportamentos do original

Caminhos relativos a `mods/SPT-MagCheckInterrupt/modded/MagCheckInterrupt/`. Todos os patches ficam ligados o tempo
todo (`MagCheckInterrupt.cs:23-24`); nenhum roda por quadro, salvo o MCI-06 durante a checagem.

| ID | O que faz | Onde | Frequência | Veredito para a reescrita |
|---|---|---|---|---|
| MCI-01 | Troca a checagem do jogo por uma operação própria (armas de carregador externo, jogadores que não são IA) | `Patches/RunUtilityOpPatch.cs:21-44` | por checagem | **Manter a ideia** só no próprio personagem; o observado fica no fluxo do jogo |
| MCI-02 | Registra as operações novas na fábrica de operações da arma | `Patches/OperationFactoryPatch.cs:16-21` | 1 vez por arma, bots incluídos | **Manter**, só no próprio personagem |
| MCI-03 | Janela de recarga (R só vale entre 10% e 60% da animação) | `Components/MagCheckReloadOperation.cs:119-125` | por evento | **Manter** |
| MCI-04 | R na janela sai da checagem e entra na metade da animação de recarga, sem devolver o carregador; vale para recarga normal e rápida | `MagCheckReloadOperation.cs:130-187`; `Utils/AnimationUtil.cs:31-80` | por evento | **Manter a ideia**; estados da animação resolvidos por arma (H-013) |
| MCI-05 | Pula o disparo da animação de recarga por uma marca global de uso único | `Patches/ReloadAnimationPatch.cs`, `ReloadFastAnimationPatch.cs` | toda recarga de qualquer jogador | **Descartar a forma** (DEF-05) |
| MCI-06 | Desacelera a checagem (25% da velocidade entre 30% e 40%) | `MagCheckReloadOperation.cs:57-85` | por quadro, só durante a checagem | **Opcional e só local**; restaurar a velocidade no fim (DEF-03) |
| MCI-07 | Adia o painel de munição até a janela de recarga | `Patches/AmmoDetailsPatch.cs:25-48` | por checagem | **Juntar** com o MD-01 do StancesAndMobility num dono único do painel (H-011) |
| MCI-08 | Esconde o painel ao interromper | `AmmoDetailsPatch.cs:50-54` | por evento | **Manter**, no dono único do painel |
| MCI-09 | Troca de carregador pelo inventário durante a checagem (com o UIFixes) | `External/UIFixes.cs`; `Components/SwapReloadOperation.cs` (373 linhas copiadas do jogo) | por operação | **Fora da primeira versão** (DEF-07) |
| MCI-10 | Trata recarregar e checar na mesma tecla | `Patches/ReloadConflictPatch.cs`; `Utils/KeybindsUtil.cs` | por evento | **Descartar a forma** (DEF-06) |
| MCI-11 | Libera a recarga rápida durante a checagem | `Patches/CanQuickReloadPatch.cs:21-30` | só no comando | **Manter** |
| MCI-12 | No observador, a checagem termina quando chega a recarga | `MagCheckReloadOperation.cs:277-291` | por evento | **Manter só como correção no receptor** (opção B) |
| MCI-13 | `ReloadCalledPacket` (observador repete a animação) | `External/Fika.cs:54-63, 111-123` | por interrupção | **Descartar** |
| MCI-14 | `ConfigPacket` (host impõe a config; F12 do convidado fica travado) | `External/Fika.cs:66-109, 125-139`; `Utils/ConfigUtil.cs:149-214` | por conexão | **Descartar** (fere "por jogador"; DEF-09) |
| MCI-15 | FIKA opcional sem carregar o tipo dele | `MagCheckInterrupt.cs:26-33` | 1 vez | **Manter a técnica** |
| MCI-16 | Painel de depuração do animador | `Components/PlayerStateDebug.cs` | por quadro (só build de depuração) | **Descartar** |
| MCI-17 | Log quando a arma não tem o estado de checagem conhecido | `AnimationUtil.cs:100-105` | por interrupção | **Manter**, uma vez por modelo de arma |

## 2. Rede

| Opção | Como funciona | Quem precisa do mod | Custo |
|---|---|---|---|
| **A — checagem silenciosa** | O próprio personagem checa sem avisar o FIKA (só armas de carregador externo); a recarga chega aos outros com as mãos em repouso e roda normal | Só quem usa | Os outros não veem a animação de checagem. No observador, a checagem só muda o inventário em revólver e arma de várias câmaras (`Player.cs:5763-5766`), que ficam fora |
| **B — correção no receptor** | Patch sem config e sem pacote: no observado, a chegada da recarga encerra a checagem | Todos da raid | Quem não tiver o mod descarta a recarga; dá para exigir pela lista de mods do servidor FIKA (`Fika.Core/Main/Utils/FikaModHandler.cs:39-100`) |
| C — a do original | Dois pacotes próprios | Todos, host incluído | Descartar |

Recomendação revista às 21:05 de 14/12/2026, quando o Guilherme tornou o TRL-Handling obrigatório para todos na raid:
**B sempre ligada, mais um sinal "recarga interrompida"** no canal de rede do Handling, para os outros verem a mesma
recarga encurtada. A opção A sai, porque existia só para não exigir o mod dos outros. Decisão D-16 no 01. Nada disso
foi testado em raid; a primeira prova é o H-027.

## 3. Defeitos e pontos frágeis do original

| ID | Defeito | Evidência |
|---|---|---|
| DEF-01 | O vigia de 2,5 s do jogo some (o `Update` do mod não chama a base): se um evento da animação falhar, as mãos ficam presas na checagem | `Player.cs:11522-11546` × `MagCheckReloadOperation.cs:41-43` |
| DEF-02 | Abrir o inventário não pausa o vigia (base não chamada) | `MagCheckReloadOperation.cs:271-275` × `Player.cs:11512-11520` |
| DEF-03 | A velocidade da animação só volta a 1 no início da operação seguinte; trocar de arma ou terminar com a velocidade subindo deixa o repouso e o tiro lentos | `Player.cs:17966-17973`; `MagCheckReloadOperation.cs:88-105` |
| DEF-04 | Força velocidade 1 e apaga velocidade posta por outro sistema (o jogo usa velocidade própria ao sacar) | `Player.cs:13495-13497` |
| DEF-05 | Marca global de uso único para pular a animação de recarga: se ficar armada, pula a próxima recarga de qualquer jogador ou bot | `ReloadAnimationPatch.cs:12-32`; `AnimationUtil.cs:61-64` |
| DEF-06 | A marca do conflito de teclas pode ficar armada e engolir o próximo R | `ReloadConflictPatch.cs:13-32` |
| DEF-07 | Tirar o carregador sem pôr outro durante a checagem: o modelo do carregador não sai da arma (🔶) | `MagCheckReloadOperation.cs:259-268` |
| DEF-08 | Com arma fixa, o painel de munição nunca aparece | `AmmoDetailsPatch.cs:25-37`; `Player.cs:5776-5779` |
| DEF-09 | O convidado grava a config do host no arquivo dele; se o jogo fechar na raid, fica com a do host (🔶) | `Fika.cs:105-109, 132-139`; `ConfigUtil.cs:181-202` |
| DEF-10 | Usa "está em primeira pessoa" como "é o jogador local"; com câmera em terceira pessoa o pacote não sai | `AnimationUtil.cs:42` |
| DEF-11 | Host ou headless sem o mod: a primeira interrupção dá erro no host | `Fika.cs:82, 94-103` |
| DEF-12 | A recarga começa na metade da animação; eventos da primeira metade não disparam, e o Manual Chambering depende de eventos da recarga (🔶, testar com ferrolho aberto) | `TRL-StancesAndMobility/modded/Patches/ManualChamberingPatches.cs:1211, 2576` |

**Junto com o `MagCheckDelayPatch` do StancesAndMobility (MD-01):** o atraso soma (o original mostra o painel em 10% e
o MD-01 segura mais 1 s); e, ao interromper, o painel atrasado aparece depois com os números do carregador antigo
(`MagCheckDelayPatch.cs:105-121` só confere arma, vida e primeira pessoa). O mesmo vale para a checagem de câmara
(`ChamberCheckAmmoPatch.cs:27-40`). Regra: **um dono só do painel**, que cancela a revelação pendente quando a
checagem termina.

**RAM:** sem vazamento por raid no original; 2 closures por arma, bots incluídos; inscrições estáticas no FIKA
permanentes; a build de depuração segura o `Player` por referência estática.

## 4. Checagem de câmara com interrupção

- **Hoje:** a checagem de câmara (`Player.cs:5795-5835`) usa a mesma operação `GClass2038`; durante ela, as mãos
  recusam qualquer operação que mexe na arma (`Player.cs:13271-13282`, conferido), então a tecla de esvaziar a câmara
  falha com "hands controller can't perform this operation".
- **O que precisa (🔶, sem teste):** uma operação própria de checagem, só no próprio personagem, com janela; um
  prefix no comando de esvaziar a câmara que, dentro da janela, encerra a checagem e volta ao repouso
  (`Player.cs:11441-11449`) e deixa o comando seguir. No quadro seguinte a troca da bala roda (`Player.cs:7924-7960`).
- **Ponto aberto:** a animação continua no estado de checagem de câmara quando a troca da bala começa; pode faltar uma
  transição direta. Os nomes dos estados se extraem do bundle da arma.
- **Rede:** a troca da bala é operação de inventário replicada; no observador, se as mãos ainda estão na checagem, ela
  é confirmada sem animação (`Fika.Core/.../ObservedInventoryController.cs:290-305`). O inventário fica igual: **só
  local**.
- **Câmara vazia (pôr a primeira bala):** o jogo recusa (`Class1730.cs:887-890`; `Player.cs:7932-7936, 5962`). O
  StancesAndMobility faz isso com pacote próprio (`ManualChamberingPatches.cs:2658-2830`), que é o H-016 e a D-10.
  A interrupção só encerra a checagem e entrega o comando a esse dono, sem duplicar.

## Histórico de Alterações

| Data | Autor | Alteração |
|---|---|---|
| 2026-12-14 | Claude | Criação a partir da leitura do subagente; afirmações de rede conferidas por amostra |
| 2026-12-14 | Claude | Recomendação de rede revista com o mod obrigatório para todos (B + sinal) |
