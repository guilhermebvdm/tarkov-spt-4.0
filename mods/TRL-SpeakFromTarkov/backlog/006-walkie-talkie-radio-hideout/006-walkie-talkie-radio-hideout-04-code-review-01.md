# 006 — walkie-talkie-radio-hideout — Code Review 01 (v1.8.1)

- **Mod:** `TRL-SpeakFromTarkov`
- **Target / Fork:** `mods/TRL-SpeakFromTarkov/modded-V4/`
- **As-Built revisado:** [006-walkie-talkie-radio-hideout-05-asbuild.md](./006-walkie-talkie-radio-hideout-05-asbuild.md)
- **Data:** 2026-12-07
- **Resultado:** 0 🔴 críticos · 0 🟠 altos · 1 🟡 médio (aceito/monitorar in-game) · 1 🔵 baixo

---

## Achados

### CR-01-01 🟡 — `WeaponPreview.GetBounds(go)` com objeto recém-instanciado na origem do mundo

- **Arquivo:** `modded-V4/Radio/WalkieTalkieVisualPatch.cs:78-90`
- **Análise:** Para calcular `pivot.pivotPosition`, o código ativa temporariamente `go` (`SetActive(true)`) e converte `bounds.center` via `go.transform.InverseTransformPoint(bounds.center)` antes de restaurar `SetActive(false)`.
- **Risco:** Como `go` acabou de sair de `PoolManagerClass.method_2`, nenhum componente customizado do bundle tem `OnEnable()` com side-effect (o bundle é apenas malha LOD0/LOD1 + Collider), então o toggle síncrono é seguro. Ainda assim, validar visualmente o enquadramento no Inspecionar na primeira abertura in-game; se o modelo aparecer levemente deslocado, ajustar `pivotPosition` ou `boundsScale`.

### CR-01-02 🔵 — Bússola vanilla equipada simultaneamente com o R-12

- **Arquivo:** `modded-V4/Radio/WalkieTalkieHandController.cs:81-82`
- **Análise:** Ao chamar `handsController.SetCompassState(true)`, se o jogador também possuir uma bússola vanilla (`CompassItemClass`) em `FastAccess.BoundItems`, `Player.CreateCompass()` (`Player.cs:27153`) instanciará a bússola vanilla junto com o R-12 na mão esquerda.
- **Decisão:** Limitação conhecida e documentada na spec da Fase 1; evitar mutação de campos privados (`_hasProp`/`_compassArrow`) até validação real de necessidade.

---

## Veredito

Aprovado para teste in-raid pelo usuário (copiar manualmente `modded-V4/bin/Release/TRL-SpeakFromTarkov.dll` para a instalação do SPT).
