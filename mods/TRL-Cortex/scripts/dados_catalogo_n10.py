"""N10 v2 (nós, executores de decisão): reescrito na rodada de checagem 3 (2026-11-01) sobre o código. Substitui o texto do Gemini,
em que 22 de 91 títulos de seção traziam o nome da decisão errado e o corpo descrevia inicializações que não existem.
Decisão, linha do `case` e ciclo de instanciação saem da fábrica `BotActionNodesClass.cs` (mecânico); a descrição vem das partes n10_parteN.py."""
import os
import re
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from dados_catalogo_n14_n16 import DOCS, FECH, T, fechamento, rodar  # noqa: E402
from n10_parte1 import P1  # noqa: E402
from n10_parte2 import P2  # noqa: E402
from n10_parte3 import P3  # noqa: E402
from n10_parte4 import P4  # noqa: E402
from n10_parte5 import P5  # noqa: E402

RAIZ = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", ".."))
FABRICA = os.path.join(RAIZ, "references", "eft-decompiled", "Assembly-CSharp", "BotActionNodesClass.cs")
SRC = os.path.join(RAIZ, "references", "eft-decompiled", "Assembly-CSharp")

# ---- fábrica: decisão -> nó (linha do case) e quais são criadas no spawn (ActionsList)
linhas = open(FABRICA, encoding="utf-8", errors="ignore").read().split("\n")
mapa, dec = {}, None
for i, l in enumerate(linhas, 1):
    m = re.search(r"case BotLogicDecision\.(\w+):", l)
    if m:
        dec = (m.group(1), i)
        continue
    m = re.search(r"return new (\w+)\(bot\);", l)
    if m and dec:
        mapa.setdefault(m.group(1), []).append(dec)
        dec = None
spawn = set(re.findall(r"smethod_0\(dictionary, BotLogicDecision\.(\w+), bot\)", "\n".join(linhas)))


def alias(c):
    t = open(os.path.join(SRC, c + ".cs"), encoding="utf-8", errors="ignore").read().split("\n")[0]
    m = re.search(r"\]\s*(\S+)\s*$", t)
    return m.group(1) if m else c


def base(c):
    t = open(os.path.join(SRC, c + ".cs"), encoding="utf-8", errors="ignore").read()
    # aceita construtor primário: "class GClass215(BotOwner bot) : GClass200<GClass26>(bot)" (rodada 5)
    m = re.search(r"class\s+%s(?:<[^>]*>)?(?:\([^)]*\))?\s*:\s*([\w<>, ]+?)(?:\(|\s+where|\s*\{|\r|\n)" % c, t)
    return m.group(1).strip() if m else "?"


desc = {}
for p in (P1, P2, P3, P4, P5):
    desc.update(p)

VAN = "ficar no vanilla (executor de decisão); o Cortex só escolhe qual decisão pedir e, quando precisar, substitui o nó"
tipos = {}
for c, texto in desc.items():
    ds = mapa.get(c)
    if ds:
        partes = []
        for d, ln in ds:
            ciclo = "criado no spawn (`ActionsList`)" if d in spawn else "criado sob demanda (`CreateNode`)"
            partes.append("decisão `%s` (`BotActionNodesClass.cs:%d`), %s" % (d, ln, ciclo))
        cab = "`%s` (%s), herda de `%s`; %s. " % (c, alias(c), base(c), "; ".join(partes))
        freq = "A cada frame enquanto a decisão `%s` dura; %s." % (ds[0][0], "criado no spawn" if ds[0][0] in spawn else "criado sob demanda")
    else:
        cab = "`%s` (%s), herda de `%s`; não é um nó: é um parâmetro de decisão. " % (c, alias(c), base(c))
        freq = "Criado pelas camadas a cada decisão que o usa."
    tipos[c] = T(alias(c), freq, cab + texto, VAN if ds else "ficar no vanilla (dado de decisão)")

tipos["Class114"] = fechamento("`GClass192`", "dois filtros estáticos em cache sobre itens: `method_0` aceita item de raridade `Superrare` e `method_1` de raridade `Rare` (`GClass192.cs:15-`).")
tipos["Class115"] = fechamento("`GClass205`", "delegado estático em cache de uma ação vazia (`method_0` não faz nada) (`GClass205.cs:11-`).")
tipos["Class116"] = fechamento("`GClass205`", "callback com os valores capturados `recalcTime` e `withShoot`: ao receber um ponto de navegação faz o bot falar `OnFight` com atraso de grupo (`BotTalk.TrySay`), grava o instante e reavalia o recálculo do destino (`GClass205.cs:23-`).")
tipos["Class119"] = fechamento("`GClass296`", "delegado que devolve a posição do objeto de cena capturado (`tr.transform.position`) (`GClass296.cs:11-`).")
tipos["Class120"] = fechamento("`GClass299`", "callback que remove, do controlador de faca (`Melee.KnifeController.ComboPlanning`), o próprio delegado do combo de depuração (`GClass299.cs:10-`).")
tipos["Class1007"] = fechamento("`GClass308`", "dois filtros estáticos em cache sobre marcadores de depuração: `method_0` aceita o marcador `BotShootPosition` (`GClass308.cs:12-`).")

# ---- tabela decisão -> nó (verificada contra a fábrica)
tab = ["| Decisão (`BotLogicDecision`) | Nó | `case` | Criação |", "|---|---|---|---|"]
for c, ds in sorted(mapa.items(), key=lambda kv: min(d[1] for d in kv[1])):
    for d, ln in ds:
        tab.append("| `%s` | `%s` | `BotActionNodesClass.cs:%d` | %s |" % (d, c, ln, "spawn (`ActionsList`)" if d in spawn else "sob demanda (`CreateNode`)"))
tabela = "\n".join(tab)

n10 = {
    "resumo": (
        "Os **92 nós concretos** (e 3 classes de parâmetro: `GClass29`, `GClass30`, `GClass31`) que executam as decisões do cérebro. "
        "Um nó é uma classe `BotNodeAbstractClass` (`UpdateNodeByMain`, `Dispose`) especializada em `GClass176<T>` (`Awake`, `UpdateNodeByBrain(T)` que converte o dado da decisão com `as T`), "
        "`GClass177<T>` (acrescenta `BotOwner_0`), `GClass178` (mira e tiro) e `GClass200<T>` (movimento: porta, mina e perigo). "
        "A fábrica `BotActionNodesClass` mapeia **93 decisões** para os nós: **67 são criadas no spawn** (`ActionsList`) e **26 sob demanda** (`CreateNode`); `GClass263` serve a `gesture` e `debugGestus`. "
        "**Esta versão (rodada de checagem 3, 2026-11-01) foi reescrita sobre o código**: a anterior trazia o nome da decisão errado em 22 dos 91 títulos e descrevia inicializações que não existem. "
        "**O que importa para o Cortex:** o Cortex escolhe uma `BotLogicDecision` e o jogo executa o nó; ele só precisa substituir o nó se quiser outro comportamento de execução. "
        "**Achados:** 1. ✅ **Os nós são finos:** dos 85 com `UpdateNodeByBrain` próprio, 27 têm no máximo dois comandos e só chamam um subsistema (`GClass194` suicídio com granada, `195` granada, `196` curar outro, "
        "`202` cadáveres, `204` seguir jogador, `230`/`231`/`232` fugir de artilharia/BTR/granada, `235` procurar, `246` machado, `261`/`262` comer e inclinar, `264`–`268` itens e paz, `271`, `273`, `282` espera, "
        "`291`, `292`…). O custo está nos subsistemas (N11, N12), não nos nós. "
        "2. ✅ **Física e navegação direta nos nós é rara:** `GClass201` (`Linecast`, `GClass201.cs:34`), `GClass281` (`Linecast`, `GClass281.cs:215`) e os de depuração `GClass256`/`257` (`NavMesh.SamplePosition`, `:44`/`:56`); "
        "as classes-mãe `GClass208` (flanco, `NavMesh.CalculatePath`, `GClass208.cs:183`) e `GClass236` (movimento tático, `GClass236.cs:204`, `:376`) calculam caminho. "
        "3. ✅ **`runToCover` com ponto dado só corre enquanto abre porta:** `GClass228` faz `Sprint(!flag)` com `flag = (porta != OpeningDoor)` (`GClass228.cs:17`, `:41`), o inverso dos outros nós de corrida; "
        "sem ponto, usa `BotRun.Run` com `flag` normal. Afeta quem usa `GClass31` (cobertura) com `runToCover`. "
        "4. ✅ **`GClass191` (Natal) declara `Dispose` com `new`** (`GClass191.cs:66`): o agente chama o `Dispose` da base e o dele nunca roda. "
        "5. ✅ **`GClass287`** assina `Grenades.OnGrenadeThrowComplete` com uma lambda uma única vez por bot (`Bool_1`, `GClass287.cs:50-55`): não acumula. "
        "6. ✅ **Estado persiste entre usos:** os 67 nós do spawn vivem a raid inteira e a base não tem gancho de ativação (`BotNodeAbstractClass` só tem `UpdateNodeByMain` e `Dispose`); temporizadores e flags como `Float_0` ficam como estavam ao voltar à decisão. "
        "7. ✅ **Teleporte como decisão:** `GClass258` (`teleportToCover`) chama `Mover.Teleport` (usado pelo Zryachiy); `StandBy` (`GClass282`) teleporta pelo subsistema. "
        "8. ✅ **Código de depuração no jogo final:** a fábrica registra 24 decisões `debug*` (23 nós exclusivamente de depuração, de `GClass240` a `GClass308`, mais o `GClass263`, que também serve a `gesture`); alguns enchem a stamina (`Stamina.Current = 10000f`) ou usam `FindObjectOfType` (`GClass254`, `GClass256`)."
        "\n\n**Tabela Decisão → Nó** (gerada da fábrica `BotActionNodesClass.cs`, 93 linhas):\n\n" + tabela),
    "cortex": VAN,
    "tipos": tipos,
    "s4": ("Sem briefing do Gemini. **(1) Quais decisões existem e quem as executa?** A tabela acima. **(2) Algum nó é caro?** Não por conta própria (achados 1 e 2). "
           "**(3) Há defeito de execução?** `runToCover` com ponto (achado 3) e o `Dispose` com `new` (achado 4)."),
    "s5": "nenhuma",
    "s6": ("1. ✅ Reescrita: o texto anterior atribuía `Awake` e `BotOwner_0` à `BotNodeAbstractClass`, dizia que `GClass298` inicializa `Float_0` em `Awake`, e nomeava errado a decisão de 22 nós "
           "(por exemplo `searchInvisibleEnemy` no lugar de `search`, `peace` no lugar de `peaceful`, `dropItem` no lugar de `botDropItem`). "
           "2. ⚠️ HIPÓTESE: os corpos de `GClass205`, `GClass276`, `GClass277`, `GClass281` e `GClass253` foram lidos só no início; a árvore completa não foi conferida. "
           "3. ❓ Efeito em jogo do achado 3 (`runToCover` só correndo ao abrir porta) não testado."),
}

if __name__ == "__main__":
    sys.stdout.reconfigure(encoding="utf-8")
    rodar("N10-nos.md", "N10-dados.json", n10)
