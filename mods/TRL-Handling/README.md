# TRL-Handling

Mod do Tarkov Red Line para tudo o que se faz com a arma na mão (posturas, pose, mira, recarga, checagens). Substitui, aos poucos, a metade de arma do TRL-StancesAndMobility.

- **SPT:** 4.0.13 · **EFT:** 0.16.9 · **GUID:** `com.trl.handling`
- **Estado:** 0.4.0: base (H-001), parte de servidor (H-034), dono da postura (H-002) e motor de pose (H-003). A postura move a arma com uma transição simples; as curvas entram no H-004. Nada testado em jogo ainda.
- **Onde age:** raid e hideout. Fora deles, nenhum patch de mecânica fica ligado.

## Instalação: duas partes

- **Cliente:** `TRL-Handling.dll` em `BepInEx/plugins/TRL-Handling/` (cada jogador e o headless).
- **Servidor:** `TRL-Handling.Server.dll` e a pasta `config/` (com `values.json`) em `SPT/user/mods/TRL-Handling/` do servidor SPT. No FIKA, só no servidor do host.

A parte de servidor guarda os valores essenciais das mecânicas (curvas e posições-base) e os envia ao cliente. Sem ela, o cliente carrega, mas as mecânicas ficam desligadas e o jogo segue normal. As escolhas de cada jogador (F12, chaves, ajuste fino) ficam no próprio cliente.

## Obrigatório na raid FIKA

Todos na raid (host, headless e jogadores) precisam do mod, com a **mesma DLL**. Quem hospeda o servidor FIKA põe `com.trl.handling` em `Client.Mods.Required` da config do servidor e **todos os outros mods de cliente do grupo** em `Required` ou `Optional`: com a lista preenchida, o FIKA recusa qualquer mod de cliente fora dela, e recusa no boot do jogo quem tiver uma DLL diferente.

As mecânicas são opcionais por jogador: a chave `Enable Mod (Global)` e as chaves de cada mecânica valem só para o seu personagem. Você continua vendo os outros usarem as mecânicas.

## Convivência com o TRL-StancesAndMobility

Guia de quais chaves do F12 do StancesAndMobility desligar: [docs/02-convivencia-stancesandmobility.md](docs/02-convivencia-stancesandmobility.md).

## Chaves do F12

Ver [PROPRIEDADES.md](PROPRIEDADES.md). O log de cada parte do mod começa com `[TRL-Handling][H-NNN]`; como filtrar está em [docs/03-testes-em-jogo.md](docs/03-testes-em-jogo.md).
