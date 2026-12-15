# TRL-Handling — Propriedades do F12

Chaves do painel F12 (BepInEx ConfigurationManager). Arquivo de config: `BepInEx/config/com.trl.handling.cfg`.

| Seção | Chave | Tipo | Padrão | Faixa | Avançada | Tooltip (pt-BR) |
|---|---|---|---|---|---|---|
| `1. General` | `Enable Mod (Global)` | bool | `true` | — | — | Chave geral. Desligada, nenhuma mecânica do TRL-Handling age no seu personagem; você continua vendo os outros jogadores usarem as mecânicas. Vale na hora, também no meio da raid. |
| `9. Debug` | `Cost Overlay` | bool | `false` | — | sim | Mostra na tela o custo de cada recurso do mod em ms por quadro (média e pico) e o total contra a meta de 0,05 ms. Só aparece na raid e no hideout. |
| `9. Debug` | `Dev Test Resource` | bool | `true` | — | — | Só na build de desenvolvimento (Debug): recurso de teste que liga e desliga sem efeito no jogo. Não existe na build Release. |
| `9. Debug` | `Dev Test Resource Fails` | bool | `false` | — | — | Só na build de desenvolvimento (Debug): faz o recurso de teste falhar ao ligar. Não existe na build Release. |
