// © 2026 Lacyway All Rights Reserved

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using EFT.InventoryLogic.Operations;
using Fika.Core.Main.Patches.InventoryPatches;
using Fika.Core.Main.Players;
using Fika.Core.Main.Utils;

namespace Fika.Core.Main.ObservedClasses;

public sealed class ObservedInventoryController : Player.PlayerInventoryController, Interface18
{
    private readonly static FieldInfo _setInHandsCallbackField = typeof(Player)
        .GetField("_setInHandsCallback", BindingFlags.NonPublic | BindingFlags.Instance);

    private readonly IPlayerSearchController _searchController;
    private readonly FikaPlayer _fikaPlayer;

    // ref: item 030 Fix 01 — uma troca de carregador na arma em mãos (InsertMagOperation /
    // PullOutMagOperation) dura ~2–3 s; acima disto a operação é considerada presa.
    private const float StuckMagazineHandsOperationSeconds = 8f;

    private sealed class HandsOperationWatch
    {
        public bool Completed;
    }

    public override bool HasDiscardLimits
    {
        get
        {
            return false;
        }
    }

    public override IPlayerSearchController PlayerSearchController
    {
        get
        {
            return _searchController;
        }
    }

    public ObservedInventoryController(Player player, Profile profile, bool examined, MongoID firstId, ushort firstOperationId, bool aiControl) : base(player, profile, examined)
    {
        MongoID_0 = firstId;
        Ushort_0 = firstOperationId;
        _searchController = new AISearchControllerClass();
        _fikaPlayer = (FikaPlayer)player;
    }

    public override void AddDiscardLimits(Item rootItem, IEnumerable<DestroyedItemsStruct> destroyedItems)
    {
        // Do nothing
    }

    public override IEnumerable<DestroyedItemsStruct> GetItemsOverDiscardLimit(Item item)
    {
        return [];
    }

    public override bool HasDiscardLimit(Item item, out int limit)
    {
        limit = 0;
        return false;
    }

    public override GStruct156<bool> TryThrowItem(Item item, Callback callback = null, bool silent = false)
    {
        ThrowItem(item, false, callback);
        return true;
    }

    public override GStruct155 CheckItemAction(Item item, ItemAddress location)
    {
        if (item.CurrentAddress == null)
        {
            return default;
        }
        if (!item.CheckForLockable(out var lockableComponent))
        {
            return new InteractionsHandlerClass.GClass1593(lockableComponent);
        }
        if (location != null && !location.Container.ParentItem.CheckForLockable(out lockableComponent))
        {
            return new InteractionsHandlerClass.GClass1593(lockableComponent);
        }
        var flag = false;
        if (item is CompoundItem compoundItem)
        {
            foreach (var item2 in compoundItem.GetAllItems())
            {
                foreach (var geventArgs in List_0)
                {
                    // this block is redundant during this check and isn't really meant to be used as it triggers a deny if player drags currently equipped item out of a slot
                    /*if (item2 == geventArgs.Item)
                    {
                        FikaGlobals.LogError($"{item2.LocalizedShortName()} was same as queued process: {geventArgs.Item.LocalizedShortName()}");
                        flag = true;
                    }*/
                    if (geventArgs.Location != null && geventArgs.Location.Container.ParentItem == item2)
                    {
#if DEBUG
                        FikaGlobals.LogError($"{item2.LocalizedShortName()} was parentItem of: {geventArgs.Item.LocalizedShortName()}");
#endif
                        flag = true;
                    }
                    if (location != null && geventArgs.Location != null && smethod_0(item2, location, geventArgs.Item, geventArgs.Location))
                    {
#if DEBUG
                        FikaGlobals.LogError($"{item2.LocalizedShortName()} failed to process on smethod_0");
#endif
                        flag = true;
                    }
                    if (flag)
                    {
#if DEBUG
                        FikaGlobals.LogError($"Flag hit, gevent was {geventArgs.GetType().Name}");
#endif
                        // ref: INVESTIGAÇÃO-TEMP (carregador travado pra outro jogador) — gated por
                        // FikaPlugin.Instance.Settings.LogInventoryLockLifecycle (default false).
                        // Remover junto com os outros logs da mesma tag quando a causa raiz for
                        // confirmada ou descartada.
                        if (FikaPlugin.Instance.Settings.LogInventoryLockLifecycle.Value)
                        {
                            FikaGlobals.LogWarning($"[INVESTIGAÇÃO-UNLOAD] CheckItemAction (ramo CompoundItem) bloqueou {item?.Id} ({item?.LocalizedShortName()}) " +
                                $"por {geventArgs.GetType().Name} pendente - controller={GetType().Name}#{GetHashCode()} itemSubItem={item2?.Id} eventItem={geventArgs.Item?.Id}");
                        }
                        return new GClass1561(item, ParentItem.GetRootItem());
                    }
                }
            }
        }
        foreach (var geventArgs2 in List_0)
        {
            var lambda = new Class2447();
            if (geventArgs2 is GEventArgs7 geventArgs3 && (geventArgs3.TargetItem == item || geventArgs3.Item == item))
            {
#if DEBUG
                FikaGlobals.LogError($"{item.LocalizedShortName()} was in a GEventArgs7");
#endif
                flag = true;
            }
            if (geventArgs2 is GEventArgs8 geventArgs4 && (geventArgs4.FromItem == item || geventArgs4.Item == item || geventArgs4.TargetItem == item))
            {
#if DEBUG
                FikaGlobals.LogError($"{item.LocalizedShortName()} was in a GEventArgs8");
#endif
                // ref: INVESTIGAÇÃO-TEMP (carregador travado pra outro jogador após unload num
                // corpo compartilhado) — gated por FikaPlugin.Instance.Settings.LogInventoryLockLifecycle
                // (default false, ver nota em RaiseUnloadEvent em BaseInventoryController.cs).
                if (FikaPlugin.Instance.Settings.LogInventoryLockLifecycle.Value)
                {
                    FikaGlobals.LogWarning($"[INVESTIGAÇÃO-UNLOAD] CheckItemAction bloqueou {item?.Id} ({item?.LocalizedShortName()}) por GEventArgs8 pendente - " +
                        $"controller={GetType().Name}#{GetHashCode()} status={geventArgs4.Status} fromItem={geventArgs4.FromItem?.Id} " +
                        $"targetItem={geventArgs4.TargetItem?.Id} eventItem={geventArgs4.Item?.Id}");
                }
                flag = true;
            }
            if (geventArgs2 is GEventArgs2 geventArgs5 && item == geventArgs5.To.Container.ParentItem)
            {
#if DEBUG
                FikaGlobals.LogError($"{item.LocalizedShortName()} was in a GEventArgs2");
#endif
                flag = true;
            }
            if (geventArgs2 is GEventArgs3 geventArgs6)
            {
                if (item.Parent.Container.ParentItem == geventArgs6.Item)
                {
#if DEBUG
                    FikaGlobals.LogError($"{item.LocalizedShortName()} was in a GEventArgs3 and ParentItem was event Item");
#endif
                    flag = true;
                }
                if (Equals(geventArgs6.From, location))
                {
#if DEBUG
                    FikaGlobals.LogError($"{item.LocalizedShortName()} was in a GEventArgs6 and From was same as Location");
#endif
                    flag = true;
                }
            }
            lambda.inOutHandsProcess = geventArgs2 as GEventArgs17;
            if (lambda.inOutHandsProcess != null)
            {
                bool collidesViaHands =
                    item.GetAllParentItemsAndSelf(false).Any(lambda.method_1) ||
                    location?.Container.ParentItem.GetAllParentItemsAndSelf(false).Any(lambda.method_1) == true;

                // ref: item 004 (colisão cura + swap magazine) — generaliza o fix do item 003
                // (PA-01-02): tolera QUALQUER transição de mãos recente na MESMA arma/MESMO
                // jogador (carregador, item de cura, granada, faca, reanimação) que não seja,
                // ela própria, um saque/guarda real dessa arma. Qualquer outra colisão via
                // inOutHandsProcess continua bloqueada.
                if (collidesViaHands && !IsSelfReferentialHandsTransition(item, lambda.inOutHandsProcess))
                {
#if DEBUG
                    FikaGlobals.LogError($"{item.LocalizedShortName()} failed inOutHandsProcess check (not a self-referential hands transition)");
#endif
                    flag = true;
                }
            }
            // ref: item 006 (Fix 1b) — tolera colisão genérica só quando geventArgs2 é um evento de
            // bookkeeping (GEventArgs9/10) recente do PRÓPRIO jogador no MESMO item (nunca
            // concorrência real — List_0 é por jogador). Qualquer outro tipo de evento continua
            // marcando flag = true normalmente.
            if (item == geventArgs2.Item && !IsRecentSelfHandsBookkeepingEvent(item, geventArgs2))
            {
#if DEBUG
                FikaGlobals.LogError($"{item.LocalizedShortName()} item was same as GEventArgs2.Item");
#endif
                flag = true;
            }
            if (location != null && geventArgs2.Location != null && smethod_0(item, location, geventArgs2.Item, geventArgs2.Location))
            {
#if DEBUG
                FikaGlobals.LogError($"{item.LocalizedShortName()} failed to process smethod_0 v2");
#endif
                flag = true;
            }
            if (flag)
            {
#if DEBUG
                FikaGlobals.LogError($"Flag hit, gevent was {geventArgs2.GetType().Name}");
#endif
                // ref: INVESTIGAÇÃO-TEMP (carregador travado pra outro jogador) — gated por
                // FikaPlugin.Instance.Settings.LogInventoryLockLifecycle (default false).
                if (FikaPlugin.Instance.Settings.LogInventoryLockLifecycle.Value)
                {
                    FikaGlobals.LogWarning($"[INVESTIGAÇÃO-UNLOAD] CheckItemAction bloqueou {item?.Id} ({item?.LocalizedShortName()}) " +
                        $"por {geventArgs2.GetType().Name} pendente (status={geventArgs2.Status}) - controller={GetType().Name}#{GetHashCode()} " +
                        $"eventItem={geventArgs2.Item?.Id} eventOwnerId={geventArgs2.OwnerId} location={location?.Container?.ID}");
                }
                return new GClass1561(item, ParentItem.GetRootItem());
            }
        }
        if (!method_16(item, location))
        {
            return default;
        }
        return new GClass1568(item, location);
    }

    // ref: PA-01-01/PA-01-02 (item 003) + item 004 (colisão cura + swap magazine, generalização) —
    // instância (não static, precisa de "this" como o TraderControllerClass dono de List_0/
    // InOutHandsProcessTimestampPatch). Reconhece que uma colisão com inOutHandsProcess é uma
    // transição de mãos recente e legítima do MESMO jogador na MESMA arma (troca de carregador,
    // arma reequipada após cura/granada/faca/reanimação) — e não um saque/guarda real dessa arma
    // nem concorrência de outro jogador (impossível aqui: TryGetPendingBegin já é escopado por
    // TraderControllerClass = por jogador). Ver spec técnica do item 004 §1.3. // ref: CR-01-01
    private bool IsSelfReferentialHandsTransition(Item item, GEventArgs17 inOutHandsProcess)
    {
        // ref: item 006 (Fix 1a) — remove a restrição a MagazineItemClass: cobre também o corner
        // case cura→faca/granada/troca-de-arma (não só troca de carregador).
        if (inOutHandsProcess?.Item is not Weapon weapon)
        {
            return false;
        }

        if (!InOutHandsProcessTimestampPatch.TryGetPendingBegin(this, weapon, out var movedItem, out var elapsed))
        {
            return false;
        }

        // TODO confirmar (P-3.1, herdada do item 003): janela de graça calibrada por
        // instrumentação temporária antes de fechar o item.
        const float GraceWindowSeconds = 0.35f;

        // movedItem == weapon é o único cenário que deve continuar bloqueado: um saque/guarda
        // real desta MESMA arma em voo (ver spec técnica do item 004 §1.3).
        return movedItem != null && movedItem != weapon && elapsed <= GraceWindowSeconds;
    }

    // ref: item 006 (Fix 1b) — instância (mesmo padrão de IsSelfReferentialHandsTransition).
    // Reconhece que uma colisão genérica (item == geventArgs2.Item) contra um evento de
    // bookkeeping GEventArgs9 ("BeginSetInHands")/GEventArgs10 ("BeginRemoveFromHands") recente é
    // uma transição de mãos legítima do MESMO jogador no MESMO item — não concorrência real
    // (List_0 já é escopado por TraderControllerClass = por jogador) nem qualquer outro tipo de
    // evento. Ver spec técnica do item 006 §1.1/§1.3.
    private bool IsRecentSelfHandsBookkeepingEvent(Item item, GEventArgs1 geventArgs)
    {
        if (geventArgs is not (GEventArgs9 or GEventArgs10))
        {
            return false;
        }

        if (!HandsBookkeepingTimestampPatch.TryGetPendingTimestamp(this, item, out var elapsed))
        {
            return false;
        }

        // ref: item 006 §1.3 — NÃO reaproveita GraceWindowSeconds (0.35f) do item 003/004: aquela
        // constante limita a sobreposição quase instantânea das duas metades de UM swap de
        // carregador. Aqui a janela é o tempo real de uma animação de guardar/sacar arma inteira
        // — tipicamente > 1s no EFT. TODO confirmar (instrumentação temporária, mesmo padrão de
        // P-3.1): valor abaixo é um teto conservador de segurança, não calibrado por medição real.
        const float HandsBookkeepingGraceWindowSeconds = 2.5f;
        return elapsed <= HandsBookkeepingGraceWindowSeconds;
    }

    public override bool CheckOverLimit(IEnumerable<Item> items, ItemAddress to, bool useItemCountInEquipment, out InteractionsHandlerClass.GClass1609 error)
    {
        error = null;
        return true;
    }

    public override bool IsLimitedAtAddress(Item item, ItemAddress address, out int limit)
    {
        return IsLimitedAtAddress(item.TemplateId, address, out limit);
    }

    public override bool IsLimitedAtAddress(string templateId, ItemAddress address, out int limit)
    {
        limit = -1;
        return false;
    }

    public override void StrictCheckMagazine(MagazineItemClass magazine, bool status, int skill = 0, bool notify = false, bool useOperation = true)
    {
        // Do nothing
    }

    public override void OnAmmoLoadedCall(int count)
    {
        // Do nothing
    }

    public override void OnAmmoUnloadedCall(int count)
    {
        // Do nothing
    }

    public override void OnMagazineCheckCall()
    {
        // Do nothing
    }

    public override bool IsInventoryBlocked()
    {
        return false;
    }

    public override bool vmethod_0(BaseInventoryOperationClass operation)
    {
        return true;
    }

    public override SearchContentOperation vmethod_2(SearchableItemItemClass item)
    {
        return null;
    }

    public override void InProcess(TraderControllerClass executor, Item item, ItemAddress to, bool succeed, GInterface438 operation, Callback callback)
    {
        if (!succeed)
        {
            callback.Succeed();
            return;
        }
        if (!executor.CheckTransferOwners(item, to, out var error))
        {
            callback.Fail(error.ToString());
            return;
        }
        HandleInProcess(item, to, operation, callback);
        _fikaPlayer.StatisticsManager.OnGrabLoot(item);
    }

    private void HandleInProcess(Item item, ItemAddress to, GInterface438 operation, Callback callback)
    {
        Player.Class1350 handler = new()
        {
            player_0 = _fikaPlayer,
            callback = callback
        };

        if (!_fikaPlayer.HealthController.IsAlive)
        {
            handler.callback.Succeed();
            return;
        }

        if ((item.Parent != to || operation is FoldOperationClass) && handler.player_0.HandsController.CanExecute(operation))
        {
            _setInHandsCallbackField.SetValue(handler.player_0, handler.callback);
            // ref: PA-01-02 — InProcess é sobrescrito aqui e nunca passa por Player.TrySetInHands,
            // então o item efetivamente entrando nas mãos (a arma, num saque, ou o item aninhado,
            // ex. carregador, num reload/swap) precisa ser registrado diretamente, sem Harmony.
            InOutHandsProcessTimestampPatch.SetPendingMovedItem(item);
            RaiseInOutProcessEvents(new GEventArgs17(handler.player_0.HandsController.Item, CommandStatus.Begin, this));

            // ref: item 030 Fix 01 — o callback só é chamado quando a operação de mãos termina.
            // Numa troca de carregador ela é animada (InsertMagOperation, Assembly-CSharp/EFT/Player.cs:6209)
            // e só termina por evento de animação, que no personagem observado pode nunca chegar:
            // sem o callback o host nunca responde ao dono e a arma dele trava. Vigia e força o fim.
            var watch = new HandsOperationWatch();
            var handsController = handler.player_0.HandsController;
            handsController.Execute(operation, result =>
            {
                // ref: item 030 Fix 02 — o FastForward da InsertMagOperation chama method_5 duas vezes
                // (OnMagInsertedToWeapon e OnAddAmmoInChamber); a segunda completava de novo a tarefa
                // já concluída (InvalidOperationException em TaskCompletionSource.SetResult). Só a primeira conta.
                if (watch.Completed)
                {
                    return;
                }
                watch.Completed = true;
                handler.method_1(result);
            });

            if (!watch.Completed && handsController is Player.FirearmController firearmController && IsMagazineOperation(operation))
            {
                // ref: item 030 Fix 02 — no personagem observado a troca de carregador pelo inventário
                // (InsertMagOperation/PullOutMagOperation) NUNCA termina sozinha: 18 de 18 casos medidos pelo
                // Fix 01 (raid 9YNL7Q), com 2–19 m de distância e inventário aberto ou fechado. Esperar só
                // deixava o inventário do dono "sendo modificado" e fazia o host recusar outras ações dele
                // (ex.: trocar de arma). Termina na hora com os mesmos passos que a animação faria.
                FinishObservedMagazineOperationNow(firearmController, operation);

                if (!watch.Completed)
                {
                    // ref: item 030 Fix 01 — rede de segurança se o término imediato não concluir.
                    _fikaPlayer.StartCoroutine(ForceFinishStuckMagazineOperation(watch, handsController, operation));
                }
            }
            return;
        }

        if (operation is FoldOperationClass && !handler.player_0.HandsController.CanExecute(operation))
        {
            handler.callback.Fail("Can't perform operation");
            return;
        }

        handler.callback.Succeed();
    }

    // ref: item 030 Fix 01 — só carregador entrando/saindo da arma (caso comprovado pelos logs).
    // Encher carregador ou escopeta bala a bala pode legitimamente demorar e não entra aqui.
    private static bool IsMagazineOperation(GInterface438 operation)
    {
        if (operation is GInterface443 first && first.Item1 is MagazineItemClass)
        {
            return true;
        }

        return operation is GInterface444 second && second.Item2 is MagazineItemClass;
    }

    // ref: item 030 Fix 02 — termina na hora a troca de carregador recém-iniciada no observado.
    private void FinishObservedMagazineOperationNow(Player.FirearmController firearmController, GInterface438 operation)
    {
        var currentOperation = firearmController.CurrentOperation;
        if (currentOperation == null || currentOperation.State == Player.EOperationState.Finished)
        {
            return;
        }

        try
        {
            currentOperation.FastForward();
        }
        catch (Exception ex)
        {
            FikaGlobals.LogError($"[Item030-Fix02] Término imediato da troca de carregador falhou em {_fikaPlayer.Profile?.GetCorrectedNickname()} " +
                $"(etapa {currentOperation.GetType().Name}, operação {operation.GetType().Name}): {ex.Message}");
        }
    }

    // ref: item 030 Fix 01 — FastForward executa os passos que a animação faria
    // (OnMagAppeared/OnMagInsertedToWeapon/OnAddAmmoInChamber → Succeed, Player.cs:6209+) e termina
    // a operação com sucesso; é o mesmo recurso que ObservedFirearmController.OnPlayerDead usa.
    private IEnumerator ForceFinishStuckMagazineOperation(HandsOperationWatch watch, object handsController, GInterface438 operation)
    {
        var startTime = Time.time;
        yield return new WaitForSeconds(StuckMagazineHandsOperationSeconds);

        if (watch.Completed || _fikaPlayer == null || !ReferenceEquals(_fikaPlayer.HandsController, handsController))
        {
            yield break;
        }

        if (handsController is not Player.FirearmController firearmController)
        {
            yield break;
        }

        var currentOperation = firearmController.CurrentOperation;
        if (currentOperation == null || currentOperation.State == Player.EOperationState.Finished)
        {
            yield break;
        }

        // Diagnóstico: por que a animação não terminou sozinha neste personagem observado.
        var distance = -1f;
        try
        {
            var camera = CameraClass.Instance?.Camera;
            if (camera != null)
            {
                distance = Vector3.Distance(camera.transform.position, _fikaPlayer.Position);
            }
        }
        catch (Exception)
        {
            // só diagnóstico
        }

        FikaGlobals.LogWarning($"[Item030-Fix01] Troca de carregador presa em {_fikaPlayer.Profile?.GetCorrectedNickname()} há {Time.time - startTime:F1}s — forçando o fim. " +
            $"Etapa: {currentOperation.GetType().Name} ({currentOperation.State}); operação: {operation.GetType().Name}; " +
            $"inventário aberto: {_fikaPlayer.IsInventoryOpened}; distância da câmera: {distance:F0}m; ativo: {_fikaPlayer.enabled}; " +
            $"vivo: {_fikaPlayer.HealthController?.IsAlive}.");

        try
        {
            currentOperation.FastForward();
        }
        catch (Exception ex)
        {
            FikaGlobals.LogError($"[Item030-Fix01] FastForward falhou: {ex}");
        }

        if (watch.Completed)
        {
            FikaGlobals.LogInfo($"[Item030-Fix01] Troca de carregador concluída após o FastForward ({_fikaPlayer.Profile?.GetCorrectedNickname()}).");
        }
        else
        {
            FikaGlobals.LogError($"[Item030-Fix01] Troca de carregador continua sem concluir após o FastForward ({_fikaPlayer.Profile?.GetCorrectedNickname()}); etapa atual: {firearmController.CurrentOperation?.GetType().Name}.");
        }
    }

    public override void GetTraderServicesDataFromServer(string traderId)
    {
        // Do nothing
    }

    public void SetNewID(MongoID newId)
    {
        MongoID_0 = newId;
    }

    OperationDataStruct Interface18.CreateOperationFromDescriptor(BaseDescriptorClass descriptor)
    {
        method_13(descriptor);
        return descriptor.ToInventoryOperation(_fikaPlayer);
    }
}
