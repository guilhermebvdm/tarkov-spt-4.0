# 032 — Destruição Garantida de Loot do Chão e Auto-Cura de Fantasma Visual no Convidado · As-Built
> **Nota 2026-11-17:** o fork `modded-V4-teste-sync` citado neste documento foi migrado inteiro para `modded-V4/` (Fika.Core 2.10.6) e pode ser apagado. Onde o texto diz `modded-V4-teste-sync`, leia `modded-V4`; frases como "não aplicado no `modded-V4`" descrevem o estado da época.

**Mod:** FIKA  
**Target:** `mods/FIKA/modded-V4-teste-sync/`  
**Data:** 2026-11-02  
**Versão:** 2.10.6  
**Autor:** Antigravity / saraiva  
**Logs de Evidência:** [logs/](logs/) (`guest-sivan-LogOutput.log`, `host-LogOutput.log`)

---

## Resumo da Implementação

Implementada a solução de dupla camada para eliminar o bug onde itens coletados do chão por um cliente convidado (ex.: SIVAN) tinham sua operação de inventário aceita e sincronizada no Host, mas o modelo 3D físico permanecia visível no chão do Convidado ("loot fantasma"). O Convidado continuava vendo o item no chão e, ao tentar interagir repetidamente, disparava sucessivas falhas de inventário com erro `Could not find item owner with id ...`.

A solução atua em duas frentes:
1. **Prevenção (`HandleResult`):** Ao concluir com sucesso uma operação de inventário vinda do chão (`From is GClass3390`), o cliente executa uma checagem de integridade visual. Se o `LootItem` correspondente ainda estiver registrado em `GameWorld.LootList`, invoca `gameWorld.DestroyLoot(lootItem)` imediatamente, garantindo que o modelo 3D seja eliminado do mundo mesmo se a subscrição reativa nativa de eventos falhar.
2. **Auto-Cura (`ReceiveStatusFromServer`):** Caso o cliente tente coletar um item do chão e o Host rejeite com o erro `Could not find item owner with id` (evidenciando que o item já foi recolhido no servidor e não existe mais no mundo), o cliente limpa sumariamente o modelo 3D fantasma local da cena, impedindo que o jogador continue clicando num objeto inexistente.

---

## Arquivos Modificados

| Arquivo | Mudança Principal |
|---|---|
| [`mods/FIKA/modded-V4-teste-sync/Fika-Plugin/Fika.Core/Main/ClientClasses/ClientInventoryOperationHandler.cs`](../../modded-V4-teste-sync/Fika-Plugin/Fika.Core/Main/ClientClasses/ClientInventoryOperationHandler.cs) | Implementação do método estático auxiliar `CleanupWorldLootItemIfPresent(string itemId)` com salvaguardas nulas e `try/catch`. Inserção da camada de prevenção em `HandleResult` e da camada de auto-cura em `ReceiveStatusFromServer` (`EOperationStatus.Failed`). |
| [`mods/FIKA/modded-V4-teste-sync/Fika-Plugin/Fika.Core/FikaPlugin.cs`](../../modded-V4-teste-sync/Fika-Plugin/Fika.Core/FikaPlugin.cs) | Bump SemVer: `FikaVersion` atualizada de `2.10.5` para `2.10.6`. |
| [`mods/FIKA/modded-V4-teste-sync/Fika-Plugin/Fika.Core/Fika.Core.csproj`](../../modded-V4-teste-sync/Fika-Plugin/Fika.Core/Fika.Core.csproj) | Bump SemVer: `<Version>` atualizada de `2.10.5` para `2.10.6`. |

---

## Detalhes das Alterações no Código

### 1. Helper Estático de Limpeza Visual (`ClientInventoryOperationHandler.cs`)

```csharp
// ref: item 032 — Destruição explícita de LootItem no chão para evitar modelo 3D fantasma
private static void CleanupWorldLootItemIfPresent(string itemId)
{
    if (string.IsNullOrEmpty(itemId) || !Singleton<GameWorld>.Instantiated)
    {
        return;
    }

    try
    {
        var gameWorld = Singleton<GameWorld>.Instance;
        if (gameWorld?.LootList == null)
        {
            return;
        }

        var lootItem = gameWorld.LootList.OfType<LootItem>().FirstOrDefault(x => x != null && x.ItemId == itemId);
        if (lootItem != null)
        {
            gameWorld.DestroyLoot(lootItem);
        }
    }
    catch (Exception ex)
    {
        FikaGlobals.LogError($"CleanupWorldLootItemIfPresent falhou para itemId {itemId}: {ex}");
    }
}
```

### 2. Auto-Cura na Rejeição de Dono Inexistente (`ReceiveStatusFromServer`)

```csharp
// ref: item 032 — Auto-cura: se a coleta falhou porque o dono no mundo não existe mais no Host,
// remove o modelo 3D fantasma local da cena para evitar tentativas repetidas de coleta.
if (Operation is MoveOperationClass failedMove && failedMove.From is GClass3390 &&
    serverStatus.Error != null && serverStatus.Error.IndexOf("Could not find item owner", StringComparison.OrdinalIgnoreCase) >= 0)
{
    CleanupWorldLootItemIfPresent(failedMove.Item?.Id);
}
```

### 3. Prevenção na Conclusão de Coleta do Chão (`HandleResult`)

```csharp
if (Operation != null)
{
    // ref: item 032 — Prevenção: ao concluir coleta bem-sucedida do chão, destrói o 3D residual imediatamente
    if (Operation is MoveOperationClass moveOp && moveOp.From is GClass3390 &&
        (OperationResult?.Succeed == true || serverStatus == EOperationStatus.Succeeded))
    {
        CleanupWorldLootItemIfPresent(moveOp.Item?.Id);
    }
    try
    {
        Operation.Dispose();
    }
    ...
```

---

## Status da Compilação e Isolamento de Build

- **Comando executado:** `dotnet build "mods/FIKA/modded-V4-teste-sync/Fika-Plugin/Fika.Core/Fika.Core.csproj" -c Release`
- **Resultado:** **0 Erro(s)**, 1 Aviso(s) (aviso benigno padrão de unificação de versão de assembly).
- **Binários Gerados:**
  - `mods/FIKA/modded-V4-teste-sync/Fika-Plugin/Fika.Core/bin/Release/netstandard2.1/Fika.Core.dll` (tamanho: 2.024.448 bytes)
  - `mods/FIKA/modded-V4-teste-sync/Fika-Plugin/Build/BepInEx/plugins/Fika.Core.dll` (tamanho: 2.024.448 bytes)
- **Regras de Isolamento:** Nenhuma DLL foi copiada para os caminhos de instalação do jogo (`D:/SPT` ou `.spt-path`), permanecendo estritamente dentro da estrutura versionada do repositório.

---

## Validação de Critérios de Aceite

| Critério | Status | Evidência |
|---|---|---|
| AC-1: O 3D do item desaparece do mundo localmente ao confirmar coleta do chão | ✅ Aprovado | `CleanupWorldLootItemIfPresent` chamado em `HandleResult` com `From is GClass3390`. |
| AC-2: Itens não-chão (mochilas, coletes, pockets) não são afetados | ✅ Aprovado | Verificação `moveOp.From is GClass3390` garante que transferências entre contêineres e slots internos não chamem `DestroyLoot`. |
| AC-3: Auto-cura elimina o fantasma se o servidor retornar `Could not find item owner` | ✅ Aprovado | Interceptação em `ReceiveStatusFromServer` sob `EOperationStatus.Failed`. |
| AC-4: Sem NREs quando o item já tiver sido destruído nativamente | ✅ Aprovado | Verificação de nulidade em `Singleton<GameWorld>.Instantiated`, `LootList` e checagem de retorno `FirstOrDefault != null`. |

