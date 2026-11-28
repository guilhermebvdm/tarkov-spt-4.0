# 026 — Proteção temporária (godmode) ao spawnar invadindo/reconectando/início de raid · As-Built

**Mod:** FIKA
**Spec funcional:** [026-godmode-temporario-spawn-invasor-01-spec.md](026-godmode-temporario-spawn-invasor-01-spec.md)
**Spec técnica:** [026-godmode-temporario-spawn-invasor-02-spec-tech.md](026-godmode-temporario-spawn-invasor-02-spec-tech.md)
**Última review técnica:** [026-godmode-temporario-spawn-invasor-03-spec-tech-review-01.md](026-godmode-temporario-spawn-invasor-03-spec-tech-review-01.md)
**Build inicial:** 2026-10-14

> Documentação **pós-implementação**. Reflete o estado real do código entregue pelo `/code-mod`.

## Arquivos alterados (build inicial)

| Ação | Path | Resumo |
| --- | --- | --- |
| CRIADO | `mods/FIKA/modded-V4/Fika-Plugin/Fika.Core/Main/Components/SpawnProtectionController.cs` | Componente novo: máquina de estados (esperando movimento → carência de 5s → encerrado) + captura/restauração defensiva de `DamageCoeff`. |
| MODIFICADO | `mods/FIKA/modded-V4/Fika-Plugin/Fika.Core/Main/GameMode/CoopGame.cs` | `CreateLocalPlayer` anexa `SpawnProtectionController` ao jogador local logo após sua criação — cobre os três gatilhos (spawn normal, invasão, reconexão) de uma vez, já que é o único ponto de criação do jogador local. |
| MODIFICADO | `mods/FIKA/modded-V4/Fika-Plugin/Fika.Core/FikaPlugin.cs` | `FikaVersion` 2.4.2 → 2.5.0 (minor — feature nova visível). |
| MODIFICADO | `mods/FIKA/modded-V4/Fika-Plugin/Fika.Core/Fika.Core.csproj` | `<Version>` acompanha o bump acima. |

## PA-NN-MM resolvidos durante o build

| ID | Categoria · Impacto | Resumo da resolução |
| --- | --- | --- |
| PA-01-01 (review técnica) | C — Erro de Lógica · 🟢 | Comentário do stub corrigido antes do build: `Velocity` vem de `ICharacterController.velocity` (interface própria do EFT), não do `UnityEngine.CharacterController` nativo direto. |

## Mudanças posteriores

### Rodada `/code-review` 01 (2026-10-14)

- **CR-01-01** (✅ Aplicado) — `SpawnProtectionController.cs`: o gatilho de movimento passou a considerar só o componente horizontal da velocidade (zera o eixo Y) — a versão original usava o vetor 3D completo, o que podia disparar a contagem de 5s cedo demais se o jogador segurasse uma tecla de movimento enquanto o personagem ainda estava caindo/assentando verticalmente no ponto de spawn (gravidade, não deslocamento real).

### Fix 01 (2026-10-18)

- Risco residual abaixo ("conflito com MegaMod") **confirmado em raid real**: invadir com o GodMode do MegaMod já ativado fazia nossa proteção capturar `DamageCoeff == 0` como "valor normal" e restaurar pra `0` depois — imunidade ficava presa indefinidamente. Corrigido: `Init()` não aplica mais nossa proteção se `DamageCoeff` já estiver em `0` no instante da ativação (ver [`06-fix-01.md`](026-godmode-temporario-spawn-invasor-06-fix-01.md)). `Fika.Core.dll` v2.5.3. Validação in-game pendente.

## Riscos residuais conhecidos (não bloqueiam a entrega, ver spec técnica §0/§7)

- **Conflito com outros mods (MegaMod, PlayerLives, TRL-PvpMode) mitigado, não eliminado — parcialmente corrigido pelo Fix 01.** O caso "invadir com GodMode do MegaMod já ativo" (confirmado em raid real) está corrigido: nossa proteção simplesmente não se aplica nesse cenário, em vez de travar a imunidade. **Ainda não investigado:** por que a imunidade persistiu mesmo depois do usuário desligar o GodMode do MegaMod manualmente — pode ser uma segunda causa não coberta por este fix (ver checklist de validação do `06-fix-01.md`).
- **Imunidade é total** (bala, queda, fome, sede) — decisão confirmada do usuário, documentada na spec funcional.
- **`FikaEventDispatcher.UnsubscribeEvent` tem bug de remoção** (achado incidental) — não corrigido por este item (fora de escopo); evitado como dependência usando o ciclo de vida nativo (`OnDestroy`) do componente em vez do dispatcher.

## Histórico

| Data | Evento |
| --- | --- |
| 2026-10-14 | Build concluído via `/code-mod` — `Fika.Core` v2.5.0 (fork `modded-V4`) |
| 2026-10-14 | Aplicação de 1 achado de code-review 01 via `/apply-code-review` — ID: CR-01-01 |
| 2026-10-18 | Fix 01 aplicado — `Fika.Core` v2.5.3. Corrige captura de `DamageCoeff` já zerado por outro mod (GodMode do MegaMod). Validação in-game pendente. |
