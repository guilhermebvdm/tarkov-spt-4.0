# 026 — Proteção temporária (godmode) ao spawnar invadindo/reconectando/início de raid · Code Review 01

**Mod:** FIKA
**Spec funcional:** [026-godmode-temporario-spawn-invasor-01-spec.md](026-godmode-temporario-spawn-invasor-01-spec.md)
**Spec técnica:** [026-godmode-temporario-spawn-invasor-02-spec-tech.md](026-godmode-temporario-spawn-invasor-02-spec-tech.md)
**Asbuild:** [026-godmode-temporario-spawn-invasor-05-asbuild.md](026-godmode-temporario-spawn-invasor-05-asbuild.md)
**Data:** 2026-10-14

> **Memória consultada:** `mods/FIKA/memory/sessions.md`, topo + Sessão 16. Nenhuma pendência 🔴.

## Resumo

> 🔴 Bloqueadores: 0 · 🟠 Fortes: 0 · 🟡 Médios: 0 · 🟢 Menores: 0 · ✅ Resolvidos: 1 · Total: 1

## Índice

| ID | Categoria | Impacto | Título | Status |
| --- | --- | --- | --- | --- |
| [CR-01-01](#cr-01-01--b--bug-latente--🟡-médio) | B | 🟡 | `Velocity.sqrMagnitude` inclui componente vertical — queda/aterrissagem no spawn pode disparar a contagem de 5s cedo demais | ✅ Aplicado 2026-10-14 |

## Categorias

- **A — Crítico** · **B — Bug latente** · **C — Gap vs. spec** · **D — Arquitetura** · **E — Legibilidade/manutenção** · **F — Melhoria opcional**

## Impacto

- 🔴 Bloqueador · 🟠 Forte · 🟡 Médio · 🟢 Menor

---

## Pontos

### CR-01-01 · B — Bug latente · 🟡 Médio · ✅ Aplicado em 2026-10-14

**`Velocity.sqrMagnitude` inclui componente vertical — queda/aterrissagem no spawn pode disparar a contagem de 5s cedo demais**

**Local:** [`mods/FIKA/modded-V4/Fika-Plugin/Fika.Core/Main/Components/SpawnProtectionController.cs:66-74`](../../modded-V4/Fika-Plugin/Fika.Core/Main/Components/SpawnProtectionController.cs#L66-L74)

**Problema:**
```csharp
if (movementContext != null
    && movementContext.MovementDirection != Vector2.zero
    && movementContext.Velocity.sqrMagnitude > MovementVelocitySqrEpsilon)
{
    _state = EState.GracePeriod;
    _graceTimeLeft = GracePeriodSeconds;
}
```
`movementContext.Velocity` ([`MovementContext.cs:1110`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/MovementContext.cs#L1110)) é o vetor 3D completo do `ICharacterController` — inclui o componente **vertical** (Y), não só o deslocamento horizontal. Pontos de spawn costumam posicionar o personagem ligeiramente acima do chão (prática comum pra evitar clipping na geometria); se o jogador cair/assentar no chão logo após o spawn (gravidade, sem nenhuma tecla de movimento real), isso por si só não dispara o gatilho (falta `MovementDirection`), MAS se o jogador já estiver segurando uma tecla de movimento nesse exato instante (ex.: já apertando W antes mesmo do personagem terminar de assentar), a combinação "`MovementDirection` não-zero (input real) + `Velocity` não-zero (só queda vertical, não andar)" passaria no `if` e encerraria a contagem — mesmo que o personagem não tenha "andado" de verdade ainda, só caído os últimos centímetros até o chão.

**Por que importa:** É exatamente o cenário que a spec funcional queria evitar (decisão do usuário): "se ainda tiver input mas o personagem não se mover, significa que ainda não está pronto pra jogar". Queda vertical por gravidade no instante do spawn não é "o personagem se mover" no sentido que o usuário definiu (andar/correr) — é assentamento físico, não gameplay. O efeito prático: em alguns spawns (dependendo da altura exata do ponto em relação ao chão), a contagem de 5s pode começar uma fração de segundo mais cedo do que deveria, encurtando a proteção efetiva.

**Por que não é mais grave:** A contagem ainda precisa de 5s inteiros depois do gatilho, e esse cenário só adianta o INÍCIO da contagem em frações de segundo (o tempo de queda até o chão é curto) — não é uma falha estrutural, é uma imprecisão no critério de disparo.

**Sugestão:** Considerar só o componente horizontal da velocidade, zerando o eixo vertical antes de calcular a magnitude:
```csharp
var horizontalVelocity = movementContext.Velocity;
horizontalVelocity.y = 0f;
if (movementContext.MovementDirection != Vector2.zero
    && horizontalVelocity.sqrMagnitude > MovementVelocitySqrEpsilon)
```
Isso alinha o gatilho exatamente com "andar/correr" (deslocamento horizontal), ignorando queda/assentamento vertical no spawn — sem custo adicional nem mudança de comportamento em nenhum outro cenário (o jogador andando normalmente sempre tem componente horizontal de velocidade relevante).

**Decisão:**
- `[x]` Aceitar sugestão

**Resolução:** Sugestão aplicada conforme proposto.
**Aplicação:** `Main/Components/SpawnProtectionController.cs:62-77` — `Update()` agora zera o eixo Y de `movementContext.Velocity` antes de calcular `sqrMagnitude`, ignorando queda/assentamento vertical no spawn; só deslocamento horizontal real dispara a contagem de 5s. Build `Fika.Core`/`Fika.Headless` revalidado — 0 erros.

---

## Notas de verificação (sem achado — confirmação positiva)

- **Anexação do componente** (`CoopGame.cs:557-560`) — confirmado que roda exatamente no único ponto de criação do jogador local, logo após `GameController.SetLocalPlayer`; `myPlayer` já está totalmente construído nesse ponto (campos como `OnEpInteraction` já acessados antes).
- **`Destroy(this)` dentro de `Init()` quando `ActiveHealthController` é nulo** — `Destroy()` da Unity é diferido (não imediato); confirmado que isso não causa comportamento incorreto mesmo que `Update()` rode mais uma vez antes da destruição efetiva, porque `_protectionApplied` continua `false` nesse caminho — `EndProtection()` (se chamado) retorna cedo sem tentar restaurar nada.
- **Guard de dupla execução em `EndProtection()`** (`_state == EState.Done` checado antes de qualquer coisa) — confirmado que cobre corretamente tanto o caminho natural (fim da carência) quanto o `OnDestroy()` como rede de segurança, sem restaurar duas vezes nem logar aviso falso.
- **Build:** `Fika.Core`/`Fika.Headless` — 0 erros em `modded-V4` após a implementação.

## Histórico

| Data | Evento |
| --- | --- |
| 2026-10-14 | Code review 01 criada via `/code-review` — 1 achado médio (CR-01-01, componente vertical de velocidade pode antecipar o gatilho); 3 pontos investigados sem achado (ver Notas de verificação) |
| 2026-10-14 | Aplicação de 1 achado via `/apply-code-review` — ID: CR-01-01 |
