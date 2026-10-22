using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using EFT.InventoryLogic.Operations;
using EFT.UI;
using Fika.Core.Main.ClientClasses;
using Fika.Core.Main.HostClasses;
using Fika.Core.Main.Players;
using Fika.Core.Main.Utils;
using Fika.Core.Networking.Packets.Generic;
using Fika.Core.Networking.Packets.Generic.SubPackets;

namespace Fika.Core.Main.BaseClasses;

/// <summary>
/// Base inventory controller made for Fika
/// </summary>
public class BaseInventoryController : Player.PlayerOwnerInventoryController
{
    /// <summary>
    /// Whether strict inventory syncing is active
    /// </summary>
    public bool StrictSync { get; }

    protected readonly bool _instantLoad;
    protected readonly bool _fastLoad;

    public BaseInventoryController(Player player, Profile profile, bool examined, bool strictSync) : base(player, profile, examined)
    {
        _instantLoad = FikaPlugin.Instance.Settings.InstantLoad;
        _fastLoad = !_instantLoad && FikaPlugin.Instance.Settings.FastLoad;
        StrictSync = strictSync;
    }

    public override SearchContentOperation vmethod_2(SearchableItemItemClass item)
    {
        throw new NotImplementedException();
    }

    public override async Task<IResult> LoadMagazine(AmmoItemClass sourceAmmo, MagazineItemClass magazine, int loadCount, bool ignoreRestrictions)
    {
        // ref: item 023, Fix 02 — mesmo gap do Fix 01 (UnloadMagazine), agora pro Load: nenhum
        // caminho verificava se outro jogador já estava carregando o MESMO carregador
        // compartilhado antes de começar. Confirmado em log real (amigo do usuário): dois
        // jogadores carregando o mesmo carregador ao mesmo tempo fazem o host rejeitar a
        // segunda operação ("Could not find item with id: ...", a munição já tinha sido
        // consumida pela primeira) — ver 023-...-06-fix-02.md §Causa raiz.
        if (RemoteItemLockRegistry.TryGetLocker(magazine.Id, out var lockerNickname))
        {
            return new FailedResult($"{magazine.LocalizedShortName()} is currently in use by {lockerNickname}.", 0);
        }

        // ref: item 023, Fix 05 — confirmado em teste do usuário: enquanto A carrega um carregador
        // vazio com munição solta de um corpo compartilhado, B conseguia pegar essa MESMA munição
        // pro próprio inventário no meio da operação — o load continuava e passava a descontar do
        // inventário de B (sem crash/travamento, mas incoerente: a munição já não estava mais onde
        // o jogo "pensa" que está). A trava do Fix 04 protegia só o carregador, nunca a munição-
        // fonte sendo consumida. Checa e trava a munição pela MESMA via, usando o MESMO token (um
        // perdedor no desempate de qualquer um dos dois recursos cancela a sessão inteira).
        if (RemoteItemLockRegistry.TryGetLocker(sourceAmmo.Id, out var ammoLockerNickname))
        {
            return new FailedResult($"{sourceAmmo.LocalizedShortName()} is currently in use by {ammoLockerNickname}.", 0);
        }

        var fikaPlayer = ResolveFikaPlayer();
        var myNickname = fikaPlayer?.Profile?.GetCorrectedNickname();
        // ref: item 023, Fix 03 — token de desempate pra quando os dois jogadores começam antes
        // de qualquer aviso de rede chegar no outro (janela residual do Fix 01/02, "Opção 1" —
        // ver 023-...-06-fix-03.md).
        var myToken = LocalLockAttemptTracker.GenerateToken();
        BroadcastItemLock(fikaPlayer, magazine.Id, locked: true, myNickname, myToken);
        BroadcastItemLock(fikaPlayer, sourceAmmo.Id, locked: true, myNickname, myToken);
        try
        {
            if (_instantLoad)
            {
                if (Singleton<GUISounds>.Instantiated)
                {
                    Singleton<GUISounds>.Instance.PlayUILoadSound();
                }

                var gstruct = ignoreRestrictions
                    ? magazine.ApplyWithoutRestrictions(this, sourceAmmo, int.MaxValue, true)
                    : magazine.Apply(this, sourceAmmo, int.MaxValue, true);

                return await TryRunNetworkTransaction(gstruct, null);
            }

            if (_fastLoad)
            {
                return await QuickLoadMagazine(sourceAmmo, magazine, loadCount, ignoreRestrictions, myToken);
            }

            return await base.LoadMagazine(sourceAmmo, magazine, loadCount, ignoreRestrictions);
        }
        finally
        {
            BroadcastItemLock(fikaPlayer, magazine.Id, locked: false, myNickname, myToken);
            BroadcastItemLock(fikaPlayer, sourceAmmo.Id, locked: false, myNickname, myToken);
        }
    }

    private async Task<IResult> QuickLoadMagazine(AmmoItemClass sourceAmmo, MagazineItemClass magazine, int loadCount, bool ignoreRestrictions, uint myToken)
    {
        if (loadCount <= 0)
        {
            return new FailedResult("Can not load 0 bullets.", 0);
        }

        StopProcesses();

        var speedPercentage = 100f - Profile.Skills.MagDrillsLoadSpeed + magazine.LoadUnloadModifier;
        var finalLoadSpeed = Singleton<BackendConfigSettingsClass>.Instance.BaseLoadTime * speedPercentage / 100f;
        var loadPerTick = GetLoadPerTick(magazine);

        var operationResult = ignoreRestrictions
            ? magazine.ApplyWithoutRestrictions(this, sourceAmmo, loadPerTick, true)
            : magazine.Apply(this, sourceAmmo, loadPerTick, true);

        if (operationResult.Failed || !CanExecute(operationResult.Value))
        {
            return operationResult.ToResult();
        }

        var readinessResult = await method_30();
        if (readinessResult.Failed)
        {
            return readinessResult;
        }

        var loader = new CustomAmmoLoader(this, magazine, sourceAmmo, loadCount,
            Profile.Skills.MagDrillsLoadProgression, finalLoadSpeed, loadPerTick);
        Interface19_0 = loader;

        // ref: item 023, Fix 03 — registra a tentativa local pra o desempate de rede poder
        // cancelar ESTA operação especificamente se eu perder pro outro jogador. Mesmo token pro
        // carregador e pra munição-fonte (Fix 05): perder em QUALQUER um dos dois cancela a
        // sessão inteira, já que são o mesmo load.
        LocalLockAttemptTracker.Register(magazine.Id, myToken, loader.ForceLoss);
        LocalLockAttemptTracker.Register(sourceAmmo.Id, myToken, loader.ForceLoss);
        // ref: item 023, Fix 04 — acende a trava nativa pro carregador INTEIRO (não só pra
        // munição individual) durante toda a sessão, pra CheckItemAction bloquear
        // automaticamente mover/pegar/mexer no carregador enquanto eu estiver carregando.
        // Fix 05 — mesma trava na munição-fonte, pra impedir outro jogador de pegar/mover a
        // munição que estou consumindo enquanto carrego (ver LoadMagazine, nota do Fix 05).
        NativeItemLockBridge.Lock(magazine.Id);
        NativeItemLockBridge.Lock(sourceAmmo.Id);

        try
        {
            return await Interface19_0.Start();
        }
        finally
        {
            // ref: item 023, Fix 02 — se Start() lançar (ex.: item concorrente removido por
            // outro jogador no meio do loop), Interface19_0 ficava preso não-nulo pra sempre, e
            // Player.cs:1293-1297 (method_30, await TasksExtensions.WaitUntil(() =>
            // Interface19_0 == null)) nunca mais libera NENHUMA interação de load/unload neste
            // controller — exatamente o travamento permanente relatado pelo usuário. Esse mesmo
            // bug já existe no código nativo (Player.cs:1270-1273/1287-1290, sem try/finally
            // ali também), mas só se manifesta no FIKA porque só aqui existe um segundo
            // jogador que pode fazer o item sumir no meio da operação.
            LocalLockAttemptTracker.Unregister(magazine.Id);
            LocalLockAttemptTracker.Unregister(sourceAmmo.Id);
            NativeItemLockBridge.Unlock(magazine.Id);
            NativeItemLockBridge.Unlock(sourceAmmo.Id);
            Interface19_0 = null;
        }
    }

    public override async Task<IResult> UnloadMagazine(MagazineItemClass magazine, bool equipmentBlocked)
    {
        // ref: item 023, Fix 01 — nenhum caminho de UnloadMagazine (nem o nosso, nem o nativo,
        // Player.cs:1276) checava se OUTRO jogador já estava descarregando o MESMO carregador
        // compartilhado antes de começar — a única proteção nativa (method_30/Bool_2) é contra a
        // PRÓPRIA concorrência do jogador, não contra outro ator. Esse aviso otimista via rede
        // fecha a maior parte da janela (Opção 1, não é garantia 100% — ver
        // 023-item-travado-permanente-corpo-compartilhado-06-fix-01.md).
        if (RemoteItemLockRegistry.TryGetLocker(magazine.Id, out var lockerNickname))
        {
            return new FailedResult($"{magazine.LocalizedShortName()} is currently in use by {lockerNickname}.", 0);
        }

        var fikaPlayer = ResolveFikaPlayer();
        var myNickname = fikaPlayer?.Profile?.GetCorrectedNickname();
        // ref: item 023, Fix 03 — mesmo token de desempate do Load, ver comentário em LoadMagazine.
        var myToken = LocalLockAttemptTracker.GenerateToken();
        BroadcastItemLock(fikaPlayer, magazine.Id, locked: true, myNickname, myToken);
        try
        {
            if (_instantLoad)
            {
                return await UnloadAmmoInstantly(magazine, equipmentBlocked);
            }

            if (_fastLoad)
            {
                return await QuickUnloadMagazine(magazine, myToken);
            }

            return await base.UnloadMagazine(magazine, equipmentBlocked);
        }
        finally
        {
            BroadcastItemLock(fikaPlayer, magazine.Id, locked: false, myNickname, myToken);
        }
    }

    /// <summary>
    /// Item 023, Fix 01 — resolve o FikaPlayer dono deste controller pra poder mandar o aviso de
    /// rede. ClientInventoryController e HostInventoryController já expõem essa propriedade cada
    /// um (padrão já existente no mod, não introduzido por este fix). BotInventoryController não
    /// é coberto de propósito: CustomAmmoUnloader só roda pro jogador humano local (_instantLoad/
    /// _fastLoad vêm de FikaPlugin.Instance.Settings, uma tela de configuração do jogador, não de
    /// IA).
    /// </summary>
    private FikaPlayer ResolveFikaPlayer()
    {
        return this switch
        {
            ClientInventoryController client => client.FikaPlayer,
            HostInventoryController host => host.FikaPlayer,
            _ => null
        };
    }

    private static void BroadcastItemLock(FikaPlayer fikaPlayer, string itemId, bool locked, string lockerNickname, uint tieBreakToken)
    {
        if (fikaPlayer == null || string.IsNullOrEmpty(itemId))
        {
            return;
        }

        try
        {
            fikaPlayer.PacketSender.NetworkManager.SendGenericPacket(EGenericSubPacketType.ItemLockNotify,
                ItemLockNotifyPacket.FromValue(itemId, locked, lockerNickname, tieBreakToken), true);
        }
        catch (Exception ex)
        {
            FikaGlobals.LogError($"BroadcastItemLock falhou pra item {itemId} (locked={locked}): {ex}");
        }
    }

    private async Task<IResult> QuickUnloadMagazine(MagazineItemClass magazine, uint myToken)
    {
        StopProcesses();
        var unloadSpeed = 100f - Profile.Skills.MagDrillsUnloadSpeed + magazine.LoadUnloadModifier;
        var unloadOneAmmoSpeed = Singleton<BackendConfigSettingsClass>.Instance.BaseUnloadTime * unloadSpeed / 100f;
        var unloadPerTick = GetLoadPerTick(magazine);

        var awaitClear = await method_30();
        if (awaitClear.Failed)
        {
            return awaitClear;
        }

        var unloader = new CustomAmmoUnloader(this, magazine, unloadPerTick, unloadOneAmmoSpeed, Profile.Skills.MagDrillsLoadProgression);
        Interface19_0 = unloader;

        // ref: item 023, Fix 03 — mesmo registro de desempate do Load, ver QuickLoadMagazine.
        LocalLockAttemptTracker.Register(magazine.Id, myToken, unloader.ForceLoss);
        // ref: item 023, Fix 04 — mesma trava nativa do Load, ver QuickLoadMagazine.
        NativeItemLockBridge.Lock(magazine.Id);

        try
        {
            return await Interface19_0.Start();
        }
        finally
        {
            // ref: item 023, Fix 02 — mesma proteção aplicada em QuickLoadMagazine, por simetria
            // e defesa em profundidade (não há evidência confirmada de que este caminho específico
            // já tenha travado, mas o risco estrutural é idêntico).
            LocalLockAttemptTracker.Unregister(magazine.Id);
            NativeItemLockBridge.Unlock(magazine.Id);
            Interface19_0 = null;
        }
    }

    /// <summary>
    /// Returns how many bullets should be loaded per tick into the <paramref name="magazine"/>
    /// </summary>
    /// <param name="magazine">The magazine to check the <see cref="MagazineItemClass.MaxCount"/> on</param>
    /// <returns>The amount of bullets to load per tick</returns>
    private static int GetLoadPerTick(MagazineItemClass magazine)
    {
        var maxCount = magazine.MaxCount;
        if (maxCount <= 5)
        {
            return 1;
        }

        if (maxCount == 10)
        {
            return 2;
        }

        if (maxCount < 20)
        {
            return 3;
        }

        return 5;
    }

    public override IPlayerSearchController PlayerSearchController { get; }

    private sealed class CustomAmmoLoader : Interface19
    {
        private readonly InventoryController _inventoryController;
        private readonly MagazineItemClass _magazine;
        private readonly AmmoItemClass _sourceAmmo;
        private readonly int _totalLoadCount;
        private readonly bool _isElite;
        private readonly float _baseLoadSpeed;
        private readonly int _loadPerTick;

        private readonly IItemOwner _magazineOwner;
        private readonly IItemOwner _ammoOwner;

        private CancellationTokenSource _cts;
        private float _currentLoadSpeed;
        private volatile bool _forcedLossRequested;

        public bool IsCancelled => _cts?.IsCancellationRequested != false;

        public CustomAmmoLoader(InventoryController inventoryController, MagazineItemClass magazine, AmmoItemClass sourceAmmo,
            int count, bool elite, float loadOneAmmoSpeed, int loadPerTick)
        {
            _inventoryController = inventoryController;
            _magazine = magazine;
            _sourceAmmo = sourceAmmo;
            _totalLoadCount = count;
            _isElite = elite;
            _baseLoadSpeed = loadOneAmmoSpeed;
            _currentLoadSpeed = loadOneAmmoSpeed;

            _magazineOwner = _magazine.Parent.GetOwner();
            _ammoOwner = _sourceAmmo.Parent.GetOwner();
            _loadPerTick = loadPerTick;
        }

        public async Task<IResult> Start()
        {
            ResetToken();
            _cts = new CancellationTokenSource();

            var cancellationHandlerSource = new TaskCompletionSource<IResult>();
            _cts.Token.Register(cancellationHandlerSource.Succeed);
            RaiseEvents(CommandStatus.Begin);

            IResult result;
            try
            {
                result = await await Task.WhenAny(DoLoadLoopAsync(), cancellationHandlerSource.Task);
            }
            catch (Exception ex)
            {
                // ref: item 023, Fix 02 — garante que a trava nativa (List_0/method_19, mesmo
                // mecanismo do item 023 original) seja liberada mesmo se DoLoadLoopAsync lançar.
                // Sem isso, o Begin já levantado em RaiseEvents acima nunca ganha o
                // Succeed/Failed correspondente, e o item fica travado pra outros jogadores
                // pelo resto da raid.
                FikaGlobals.LogError($"[Fika-Inv] CustomAmmoLoader.Start: DoLoadLoopAsync lançou excecao, liberando trava — {ex}");
                Proceed(false);
                throw;
            }

            if (_forcedLossRequested)
            {
                // ref: item 023, Fix 03 — perdi o desempate pro outro jogador (LocalLockAttemptTracker).
                // ForceLoss() já chamou Proceed(false) (liberando a trava nativa); aqui só garanto
                // que o IResult devolvido reflita rejeição, não o "sucesso" que o cancelamento via
                // token natural sempre produz.
                result = new FailedResult($"{_magazine.LocalizedShortName()} is currently in use by another player.", 0);
            }

            Proceed(result.Succeed);
            return result;
        }

        public void ForceLoss()
        {
            _forcedLossRequested = true;
            Proceed(false);
        }

        public void Proceed(bool success = true)
        {
            if (_cts?.IsCancellationRequested != false)
            {
                return;
            }

            ResetToken();
            RaiseEvents(success ? CommandStatus.Succeed : CommandStatus.Failed);
            RefreshIcons(false);
        }

        public void ResetToken()
        {
            if (_cts == null)
            {
                return;
            }

            _cts.Cancel(false);
            _cts.Dispose();
            _cts = null;
        }

        public void TryProceedForItem(Item item)
        {
            if (_magazine == item || _sourceAmmo == item)
            {
                Proceed(true);
            }
        }

        public void RaiseEvents(CommandStatus status)
        {
            var loadCount = Mathf.CeilToInt((float)_totalLoadCount / _loadPerTick);
            var geventArgs = new GEventArgs7(_sourceAmmo, _magazine,
                loadCount, _baseLoadSpeed, status, _inventoryController);
            _magazineOwner.RaiseLoadMagazineEvent(geventArgs);

            if (_magazineOwner != _inventoryController)
            {
                _inventoryController.RaiseLoadMagazineEvent(geventArgs);
            }

            if (_ammoOwner != _magazineOwner)
            {
                _ammoOwner.RaiseLoadMagazineEvent(geventArgs);
            }
        }

        public async Task<IResult> DoLoadLoopAsync()
        {
            var loadedCount = 0;

            while (loadedCount < _totalLoadCount)
            {
                await Task.Delay(Mathf.CeilToInt(_currentLoadSpeed * 1000f));

                if (IsCancelled)
                {
                    break;
                }

                if (_isElite)
                {
                    var progressModifier = Singleton<BackendConfigSettingsClass>.Instance.LoadTimeSpeedProgress;
                    _currentLoadSpeed = Mathf.Clamp(_currentLoadSpeed - (_baseLoadSpeed * progressModifier / 100f), _baseLoadSpeed * 40f / 100f, 10f);
                }

                var gstruct = _magazine.ApplyWithoutRestrictions(_inventoryController, _sourceAmmo, _loadPerTick, true);

                if (gstruct.Failed)
                {
                    return gstruct.ToResult();
                }

                var operation = _inventoryController.ConvertOperationResultToOperation(gstruct.Value);
                var executionSource = new TaskCompletionSource<IResult>();

                _inventoryController.vmethod_1(operation, executionSource.SetResult);

                var operationResult = await executionSource.Task;

                if (operationResult.Failed)
                {
                    return operationResult;
                }

                PlayLoadSound();
                RefreshIcons(loadedCount == _totalLoadCount - 1);

                if (IsCancelled)
                {
                    break;
                }

                // increment loop by the amount loaded per tick instead of single units
                loadedCount += _loadPerTick;
            }
            return SuccessfulResult.New;
        }

        public void RefreshIcons(bool refreshIcon = false)
        {
            if (_sourceAmmo.CurrentAddress != null)
            {
                _sourceAmmo.RaiseRefreshEvent(refreshIcon, true);
            }
            _magazine.RaiseRefreshEvent(refreshIcon, true);
        }

        public void PlayLoadSound()
        {
            if (!Singleton<GUISounds>.Instantiated)
            {
                return;
            }
            Singleton<GUISounds>.Instance.PlayUILoadSound();
        }
    }

    private sealed class CustomAmmoUnloader : Interface19
    {
        private readonly BaseInventoryController _inventoryController;
        private readonly MagazineItemClass _magazine;
        private readonly int _unloadPerTick;
        private readonly float _baseUnloadSpeed;
        private readonly bool _isElite;
        private readonly int _totalAmmoCount;

        private readonly IItemOwner _initialOwner;
        private float _currentUnloadSpeed;
        private int _remainingAmmoCount;
        private CancellationTokenSource _cts;
        private Item _currentAmmoItem;
        private Item _targetItem;
        private bool _isEventActive;
        private volatile bool _forcedLossRequested;

        // ref: item 023, Fix 03 — checagem null-safe (mesmo padrão de CustomAmmoLoader.IsCancelled).
        // Necessária a partir deste fix: ForceLoss() pode zerar _cts externamente (reação a um
        // aviso de rede) enquanto DoUnloadLoopAsync está em andamento; sem isso, a checagem direta
        // de _cts.IsCancellationRequested lançaria NullReferenceException na iteração seguinte.
        private bool IsCancelled => _cts?.IsCancellationRequested != false;

        public CustomAmmoUnloader(BaseInventoryController baseInventoryController, MagazineItemClass magazine, int unloadPerTick, float unloadOneAmmoSpeed, bool isElite)
        {
            _inventoryController = baseInventoryController;
            _magazine = magazine;
            _unloadPerTick = unloadPerTick;
            _baseUnloadSpeed = unloadOneAmmoSpeed;
            _isElite = isElite;
            _initialOwner = magazine.Parent?.GetOwner() ?? baseInventoryController;

            _currentUnloadSpeed = unloadOneAmmoSpeed;
            _totalAmmoCount = magazine.Cartridges.Items.Sum(i => i.StackObjectsCount);
            _remainingAmmoCount = _totalAmmoCount;
        }

        public async Task<IResult> Start()
        {
            Cancel();

            if (_remainingAmmoCount == 0)
            {
                return new GClass1562(_magazine).ToResult();
            }

            _cts = new CancellationTokenSource();
            var cancellationTcs = new TaskCompletionSource<IResult>();

            _cts.Token.Register(() => cancellationTcs.TrySetResult(SuccessfulResult.New));

            IResult loopResult;
            try
            {
                loopResult = await await Task.WhenAny(DoUnloadLoopAsync(), cancellationTcs.Task);
            }
            catch (Exception ex)
            {
                // ref: item 023, Fix 02 — mesma proteção do CustomAmmoLoader.Start, por simetria.
                FikaGlobals.LogError($"[Fika-Inv] CustomAmmoUnloader.Start: DoUnloadLoopAsync lançou excecao, liberando trava — {ex}");
                Proceed(false);
                throw;
            }

            if (_forcedLossRequested)
            {
                // ref: item 023, Fix 03 — mesma lógica do CustomAmmoLoader.Start, ver comentário lá.
                loopResult = new FailedResult($"{_magazine.LocalizedShortName()} is currently in use by another player.", 0);
            }

            Proceed(loopResult.Succeed);
            return loopResult;
        }

        public void ForceLoss()
        {
            _forcedLossRequested = true;
            Proceed(false);
        }

        public void Cancel()
        {
            if (_cts == null)
            {
                return;
            }

            _cts.Cancel(false);
            _cts.Dispose();
            _cts = null;
        }

        public void Proceed(bool success)
        {
            Cancel();
            if (_isEventActive)
            {
                RaiseUnloadEvent(success ? CommandStatus.Succeed : CommandStatus.Failed);
            }
        }

        public void TryProceedForItem(Item item)
        {
            if (_magazine == item || _currentAmmoItem == item || _targetItem == item)
            {
                Proceed(true);
            }
        }

        private void PlayUnloadSound()
        {
            if (!Singleton<GUISounds>.Instantiated)
            {
                return;
            }
            Singleton<GUISounds>.Instance.PlayUIUnloadSound();
        }

        private async Task<IResult> DoUnloadLoopAsync()
        {
            var delayTask = GetDelayTask();

            try
            {
                while (!IsCancelled)
                {
                    if (_magazine.Cartridges.Items.LastOrDefault() is not AmmoItemClass ammoItem)
                    {
                        break;
                    }

                    var findPlaceResult = InteractionsHandlerClass.QuickFindAppropriatePlace(ammoItem, _inventoryController,
                        _inventoryController.Inventory.Equipment.ToEnumerable(),
                        InteractionsHandlerClass.EMoveItemOrder.UnloadAmmo, true);

                    if (findPlaceResult.Failed)
                    {
                        return findPlaceResult.ToResult();
                    }

                    ItemAddress targetAddress = null;
                    Item targetItem = null;
                    var interactionValue = findPlaceResult.Value;

                    if (interactionValue is GInterface428 moveOperation)
                    {
                        targetAddress = moveOperation.To;
                    }
                    else if (interactionValue is GInterface429 mergeOperation)
                    {
                        targetItem = mergeOperation.TargetItem;
                    }

                    if (targetAddress == null && targetItem == null)
                    {
                        break;
                    }

                    if (_currentAmmoItem != ammoItem || targetItem != _targetItem)
                    {
                        if (_isEventActive)
                        {
                            RaiseUnloadEvent(CommandStatus.Succeed);
                        }
                        _currentAmmoItem = ammoItem;
                        _targetItem = targetItem;
                        RaiseUnloadEvent(CommandStatus.Begin);
                    }

                    await delayTask;

                    if (IsCancelled)
                    {
                        break;
                    }

                    delayTask = GetDelayTask();

                    if (_isElite)
                    {
                        var speedModifier = _baseUnloadSpeed * Singleton<BackendConfigSettingsClass>.Instance.LoadTimeSpeedProgress / 100f;
                        _currentUnloadSpeed = Mathf.Clamp(_currentUnloadSpeed - speedModifier, _baseUnloadSpeed * 40f / 100f, 10f);
                    }

                    var applyResult = (_targetItem != null)
                        ? AmmoItemClass.ApplyToAmmo(_currentAmmoItem, _targetItem, _unloadPerTick, _inventoryController, true)
                        : AmmoItemClass.ApplyToAddress(_currentAmmoItem, targetAddress, _unloadPerTick, _inventoryController, true);

                    if (applyResult.Failed)
                    {
                        return applyResult.ToResult();
                    }

                    GInterface432 operationResult = new GClass3420(applyResult.Value);
                    var operation = _inventoryController.ConvertOperationResultToOperation(operationResult) as GClass3514;

                    var executionTcs = new TaskCompletionSource<IResult>();

                    _inventoryController.vmethod_1(operation, new Callback(res => executionTcs.SetResult(res)));

                    var executionResult = await executionTcs.Task;
                    if (executionResult.Failed)
                    {
                        return executionResult;
                    }

                    _remainingAmmoCount -= _unloadPerTick;
                    _currentAmmoItem.RaiseRefreshEvent(false, true);
                    _magazine.RaiseRefreshEvent(_remainingAmmoCount == 0, true);
                    _targetItem?.RaiseRefreshEvent(false, true);

                    PlayUnloadSound();
                }

                return SuccessfulResult.New;
            }
            finally
            {
                if (_isEventActive)
                {
                    RaiseUnloadEvent(CommandStatus.Succeed);
                }
            }
        }

        private void RaiseUnloadEvent(CommandStatus status)
        {
            var currentOwner = _magazine.Parent?.GetOwner();
            var owner = _initialOwner ?? currentOwner ?? _inventoryController;

            // ref: INVESTIGAÇÃO-TEMP (carregador travado pra outro jogador após unload num
            // corpo compartilhado) — gated por FikaPlugin.Instance.Settings.LogInventoryLockLifecycle
            // (default false — este era o log de maior volume: dispara em TODO tick de unload, não
            // só no início/fim). Remover depois que a causa raiz for confirmada ou descartada (ver
            // mods/FIKA/memory/sessions.md).
            if (FikaPlugin.Instance.Settings.LogInventoryLockLifecycle.Value)
            {
                FikaGlobals.LogInfo($"[INVESTIGAÇÃO-UNLOAD] RaiseUnloadEvent({status}) magazine={_magazine?.Id} " +
                    $"owner={owner?.GetType().Name}#{owner?.GetHashCode()} currentOwner={currentOwner?.GetType().Name}#{currentOwner?.GetHashCode()} " +
                    $"inventoryController={_inventoryController?.GetType().Name}#{_inventoryController?.GetHashCode()}");
                if (currentOwner != null && currentOwner != owner)
                {
                    FikaGlobals.LogWarning($"[INVESTIGAÇÃO-UNLOAD] Divergência de dono em RaiseUnloadEvent({status}) - magazine {_magazine?.Id}: " +
                        $"_initialOwner/owner={owner?.GetType().Name}#{owner?.GetHashCode()} != currentOwner={currentOwner.GetType().Name}#{currentOwner.GetHashCode()}");
                }
            }

            var unloadCount = Mathf.CeilToInt((float)_totalAmmoCount / _unloadPerTick);

            var eventArgs = new GEventArgs8(_currentAmmoItem, _targetItem, _magazine, _totalAmmoCount - _remainingAmmoCount, unloadCount,
                                            _baseUnloadSpeed, status, _inventoryController);

            owner.RaiseUnloadMagazineEvent(eventArgs);
            if (currentOwner != null && currentOwner != owner)
            {
                currentOwner.RaiseUnloadMagazineEvent(eventArgs);
            }
            if (owner != _inventoryController && currentOwner != _inventoryController)
            {
                _inventoryController.RaiseUnloadMagazineEvent(eventArgs);
            }

            _isEventActive = (status == CommandStatus.Begin);
        }

        private Task GetDelayTask()
        {
            return Task.Delay(Mathf.CeilToInt(_currentUnloadSpeed * 1000f));
        }
    }
}

