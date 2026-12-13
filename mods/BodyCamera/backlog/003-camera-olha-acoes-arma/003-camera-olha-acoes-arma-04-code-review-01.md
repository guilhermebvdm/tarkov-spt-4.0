# 003 — camera-olha-acoes-arma · Code Review 01

**Mod:** BodyCamera (fork `modded-V2`)
**Spec funcional:** [003-camera-olha-acoes-arma-01-spec.md](003-camera-olha-acoes-arma-01-spec.md)
**Spec técnica:** [003-camera-olha-acoes-arma-02-spec-tech.md](003-camera-olha-acoes-arma-02-spec-tech.md)
**Asbuild:** [003-camera-olha-acoes-arma-05-asbuild.md](003-camera-olha-acoes-arma-05-asbuild.md)
**Data:** 2026-12-13

> Análise crítica do código implementado por `/code-mod` (commit `ad928f61`, versão 2.1.0). Cada achado recebe um ID `CR-01-MM` permanente. Resolver bloqueadores 🔴 via `/apply-code-review` antes de fechar o item.

## Resumo

> 🔴 Bloqueadores: 0 · 🟠 Fortes: 0 · 🟡 Médios: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 3 · Total: 3

Memória consultada: sem memória prévia. Docs lidos: `spt-antipatterns.md`, `spt4-vs-spt41-gclass-deobfuscation.md`. Grafo `graphify-eft` fora do ar; impacto conferido por leitura.

**Conferido e sem achado:**

- **Fim de raid:** `BodyCamActionLook.Reset` roda no `RaidTeardown` (`BodyCamRaid.cs`, passo `"action look"`) e em `ResetSharedState` (`Plugin.cs`). O diagnóstico `holds=` lista `ActionLook` enquanto houver transformação, peças ou operação guardadas.
- **Recarga encadeada:** nenhuma das operações usadas encadeia outra operação no meio da ação; todas terminam em `GClass2037` (Idling) ou em `GClass2053` (guardar a arma). Por isso, refazer a busca do ponto quando a instância da operação muda não recaptura o ponto no meio da animação. Conferido em [Player.cs:8676](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L8676), 9121, 9343, 9566, 9829 e 8057.
- **Curva vertical reduzida:** todos os 14 clipes do balanço têm a quarta lista de valores. Nela a descida máxima fica entre −0,8° e −4,2°; na lista normal fica entre −4,7° e −10,5°. `UseLivePitch` pode ligá-la para recarga, checar câmara e inspeção sem cair em lista vazia.
- **Nomes ofuscados:** todo `GClassNNNN` novo tem o conceito do 4.1 no comentário ao lado (`BodyCamActionLook.cs`, `ActionFor`; `BodyCamHandling.cs`, `CurrentKind`).
- **FIKA:** só `GameWorld.MainPlayer` é lido; não há envio de rede.
- **Build:** 0 erros e 0 avisos (`compile-mod.sh`).

## Índice

| ID | Categoria | Impacto | Título | Status |
| --- | --- | --- | --- | --- |
| CR-01-01 | B | 🟡 | Recarga cartucho a cartucho em arma com carregador olha o encaixe | ✅ Aplicado |
| CR-01-02 | D | 🟢 | Avisos de erro param depois de 3 na sessão inteira | ✅ Aplicado |
| CR-01-03 | E | 🟢 | Carga de munição no jogo puro registra "ponto não encontrado" | ✅ Aplicado |

## Categorias

- **A — Crítico** — bug grave, crash garantido, corrupção de estado, security issue.
- **B — Bug latente** — comportamento errado em cenário plausível, não acionado pelo caminho golden.
- **C — Gap vs. spec** — código não implementa critério de aceite, corner case, ou AC da spec.
- **D — Arquitetura** — viola padrões do repo, duplica código, leak de estado, abuso de reflection.
- **E — Legibilidade/manutenção** — nomes ruins, comentário "porquê" ausente, código morto, complexidade desnecessária.
- **F — Melhoria opcional** — refactor de qualidade, micro-otimização, simplificação.

## Impacto

- 🔴 **Bloqueador** — fix obrigatório antes de fechar o item.
- 🟠 **Forte** — fix recomendado; pode ser deferido para `06-fix-NN.md` futuro.
- 🟡 **Médio** — anotar, decidir caso a caso.
- 🟢 **Menor** — opcional.

---

## Pontos

### CR-01-01 · B — Bug latente · 🟡 Médio · ✅ Aplicado em 2026-12-13

**Recarga cartucho a cartucho em arma com carregador olha o encaixe**

**Local:** [`mods/BodyCamera/modded-V2/BodyCamActionLook.cs:295-301`](../../modded-V2/BodyCamActionLook.cs#L295)

**Problema:** a escolha do ponto na recarga olha só o tipo da arma, não o tipo da recarga:

```csharp
case Action.Reload:
    if (weapon != null && HasDetachableMag(weapon) &&
        SetFixed(root, BodyCamMagCheck.FindByName(root, "mod_magazine")))
        break;
```

Uma arma `ExternalMagazineWithInternalReloadSupport` ([Weapon.cs:36](../../../../references/eft-decompiled/Assembly-CSharp/EFT.InventoryLogic/Weapon.cs#L36)) aceita carregador **e** cartucho a cartucho pela janela. A recarga cartucho a cartucho no carregador já encaixado usa `AmmoPackReloadOperationClass` (`Idling.ReloadWithAmmo`, [Player.cs:5686-5694](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L5686): inicia quando há carregador na arma e ele não está cheio), não `GClass2016`. Nesse caso o código olha o encaixe do carregador, mas a munição entra pela janela de ejeção.

**Por que importa:** o olhar aponta para o lugar errado nesse tipo de arma, justo na recarga lenta, quando o jogador mais nota a câmera.

**Sugestão:** levar a operação até `Resolve` (ela já está em `source`) e usar o encaixe só quando a recarga é por carregador:

```csharp
case Action.Reload:
    bool byMag = source is Player.FirearmController.GClass2016 ||   // ReloadExternalMagOperation
                 source is Player.FirearmController.GClass2039;     // InsertMagOperation
    if (byMag && weapon != null && HasDetachableMag(weapon) &&
        SetFixed(root, BodyCamMagCheck.FindByName(root, "mod_magazine")))
        break;
    SetEjectionPortOrCenter(root, weapon);
    break;
```

A recarga cartucho a cartucho passa a olhar a janela de ejeção, como já acontece em arma sem carregador destacável. Acrescentar a linha correspondente na §2 da spec técnica.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada conforme proposto.
**Aplicação:** `Resolve` usa o encaixe do carregador só quando a operação é `GClass2016` ou `GClass2039`; a recarga cartucho a cartucho cai em `SetEjectionPortOrCenter` (`BodyCamActionLook.cs`, `case Action.Reload`).

### CR-01-02 · D — Arquitetura · 🟢 Menor · ✅ Aplicado em 2026-12-13

**Avisos de erro param depois de 3 na sessão inteira**

**Local:** [`mods/BodyCamera/modded-V2/BodyCamActionLook.cs:134-145`](../../modded-V2/BodyCamActionLook.cs#L134)

**Problema:** o `catch` de `Evaluate` conta erros em `_errors` e só registra os 3 primeiros: `if (_errors++ < 3) Plugin.Log.LogWarning(...)`. O contador nunca é zerado, nem entre raids. O item 002 criou `BodyCamLogThrottle.Error(key, message)` (`BodyCamLogThrottle.cs:17`) justamente para erro repetido: no máximo 1 linha por segundo e a contagem do que foi suprimido.

**Por que importa:** um erro que começa na terceira raid some do log depois de 3 linhas, e não há como saber se continua acontecendo.

**Sugestão:** trocar as duas linhas por `BodyCamLogThrottle.Error("action look", "[BodyCamera] Action look: " + ex.Message);` e remover o campo `_errors`.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada conforme proposto.
**Aplicação:** O `catch` de `Evaluate` chama `BodyCamLogThrottle.Error("action look", …)`; o campo `_errors` foi removido.

### CR-01-03 · E — Legibilidade · 🟢 Menor · ✅ Aplicado em 2026-12-13

**Carga de munição no jogo puro registra "ponto não encontrado"**

**Local:** [`mods/BodyCamera/modded-V2/BodyCamActionLook.cs:313-322`](../../modded-V2/BodyCamActionLook.cs#L313)

**Problema:** sem o Load Ammo Anim, carregar munição com a arma nas mãos cai em `Action.AmmoLoad` com `fc != null`. Nada é procurado e `LogMissOnce` registra "no point found for AmmoLoad". O usuário aceitou esse comportamento em 2026-12-13 (sem olhar no jogo puro), então não é falha.

**Por que importa:** com Debug Logging ligado, a linha parece um defeito na primeira carga de munição de cada raid e pode atrapalhar a leitura do log nos testes.

**Sugestão:** em `CurrentAction`, devolver `Action.AmmoLoad` só quando as mãos não forem `Player.FirearmController`. A carga com a arma nas mãos passa a ser "nenhuma ação", sem busca e sem aviso. O comportamento visível é o mesmo.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Aceitar com modificação: _________________
- `[ ]` Rejeitar (deferir / aceitar como dívida): _________________

**Resolução:** Sugestão aplicada conforme proposto.
**Aplicação:** `CurrentAction` só devolve `Action.AmmoLoad` quando as mãos não são `Player.FirearmController`; `Resolve` procura o carregador do Load Ammo Anim sem o teste `fc == null`.

---

## Histórico

| Data | Evento |
| --- | --- |
| 2026-12-13 | Code review 01 criada via `/code-review` — 0 🔴, 0 🟠, 1 🟡, 2 🟢 |
| 2026-12-13 | Aplicação de 3 achados via `/apply-code-review` — IDs aplicados: CR-01-01, CR-01-02, CR-01-03 (2.1.1) |
