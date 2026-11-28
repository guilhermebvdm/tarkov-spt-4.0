namespace TRLImmersiveCombatMedicine.Trauma
{
    /// <summary>
    /// Item 033 — quem é o dono da APRESENTAÇÃO da concussão (visual e áudio). Propriedades calculadas NA HORA (nunca no Tick: na 1ª concussão
    /// da raid o medidor ainda não rodou e o visual/zunido nativos escapariam). A "flag de sanidade" é real: a supressão só vale se TODOS os alvos
    /// de supressão foram patchados (Register, chamado pelo Plugin depois de cada CreateClassProcessor.Patch()).
    /// </summary>
    internal static class ConcussionPresentation
    {
        internal static bool VisualSuppressionOk; // true só se os 3 consumidores visuais foram patchados
        internal static bool AudioSuppressionOk;  // true só se StartTinnitusEffect foi patchado
        internal static bool AudioLayerAvailable; // nasce no 031 (camada de zunido própria pronta)
        internal static int SuppressedTinnitus;   // tentativas do zunido nativo suprimidas (log do 031)

        internal static bool Visual =>
            ConcussionTriggerCfg.Enabled && TRLImmersiveCombatMedicinePlugin.ConfigMasterEnabled.Value
            && ConcussionShaderBundle.Status == ConcussionShaderBundle.State.Loaded
            && !ConcussionVisualCfg.BlockedByUpscaler
            && VisualSuppressionOk;

        internal static bool Audio =>
            ConcussionTriggerCfg.Enabled && TRLImmersiveCombatMedicinePlugin.ConfigMasterEnabled.Value
            && ConcussionAudioCfg.SuppressNative
            && AudioLayerAvailable && AudioSuppressionOk;

        /// <summary>Chamado pelo Plugin com o resultado de CreateClassProcessor(tipo).Patch() (lista de métodos patchados).</summary>
        internal static void Register(string patchClass, int patchedCount)
        {
            if (patchClass == nameof(SuppressNativeContusionVisual)) VisualSuppressionOk = patchedCount >= 3; // Wiggle + MotionBlur + DoubleVision
            else if (patchClass == nameof(SuppressNativeTinnitus)) AudioSuppressionOk = patchedCount >= 1;
        }
    }
}
