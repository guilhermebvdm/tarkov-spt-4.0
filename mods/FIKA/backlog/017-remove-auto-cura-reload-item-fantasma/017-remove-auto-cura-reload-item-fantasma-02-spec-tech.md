# 017 — Remove auto-cura de slot no ReloadMagPacket (item fantasma) — volta ao passthrough nativo · Spec Técnica

**Mod:** FIKA
**Spec funcional:** [017-remove-auto-cura-reload-item-fantasma-01-spec.md](017-remove-auto-cura-reload-item-fantasma-01-spec.md)
**Criado:** 2026-09-26

> Fonte primária: comparação direta entre `mods/FIKA/modded-V2-instavel/` (nosso fork) e `mods/FIKA/original/` (upstream intocado) — não é patch sobre Assembly-CSharp.

## 1. Estratégia

Reversão cirúrgica de um único método (`ReloadMagPacket.Execute`) para o estado exato do FIKA original, que já é conhecido, testado em escala pela comunidade FIKA, e já foi lido integralmente durante a investigação (`mods/FIKA/original/Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadMagPacket.cs`). Não é uma reescrita nem um redesenho — é a remoção do bloco de código que não tem equivalente no original (linhas 76-106 da nossa versão atual), preservando tudo o mais no arquivo (namespace, using, Serialize/Deserialize/Dispose, etc., que são idênticos entre as duas versões e não fazem parte do bug).

## 2. Pontos de patch

| Alvo (fork FIKA) | Tipo | Motivo |
|---|---|---|
| [`ReloadMagPacket.cs:76-108`](../../modded-V2-instavel/Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadMagPacket.cs#L76-L108) (bloco `if (magazine != null) { ... }`) | Remover bloco de auto-cura, voltar ao passthrough de uma linha | Elimina a segunda decisão independente (host re-valida/substitui a decisão já exaustiva do cliente), causa raiz confirmada do item fantasma (PPSH) |

Nenhum outro arquivo do item 012 é tocado (`ClientInventoryOperationHandler.cs`, `FikaPlayer.cs`, `SplitOperationDescriptorPatch.cs`, `MoveOperationDescriptorPatch.cs` continuam exatamente como estão).

## 3. Novas propriedades F12 (BepInEx)

N/A — não introduz nem remove nenhuma `ConfigEntry`.

## 4. Arquivos do mod

| Arquivo | Ação | Resumo |
|---|---|---|
| `modded-V2-instavel/Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadMagPacket.cs` | MODIFICAR | Remove o bloco de "Auto-Cura de Slot no Headless" (teste de `InteractionsHandlerClass.Move`, fallback `QuickFindAppropriatePlace`, e o `gridItemAddress = null` forçado) — volta a chamar `controller.ReloadMag(magazine, gridItemAddress, null)` direto, exatamente como o FIKA original |

## 5. Stubs de código

```csharp
// modded-V2-instavel/Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadMagPacket.cs
// Trecho do método Execute(FikaPlayer player), depois da remoção — idêntico ao FIKA original
// (mods/FIKA/original/Fika-Plugin/Fika.Core/Networking/Packets/FirearmController/SubPackets/ReloadMagPacket.cs:75-79).
// ref: item 017 do backlog — remove a auto-cura do item 012 (causa raiz confirmada do item fantasma da PPSH)
if (magazine != null)
{
    controller.FastForwardCurrentState();
    controller.ReloadMag(magazine, gridItemAddress, null);
}
else
{
    FikaGlobals.LogError($"ReloadMagPacket: final variables were null! Mag: {magazine}, Address: {gridItemAddress}");
}
```

## 6. Fluxo de dados

```
[A] Jogador recarrega → [B] busca local exaustiva (nativo EFT + UIFixes, se instalado, já
     considerando a vaga que o carregador novo libera) → [C] decisão FINAL e completa sobre
     onde o carregador ejetado vai (slot válido, ou null = chão) → [D] ReloadMagPacket.FromValue
     replica essa decisão já pronta pra todos os peers (FikaClientFirearmController.cs:710)
  → [E] ANTES (com a auto-cura): quem recebe testa de novo contra a própria cópia (potencialmente
        desatualizada) do inventário daquele jogador, pode substituir a decisão de [C] por outra
        — divergência entre cliente e host.
  → [E] DEPOIS (revertido): quem recebe só executa fielmente a decisão de [C], sem segunda
        validação — nunca diverge, porque só existe uma fonte de decisão.
```

## 7. Riscos e dependências

- **Não afeta o UIFixes** (`mods/UIFixes/modded/src/Patches/ReloadInPlacePatches.cs`) — o `SwapIfNoSpacePatch` já decide tudo ANTES de `ReloadMagPacket` ser construído (caso de swap-no-mesmo-slot vai pelo canal genérico, nunca passa por este arquivo; caso de slot diferente ou descarte já chega em `ReloadMagPacket` com a decisão pronta).
- **Não afeta `ClientInventoryOperationHandler.cs`** (fix de rollback do item 012, caso "Manodavis") — arquivo diferente, caminho de rede diferente (canal genérico de operação, não o pacote de firearm).
- **Dependência inversa:** nenhuma — este é o único lugar no código que faz essa auto-cura; removê-lo não deixa nada "pela metade" em outro arquivo.

## 8. Checklist de implementação

- [ ] Remover o bloco de auto-cura em `ReloadMagPacket.cs` (linhas 76-106 da versão atual), substituindo por `controller.ReloadMag(magazine, gridItemAddress, null);` direto (idêntico ao original).
- [ ] Remover `using EFT.InventoryLogic.Operations;` (órfão após a remoção do bloco — ref: PA-01-01).
- [ ] Confirmar via diff que o arquivo final fica idêntico ao original (exceto BOM, irrelevante).
- [ ] Bump de versão do `Fika.Core` (patch — fix de bug).

## 9. Conformidade com skills (auto-checklist)

| # | Check | Status | Evidência / razão |
|---|---|---|---|
| 1 | Lifecycle de raid — AP-01 | N/A | Não introduz hook novo; é remoção de código dentro de um método já existente |
| 2 | Filtro MainPlayer/Fika — AP-02 | N/A | `ReloadMagPacket.Execute` já roda exclusivamente em contexto Fika (replicação de jogador observado) |
| 3 | Alvos ofuscados/virtuais — AP-03 | N/A | Não é patch sobre Assembly-CSharp; edição direta do fork |
| 4 | Mudança de estado via API canônica — AP-04 | ✅ | A chamada final (`controller.ReloadMag(magazine, gridItemAddress, null)`) é exatamente a mesma API que o FIKA original já usa, sem modificação — confirmado em `mods/FIKA/original/.../ReloadMagPacket.cs:78` |
| 5 | Estado entre raids | N/A | Decisão de recarga é por ação, sem nenhum estado persistente envolvido |
| 6 | ConfigEntry — AP-05 | N/A | Nenhuma `ConfigEntry` tocada |
| 7 | Reentry-guard — AP-07 | N/A | Método não se re-invoca |
| 8 | Flags/caches revalidados — AP-08 | N/A | Não há cache de contexto envolvido |
| 9 | Patch-point reconfirmado no dump — AP-09 | N/A | Não é patch sobre Assembly-CSharp |
| 10 | Skill EFT como lever — AP-10 | N/A | Não usa skill do EFT |
| 11 | Pacote FIKA próprio — AP-11 | N/A | `ReloadMagPacket` já existe no protocolo nativo do FIKA; este item só remove lógica adicional no consumo, não toca serialização/deserialização |

## Histórico

| Data | Evento |
|---|---|
| 2026-09-26 | Spec técnica criada via `/create-technical-spec` — reversão direta ao estado do FIKA original, já verificado linha a linha durante a investigação |
| 2026-09-26 | Review técnica 01 — achado PA-01-01 (🟡) resolvido: `using EFT.InventoryLogic.Operations;` (órfão) também removido, confirmado por diff real contra o original que essa era a única outra diferença além do bloco de auto-cura |
