using System;
using System.Collections.Concurrent;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

namespace TRL_SpeakFromTarkov.Radio
{
    /// <summary>
    /// Verifica se o jogador (local ou remoto) possui o R-12 Rugged Field Radio equipado
    /// e gerencia o estado Ligado/Desligado vinculado ao ItemId único de cada aparelho (Item 035).
    /// Usa cache leve na main thread + campos volatile/ConcurrentDictionary para leitura thread-safe.
    /// </summary>
    public static class RadioEquipmentManager
    {
        public const string WalkieTalkieTplId = "69a1f0000000000000000012";
        public const string WalkieTalkieBundlePath = "item_r12_walkie_talkie.bundle";
        public const byte RadioChannelId = 3; // Canal base do Walkie-Talkie (expansível para 3..18 em fases futuras)

        private const float CacheRefreshInterval = 0.35f;
        private static float _lastCheckTime = -10f;
        private static volatile bool _localHasRadio = false;
        private static volatile bool _localCarriesRadio = false;
        private static volatile bool _isRadioPoweredOn = true;
        private static string? _localActiveRadioItemId;

        // Item 035: estado Ligado/Desligado por ItemId único da instância do R-12 (default = true se ausente)
        private static readonly ConcurrentDictionary<string, bool> _itemPowerStates =
            new ConcurrentDictionary<string, bool>(StringComparer.Ordinal);

        /// <summary>
        /// ItemId da instância de R-12 atualmente equipada pelo jogador local (ou null se não tiver rádio).
        /// </summary>
        public static string? LocalActiveRadioItemId => _localActiveRadioItemId;

        /// <summary>
        /// Estado ligado/desligado do R-12 atualmente equipado pelo jogador local (alternado por Ctrl + CapsLock).
        /// Ao atribuir, grava no ItemId ativo e sincroniza via FIKA com todos os jogadores da raid.
        /// </summary>
        public static bool IsRadioPoweredOn
        {
            get => _isRadioPoweredOn;
            set
            {
                _isRadioPoweredOn = value;
                string? activeId = _localActiveRadioItemId;
                if (!string.IsNullOrEmpty(activeId))
                {
                    SetItemPowerState(activeId!, value, broadcast: true);
                }
            }
        }

        /// <summary>
        /// Retorna se uma instância específica de R-12 (por ItemId) está ligada (default = true).
        /// Funciona tanto para itens no inventário quanto para LootItem dropados no chão.
        /// </summary>
        public static bool GetItemPowerState(string? itemId)
        {
            if (string.IsNullOrEmpty(itemId)) return true;
            return _itemPowerStates.TryGetValue(itemId!, out bool isOn) ? isOn : true;
        }

        /// <summary>
        /// Atualiza o estado ligado/desligado de uma instância específica de R-12 (por ItemId).
        /// </summary>
        public static void SetItemPowerState(string itemId, bool isOn, bool broadcast = false)
        {
            if (string.IsNullOrEmpty(itemId)) return;
            _itemPowerStates[itemId] = isOn;

            if (string.Equals(_localActiveRadioItemId, itemId, StringComparison.Ordinal))
            {
                _isRadioPoweredOn = isOn;
            }

            if (broadcast)
            {
                Network.SftNetwork.BroadcastRadioItemPower(itemId, isOn);
            }
        }

        /// <summary>
        /// Leitura thread-safe (pode ser chamada da thread de captura ou audio thread).
        /// Atualizada na main thread por RefreshLocalRadioState().
        /// </summary>
        public static bool LocalHasRadioCached => _localHasRadio;

        /// <summary>
        /// true se o jogador local carrega um R-12 em QUALQUER lugar do equipamento (mochila, cinto, bolso, rig, slot especial).
        /// Serve só para RECEBER: o rádio ligado toca mesmo na mochila. Para transmitir, use <see cref="LocalHasRadioCached"/>
        /// (rádio ao alcance da mão: slot especial, bolso, rig ou cinto).
        /// </summary>
        public static bool LocalCarriesRadioCached => _localCarriesRadio;

        /// <summary>
        /// Atualiza o cache local do jogador e herda automaticamente o estado ligado/desligado
        /// do ItemId atualmente equipado (ex.: ao lootear um rádio do chão ou de outro jogador).
        /// </summary>
        public static bool RefreshLocalRadioState(bool force = false)
        {
            if (!Singleton<GameWorld>.Instantiated || Singleton<GameWorld>.Instance.MainPlayer == null)
            {
                _localHasRadio = false;
                _localCarriesRadio = false;
                _localActiveRadioItemId = null;
                return false;
            }

            float now = Time.unscaledTime;
            if (!force && (now - _lastCheckTime) < CacheRefreshInterval)
            {
                return _localHasRadio;
            }

            _lastCheckTime = now;
            var mainPlayer = Singleton<GameWorld>.Instance.MainPlayer;
            bool alive = mainPlayer.HealthController != null && mainPlayer.HealthController.IsAlive;
            if (!alive)
            {
                _localHasRadio = false;
                _localCarriesRadio = false;
                _localActiveRadioItemId = null;
                return false;
            }

            Item? radioItem = FindWalkieTalkieItem(mainPlayer);
            Item? carriedItem = radioItem ?? FindCarriedWalkieTalkie(mainPlayer);
            _localHasRadio = radioItem != null;
            _localCarriesRadio = carriedItem != null;
            _localActiveRadioItemId = carriedItem?.Id;

            if (carriedItem != null)
            {
                // Herda o estado ligado/desligado vinculado a esta instância exata do item
                _isRadioPoweredOn = GetItemPowerState(carriedItem.Id);
            }

            return _localHasRadio;
        }

        public static void ResetCache()
        {
            _localHasRadio = false;
            _localCarriesRadio = false;
            _localActiveRadioItemId = null;
            _isRadioPoweredOn = true;
            _lastCheckTime = -10f;
            _itemPowerStates.Clear();
        }

        /// <summary>
        /// Verifica se o Player possui o Walkie-Talkie R-12 equipado em algum SpecialSlot
        /// (ou, opcionalmente, nos bolsos/rig conforme configuração F12).
        /// </summary>
        public static bool HasWalkieTalkieEquipped(Player? player) => FindWalkieTalkieItem(player) != null;

        /// <summary>
        /// Retorna a instância do Item R-12 equipada pelo Player (SpecialSlot prioritário,
        /// depois Bolsos/Rig se habilitado no F12).
        /// </summary>
        public static Item? FindWalkieTalkieItem(Player? player)
        {
            if (player == null) return null;
            try
            {
                var equipment = player.Profile?.Inventory?.Equipment;
                if (equipment == null) return null;

                // 1. Checa SpecialSlots dentro de Pockets (padrão EFT)
                var pocketsSlot = equipment.GetSlot(EquipmentSlot.Pockets);
                if (pocketsSlot?.ContainedItem is CompoundItem pocketsCompound)
                {
                    var slots = pocketsCompound.Slots;
                    if (slots != null)
                    {
                        for (int i = 0; i < slots.Length; i++)
                        {
                            var slot = slots[i];
                            if (slot == null || string.IsNullOrEmpty(slot.ID)) continue;
                            if (!slot.ID.StartsWith("SpecialSlot", StringComparison.OrdinalIgnoreCase)) continue;

                            var item = slot.ContainedItem;
                            if (item != null && string.Equals(item.TemplateId, WalkieTalkieTplId, StringComparison.OrdinalIgnoreCase))
                            {
                                return item;
                            }
                        }
                    }

                    // 2. Fallback opcional: bolsos comuns (se habilitado no F12)
                    if (VoIPPlugin.AllowRadioInPocketsOrRig != null && VoIPPlugin.AllowRadioInPocketsOrRig.Value)
                    {
                        var found = FindWalkieTalkieInContainer(pocketsCompound);
                        if (found != null) return found;
                    }
                }

                // 3a. Cinto (slot ArmBand do PackNStrap/BeltSlot): o item do slot é um contêiner com grids (se habilitado no F12)
                if (VoIPPlugin.AllowRadioInPocketsOrRig != null && VoIPPlugin.AllowRadioInPocketsOrRig.Value)
                {
                    var beltSlot = equipment.GetSlot(EquipmentSlot.ArmBand);
                    if (beltSlot?.ContainedItem is CompoundItem beltCompound)
                    {
                        var found = FindWalkieTalkieInContainer(beltCompound);
                        if (found != null) return found;
                    }
                }

                // 3. Fallback opcional: TacticalVest / Rig (se habilitado no F12)
                if (VoIPPlugin.AllowRadioInPocketsOrRig != null && VoIPPlugin.AllowRadioInPocketsOrRig.Value)
                {
                    var vestSlot = equipment.GetSlot(EquipmentSlot.TacticalVest);
                    if (vestSlot?.ContainedItem is CompoundItem vestCompound)
                    {
                        var found = FindWalkieTalkieInContainer(vestCompound);
                        if (found != null) return found;
                    }
                }
            }
            catch (Exception ex)
            {
                Network.SftNetwork.LogErrorThrottled("Erro ao verificar Walkie-Talkie no inventário", ex);
            }

            return null;
        }

        /// <summary>
        /// Procura o R-12 em todo o equipamento (inclui mochila e contêineres aninhados). Só para receber.
        /// </summary>
        private static Item? FindCarriedWalkieTalkie(Player? player)
        {
            if (player == null) return null;
            try
            {
                var equipment = player.Profile?.Inventory?.Equipment;
                if (equipment == null) return null;
                foreach (Item it in equipment.GetAllItems())
                {
                    if (it != null && string.Equals(it.TemplateId, WalkieTalkieTplId, StringComparison.OrdinalIgnoreCase))
                        return it;
                }
            }
            catch (Exception ex)
            {
                Network.SftNetwork.LogErrorThrottled("Erro ao procurar Walkie-Talkie no equipamento", ex);
            }
            return null;
        }

        private static Item? FindWalkieTalkieInContainer(CompoundItem container)
        {
            if (container.Grids == null) return null;
            for (int g = 0; g < container.Grids.Length; g++)
            {
                var grid = container.Grids[g];
                if (grid == null) continue;
                foreach (var item in grid.Items)
                {
                    if (item != null && string.Equals(item.TemplateId, WalkieTalkieTplId, StringComparison.OrdinalIgnoreCase))
                        return item;
                }
            }
            return null;
        }
    }
}
