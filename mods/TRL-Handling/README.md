# TRL-Handling

Mod do Tarkov Red Line para tudo o que se faz com a arma na mão (posturas, pose, mira, recarga, checagens). Substitui, aos poucos, a metade de arma do TRL-StancesAndMobility.

- **SPT:** 4.0.13 · **EFT:** 0.16.9 · **GUID:** `com.trl.handling`
- **Estado:** 0.1.0, só a base (item H-001). Nenhuma mecânica de arma ainda.
- **Onde age:** raid e hideout. Fora deles, nenhum patch de mecânica fica ligado.

## Obrigatório na raid FIKA

Todos na raid (host, headless e jogadores) precisam do mod, com a **mesma DLL**. Quem hospeda o servidor FIKA põe `com.trl.handling` em `Client.Mods.Required` da config do servidor e **todos os outros mods de cliente do grupo** em `Required` ou `Optional`: com a lista preenchida, o FIKA recusa qualquer mod de cliente fora dela, e recusa no boot do jogo quem tiver uma DLL diferente.

As mecânicas são opcionais por jogador: a chave `Enable Mod (Global)` e as chaves de cada mecânica valem só para o seu personagem. Você continua vendo os outros usarem as mecânicas.

## Convivência com o TRL-StancesAndMobility

Guia de quais chaves do F12 do StancesAndMobility desligar: [docs/02-convivencia-stancesandmobility.md](docs/02-convivencia-stancesandmobility.md).

## Chaves do F12

Ver [PROPRIEDADES.md](PROPRIEDADES.md).
