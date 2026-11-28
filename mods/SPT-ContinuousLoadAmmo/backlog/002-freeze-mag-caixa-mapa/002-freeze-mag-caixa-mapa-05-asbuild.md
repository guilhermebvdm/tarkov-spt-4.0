# 002 — Freeze ao mexer em mag de caixa do mapa · As-Built

**Mod:** SPT-ContinuousLoadAmmo
**Fork:** modded-V2
**Spec funcional:** [002-freeze-mag-caixa-mapa-01-spec.md](002-freeze-mag-caixa-mapa-01-spec.md)
**Spec técnica:** [002-freeze-mag-caixa-mapa-02-spec-tech.md](002-freeze-mag-caixa-mapa-02-spec-tech.md)
**Última review técnica:** [002-freeze-mag-caixa-mapa-03-spec-tech-review-01.md](002-freeze-mag-caixa-mapa-03-spec-tech-review-01.md)
**Status:** 🟡 Código escrito, **não compilado** — aguardando autorização para compilar e validação in-game
**Build inicial:** 2026-11-13

> Documentação **pós-implementação**. Reflete o estado real do código entregue pelo `/code-mod` e atualizado por `/apply-code-review`. Quando o conteúdo aqui diverge da spec técnica, este documento ganha — a spec é planejamento, o asbuild é o que foi feito.

> ⚠️ **Regra do usuário (mesma do item 001):** nada aqui vira `🟢 Entregue` sem validação in-game e aprovação explícita (AP-06). Compilar ≠ funcionar.
> ⚠️ **Instrução da sessão:** o usuário pediu para **não compilar nem instalar no jogo sem avisar antes**. Nenhum build foi gerado e nada foi copiado para `E:\Tarkov Red Line` nem para a pasta de teste.

## Arquivos alterados (build inicial)

| Ação | Path | Resumo |
| --- | --- | --- |
| MODIFICADO | `mods/SPT-ContinuousLoadAmmo/modded-V2/Controllers/LoadAmmoController.cs` | `IsAtReachablePlace(Item)` reescrito: laço `for` com teto `MaxAscentDepth = 32`; lê `CurrentAddress` (não `Parent`, que lança); para em `Container is IItemOwner` (raiz `OwnerItself` — caixa do mapa/item solto) e em `ParentItem == null` ou igual ao item; um `LogInfo` e um `LogWarning` únicos por sessão. Ramos `IAmmoContainer`/`SearchableItemItemClass`/`Slot` idênticos ao 1.2.1. `IsAtReachablePlace(Item, Item)` herda a correção sem mudança |
| MODIFICADO | `mods/SPT-ContinuousLoadAmmo/modded-V2/ContinuousLoadAmmo.cs` | `[BepInPlugin]` 1.2.1 → **1.2.2** |
| MODIFICADO | `mods/SPT-ContinuousLoadAmmo/modded-V2/ContinuousLoadAmmo.csproj` | `<Version>` 1.2.1 → **1.2.2** |

Não tocados (por decisão): `modded/` (V1, imune), `original/`, `mods/SPT-ContinuousLoadAmmo/mod.json` (declara 1.1.16 — PA-01-05), `PROPRIEDADES.md` (sem `ConfigEntry` nova).

## PA-NN-MM resolvidos durante o build

> Todos os pontos da review 01 já foram resolvidos na própria spec técnica; o código implementa o resultado.

| ID | Categoria · Impacto | Resumo da resolução |
| --- | --- | --- |
| PA-01-01 | C — Erro de Lógica · 🟡 | Sem regra de "caixa pesquisada" no código novo: o resultado `false` vem do ramo da raiz do dono; `Examined` segue sendo só "template conhecido". Ramos mortos preservados sem mudança |
| PA-01-02 | A — Gap · 🟡 | Sem alteração de código; a origem dos donos (caixa/solto/FIKA) está citada na spec técnica §1 e comentada no código (`ref: GClass3390.cs:12-16`, `TraderControllerClass.cs:410`) |
| PA-01-03 | B — Edge Case · 🟡 | `_ownerRootLogged` + `LogInfo` único quando o ramo `IItemOwner` é atingido com `depth > 0` — sinal para o teste in-raid |
| PA-01-04 | A — Gap · 🟡 | Plano de versões: código em **1.2.2**. O build de verificação do teto (`MaxAscentDepth = 1`) é **opcional e pendente de decisão do usuário**; se for feito, ele seria o 1.2.2 e o build final subiria para 1.2.3 |
| PA-01-05 | A — Gap · 🟢 | `mod.json` não foi alterado |

## Verificação feita (sem compilar)

- Linhas do EFT citadas conferidas no dump na review 01 (Item.cs:481, ItemAddress.cs:5, GClass3390.cs:5-16, TraderControllerClass.cs:410/1029-1031/2050-2053, GClass3380.cs:414-445).
- `IItemOwner` já está em escopo (`using EFT.InventoryLogic;`); `ReferenceEquals` é `object.ReferenceEquals`; `item.TemplateId` é interpolado como as outras mensagens do arquivo.
- `Grep` por outros laços de subida em `modded-V2/`: só este (a outra `IsAtReachablePlace(Item, Item)` delega).
- **Não verificado:** compilação (não autorizada) e comportamento in-game.

## Mudanças posteriores

> Atualizado por `/apply-code-review` a cada rodada. Cada entrada lista os achados aplicados/rejeitados/pulados naquela rodada e os arquivos tocados.

### Rodada 01 — 2026-11-13 (`04-code-review-01.md`)

| ID | Resultado | O que mudou |
| --- | --- | --- |
| CR-01-01 | ✅ Aplicado | `_ownerRootLogged` passou de estático a **campo de instância** em `LoadAmmoController.cs` — a linha de confirmação sai uma vez **por raid** (o controlador nasce por raid); mensagem "logged once per raid". `_ascentLimitWarned` segue estático |
| CR-01-02 | ⏭️ Registrado | `modded-V2/` não versionado: commit é decisão do usuário, não feito |
| CR-01-03 | ✅ Aplicado | `// ref: 002 …` movido para antes do `/// <summary>` |
| CR-01-04 | ⏭️ Dívida | Sem build de verificação do teto; build final = 1.2.2 |
| CR-01-05 | ⏭️ Registrado | Ramos mortos `IAmmoContainer`/`SearchableItemItemClass` mantidos |

Arquivo tocado: `modded-V2/Controllers/LoadAmmoController.cs`. Versão continua **1.2.2**. Ainda **não compilado**.

## Histórico

| Data | Evento |
| --- | --- |
| 2026-11-13 | Build concluído via `/code-mod` (código escrito; compilação aguardando autorização) |
| 2026-11-13 | Code review 01 aplicada (CR-01-01 e 03 em código; 02/04/05 registrados) |
| 2026-11-13 | Compilado com autorização do usuário via `compile-mod.sh --src modded-V2` (sem `--install`): **1.2.2**, `builds/client/ContinuousLoadAmmo.dll` **68608 bytes**, 0 erros, 0 avisos. Não instalado. Status do item segue 🟡 até a validação in-game (AP-06) |
| 2026-11-13 | **Validação in-raid (solo local, Customs) pelo usuário:** carregar/descarregar mag em caixa do mapa não trava mais; o log mostrou a linha `reached its owner root ... not reachable` e o Windows não registrou Application Hang após a instalação da 1.2.2. Falta teste em co-op |
| 2026-11-13 | **1.2.3** a pedido do usuário: removida a linha de confirmação `reached its owner root` (`_ownerRootLogged`) — o laço segue saindo em `container is IItemOwner`; mantido o aviso de teto `_ascentLimitWarned`. No mesmo build saiu o diagnóstico `[Hands-Diag:LoadAmmo]` do CLA (item 002 do LoadAmmoAnim; ver o as-built de lá). Compilado sem `--install`: `builds/client/ContinuousLoadAmmo.dll` **59392 bytes**, 0 erros, 0 avisos |
