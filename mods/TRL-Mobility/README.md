# TRL-Mobility

Mod TRL do corpo do personagem: velocidade de andar e correr, inércia, correr agachado, rastejar rápido, prender a respiração e oxigênio, velocidade de agachar e inclinar. Assume as partes de corpo do TRL-StancesAndMobility; a parte de arma fica com o TRL-Handling.

- Plano e decisões: [docs/01-reanalise-corpo-stancesandmobility.md](docs/01-reanalise-corpo-stancesandmobility.md)
- Backlog: [backlog/mod-backlog.md](backlog/mod-backlog.md)
- Chaves do F12: [PROPRIEDADES.md](PROPRIEDADES.md)

## Instalação

`BepInEx/plugins/TRL-Mobility/TRL-Mobility.dll`. Funciona na raid e no hideout; no menu não faz nada.

## FIKA

Obrigatório para todos na raid (host, headless e jogadores), com a mesma DLL: o servidor FIKA compara o GUID e o hash de cada mod da lista. Quem hospeda acrescenta `com.trl.mobility` na lista `client.mods.required` da configuração do servidor FIKA (`references/fika-server/FikaServer/Models/Fika/Config/FikaConfigClient.cs:68-72`). Os outros mods de cliente do grupo vão em `client.mods.optional`: com a lista preenchida, o FIKA recusa no boot todo mod de cliente fora de `required` e `optional`, e a DLL de cada um precisa ser a mesma para todos. Cada jogador decide no F12 quais mecânicas usa no próprio personagem.
