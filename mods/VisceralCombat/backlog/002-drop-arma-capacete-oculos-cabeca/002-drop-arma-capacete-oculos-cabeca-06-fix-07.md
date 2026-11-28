# 002 — Fix 07 · Desativar física de explosão de granada (desempenho)

**Mod:** VisceralCombat
**Item raiz:** [002-drop-arma-capacete-oculos-cabeca-01-spec.md](002-drop-arma-capacete-oculos-cabeca-01-spec.md)
**Asbuild:** [002-drop-arma-capacete-oculos-cabeca-05-asbuild.md](002-drop-arma-capacete-oculos-cabeca-05-asbuild.md)
**Criado:** 2026-11-12
**Disparado por:** feedback in-raid (usuário) — FPS despenca quando granadas explodem

## Contexto

O usuário reportou que a reação física a explosões de granada (cadáveres e itens largados sendo
empurrados) deixa o jogo muito pesado e pediu para remover. Investigação read-only primeiro
(relatório entregue no chat), depois aplicação da opção 1 (remover os dois patches).

## Causa raiz (por leitura de código — **não medida**)

Dois patches no `Grenade.Explosion` rodavam em toda explosão (raio 7–10 m):

- `GrenadeDeadBodiesPatch` — `Physics.OverlapSphere` (array novo, sem teto) com `HitMask`
  (Water, Terrain, HighPolyCollider, TransparentCollider, Deadbody, HitCollider), ou seja, pega
  **geometria do mapa**, não só corpos. Para cada raiz distinta chamava `WakeCorpse`
  (`GetComponentsInChildren<Rigidbody>(true)` na hierarquia inteira + `ParentIsDismembered` por
  rigidbody + corrotina `SleepCorpseWhenAtRest`) e `AddExplosionForce` em qualquer rigidbody achado.
- `GrenadeItemsPatch` — mais leve (`OverlapSphereNonAlloc`, buffer 128, só `ObservedLootItem`),
  mas ainda com uma corrotina de clamp de velocidade por item.

## Mudanças aplicadas

| Arquivo | Mudança |
|---|---|
| `modded/VisceralCombat/VisceralCombat/VisceralEntry.cs` | As duas linhas `.Enable()` de `GrenadeDeadBodiesPatch` e `GrenadeItemsPatch` foram comentadas (com `// ref: 002 fix-07`). Versão `3.13.9` → `3.13.10`. |
| `modded/VisceralCombat/VisceralCombat.csproj` | Versão `3.13.10`. |
| `PROPRIEDADES.md` | "Grenade Intensity" marcada como sem efeito (obsoleta). |

Decisões:
- Classes dos patches **mantidas** no código (só deixam de ser registradas): reativar é descomentar duas linhas.
- `ConfigEntry` "Grenade Intensity" **mantida** no `Config.Bind` (renomear/remover recria a chave e descarta o `.cfg` do usuário); apenas documentada como sem efeito.
- `WakeCorpse`/`SleepCorpseWhenAtRest` seguem em uso pelos tiros — não mexidos.
- Dano da granada (vanilla `Grenade.Explosion` → `GClass2085.Explosion`) e morte por granada (`KillPatch`: ragdoll + agonia) **não** são afetados.

## O que se perde

- Cadáveres deixam de ser empurrados por explosão (já ficavam parados/kinematic após o sleep).
- Itens largados deixam de voar com explosão (continuam reagindo a tiro via `ItemForce`).

## Checklist de validação (obrigatório antes de marcar o fix como entregue)

- [x] Compila sem erros (`dotnet build -c Release` → `builds/VisceralCombat.dll`, 3.13.10, 343040 bytes, 0 erros)
- [ ] **In-raid:** explodir granadas perto de bots/cadáveres/itens → sem queda de FPS comparável à de antes; bots ainda morrem/levam dano normalmente
- [ ] **In-raid (regressão):** morte por granada ainda gera ragdoll + agonia; tiros em cadáver/item continuam empurrando
- [ ] **Fika/multiplayer:** N/A — só deixa de registrar patches (sem estado/pacote novo); conferir que não há diferença de comportamento entre peers
- [ ] **raid1 → exit → raid2:** N/A — nenhum estado novo
- [ ] **alt-F4 / morte / MIA:** N/A — nenhum código novo em runtime
- [ ] Memória do mod atualizada (`/update-memory`)

## Histórico

| Data | Evento |
|---|---|
| 2026-11-12 | Fix criado e aplicado a pedido do usuário (investigação read-only, depois opção 1). Rebuild 3.13.9 → 3.13.10. Não validado in-raid. |
