using System;
using System.Reflection;
using BepInEx.Configuration;
using Comfort.Common;
using EFT;
using EFT.Communications;
using EFT.HealthSystem;
using HarmonyLib;
using TRLImmersiveCombatMedicine.Medical;
using UnityEngine;

namespace TRLImmersiveCombatMedicine
{
    /// <summary>
    /// Ferramenta de DEBUG para testes solo (F12 → "12. Debug (Dev)"):
    /// - Injeta HeavyBleeding / LightBleeding sob demanda em qualquer região via ActiveHealthController.DoBleed();
    /// - Permite avançar o tempo de torniquete direto para a fase de isquemia/necrose (~3 min);
    /// - Oferece atalhos de teclado opcionais (KeyboardShortcut.Empty por padrão, zero impacto se não configurados).
    /// </summary>
    public static class DebugBleedingTools
    {
        private static ConfigEntry<string> _drawerTriggerBleed;
        private static ConfigEntry<string> _drawerTourniquetCycle;
        private static ConfigEntry<KeyboardShortcut> _keyBleedLeftLeg;
        private static ConfigEntry<KeyboardShortcut> _keyBleedChest;

        private static readonly MethodInfo _miMethod16 =
            AccessTools.Method(typeof(ActiveHealthController), "method_16");

        private static readonly Type _lightBleedType =
            typeof(ActiveHealthController).GetNestedType("LightBleeding", BindingFlags.NonPublic | BindingFlags.Public);
        private static readonly Type _heavyBleedType =
            typeof(ActiveHealthController).GetNestedType("HeavyBleeding", BindingFlags.NonPublic | BindingFlags.Public);
        private static readonly Type _intoxicationType =
            typeof(ActiveHealthController).GetNestedType("Intoxication", BindingFlags.NonPublic | BindingFlags.Public);
        private static readonly Type _painType =
            typeof(ActiveHealthController).GetNestedType("Pain", BindingFlags.NonPublic | BindingFlags.Public);

        private static readonly EBodyPart[] AllBodyParts =
        {
            EBodyPart.Head, EBodyPart.Chest, EBodyPart.Stomach,
            EBodyPart.LeftArm, EBodyPart.RightArm, EBodyPart.LeftLeg, EBodyPart.RightLeg
        };

        public static void Init(ConfigFile config)
        {
            _drawerTriggerBleed = config.Bind(
                "12. Debug (Dev)",
                "Teste: Aplicar Sangramento Pesado",
                "",
                new ConfigDescription(
                    "Clique no membro em raid para aplicar HeavyBleeding instantaneamente no seu personagem (usa ActiveHealthController.DoBleed).",
                    null,
                    new ConfigurationManagerAttributes
                    {
                        Order = 10,
                        HideDefaultButton = true,
                        CustomDrawer = DrawTriggerBleedButtons
                    }));

            _drawerTourniquetCycle = config.Bind(
                "12. Debug (Dev)",
                "Teste: Torniquete e Reset",
                "",
                new ConfigDescription(
                    "Ferramentas auxiliares para validar isquemia, necrose e remoção sem esperar 3 minutos.",
                    null,
                    new ConfigurationManagerAttributes
                    {
                        Order = 9,
                        HideDefaultButton = true,
                        CustomDrawer = DrawTourniquetDebugButtons
                    }));

            _keyBleedLeftLeg = config.Bind(
                "12. Debug (Dev)",
                "Atalho Debug: Sangramento Pesado Perna Esq.",
                KeyboardShortcut.Empty,
                new ConfigDescription(
                    "Atalho opcional em raid para injetar HeavyBleeding na Perna Esquerda.",
                    null,
                    new ConfigurationManagerAttributes { Order = 8 }));

            _keyBleedChest = config.Bind(
                "12. Debug (Dev)",
                "Atalho Debug: Sangramento Pesado Torax",
                KeyboardShortcut.Empty,
                new ConfigDescription(
                    "Atalho opcional em raid para injetar HeavyBleeding no Tórax.",
                    null,
                    new ConfigurationManagerAttributes { Order = 7 }));
        }

        public static void Tick()
        {
            if (_keyBleedLeftLeg != null && _keyBleedLeftLeg.Value.MainKey != KeyCode.None && _keyBleedLeftLeg.Value.IsDown())
            {
                TriggerBleed(EBodyPart.LeftLeg, isHeavy: true);
            }
            if (_keyBleedChest != null && _keyBleedChest.Value.MainKey != KeyCode.None && _keyBleedChest.Value.IsDown())
            {
                TriggerBleed(EBodyPart.Chest, isHeavy: true);
            }
        }

        private static void DrawTriggerBleedButtons(ConfigEntryBase _)
        {
            GUILayout.BeginVertical();
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Perna Esq.")) TriggerBleed(EBodyPart.LeftLeg, true);
            if (GUILayout.Button("Perna Dir.")) TriggerBleed(EBodyPart.RightLeg, true);
            if (GUILayout.Button("Braço Esq.")) TriggerBleed(EBodyPart.LeftArm, true);
            if (GUILayout.Button("Braço Dir.")) TriggerBleed(EBodyPart.RightArm, true);
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Tórax")) TriggerBleed(EBodyPart.Chest, true);
            if (GUILayout.Button("Estômago")) TriggerBleed(EBodyPart.Stomach, true);
            if (GUILayout.Button("Cabeça")) TriggerBleed(EBodyPart.Head, true);
            if (GUILayout.Button("Leve Perna Esq.")) TriggerBleed(EBodyPart.LeftLeg, false);
            GUILayout.EndHorizontal();
            GUILayout.EndVertical();
        }

        private static void DrawTourniquetDebugButtons(ConfigEntryBase _)
        {
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Avançar Isquemia (>3min)")) ForceIschemiaPhase();
            if (GUILayout.Button("Limpar Sangramentos/TQs")) ClearBleedsAndTourniquets();
            GUILayout.EndHorizontal();
        }

        private static bool TryGetLocalActiveHealth(out Player player, out ActiveHealthController activeHc)
        {
            player = Singleton<GameWorld>.Instantiated ? Singleton<GameWorld>.Instance.MainPlayer : null;
            activeHc = player?.ActiveHealthController;
            if (player == null || activeHc == null || !activeHc.IsAlive)
            {
                NotificationManagerClass.DisplayMessageNotification(
                    "[DEBUG] Entre em uma raid com jogador vivo para testar.",
                    ENotificationDurationType.Default, ENotificationIconType.Alert);
                return false;
            }
            return true;
        }

        public static void TriggerBleed(EBodyPart part, bool isHeavy)
        {
            if (!TryGetLocalActiveHealth(out _, out var activeHc)) return;

            try
            {
                activeHc.DoBleed(isHeavy, part);
                string label = isHeavy ? "Sangramento PESADO" : "Sangramento LEVE";
                NotificationManagerClass.DisplayMessageNotification(
                    $"[DEBUG] {label} aplicado em {MedicLocale.BodyPartLong(part)}.",
                    ENotificationDurationType.Default, ENotificationIconType.Quest);
                TRLImmersiveCombatMedicinePlugin.ModLogger?.LogInfo($"[DEBUG] {label} injetado em {part}.");
            }
            catch (Exception ex)
            {
                TRLImmersiveCombatMedicinePlugin.ModLogger?.LogWarning($"[DEBUG] Erro ao aplicar sangramento em {part}: {ex.Message}");
            }
        }

        private static void ForceIschemiaPhase()
        {
            if (!TryGetLocalActiveHealth(out var player, out _)) return;

            int count = TourniquetManager.DebugForceCriticalIschemia(player.ProfileId);
            if (count > 0)
            {
                NotificationManagerClass.DisplayMessageNotification(
                    $"[DEBUG] Isquemia crítica forçada em {count} torniquete(s) ativo(s).",
                    ENotificationDurationType.Default, ENotificationIconType.Alert);
            }
            else
            {
                NotificationManagerClass.DisplayMessageNotification(
                    "[DEBUG] Nenhum torniquete ativo para avançar isquemia.",
                    ENotificationDurationType.Default, ENotificationIconType.Alert);
            }
        }

        private static void ClearBleedsAndTourniquets()
        {
            if (!TryGetLocalActiveHealth(out var player, out var activeHc)) return;

            TourniquetManager.ClearAllAndRestoreIcons();
            for (int i = 0; i < AllBodyParts.Length; i++)
            {
                var part = AllBodyParts[i];
                RemoveEffect(activeHc, _heavyBleedType, part);
                RemoveEffect(activeHc, _lightBleedType, part);
            }
            RemoveEffect(activeHc, _intoxicationType, EBodyPart.Stomach);
            RemoveEffect(activeHc, _painType, EBodyPart.Head);

            NotificationManagerClass.DisplayMessageNotification(
                "[DEBUG] Sangramentos, intoxicação e torniquetes limpos.",
                ENotificationDurationType.Default, ENotificationIconType.Quest);
        }

        private static void RemoveEffect(ActiveHealthController activeHc, Type effectType, EBodyPart part)
        {
            if (activeHc == null || effectType == null || _miMethod16 == null || !_miMethod16.IsGenericMethodDefinition) return;
            try
            {
                var gen = _miMethod16.MakeGenericMethod(effectType);
                gen.Invoke(activeHc, new object[] { part });
            }
            catch { }
        }
    }
}
