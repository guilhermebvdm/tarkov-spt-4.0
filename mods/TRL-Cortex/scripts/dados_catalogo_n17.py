"""Texto do revisor para o N17 (classes-mãe das camadas de boss), formato enxuto. Ver dados_catalogo_n14_n16.py."""
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from dados_catalogo_n14_n16 import FECH, T, fechamento, rodar  # noqa: E402

VAN = "ficar no vanilla (classe-base de boss); o Cortex não toca nela"

n17 = {
    "resumo": (
        "Dezesseis classes **abstratas** que são a base das camadas de boss dos blocos N13–N16 (os \"pais\" que faltavam do grupo C0) e dois "
        "fechamentos do compilador. Elas fornecem o que as camadas filhas compartilham: **como cada decisão termina** (`End*`: `EndRunToCover`, "
        "`EndHoldPosition`, `EndShootFromPlace`…), escolha de ponto de cobertura (`FindPoint`) com regras do boss (ponto \"para seguidores\", "
        "\"perto do chefe\", \"mesmo lugar\") e dados da lógica de chefe. **O que importa para o Cortex:** (a) tudo fica no vanilla; (b) o padrão de "
        "**fim de decisão por condição** (`End*` devolve `AICoreActionEndStruct` com um motivo textual) é o jeito do jogo de interromper ações, e o "
        "Cortex precisa oferecer o equivalente nos seus nós; (c) a **formação de seguidores por ângulo** da `GClass51` (seguidor `i` de `n` ocupa "
        "`i/n × 360°` em torno do chefe, `GClass51.cs:85-105`) é um padrão simples e barato de formação. **Achados:** 1. ✅ Todas as inscrições de "
        "evento destas classes são desfeitas no `Dispose` (`GClass102.cs:78`/`:114`, `GClass146.cs:223-225`/`:1013-1015`, `GClass168.cs:65`/`:210`): sem "
        "vazamento. 2. ✅ `GClass157` repete a contagem de inimigos do Killa (`GClass62`): mesmos limites `KILLA_*`, com cache de 3 s (`GClass157.cs:33-59`). "
        "3. ✅ `GClass146.DEBUG_ALWAYS_NOASK_HEAL = true` (`GClass146.cs:111`) é um flag de depuração ligado no jogo final: força `healByAnother = false`, "
        "então o Sanitar nunca pede cura a outro por esse caminho (`GClass146.cs:852`). 4. ✅ `GClass109` (Kolontay) aplica `AddMisfireEffect(5f)` na arma do "
        "inimigo a menos de 10 m ao fim do golpe corpo a corpo, no máximo a cada 4 s (`GClass109.cs:54-66`, `AddMisfireEffect` em `:63`): mecânica de boss. 5. ✅ `GClass168.method_14` "
        "(Zryachiy) aplica dano de bala direto no colisor da cabeça do alvo, sem projétil, com penetração 100 se `lethal` (`GClass168.cs:95-129`)."),
    "cortex": VAN,
    "tipos": {
        "GClass102": T("Base Kojaniy (cuidar de posições)", "Instanciada pelas filhas `GClass103`/`GClass106`; `FindPoint` roda a cada busca de cobertura.", "`GClass102`, abstrata (`BaseLogicLayerSimpleAbstractClass`). Monta o conjunto de **posições a vigiar** (`GetCarePos`): sem ataque e sem inimigo vigia a posição de cuidado; com inimigo que sumiu há mais de `KOJANIY_TAKE_CARE_ABOULT_ENEMY_DELTA`, vigia essa posição e a última do inimigo. Assina `OnThrowRequest` do chefe (`:78`) e cancela no `Dispose` (`:114`). Filhas deixam `ShallAttack` abstrato."),
        "GClass103": T("Kojaniy: fim das decisões", "Cada `End*` roda a cada frame enquanto a decisão correspondente está ativa.", "`GClass103`, abstrata, 484 linhas, herda de `GClass102`. Reúne as condições de término das decisões do grupo do Kojaniy (`EndRunToCover`, `EndHoldPosition`, `EndGoToCoverPoint`, `EndAttackMoving`, `EndLayNode`…) e as noções de \"todos prontos\" (`IAmReady`, `IsEverybodyRun`) e \"cobertura boa para correr\" (`IsCoverGoodForRun`)."),
        "GClass108": T("Base Kolontay (fim de decisões)", "`End*` a cada frame enquanto a decisão está ativa.", "`GClass108`, abstrata, 90 linhas. Condições de término de `dogFight` e `runToCover` para o grupo do Kolontay."),
        "GClass109": T("Kolontay: corpo a corpo", "`End*` a cada frame; o golpe é tentado quando `Float_8 < Time.time`.", "`GClass109`, abstrata, herda de `GClass108`. Mantém a luta corpo a corpo do Kolontay: usa `oneMeleeAttack` se não há mais de um inimigo a menos de 30 m visto nos últimos 20 s (`method_17`), e ao fim do golpe aplica **`AddMisfireEffect(5f)`** na arma do inimigo a menos de 10 m (`GClass109.cs:54-66`, `AddMisfireEffect` em `:63`), com 15 s de intervalo antes do próximo golpe."),
        "GClass125": T("Base Partisan (falas e fim)", "A cada frame quando a filha decide.", "`GClass125`, abstrata, 71 linhas. Base das camadas do Partisan: provoca por voz a cada 15–60 s (`method_13`), fala `LowKarmaAttack` se a karma do alvo é menor que 0,5 (`method_14`) e define que `EndRunToCover` termina sob fogo, em cobertura, sem poder correr ou com cobertura avistada."),
        "GClass146": T("Base Sanitar (cura e cobertura)", "Camada ativa: `GetDecision` a cada frame. Cura checada a cada 5 s.", "`GClass146`, abstrata, **1018 linhas**. Base do chefe e do seguidor Sanitar: usa analgésico ao ativar (`DoPainKiller`), tem regra de **duas coberturas** (`SANITAR_TWO_COVER_TACTIC`), decide entre se curar sozinho, pedir a outro (se HP do peito < 52%) ou ficar perto do chefe, e escolhe pontos por finalidade (`FindPointForStay`, `FindPointForHeal`, `FindPointNearBoss`, abstrato `FindPointForFight`). Zonas \"Sanatorium\" mudam o raio (3 m contra 8 m, `GClass146.cs:198-225`). O flag de depuração `DEBUG_ALWAYS_NOASK_HEAL` está ligado (`:111`)."),
        "GClass150": T("Utilitário de lugar (seitas)", "Chamado sob demanda pelas filhas de seita.", "`GClass150`, abstrata, 42 linhas. Funções estáticas `GetPlaceId` e `UpdatePlaceInfo`: o \"lugar\" (`PlaceId`/`AreaId`) do bot é o do chefe, se segue um, ou o seu próprio. Usada pela `GClass151`–`GClass155` (seitas)."),
        "GClass157": T("Base Tagilla (contagem de inimigos)", "Cache de 3 s; recalcula percorrendo `EnemyInfos`.", "`GClass157`, abstrata, 64 linhas. Base das camadas do Tagilla: `method_13` conta os inimigos a menos de `KILLA_DITANCE_TO_BE_ENEMY_BOSS` e com diferença de altura menor que `KILLA_Y_DELTA_TO_BE_ENEMY_BOSS`, e liga \"atacar de qualquer jeito\" se algum está a menos de `KILLA_ONE_IS_CLOSE` (`GClass157.cs:33-59`), com cache de 3 s. É a mesma regra do Killa (`GClass62`)."),
        "GClass167": T("Base Zryachiy (lógica de chefe)", "Resolvida uma vez e guardada.", "`GClass167`, abstrata, 31 linhas. Guarda a `ZyriachyBossLogicClass`: do próprio bot, se é o chefe, ou do chefe que ele segue."),
        "GClass168": T("Zryachiy: teleporte e dano direto", "Assina o gatilho no construtor; `End*`/decisão a cada frame.", "`GClass168`, abstrata, 226 linhas, herda de `GClass167`. Base das camadas do Zryachiy: no construtor escolhe o **lugar** (`AIPlaceInfoLogicZryachiy`) de chefe ou de seguidor, assina `ShootData.OnTriggerPressed` (`:65`, cancelado em `:210`) e tem as regras de **teleporte** (`BOSS_ZRYACHIY_MIN_DIST_TO_TELEPORT`, nevoa `POSSIBLE_FOG`). `method_14` **aplica dano de bala direto no colisor da cabeça do alvo**, com penetração 100 se letal (`GClass168.cs:95-129`)."),
        "Class228": fechamento("`GClass168.method_14`", "delegado estático em cache que seleciona o colisor da cabeça (`BodyPartType == Head`) entre os colisores do jogador-alvo (`GClass168.cs:18-24`)."),
        "GClass50": T("Base Boar (lugar do chefe)", "Constrói no construtor; sem custo contínuo.", "`GClass50`, abstrata, 73 linhas. No construtor guarda a posição, acha o lugar do Boar (`AIPlaceInfoLogicBoar`) e conta os pontos de cobertura marcados `forFollowers` e `forBoss`: só usa cobertura \"de seguidor\" se há mais de 10 e mais de 5 (`Bool_4`)."),
        "Class210": fechamento("`GClass50` (construtor)", "filtros de ponto de cobertura marcados `forFollowers` e `forBoss` que pertencem ao grupo de conexão do bot."),
        "GClass51": T("Boar: patrulha e formação", "`ShallUseNow` sempre `true`; `GetDecision` a cada frame.", "`GClass51`, abstrata, 210 linhas, herda de `GClass50`. Base das patrulhas do Boar: cura se precisa, **opera arma estacionária** se pode (`runToStationary`/`shootFromStationary`), senão segura posição em cobertura. Define a **formação**: o chefe sorteia um deslocamento aleatório; o seguidor `i` de `n` ocupa o ângulo `i/n × 360°` em torno do chefe a uma distância aleatória (`GClass51.cs:85-105`)."),
        "GClass55": T("Base Boar (luta e cobertura)", "`FindPoint` a cada busca de cobertura.", "`GClass55`, abstrata, 81 linhas, herda de `GClass50`. Escolhe a cobertura do Boar: reaproveita o ponto atual se ainda é livre para o bot; senão busca por distância ao centro (a posição do bot se está a menos de 50 m do lugar, ou o lugar), com filtro `forFollowers` para seguidores, e tenta de novo como \"esconder\" se não achar (`GClass55.cs:19-50`)."),
        "GClass65": T("Base Gluhar (trem)", "Define o boss uma vez.", "`GClass65`, abstrata, 55 linhas, herda de `GClass62` (Killa). `SetBoss` guarda o chefe e, se há trem (`HaveTrainInfo`), sorteia um ponto dentro de 30% da caixa do trem como ponto de referência."),
        "GClass76": T("Base BirdEye (ponto de tiro)", "`method_13` a cada decisão.", "`GClass76`, abstrata, 183 linhas. Base das camadas do BirdEye: `method_13` procura um ponto de tiro com visão do inimigo, vai até ele (`runToCover`) e espera (`holdPosition`, `waitFroEnemy`) quando já está no ponto (`GClass76.cs:30-60`)."),
        "GClass95": T("Base Priest (lógica de invocação)", "Propriedade lida sob demanda, com `try/catch`.", "`GClass95`, abstrata, 35 linhas. Expõe a lógica de invocação (`GClass444`) do chefe ou do chefe que o bot segue; engole qualquer exceção ao procurá-la e devolve `null` (`GClass95.cs`)."),
    },
    "s4": ("Sem briefing do Gemini. **(1) Há vazamento nas classes-mãe?** Não: toda inscrição é desfeita. **(2) Há lógica reaproveitável?** A formação de "
           "seguidores por ângulo (`GClass51`) e o padrão `End*` com motivo textual. **(3) Há defeito?** O flag de depuração `DEBUG_ALWAYS_NOASK_HEAL` ligado "
           "(`GClass146.cs:111`)."),
    "s5": "nenhuma",
    "s6": ("1. ✅ `GClass146.DEBUG_ALWAYS_NOASK_HEAL = true` (`:111`) torna a pergunta de cura por outro sempre falsa (`method_28`). 2. ⚠️ HIPÓTESE: o corpo "
           "completo de `GClass146` (1018 linhas) e de `GClass103` (484) foi lido em partes (cabeçalho, `OnActivate`, `method_28`, `Dispose`); as árvores `End*` não "
           "foram conferidas uma a uma. Para o Cortex isso não importa (bosses no vanilla). 3. ❓ Efeito em jogo de `AddMisfireEffect` do Kolontay e do dano direto do "
           "Zryachiy não testado."),
}

if __name__ == "__main__":
    sys.stdout.reconfigure(encoding="utf-8")
    rodar("N17-classes-mae-bosses.md", "N17-dados.json", n17)
