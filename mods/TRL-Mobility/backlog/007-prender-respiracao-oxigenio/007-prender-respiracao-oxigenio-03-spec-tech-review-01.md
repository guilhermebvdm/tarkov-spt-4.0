# 007 · Review técnica 01 (independente)

**Mod:** TRL-Mobility
**Data:** 2026-12-14
**Revisor:** subagente independente, só leitura, sobre os itens 006 e 007 juntos (código 0.11.0); correções no 0.11.1

**Contadores deste item:** 🔴 1 · 🟡 2 · 🟢 4

| ID | Sev. | Evidência | Problema | Tratamento |
|---|---|---|---|---|
| R-11 | 🔴 | `Features/HoldBreathFeature.cs` | O jogo não solta a respiração quando o personagem morre: o batimento tocaria sem parar enquanto o jogador assiste aos amigos | ✅ A morte do próprio personagem encerra o gasto, o batimento e a barra, sem som de expirar |
| R-12 | 🟡 | `Features/HoldBreathFeature.cs` | Som carregado no hideout pode chegar vazio à raid (o mod antigo viu isso do menu para o hideout). Ficaria mudo até reiniciar o jogo | ✅ O som vazio é detectado e carregado de novo, ao entrar na sessão e ao prender a respiração |
| R-14 | 🟡 | `Features/HoldBreathFeature.cs` | O jogo apaga o painel de stamina 3 s depois da última mudança, e a barra de oxigênio sumiria junto | ✅ A barra tem visibilidade própria. Com a stamina em "Never" nas opções do jogo, ela não aparece |
| R-16 | 🟢 | `Features/HoldBreathFeature.cs` | Prender a respiração antes de os sons carregarem deixava sem batimento | ✅ O batimento começa quando o carregamento termina |
| R-17 | 🟢 | `Features/HoldBreathFeature.cs` | Uma falha no carregamento desligava o som até reiniciar e deixava sons soltos na memória | ✅ Cada arquivo é tratado em separado; até três tentativas por sessão |
| R-18 | 🟢 | `Features/HoldBreathFeature.cs` | Sem aviso de que o StancesAndMobility soma o gasto e dobra os sons | ✅ Aviso no log com o nome das opções a desligar nele |
| R-19 | 🟢 | `Features/HoldBreathFeature.cs` | Se a imagem da barra estivesse direto no painel, a cópia levaria o painel inteiro; e a cópia podia ficar com a cor de exausto | ✅ Nesse caso copia só a imagem; a cor é sempre a normal |

Conferido certo pelo revisor: o gasto extra entra e sai corretamente, também quando o oxigênio acaba; a recuperação volta pela regra do jogo; ligar e desligar os três recursos em qualquer ordem não deixa sobra; não há alocação por quadro.

As correções não passaram por nova revisão independente e não foram testadas em jogo.

## Histórico

| Data | Evento |
|---|---|
| 2026-12-14 | Review criada e correções aplicadas (0.11.1) |
