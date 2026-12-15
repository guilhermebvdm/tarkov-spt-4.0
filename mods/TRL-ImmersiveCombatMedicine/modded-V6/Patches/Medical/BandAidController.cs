using BepInEx;
using Comfort.Common;
using EFT;
using EFT.Communications;
using EFT.InventoryLogic;
using EFT.HealthSystem;
using EFT.UI;
using HarmonyLib;
using System;
using System.Collections;
using System.Collections.Generic;
using BepInEx.Configuration;
using System.Reflection;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using TRLImmersiveCombatMedicine;
using TRLImmersiveCombatMedicine.Helpers;
using TRLImmersiveCombatMedicine.Trauma;

namespace TRLImmersiveCombatMedicine.Medical
{
    public class BandAidController : MonoBehaviour
    {
        public static BandAidController Instance;
        private bool _isMedicModeActive = false;
        private Player _targetPatient = null;

        // Controle da Animação
        private bool _isHealingInProgress = false;
        private Item _itemBeingUsed = null;
        private Coroutine _activeHealCoroutine = null;
        // ref: item 024 — espelha _itemBeingUsed (setado/resetado nos MESMOS pontos, nunca
        // sozinho): gate de escopo do EmergencyDrop, exclusivo a itens de cirurgia (CMS/Surv12).
        private bool _currentHealIsSurgery = false;
        // ref: item 025 / CR-01-01 — cache do resultado de IsSurgery pro item médico que o
        // JOGADOR está segurando em auto-cirurgia (self-heal nativo), por referência de item.
        // Evita recalcular ItemDatabase.GetStats todo frame em Update() enquanto qualquer item
        // médico está nas mãos.
        private Item _lastSelfMedsItemChecked = null;
        private bool _lastSelfMedsIsSurgery = false;

        // N1: Detectar mudança de raid para resetar flags estáticas
        private GameWorld _lastGameWorld = null;

        // Harmony

        // Config (agora lidas do plugin principal)
        public static ConfigEntry<KeyboardShortcut> _medicInteractKey => TRLImmersiveCombatMedicinePlugin.MedicInteractKey;
        public static ConfigEntry<KeyboardShortcut> _emergencyDropKey => TRLImmersiveCombatMedicinePlugin.EmergencyDropKey;
        public static ConfigEntry<EBandAidPressMode> _medicInteractMode => TRLImmersiveCombatMedicinePlugin.MedicInteractMode;
        public static ConfigEntry<EBandAidPressMode> _emergencyDropMode => TRLImmersiveCombatMedicinePlugin.EmergencyDropMode;

        // Detecção de Hold
        private float _medicHoldTimer = 0f;
        private bool _medicHoldTriggered = false;
        private float _emergencyHoldTimer = 0f;
        private bool _emergencyHoldTriggered = false;
        private const float HOLD_THRESHOLD = 0.4f; // segundos para Hold

        // Detecção de DoubleTap
        private float _medicLastTapTime = -1f;
        private float _emergencyLastTapTime = -1f;
        private const float DOUBLE_TAP_WINDOW = 0.35f; // janela para double tap

        private void Awake()
        {
            Instance = this;

            // Registrar handler de resposta do handshake
            BandAidNetworkHandler.OnHealCheckResponse += OnHealCheckResponseHandler;
        }

        private void OnDestroy()
        {
            BandAidNetworkHandler.OnHealCheckResponse -= OnHealCheckResponseHandler;
        }

        private void OnHealCheckResponseHandler(BandAidHealCheckResponsePacketV2 response)
        {
            // Verificar se temos um check pendente
            if (_pendingHealTimeout < 0 || _pendingHealItem == null || _pendingHealPatient == null) return;

            // ref: G-5 (coop-heal-matrix) — resposta stale de um check anterior não
            // pode aprovar item/paciente errados: conferir com o estado pendente.
            if (!string.IsNullOrEmpty(response.ItemTemplateId) &&
                response.ItemTemplateId != _pendingHealItem.TemplateId.ToString())
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning(
                    $"Handshake: resposta para item {response.ItemTemplateId} ≠ pendente {_pendingHealItem.TemplateId} — ignorada.");
                return;
            }
            if (!string.IsNullOrEmpty(response.PatientProfileId) &&
                response.PatientProfileId != _pendingHealPatient.ProfileId)
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning(
                    $"Handshake: resposta de paciente {response.PatientProfileId} ≠ pendente {_pendingHealPatient.ProfileId} — ignorada.");
                return;
            }

            // Limpar timeout
            _pendingHealTimeout = -1f;

            if (response.Approved)
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"Handshake aprovado! Iniciando cura com {_pendingHealStats?.Name}.");
                var mainPlayer = Singleton<GameWorld>.Instance?.MainPlayer;
                if (mainPlayer != null && _pendingHealItem != null && _pendingHealStats != null)
                {
                    // ref: CR-04-15 — só setar quando a HealRoutine de fato inicia
                    // (setado fora do guard ficava stale para a cura seguinte)
                    _expectedTreatmentPart = (EBodyPart)response.ExpectedBodyPart;
                    _activeHealCoroutine = StartCoroutine(
                        HealRoutine(mainPlayer, _pendingHealPatient, _pendingHealItem, _pendingHealStats));
                }
            }
            else
            {
                // ref: item 010 — tradução acontece AQUI, no médico (exibidor): cada peer vê no
                // PRÓPRIO idioma, independente do idioma de quem gerou a recusa (wire format
                // carrega só o ID, nunca texto).
                string denyText = MedicLocale.GetDenyReasonText(response.DenyReasonId, response.ItemTemplateId);
                NotificationManagerClass.DisplayMessageNotification(
                    denyText, ENotificationDurationType.Default, ENotificationIconType.Alert);
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"Handshake negado: {denyText}");
            }

            // Limpar estado pendente
            _pendingHealItem = null;
            _pendingHealStats = null;
            _pendingHealPatient = null;
        }

        private void Update()
        {
            // O registro de pacotes deve ocorrer independentemente de haver um jogador local.
            // Em servidores dedicados (Headless), o MainPlayer é null. Se pularmos, os pacotes nunca são registrados.
            try { BandAidNetworkHandler.CheckInit(); }
            catch (Exception ex)
            {
                // Guard: uma exceção aqui mataria o Update inteiro a cada frame.
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogError($"CheckInit exception: {ex}");
            }

            if (Singleton<GameWorld>.Instance == null || Singleton<GameWorld>.Instance.MainPlayer == null)
            {
                // N1: Se GameWorld foi destruído, resetar tudo
                if (_lastGameWorld != null)
                {
                    ResetAllState();
                    _lastGameWorld = null;
                }
                return;
            }

            // N1: Detectar mudança de raid (novo GameWorld)
            if (_lastGameWorld != Singleton<GameWorld>.Instance)
            {
                ResetAllState();
                _lastGameWorld = Singleton<GameWorld>.Instance;
            }

            // ref: CR-05 — consumo pendente sem report dentro do timeout → fallback
            MedicalLogic.TickPendingConsumes();

            // Interação via pipeline NATIVO: garante um MedicInteractable em cada
            // player/bot vivo; o prompt aparece no ActionPanel do jogo (como loot).
            EnsureMedicInteractables();

            // Regra ÚNICA de distância (config): o controller dirige o ActionPanel
            // nativo com scan próprio — prompt e F usam a mesma detecção, sem os caps
            // do raycast vanilla (1,3m/2,5m) e sem flicker de evento.
            UpdateNativePrompt();

            // Debug: reconcilia o toggle "Invisível para Bots" (rate-limit interno)
            DebugBotInvisibility.Tick();

            // === EMERGENCY DROP === (ref: item 024 — cura de aliado; item 025 — auto-cirurgia.
            // Exclusivo a itens de cirurgia, CMS/Surv12: o encerramento vanilla dos demais itens
            // médicos já é curto o bastante pra ser confortável, então a tecla não tem efeito neles.
            // Os dois contextos são mutuamente exclusivos: selfSurgeryInProgress exige
            // !_isHealingInProgress (invariante: deve espelhar MedicHealPatch.BandAidHealActive,
            // guard G5 em MedicHealPatch.cs:342 — qualquer novo caminho de cleanup precisa zerar
            // os dois, ref: CR-01-02), e o guard G5 já bloqueia o self-heal nativo do médico
            // enquanto uma cura de aliado está ativa.)
            var mainPlayer = Singleton<GameWorld>.Instance.MainPlayer;
            // ref: diag mãos travadas — só observa o fim do uso NATIVO de item médico em si mesmo (sem efeito no jogo)
            HandsDiag.TickSelfMeds(this, mainPlayer, _isHealingInProgress);
            // ref: CR-01-01 — cache por referência de item (mesmo espírito de _currentHealIsSurgery
            // pro lado de aliado): evita recalcular ItemDatabase.GetStats todo frame enquanto
            // QUALQUER item médico está nas mãos (bandagem/tala também casam com MedsController).
            bool selfSurgeryInProgress = false;
            if (!_isHealingInProgress && mainPlayer.HandsController is Player.MedsController selfMeds)
            {
                if (!ReferenceEquals(selfMeds.Item, _lastSelfMedsItemChecked))
                {
                    _lastSelfMedsItemChecked = selfMeds.Item;
                    _lastSelfMedsIsSurgery = ItemDatabase.GetStats(selfMeds.Item.TemplateId.ToString())?.IsSurgery ?? false;
                }
                selfSurgeryInProgress = _lastSelfMedsIsSurgery;
            }

            if ((_isHealingInProgress && _currentHealIsSurgery || selfSurgeryInProgress) && CheckPressMode(
                _emergencyDropKey.Value, _emergencyDropMode.Value,
                ref _emergencyHoldTimer, ref _emergencyHoldTriggered, ref _emergencyLastTapTime))
            {
                if (_isHealingInProgress)
                    EmergencyDrop();
                else
                    EmergencyDropSelf(mainPlayer, (Player.MedsController)mainPlayer.HandsController);
                return;
            }

            // Item 7: Botão esquerdo do mouse cancela cura em andamento (sem dropar item)
            // Item 038: quando o Painel Médico do Inventário está aberto, cliques no inventário NÃO cancelam a cura
            if (_isHealingInProgress && !AllyHealthInventoryColumn.IsVisible && Input.GetMouseButtonDown(0))
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning("Mouse0 pressionado durante cura — cancelando tratamento (sem drop).");
                CancelHealInProgress();
                return;
            }

            // === MEDIC INTERACT (só FECHAR — a abertura vem do ActionPanel nativo) ===
            if (_isMedicModeActive && CheckPressMode(_medicInteractKey.Value, _medicInteractMode.Value,
                ref _medicHoldTimer, ref _medicHoldTriggered, ref _medicLastTapTime))
            {
                DeactivateMedicMode();
            }

            if (_isMedicModeActive && _targetPatient != null)
            {
                // Mantém bot paciente parado e sem iniciar auto-cura enquanto estiver sob atendimento médico
                if (_targetPatient.IsAI && _targetPatient.HealthController != null && _targetPatient.HealthController.IsAlive)
                {
                    try
                    {
                        _targetPatient.MovementContext?.SetPhysicalCondition(EPhysicalCondition.HealingLegs, true);
                        _targetPatient.AIData?.BotOwner?.Mover?.Stop();
                    }
                    catch { }
                }

                // Regra única: mesma distância do prompt (config) + 1 m de margem
                // feet-to-feet — o modo não fecha sozinho onde o prompt ainda aparece.
                if (Vector3.Distance(Singleton<GameWorld>.Instance.MainPlayer.Position, _targetPatient.Position) >
                    TRLImmersiveCombatMedicinePlugin.MedicInteractDistance.Value + 1f)
                {
                    // ref: CR-01-11 — NÃO zerar _isHealingInProgress aqui: o cleanup
                    // completo do DeactivateMedicMode (StopCoroutine, CancelApplyingItem,
                    // ForceFinishAnimation, UsingMeds=false) é gated por essa flag.
                    // Zerá-la antes deixava a HealRoutine viva aplicando o tratamento
                    // a qualquer distância depois do "Abortado!".
                    if (_isHealingInProgress)
                        NotificationManagerClass.DisplayMessageNotification(MedicLocale.Get(MedicTextId.Aborted), ENotificationDurationType.Default, ENotificationIconType.Alert);
                    DeactivateMedicMode();
                    return;
                }

                if (!_isHealingInProgress) CheckManualInputs();
            }

            // ref: CR-01-10 — timeout do handshake avaliado SEMPRE (fora do gate do
            // modo médico): fechar o modo com check pendente não pode deixar o estado
            // vivo para uma resposta tardia iniciar cura fora de contexto.
            if (_pendingHealTimeout > 0 && Time.time > _pendingHealTimeout)
            {
                _pendingHealTimeout = -1f;
                _pendingHealItem = null;
                _pendingHealStats = null;
                _pendingHealPatient = null;
                NotificationManagerClass.DisplayMessageNotification(
                    MedicLocale.Get(MedicTextId.NoPatientResponseTimeout), ENotificationDurationType.Default, ENotificationIconType.Alert);
            }
        }

        // Mapeamento EGameKey.Slot → EBoundItem
        private static readonly Dictionary<EFT.InputSystem.EGameKey, EBoundItem> _slotMapping = new Dictionary<EFT.InputSystem.EGameKey, EBoundItem>
        {
            { EFT.InputSystem.EGameKey.Slot4, EBoundItem.Item4 },
            { EFT.InputSystem.EGameKey.Slot5, EBoundItem.Item5 },
            { EFT.InputSystem.EGameKey.Slot6, EBoundItem.Item6 },
            { EFT.InputSystem.EGameKey.Slot7, EBoundItem.Item7 },
            { EFT.InputSystem.EGameKey.Slot8, EBoundItem.Item8 },
            { EFT.InputSystem.EGameKey.Slot9, EBoundItem.Item9 },
            { EFT.InputSystem.EGameKey.Slot0, EBoundItem.Item10 },
        };

        private void CheckManualInputs()
        {
            if (_targetPatient == null || !_targetPatient.HealthController.IsAlive) return;
            if (_isHealingInProgress || _pendingHealTimeout > 0f) return;

            var mainPlayer = Singleton<GameWorld>.Instance?.MainPlayer;
            if (mainPlayer == null) return;
            if (mainPlayer.HandsController is Player.MedsController) return;
            if (mainPlayer.InventoryController != null && mainPlayer.InventoryController.IsInventoryBlocked()) return;

            try
            {
                var settings = Singleton<SharedGameSettingsClass>.Instance?.Control?.Settings;
                if (settings == null) return;

                var keyBindings = settings.UserKeyBindings?.Value;
                if (keyBindings == null) return;

                // Match-mais-longo entre TODOS os slots: com "Mouse4" num slot e
                // "Shift+Mouse4" em outro, pressionar Shift+Mouse4 dispara os dois
                // testes — vence o combo com MAIS teclas (o mais específico).
                // (Problema herdado do 3.11: o primeiro match vencia e o slot de
                // Mouse4 puro "roubava" o Shift+Mouse4.)
                EBoundItem bestSlot = default;
                int bestKeyCount = 0;

                foreach (var keyGroup in keyBindings)
                {
                    if (!_slotMapping.ContainsKey(keyGroup.keyName)) continue;

                    int keyCount = TriggeredVariantKeyCount(keyGroup);
                    if (keyCount > bestKeyCount)
                    {
                        bestKeyCount = keyCount;
                        bestSlot = _slotMapping[keyGroup.keyName];
                    }
                }

                if (bestKeyCount > 0)
                    ProcessHeal(bestSlot);
            }
            catch (Exception ex)
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning($"CheckManualInputs: {ex.Message}");
            }
        }

        /// <summary>
        /// Retorna o tamanho (nº de teclas) do maior variant do grupo acionado neste
        /// frame — 0 se nenhum. Variant acionado = TODAS as teclas seguradas (GetKey)
        /// e pelo menos UMA pressionada NESTE frame (GetKeyDown).
        /// </summary>
        private int TriggeredVariantKeyCount(EFT.InputSystem.KeyGroup keyGroup)
        {
            int best = 0;
            foreach (var variant in keyGroup.variants)
            {
                if (variant.keyCode == null || variant.keyCode.Count == 0) continue;
                if (variant.keyCode.Count <= best) continue;

                bool allHeld = true;
                bool anyJustPressed = false;

                foreach (var key in variant.keyCode)
                {
                    if (!Input.GetKey(key))
                    {
                        allHeld = false;
                        break;
                    }
                    if (Input.GetKeyDown(key))
                    {
                        anyJustPressed = true;
                    }
                }

                if (allHeld && anyJustPressed)
                    best = variant.keyCode.Count;
            }
            return best;
        }

        private void ProcessHeal(EBoundItem slot)
        {
            if (_isHealingInProgress || _pendingHealTimeout > 0f) return;
            var mainPlayer = Singleton<GameWorld>.Instance?.MainPlayer;
            if (mainPlayer == null || _targetPatient == null) return;
            if (mainPlayer.HandsController is Player.MedsController) return;
            if (mainPlayer.InventoryController != null && mainPlayer.InventoryController.IsInventoryBlocked()) return;

            if (mainPlayer.Inventory.FastAccess.BoundItems.TryGetValue(slot, out Item item))
            {
                StartHealWithItem(mainPlayer, _targetPatient, item, slot);
            }
        }

        // === Estado pendente do handshake ===
        // Membro-alvo esperado, vindo da resposta do handshake (mostrado pré-animação)
        private EBodyPart _expectedTreatmentPart = EBodyPart.Common;
        private EBoundItem _pendingHealSlot;
        private Item _pendingHealItem;
        private ItemStats _pendingHealStats;
        private Player _pendingHealPatient;
        private float _pendingHealTimeout = -1f;
        private float _healStartTime = -1f;

        /// <summary>
        /// Verifica se a tecla foi ativada conforme o modo configurado (Press, Hold, DoubleTap).
        /// </summary>
        private bool CheckPressMode(KeyboardShortcut shortcut, EBandAidPressMode mode,
            ref float holdTimer, ref bool holdTriggered, ref float lastTapTime)
        {
            KeyCode key = shortcut.MainKey;
            if (key == KeyCode.None) return false;

            // Smart modifier check:
            // - COM modifiers configurados (ex: Shift+F) → usar shortcut.IsDown() que verifica modifiers
            // - SEM modifiers (ex: F sozinho) → usar Input.GetKeyDown que ignora modifiers
            //   (necessário para funcionar enquanto corre com Shift, agachado com Ctrl, etc.)
            bool hasModifiers = shortcut.Modifiers.Any();

            switch (mode)
            {
                case EBandAidPressMode.Press:
                    return hasModifiers ? shortcut.IsDown() : Input.GetKeyDown(key);

                case EBandAidPressMode.Hold:
                    bool isHeld = hasModifiers ? shortcut.IsPressed() : Input.GetKey(key);
                    if (isHeld)
                    {
                        holdTimer += Time.deltaTime;
                        if (holdTimer >= HOLD_THRESHOLD && !holdTriggered)
                        {
                            holdTriggered = true;
                            return true;
                        }
                    }
                    if (Input.GetKeyUp(key))
                    {
                        holdTimer = 0f;
                        holdTriggered = false;
                    }
                    return false;

                case EBandAidPressMode.DoubleTap:
                    bool justPressed = hasModifiers ? shortcut.IsDown() : Input.GetKeyDown(key);
                    if (justPressed)
                    {
                        float now = Time.time;
                        if (lastTapTime > 0 && (now - lastTapTime) <= DOUBLE_TAP_WINDOW)
                        {
                            lastTapTime = -1f;
                            return true;
                        }
                        lastTapTime = now;
                    }
                    return false;
            }
            return false;
        }

        /// <summary>
        /// Envia um "toque no ombro" ao aliado próximo (aviso CQB).
        /// </summary>
        private void SendShoulderTap(Player target)
        {
            if (target == null) return;

            // Notificação local
            NotificationManagerClass.DisplayMessageNotification(
                MedicLocale.Get(MedicTextId.ShoulderTapSent, target.Profile.Nickname),
                ENotificationDurationType.Default, ENotificationIconType.Quest);

            // Tocar gesto de mão "There" (apontar com a mão)
            var doctor = Singleton<GameWorld>.Instance?.MainPlayer;
            doctor?.MovementContext.SetInteractInHands(EInteraction.ThereGesture);

            // Enviar via rede para o aliado ver a mensagem
            BandAidNetworkHandler.SendShoulderTapPacket(target);
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"Toque no ombro enviado para {target.Profile.Nickname}");
        }

        /// <summary>
        /// Drop emergencial: mata animação → limpa mãos → dropa item.
        /// </summary>
        private void EmergencyDrop()
        {
            var doctor = Singleton<GameWorld>.Instance.MainPlayer;

            // Parar a coroutine de cura
            if (_activeHealCoroutine != null)
            {
                StopCoroutine(_activeHealCoroutine);
                _activeHealCoroutine = null;
            }

            // === PASSO 1: SALVAR ITEM NA MEMÓRIA ===
            Item savedItem = _itemBeingUsed;
            string itemName = savedItem?.ShortName?.Localized() ?? "?";

            // ref: item 024 — mesmo padrão de CancelHealInProgress: captura elapsed e reseta
            // _healStartTime na hora (PA-01-03), evita estado estático estagnado.
            float elapsed = _healStartTime > 0f ? (Time.time - _healStartTime) : 0f;
            _healStartTime = -1f;
            ItemStats savedStats = savedItem != null ? ItemDatabase.GetStats(savedItem.TemplateId.ToString()) : null;
            bool isSurgeryItem = savedStats != null && savedStats.IsSurgery;

            MedicHealPatch.CancelNativePatientEffect(); // ref: CR-02
            BandAidUI.Instance?.ClearTreatment();
            // Limpar flags do redirect
            MedicHealPatch.IsRedirectingHeal = false;
            MedicHealPatch.CurrentPatient = null;
            MedicHealPatch.CleanupPatientSubscription();
            MedicHealPatch.BandAidHealActive = false;
            _isHealingInProgress = false;
            _itemBeingUsed = null;
            _currentHealIsSurgery = false;
            // G10: Desregistrar evento de morte do paciente
            try { if (_targetPatient != null) _targetPatient.OnPlayerDeadOrUnspawn -= OnPatientDiedDuringHeal; } catch { }

            // === PASSO 2: MATAR ANIMAÇÃO IMEDIATAMENTE ===
            try
            {
                // CancelApplyingItem interrompe qualquer animação de cura em andamento
                doctor.ActiveHealthController?.CancelApplyingItem();
                // ForceFinishAnimation (method_9) mata o callback visual restante
                MedicHealPatch.ForceFinishAnimation();
            }
            catch (Exception ex)
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning($"EmergencyDrop MatarAnimação: {ex.Message}");
            }

            // === NOVO PASSO 2b: DESCARTAR AS MÃOS INSTANTANEAMENTE (só cirurgia) ===
            // ref: item 024 — Assembly-CSharp/EFT/Player.cs:31676-31688 DestroyController()
            //      descarta HandsController de forma SÍNCRONA (sem passar por Drop()/Task.Delay(600),
            //      confirmado em Player.cs:19967-19977 e :19801-19807). HandsController fica null —
            //      mãos livres instantaneamente (ver PASSO 3, fix-02: NÃO reequipamos arma aqui).
            // Re-checagem defensiva: mesmo que o gate do Update() já filtre por cirurgia, este
            // passo não deve ter efeito nenhum se chamado fora desse contexto (AP-03).
            if (isSurgeryItem)
            {
                try
                {
                    if (doctor.HandsController != null)
                    {
                        doctor.DestroyController();
                    }
                }
                catch (Exception ex)
                {
                    TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning($"EmergencyDrop DestroyController: {ex.Message}");
                }
            }

            // === PASSO 3: MÃOS FICAM LIVRES (sem reequipar arma automaticamente) ===
            // ref: fix-02 — TrySetLastEquippedWeapon foi REMOVIDO deste ponto (existiu nos itens
            // 023/024, guardado por _weaponEquipPending no fix-01). Causa raiz real do travamento
            // de mãos (não era duplicidade de chamada nossa): TrySetLastEquippedWeapon cria um
            // Process<> de verdade, que deixa Player.ProcessStatus = Scheduled até o callback
            // assíncrono do SpawnController confirmar (Player.cs:22540-22574/22567). Se o jogador
            // usar o item médico DE NOVO nessa janela, o novo Process (nativo, fora do nosso
            // controle) vê ProcessStatus == Scheduled e se ENFILEIRA (Player.AbstractProcess_0,
            // Player.cs:22462-22475) em vez de rodar na hora; quando o nosso Process da arma
            // finalmente confirma, ExecuteNext() (Player.cs:22693-22710) dispara esse processo
            // enfileirado automaticamente — e como as mãos agora têm a ARMA (não o item médico),
            // isso desmonta a arma que acabou de ser montada pra montar o item médico de novo
            // ("arma puxada e guardada sozinha" reportado em raid). _weaponEquipPending (fix-01)
            // só protegia contra O NOSSO PRÓPRIO código disparar de novo — não protegia contra o
            // jogador reusar o item nativamente nessa janela, que é o gatilho real. Sem criar esse
            // Process aqui, DestroyController() (acima) deixa HandsController null e NENHUM
            // Process fica pendente do nosso lado — reusar o item na sequência não tem com o que
            // colidir. Troca de comportamento aceita: mãos ficam livres, mas SEM auto-reequipar a
            // arma — o jogador precisa apertar a própria tecla de arma se quiser puxá-la de volta.

            // ref: CR-01-01 — Punição de cancelamento roda ANTES do drop (mesma ordem de
            // CancelHealInProgress, BandAidController.cs:~800), nunca depois: ConsumeSafe pode
            // levar o item a zero carga e chamar DiscardItemNetworked, cujo guard trata
            // `item.CurrentAddress == null` como "já removido, nada a fazer" (MedicalLogic.cs:579)
            // — depois de ThrowItem o item já não pertence mais ao inventário do médico, então
            // rodar o consumo/descarte networked ali seria um no-op silencioso na melhor hipótese
            // e uma operação de rede concorrente sobre um item que acabou de mudar de posse na
            // pior (mesma classe de bug documentada em CR-04/CR-05 neste arquivo).
            // Regra EFT (ItemRemoveAfterInterruptionTime = 1.0s): itens de cirurgia (CMS/Surv12),
            // itens de uso único (tala, bandagem, CALOK) ou consumíveis usados por >= 1.0s
            // perdem 1 uso/carga.
            bool itemConsumed = false;
            if (elapsed >= 1.0f && savedItem != null && savedStats != null)
            {
                bool isSurgeryOrUseItem = savedStats.IsSurgery || savedStats.HealAmount == 0 || savedStats.IsTourniquet;
                if (isSurgeryOrUseItem || savedItem.GetItemComponent<ResourceComponent>() != null)
                {
                    TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"EmergencyDrop: cancelamento após {elapsed:F1}s (>= 1.0s) — consumindo 1 carga do item desesterilizado ({itemName}).");
                    MedicalLogic.ConsumeSafe(doctor, savedItem, 1.0f);
                    itemConsumed = true;
                }
            }

            // === PASSO 4: DROPAR ITEM SALVO ===
            // ref: CR-01-01 — só dropar se o item ainda tem endereço válido: ConsumeSafe (acima)
            // pode ter descartado o item via DiscardItemNetworked (rede) se a carga chegou a
            // zero — nesse caso o item já não existe mais pra jogar no chão.
            if (savedItem != null && savedItem.CurrentAddress != null)
            {
                try
                {
                    doctor.InventoryController.ThrowItem(savedItem);
                    TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"Drop emergencial: {itemName} dropado.");
                }
                catch (Exception ex)
                {
                    TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning($"Erro ao dropar {itemName}: {ex.Message}");
                }
            }

            // === LIMPEZA DE MEMÓRIA ===
            savedItem = null;

            // Liberar movimento
            doctor.MovementContext.SetPhysicalCondition(EPhysicalCondition.UsingMeds, false);
            ReleaseSurgeryImmobilize(doctor);   // 077 — solta HealingLegs + reseta anim mult

            // ref: PA-01-02 — notificação diferenciada quando a penalidade é aplicada, mesmo
            // padrão de CancelHealInProgress. Substitui a notificação genérica incondicional.
            if (itemConsumed)
            {
                NotificationManagerClass.DisplayMessageNotification(
                    MedicLocale.Get(MedicTextId.TreatmentCancelledWithItemLoss, itemName ?? ""),
                    ENotificationDurationType.Default, ENotificationIconType.Alert);
            }
            else
            {
                NotificationManagerClass.DisplayMessageNotification(MedicLocale.Get(MedicTextId.ItemDropped), ENotificationDurationType.Default, ENotificationIconType.Alert);
            }
            itemName = null;
        }

        /// <summary>
        /// Drop emergencial durante AUTO-cirurgia (self-heal nativo, sem redirect de aliado).
        /// ref: item 025 — mesma tecla/config do EmergencyDrop (item 024), contexto diferente.
        /// </summary>
        private void EmergencyDropSelf(Player doctor, Player.MedsController meds)
        {
            Item item = meds.Item;
            string itemName = item?.ShortName?.Localized() ?? "?";

            // ref: item 025 — Assembly-CSharp/EFT/Player.cs:19596-19600 ObservedMedsControllerClass.Remove()
            //      faz exatamente Queue_0.Clear() + HealthController.CancelApplyingItem() — replicado aqui
            //      SEM o Task.Delay(600) que o MedsController.Remove() nativo (Player.cs:19825-19834) usa
            //      pra chegar lá. CancelApplyingItem() dispara a punição de carga nativa de forma síncrona
            //      (ActiveHealthController.cs:1944-1949, ItemRemoveAfterInterruptionTime) — este método
            //      NÃO reimplementa nem duplica essa lógica, só chama a mesma API que o jogo já usa.
            try
            {
                meds.ClearQueue();
                doctor.ActiveHealthController?.CancelApplyingItem();
            }
            catch (Exception ex)
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning($"EmergencyDropSelf CancelApplyingItem: {ex.Message}");
            }

            // ref: item 024 — Player.cs:31676-31688 DestroyController() descarta HandsController de forma
            // síncrona, sem o Task.Delay(600) de Drop()/method_2 (Player.cs:19967-19977).
            try
            {
                if (doctor.HandsController != null)
                    doctor.DestroyController();
            }
            catch (Exception ex)
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning($"EmergencyDropSelf DestroyController: {ex.Message}");
            }

            // ref: fix-02 — TrySetLastEquippedWeapon REMOVIDO. Causa raiz real do travamento de
            // mãos: cria um Process<> nativo que deixa Player.ProcessStatus = Scheduled até o
            // SpawnController confirmar de forma assíncrona (Player.cs:22540-22574/22567). Se o
            // jogador reusar o item médico nessa janela, o novo Process nativo se ENFILEIRA
            // (Player.AbstractProcess_0, Player.cs:22462-22475) e dispara sozinho quando o nosso
            // Process da arma confirma (ExecuteNext, Player.cs:22693-22710) — desmontando a arma
            // recém-montada pra montar o item de novo (bug reportado em raid, 2x). Sem criar esse
            // Process aqui, DestroyController() acima deixa HandsController null sem nada
            // pendente do nosso lado. Troca de comportamento aceita: mãos ficam livres, mas SEM
            // auto-reequipar arma — o jogador aperta a própria tecla de arma se quiser puxá-la.

            // ref: diag mãos travadas — ponto onde o mod costumava devolver a arma (fix-02 removeu). Só observa.
            HandsDiag.MarkSelfEndHandled();
            HandsDiag.SnapshotEnd(this, doctor, itemName, "cancelada-drop(EmergencyDropSelf)", maoVaziaEsperada: true);

            // ref: item 025 — SEM lógica de consumo própria (decisão do usuário): a punição de carga já
            // rodou de forma síncrona dentro de CancelApplyingItem(), acima (confirmado por leitura de
            // ActiveHealthController.cs:1935-1964: só decrementa HpResource, nenhum discard automático).
            // Guard defensivo mantido por consistência (CR-01-01, item 024), não porque essa situação
            // seja esperada aqui.
            if (item != null && item.CurrentAddress != null)
            {
                try
                {
                    doctor.InventoryController.ThrowItem(item);
                    TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"EmergencyDropSelf: {itemName} dropado (auto-cirurgia).");
                }
                catch (Exception ex)
                {
                    TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning($"EmergencyDropSelf ThrowItem: {ex.Message}");
                }
            }

            // ref: PA-01-01 — UsingMeds confirmado gate de movimento puro (MovementContext.cs:1193,
            // 1248,1276,1316,3306; PlayerPhysicalClass.cs:268,671), nunca lido pela máquina de estado
            // do efeito — escrever aqui é seguro. Mantido por precaução: o código nativo que
            // normalmente desligaria essa flag pode estar dentro do trecho de Drop()/fechamento que
            // DestroyController() pula de propósito.
            doctor.MovementContext.SetPhysicalCondition(EPhysicalCondition.UsingMeds, false);
            // ref: PA-01-02 — no-op confirmado neste contexto (HealingLegs nunca é ligado fora de
            // HealRoutine, ver doc-comment de ReleaseSurgeryImmobilize); mantido só por consistência
            // de código com EmergencyDrop, custo desprezível.
            ReleaseSurgeryImmobilize(doctor);

            NotificationManagerClass.DisplayMessageNotification(MedicLocale.Get(MedicTextId.ItemDropped),
                ENotificationDurationType.Default, ENotificationIconType.Alert);
        }

        private bool _patientDiedDuringHeal = false;

        private void OnPatientDiedDuringHeal(Player player)
        {
            _patientDiedDuringHeal = true;
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning($"Paciente {player?.Profile?.Nickname} morreu durante cura!");
        }

        private IEnumerator HealRoutine(Player doctor, Player patient, Item itemUsed, ItemStats stats)
        {
            _isHealingInProgress = true;
            _itemBeingUsed = itemUsed;
            _currentHealIsSurgery = stats.IsSurgery; // ref: item 024 — gate de escopo do EmergencyDrop
            _patientDiedDuringHeal = false;
            _healStartTime = Time.time;
            MedicHealPatch.BandAidHealActive = true;

            // G10: Subscrever morte do paciente
            try { patient.OnPlayerDeadOrUnspawn += OnPatientDiedDuringHeal; }
            catch { }

            // Imobilizar o médico
            doctor.MovementContext.SetPhysicalCondition(EPhysicalCondition.UsingMeds, true);

            // 077 — perks de TEMPO/MOVIMENTO do Médico na cura de ALIADO (via CustomClasses; no-op se ausente).
            // O operador é o MainPlayer local, então o gate (classe) é resolvido localmente pela bridge (sem 057/packet).
            float allyTimeMult = CustomClassesBridge.AllyHealTimeMult(stats.IsSurgery);   // 1 se não-Médico/sem CC
            // Item 038: libera a movimentação do MÉDICO na cirurgia de aliado (o paciente é quem fica imobilizado)
            // Animação acompanha o UseTime encurtado. Setado ANTES do SetInHands, no início de CADA HealRoutine
            // (invariante do review PA-01-03 — não depende do reset do cleanup anterior).
            MedicHealPatch.AllyAnimSpeedMult = allyTimeMult > 0f ? 1f / allyTimeMult : 1f;

            NotificationManagerClass.DisplayMessageNotification(MedicLocale.Get(MedicTextId.ApplyingItem, itemUsed.ShortName.Localized()), ENotificationDurationType.Default, ENotificationIconType.Quest);

            // Feedback do membro-alvo: paciente remoto já informou o alvo esperado na
            // resposta do handshake (visível ANTES da animação); Common = "..." quando
            // desconhecido (o redirect local ou o report final refinam).
            BandAidUI.Instance?.ShowTreatment(_expectedTreatmentPart, itemUsed.ShortName?.Localized());
            _expectedTreatmentPart = EBodyPart.Common;

            // === ATIVAR REDIRECT ===
            MedicHealPatch.IsRedirectingHeal = true;
            MedicHealPatch.CurrentPatient = patient;
            MedicHealPatch.RedirectStartTime = UnityEngine.Time.time;
            MedicHealPatch.NativeMedEffectApplied = false;

            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"HealRoutine: REDIRECT ATIVADO | item={itemUsed.ShortName.Localized()} | UseTime={stats.UseTime}s | patient={patient.Profile.Nickname}");

            // Colocar o item médico nas mãos (aciona a animação visual)
            // ref: item 023 — Assembly-CSharp/EFT/Player.cs:31845 SetInHands(Item, Callback<IHandsController>)
            //      delega pra TryProceed (Player.cs:32003), cujo callback informa que a operação
            //      resolveu — antes descartado com `(result) => { }`.
            // ref: CR-01-01 — result.Error confirmado como string por experimento de compilação
            // (item 023, code review 01). Falha real agora é logada, não só o timeout do UseTime.
            // NOTA: `Result<T>` é STRUCT (tipo valor) — confirmado por experimento de compilação
            // nesta sessão (`result != null` não compila, CS0019). Por isso não checa null, só
            // `result.Error`. Tipo do callback é explícito (Callback<IHandsController>) em vez de
            // lambda implícito — com múltiplas sobrecargas de SetInHands aceitando Callback<T>
            // para T diferentes, um lambda implícito que não referencia membros de T pode deixar
            // a inferência de tipo ambígua; explícito remove essa ambiguidade de vez.
            bool setInHandsConfirmed = false;
            try
            {
                Callback<IHandsController> setInHandsCallback = delegate(Result<IHandsController> result)
                {
                    setInHandsConfirmed = true;
                    HandsDiag.LogSetInHandsCallback(doctor, itemUsed.ShortName.Localized(), result.Error); // diag: só log
                    if (!string.IsNullOrEmpty(result.Error))
                    {
                        TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning(
                            $"HealRoutine: SetInHands falhou ({result.Error}) — item={itemUsed.ShortName.Localized()}, patient={patient.Profile.Nickname}");
                    }
                };
                doctor.SetInHands(itemUsed, setInHandsCallback);
            }
            catch (Exception ex)
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning($"SetInHands NullRef ignorado: {ex.Message}");
            }
            // diag: Process<> do SetInHands do mod sem callback após UseTime + 3s → Scheduled preso (só log)
            HandsDiag.WatchProcessCallback(this, doctor, () => setInHandsConfirmed,
                stats.UseTime * allyTimeMult + 3f, itemUsed.ShortName.Localized());

            // Espera o tempo de uso do item (+ margem proporcional para animação completar visualmente sem prender a mão)
            // 077 — Swift Surgeon (cirurgia) / Rapid Care (demais) encurtam o procedimento de aliado p/ o Médico.
            float animBuffer = stats.IsSurgery ? Mathf.Clamp(0.6f * allyTimeMult, 0.25f, 1.0f) : Mathf.Clamp(1.2f * allyTimeMult, 0.4f, 1.5f);
            float totalUseTime = stats.UseTime * allyTimeMult + animBuffer;
            yield return new WaitForSeconds(totalUseTime);

            // ref: item 023 — antes esse resultado era descartado sem log nenhum. Se o callback
            // nativo não confirmou nem depois do UseTime inteiro, é sinal de algo fora do comum —
            // loga e segue igual (ForceFinishAnimation ainda roda, devolvendo a arma de qualquer jeito).
            if (!setInHandsConfirmed)
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning(
                    "HealRoutine: SetInHands não confirmou dentro do UseTime — seguindo mesmo assim (antes isso era ignorado silenciosamente).");
            }

            // G2: Guard — médico morreu durante wait?
            if (doctor == null || !doctor.HealthController.IsAlive)
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning("HealRoutine: Médico morreu durante cura, abortando.");
                CleanupHealState(patient);
                yield break;
            }

            // G10: Paciente morreu durante wait?
            if (_patientDiedDuringHeal || patient == null || !patient.HealthController.IsAlive)
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning("HealRoutine: Paciente morreu durante cura, abortando.");
                CleanupHealState(patient);
                // Resetar mãos do médico que ainda está vivo
                try { doctor.MovementContext.SetPhysicalCondition(EPhysicalCondition.UsingMeds, false); } catch { }
                ReleaseSurgeryImmobilize(doctor);   // 077 — solta HealingLegs + reseta anim mult
                MedicHealPatch.ForceFinishAnimation();
                yield break;
            }

            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"HealRoutine: UseTime TERMINOU | IsRedirecting={MedicHealPatch.IsRedirectingHeal} | T+{stats.UseTime}s");

            // === LIMPEZA DO REDIRECT ===
            MedicHealPatch.IsRedirectingHeal = false;
            MedicHealPatch.CurrentPatient = null;
            MedicHealPatch.CleanupPatientSubscription();

            // G3: Removido RemoveMedEffect no médico (efeito está no paciente, não no médico)
            // ForceFinishAnimation chama method_9 diretamente → cleanup → callback → jogo transiciona
            MedicHealPatch.ForceFinishAnimation();

            // Liberar movimento do médico
            doctor.MovementContext.SetPhysicalCondition(EPhysicalCondition.UsingMeds, false);
            ReleaseSurgeryImmobilize(doctor);   // 077 — solta HealingLegs + reseta anim mult

            _isHealingInProgress = false;
            _itemBeingUsed = null;
            _currentHealIsSurgery = false;
            _healStartTime = -1f;

            // G10: Desregistrar morte do paciente
            try { patient.OnPlayerDeadOrUnspawn -= OnPatientDiedDuringHeal; } catch { }

            // ref: fix Salewa 2026-07-12 — se o redirect criou MedEffect NATIVO no paciente,
            // o próprio jogo cura HP, remove bleeds/fraturas (Residue) e consome HpResource;
            // chamar ApplyTreatment aqui dobraria cura e consumo.
            if (MedicHealPatch.NativeMedEffectApplied)
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo("HealRoutine: MedEffect nativo aplicado no paciente — ApplyTreatment programático pulado.");
                // ref: CR-03 — expor a parte tratada na notificação (a feature do
                // membro-alvo já resolve essa informação)
                string treatmentText = MedicHealPatch.LastAppliedPart != EBodyPart.Common
                    ? MedicLocale.Get(MedicTextId.TreatmentCompleteWithPart, BandAidUI.PartLabel(MedicHealPatch.LastAppliedPart))
                    : MedicLocale.Get(MedicTextId.TreatmentComplete);
                NotificationManagerClass.DisplayMessageNotification(treatmentText, ENotificationDurationType.Long, ENotificationIconType.Quest);
                // ref: CR-04-14 — sucesso também limpa o rastreamento (referência
                // estática ao MedEffect não atravessa curas/raids)
                MedicHealPatch.ClearNativeEffectTracking();
            }
            // N3: Verificar se o item e o paciente ainda existem após o UseTime
            else if (patient != null && patient.HealthController.IsAlive && itemUsed != null)
            {
                try
                {
                    // Verificar se o item ainda é válido (não foi destruído/lootado)
                    var _ = itemUsed.TemplateId;
                    MedicalLogic.ApplyTreatment(doctor, patient, itemUsed, stats);
                    NotificationManagerClass.DisplayMessageNotification(MedicLocale.Get(MedicTextId.TreatmentComplete), ENotificationDurationType.Long, ENotificationIconType.Quest);
                }
                catch (Exception ex)
                {
                    TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning($"HealRoutine: Item destruído durante cura — {ex.Message}");
                    NotificationManagerClass.DisplayMessageNotification(MedicLocale.Get(MedicTextId.ItemLostDuringTreatment), ENotificationDurationType.Default, ENotificationIconType.Alert);
                }
            }
            else
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning("HealRoutine: Paciente null/morto ou item null, tratamento não aplicado.");
            }
        }

        /// <summary>
        /// Limpa estado de cura (usado quando médico ou paciente morre durante HealRoutine).
        /// </summary>
        private void CleanupHealState(Player patient)
        {
            MedicHealPatch.CancelNativePatientEffect(); // ref: CR-02
            BandAidUI.Instance?.ClearTreatment();
            MedicHealPatch.IsRedirectingHeal = false;
            MedicHealPatch.CurrentPatient = null;
            MedicHealPatch.CleanupPatientSubscription();
            MedicHealPatch.BandAidHealActive = false;
            MedicHealPatch.AllyAnimSpeedMult = 1f;   // 077 — reset da velocidade extra (médico morto não passa pelo release)
            _isHealingInProgress = false;
            _itemBeingUsed = null;
            _currentHealIsSurgery = false;
            _healStartTime = -1f;
            try { patient.OnPlayerDeadOrUnspawn -= OnPatientDiedDuringHeal; } catch { }
        }

        /// <summary>
        /// 077 — libera a imobilização da cirurgia de aliado (<c>HealingLegs</c>) e reseta a velocidade extra da
        /// animação. Pareado com CADA ponto que solta <c>UsingMeds</c> (fim/drop/cancel/deactivate/paciente-morto)
        /// + <c>ResetAllState</c>. Reset incondicional é seguro (desligar já-desligado = no-op); nunca desliga um
        /// <c>HealingLegs</c> de AUTO-cirurgia (aquele contexto não passa pelo HealRoutine).
        /// </summary>
        private void ReleaseSurgeryImmobilize(Player doctor)
        {
            try { if (doctor != null) doctor.MovementContext.SetPhysicalCondition(EPhysicalCondition.HealingLegs, false); } catch { }
            MedicHealPatch.AllyAnimSpeedMult = 1f;
        }

        /// <summary>
        /// Cancela cura em andamento de forma suave (sem dropar item).
        /// Equivalente ao vanilla Mouse0 durante uso de medkit.
        /// </summary>
        private void CancelHealInProgress()
        {
            var doctor = Singleton<GameWorld>.Instance?.MainPlayer;
            if (doctor == null) return;

            Item savedItem = _itemBeingUsed;
            float elapsed = _healStartTime > 0f ? (Time.time - _healStartTime) : 0f;
            _healStartTime = -1f;

            // Parar coroutine
            if (_activeHealCoroutine != null)
            {
                StopCoroutine(_activeHealCoroutine);
                _activeHealCoroutine = null;
            }

            MedicHealPatch.CancelNativePatientEffect(); // ref: CR-02
            BandAidUI.Instance?.ClearTreatment();
            // Limpar redirect e flags
            MedicHealPatch.IsRedirectingHeal = false;
            MedicHealPatch.CurrentPatient = null;
            MedicHealPatch.CleanupPatientSubscription();
            MedicHealPatch.BandAidHealActive = false;
            _isHealingInProgress = false;
            _itemBeingUsed = null;
            _currentHealIsSurgery = false;

            // G10: Desregistrar morte do paciente
            try { if (_targetPatient != null) _targetPatient.OnPlayerDeadOrUnspawn -= OnPatientDiedDuringHeal; } catch { }

            // Cancelar efeito médico nativo (como vanilla)
            try { doctor.ActiveHealthController?.CancelApplyingItem(); } catch { }

            // Finalizar animação
            MedicHealPatch.ForceFinishAnimation();

            // Liberar movimento
            try { doctor.MovementContext.SetPhysicalCondition(EPhysicalCondition.UsingMeds, false); } catch { }
            ReleaseSurgeryImmobilize(doctor);   // 077 — solta HealingLegs + reseta anim mult

            // Punição de cancelamento conforme regra EFT (ItemRemoveAfterInterruptionTime = 1.0s):
            // Itens de cirurgia (CMS/Surv12), itens de uso único (tala, bandagem, CALOK) ou consumíveis
            // que foram abertos/utilizados por >= 1.0s perdem 1 uso/carga e a cirurgia NÃO é aplicada.
            bool itemConsumed = false;
            if (elapsed >= 1.0f && savedItem != null)
            {
                var stats = ItemDatabase.GetStats(savedItem.TemplateId.ToString());
                bool isSurgeryOrUseItem = stats != null && (stats.IsSurgery || stats.HealAmount == 0 || stats.IsTourniquet);
                if (isSurgeryOrUseItem || savedItem.GetItemComponent<ResourceComponent>() != null)
                {
                    TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo($"CancelHealInProgress: cancelamento após {elapsed:F1}s (>= 1.0s) — consumindo 1 carga do item desesterilizado ({savedItem.ShortName.Localized()}).");
                    MedicalLogic.ConsumeSafe(doctor, savedItem, 1.0f);
                    itemConsumed = true;
                }
            }

            if (itemConsumed && savedItem != null)
            {
                NotificationManagerClass.DisplayMessageNotification(
                    MedicLocale.Get(MedicTextId.TreatmentCancelledWithItemLoss, savedItem.ShortName?.Localized() ?? ""),
                    ENotificationDurationType.Default, ENotificationIconType.Alert);
            }
            else
            {
                NotificationManagerClass.DisplayMessageNotification(
                    MedicLocale.Get(MedicTextId.TreatmentCancelled),
                    ENotificationDurationType.Default, ENotificationIconType.Alert);
            }
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo("CancelHealInProgress: cura cancelada (Mouse0).");
        }

        // === INTERAÇÃO NATIVA ===
        // O prompt não é mais desenhado por canvas próprio nem detectado por SphereCast:
        // cada player/bot vivo ganha um MedicInteractable (InteractableObject), que o
        // raycast de interação vanilla encontra e o ActionPanel nativo exibe (como loot).
        private float _nextInteractableSweep = 0f;

        private void EnsureMedicInteractables()
        {
            if (Time.time < _nextInteractableSweep) return;
            _nextInteractableSweep = Time.time + 2f;

            var gameWorld = Singleton<GameWorld>.Instance;
            var mainPlayer = gameWorld.MainPlayer;
            var players = gameWorld.AllAlivePlayersList;
            for (int i = 0; i < players.Count; i++)
            {
                Player p = players[i];
                if (p == null || p == mainPlayer) continue;
                if (p.HealthController == null || !p.HealthController.IsAlive) continue;
                MedicInteractable.Ensure(p);
            }
        }

        // === PROMPT DIRIGIDO PELO CONTROLLER (regra única de distância) ===
        // O ActionPanel nativo executa SelectedAction.Action() no F sem revalidar
        // distância (EFT.UI.ActionPanel.TranslateCommand, ECommand.BeginInteracting —
        // decompilado do DLL real). Logo, quem controla AvailableInteractionState
        // controla prompt E acionamento com a MESMA regra.
        private GamePlayerOwner _gamePlayerOwner;
        private ActionsReturnClass _ourPromptActions;   // só limpamos o que NÓS setamos
        private Player _promptTarget;
        private float _nextPromptScan = 0f;
        private static readonly RaycastHit[] _scanHits = new RaycastHit[24];

        private void UpdateNativePrompt()
        {
            if (Time.time < _nextPromptScan) return;
            _nextPromptScan = Time.time + 0.1f; // 10 Hz: responsivo sem custo por frame

            var mainPlayer = Singleton<GameWorld>.Instance.MainPlayer;

            if (_gamePlayerOwner == null)
                _gamePlayerOwner = mainPlayer.gameObject.GetComponent<GamePlayerOwner>();
            if (_gamePlayerOwner == null) return; // sem owner (ex.: headless) — patches cobrem ≤1,3m

            Player target = _isMedicModeActive ? null : ScanForMedicTarget(mainPlayer);
            var current = _gamePlayerOwner.AvailableInteractionState.Value;

            if (target != null)
            {
                // Vanilla tem prompt próprio (porta/loot/revive)? Não interferir.
                if (current != null && current != _ourPromptActions) return;

                if (current == null || _promptTarget != target)
                {
                    MedicInteractable.Ensure(target);
                    var medic = target.GetComponent<MedicInteractable>();
                    var actions = medic != null ? medic.GetActions(_gamePlayerOwner) : null;
                    if (actions == null) return;
                    actions.InitSelected();
                    _ourPromptActions = actions;
                    _promptTarget = target;
                    _gamePlayerOwner.AvailableInteractionState.Value = actions;
                }
                // mesmo alvo e prompt já é nosso: não reescrever (preserva scroll/seleção)
            }
            else if (current != null && current == _ourPromptActions)
            {
                _gamePlayerOwner.ClearInteractionState();
                _ourPromptActions = null;
                _promptTarget = null;
            }
        }

        /// <summary>
        /// Scan por alvo médico: SphereCast da origem de interação do jogador na direção
        /// do olhar, distância = config MedicInteractDistance, respeitando oclusão
        /// (parede entre médico e alvo bloqueia; corpos/triggers não bloqueiam).
        /// </summary>
        private Player ScanForMedicTarget(Player mainPlayer)
        {
            float maxDist = TRLImmersiveCombatMedicinePlugin.MedicInteractDistance.Value;
            Vector3 origin;
            try { origin = mainPlayer.PlayerBones.LootRaycastOrigin.position; }
            catch { origin = mainPlayer.PlayerBones.WeaponRoot.position; }
            Vector3 direction = mainPlayer.LookDirection;

            var gameWorld = Singleton<GameWorld>.Instance;
            int count = Physics.SphereCastNonAlloc(new Ray(origin, direction), 0.25f, _scanHits, maxDist,
                Physics.AllLayers, QueryTriggerInteraction.Ignore);

            // Ordenar por distância (insertion sort no buffer — sem alocação)
            for (int i = 1; i < count; i++)
            {
                var key = _scanHits[i];
                int j = i - 1;
                while (j >= 0 && _scanHits[j].distance > key.distance) { _scanHits[j + 1] = _scanHits[j]; j--; }
                _scanHits[j + 1] = key;
            }

            for (int i = 0; i < count; i++)
            {
                var col = _scanHits[i].collider;
                Player p = gameWorld.GetPlayerByCollider(col);
                if (p == null) p = col.GetComponentInParent<Player>();

                if (p != null)
                {
                    if (p == mainPlayer) continue;                      // próprio corpo
                    if (p.HealthController == null || !p.HealthController.IsAlive) continue; // cadáver não bloqueia
                    return p;                                           // alvo válido mais próximo
                }

                // Sólido que não é player antes do alvo = oclusão (parede/obstáculo)
                return null;
            }
            return null;
        }

        /// <summary>
        /// Chamado pela ação "Examinar (Médico)" do ActionPanel nativo (MedicInteractable).
        /// </summary>
        public void ActivateMedicModeExternal(Player patient)
        {
            if (patient == null || _isMedicModeActive) return;
            ActivateMedicMode(patient);
        }

        /// <summary>
        /// Chamado pela ação "Tocar no ombro" do ActionPanel nativo (MedicInteractable).
        /// </summary>
        public void SendShoulderTapExternal(Player target)
        {
            SendShoulderTap(target);
        }

        // Item 038 — Painel Médico do Aliado integrado na coluna direita do InventoryScreen
        public static bool IsInventoryMedicSessionActive { get; private set; }
        public static bool SuppressDeactivateOnInventoryClose { get; private set; }
        public Player TargetPatient => _targetPatient;
        public bool IsHealingInProgress => _isHealingInProgress;

        public static bool IsBotUnderMedicCare(Player player)
        {
            if (player == null || !player.IsAI) return false;
            var inst = Instance;
            return inst != null && inst._isMedicModeActive && ReferenceEquals(inst._targetPatient, player);
        }

        /// <summary>
        /// Item 038: chamado quando o médico arrasta, dá duplo clique ou clique direito -> "Aplicar no aliado"
        /// em um item médico no inventário. MANTÉM o inventário e o Painel Médico abertos para permitir
        /// aplicar múltiplos tratamentos em sequência sem precisar reabrir o examinador.
        /// </summary>
        public void StartHealFromInventory(Item item)
        {
            if (item == null || _targetPatient == null || !_targetPatient.HealthController.IsAlive) return;
            if (_isHealingInProgress || _pendingHealTimeout > 0f) return;

            var mainPlayer = Singleton<GameWorld>.Instance?.MainPlayer;
            if (mainPlayer == null) return;
            if (mainPlayer.HandsController is Player.MedsController) return;
            if (mainPlayer.InventoryController != null && mainPlayer.InventoryController.IsInventoryBlocked()) return;

            StartHealWithItem(mainPlayer, _targetPatient, item, default);
        }

        /// <summary>
        /// Item 038: executa a animação de remoção de torniquete no médico antes de remover o torniquete
        /// do paciente e devolvê-lo ao inventário do médico.
        /// Se o médico tiver um torniquete livre no inventário, usa a animação real de torniquete (sem consumir);
        /// caso contrário, executa gesto de interação + tempo de remoção (~2.5s).
        /// </summary>
        public void StartAllyTourniquetRemovalRoutine(Player doctor, Player patient, EBodyPart part, Action onCompleted)
        {
            if (doctor == null || patient == null || _isHealingInProgress) return;
            _activeHealCoroutine = StartCoroutine(AllyTourniquetRemovalCoroutine(doctor, patient, part, onCompleted));
        }

        private IEnumerator AllyTourniquetRemovalCoroutine(Player doctor, Player patient, EBodyPart part, Action onCompleted)
        {
            _isHealingInProgress = true;
            _currentHealIsSurgery = false;
            _patientDiedDuringHeal = false;
            _healStartTime = Time.time;
            MedicHealPatch.BandAidHealActive = true;

            try { patient.OnPlayerDeadOrUnspawn += OnPatientDiedDuringHeal; } catch { }

            doctor.MovementContext?.SetPhysicalCondition(EPhysicalCondition.UsingMeds, true);
            float allyTimeMult = CustomClassesBridge.AllyHealTimeMult(isSurgery: false);
            MedicHealPatch.AllyAnimSpeedMult = allyTimeMult > 0f ? 1f / allyTimeMult : 1f;

            // Tenta encontrar um torniquete (CAT/Esmarch) livre no inventário do médico apenas para tocar a animação visual (sem consumir!)
            Item visualTq = null;
            try
            {
                var allItems = doctor.Inventory?.GetPlayerItems(EPlayerItems.Equipment);
                if (allItems != null)
                {
                    foreach (var it in allItems)
                    {
                        if (it == null || TourniquetManager.IsItemInUse(it)) continue;
                        if (RealisticBleedingPatches.IsTourniquetItem(it))
                        {
                            visualTq = it;
                            break;
                        }
                    }
                }
            }
            catch { }

            float waitTime = 2.5f * allyTimeMult;
            if (visualTq != null)
            {
                var stats = ItemDatabase.GetStats(visualTq);
                waitTime = Mathf.Clamp((stats != null && stats.UseTime > 0f ? stats.UseTime : 3f) * allyTimeMult, 1.5f, 5f);
                MedicHealPatch.IsRedirectingHeal = true;
                MedicHealPatch.CurrentPatient = patient;
                MedicHealPatch.RedirectStartTime = Time.time;
                MedicHealPatch.NativeMedEffectApplied = false;
                try
                {
                    doctor.SetInHands(visualTq, (Comfort.Common.Callback<IHandsController>)(_ => { }));
                }
                catch { }
            }
            else
            {
                try { doctor.MovementContext?.SetInteractInHands(EInteraction.ContainerOpenDefault); } catch { }
            }

            yield return new WaitForSeconds(waitTime);

            MedicHealPatch.IsRedirectingHeal = false;
            MedicHealPatch.CurrentPatient = null;
            MedicHealPatch.CleanupPatientSubscription();
            if (visualTq != null)
            {
                MedicHealPatch.ForceFinishAnimation();
            }
            MedicHealPatch.BandAidHealActive = false;
            doctor.MovementContext?.SetPhysicalCondition(EPhysicalCondition.UsingMeds, false);
            ReleaseSurgeryImmobilize(doctor);
            _isHealingInProgress = false;
            _healStartTime = -1f;
            try { patient.OnPlayerDeadOrUnspawn -= OnPatientDiedDuringHeal; } catch { }

            if (doctor != null && doctor.HealthController.IsAlive && patient != null && patient.HealthController.IsAlive && !_patientDiedDuringHeal)
            {
                onCompleted?.Invoke();
            }
        }

        private void StartHealWithItem(Player mainPlayer, Player patient, Item item, EBoundItem slot)
        {
            if (mainPlayer == null || patient == null || item == null) return;
            ItemStats stats = ItemDatabase.GetStats(item);
            bool isRemotePatient = !(patient.HealthController is ActiveHealthController);

            if (isRemotePatient)
            {
                _pendingHealSlot = slot;
                _pendingHealItem = item;
                _pendingHealStats = stats;
                _pendingHealPatient = patient;
                _pendingHealTimeout = Time.time + 3f;

                BandAidNetworkHandler.SendHealCheck(mainPlayer, patient, item.TemplateId.ToString());
                NotificationManagerClass.DisplayMessageNotification(
                    MedicLocale.Get(MedicTextId.CheckingItem, stats.Name), ENotificationDurationType.Default, ENotificationIconType.Quest);
            }
            else
            {
                if (!MedicalLogic.CanUseItem(patient, stats))
                {
                    NotificationManagerClass.DisplayMessageNotification(
                        MedicLocale.Get(MedicTextId.NoCompatibleWoundLocal, stats.Name), ENotificationDurationType.Default, ENotificationIconType.Alert);
                    return;
                }
                _activeHealCoroutine = StartCoroutine(HealRoutine(mainPlayer, patient, item, stats));
            }
        }

        private void ActivateMedicMode(Player p) 
        { 
            _isMedicModeActive = true; 
            _targetPatient = p;

            // Imobiliza paciente bot durante a consulta médica e interrompe eventual auto-cura em andamento
            if (p != null && p.IsAI)
            {
                try
                {
                    p.MovementContext?.SetPhysicalCondition(EPhysicalCondition.HealingLegs, true);
                    p.AIData?.BotOwner?.Mover?.Stop();
                    p.ActiveHealthController?.CancelApplyingItem();
                }
                catch { }
            }

            bool useInventoryPanel = TRLImmersiveCombatMedicinePlugin.ConfigAllyInventoryPanelEnabled == null
                || TRLImmersiveCombatMedicinePlugin.ConfigAllyInventoryPanelEnabled.Value;

            if (useInventoryPanel)
            {
                IsInventoryMedicSessionActive = true;
                var mainPlayer = Singleton<GameWorld>.Instance?.MainPlayer;
                if (mainPlayer != null)
                {
                    try
                    {
                        var owner = mainPlayer.GetComponent<GamePlayerOwner>() ?? UnityEngine.Object.FindObjectOfType<GamePlayerOwner>();
                        if (owner != null)
                        {
                            owner.TranslateInventoryScreenInput(EFT.InputSystem.ECommand.ToggleInventory);
                        }
                        else
                        {
                            mainPlayer.SetInventoryOpened(true);
                        }
                    }
                    catch (Exception ex)
                    {
                        TRLImmersiveCombatMedicinePlugin.ModLogger?.LogWarning($"[Item038] Falha ao abrir InventoryScreen em Modo Médico (fallback HUD clássico): {ex.Message}");
                        IsInventoryMedicSessionActive = false;
                        BandAidUI.Instance?.ShowUI(p);
                    }
                }
            }
            else
            {
                IsInventoryMedicSessionActive = false;
                BandAidUI.Instance?.ShowUI(p);
            }

            NotificationManagerClass.DisplayMessageNotification(MedicLocale.Get(MedicTextId.MedicExamining, p.Profile.Nickname), ENotificationDurationType.Default, ENotificationIconType.Quest);
        }

        private void DeactivateMedicMode() 
        { 
            bool wasInventorySession = IsInventoryMedicSessionActive;
            IsInventoryMedicSessionActive = false;
            AllyHealthInventoryColumn.Hide();

            if (wasInventorySession && !SuppressDeactivateOnInventoryClose)
            {
                try
                {
                    if (CurrentScreenSingletonClass.Instance != null && CurrentScreenSingletonClass.Instance.CheckCurrentScreen(EFT.UI.Screens.EEftScreenType.Inventory))
                    {
                        SuppressDeactivateOnInventoryClose = true;
                        try { CurrentScreenSingletonClass.Instance.TryReturnToRootScreen(); }
                        finally { SuppressDeactivateOnInventoryClose = false; }
                    }
                }
                catch { }
            }

            // Segurança: liberar UsingMeds se o modo médico for interrompido durante cura
            if (_isHealingInProgress)
            {
                // N6: Parar coroutine ativa
                if (_activeHealCoroutine != null)
                {
                    StopCoroutine(_activeHealCoroutine);
                    _activeHealCoroutine = null;
                }

                var mainPlayer = Singleton<GameWorld>.Instance?.MainPlayer;
                if (mainPlayer != null)
                {
                    mainPlayer.MovementContext.SetPhysicalCondition(EPhysicalCondition.UsingMeds, false);
                    ReleaseSurgeryImmobilize(mainPlayer);   // 077 — solta HealingLegs + reseta anim mult
                    try { mainPlayer.ActiveHealthController?.CancelApplyingItem(); } catch { }
                }

                _isHealingInProgress = false;
                _itemBeingUsed = null;
                _currentHealIsSurgery = false;
                MedicHealPatch.CancelNativePatientEffect(); // ref: CR-02
                BandAidUI.Instance?.ClearTreatment();
                MedicHealPatch.IsRedirectingHeal = false;
                MedicHealPatch.CurrentPatient = null;
                MedicHealPatch.CleanupPatientSubscription();

                // N6: Finalizar animação para evitar travamento
                MedicHealPatch.ForceFinishAnimation();
                // G10: Desregistrar evento de morte do paciente
                try { if (_targetPatient != null) _targetPatient.OnPlayerDeadOrUnspawn -= OnPatientDiedDuringHeal; } catch { }
            }
            // Libera o bot paciente caso tenha sido imobilizado durante a consulta médica
            if (_targetPatient != null && _targetPatient.IsAI)
            {
                try
                {
                    _targetPatient.MovementContext?.SetPhysicalCondition(EPhysicalCondition.HealingLegs, false);
                }
                catch { }
            }

            _isMedicModeActive = false;
            _targetPatient = null;
            BandAidUI.Instance?.HideUI();

            // ref: CR-01-10 — fechar o modo médico invalida qualquer check pendente
            _pendingHealTimeout = -1f;
            _pendingHealItem = null;
            _pendingHealStats = null;
            _pendingHealPatient = null;
        }

        /// <summary>
        /// ProfileId do paciente atualmente examinado (null fora do modo médico).
        /// ref: CR-03 — usado pela identidade do TreatmentReport.
        /// </summary>
        public string ActivePatientProfileId => _isMedicModeActive ? _targetPatient?.ProfileId : null;

        /// <summary>
        /// ref: CR-05 — descarte networked DIFERIDO: no fim forçado da animação o
        /// item ainda está nas mãos e a RemoveOperation falha em CanExecute (100%
        /// dos descartes no log 2-PCs — itens de 1 uso nunca sumiam, kits zerados
        /// nunca desapareciam). Espera as mãos liberarem (MedsController sair) e
        /// tenta com retry espaçado.
        /// </summary>
        // ref: CR-04-16/18 — dedup por item + tracking p/ parar no fim da raid
        private readonly HashSet<string> _activeDiscardIds = new HashSet<string>();
        private readonly List<Coroutine> _discardCoroutines = new List<Coroutine>();

        public void ScheduleNetworkedDiscard(Player doctor, Item item)
        {
            string itemId = item?.Id;
            if (itemId == null) return;
            if (!_activeDiscardIds.Add(itemId))
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo(
                    "Descarte já agendado para este item — ignorando duplicata (CR-04-18).");
                return;
            }
            _discardCoroutines.Add(StartCoroutine(DeferredDiscardRoutine(doctor, item, itemId)));
        }

        public void StopAllDeferredDiscards()
        {
            for (int i = 0; i < _discardCoroutines.Count; i++)
            {
                var c = _discardCoroutines[i];
                if (c != null) StopCoroutine(c);
            }
            _discardCoroutines.Clear();
            _activeDiscardIds.Clear();
        }

        private IEnumerator DeferredDiscardRoutine(Player doctor, Item item, string itemId)
        {
            // ref: CR-04-16 — a coroutine vive no GO do plugin (sessão inteira):
            // amarrar ao GameWorld da raid em que nasceu; se a raid trocar/acabar,
            // abortar (item/controller daquela raid estão mortos).
            var bornWorld = Singleton<GameWorld>.Instance;
            try
            {
                // 1) Esperar as mãos liberarem e inventário desbloquear (checagem frame a frame, sem WaitForSeconds)
                float handsDeadline = Time.time + 3.0f;
                while (Time.time < handsDeadline && doctor != null && Singleton<GameWorld>.Instance == bornWorld)
                {
                    bool itemInHands = doctor.HandsController is Player.MedsController meds && meds.Item == item;
                    bool blocked = doctor.InventoryController != null && doctor.InventoryController.IsInventoryBlocked();
                    if (!itemInHands && !blocked) break;
                    yield return null;
                }

                // 2) Tentativas de descarte com polling rápido (frame a frame)
                for (int attempt = 1; attempt <= 5; attempt++)
                {
                    if (doctor == null || Singleton<GameWorld>.Instance != bornWorld) yield break;

                    var watch = new MedicalLogic.DiscardWatch();
                    int r = MedicalLogic.StartDiscardAttempt(doctor, item, watch);
                    if (r == MedicalLogic.DISCARD_DONE) yield break;

                    if (r == MedicalLogic.DISCARD_SENT)
                    {
                        // ref: CR-04-02 — o Fika valida em async (Task.Yield): esperar
                        // o callback disparar (cap 1.0s) antes de decidir.
                        float cbDeadline = Time.time + 1.0f;
                        while (!watch.CallbackFired && Time.time < cbDeadline && Singleton<GameWorld>.Instance == bornWorld)
                            yield return null;

                        if (watch.CallbackFired && !watch.Failed)
                        {
                            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo(
                                "Descarte confirmado pelo pipeline (CR-04-02).");
                            yield break;
                        }
                    }

                    // Se a simulação falhou por inventário ocupado transitório, aguarda 1 frame e retenta
                    yield return null;
                }

                TRLImmersiveCombatMedicinePlugin.ModLogger.LogWarning(
                    "Descarte diferido: tentativas esgotadas sem confirmação.");
            }
            finally
            {
                _activeDiscardIds.Remove(itemId);
            }
        }

        /// <summary>
        /// Chamado externamente pela UI quando o paciente sai de range.
        /// </summary>
        public void DeactivateMedicModeExternal()
        {
            DeactivateMedicMode();
        }

        /// <summary>
        /// N1: Reseta todas as flags estáticas entre raids.
        /// </summary>
        private void ResetAllState()
        {
            if (_activeHealCoroutine != null)
            {
                StopCoroutine(_activeHealCoroutine);
                _activeHealCoroutine = null;
            }
            _isHealingInProgress = false;
            _isMedicModeActive = false;
            _itemBeingUsed = null;
            _currentHealIsSurgery = false;
            _targetPatient = null;

            MedicalLogic.ClearPendingConsumes(); // ref: CR-05 — sem débito entre raids
            StopAllDeferredDiscards();           // ref: CR-04-16 — coroutines não atravessam raids
            _expectedTreatmentPart = EBodyPart.Common; // ref: CR-04-15
            MedicHealPatch.CancelNativePatientEffect(); // ref: CR-02
            MedicHealPatch.ClearNativeEffectTracking(); // ref: CR-04-14
            BandAidUI.Instance?.ClearTreatment();
            MedicHealPatch.IsRedirectingHeal = false;
            MedicHealPatch.CurrentPatient = null;
            MedicHealPatch.BandAidHealActive = false;
            MedicHealPatch.CleanupPatientSubscription();
            MedicHealPatch.AllyAnimSpeedMult = 1f;   // 077 — velocidade extra de animação não atravessa raids

            BandAidUI.Instance?.HideUI();
            DebugBotInvisibility.OnRaidEnded();

            // ref: CR-01-09/13 — este método roda quando o GameWorld morre (polling em
            // Update), cobrindo morte/extract/alt-F4 SEM depender de patch em
            // OnDestroy (que overrides do Fika poderiam pular): estado de trauma e o
            // AudioListener.volume (estático global do Unity!) não vazam para o menu.
            TraumaState.ResetAll();
            AudioListener.volume = 1f;

            // Estado do prompt dirigido (GamePlayerOwner morre com a raid)
            _gamePlayerOwner = null;
            _ourPromptActions = null;
            _promptTarget = null;

            _pendingHealTimeout = -1f;
            _healStartTime = -1f;
            _pendingHealItem = null;
            _pendingHealStats = null;
            _pendingHealPatient = null;
            // ref: CR-01-01 — cache do gate de auto-cirurgia não deve segurar referência de
            // Item de uma raid anterior.
            _lastSelfMedsItemChecked = null;
            _lastSelfMedsIsSurgery = false;
            TRLImmersiveCombatMedicinePlugin.ModLogger.LogInfo("ResetAllState: flags resetadas (mudança de raid).");
        }

    }
}









