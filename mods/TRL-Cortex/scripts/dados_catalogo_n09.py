"""N09 v2 (cérebros): texto do revisor, formato enxuto, reescrito na rodada de checagem 3 (2026-11-01) sobre fatos extraídos do
código. Substitui o texto do Gemini, que descrevia métodos e chamadas inexistentes. Cada afirmação aqui foi lida no código."""
import os
import re
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from dados_catalogo_n14_n16 import DOCS, FECH, T, fechamento, rodar  # noqa: E402

# ---- tabela 00a: papéis, ShortName e camadas por cérebro (gerada por script, verificada)
info = {}
cur = None
for l in open(os.path.join(DOCS, "00a-tabela-cerebros-camadas.md"), encoding="utf-8"):
    m = re.match(r"## `(\w+)` — (.+?) — ShortName `(.*?)`", l)
    if m:
        cur = m.group(1)
        info[cur] = {"alias": m.group(2), "short": m.group(3), "papeis": "", "camadas": []}
        continue
    m = re.match(r"Papéis: (.*?) · arquivo", l)
    if m and cur:
        info[cur]["papeis"] = m.group(1)
        continue
    m = re.match(r"\| (\d+) \| `(\w+)` \| (\w*) \| (.+?) \| (.+?) \| (.+?) \|", l)
    if m and cur:
        info[cur]["camadas"].append((int(m.group(5)) if m.group(5).lstrip("-").isdigit() else -1, m.group(3) or m.group(2)))


def base(nome):
    i = info[nome]
    cs = sorted(i["camadas"], reverse=True)
    topo = ", ".join("%s (%d)" % (a, p) for p, a in cs[:3])
    return "Papéis: %s. `ShortName` `%s`. %d camadas próprias (as comuns 1000 e 501–507 vêm do `BaseBrain`); as de maior prioridade: %s." % (
        i["papeis"], i["short"], len(cs), topo)


def B(nome, apelido, extra, freq="Criado uma vez por bot em `StandartBotBrain.Activate`; sem código por frame.", cortex=None):
    return T(apelido, freq, "`%s` (%s). %s %s" % (nome, info[nome]["alias"], base(nome), extra), cortex)


FRAME = "Criado uma vez por bot; o `ManualUpdate` sobrescrito roda a cada frame."
VAN = "ficar no vanilla (cérebro de boss/evento); o Cortex não toca nele"

tipos = {
    "BossKnightBrainClass": B("BossKnightBrainClass", "Cérebro Knight", "O `EventsPriority` devolve `GClass671(-1, 75, 55, 76)` (`BossKnightBrainClass.cs:67-70`); `ForceRecalcShootPos` (`:72`) repassa à camada de luta do Knight (`Gclass80_0.ForceRecalcShootPos()`, `:74`, N13).", cortex=VAN),
    "BossKojaniyBrainClass": B("BossKojaniyBrainClass", "Cérebro seguidor do Kojaniy", "Guarda o chefe com `SetBossKojaniy` (`:64`) e propaga `SetCorePosition` (`:69`).", cortex=VAN),
    "ExUsecBrainClass": T("Cérebro Rogue (ExUsec)", "Criado uma vez por bot; o `ManualUpdate` sobrescrito roda a cada frame.",
        "`ExUsecBrainClass` (Rogue). " + base("ExUsecBrainClass") + " No construtor assina `GetPlayer.BeingHitAction += method_26` (`:143`) e `BotEventHandler.OnBeingHit += method_17` (`:151`); `method_11` assina `OnPlayerEnter`/`OnPlayerExit` das zonas (`:209-210`) e `BotsGroup.OnEnemyRemove` (`:213`). O `ManualUpdate` (`:189-196`) chama a base e quatro métodos próprios (`method_16`, `method_19`, `method_23`, `method_20`) todo frame. **Defeito:** o `Dispose` (`:439`) cancela `OnBeingHit` e `BeingHitAction` (`:442-443`) e chama `method_27` (`:449`), que **assina de novo** `OnPlayerEnter`/`OnPlayerExit` com `+=` (`:455-456`) em vez de `-=`; só `OnEnemyRemove` sai com `-=` (`:459`).", VAN),
    "Class233": fechamento("`ExUsecBrainClass`", "delegado que devolve a posição atual do inimigo (`enemy.CurrPosition`, `ExUsecBrainClass.cs:12-19`)."),
    "Class234": fechamento("`ExUsecBrainClass`", "delegado que devolve a posição atual do inimigo de um par chave-valor (`enemyInfo.Value.CurrPosition`)."),
    "GClass310": B("GClass310", "Cérebro Arena", "Se o bot é chefe (`Boss.IamBoss`), assina `OnKill += method_6` (`GClass310.cs:63`); a única desinscrição está dentro do próprio callback (`:86`), então só ocorre se o evento disparar.", cortex=VAN),
    "GClass311": B("GClass311", "Cérebro assalto em grupo", "O construtor recebe `withPursuit` (`GClass311.cs:49`); só com ele ligado cria a camada condicional de perseguição (`:70`). Não assina eventos.", cortex=VAN),
    "GClass312": B("GClass312", "Cérebro Boar chefe", "Só monta as camadas (`GClass312.cs:22`).", cortex=VAN),
    "GClass313": B("GClass313", "Cérebro Boar atirador", "Só monta as camadas (`GClass313.cs:22`).", cortex=VAN),
    "GClass314": B("GClass314", "Cérebro Bully chefe", "Só monta as camadas (`GClass314.cs:28`).", cortex=VAN),
    "GClass315": T("Cérebro Killa agressivo", FRAME,
        "`GClass315` (Killa agressivo, evento Labirinto). " + base("GClass315") + " Lê `BotsMinotaurLabirint.ControlPosition` (`GClass315.cs:57`) e mantém um `GClass25(10f, method_6)` (`:43`) que o `ManualUpdate` (`:70-74`) atualiza todo frame; `method_6` (`:76`) procura jogadores com inventário aberto a até 2 m dessa posição. **Não chama `BotsMinotaurLabirint.Init`** (só `GClass318` e `GClass364` chamam).", VAN),
    "GClass316": T("Cérebro Partisan", FRAME,
        "`GClass316` (Partisan). " + base("GClass316") + " Assina `Memory.OnGoalEnemyChanged += method_6` (`GClass316.cs:97`); `method_6` (`:109`) chama `MinesData.CacheAllInRadius(GoalEnemy.CurrPosition, 50f)` (`:113`) com intervalo de 180 s (`:111`). O `Dispose` cancela a inscrição (`:125`). O `ManualUpdate` (`:104`) só chama a base.", VAN),
    "Class231": fechamento("`GClass316`", "delegado estático em cache que devolve sempre `true` (`GClass316.cs:11-21`)."),
    "GClass317": B("GClass317", "Cérebro Sanitar chefe", "Expõe `ForceRecalcShootPos` (`GClass317.cs:71`). Não assina eventos.", cortex=VAN),
    "GClass318": T("Cérebro Tagilla agressivo", "Criado uma vez por bot; eventos disparam na morte.",
        "`GClass318` (Tagilla agressivo, Labirinto). " + base("GClass318") + " Chama `BotsMinotaurLabirint.Init(owner, BotsController)` (`GClass318.cs:34`) e assina `GetPlayer.OnIPlayerDeadOrUnspawn += method_6` (`:35`); `method_6` avisa `TagillaDeath` (`:54`); o `Dispose` cancela (`:59`).", VAN),
    "GClass319": B("GClass319", "Cérebro Tagilla", "Só monta as camadas (`GClass319.cs:31`).", cortex=VAN),
    "GClass320": B("GClass320", "Cérebro de teste", "Cérebro de desenvolvimento (`BossTest`), com as camadas de teste do N16 (`GClass320.cs:16`).", cortex="descartar (código de teste)"),
    "GClass321": B("GClass321", "Cérebro Zryachiy chefe", "Só monta as camadas (`GClass321.cs:28`).", cortex=VAN),
    "GClass322": B("GClass322", "Cérebro Scav amaldiçoado", "Monta as camadas do `cursedAssault` (`GClass322.cs:46`).", cortex=VAN),
    "GClass324": T("Cérebro infectados (zumbis)", FRAME,
        "`GClass324` (infectados). " + base("GClass324") + " **`ShortName` calculado em runtime** (`GClass324.cs:171-180`): `InfectedSlow`, `InfectedFast`, `InfectedShooting` ou `Zombie[?]` conforme o modo do zumbi (por isso a tabela `00a` mostra `None`). A camada de ataque `GClass98` nasce com prioridade 61 (`:87`); chama `Loyalty.MarkAsCanBeFreeKilled()` (`:99`) e assina `HalloweenGameEvent.OnCallAction += method_7` (`:95`, cancelado em `:201`). O `ManualUpdate` (`:102-114`) troca para a arma branca quando o modo não é `Shooting` e a mão não segura o item da bainha. `method_7` (`:161`) recebe o chamado da horda: define a perseguição ativa (`SetActivePursuit`) e adiciona o ponto à busca do grupo (`AddPointToSearch(position, 1000f, Owner)`). `GetZombieModeByDifficulty` (`:150`) escolhe o modo pela dificuldade.", VAN),
    "Class232": fechamento("`GClass324`", "dois filtros usados ao escolher ponto de spawn da horda: `method_0` aceita jogador que seja inimigo do bot (ou humano) e `method_1` aceita o ponto longe de todos os jogadores (`sDistTooClose`) e do ponto de referência (`GClass324.cs:14-41`)."),
    "GClass325": B("GClass325", "Cérebro Obdolbos", "Só monta as camadas do evento (`GClass325.cs:19`).", cortex=VAN),
    "GClass329": B("GClass329", "Cérebro seguidor BigPipe", "Só monta as camadas (`GClass329.cs:31`).", cortex=VAN),
    "GClass330": T("Cérebro seguidor BirdEye", FRAME,
        "`GClass330`. " + base("GClass330") + " O `ManualUpdate` (`GClass330.cs:62`) apenas chama a base.", VAN),
    "GClass331": B("GClass331", "Cérebro seguidor do Boar", "O construtor recebe `closePatrol` (`GClass331.cs:37`) e o `ShortName` devolve o campo `String_0`, `\"FlBoarCl\"` ou `\"FlBoarSt\"` (`:57`, `:62`, `:70`): é por isso que a tabela `00a` mostra `None`.", cortex=VAN),
    "GClass332": B("GClass332", "Cérebro seguidor Bully", "Só monta as camadas (`GClass332.cs:37`).", cortex=VAN),
    "GClass333": B("GClass333", "Cérebro seguidor Sanitar", "Guarda o chefe com `SetBossSanitar` (`GClass333.cs:85`) e expõe `ForceRecalcShootPos` (`:80`).", cortex=VAN),
    "GClass334": B("GClass334", "Cérebro seguidor Tagilla", "Só monta as camadas (`GClass334.cs:34`).", cortex=VAN),
    "GClass335": B("GClass335", "Cérebro seguidor Zryachiy", "Só monta as camadas (`GClass335.cs:28`).", cortex=VAN),
    "GClass336": T("Cérebro Gifter (Natal)", "Criado uma vez por bot; eventos disparam sob demanda.",
        "`GClass336` (Gifter). " + base("GClass336") + " Assina `ItemTaker.OnItemTaken += method_6` (`GClass336.cs:71`) e `BotEventHandler.OnKill += method_7` (`:72`); o `Dispose` cancela os dois (`:114-115`), e `method_7` também cancela `OnKill` (`:103`).", VAN),
    "GClass338": B("GClass338", "Cérebro Gluhar chefe", "Só monta as camadas (`GClass338.cs:31`).", cortex=VAN),
    "GClass339": T("Cérebro Gluhar assaltante", "Criado uma vez por bot; evento dispara uma vez.",
        "`GClass339`. " + base("GClass339") + " `method_6` (`GClass339.cs:100`), sem chefe guardado, usa `BossToFollow` se já existe (`SubFindBoss`, `:106`) ou assina `BotFollower.OnBossFinded += method_7` (`:110`); o callback se cancela (`:118`). `SetBoss` está em `:92`.", VAN),
    "GClass340": T("Cérebro Gluhar segurança", "Criado uma vez por bot; evento dispara uma vez.",
        "`GClass340`. " + base("GClass340") + " Mesmo mecanismo da `GClass339`: `OnBossFinded += method_7` (`GClass340.cs:93`) cancelado no próprio callback (`:101`).", VAN),
    "GClass341": T("Cérebro Gluhar batedor", FRAME,
        "`GClass341`. " + base("GClass341") + " O `ManualUpdate` (`GClass341.cs:83-90`) roda `method_11` a cada 2 s: decide quando o batedor ataca pelas distâncias `GLUHAR_FOLLOWER_SCOUT_DIST_START_ATTACK` e `_END_ATTACK` (`:160`, `:176`) e consulta os seguidores do chefe (`:182`). Assina `OnScoutWannaAttack += method_8` no objeto do chefe (`:117`) **sem remover**; `OnBossFinded` sai no callback (`:136`).", VAN),
    "GClass342": B("GClass342", "Cérebro Killa", "Só monta as camadas (`GClass342.cs:25`).", cortex=VAN),
    "GClass343": T("Cérebro Kolontay chefe", "Criado uma vez por bot; eventos disparam sob demanda.",
        "`GClass343`. " + base("GClass343") + " Assina `Memory.OnGoalEnemyChanged += method_8` (`GClass343.cs:55`), `Melee.OnTryHit += method_6` (`:56`) e `GetPlayer.BeingHitAction += method_9` (`:71`); o `Dispose` cancela os três (`:124-126`). `method_8` silencia as falas por 30 s (`BotTalk.SetSilence(30f)`, `:103`); o bot provoca com a fala `Toxic` (`:15`, `:92`).", VAN),
    "Class235": fechamento("`GClass343`", "ação que faz o bot falar `EPhraseTrigger.Toxic` imediatamente (`GClass343.cs:9-17`)."),
    "GClass344": T("Cérebro Kolontay assaltante", "Criado uma vez por bot.",
        "`GClass344`. " + base("GClass344") + " Assina `Memory.OnGoalEnemyChanged += method_6` (`GClass344.cs:61`) e **não tem `Dispose`**; o publicador é a memória do próprio bot, então não vaza. `method_7` (`:108`) avisa a lógica do chefe (`MyAssaultCheckProtect`) quando o inimigo visto pessoalmente está a menos de 25 m; `SetProtect` (`:117`) repassa o modo de proteção às camadas `GClass115` e `GClass113`.", VAN),
    "GClass345": T("Cérebro Kolontay segurança", "Criado uma vez por bot; evento dispara sob demanda.",
        "`GClass345`. " + base("GClass345") + " Assina `OnGoalEnemyChanged += method_6` (`GClass345.cs:46`), cancelado no `Dispose` (`:92`); `method_6` silencia as falas por 30 s (`:76`).", VAN),
    "GClass346": B("GClass346", "Cérebro atirador (Marksman)", "Só monta as camadas (`GClass346.cs:22`).", cortex=VAN),
    "GClass347": T("Cérebro Zryachiy em paz", "Criado uma vez por bot; evento dispara sob demanda.",
        "`GClass347`. " + base("GClass347") + " Assina `OnKill += method_6` (`GClass347.cs:40`); `method_6` (`:48`) só age se o morto é este bot: marca o assassino como atacante por lealdade (`SetAttackByLoyalityScav`) e o adiciona como inimigo em todos os grupos com a causa `EBotEnemyCause.gifterKill`. Cancela a inscrição no callback (`:63`) e no `Dispose` (`:74`).", VAN),
    "GClass348": T("Cérebro PMC BEAR", "Criado uma vez por bot.",
        "`GClass348`. " + base("GClass348") + " **Assina `BotEventHandler.OnBeingHit += method_6` (`GClass348.cs:83`) sem nunca cancelar** (não tem `Dispose`): todo BEAR já criado, vivo ou morto, roda `method_6` a cada acerto da raid (I-03). `method_6` (`:91`) chama `Loyalty.TryAddDamagedScavToHashSet(victim)` (`:95`). Se o bot é chefe, também assina `OnKill += method_7` (`:81`), cancelado só dentro do callback (`:113`).", "ficar no vanilla; corrigir a inscrição `OnBeingHit` (I-03) se o Cortex assumir PMC"),
    "GClass349": T("Cérebro PMC genérico", "Criado uma vez por bot.",
        "`GClass349`. " + base("GClass349") + " Se o bot é chefe, assina `OnKill += method_6` (`GClass349.cs:76`), cancelado só dentro do callback (`:99`). Não assina `OnBeingHit`.", VAN),
    "GClass350": T("Cérebro PMC USEC", "Criado uma vez por bot.",
        "`GClass350`. " + base("GClass350") + " Idêntico ao BEAR: **`OnBeingHit += method_6` sem cancelamento** (`GClass350.cs:83`, sem `Dispose`) e `OnKill += method_7` só para chefe (`:81`, cancelado no callback `:113`). `method_6` (`:91`) chama `Loyalty.TryAddDamagedScavToHashSet(victim)` (`:95`).", "ficar no vanilla; corrigir a inscrição `OnBeingHit` (I-03) se o Cortex assumir PMC"),
    "GClass351": B("GClass351", "Cérebro Zryachiy vingativo", "Só monta as camadas (`GClass351.cs:25`).", cortex=VAN),
    "GClass352": T("Cérebro Priest (evento)", "Criado uma vez por bot; evento dispara na saída de membros.",
        "`GClass352`. " + base("GClass352") + " Assina `BotsGroup.OnMemberRemove += method_6` (`GClass352.cs:42`), cancelado no `Dispose` (`:58`); `method_6` chama `BotHalloweenEvent.FirstContact()` (`:53`). Lê o círculo do evento (`AIPlaceInfoHalloweenCircle`, `:43`).", VAN),
    "GClass353": B("GClass353", "Cérebro Oni", "Só monta as camadas (`GClass353.cs:25`).", cortex=VAN),
    "GClass354": T("Cérebro BTR atirador", FRAME,
        "`GClass354` (atirador do BTR). " + base("GClass354") + " Chama `Loyalty.MarkAsCanBeFreeKilled()` no construtor (`GClass354.cs:32`). O `ManualUpdate` (`:59`) aponta a torre do BTR (`BTRTurret.targetPosition`) para a **cabeça do inimigo visível** e a zera sem alvo, todo frame; sem `BtrVehicle` marca `Bool_0` e para.", VAN),
    "GClass355": T("Cérebro padrão (Assault)", "Criado uma vez por bot; evento dispara na saída de membros.",
        "`GClass355` (padrão de Scav e papéis sem cérebro próprio). " + base("GClass355") + " Assina `BotsGroup.OnMemberRemove += method_6` (`GClass355.cs:101`); `method_6` se cancela (`:106`) e o `Dispose` também (`:115`).", "cérebro de Scav e padrão: candidato a ser tomado pela camada hospedeira do Cortex (decisão do desenho, ver N07/N08)"),
    "GClass357": B("GClass357", "Cérebro Kojaniy chefe", "Propaga `SetCorePosition` (`GClass357.cs:57`).", cortex=VAN),
    "GClass360": T("Cérebro cultista guerreiro", FRAME,
        "`GClass360` (Sectant Warrior). " + base("GClass360") + " `Subscribe()` (`GClass360.cs:156-163`) assina seis eventos do bot (`OnGoalEnemyChanged`, `OnBulletNear`, `BeingHitAction`, `OnPeaceChange`, `OnSpottedByHit`, `ShootData.OnTriggerPressed`); `SetBoss` (`:166-170`) assina `DiedEvent` e `OnLeave` do sacerdote; o `Dispose` (`:318-341`) cancela todos. O `ManualUpdate` (`:184-202`) reativa o ataque com atraso, a cada 2 s recalcula se está em ambiente interno (`method_6`, `:225`), troca para o modo Ravange após 30 s de corre-e-ataca e chama `CultistEventsClass.ManualUpdate()` todo frame.", VAN),
    "Class237": fechamento("`GClass360`", "delegado estático em cache que devolve sempre `true` (`GClass360.cs:11-21`)."),
    "GClass361": T("Cérebro cultista Predvestnik", FRAME,
        "`GClass361`. " + base("GClass361") + " Assina `Boss.OnFollowerStatusChange += method_6` (`GClass361.cs:64`), cancelado no `Dispose` (`:130`). Quando o bot fica sem seguidores, `method_7` (`:96`) ativa a camada 1 se tem granada (`Grenades.HaveGrenade`) ou registra erro. O `ManualUpdate` (`:72`) roda `method_8` (`:108-125`): com o flag `Bool_0` ligado e sem inimigo-alvo, a cada 5 s tornaria visíveis (`SetVisible(true)`) os inimigos a menos de 30 m. **Nada neste arquivo escreve `Bool_0`** (campo público, só lido em `:110`), então a rotina parece inerte (⚠️ HIPÓTESE: pode ser ligada de fora).", VAN),
    "GClass362": T("Cérebro cultista Priest", FRAME,
        "`GClass362` (Sectant Priest). " + base("GClass362") + " Assina `Boss.OnFollowerStatusChange += method_7` (`GClass362.cs:91`), cancelado no `Dispose` (`:169`); sem seguidores, `method_8` (`:135`) ativa a camada 1 se tem granada. O `ManualUpdate` (`:99-108`) roda `method_9` (`:147`) todo frame e `method_6` a cada 2 s (`:120`: marca `Bool_0` se está em ambiente interno e avisa as camadas). `method_9`: com `Bool_0` e sem inimigo-alvo, a cada 5 s torna visíveis os inimigos a menos de 30 m (`SetVisible(true)`).", VAN),
    "Class236": fechamento("`GClass362`", "delegado estático em cache que devolve sempre `true` (`GClass362.cs:12-22`)."),
    "GClass363": B("GClass363", "Cérebro cultista Prizrak", "Guarda o chefe com `SetBoss` (`GClass363.cs:62`) e propaga `SetCorePosition` (`:52`).", cortex=VAN),
    "GClass364": T("Cérebro Tagilla ajudante", "Criado uma vez por bot.",
        "`GClass364` (ajudante agressivo, Labirinto). " + base("GClass364") + " Chama `BotsMinotaurLabirint.Init(owner, BotsController)` no construtor (`GClass364.cs:34`).", VAN),
}

n09 = {
    "resumo": (
        "Cinquenta cérebros (um por tipo de bot) mais sete fechamentos do compilador. Cada cérebro é uma estratégia de camadas (`BaseBrain`) criada uma vez por bot em "
        "`StandartBotBrain.Activate`: o construtor registra as camadas com `method_0(id, camada, activeOnStart)` e a tabela [00a](00a-tabela-cerebros-camadas.md) lista todas, com "
        "prioridade e `Name()`. **Nesta versão (reescrita na rodada de checagem 3, 2026-11-01) cada frase foi lida no código**; a versão anterior descrevia métodos que não existem. "
        "**O que importa para o Cortex:** o Cortex toma o cérebro padrão (`GClass355`) e os de PMC (`GClass348`/`349`/`350`) pela camada hospedeira; os demais ficam no vanilla. "
        "**Achados:** 1. ✅ Dez cérebros sobrescrevem `ManualUpdate` (roda por frame): `ExUsecBrainClass`, `GClass315`, `GClass316`, `GClass324`, `GClass330`, `GClass341`, `GClass354`, "
        "`GClass360`, `GClass361`, `GClass362`; os mais carregados são o Rogue (4 métodos por frame), os cultistas e o BTR (aponta a torre para a cabeça do alvo). "
        "2. ✅ **`GClass348` (BEAR) e `GClass350` (USEC) assinam `BotEventHandler.OnBeingHit += method_6` e não têm `Dispose`**: todo PMC já criado (vivo ou morto) roda o callback a cada acerto "
        "da raid (`GClass348.cs:83`, `GClass350.cs:83`). O `OnKill` desses e de `GClass310`/`349` só é cancelado dentro do próprio callback (`GClass348.cs:113`, `GClass349.cs:99`, `GClass310.cs:86`). "
        "3. ✅ **O `Dispose` do Rogue faz `+=` em vez de `-=`** nas zonas do mapa (`ExUsecBrainClass.cs:455-456`). "
        "4. ✅ `GClass344` (Kolontay assaltante) assina `OnGoalEnemyChanged` da memória do próprio bot sem `Dispose` (`GClass344.cs:61`): sem vazamento. `GClass341` (Gluhar batedor) assina "
        "`OnScoutWannaAttack` na lógica do chefe e nunca remove (`GClass341.cs:117`): o chefe segura o batedor até acabar a raid (mesmo padrão do I-18; poucos objetos). "
        "5. ✅ O `ShortName` dos infectados (`GClass324`) e do seguidor do Boar (`GClass331`) é calculado em runtime; a tabela `00a` mostra `None` para os dois. "
        "6. ✅ O Priest (`GClass362`) torna visíveis (`SetVisible(true)`) os inimigos a menos de 30 m a cada 5 s quando está em ambiente interno e sem alvo (`GClass362.cs:120-125`, `:147-160`); o Predvestnik (`GClass361`) tem a mesma rotina, mas nada no arquivo liga o flag (`Bool_0`, só lido em `GClass361.cs:110`). É um sentido do boss, "
        "não percepção normal. 7. ✅ Só `GClass316` (Partisan) chama `MinesData.CacheAllInRadius` entre os cérebros (`GClass316.cs:113`); a camada `GClass130` também. "
        "8. ✅ **Cultistas (I-05):** `GClass360` cria um `CultistEventsClass` (`GClass360.cs:129`) e o atualiza por frame (`:200`), mas o `Dispose` do cérebro (`:318-345`) não chama o `Dispose` dele "
        "(nenhuma chamada em todo o código); `CultistEventsClass.method_2` (`CultistEventsClass.cs:46-51`) assina `BotEventHandler.OnBeingHit += method_4` toda vez que roda para um humano com o amuleto "
        "(a cada 5 s), sem cancelar a assinatura anterior."),
    "cortex": VAN,
    "tipos": tipos,
    "s4": ("Sem briefing do Gemini. **(1) Quais cérebros têm código por frame?** Os dez do achado 1. **(2) Quais assinam eventos globais sem cancelar?** `GClass348` e `GClass350` "
           "(`OnBeingHit`) e o Rogue (`+=` no `Dispose`). **(3) Há cérebro com `ShortName` calculado?** `GClass324` e `GClass331`."),
    "s5": "nenhuma",
    "s6": ("1. ✅ Reescrita: o texto anterior do N09 afirmava que `GClass361`/`GClass362` chamam `CacheAllInRadius` e `CalcActionNextFrame`, que `Class236` devolve `info.HaveSeenPersonal`, "
           "que `GClass311`/`347`/`348`/`349`/`350` chamam `Loyalty.MarkAsCanBeFreeKilled()` e que a camada de ataque dos infectados tem prioridade 80: nada disso está no código. "
           "2. ⚠️ HIPÓTESE: as camadas e os subsistemas chamados pelos cérebros estão nos outros blocos; aqui só se descreve o cérebro. 3. ❓ Efeito em jogo de `SetVisible(true)` nos cultistas não testado."),
}

if __name__ == "__main__":
    sys.stdout.reconfigure(encoding="utf-8")
    rodar("N09-cerebros.md", "N09-dados.json", n09)
