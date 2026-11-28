using System.Linq;
using EFT.Interactive;
using System;
using Comfort.Common;
using EFT;
using Fika.Core.Main.Utils;
using static Fika.Core.Main.ClientClasses.ClientInventoryController;

namespace Fika.Core.Main.ClientClasses;

public sealed class ClientInventoryOperationHandler : IDisposable
{
    public ClientInventoryController InventoryController;
    public BaseInventoryOperationClass Operation;
    public Callback Callback;

    public IResult OperationResult;
    public ServerOperationStatus ServerStatus;

    public Callback ExecuteResultDelegate;
    public Callback HandleResultDelegate;
    public Action<ServerOperationStatus> ServerStatusDelegate;

    public void Set(ClientInventoryController inventoryController, BaseInventoryOperationClass operation, Callback callback)
    {
        InventoryController = inventoryController;
        Operation = operation;
        Callback = callback;
    }

    public static ClientInventoryOperationHandler CreateInstance()
    {
        return new ClientInventoryOperationHandler();
    }

    private ClientInventoryOperationHandler()
    {
        ExecuteResultDelegate = ExecuteResult;
        HandleResultDelegate = HandleResult;
        ServerStatusDelegate = ReceiveStatusFromServer;
    }

    public void ReceiveStatusFromServer(ServerOperationStatus serverStatus)
    {
        ServerStatus = serverStatus;
        switch (serverStatus.Status)
        {
            case EOperationStatus.Started:
                Operation.method_0(ExecuteResultDelegate);
                return;
            case EOperationStatus.Succeeded:
                HandleResultDelegate(SuccessfulResult.New);
                return;
            case EOperationStatus.Failed:
                FikaGlobals.LogError($"{InventoryController.ID} - Client operation rejected by server: {Operation.Id} - {Operation}\r\nReason: {serverStatus.Error}");

                // Auto-recuperação visual de inventário/contêineres em caso de rejeição de movimento (TRL-Fixes #2)
                if (Operation is MoveOperationClass moveOp)
                {
                    try
                    {
                        moveOp.From?.Container?.ParentItem?.RaiseRefreshEvent(true, true);
                        moveOp.To?.Container?.ParentItem?.RaiseRefreshEvent(true, true);
                    }
                    catch (Exception ex)
                    {
                        // ref: AUD-01-04 (docs/relatorio-auditoria-codigo-01.md)
                        FikaGlobals.LogError($"{InventoryController?.ID} - RaiseRefreshEvent falhou após rejeição do servidor: {ex}");
                    }
                }

                // ref: item 032 — Auto-cura: se a coleta falhou porque o dono no mundo não existe mais no Host,
                // remove o modelo 3D fantasma local da cena para evitar tentativas repetidas de coleta.
                if (Operation is MoveOperationClass failedMove && failedMove.From is GClass3390 &&
                    serverStatus.Error != null && serverStatus.Error.IndexOf("Could not find item owner", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    CleanupWorldLootItemIfPresent(failedMove.Item?.Id);
                }

                HandleResultDelegate(new FailedResult(serverStatus.Error));
                break;
            default:
                FikaGlobals.LogError("ReceiveStatusFromServer: Status was missing?");
                break;
        }
    }

    private void ExecuteResult(IResult executeResult)
    {
        if (!executeResult.Succeed)
        {
            FikaGlobals.LogError($"{InventoryController.ID} - Client operation critical failure: {Operation.Id} server status:  - {Operation}\r\nError: {executeResult.Error}");
        }
        HandleResultDelegate(executeResult);
    }

    private void HandleResult(IResult result)
    {
        var result2 = OperationResult;
        if (result2?.Failed != true)
        {
            OperationResult = result;
        }
        var serverStatus = ServerStatus.Status;
        if (!serverStatus.Finished())
        {
            return;
        }
        var localStatus = Operation.Status;
        if (localStatus.InProgress())
        {
            if (Operation is GInterface441 ginterface)
            {
                ginterface.Terminate();
            }
            return;
        }
        try
        {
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
                catch (Exception ex)
                {
                    // ref: AUD-01-04 (docs/relatorio-auditoria-codigo-01.md)
                    FikaGlobals.LogError($"{InventoryController?.ID} - Operation.Dispose() falhou: {Operation?.Id} - {ex}");
                }
            }
            if (serverStatus != localStatus && localStatus.Finished())
            {
                FikaGlobals.LogError($"{InventoryController?.ID} - Operation critical failure - status mismatch: {Operation?.Id} server status: {serverStatus} client status: {localStatus} - {Operation}");
            }
            Callback?.Invoke(OperationResult);
        }
        finally
        {
            InventoryController?.ReturnHandler(this);
        }
    }

    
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

    public void Dispose()
    {
        Operation = null;
        Callback = null;
        InventoryController = null;
        OperationResult = null;
        ServerStatus = default;
    }
}