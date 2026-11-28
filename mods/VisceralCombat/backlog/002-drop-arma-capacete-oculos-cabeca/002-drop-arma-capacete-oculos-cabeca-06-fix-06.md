# 002 — Fix 06 · Arma montada não deve ser dropada na morte

**Mod:** VisceralCombat
**Item raiz:** [002-drop-arma-capacete-oculos-cabeca-01-spec.md](002-drop-arma-capacete-oculos-cabeca-01-spec.md)
**Asbuild:** [002-drop-arma-capacete-oculos-cabeca-05-asbuild.md](002-drop-arma-capacete-oculos-cabeca-05-asbuild.md)
**Criado:** 2026-11-12
**Disparado por:** feedback in-raid (usuário) — duplicação de arma montada ao morrer um Rogue

## Contexto

Reportado pelo usuário em 2026-11-12: quando um bot (Rogue, mas vale para qualquer bot ou player)
morre operando uma arma montada, aparece uma arma montada solta no chão **e** a arma fixa do mapa
continua lá — a do chão parece lootável. Pedido: a mecânica "dropar o que está nas mãos ao morrer"
(`Drop Weapon On Death`) não pode valer para arma montada.

## Causa raiz

Dois mecanismos disputam a mesma arma e o do mod roda primeiro:

- **Vanilla** — `Player.OnDead` ([Player.cs:30649-30657](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L30649-L30657)):
  se `MovementContext.StationaryWeapon.Item == _handsController.Item`, chama
  `StationaryWeapon.Show()` (reexibe a estação fixa, escondida por `Hide` enquanto operada) e
  `ReleaseHand()`; o ramo `else` (`StartCoroutine(method_98)` → `DropItemDead`) **não** roda.
- **Mod** — `DeathInventoryDropPatch.DropHandsWeapon` (Prefix em `ActiveHealthController.method_35`,
  antes de `OnDead`) pegava `player.HandsController.Item`, filtrava só faca (`KnifeItemClass`) e
  chamava `ThrowItem`. Para arma montada, o item em mãos é o `RootItem` da própria estação
  ([StationaryWeapon.cs:117](../../../../references/eft-decompiled/Assembly-CSharp/EFT.Interactive/StationaryWeapon.cs#L117)),
  então o `ThrowItem` criava uma cópia solta; depois o vanilla fazia `Show()` e a estação fixa
  reaparecia → duas armas.

Vale para bots e players: ambos ocupam a estação por `Player.OperateStationaryWeapon(Occupy)`
([Player.cs:26124-26143](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L26124-L26143));
bots chamam isso em `BotStationaryWeaponData.cs:347`.

Não refuta nenhum artefato anterior; é uma lacuna da spec 01 (nunca previu arma montada).

## Mudanças aplicadas

| Arquivo | Mudança |
|---|---|
| `modded/VisceralCombat/VisceralCombat.Combined.Patches/DeathInventoryDropPatch.cs` | `DropHandsWeapon` sai cedo (sem `FastForwardCurrentOperations` nem `ThrowItem`) se `MovementContext.StationaryWeapon?.Item == item` (mesma condição do vanilla) **ou** `item is Weapon { IsStationaryWeapon }` (flag do template, [Weapon.cs:640](../../../../references/eft-decompiled/Assembly-CSharp/EFT.InventoryLogic/Weapon.cs#L640) — rede de segurança se o `MovementContext` já soltou a estação). |
| `modded/VisceralCombat/VisceralCombat.csproj`, `VisceralCombat/VisceralEntry.cs` | Versão `3.13.8` → `3.13.9`. |

Decisões:
- Compara `StationaryWeapon.Item == item`, não só `StationaryWeapon != null`: se o player morre no meio
  do "ocupar" (estação já marcada, arma normal ainda em mãos — ver `MovementContext.SetStationaryWeapon`,
  [MovementContext.cs:4101-4130](../../../../references/eft-decompiled/Assembly-CSharp/EFT/MovementContext.cs#L4101-L4130)),
  o drop da arma normal continua correto.
- `WeaponDropOnDeathSkipVanillaFlingPatch` **não** mudou: o vanilla já não chama `DropItemDead` nesse
  caso, então o patch nem dispara.
- Drop de capacete/óculos/máscara/fone e o pós-desmembramento não tocam o item da mão — sem mudança.
- Sem `ConfigEntry` nova (PROPRIEDADES.md inalterado).

## Checklist de validação (obrigatório antes de marcar o fix como entregue)

- [x] Compila sem erros (`dotnet build -c Release` → `builds/VisceralCombat.dll`, 3.13.9, 0 erros, 20 warnings pré-existentes)
- [ ] **In-raid:** Rogue (ou qualquer bot) morre numa arma montada → fica só a estação fixa, nenhuma cópia solta/lootável
- [ ] **In-raid:** player morre operando arma montada → mesmo resultado
- [ ] **In-raid (regressão):** bot/player morrendo com arma comum nas mãos continua dropando a arma; faca continua sem dropar
- [ ] **Fika/multiplayer:** sem regressão com outros players — gate de autoridade do patch inalterado (host/singleplayer/`IsYourPlayer`); validar em coop que a cópia não aparece em nenhum peer
- [ ] **raid1 → exit → raid2:** `N/A` — nenhum estado novo (só um early-return)
- [ ] **alt-F4 / morte / MIA:** sem exceção no LogOutput.log (os acessos usam `MovementContext?.`; o corpo continua dentro do try/catch do Prefix)
- [ ] Memória do mod atualizada (`/update-memory`) com a lição do fix

## Histórico

| Data | Evento |
|---|---|
| 2026-11-12 | Fix criado e aplicado a pedido do usuário (investigação read-only primeiro, depois aplicação). Rebuild 3.13.8 → 3.13.9. Não validado in-raid. |
