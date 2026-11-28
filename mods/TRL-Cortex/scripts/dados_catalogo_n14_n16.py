"""Gera N14/N15/N16-dados.json (texto do revisor para o formato enxuto) e roda o preenchimento.
Fonte de cada afirmação: leitura das condições de ativação e das decisões em references/eft-decompiled/Assembly-CSharp.
Descartável depois que os docs forem aprovados; fica no repositório como rastro."""
import json
import os
import subprocess
import sys

RAIZ = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", ".."))
DOCS = os.path.join(RAIZ, "mods", "TRL-Cortex", "docs", "EFT-NUCLEO")
PREENCHER = os.path.join(RAIZ, "mods", "TRL-Cortex", "scripts", "preencher_enxuto.py")

VANILLA = "ficar no vanilla (boss/evento); o Cortex não toca nesta camada"
FECH = ("descartar (artefato de compilação; não há o que copiar)")


def T(apelido, freq, texto, cortex=None):
    d = {"apelido": apelido, "freq": freq, "texto": texto}
    if cortex:
        d["cortex"] = cortex
    return d


def fechamento(onde, desc):
    return T("Fechamento do compilador", "Criado sob demanda por " + onde + ".",
             "Classe de fechamento gerada pelo compilador: " + desc + " Não é lógica de decisão.", FECH)


# ---------------------------------------------------------------- N14
n14 = {
    "resumo": (
        "Trinta e dois tipos de camadas de **seguidores e bosses** de Gluhar, Sanitar, Bully, Kojaniy, Boar e **Partisan** (mais quatro "
        "fechamentos do compilador). A família do **Partisan** é a mais elaborada: ele classifica o inimigo (`EBossPartisanEnemyType`: "
        "`BadSavage`, `ZeroSavage`…) e escolhe uma camada por tipo e por número de inimigos — fica à espreita (`moveStealthy`), planta minas "
        "perto do alvo (`plantMine`), luta contra um ou vários e usa arma branca. Os outros bosses têm camadas finas que reaproveitam a lógica "
        "de PMC/Killa (`GClass142`, `GClass62`, `GClass65`). **O que importa para o Cortex:** (a) bosses ficam no vanilla; (b) o Partisan mostra "
        "padrões de **tática por tipo de inimigo** (`PartisanEnemyType`, `EnemiesAtClosestsZone`) e de movimento furtivo que o Cortex pode "
        "imitar sem copiar; (c) `GClass135` (`StayAtPos`) é a patrulha parada compartilhada por 9 cérebros, inclusive os de evento. "
        "**Achados:** 1. ✅ O Partisan tem 9 camadas com prioridades de 50 a 110 (`PrtFMN` 110, `PrtPst` 100, `PrtZrSvg` 95, `PrtFight` 90, "
        "`PrtBadTrg` 85, `PrtMany` 80, `PrtStalk` 70, `PartisanMine` 60, `PartMineAll` 50): todas acima das camadas comuns, então o Partisan "
        "nunca cai no comportamento de Scav. 2. ✅ Minas: a camada adia 30 s quando o bot está sob fogo (`GClass123.cs:214-218`) e limpa o "
        "cache de minas se o inimigo andou mais de 80 m (`:219`, 6400 = 80²). 3. ✅ Sem laços pesados: as camadas consultam `EnemyInfo`, "
        "`MinesData` e pontos do grupo. 4. ✅ Nenhum patch de mod conhecido incide nestas classes."),
    "cortex": VANILLA,
    "tipos": {
        "GClass100": T("Segura ou cobre (alvo)", "A cada frame. Prioridade 40, cérebro `BossPartisan`.", "`HoldOrCoverTargetLayer` (`Name()` `HoldOrCoverT`, 66 linhas). Camada de baixa prioridade do Partisan quando há alvo e nenhum inimigo: fica em abrigo, cura se precisa (`heal`) e mantém a posição."),
        "GClass101": T("Segura ou cobre (luta)", "A cada frame. Prioridade 47, cérebros `FollowerGluharAssault`, `SectantPriest`, `SectantWarrior`.", "`HoldOrCoverFightLayer` (`Name()` `HoldOrCoverF`, 25 linhas, herda de `GClass100`). Mesma lógica de segurar ou cobrir, ativada em luta; só especializa a classe-mãe."),
        "GClass104": T("Kojaniy chefe: inimigo", "A cada frame. Prioridade 60, cérebro `BossKojaniy`.", "`BossKojaniyLayer` (`Name()` `KojaniyB_Enemy`, 87 linhas, herda de `GClass103`). Reação do chefe Kojaniy ao inimigo, delegada à classe-mãe `GClass103`; sem decisão própria."),
        "GClass105": T("Kojaniy seguidor: inimigo", "A cada frame. Prioridade 60, cérebro `FollowerKojaniy`.", "`FollowerKojaniyLayer` (`Name()` `FolKojEnemy`, 101 linhas, herda de `GClass103`). Mesma reação do chefe, para o seguidor."),
        "GClass106": T("Kojaniy alvo", "A cada frame. Prioridade 40, cérebros `BossKojaniy` e `FollowerKojaniy`.", "`KojaniyTargetLogicLayer` (`Name()` `Kojaniy Target`, 56 linhas, herda de `GClass102`). Quando há alvo e nenhum inimigo, segura posição ou corre ao abrigo (`holdPosition`, `runToCover`)."),
        "GClass121": T("Partisan vs. mau Scav", "A cada frame. Prioridade 85, cérebro `BossPartisan`.", "`PartisanBadSavageLayer` (`Name()` `PrtBadTrg`). Ativa quando há inimigo **fora da vista, não visto há 30 s** e o tipo de inimigo da lógica do chefe é `BadSavage` (`GClass121.cs:111-131`). Decisões: vai ao inimigo (`goToEnemy`), a um ponto (`goToPoint`), planta mina (`plantMine`), cura e corre ao abrigo."),
        "GClass123": T("Partisan planta mina (alvo)", "A cada frame, com trava de 30 s se levou tiro. Prioridade 60, cérebro `BossPartisan`.", "`PartisanPlantingTargetLayer` (`Name()` `PartisanMine`). Planta minas no caminho do inimigo: não ativa se está sob fogo (adia 30 s, `GClass123.cs:214-218`) e limpa o cache de minas quando o inimigo se afastou mais de 80 m do centro do cache (`:219`). Decisões: `goToPointTactical`, `plantMine`, `holdPosition`, `heal`."),
        "Class223": fechamento("`GClass123`", "filtro de ponto de grupo que aceita o ponto quando não há inimigo ou ele está a mais de 20 m (400 = 20², `GClass123.cs`)."),
        "GClass124": T("Partisan planta mina (todas)", "A cada frame, com trava de 30 s se levou tiro. Prioridade 50, cérebro `BossPartisan`.", "`PartisanPlantingTargetManyLayer` (`Name()` `PartMineAll`). Variante para quando ainda há minas não plantadas (`MinesData.HaveUnplanted`): planta em pontos táticos mesmo sem alvo definido (`!Memory.HaveGoal` devolve verdadeiro, `GClass124.cs:192-195`)."),
        "Class224": fechamento("`GClass124`", "mesmo filtro de ponto de grupo da `Class223` (aceita sem inimigo ou a mais de 20 m)."),
        "GClass126": T("Partisan luta (um)", "A cada frame. Prioridade 90, cérebro `BossPartisan`.", "`PartisanFightLayer` (`Name()` `PrtFight`, herda de `GClass125`). Ativa com inimigo se o bot levou tiro nos últimos 40 s, ou se viu o alvo há menos de 40 s, ou se o alvo está visível e atirável a menos de 200 m (`GClass126.cs:101-126`), e desliga se há mina em cache. Decisões: `attackMoving`, `dogFight`, `shootFromPlace`, `holdPosition`."),
        "GClass127": T("Partisan luta (vários)", "A cada frame (`method_20` recalcula a cada chamada). Prioridade 110, a maior do Partisan.", "`PartisanFightManyLayer` (`Name()` `PrtFMN`, 377 linhas). Luta contra vários inimigos: `ShallUseNow` roda `method_20()` e devolve o flag `Bool_4` (`GClass127.cs:321-333`). Decisões: `dogFight`, `holdPosition`, `runToCover`, `shootFromPlace`."),
        "Class222": fechamento("`GClass127`", "filtro que aceita o ponto a menos de 50 m (2500 = 50²) do inimigo, ainda não avistado e livre para este bot (`IsFreeById`)."),
        "GClass128": T("Partisan corpo a corpo", "A cada frame. Prioridade 95, cérebro `BossPartisan`.", "`PartisanZeroSavageLayer` (`Name()` `PrtZrSvg`). Ativa com inimigo, sem ter levado tiro há 40 s, com arma branca disponível e tipo de inimigo `ZeroSavage` (`GClass128.cs:175-194`). Decisões: `oneMeleeAttack`, `goToEnemy`, tiro, cura."),
        "GClass129": T("Partisan persegue", "A cada frame. Prioridade 100, cérebro `BossPartisan`.", "`PartisanPersuitLayer` (`Name()` `PrtPst`). Persegue o inimigo cujo `Id` ficou guardado (`Int_1 == GoalEnemy.Person.Id`, `GClass129.cs:139-146`). Decisões: `dogFight`, `runToCover`, `runToCoverZigZag`, `shootFromPlace`."),
        "GClass130": T("Partisan espreita (um)", "A cada frame. Prioridade 70, cérebro `BossPartisan`.", "`PartisanStalkeringLayer` (`Name()` `PrtStalk`). Espreitar: ativa com inimigo e flag `Bool_4`, exceto se o inimigo está dentro do BTR (`BtrState != Inside`, `GClass130.cs:267-274`). Decisões: `moveStealthy` (movimento furtivo), `suppressFire`, `holdPosition`, cura."),
        "GClass131": T("Partisan espreita (vários)", "A cada frame. Prioridade 80, cérebro `BossPartisan`.", "`PartisanStalkeringManyLayer` (`Name()` `PrtMany`). Espreitar com vários inimigos: exige `EnemiesAtClosestsZone() > 1` e mantém a ativação por 20 s (`Float_3 = Time.time + 20f`, `GClass131.cs:175-178`). Decisões: `moveStealthy`, `suppressFire`, `shootFromPlace`, `goToCoverPoint`."),
        "GClass135": T("Patrulha parada (StayAtPos)", "A cada frame. Prioridades 0, 5 e 11 conforme o cérebro; usada por 9 cérebros.", "`PatrolStayAtPositionLayer` (`Name()` `StayAtPos`, 331 linhas). Patrulha parada compartilhada: o bot vai a um ponto de cobertura, cura se precisa e fica em `holdPosition`. Usada por Kojaniy (chefe e seguidor), Partisan, KillaAgro, `None`, Oni, Prizrak, Sectant Predvestnik e Priest; base de `GClass136` (N16)."),
        "GClass143": T("Seguidor Bully protege", "A cada frame. Prioridade 60, cérebro `FollowerBully`.", "`FollowerBullyProtectLayer` (`Name()` `Follower bully`, 31 linhas, herda de `GClass142`, a `PmcLayer`). Só especializa a lógica de PMC para o seguidor do Reshala."),
        "GClass144": T("Segurança do Gluhar", "A cada frame. Prioridade 60, cérebros `BossGluhar` e `FollowerGluharProtect`.", "`FollowerGluharFightProtectLayer` (`Name()` `SecurityGluhar`, 157 linhas, herda de `GClass142`). Segurança do Gluhar: ataca em movimento, segura posição e atira do lugar (`attackMoving`, `holdPosition`, `shootFromPlace`)."),
        "GClass147": T("Sanitar chefe luta", "A cada frame. Prioridades 100 (`BossSanitar`) e 62 (`SctPredvst`).", "`BossSanitarFightLayer` (`Name()` `BossSanitarFight`, 84 linhas, herda de `GClass146`). Dá a decisão `healAnotherTarget` (curar um aliado) além da lógica da classe-mãe."),
        "GClass148": T("Sanitar seguidor luta", "A cada frame. Prioridade 62, cérebro `FollowerSanitar`.", "`FollowerSanitarFightLayer` (`Name()` `FlSanFight`, 83 linhas, herda de `GClass146`). Versão do seguidor; sem decisão própria."),
        "GClass149": T("Sanitar alvo", "A cada frame. Prioridade 22, cérebros `BossSanitar` e `FollowerSanitar`.", "`SanitarTargetLayer` (`Name()` `SanitarGoal`, 93 linhas). Sem inimigo, cura (`heal`) e usa estimulantes (`healStimulators`)."),
        "GClass49": T("Boar evita granada", "A cada frame. Prioridades 100 e 120, cérebros `BossBoar` e `None`.", "`BoarAvoidDangerLayer` (`Name()` `BoarGrenadeDanger`, 76 linhas, herda de `GClass48`, a `AvoidDangerLayer`). Versão da fuga de granada do Boar; filtra pontos de cobertura marcados `forFollowers`."),
        "Class211": fechamento("`GClass49`", "filtro estático em cache que aceita o ponto de cobertura marcado `ECoverPointSpecial.forFollowers`."),
        "GClass54": T("Boar chefe patrulha", "A cada frame. Prioridade 0, cérebro `BossBoar`.", "`BossBoarPatrolLayer` (`Name()` `BsBoarPatrol`, 15 linhas, herda de `GClass53`). Só especializa a patrulha do Boar."),
        "GClass56": T("Boar chefe luta", "A cada frame. Prioridade 50, cérebro `BossBoar`.", "`BoarFightAbstractLayer` (`Name()` `BossBoarFight`, 173 linhas, herda de `GClass55`). Luta do Boar: ataca em movimento com supressão (`attackMovingWithSuppress`), suprime (`suppressFire`) e segura posição."),
        "GClass57": T("Boar atirador inimigo", "A cada frame. Prioridade 30, cérebro `BoarSniper`.", "`BoarSniperEnemyLayer` (`Name()` `BoarSnEn`, 148 linhas, herda de `GClass55`). Atirador de elite do Boar: `dogFight`, cobertura e tiro do lugar."),
        "GClass59": T("Boar atirador alvo", "A cada frame. Prioridade 20, cérebro `BoarSniper`.", "`BoarSniperTargetLayer` (`Name()` `Boar sn tg`, 51 linhas). Sem inimigo, corre ao abrigo e segura posição."),
        "GClass60": T("Bully chefe", "A cada frame. Prioridade 60, cérebro `BossBully`.", "`BossBullyLayer` (`Name()` `Bully Layer`, 71 linhas). Camada do chefe Reshala; não tem decisão própria no arquivo (delegadas à classe-mãe)."),
        "GClass64": T("Gluhar como Killa", "A cada frame. Prioridade 55, cérebro `FollowerGluharAssault`.", "`GluharAsKillaLayer` (`Name()` `GluharKilla`, 34 linhas, herda de `GClass62`, a `BossKillaLayer`). Faz o seguidor assaltante do Gluhar usar a lógica de luta do Killa."),
        "GClass66": T("Gluhar chefe luta", "A cada frame. Prioridade 65, cérebro `BossGluhar`.", "`BossGluharFightLayer` (`Name()` `BossGlFight`, 141 linhas, herda de `GClass65`). Luta do chefe Gluhar; decisões vêm da classe-mãe."),
        "GClass67": T("Gluhar assaltante luta", "A cada frame. Prioridade 65, cérebro `FollowerGluharAssault`.", "`FollowerGluharAssaultFightLayer` (`Name()` `GluhAssKilla`, 266 linhas, herda de `GClass65`). Luta do seguidor assaltante: ataca em movimento, atira da cobertura ou do lugar, segura posição."),
        "GClass68": T("Gluhar batedor luta", "A cada frame. Prioridade 65, cérebro `FollowerGluharScout`.", "`FollowerGluharScoutFightLayer` (`Name()` `FlGlScout`, 39 linhas, herda de `GClass65`). Versão do batedor; sem decisão própria."),
        "GClass90": T("Gluhar alvo", "A cada frame. Prioridade 14, cérebro `FollowerGluharAssault`.", "`GluharTargetLayer` (`Name()` `GlGoal`, 137 linhas). Sem inimigo: vai ao ponto de cobertura, cura e segura posição."),
        "GClass91": T("Fica perto do chefe", "A cada frame. Prioridade 46, cérebro `FollowerGluharProtect`.", "`HoldNearBossLayer` (`Name()` `HoldNearBoss`, 92 linhas). O seguidor-segurança fica perto do chefe, cura e corre ao abrigo."),
    },
    "s4": ("Sem briefing do Gemini (dispensado). Perguntas do bloco: **(1) Alguma camada de boss é alvo de patch de mod?** Não. **(2) Qual família "
           "traz ideias táticas?** O Partisan (tipo de inimigo, espreita furtiva, minas). **(3) Custo?** Nada relevante: consultas a `EnemyInfo`, "
           "`MinesData` e pontos de grupo, sem laços pesados nem física por frame."),
    "s5": "nenhuma",
    "s6": ("1. ⚠️ HIPÓTESE: as classes-mãe `GClass102`, `GClass103`, `GClass125`, `GClass142`, `GClass146`, `GClass55`, `GClass65` ficam fora deste "
           "bloco; o que cada filha herda não foi lido aqui. 2. ❓ Partisan: o efeito em jogo da espreita e das minas não foi testado. 3. ✅ Nada vaza."),
}

# ---------------------------------------------------------------- N15
n15 = {
    "resumo": (
        "Dezesseis tipos de camadas de **Kolontay** (chefe e seguranças), **Zryachiy** (chefe, seguidor, paz e Ravange), o evento **Gifter** e "
        "quatro fechamentos do compilador. O Kolontay trata a invasão da área do chefe como caso à parte (`Kln_NIMH`: inimigo dentro da "
        "`AreaId` do chefe). O Zryachiy é o único boss que **deita e rasteja** (`lay`, `crawl`) e **se teletransporta entre coberturas** "
        "(`teleportToCover`). **O que importa para o Cortex:** (a) tudo fica no vanilla; (b) `teleportToCover` e `crawl` são decisões do jogo "
        "que o Cortex poderia reaproveitar em eventos; (c) a regra do Kolontay de reagir diferente ao inimigo dentro da área do chefe é um bom "
        "exemplo de **tática por zona**. **Achados:** 1. ✅ `GClass173` (Zryachiy verifica vizinhos) varre `BotsGroup.Neutrals` a cada 3 s "
        "(`GClass173.cs:40-`): custo pequeno (poucos neutros). 2. ✅ Nenhum patch de mod nestas classes."),
    "cortex": VANILLA,
    "tipos": {
        "GClass110": T("Kolontay luta", "A cada frame. Prioridade 65, cérebro `BossKolontay`.", "`BossKolontayFightLayer` (`Name()` `KolontayFight`, 410 linhas, herda de `GClass109`). Luta do chefe Kolontay (`ShallUseNow` = `HaveEnemy`): vai ao inimigo ou atira da cobertura."),
        "GClass111": T("Kolontay sozinho", "A cada frame. Prioridade 75, cérebro `BossKolontay`.", "`BossKolontaySoloFight` (`Name()` `KlnSolo`, 176 linhas, herda de `GClass109`). Só ativa com inimigo **e sem seguidores** (`Boss.Followers.Count == 0`, `GClass111.cs:112-118`): vai ao inimigo, corre até ele ou atira."),
        "GClass112": T("Segurança do Kolontay", "A cada frame (chama `FindBoss`). Prioridade 60, cérebro `KolonSec`.", "`FollowerKolontayFightProtectLayer` (`Name()` `SecurityKln`, 393 linhas, herda de `GClass108`). Segurança do Kolontay: procura o chefe a cada frame (`Gclass453_0.FindBoss()`, `GClass112.cs:229`) e, com inimigo e lógica de chefe, ataca em movimento, suprime e corre ao inimigo."),
        "GClass113": T("Kolontay assalto protege", "A cada frame. Prioridade 59, cérebro `FlKlnAslt`.", "`KolontayAssaultProtectLayer` (`Name()` `KolontayAP`, 28 linhas). Camada fina do seguidor assaltante; sem decisão própria."),
        "GClass114": T("Kolontay: inimigo em casa", "A cada frame. Prioridade 77, cérebros `BossKolontay`, `FlKlnAslt`, `KolonSec`.", "`KolontayEnemyNoAtMyHouse` (`Name()` `Kln_NIMH`, 151 linhas, herda de `GClass108`). Ativa quando o inimigo está **na área do chefe**: exige lógica de chefe, `BossLogic.AreaId` e `PlaceInfo.AreaId` do inimigo igual a ela (`GClass114.cs:92-`). Prioridade alta (77), acima da luta comum."),
        "GClass115": T("Kolontay força ataque", "A cada frame. Prioridade 60, cérebro `FlKlnAslt`.", "`KolontayForceAttackLayer` (`Name()` `KlnForceAtk`, 226 linhas, herda de `GClass108`). O assaltante só ativa se viu o inimigo nos últimos 5 s e, quando há chefe, se `BossLogic.AssaultCanKill` permite (`GClass115.cs:33-`): ataca em movimento, com supressão, ou vai ao inimigo."),
        "GClass116": T("Kolontay alvo", "A cada frame. Prioridades 45 e 9, três cérebros do Kolontay.", "`KolontayTargetLayer` (`Name()` `KlnTrg`, 91 linhas, herda de `GClass108`). Camada de alvo/posição sem inimigo, sem decisão própria no arquivo."),
        "GClass169": T("Zryachiy luta próxima", "A cada frame. Prioridade 50, cérebros `BossZryachiy` e `Fl_Zraychiy`.", "`ZryachiyCloseFightLayer` (`Name()` `CloseZrFight`, 79 linhas, herda de `GClass168`). Luta de perto: corre ao inimigo e atira do lugar."),
        "GClass170": T("Zryachiy luta (rastejando)", "A cada frame (`HaveEnemy`). Prioridade 40, cérebro `BossZryachiy`.", "`ZryachiyFightLayer` (`Name()` `ZryachiyFight`, 278 linhas, herda de `GClass168`). Luta do chefe: **deita** (`lay`), **rasteja** (`crawl`), cura, corre ao abrigo e **se teletransporta para outra cobertura** (`teleportToCover`). Escolhe o ponto entre os do mesmo `PlaceId` e acima de uma distância mínima (`Class229`)."),
        "Class229": fechamento("`GClass170`", "filtro que aceita o ponto do mesmo `PlaceId` guardado e mais distante que `sD` ao quadrado do bot."),
        "GClass171": T("Zryachiy seguidor luta", "A cada frame. Prioridade 40, cérebro `Fl_Zraychiy`.", "`ZryachiyFollowerFightLayer` (`Name()` `FlZryachFight`, 104 linhas, herda de `GClass168`). O seguidor deita, rasteja e corre ao abrigo."),
        "GClass172": T("Zryachiy patrulha deitado", "Sempre ativa (`ShallUseNow` = `true`). Prioridade 0, cérebros `BossZryachiy` e `Fl_Zraychiy`.", "`ZryachiyPatrolLayer` (`Name()` `LayingPatrol`, 216 linhas, herda de `GClass168`). Patrulha de repouso: deita, rasteja, teletransporta entre coberturas e cura."),
        "Class230": fechamento("`GClass172`", "cache estático de um `Action` vazio (`method_0` não faz nada)."),
        "GClass173": T("Zryachiy confere vizinhos", "`ShallUseNow` a cada frame; varre `Neutrals` a cada 3 s. Prioridade 30.", "`ZryachiyCheckCloseEnemiesLayer` (`Name()` `CheckZryachiy`, 112 linhas). A cada 3 s verifica os neutros do grupo a menos de 30 m (`GClass173.cs:40-`) e faz um gesto (`gesture`) para avisar."),
        "GClass89": T("Gifter (evento de Natal)", "A cada frame. Prioridade 70, cérebros `Gifter` e `PeaceZryachiy`.", "`GifterLayer` (`Name()` `Gifter`, 64 linhas). Evento de Natal: pega item (`botTakeItem`) e entrega presente (`doGiftChristmasEvent`)."),
        "GClass92": T("Kolontay fica perto do chefe", "A cada frame. Prioridade 46, cérebro `KolonSec`.", "`KolontayHoldNearBossLayer` (`Name()` `HoldNearBoss`, 25 linhas, herda de `GClass91`). Mesma ideia da `GClass91`, para o Kolontay."),
        "GClass93": T("Zryachiy paz patrulha", "A cada frame. Prioridades 0 e 1, cérebros `PeaceZryachiy` e `RavangeZryachiy`.", "`PeaceZryachiyPatrol` (`Name()` `Peace Zrch Prtl`, 134 linhas). Patrulha em paz: vai a pontos de cobertura não avistados (`!IsSpotted`) e segura posição."),
        "Class217": fechamento("`GClass93`", "filtro estático em cache que aceita pontos ainda não avistados (`!point.IsSpotted`)."),
        "GClass94": T("Ravange Zryachiy", "A cada frame (`HaveEnemy`). Prioridade 15, cérebro `RavangeZryachiy`.", "`RavangeZryachiyEnemy` (`Name()` `RavangeZryachiy`, 267 linhas). Zryachiy vingativo: corre ao inimigo, ataca com arma branca (`oneMeleeAttack`) e atira; escolhe pontos entre 15 e 50 m do inimigo (`Class218`)."),
        "Class218": fechamento("`GClass94`", "filtro que aceita o ponto a mais de 15 m e a menos de 50 m do inimigo (`GClass94.cs`)."),
    },
    "s4": ("Sem briefing do Gemini. **(1) Alguma camada é alvo de patch?** Não. **(2) O que há de reaproveitável?** Decisões do jogo pouco usadas: "
           "`teleportToCover`, `crawl`, `lay`; e a regra por zona do Kolontay. **(3) Custo?** Nada relevante (varredura de neutros a cada 3 s)."),
    "s5": "nenhuma",
    "s6": ("1. ⚠️ HIPÓTESE: as classes-mãe `GClass108`, `GClass109`, `GClass168`, `GClass91` ficam fora do bloco e não foram lidas aqui. "
           "2. ✅ Nada vaza. 3. ❓ Efeito em jogo de `teleportToCover` não testado."),
}

# ---------------------------------------------------------------- N16
n16 = {
    "resumo": (
        "Trinta tipos de **seitas** (Sectant Warrior, Priest, Predvestnik), **eventos** (Obdolbos, Halloween com **infectados/zumbis**, Natal, "
        "invocação do Priest), **Boar seguidores**, **BTR**, camadas de **teste/debug** e quatro fechamentos mais a enumeração `EZombieMode`. "
        "**Zumbis:** `GClass98` (`InfectedAttackLayer`, prioridade 61) ataca com `EZombieMode` `Slow`, `Fast` ou `Shooting` e usa `attackMoving`, "
        "`goToEnemyZigZag`, `oneMeleeAttack`; `Class101` (`InfectedTargetLayer`, 30) procura alvos dentro do raio do evento Halloween; "
        "`GClass99` patrulha (sempre ativa, prioridade 11). **Seitas:** o Priest tem `GrenSuicide` (150: se não tem seguidores e há inimigo, "
        "decide `grenadeSuicide`) e `RunAndHide` (120); o Warrior tem melee (70), `Run&Strike` (90) e tiro de supressão (80). "
        "**O que importa para o Cortex:** (a) tudo isso é evento/boss e fica no vanilla; (b) o único ponto de atenção é o cérebro `None` "
        "(infectados): se o Cortex tomasse todos os cérebros por `ShortName`, não pode capturar os de evento. **Achados:** 1. ✅ `Class102` "
        "(`InfectedWaitLayer`, prioridade 90) devolve sempre `false` em `ShallUseNow` (`Class102.cs:51`): camada **morta**, nunca ativa. "
        "2. ✅ `GClass164`/`GClass165` são camadas de **teste** (`TestLayer`, cérebro `BossTest`) e `GClass71` é a camada de **debug** (ID 1000, "
        "todas as decisões `debug*`) comum a todos os cérebros: código de desenvolvimento no jogo final. 3. ✅ Nenhum patch de mod conhecido nestas classes."),
    "cortex": VANILLA,
    "tipos": {
        "Class100": T("Obdolbos luta", "A cada frame (`HaveEnemy`). Prioridade 72, cérebro `Obdolbs`.", "`ObdolbosEventFightLayer` (`Name()` `ObdolbosFight`, 137 linhas). Luta do evento Obdolbos: `dogFight`, corrida em zigue-zague até o abrigo, tiro do lugar e `grenadeSuicide`."),
        "Class101": T("Infectado: alvo", "A cada frame. Prioridade 30, cérebro `None` (infectados).", "`InfectedTargetLayer` (`Name()` `InfectedTarget`, 183 linhas). Zumbi sem inimigo à vista: se não tem alvo principal registra o último ponto visto para a busca do grupo (`AddPointToSearch`, `Class101.cs:82-`), e quando tem alvo vai ao ponto respeitando o raio `TargetPointSearchRadiusLimit` do evento Halloween (`BotHalloweenWithZombies`)."),
        "Class102": T("Infectado: espera (morta)", "Nunca: `ShallUseNow` devolve `false` fixo (`Class102.cs:51`).", "`InfectedWaitLayer` (`Name()` `InfectedWait`, prioridade 90, 101 linhas). Camada registrada para os infectados, mas **nunca ativa**; a lógica de ir a ponto e segurar posição existe só no código.", "descartar (código morto)"),
        "GClass136": T("StayAtPos derivada", "A cada frame; mesma base da patrulha parada.", "Camada sem `Name()` próprio (120 linhas, herda de `GClass135`, `StayAtPos`). Variante da patrulha parada com cura, cobertura e `holdPosition`."),
        "GClass138": T("StayAtPos em prédio", "A cada frame. Prioridade 11, cérebro `SectantWarrior`.", "`PatrolStayAtPositionLayerWithIndoor` (nome não literal, 103 linhas). Patrulha parada com tratamento para ambiente interno."),
        "GClass140": T("Infectado: pedido de paz", "A cada frame. Prioridade 65, cérebro `None`.", "`InfectedPeacefulRequestLayer` (nome não literal, 25 linhas, herda de `GClass139`, a `PeacefulRequestLayer` do PMC/Scav). Especializa o pedido de paz para infectados."),
        "GClass151": T("Priest: granada suicida", "A cada frame. Prioridade 150, a maior desta família, cérebro `SectantPriest`.", "`HideAndSuicideLayer` (`Name()` `GrenSuicide`, 156 linhas, herda de `GClass150`). Ativa com inimigo **e sem seguidores** (`Boss.Followers.Count == 0`, `GClass151.cs:59-`): `grenadeSuicide`, corre ao abrigo, segura e atira."),
        "GClass152": T("Priest: corre e esconde", "A cada frame (`HaveEnemy`). Prioridade 120, cérebro `SectantPriest`.", "`RunAndHideFightLayer` (nome não literal, 273 linhas). O Priest corre ao abrigo e segura posição."),
        "GClass153": T("Warrior: corpo a corpo", "A cada frame. Prioridade 70, cérebro `SectantWarrior`.", "`SectantMeleeLayer` (nome não literal, 556 linhas, herda de `GClass150`). Ativa com inimigo e arma branca disponível (`Melee.HaveMelee`): ataca com `oneMeleeAttack`, corre ao abrigo em zigue-zague e segura posição (`GClass153.cs:140-`)."),
        "GClass154": T("Warrior: corre e ataca", "A cada frame (`GoalEnemy != null`). Prioridade 90, cérebro `SectantWarrior`.", "`SectantRunAndStrikeLayer` (`Name()` `Run&Strike`, 135 linhas, herda de `GClass150`). Corre ao abrigo e atira do lugar."),
        "GClass155": T("Warrior: supressão e tiro", "A cada frame (`method_14` decide). Prioridade 80, cérebro `SectantWarrior`.", "`SectantSupSootLayer` (nome não literal, 277 linhas, herda de `GClass150`). Ataca em movimento, vai ao inimigo, atira do lugar ou usa arma branca."),
        "GClass164": T("Camada de teste 1", "A cada frame. Prioridade 100, cérebro `BossTest`.", "`TestLayer` (`Name()` `TestLayer`, 60 linhas). Camada de desenvolvimento: só decide `suppressFire`.", "descartar (código de teste)"),
        "GClass165": T("Camada de teste 2", "A cada frame. Prioridade 80, cérebro `BossTest`.", "`TestSecondLayer` (`Name()` `TestLayer`, 60 linhas). Camada de desenvolvimento: só decide `holdPosition`.", "descartar (código de teste)"),
        "GClass52": T("Boar patrulha próxima", "A cada frame. Prioridade 20, cérebro `None`.", "`BoarClosePatrolLayer` (`Name()` `BoarClPatrol`, 145 linhas, herda de `GClass51`). Patrulha curta do Boar."),
        "GClass53": T("Boar patrulha", "A cada frame. Prioridade 20, cérebro `None`.", "`BoarPatrolLayer` (`Name()` `BoarPatrol`, 154 linhas, herda de `GClass51`). Patrulha do Boar; base de `GClass54` (N14)."),
        "GClass58": T("Boar seguidor luta", "A cada frame. Prioridade 50, cérebro `None`.", "`FollowerBoarFigthLayer` (`Name()` `FBoarFght`, 212 linhas, herda de `GClass55`). Seguidor do Boar: ataca em movimento, `dogFight`, corre ao inimigo ou à arma estacionária (`runToStationary`)."),
        "GClass61": T("Bully derivada", "A cada frame; sem `Name()` próprio.", "Camada de 26 linhas, herda de `GClass60`; sem decisão nem nome próprios."),
        "GClass69": T("BTR base", "A cada frame. Prioridade 10, cérebro `BTR`.", "`BaseBTRLayer` (`Name()` `BaseBTR`, 50 linhas). O blindado BTR segura posição e atira do lugar."),
        "GClass71": T("Camada de debug (ID 1000)", "Só com a chave de debug; comum a todos os cérebros (`BaseBrain.cs:17-28`).", "Camada de **debug** (260 linhas, sem `Name()` literal): conjunto de decisões `debug*` (`debugMove`, `debugShoot`, `debugLay`, `debugMeds`, `debugGrenade`…) que o jogo registra com ID 1000 em todo cérebro.", "descartar (ferramenta de desenvolvimento)"),
        "GClass72": T("Seguir jogador", "A cada frame enquanto segue.", "Camada de 87 linhas, sem `Name()` literal: decisões `followPlayer` e `goToEnemy`. É a camada do bot que segue um jogador por sinalizador (ver N12, `BotPlayerFollowData`)."),
        "GClass73": T("Roda de Natal (khorovod)", "A cada frame no evento.", "Camada de 60 linhas, sem `Name()` literal: decisão `khorovodChristmasEvent` (dança em roda do evento de Natal)."),
        "GClass74": T("Obdolbos patrulha", "A cada frame. Prioridade 10, cérebro `Obdolbs`.", "`ObdolbosEventPatrolLayer` (`Name()` `Obd Ptrl`, 134 linhas). Patrulha do evento: vai a pontos de cobertura não avistados, corre ao abrigo em zigue-zague e segura posição."),
        "Class214": fechamento("`GClass74`", "filtro estático em cache que aceita pontos ainda não avistados (`!point.IsSpotted`)."),
        "GClass82": T("Boar seguidor estacionário", "A cada frame. Prioridade 70, cérebro `None`.", "`FollowerBoarStationaryLayer` (`Name()` `BoarStationary`, 164 linhas, herda de `GClass81`). Seguidor que opera arma estacionária; usa a posição do inimigo (`Class212`)."),
        "Class212": fechamento("`GClass82`", "delegado que devolve a posição atual do inimigo (`enemy.CurrPosition`)."),
        "GClass85": T("Infectado: pedido de luta", "A cada frame. Prioridade 70, cérebro `None`.", "`InfectedFightRequestLayer` (nome não literal, 25 linhas, herda de `GClass84`, a `FightRequestLayer`). Especializa o pedido de luta para infectados."),
        "GClass96": T("Priest invoca", "A cada frame (`ShouldCast`). Prioridade 15, cérebro `Prst event`.", "`SectantPriestSummoning` (`Name()` `PrstSummon`, 75 linhas, herda de `GClass95`). Evento do Priest: ativa quando o gestor de invocação manda este bot lançar (`ShouldCast(BotOwner.Id)`, `GClass96.cs:62-`) e decide `summon`/`goToPoint`."),
        "GClass97": T("Priest invocador patrulha", "A cada frame. Prioridade 0, cérebro `Prst event`.", "`SummoningPriestPatrol` (`Name()` `PriestPatrol`, 99 linhas, herda de `GClass95`). Patrulha de repouso do Priest do evento."),
        "Class219": fechamento("`GClass97`", "filtro estático em cache que aceita pontos ainda não avistados (`!point.IsSpotted`)."),
        "GClass98": T("Infectado ataca (zumbi)", "A cada frame com inimigo (`method_17` decide). Prioridade 61, cérebro `None` (infectados).", "`InfectedAttackLayer` (nome não literal, 292 linhas). Camada de ataque do zumbi: usa `EZombieMode` (`Slow`, `Fast`, `Shooting`) e as decisões `attackMoving`, `goToEnemyZigZag`, `runToEnemyZigZag`, `oneMeleeAttack`, `shootFromPlace`, `holdPosition`."),
        "EZombieMode": T("Modos do zumbi", "Valor guardado em campo; lido a cada decisão.", "Enumeração com os três modos de zumbi: `Slow` (1), `Fast` e `Shooting` (`GClass98.cs`).", VANILLA),
        "GClass99": T("Infectado patrulha", "Sempre ativa (`ShallUseNow` = `true`). Prioridade 11, cérebro `None`.", "`InfectedPatrolLayer` (`Name()` `InfectedPatrol`, 90 linhas). Zumbi sem alvo: vai a um ponto de cobertura e segura posição."),
    },
    "s4": ("Sem briefing do Gemini. **(1) Há camada de zumbi relevante?** Sim: `GClass98`, `Class101`, `GClass99`, `GClass140`, `GClass85`, todas do cérebro de "
           "`ShortName` `None`. **(2) Alguma camada morta?** `Class102`. **(3) Código de desenvolvimento?** `GClass164`, `GClass165`, `GClass71`. "
           "**(4) Custo?** Nada relevante."),
    "s5": "nenhuma",
    "s6": ("1. ✅ `Class102.ShallUseNow` devolve `false` fixo (`Class102.cs:51`): camada morta. 2. ⚠️ HIPÓTESE: as classes-mãe `GClass95`, `GClass150`, `GClass51`, "
           "`GClass55`, `GClass81` ficam fora do bloco. 3. ❓ O comportamento em jogo dos infectados (Halloween) não foi testado."),
}


def rodar(nome_doc, nome_dados, dados):
    caminho_json = os.path.join(DOCS, nome_dados)
    json.dump(dados, open(caminho_json, "w", encoding="utf-8"), ensure_ascii=False, indent=1)
    r = subprocess.run([sys.executable, "-I", PREENCHER, os.path.join(DOCS, nome_doc), caminho_json], capture_output=True, text=True, encoding="utf-8")
    print(nome_doc, r.stdout.strip(), r.stderr.strip()[:300])


if __name__ == "__main__":
    sys.stdout.reconfigure(encoding="utf-8")
    rodar("N14-bosses-seguidores-partisan.md", "N14-dados.json", n14)
    rodar("N15-bosses-zryachiy-kolontay.md", "N15-dados.json", n15)
    rodar("N16-seitas-eventos-zumbis.md", "N16-dados.json", n16)
