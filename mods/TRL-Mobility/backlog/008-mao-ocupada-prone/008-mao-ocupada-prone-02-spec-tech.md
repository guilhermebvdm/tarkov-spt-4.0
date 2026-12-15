# 008 — Mão ocupada em prone · Spec Técnica

**Mod:** TRL-Mobility
**Spec funcional:** [008-mao-ocupada-prone-01-spec.md](008-mao-ocupada-prone-01-spec.md)
**Criado:** 2026-12-14

Memória do mod: não existe. Docs técnicos lidos: `docs/technical/spt-antipatterns.md`.

## 1. Estratégia

Recurso de mecânica `ProneHandsBusyFeature` com um prefix em `MovementState.ApplyMotion(ref Vector3, float)` ([MovementState.cs:164-172](../../../../references/eft-decompiled/Assembly-CSharp/EFT/MovementState.cs#L164)), ligado só enquanto o recurso está ligado. Primeira linha: compara o `MovementContext` do estado com o do jogador local guardado no `OnEnable` (filtro por referência, regra 4); todo outro personagem sai aí. Depois: `IsInPronePose` ([MovementContext.cs:676](../../../../references/eft-decompiled/Assembly-CSharp/EFT/MovementContext.cs#L676)) e "mão ocupada" = `!HandsController.FirearmsAnimator.IsIdling()` ([FirearmsAnimator.cs:116](../../../../references/eft-decompiled/Assembly-CSharp/FirearmsAnimator.cs#L116); `FirearmsAnimator` abstrato em [Player.cs:20012](../../../../references/eft-decompiled/Assembly-CSharp/EFT/Player.cs#L20012)), o mesmo sinal que o jogo usa para recusar uma nova ação de mão. Se ocupada, `motion = Vector3.zero`.

Alternativa descartada: guardar o `MovementContext` no `OnEnable`. Compara com `local.MovementContext` a cada chamada (uma leitura de campo) para não depender de o contexto nunca ser trocado.

## 2. Pontos de patch

| Alvo (Assembly) | Tipo | Motivo |
|---|---|---|
| [`EFT/MovementState.cs:164`](../../../../references/eft-decompiled/Assembly-CSharp/EFT/MovementState.cs#L164) `MovementState.ApplyMotion(ref Vector3, float)` | Prefix | Zerar o movimento do próprio personagem deitado com a mão ocupada |

Overrides (AP-03): só `GClass2137.ApplyMotion` ([GClass2137.cs:150](../../../../references/eft-decompiled/Assembly-CSharp/GClass2137.cs#L150)), que é `VaultingMovementState` (tabela 4.1), estado de escalar obstáculo, que não acontece deitado. O FIKA não sobrescreve (busca vazia em `references/fika-plugin`).

## 3. Novas propriedades F12 (BepInEx)

| Seção | Nome (EN) | Tipo | Padrão | Faixa | Avançado | Tooltip (pt-BR) |
|---|---|---|---|---|---|---|
| `3. Prone` | `Block Movement While Hands Busy` | bool | `true` | — | — | Deitado (prone), o personagem não se move enquanto uma ação de mão acontece (checar carregador, checar câmara, examinar a arma). Em pé e agachado, nada muda. Vale só para o seu personagem. |

Sem valor essencial no servidor (é liga/desliga); como toda mecânica, só liga com a resposta do servidor (D13).

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `modded/Client/Features/ProneHandsBusyFeature.cs` | CRIAR | Recurso e patch |
| `modded/Client/Core/MobilityConfig.cs` | MODIFICAR | Chave da §3 |
| `modded/Client/Plugin.cs` | MODIFICAR | Registra o recurso; versão 0.3.0 |

## 5. Stubs de código

O próprio código, compilado em 2026-12-14 22:20 (cliente 0.3.0, 28.672 bytes, 0 avisos).

```csharp
[PatchPrefix]
private static void Prefix(MovementState __instance, ref Vector3 motion)
{
    Player? local = ProneHandsBusyFeature.Local;
    if (local == null || !ReferenceEquals(__instance.MovementContext, local.MovementContext)) return;
    long t = CostMeter.Begin();
    try
    {
        if (!local.MovementContext.IsInPronePose) return;
        FirearmsAnimator? anim = local.HandsController?.FirearmsAnimator;
        if (anim != null && !anim.IsIdling()) motion = Vector3.zero;
    }
    catch (Exception ex) { ThrottledLog.Error("prone hands busy", ex); }
    finally { CostMeter.End(ProneHandsBusyFeature.Slot, t); }
}
```

## 6. Fluxo de dados

```
Sync liga o recurso → OnEnable guarda o jogador local → patch ligado
Quadro: MovementState.ApplyMotion (todo personagem) → é o meu? não: sai | sim: deitado? mão ocupada? → motion = 0
Sync desliga → patch desligado → jogador solto
```

## 7. Riscos e dependências

- **StancesAndMobility com o mesmo bloqueio:** os dois zeram o mesmo vetor; resultado igual.
- **FIKA:** cada cliente decide só pelo próprio personagem; o movimento parado chega aos outros pela rede do jogo.
- **Regra da review 010 (PA-01-03):** o recurso pode ligar no meio da raid; o `OnEnable` só guarda o jogador, então aguenta.

## 8. Checklist de implementação

- [x] Recurso, patch e chave; compilar sem instalar.
- [ ] Teste em jogo (lista única, linhas 008-1 a 008-4).

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle — AP-01 | ✅ | Patch liga e desliga com o recurso; `Local` solto no `OnDisable` |
| 2 | Filtro MainPlayer — AP-02 | ✅ | Comparação por referência com o jogador local na primeira linha |
| 3 | Overrides — AP-03 | ✅ | Único override é o de escalar obstáculo (§2) |
| 4 | API canônica — AP-04 | ✅ | Só zera o vetor de movimento do próprio quadro, como o mod antigo |
| 5 | Estado entre raids | ✅ | `Local` nulo fora da sessão |
| 6 | ConfigEntry — AP-05 | ✅ | §3 |
| 7 | Reentry — AP-07 | N/A | Não chama o próprio alvo |
| 8 | Caches — AP-08 | ✅ | Contexto comparado a cada chamada |
| 9 | Patch-points no dump — AP-09 | ✅ | Linhas relidas em 2026-12-14 |
| 10 | Skill EFT — AP-10 | N/A | — |
| 11 | Pacote FIKA — AP-11 | N/A | — |

## Histórico

| Data | Evento |
|---|---|
| 2026-12-14 | Spec técnica criada junto com o código |
