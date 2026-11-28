# 030 — nascer-fora-bolha-nunca-a-vista · Review Técnica 01

**Mod:** TRL-DynamicSpawn
**Spec técnica revisada:** [030-nascer-fora-bolha-nunca-a-vista-02-spec-tech.md](030-nascer-fora-bolha-nunca-a-vista-02-spec-tech.md)
**Data:** 2026-11-09

> Análise crítica da spec técnica. Cada ponto recebe um ID `PA-01-MM` (review 01, ponto MM). Resolver até zerar bloqueadores antes de `/code-mod`.

## Resumo

> 🔴 Bloqueadores: 0 · 🟡 Importantes: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 3 · Total: 3

Memória consultada: `mods/TRL-DynamicSpawn/memory/sessions.md` (snapshot de 2026-09-04) · pendências que afetam: nenhuma nova. Docs técnicos: só `spt-antipatterns.md` (gatilho obrigatório; nenhum pacote FIKA próprio nem itens/inventário).

**Conferido e correto (sem achado):** a ordem atual das listas em `Patches.cs:780-798` (`strict` → `noLos` → `noBubble` → devolve ao jogo), o retorno cedo quando `pointsToSpawn` vem preenchido (`:660`), o atalho de boss/seguidor (`:662-668`), o `IsGeneratingDynamicWave` ao redor das chamadas do mod (`DynamicSpawnManager.cs:1504-1510, 1542-1550, 1605-1613`) e o contrato do jogo (`forcedSpawn` pula `IsValidSpawn`, `BotSpawner.cs:527-537`) conferem. A mudança fica restrita a spawn do mod; o que o jogo cria sozinho segue o caminho legado.

## Índice

| ID | Categoria | Impacto | Título | Status |
|---|---|---|---|---|
| PA-01-01 | B — Edge Case | 🟡 Importante | Adiar depois de criar o perfil desperdiça perfis e repete o custo a cada grupo | ✅ Resolvido |
| PA-01-02 | B — Edge Case | 🟡 Importante | Um grupo sem ponto numa zona não tenta outra zona da mesma onda | ✅ Resolvido |
| PA-01-03 | A — Gap | 🟢 Menor | Recomendar a escolha entre os pontos de fora da bolha | ✅ Resolvido |

## Categorias

- **A — Gaps de Especificação:** informações ausentes que ambiguam a implementação
- **B — Edge Cases:** cenários válidos não cobertos
- **C — Erros de Lógica:** pressupostos errados, contradições, código incompatível com SPT 4.0+

## Impacto

- 🔴 **Bloqueador** — impede implementar ou causa bug/crash garantido
- 🟡 **Importante** — pode causar comportamento errado em cenário relevante
- 🟢 **Menor** — qualidade/clareza, não bloqueia

---

## Pontos

### PA-01-01 · B — Edge Case · 🟡 Importante · ✅ Resolvido em 2026-11-09

**Adiar depois de criar o perfil desperdiça perfis e repete o custo a cada grupo**

**Problema:** O §1.2 escolhe o ponto "imediatamente antes do despacho", ou seja, depois de `BotCreationDataClass.Create` (`DynamicSpawnManager.cs:1402-1436`). O §7 aceita o desperdício. Mas `ProcessWave` tenta todos os grupos da onda (`:1346-1360`); se o jogador estiver num lugar sem pontos fora de vista, **cada grupo** cria perfis, consome o pool (`ChooseProfile` com remoção) e é descartado, a cada passo do reenchimento (30 s).

**Por que importa:** Em mapa pequeno (aceito pelo usuário) a regra gera um custo de CPU e de pool repetido a cada ciclo, possivelmente piorando justo o que a regra quer proteger.

**Sugestão:** Fazer **duas** chamadas baratas a `Choose`: uma **antes** de criar os perfis (se `null`, adia o grupo sem criar nada) e outra imediatamente antes de despachar (para o ponto não ficar desatualizado depois da criação). Só a segunda é a que passa em `pointsToSpawn`. Atualizar §1.2, §5 e §7.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Aceita. Pré-checagem barata antes da criação de perfis e segunda `Choose` imediatamente antes do despacho.

---

### PA-01-02 · B — Edge Case · 🟡 Importante · ✅ Resolvido em 2026-11-09

**Um grupo sem ponto numa zona não tenta outra zona da mesma onda**

**Problema:** `ProcessWave` escolhe a zona (`:1171-1340`) e `SpawnGroupBotsCoroutine` recebe uma só. Se `Choose` devolver `null` nessa zona, o grupo é adiado inteiro, embora outra zona candidata do mesmo `poolToPick` (`:1317`) possa ter pontos fora de vista.

**Por que importa:** A onda perde grupos que poderiam nascer em outra zona, e o mapa demora a encher mesmo com pontos válidos.

**Sugestão:** Fazer `SpawnGroupBotsCoroutine` devolver um indicador "adiado por falta de ponto" (campo de instância lido logo após o `yield return StartCoroutine`) e, nesse caso, `ProcessWave` tentar **uma** zona alternativa de `poolToPick` antes de desistir do grupo. Só então vale o aviso e o adiamento.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Aceita. `_lastGroupDeferred` e uma zona alternativa de `poolToPick` em `ProcessWave` antes de adiar.

---

### PA-01-03 · A — Gap · 🟢 Menor · ✅ Resolvido em 2026-11-09

**Recomendar a escolha entre os pontos de fora da bolha**

**Problema:** A etapa 2 escolhe aleatório entre todos os pontos fora da bolha e fora de vista (`Pick(_noBubble)`). Entre eles há pontos a centenas de metros, o que afasta o bot e obriga o teleporte a trabalhar mais.

**Por que importa:** Qualidade do resultado, não correção: nascer perto do limite da bolha reduz a distância do teleporte.

**Sugestão:** Preferir, na etapa 2, o sorteio entre os pontos fora de vista mais próximos do jogador mais próximo (por exemplo, o primeiro quartil por distância). Opcional.

**Decisão:**
- `[ ]` Pendente
- `[x]` Aceitar sugestão
- `[ ]` Caminho alternativo: _________________

**Resolução:** Aceita (opcional). Etapa 2 sorteia no primeiro quartil por distância ao jogador mais próximo.

---

## Histórico

| Data | Evento |
|---|---|
| 2026-11-09 | Review técnica 01 criada via `/review-technical-spec` |
| 2026-11-09 | Pontos PA-01-01 a PA-01-03 resolvidos na spec técnica (todos aceitos pelo usuário) |
