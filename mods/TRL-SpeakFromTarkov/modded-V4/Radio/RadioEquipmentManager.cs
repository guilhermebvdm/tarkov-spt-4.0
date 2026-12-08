using System;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

namespace TRL_SpeakFromTarkov.Radio
{
    /// <summary>
    /// Verifica se o jogador (local ou remoto) possui o R-12 Rugged Field Radio equipado.
    /// Usa cache leve na main thread + campo volatile para leitura thread-safe pela thread de áudio/captura.
    /// </summary>
    public static class RadioEquipmentManager
    {
        public const string WalkieTalkieTplId = "69a1f0000000000000000012";
        public const string WalkieTalkieBundlePath = "item_r12_walkie_talkie.bundle";
        public const byte RadioChannelId = 3; // Canal base do Walkie-Talkie (expansível para 3..18 em fases futuras)

        private const float CacheRefreshInterval = 0.35f;
        private static float _lastCheckTime = -10f;
        private static volatile bool _localHasRadio = false;
        private static volatile bool _isRadioPoweredOn = true;

        /// <summary>
        /// Estado ligado/desligado do R-12 (alternado por Ctrl + CapsLock).
        /// </summary>
        public static bool IsRadioPoweredOn
        {
            get => _isRadioPoweredOn;
            set => _isRadioPoweredOn = value;
        }

        /// <summary>
        /// Leitura thread-safe (pode ser chamada da thread de captura ou audio thread).
        /// Atualizada na main thread por RefreshLocalRadioState().
        /// </summary>
        public static bool LocalHasRadioCached => _localHasRadio;

        /// <summary>
        /// Atualiza o cache local do jogador (chamar somente na main thread).
        /// </summary>
        public static bool RefreshLocalRadioState(bool force = false)
        {
            if (!Singleton<GameWorld>.Instantiated || Singleton<GameWorld>.Instance.MainPlayer == null)
            {
                _localHasRadio = false;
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
            _localHasRadio = alive && HasWalkieTalkieEquipped(mainPlayer);
            return _localHasRadio;
        }

        public static void ResetCache()
        {
            _localHasRadio = false;
            _lastCheckTime = -10f;
        }

        /// <summary>
        /// Verifica se o Player possui o Walkie-Talkie R-12 equipado em algum SpecialSlot
        /// (ou, opcionalmente, nos bolsos/rig conforme configuração F12).
        /// </summary>
        public static bool HasWalkieTalkieEquipped(Player? player)
        {
            if (player == null) return false;
            try
            {
                var equipment = player.Profile?.Inventory?.Equipment;
                if (equipment == null) return false;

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
                                return true;
                            }
                        }
                    }

                    // 2. Fallback opcional: bolsos comuns (se habilitado no F12)
                    if (VoIPPlugin.AllowRadioInPocketsOrRig != null && VoIPPlugin.AllowRadioInPocketsOrRig.Value)
                    {
                        if (ContainsWalkieTalkie(pocketsCompound)) return true;
                    }
                }

                // 3. Fallback opcional: TacticalVest / Rig (se habilitado no F12)
                if (VoIPPlugin.AllowRadioInPocketsOrRig != null && VoIPPlugin.AllowRadioInPocketsOrRig.Value)
                {
                    var vestSlot = equipment.GetSlot(EquipmentSlot.TacticalVest);
                    if (vestSlot?.ContainedItem is CompoundItem vestCompound && ContainsWalkieTalkie(vestCompound))
                    {
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                Network.SftNetwork.LogErrorThrottled("Erro ao verificar Walkie-Talkie no inventário", ex);
            }

            return false;
        }

        private static bool ContainsWalkieTalkie(CompoundItem container)
        {
            if (container.Grids == null) return false;
            for (int g = 0; g < container.Grids.Length; g++)
            {
                var grid = container.Grids[g];
                if (grid == null) continue;
                foreach (var item in grid.Items)
                {
                    if (item != null && string.Equals(item.TemplateId, WalkieTalkieTplId, StringComparison.OrdinalIgnoreCase))
                        return true;
                }
            }
            return false;
        }
    }
}
