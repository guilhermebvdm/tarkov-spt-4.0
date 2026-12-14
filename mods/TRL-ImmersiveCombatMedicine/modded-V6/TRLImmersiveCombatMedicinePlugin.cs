using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using System;
using UnityEngine;
using System.Reflection;
using TRLImmersiveCombatMedicine.Medical;
using TRLImmersiveCombatMedicine.Trauma;
using TRLImmersiveCombatMedicine.Helpers;
using TRLImmersiveCombatMedicine.Fika;

namespace TRLImmersiveCombatMedicine
{
    // ref: spec 004 §1.9 (PA-02-05) — soft-dep garante BigBrain carregado ANTES do gate do Chainloader em
    // TraumaBotFall.RegisterLayer (sem o atributo, a ordem de load do BepInEx 5 pode falso-negativar
    // PluginInfos com BigBrain instalado). GUID confirmado: bigbrain_full/BigBrainPlugin.cs:10.
    [BepInDependency("xyz.drakia.bigbrain", BepInDependency.DependencyFlags.SoftDependency)]
    // ref: item 013 / CR-01-01 — SoftDependency do Fika: FikaRevivePatch e BandAidNetworkHandler
    // resolvem tipos do Fika por nome (AccessTools.TypeByName). Sem declarar a dependência a ordem
    // de carga do BepInEx é indeterminada; se este plugin subir antes do Fika, os alvos não resolvem
    // e os patches são dispensados em silêncio. Funcionava por acidente de ordenação até aqui.
    // Padrão já usado no repo por DiscordRaidMap e MOAR-Client.
    [BepInDependency("com.fika.core", BepInDependency.DependencyFlags.SoftDependency)]
    [BepInPlugin("com.trl.immersivecombatmedicine", "TRL-ImmersiveCombatMedicine", "1.31.0")]
    public class TRLImmersiveCombatMedicinePlugin : BaseUnityPlugin
    {
        public static TRLImmersiveCombatMedicinePlugin Instance;
        public static BepInEx.Logging.ManualLogSource ModLogger;
        private Harmony _harmony;

        // --- TrueTrauma Configs ---
        public static ConfigEntry<bool> ConfigMasterEnabled;
        public static ConfigEntry<bool> ConfigBlackoutEnabled;
        // ref: item 008 — ConfigBlackoutDuration (campo único fixo) REMOVIDO; substituído pelo
        // par min/max abaixo. Migração do valor antigo por CÓPIA (não descarte) em
        // MigrateOrphanedConfigKeys().
        public static ConfigEntry<float> ConfigBlackoutDurationMin;
        public static ConfigEntry<float> ConfigBlackoutDurationMax;

        // --- Band-Aid Configs ---
        public static ConfigEntry<KeyboardShortcut> MedicInteractKey;
        public static ConfigEntry<KeyboardShortcut> EmergencyDropKey;
        public static ConfigEntry<EBandAidPressMode> MedicInteractMode;
        public static ConfigEntry<EBandAidPressMode> EmergencyDropMode;
        public static ConfigEntry<float> MedicInteractDistance;
        public static ConfigEntry<bool> ConfigAllyInventoryPanelEnabled; // Item 038: Painel Médico integrado na coluna direita do inventário
        public static ConfigEntry<bool> ConfigMedkitLootConversionEnabled; // Item 040: Conversão instantânea de medkits looteados por humanos em containers
        public static ConfigEntry<float> ConfigBloodBagPosX;
        public static ConfigEntry<float> ConfigBloodBagPosY;
        public static ConfigEntry<float> ConfigBloodBagPosZ;
        public static ConfigEntry<float> ConfigBloodBagRotX;
        public static ConfigEntry<float> ConfigBloodBagRotY;
        public static ConfigEntry<float> ConfigBloodBagRotZ;
        public static ConfigEntry<float> ConfigBloodBagScale;

        // --- Trauma 2.0 Configs (spec 002 §3) ---
        public static ConfigEntry<bool> ConfigTrauma2Enabled;
        public static ConfigEntry<bool> ConfigIncludeAdrenaline;
        public static ConfigEntry<float> ConfigOneShotCooldown;
        public static ConfigEntry<float> ConfigPollingHz;
        public static ConfigEntry<bool> ConfigVerboseEngineLog;
        public static ConfigEntry<bool> ConfigConsumerLegsEffects;
        public static ConfigEntry<bool> ConfigConsumerFallCycle;
        public static ConfigEntry<bool> ConfigConsumerArmsEffects;
        public static ConfigEntry<bool> ConfigConsumerStomachEffects;
        public static ConfigEntry<bool> ConfigConsumerBlackout2;
        public static ConfigEntry<bool> ConfigPainVoice;      // item 019 — falas de dor
        public static ConfigEntry<bool> ConfigBreachRefractureEnabled; // item 044 — histórico de fratura na raid + re-fratura ao arrombar porta
        public static ConfigEntry<bool> ConfigDebugTestConsumer;

        // --- Item 036: Sangramento Realista e Torniquete (True Bypass F12) ---
        public static ConfigEntry<bool> ConfigRealisticBleedingEnabled;
        public static ConfigEntry<float> ConfigTourniquetSafeSeconds;
        public static ConfigEntry<float> ConfigTourniquetIschemiaInterval;
        public static ConfigEntry<float> ConfigTourniquetIschemiaDamage;
        public enum ETourniquetQuickSlotMode
        {
            SmartTap = 0,
            HoldToRemove = 1
        }
        public static ConfigEntry<ETourniquetQuickSlotMode> ConfigTourniquetQuickSlotMode;
        public static ConfigEntry<float> ConfigTourniquetHoldRemoveSeconds;
        public static ConfigEntry<float> ConfigSurgeryNoTourniquetBleedMult;
        public static ConfigEntry<bool> ConfigTourniquetPainVoiceEnabled;
        // Fase B (Imersão Cirurgia em janela específica)
        public enum ESurgeryCriticalMode
        {
            PingPong = 0,
            SlowMotion = 1
        }
        public static ConfigEntry<ESurgeryCriticalMode> ConfigSurgeryCriticalMode;
        public static ConfigEntry<float> ConfigSurgerySpeedMultiplier;
        public static ConfigEntry<float> ConfigSurgerySlowDelaySeconds;
        public static ConfigEntry<float> ConfigSurgerySurv12DelaySeconds;
        public static ConfigEntry<float> ConfigSurgerySlowWindowSeconds;
        public static ConfigEntry<float> ConfigSurgerySlowAudioVolume;
        public static ConfigEntry<int> ConfigSurgeryPingPongCycles;
        public static ConfigEntry<float> ConfigSurgeryPingPongHalfSeconds;
        public static ConfigEntry<float> ConfigSurgeryPingPongSpeed;
        public static ConfigEntry<bool> ConfigSurgeryPainVoiceEnabled;
        public static ConfigEntry<bool> ConfigSurgeryPainVoiceRespectPainkiller;
        // Fase C/D (Hemostático + Troca de Prefab Medkit)
        public static ConfigEntry<bool> ConfigMedkitSwapPrefabEnabled;
        public static ConfigEntry<bool> ConfigMedkitSemanticVariantsEnabled;
        public static ConfigEntry<float> ConfigHemostaticSpeedMultiplier;
        public static ConfigEntry<float> ConfigHemostaticBandageSeconds;
        public static ConfigEntry<bool> ConfigHemostaticPainVoiceEnabled;

        internal static bool IsRealisticBleedingActive =>
            ConfigMasterEnabled != null && ConfigMasterEnabled.Value
            && ConfigRealisticBleedingEnabled != null && ConfigRealisticBleedingEnabled.Value;

        internal static bool IsSemanticMedkitVariantsActive =>
            ConfigMasterEnabled != null && ConfigMasterEnabled.Value
            && ConfigMedkitSemanticVariantsEnabled != null && ConfigMedkitSemanticVariantsEnabled.Value;

        // --- Trauma 2.0 — Pernas (spec 003 §3) ---
        public static ConfigEntry<float> ConfigLegsN1TargetPercent;
        public static ConfigEntry<float> ConfigLegsN2TargetPercent;
        public static ConfigEntry<bool> ConfigBlockSprintOnN2;
        public static ConfigEntry<float> ConfigBotCrouchDipSeconds;

        // --- Trauma 2.0 — Queda (spec 004 §3) ---
        public static ConfigEntry<float> ConfigFallWindowSeconds;
        public static ConfigEntry<float> ConfigFallBlockSeconds;
        public static ConfigEntry<float> ConfigBotFallHoldSeconds;

        // --- Trauma 2.0 — Braços (spec 005 §3) ---
        public static ConfigEntry<float> ConfigArmsAdsCancelZ2Seconds;
        public static ConfigEntry<float> ConfigArmsAdsCancelQ2Seconds;
        public static ConfigEntry<float> ConfigArmsAdsCancelZ2Q2Seconds;
        public static ConfigEntry<float> ConfigArmsReAdsLockoutSeconds;

        // --- Trauma 2.0 — Estômago (spec 006 §3) ---
        public static ConfigEntry<float> ConfigStomachCrouchChancePercent;
        public static ConfigEntry<float> ConfigStomachCrouchChancePkPercent;

        // --- Trauma 2.0 — Desmaio (spec 007 §3) ---
        public static ConfigEntry<float> ConfigBlackoutChestPercent;
        public static ConfigEntry<float> ConfigBlackoutHeadPercent;
        public static ConfigEntry<float> ConfigBlackoutChestAbsoluteFloor;
        public static ConfigEntry<float> ConfigBlackoutHeadAbsoluteFloor;

        // --- Bots desorientados ao acordar do desmaio (item 028) ---
        public static ConfigEntry<bool> ConfigBotDazeEnabled;
        public static ConfigEntry<float> ConfigBotDazeIntensity;
        public static ConfigEntry<float> ConfigBotDazeIdleMin;
        public static ConfigEntry<float> ConfigBotDazeIdleMax;
        public static ConfigEntry<float> ConfigBotDazeRecMin;
        public static ConfigEntry<float> ConfigBotDazeRecMax;
        public static ConfigEntry<float> ConfigBotDazeStaggerPercent;

        // ref: itens 029/030 — concussão visual própria (protótipo): seção 14
        public static string PluginDir; // pasta da DLL do plugin (onde fica icm_concussion.bundle)
        public static ConfigEntry<bool> ConfigConcussionEnabled; // v1.21.0 — única opção de concussão no F12
        public static ConfigEntry<bool> ConfigDiveIntoProne;
        public static ConfigEntry<bool> ConfigWakeConcussionEnabled;
        public static ConfigEntry<float> ConfigWakeConcussionSeconds;
        public static ConfigEntry<float> ConfigBlackoutAudioDelay; // item 027
        public static ConfigEntry<bool> ConfigSilenceDownedVoice;  // item 027
        public static ConfigEntry<float> ConfigBlackoutBlurLead;   // item 027
        public static ConfigEntry<float> ConfigWakeEyesSeconds;    // item 027
        public static ConfigEntry<bool> ConfigBlinkEnabled;        // piscada no início da concussão
        public static ConfigEntry<float> ConfigBlinkCloseSeconds, ConfigBlinkOpenSeconds, ConfigBlinkMinStrength;
        public static ConfigEntry<bool> ConfigConcussionFullViewport; // v1.20.5
        public static ConfigEntry<float> ConfigConcussionIntensity;
        public static ConfigEntry<bool> ConfigConcussionSwayEnabled;
        public static ConfigEntry<float> ConfigConcussionSwayPitch;
        public static ConfigEntry<float> ConfigConcussionSwayYaw;
        public static ConfigEntry<float> ConfigConcussionSwayRoll;
        public static ConfigEntry<float> ConfigConcussionRampIn;
        // item 030 — shader
        public static ConfigEntry<bool> ConfigConcussionDoubleVisionEnabled;
        public static ConfigEntry<float> ConfigConcussionDoubleVisionDistance;
        public static ConfigEntry<float> ConfigConcussionOscillationSpeed;
        public static ConfigEntry<bool> ConfigConcussionEdgeZoom;
        public static ConfigEntry<float> ConfigConcussionWave;
        public static ConfigEntry<float> ConfigConcussionVignette;
        public static ConfigEntry<float> ConfigConcussionDesaturation;
        public static ConfigEntry<float> ConfigConcussionChromatic;
        public static ConfigEntry<EConcussionQuality> ConfigConcussionQuality;
        public static ConfigEntry<ECapturePoint> ConfigConcussionApplyPoint;
        public static ConfigEntry<ECaptureSource> ConfigConcussionSource; // v1.20.8
        public static ConfigEntry<ERenderPath> ConfigConcussionRenderPath; // v1.20.9
        public static ConfigEntry<bool> ConfigConcussionImageFlip;          // v1.20.9
        public static ConfigEntry<bool> ConfigConcussionPauseOnRenderChange;
        public static ConfigEntry<bool> ConfigConcussionDisableWithUpscaler;
        public static ConfigEntry<bool> ConfigConcussionFlipVertical;

        // --- Debug Configs (F12) ---
        public static ConfigEntry<bool> ConfigDebugMedicLogs;
        public static ConfigEntry<bool> ConfigDebugPhysicsLogs;

        private void Awake()
        {
            Instance = this;
            ModLogger = base.Logger;
            ModLogger.LogInfo($"TRL-ImmersiveCombatMedicine Plugin v{Info.Metadata.Version} carregado.");

            // Inicializações combinadas
            ItemDatabase.Initialize();

            // Configs TrueTrauma
            TraumaState.Logger = Logger;
            ConfigMasterEnabled = Config.Bind("1. Geral (Trauma)", "Ativar Mod", true, "Liga ou desliga todo o funcionamento do mod.");
            ConfigConcussionEnabled = Config.Bind("1. Geral (Trauma)", "Concussion Enabled", true,
                "Liga ou desliga TODO o sistema de concussão do ICM (imagem, som, movimento, gatilhos, esforço e sub-concussão). Desligado = o jogo usa a concussão nativa. A calibragem fina saiu do F12.");
            ConcussionMaster.Init(ConfigConcussionEnabled, Config);
            // ref: item 010 — as 3 keys legadas (Sistema de Pernas/Braços/Estomago) eram vestígio puro
            // do sistema pré-Trauma-2.0; nenhum patch lê .Value delas fora da migração histórica do
            // mojibake (já removida em MigrateOrphanedConfigKeys() abaixo) — removidas por inteiro.
            ConfigBlackoutEnabled = Config.Bind("2. Mecanicas (Trauma)", "Sistema de Desmaio", true, "Ativa o desmaio ao receber muito dano massivo.");
            ConfigDiveIntoProne = Config.Bind("2. Mecanicas (Trauma)", "Dive Into Prone", true,
                "Quando o ICM derruba o personagem (desmaio, tropeção, perna quebrada), ele se joga no chão com a animação de mergulho do jogo, mesmo sem estar correndo. Desligado = só deita, como antes.");
            ConfigWakeConcussionEnabled = ConcussionInternalConfig.File.Bind("11. Trauma 2.0 (Desmaio)", "Wake Concussion Enabled", true,
                "Ao acordar do desmaio o personagem recebe uma concussão (visão e som do efeito do ICM). Desligado = acorda sem concussão.");
            ConfigWakeConcussionSeconds = ConcussionInternalConfig.File.Bind("11. Trauma 2.0 (Desmaio)", "Wake Concussion Seconds", 15f,
                new ConfigDescription("Duração (segundos) da concussão ao acordar, incluindo a dissipação final.", new AcceptableValueRange<float>(1f, 60f)));
            ConfigBlackoutAudioDelay = Config.Bind("11. Trauma 2.0 (Desmaio)", "Blackout Audio Delay Seconds", 1f,
                new ConfigDescription("Atraso (segundos) antes de o som do jogo começar a abaixar quando você desmaia, para dar tempo de ouvir o corpo cair. 0 = abaixa na hora, como antes. Vale a partir do próximo desmaio.", new AcceptableValueRange<float>(0f, 5f)));
            ConfigSilenceDownedVoice = Config.Bind("11. Trauma 2.0 (Desmaio)", "Silence Downed Voice", true,
                "Personagem desmaiado ou caído (FIKA) não fala nem grita: nenhuma fala sai, nem a do FIKA nem a do jogo base, para você e para os bots. Desligado = só o silêncio do desmaio do ICM de antes.");
            ConfigBlackoutBlurLead = ConcussionInternalConfig.File.Bind("11. Trauma 2.0 (Desmaio)", "Blackout Blur Lead Seconds", 0.5f,
                new ConfigDescription("Segundos de visão com o efeito de concussão (sem zunido) ANTES de a tela escurecer quando você desmaia; o personagem já está caindo. 0 = a tela escurece na hora, como antes. Vale a partir do próximo desmaio.", new AcceptableValueRange<float>(0f, 2f)));
            ConfigWakeEyesSeconds = Config.Bind("11. Trauma 2.0 (Desmaio)", "Wake Eyes Open Seconds", 0.5f,
                new ConfigDescription("Ao acordar, as pálpebras (o mesmo efeito de olhos fechando do desmaio) abrem em tantos segundos, com a concussão já por baixo. Também esconde o começo da animação de pegar a arma. 0 = abre na hora, como antes.", new AcceptableValueRange<float>(0f, 3f)));
            // ref: CR-04 — piso de 5s herdado: duração baixa (~3-5s no teste) colapsava blackout+grace
            // num flap instantâneo (andar "desmaiado", timers sumindo antes do visual).
            // ref: item 008 — par min/max substitui o campo fixo único; default 20/20 preserva o
            // comportamento antigo em instalação nova (identidade com o valor fixo anterior).
            ConfigBlackoutDurationMin = Config.Bind("3. Balanceamento (Trauma)", "Duracao Minima do Desmaio", 20f,
                new ConfigDescription(
                    "Duração MÍNIMA (segundos) do desmaio — sorteada uniformemente até o máximo abaixo a cada novo desmaio (independente de sorteios anteriores). ALINHAR ENTRE TODOS OS PEERS. Se este valor for maior que o Máximo, os dois são trocados antes do sorteio (config sempre produz um resultado válido).",
                    new AcceptableValueRange<float>(5f, 120f)));
            ConfigBlackoutDurationMax = Config.Bind("3. Balanceamento (Trauma)", "Duracao Maxima do Desmaio", 20f,
                new ConfigDescription(
                    "Duração MÁXIMA (segundos) do desmaio — sorteada uniformemente a partir do Mínimo acima a cada novo desmaio. ALINHAR ENTRE TODOS OS PEERS. Com Mínimo == Máximo, o comportamento é idêntico a uma duração fixa (caso degenerado do sorteio, não um caso especial).",
                    new AcceptableValueRange<float>(5f, 120f)));

            // Configs Band-Aid
            MedicInteractKey = Config.Bind("4. Keybinds (Medic)", "Medic Interact Key", new KeyboardShortcut(KeyCode.F), "Tecla para FECHAR o modo medico (a abertura e pelo painel nativo de interacao, tecla F do jogo).");
            EmergencyDropKey = Config.Bind("4. Keybinds (Medic)", "Emergency Drop Key", new KeyboardShortcut(KeyCode.F), "Tecla para drop emergencial do item durante animação de cura.");
            MedicInteractMode = Config.Bind("4. Keybinds (Medic)", "Medic Interact Mode", EBandAidPressMode.Hold, "Modo de ativação: Press (aperta e solta), Hold (segura), DoubleTap (aperta 2x).");
            EmergencyDropMode = Config.Bind("4. Keybinds (Medic)", "Emergency Drop Mode", EBandAidPressMode.Press, "Modo de ativação do drop emergencial.");
            // Regra ÚNICA de distância: o prompt e o acionamento usam este valor (o
            // controller dirige o ActionPanel nativo por scan próprio — os caps do
            // vanilla, 1,3m/2,5m, não se aplicam).
            MedicInteractDistance = Config.Bind("4. Keybinds (Medic)", "Medic Interact Distance", 3.5f,
                new ConfigDescription("Distancia (m) do prompt E do acionamento do modo medico (mesma regra).",
                    new AcceptableValueRange<float>(1f, 15f)));

            // Configs Trauma 2.0 (spec 002 §3) — keys em EN (migração dos textos antigos é o item 010).
            // Semântica dos toggles: motor publica com "Ativar Mod" E "Enable Trauma 2.0" on; consumidores
            // auto-gateiam pelos toggles da seção 6 (nascem OFF até os itens 003+ entregarem).
            var advanced = new ConfigurationManagerAttributes { IsAdvanced = true };
            ConfigTrauma2Enabled = Config.Bind("5. Trauma 2.0 (Motor)", "Enable Trauma 2.0", true,
                "Liga o motor de estados de trauma. Sem consumidores ligados não há NENHUM efeito de gameplay — só rastreamento e log. Desligar mid-raid publica a saída de todos os estados ativos.");
            ConfigIncludeAdrenaline = Config.Bind("5. Trauma 2.0 (Motor)", "Include Adrenaline As Painkiller", true,
                "Berserk/adrenalina conta como analgésico (paridade com o jogo — é o que o EFT considera em OnPainkillers).");
            ConfigOneShotCooldown = Config.Bind("5. Trauma 2.0 (Motor)", "One-Shot Cooldown Seconds", 4f,
                new ConfigDescription("Anti-thrash (decisão 19): o mesmo one-shot involuntário (agachar/cair) não re-dispara nesse intervalo, por jogador e por tipo. Ciclos internos dos consumidores são isentos.",
                    new AcceptableValueRange<float>(3f, 5f)));
            ConfigPollingHz = Config.Bind("5. Trauma 2.0 (Motor)", "Reconciliation Polling Hz", 2f,
                new ConfigDescription("Frequência do polling de reconciliação (cobre só caminhos sem evento: cirurgia FullRestore, revive do Fika, transit heal). Teto 4 Hz (D19).",
                    new AcceptableValueRange<float>(1f, 4f), advanced));
            ConfigVerboseEngineLog = Config.Bind("5. Trauma 2.0 (Motor)", "Verbose Engine Log", false,
                new ConfigDescription("Loga detalhes de avaliação/polling. Transições de estado e supressões são SEMPRE logadas, independente desta opção.",
                    null, advanced));
            // ref: code-review 1 do 003 — RENAME-AT-DELIVERY: "Legs Effects (item 003)" → "Legs Effects".
            // A key nova nasce ON p/ TODOS (a órfã do placeholder é DELETADA em MigrateOrphanedConfigKeys sem
            // copiar o valor — o false de placeholder não é escolha do usuário). Mesmo padrão vale p/ os
            // placeholders 004/005/006/007 nas entregas deles.
            ConfigConsumerLegsEffects = Config.Bind("6. Trauma 2.0 (Consumidores)", "Legs Effects", true,
                "Mancar N1/N2 + agachar involuntário (item 003). Governado pelo master Trauma 2.0; desligar mid-raid desfaz caps e cancela agachares pendentes.");
            // ref: spec 004 §3 — RENAME-AT-DELIVERY: "Fall Cycle (item 004)" → "Fall Cycle", nasce ON
            // (órfã do placeholder DELETADA sem copiar valor em MigrateOrphanedConfigKeys — padrão do 003).
            ConfigConsumerFallCycle = Config.Bind("6. Trauma 2.0 (Consumidores)", "Fall Cycle", true,
                "Cair + ciclo de levantar (item 004). Governado pelo master Trauma 2.0; desligar mid-raid destrava o levantar na hora, cancela quedas pendentes e libera bots (o mancar interim do 003 NÃO volta). OFF com Legs Effects ON: o aviso (toast) da 1ª ocorrência da linha Cair ainda aparece — registry de consumidores é por região (PA-01-14).");
            // ref: spec 005 §3 — RENAME-AT-DELIVERY: "Arms Effects (item 005)" → "Arms Effects", nasce ON
            // (órfã do placeholder DELETADA sem copiar valor em MigrateOrphanedConfigKeys — padrão do 003/004).
            ConfigConsumerArmsEffects = Config.Bind("6. Trauma 2.0 (Consumidores)", "Arms Effects", true,
                "Tremor contínuo + cancelamento de ADS escalonado (item 005). Governado pelo master Trauma 2.0; desligar mid-raid remove o tremor e cancela o lockout.");
            // ref: spec 006 §3 — RENAME-AT-DELIVERY do placeholder de estômago: deletar a key órfã
            // "Stomach Effects (item 006)" SEM copiar o valor (a key nova "Stomach Effects" nasce ON — o false de
            // placeholder não é escolha do usuário). Mesmo padrão do 003/004/005 (lição CR-03-01: sem o
            // delete + Save, o BepInEx re-persiste a key morta a cada boot).
            ConfigConsumerStomachEffects = Config.Bind("6. Trauma 2.0 (Consumidores)", "Stomach Effects", true,
                "Agachar involuntário probabilístico ao zerar o estômago (item 006). Governado pelo master Trauma 2.0; " +
                "desligar mid-raid cancela agachares pendentes DO ESTÔMAGO (não toca os de pernas); o \"sem ar\" legado NÃO volta.");
            // ref: spec 007 §3 — RENAME-AT-DELIVERY do placeholder de desmaio: deletar a key órfã
            // "Blackout 2.0 (item 007)" SEM copiar o valor (a key nova "Blackout 2.0" nasce ON — o false de
            // placeholder não é escolha do usuário). Mesmo padrão do 003/004/005/006 (lição CR-03-01: sem o
            // delete + Save, o BepInEx re-persiste a key morta a cada boot). ConfigBlackoutEnabled ("Sistema
            // de Desmaio") CONTINUA sendo o master de todo o pipeline; este toggle é só o sub-toggle da lógica
            // de entrada percentual (decisão de design da spec funcional 007).
            ConfigConsumerBlackout2 = Config.Bind("6. Trauma 2.0 (Consumidores)", "Blackout 2.0", true,
                "Gatilho percentual de desmaio (item 007): tórax ≥50% da vida atual (piso 25 de dano absoluto) rola p=50%, imune sob analgésico; cabeça ≥25% da vida atual (piso 10) rola p=50%, p=25% sob analgésico. Governado pelo master \"Sistema de Desmaio\" — este toggle decide SÓ a lógica de entrada (percentual ou nenhuma); o limiar fixo legado NÃO volta mesmo desligado.");
            // ref: item 019 — falas de dor por entrada/agravamento de estado. Fica na seção dos consumidores
            // porque é o mesmo modelo: assina o barramento do motor e pode ser desligado sozinho sem afetar
            // nenhum efeito de gameplay (é só áudio).
            ConfigPainVoice = Config.Bind("6. Trauma 2.0 (Consumidores)", "Pain Voice", true,
                "Falas de dor ao ferir membro (item 019): perna/braço FRATURADO usa a fala dedicada do jogo (a mesma que os bots usam nesse evento); membro zerado e estômago zerado usam o grito de agonia. Analgésico cala a dor e bots são sempre mudos — as duas regras são o comportamento do próprio jogo. Não fala em spawn ferido (é reconhecimento de estado, não ferimento novo) nem ao curar.");
            ConfigBreachRefractureEnabled = Config.Bind("6. Trauma 2.0 (Consumidores)", "Breach Re-Fracture", true,
                "Histórico de fraturas na raid (item 044): se a perna direita ou o braço direito quebrar nesta raid, mesmo após cura com tala, arrombar porta chutando (perna direita) ou trombando correndo (braço direito) quebra o osso novamente. Limpo ao sair da raid.");
            ConfigDebugTestConsumer = Config.Bind("6. Trauma 2.0 (Consumidores)", "Debug Test Consumer", false,
                new ConfigDescription("Consumidor de teste SEM efeito de gameplay: registra-se ATIVO para as TRÊS regiões (pernas/braços/estômago), destravando o toast/i18n para validação (AC5 da spec funcional).",
                    null, advanced));

            // Configs Trauma 2.0 — Pernas (spec 003 §3)
            ConfigLegsN1TargetPercent = Config.Bind("7. Trauma 2.0 (Pernas)", "N1 Target Total Speed Percent", 80f,
                new ConfigDescription("Velocidade TOTAL experienciada no Mancar N1, em % do baseline (composto com classe/skill). Se a penalidade vanilla for mais dura que o alvo, vale o vanilla (clamp logado — nunca acelera o jogador).",
                    new AcceptableValueRange<float>(50f, 95f)));
            ConfigLegsN2TargetPercent = Config.Bind("7. Trauma 2.0 (Pernas)", "N2 Target Total Speed Percent", 55f,
                new ConfigDescription("Velocidade TOTAL experienciada no Mancar N2, em % do baseline. Mesma regra de clamp do N1. Se configurado ACIMA do N1, vale o efetivo min(N2, N1) — N2 nunca é mais leve que N1 (warn no log, 1x).",
                    new AcceptableValueRange<float>(30f, 90f)));
            ConfigBlockSprintOnN2 = Config.Bind("7. Trauma 2.0 (Pernas)", "Block Sprint On N2", true,
                "Em Mancar N2 o sprint fica bloqueado, inclusive sob analgésico (o vanilla libera sprint com analgésico; este toggle mantém o bloqueio do mod). N1 segue a regra vanilla.");
            ConfigBotCrouchDipSeconds = Config.Bind("7. Trauma 2.0 (Pernas)", "Bot Crouch Dip Seconds", 0.7f,
                new ConfigDescription("Duração do dip de agachar de bot FORA de combate antes de devolver a pose (em combate o SAIN restaura sozinho).",
                    new AcceptableValueRange<float>(0.3f, 1.5f), advanced));

            // Configs Trauma 2.0 — Queda (spec 004 §3). Timers lidos por .Value no INÍCIO de cada fase
            // (deadline absoluto — contagem em andamento nunca re-baseada; AC1).
            ConfigFallWindowSeconds = Config.Bind("8. Trauma 2.0 (Queda)", "Fall Window Seconds", 3f,
                new ConfigDescription("JANELA: tempo DE PÉ antes de cair de novo com as duas pernas quebradas (linha Cair). Conta do fim do levantar; mudanças valem a partir da PRÓXIMA janela iniciada. Piso 1s intencional (0 degeneraria em prone permanente).",
                    new AcceptableValueRange<float>(1f, 10f)));
            ConfigFallBlockSeconds = Config.Bind("8. Trauma 2.0 (Queda)", "Fall Block Seconds", 15f,
                new ConfigDescription("BLOQUEIO: tempo no chão sem poder levantar após cada queda (tentar dá som de dor e nada acontece; rastejar é livre). Mudanças valem a partir do PRÓXIMO bloqueio iniciado. Piso 5s intencional (0 anularia o ciclo, conflitando com o anti-thrash do motor).",
                    new AcceptableValueRange<float>(5f, 60f)));
            ConfigBotFallHoldSeconds = Config.Bind("8. Trauma 2.0 (Queda)", "Bot Fall Hold Seconds", 15f,
                new ConfigDescription("Tempo MÍNIMO que um bot com linha Cair fica no chão SEM combater antes de a IA poder levantar (ao levantar, é re-derrubado enquanto a condição durar). Separado dos timers humanos.",
                    new AcceptableValueRange<float>(5f, 120f)));

            // Configs Trauma 2.0 — Braços (spec 005 §3). Seção 9 — PA-02-02: a 8 é a Queda do 004.
            // Timers lidos por .Value a cada uso (sem cache); efetivo do Z2+Q2 = min dos três (warn 1x).
            ConfigArmsAdsCancelZ2Seconds = Config.Bind("9. Trauma 2.0 (Braços)", "ADS Cancel Seconds (Zeroed x2)", 4f,
                new ConfigDescription("Segundos de mira sustentada com 2 braços ZERADOS até o cancelamento do ADS. Soltar a mira reseta o timer.",
                    new AcceptableValueRange<float>(1f, 10f)));
            ConfigArmsAdsCancelQ2Seconds = Config.Bind("9. Trauma 2.0 (Braços)", "ADS Cancel Seconds (Fractured x2)", 3f,
                new ConfigDescription("Segundos com 2 braços FRATURADOS até o cancelamento (fratura pior que zerado por design — decisão 3).",
                    new AcceptableValueRange<float>(1f, 10f)));
            ConfigArmsAdsCancelZ2Q2Seconds = Config.Bind("9. Trauma 2.0 (Braços)", "ADS Cancel Seconds (Zeroed + Fractured x2)", 2f,
                new ConfigDescription("Segundos com 2 braços zerados E 2 fraturados. Efetivo = min dos três timers — a linha mais severa nunca fica mais lenta que as outras (warn no log, 1x).",
                    new AcceptableValueRange<float>(1f, 10f)));
            ConfigArmsReAdsLockoutSeconds = Config.Bind("9. Trauma 2.0 (Braços)", "Re-ADS Lockout Seconds", 1.5f,
                new ConfigDescription("Bloqueio de re-mirar após o cancelamento (persiste à troca de arma). Tentativa durante o bloqueio dispara voz de dor (1 por janela). Faixa fixada pela decisão 17 (1–1,5 s).",
                    new AcceptableValueRange<float>(1f, 1.5f)));

            // Configs Trauma 2.0 — Estômago (spec 006 §3). Sliders INDEPENDENTES entre si — sem clamp (diferente
            // do min(N2,N1) do 003, que protege invariante de severidade; aqui não há invariante — inverter é
            // permitido, premissa p/ o item 011). Lidos por .Value a cada roll (sem cache).
            ConfigStomachCrouchChancePercent = Config.Bind("10. Trauma 2.0 (Estômago)", "Stomach Crouch Chance Percent", 75f,
                new ConfigDescription("Chance (%) de agachar involuntário ao ZERAR o estômago SEM analgésico ativo. Rolada 1× por zerada " +
                    "(curar e zerar de novo rola de novo; estômago que permanece zerado não re-rola). 0 = nunca agacha (rolls seguem logados); 100 = sempre.",
                    new AcceptableValueRange<float>(0f, 100f)));
            ConfigStomachCrouchChancePkPercent = Config.Bind("10. Trauma 2.0 (Estômago)", "Stomach Crouch Chance Under Painkiller Percent", 25f,
                new ConfigDescription("Chance (%) com analgésico ativo NO INSTANTE da zerada (valor congelado nessa hora — tomar/expirar analgésico " +
                    "depois não muda nada até a próxima zerada). Independente do slider sem analgésico — sem trava entre eles; inverter é permitido.",
                    new AcceptableValueRange<float>(0f, 100f)));

            // Configs Trauma 2.0 — Desmaio (spec 007 §3). As probabilidades de roll (50%/50%/25%) são
            // constantes fixas no código (TraumaBlackoutTrigger) — só os 4 números abaixo são configuráveis.
            ConfigBlackoutChestPercent = Config.Bind("11. Trauma 2.0 (Desmaio)", "Chest Faint Percent Threshold", 50f,
                new ConfigDescription("% da vida ATUAL do tórax (pré-tiro) que um hit precisa remover para rolar desmaio (p=50%; imune sob analgésico — decisão 9). Precisa TAMBÉM atingir o piso absoluto abaixo (decisão 15).",
                    new AcceptableValueRange<float>(0f, 100f)));
            ConfigBlackoutHeadPercent = Config.Bind("11. Trauma 2.0 (Desmaio)", "Head Faint Percent Threshold", 25f,
                new ConfigDescription("% da vida ATUAL da cabeça (pré-tiro) que um hit precisa remover para rolar desmaio (p=50% sem analgésico, p=25% sob analgésico — cabeça NÃO fica imune). Precisa TAMBÉM atingir o piso absoluto abaixo.",
                    new AcceptableValueRange<float>(0f, 100f)));
            ConfigBlackoutChestAbsoluteFloor = Config.Bind("11. Trauma 2.0 (Desmaio)", "Chest Faint Absolute Damage Floor", 25f,
                new ConfigDescription("Piso de segurança (decisão 15): dano ABSOLUTO mínimo no hit do tórax, além do percentual acima — evita desmaio por hit percentualmente grande mas fisicamente insignificante (ex.: 5 de dano em tórax com 8 de vida = 62% mas só 5 de dano).",
                    new AcceptableValueRange<float>(0f, 100f)));
            ConfigBlackoutHeadAbsoluteFloor = Config.Bind("11. Trauma 2.0 (Desmaio)", "Head Faint Absolute Damage Floor", 10f,
                new ConfigDescription("Piso de segurança (decisão 15): dano ABSOLUTO mínimo no hit da cabeça, além do percentual acima.",
                    new AcceptableValueRange<float>(0f, 100f)));

            // Configs Item 038 — Painel Médico do Aliado integrado no Inventário
            ConfigAllyInventoryPanelEnabled = Config.Bind("13. Sangramento e Torniquete (Item 036)", "Painel Médico do Aliado no Inventário (Item 038)", true,
                "Ao examinar um aliado, abre o Inventário do médico com ECG, saúde do aliado e remoção de torniquete por clique direito na coluna direita. Desligado = HUD flutuante clássico.");

            ConfigMedkitLootConversionEnabled = Config.Bind("13. Sangramento e Torniquete (Item 036)", "Converter Medkits Looteados em Containers (Item 040)", true,
                "Quando um jogador humano looteia um medkit original (IFAK/AFAK/CAR/Salewa/Grizzly) em raid, converte instantaneamente no respectivo Medkit-Container preservando Found in Raid. Bots não são afetados.");

            // Ajuste fino da Bolsa de Sangue (Item 040) — zerados por padrão pois o encaixe calibrado já vem embutido como base
            ConfigBloodBagPosX = Config.Bind("14. Bolsa de Sangue (Item 040)", "Ajuste Posicao X", 0f, new ConfigDescription("Ajuste fino local X em cima do padrão calibrado", new AcceptableValueRange<float>(-0.3f, 0.3f)));
            ConfigBloodBagPosY = Config.Bind("14. Bolsa de Sangue (Item 040)", "Ajuste Posicao Y", 0f, new ConfigDescription("Ajuste fino local Y em cima do padrão calibrado", new AcceptableValueRange<float>(-0.3f, 0.3f)));
            ConfigBloodBagPosZ = Config.Bind("14. Bolsa de Sangue (Item 040)", "Ajuste Posicao Z", 0f, new ConfigDescription("Ajuste fino local Z em cima do padrão calibrado", new AcceptableValueRange<float>(-0.3f, 0.3f)));
            ConfigBloodBagRotX = Config.Bind("14. Bolsa de Sangue (Item 040)", "Ajuste Rotacao X", 0f, new ConfigDescription("Ajuste fino de rotação X (graus) em cima do padrão calibrado", new AcceptableValueRange<float>(-180f, 180f)));
            ConfigBloodBagRotY = Config.Bind("14. Bolsa de Sangue (Item 040)", "Ajuste Rotacao Y", 0f, new ConfigDescription("Ajuste fino de rotação Y (graus) em cima do padrão calibrado", new AcceptableValueRange<float>(-180f, 180f)));
            ConfigBloodBagRotZ = Config.Bind("14. Bolsa de Sangue (Item 040)", "Ajuste Rotacao Z", 0f, new ConfigDescription("Ajuste fino de rotação Z (graus) em cima do padrão calibrado", new AcceptableValueRange<float>(-180f, 180f)));
            ConfigBloodBagScale = Config.Bind("14. Bolsa de Sangue (Item 040)", "Ajuste Escala", 1f, new ConfigDescription("Multiplicador fino de escala em cima do padrão calibrado", new AcceptableValueRange<float>(0.2f, 2.5f)));

            // Configs Item 036 — Sangramento Realista e Ciclo do Torniquete (True Bypass completo)
            ConfigRealisticBleedingEnabled = Config.Bind("13. Sangramento e Torniquete (Item 036)", "Ativar Sistema de Sangramento e Torniquete (True Bypass)", true,
                "Liga/desliga TODO o novo sistema de sangramento pesado e torniquete reutilizável. Desligado = True Bypass 100% vanilla (zero efeitos parciais).");
            ConfigTourniquetSafeSeconds = Config.Bind("13. Sangramento e Torniquete (Item 036)", "Janela Segura do Torniquete (s)", 180f,
                new ConfigDescription("Tempo em segundos antes de iniciar a isquemia/necrose e o risco de intoxicação por reperfusão ao remover.",
                    new AcceptableValueRange<float>(30f, 600f)));
            ConfigTourniquetIschemiaInterval = Config.Bind("13. Sangramento e Torniquete (Item 036)", "Intervalo de Dano de Isquemia (s)", 20f,
                new ConfigDescription("Segundos entre cada tick de dano gradual de isquemia após a janela segura.",
                    new AcceptableValueRange<float>(5f, 60f)));
            ConfigTourniquetIschemiaDamage = Config.Bind("13. Sangramento e Torniquete (Item 036)", "Dano por Tick de Isquemia (HP)", 5f,
                new ConfigDescription("HP perdido no membro garroteado a cada tick após a janela segura (ao atingir 0 HP = necrose, cirurgia bloqueada).",
                    new AcceptableValueRange<float>(1f, 20f)));
            ConfigTourniquetQuickSlotMode = Config.Bind("13. Sangramento e Torniquete (Item 036)", "Modo do Atalho do Torniquete (4-0)", ETourniquetQuickSlotMode.SmartTap,
                "SmartTap: pressionar e soltar aplica em sangramento descoberto ou remove o torniquete ativo (pede 2x rápido se só tiver 1 torniquete não tratado com 2º sangramento ativo). HoldToRemove: exige segurar a tecla.");
            ConfigTourniquetHoldRemoveSeconds = Config.Bind("13. Sangramento e Torniquete (Item 036)", "Tempo Segurando Atalho 4-0 para Remover (s)", 3f,
                new ConfigDescription("Segundos segurando a tecla de QuickSlot (4-0) para remover no modo HoldToRemove.",
                    new AcceptableValueRange<float>(1f, 5f)));
            ConfigSurgeryNoTourniquetBleedMult = Config.Bind("13. Sangramento e Torniquete (Item 036)", "Multiplicador de Sangramento em Cirurgia sem Torniquete", 2f,
                new ConfigDescription("Aceleração da perda de sangue ao operar braço/perna com sangramento pesado sem torniquete aplicado.",
                    new AcceptableValueRange<float>(1f, 4f)));
            ConfigTourniquetPainVoiceEnabled = Config.Bind("13. Sangramento e Torniquete (Item 036)", "Som de Dor ao Aplicar Torniquete", true,
                "Emite fala de dor (HurtHeavy) quando um torniquete é aplicado em um membro.");
            ConfigSurgeryCriticalMode = Config.Bind("13. Sangramento e Torniquete (Item 036)", "Modo na Fase Crítica da Cirurgia (Fase B)", ESurgeryCriticalMode.PingPong,
                "PingPong: vai-e-vem suave das mãos/pinça sem distorcer áudio. SlowMotion: câmera lenta clássica.");
            ConfigSurgerySpeedMultiplier = Config.Bind("13. Sangramento e Torniquete (Item 036)", "Velocidade na Janela Lenta da Cirurgia (Fase B)", 0.10f,
                new ConfigDescription("Multiplicador de velocidade APENAS no modo SlowMotion (0.10 = 10x mais lenta).",
                    new AcceptableValueRange<float>(0.05f, 1.0f)));
            ConfigSurgerySlowDelaySeconds = Config.Bind("13. Sangramento e Torniquete (Item 036)", "Atraso até Fase Crítica CMS (s)", 5.5f,
                new ConfigDescription("Segundos desde o início do CMS antes de iniciar a fase crítica (picker_use ocorre aos ~6.05s).",
                    new AcceptableValueRange<float>(0f, 12f),
                    new ConfigurationManagerAttributes { Order = 20 }));
            ConfigSurgerySurv12DelaySeconds = Config.Bind("13. Sangramento e Torniquete (Item 036)", "Atraso até Fase Crítica Surv12 (s)", 9.35f,
                new ConfigDescription("Segundos desde o início do Surv12 antes de iniciar a fase crítica (picker_use ocorre aos ~9.91s).",
                    new AcceptableValueRange<float>(0f, 16f),
                    new ConfigurationManagerAttributes { Order = 19 }));
            var migratedDelay55s = Config.Bind("13. Sangramento e Torniquete (Item 036)", "_MigratedSurgeryDelay55s", false,
                new ConfigDescription("Flag interna de migração única do atraso padrão de cirurgia (3s/4s/5s -> 5.5s).",
                    null,
                    new ConfigurationManagerAttributes { Browsable = false, HideDefaultButton = true, Order = -999 }));
            if (!migratedDelay55s.Value)
            {
                migratedDelay55s.Value = true;
                if (Mathf.Approximately(ConfigSurgerySlowDelaySeconds.Value, 3f)
                    || Mathf.Approximately(ConfigSurgerySlowDelaySeconds.Value, 4f)
                    || Mathf.Approximately(ConfigSurgerySlowDelaySeconds.Value, 5f))
                {
                    ConfigSurgerySlowDelaySeconds.Value = 5.5f;
                }
            }
            ConfigSurgerySlowWindowSeconds = Config.Bind("13. Sangramento e Torniquete (Item 036)", "Duração Real da Janela Lenta na Cirurgia (s)", 3f,
                new ConfigDescription("Segundos em tempo real permanecendo na velocidade lenta (modo SlowMotion).",
                    new AcceptableValueRange<float>(0.5f, 10f)));
            ConfigSurgerySlowAudioVolume = Config.Bind("13. Sangramento e Torniquete (Item 036)", "Volume do Áudio na Janela Lenta da Cirurgia (Fase B)", 0.50f,
                new ConfigDescription("Fator de volume do áudio da cirurgia durante o modo SlowMotion (0.50 = 50%).",
                    new AcceptableValueRange<float>(0.05f, 1.0f)));
            ConfigSurgeryPingPongCycles = Config.Bind("13. Sangramento e Torniquete (Item 036)", "Ciclos de Vai-e-Vem na Cirurgia (PingPong)", 2,
                new ConfigDescription("Quantidade de idas e voltas das mãos/pinça na janela crítica (cada ciclo = ida + volta).",
                    new AcceptableValueRange<int>(1, 4)));
            ConfigSurgeryPingPongHalfSeconds = Config.Bind("13. Sangramento e Torniquete (Item 036)", "Duração de Cada Perna do Vai-e-Vem (s)", 0.70f,
                new ConfigDescription("Tempo real indo para frente e depois voltando na micro-faixa da pinça (ex.: 0.70s x 2 = 1.40s por ciclo).",
                    new AcceptableValueRange<float>(0.25f, 1.50f)));
            ConfigSurgeryPingPongSpeed = Config.Bind("13. Sangramento e Torniquete (Item 036)", "Velocidade do Vai-e-Vem (PingPong)", 0.90f,
                new ConfigDescription("Velocidade absoluta (+v na ida, -v na volta) durante o vai-e-vem.",
                    new AcceptableValueRange<float>(0.30f, 1.50f)));
            ConfigSurgeryPainVoiceEnabled = Config.Bind("13. Sangramento e Torniquete (Item 036)", "Gritos de Agonia na Cirurgia (Fase B)", true,
                "Emite grito de agonia (OnAgony) durante a fase de extração do projétil na auto-cirurgia.");
            ConfigSurgeryPainVoiceRespectPainkiller = Config.Bind("13. Sangramento e Torniquete (Item 036)", "Analgésico Suprime Gritos na Cirurgia (Fase B)", true,
                "Se ativo, analgésicos suprimem os gritos de agonia durante a cirurgia.");
            ConfigMedkitSwapPrefabEnabled = Config.Bind("13. Sangramento e Torniquete (Item 036)", "Medkit Troca Prefab/Animação em Sangramento Pesado (Fase C)", true,
                "Ao tratar sangramento pesado com Medkit (IFAK/Salewa/AFAK/Grizzly), exibe animação composta de hemostático (CALOK-B + bandagem), sem aplicar torniquete.");
            ConfigMedkitSemanticVariantsEnabled = Config.Bind("13. Sangramento e Torniquete (Item 036)", "Animação Semântica nos Medkits (Seringa/Bandagem/Blister)", true,
                "Escolhe automaticamente a variante de animação do medkit (Salewa/IFAK/Car/Grizzly) conforme o ferimento: bandagem em sangramentos/fratura, blister no Car em dor/cabeça/estômago e seringa em cura de HP.");
            ConfigHemostaticSpeedMultiplier = Config.Bind("13. Sangramento e Torniquete (Item 036)", "Velocidade da Seringa Hemostática (Fase C/D)", 1.0f,
                new ConfigDescription("Multiplicador de velocidade da etapa inicial da seringa CALOK-B (1.0 = tempo normal vanilla ~3s; depois troca visualmente para bandagem).",
                    new AcceptableValueRange<float>(0.40f, 1.25f)));
            ConfigHemostaticBandageSeconds = Config.Bind("13. Sangramento e Torniquete (Item 036)", "Duração da Bandagem Pós-Hemostático (s)", 3.0f,
                new ConfigDescription("Duração da etapa visual de bandagem chamada após o término da seringa do hemostático/medkit.",
                    new AcceptableValueRange<float>(1.5f, 6.0f)));
            ConfigHemostaticPainVoiceEnabled = Config.Bind("13. Sangramento e Torniquete (Item 036)", "Grito de Dor no Hemostático (Fase C)", true,
                "Emite grito de agonia (OnAgony) durante a etapa de bandagem/preenchimento pós-hemostático.");

            ConfigRealisticBleedingEnabled.SettingChanged += (_, __) =>
            {
                if (!IsRealisticBleedingActive)
                {
                    TourniquetManager.ClearAllAndRestoreIcons();
                    RealisticBleedingInput.Reset();
                    SurgeryImmersionDriver.Reset();
                    HemostaticImmersionDriver.Reset();
                }
            };

            // ref: item 028 — bot acorda desorientado. Valores lidos UMA vez em TraumaBotDaze.Begin: mudanças valem no PRÓXIMO despertar.
            ConfigBotDazeEnabled = Config.Bind("13. Bots (Desmaio)", "Bot Daze Enabled", true,
                "Liga a desorientação de bots ao acordar do desmaio: ficam sem reagir e depois atiram com mira péssima que melhora aos poucos. Desligado = o bot acorda ativo, como antes. Vale a partir do próximo despertar.");
            ConfigBotDazeIntensity = Config.Bind("13. Bots (Desmaio)", "Bot Daze Intensity", 1f,
                new ConfigDescription("Multiplicador de intensidade para bots. Escala a duração das duas fases; abaixo de 1 também suaviza a penalidade de mira inicial, acima de 1 só alonga as durações. 0 desliga o efeito.",
                    new AcceptableValueRange<float>(0f, 2f)));
            ConfigBotDazeIdleMin = Config.Bind("13. Bots (Desmaio)", "Bot Daze Idle Min Seconds", 2f,
                new ConfigDescription("Tempo MÍNIMO (segundos) em que o bot acorda desorientado: não atira, não mira e cambaleia. Sorteado entre mínimo e máximo a cada despertar.",
                    new AcceptableValueRange<float>(0.5f, 15f)));
            ConfigBotDazeIdleMax = Config.Bind("13. Bots (Desmaio)", "Bot Daze Idle Max Seconds", 4f,
                new ConfigDescription("Tempo MÁXIMO (segundos) da fase desorientada. Se for menor que o mínimo, os dois são trocados.",
                    new AcceptableValueRange<float>(0.5f, 15f)));
            ConfigBotDazeRecMin = Config.Bind("13. Bots (Desmaio)", "Bot Daze Recovery Min Seconds", 10f,
                new ConfigDescription("Tempo MÍNIMO (segundos) da recuperação: o bot já atira, mas com precisão péssima que melhora até o normal.",
                    new AcceptableValueRange<float>(1f, 60f)));
            ConfigBotDazeRecMax = Config.Bind("13. Bots (Desmaio)", "Bot Daze Recovery Max Seconds", 15f,
                new ConfigDescription("Tempo MÁXIMO (segundos) da recuperação. Se for menor que o mínimo, os dois são trocados.",
                    new AcceptableValueRange<float>(1f, 60f)));
            ConfigBotDazeStaggerPercent = Config.Bind("13. Bots (Desmaio)", "Bot Daze Stagger Speed Percent", 30f,
                new ConfigDescription("Velocidade máxima do bot na fase desorientada, em % da velocidade normal. Cambaleio = essa velocidade + paradas curtas aleatórias.",
                    new AcceptableValueRange<float>(10f, 100f)));

            // ref: itens 029/030 — concussão visual própria (protótipo). Valores PROVISÓRIOS para teste (decisão do usuário, 2026-11-11).
            // Ao vivo (cache por SettingChanged): intensidade, camadas visuais, qualidade, ADS. Na entrada/saída: duração e rampas.
            // Apply Point: na próxima vez que o efeito liga. Configs antigas de fotos (029) ficam órfãs no .cfg e são ignoradas.
            ConfigConcussionIntensity = ConcussionInternalConfig.File.Bind("14. Concussão (Protótipo)", "Intensity", 0.5f,
                new ConfigDescription("Intensidade geral do efeito. 0 = nenhuma alteração visível.",
                    new AcceptableValueRange<float>(0f, 1f)));
            ConfigConcussionDoubleVisionEnabled = ConcussionInternalConfig.File.Bind("14. Concussão (Protótipo)", "Double Vision Enabled", true,
                "Liga a visão dupla (a imagem aparece duplicada e oscilando).");
            ConfigConcussionDoubleVisionDistance = ConcussionInternalConfig.File.Bind("14. Concussão (Protótipo)", "Double Vision Distance", 0.5f,
                new ConfigDescription("Distância entre as duas imagens. 0 = sem duplicação.",
                    new AcceptableValueRange<float>(0f, 1f)));
            ConfigConcussionOscillationSpeed = ConcussionInternalConfig.File.Bind("14. Concussão (Protótipo)", "Oscillation Speed", 0.5f,
                new ConfigDescription("Velocidade da oscilação da visão dupla e da ondulação (0 = 0,2 ciclo por segundo; 1 = 2 ciclos por segundo, o limite de conforto).",
                    new AcceptableValueRange<float>(0f, 1f)));
            ConfigConcussionEdgeZoom = ConcussionInternalConfig.File.Bind("14. Concussão (Protótipo)", "Edge Zoom Enabled", true,
                "Amplia a imagem o suficiente para nunca aparecer borda ou área vazia. Desligado = só para comparação.");
            ConfigConcussionWave = ConcussionInternalConfig.File.Bind("14. Concussão (Protótipo)", "Wave Strength", 0.4f,
                new ConfigDescription("Intensidade da ondulação da imagem (efeito de tontura). 0 = sem ondulação.",
                    new AcceptableValueRange<float>(0f, 1f)));
            ConfigConcussionVignette = ConcussionInternalConfig.File.Bind("14. Concussão (Protótipo)", "Vignette Strength", 0.5f,
                new ConfigDescription("Escurecimento das bordas da tela. 0 = sem vinheta.",
                    new AcceptableValueRange<float>(0f, 1f)));
            ConfigConcussionDesaturation = ConcussionInternalConfig.File.Bind("14. Concussão (Protótipo)", "Desaturation Strength", 0.4f,
                new ConfigDescription("Perda de cor da imagem. 0 = cor normal.",
                    new AcceptableValueRange<float>(0f, 1f)));
            ConfigConcussionChromatic = ConcussionInternalConfig.File.Bind("14. Concussão (Protótipo)", "Chromatic Strength", 0.3f,
                new ConfigDescription("Leve separação das cores, mais forte nas bordas. 0 = sem separação.",
                    new AcceptableValueRange<float>(0f, 1f)));
            ConfigConcussionSwayEnabled = ConcussionInternalConfig.File.Bind("14. Concussão (Protótipo)", "Camera Sway Enabled", true,
                "Liga o balanço de câmera nos três eixos (a arma não acompanha).");
            ConfigConcussionSwayPitch = ConcussionInternalConfig.File.Bind("14. Concussão (Protótipo)", "Sway Pitch Degrees", 4f,
                new ConfigDescription("Amplitude máxima do balanço de cima para baixo, em graus (na intensidade 1). 0 = eixo parado.",
                    new AcceptableValueRange<float>(0f, 20f)));
            ConfigConcussionSwayYaw = ConcussionInternalConfig.File.Bind("14. Concussão (Protótipo)", "Sway Yaw Degrees", 5f,
                new ConfigDescription("Amplitude máxima do balanço para os lados, em graus (na intensidade 1). 0 = eixo parado.",
                    new AcceptableValueRange<float>(0f, 20f)));
            ConfigConcussionSwayRoll = ConcussionInternalConfig.File.Bind("14. Concussão (Protótipo)", "Sway Roll Degrees", 8f,
                new ConfigDescription("Amplitude máxima da inclinação lateral da câmera, em graus (na intensidade 1). 0 = eixo parado.",
                    new AcceptableValueRange<float>(0f, 20f)));
            ConfigConcussionRampIn = ConcussionInternalConfig.File.Bind("14. Concussão (Protótipo)", "Ramp In Seconds", 0.5f,
                new ConfigDescription("Tempo para o efeito chegar à intensidade total. 0 = entra na hora. Vale na próxima vez que o efeito ligar.",
                    new AcceptableValueRange<float>(0f, 5f)));
            ConfigConcussionQuality = ConcussionInternalConfig.File.Bind("14. Concussão (Protótipo)", "Quality", EConcussionQuality.High,
                new ConfigDescription("Qualidade do efeito. Baixa usa menos leituras da imagem por pixel (mais leve, menos suave).",
                    null, advanced));
            ConfigConcussionRenderPath = ConcussionInternalConfig.File.Bind("14. Concussão (Protótipo)", "Render Path", ERenderPath.Auto,
                new ConfigDescription("Por onde o efeito é desenhado. Auto = como um efeito de imagem da câmera (o mesmo jeito do efeito de pálpebras do jogo, que lida certo com FSR/DLSS) quando há FSR/DLSS, e CommandBuffer sem upscaler. Ferramenta de teste: ImageEffect ou CommandBuffer forçam um dos dois. Vale ao reiniciar o efeito.",
                    null, advanced));
            ConfigConcussionImageFlip = ConcussionInternalConfig.File.Bind("14. Concussão (Protótipo)", "Flip Vertical (Image Effect)", true,
                new ConfigDescription("Ferramenta de teste do caminho 'ImageEffect': inverte verticalmente o efeito se a imagem aparecer de cabeça para baixo.",
                    null, advanced));
            ConfigConcussionSource = ConcussionInternalConfig.File.Bind("14. Concussão (Protótipo)", "Capture Source", ECaptureSource.Auto,
                new ConfigDescription("De onde o efeito lê a imagem. Auto = a imagem FINAL da tela quando há FSR/DLSS (corrige o efeito aparecer só num retângulo reduzido) e a imagem atual da câmera sem upscaler. Ferramenta de teste: se o efeito sumir ou ficar errado, tente CurrentActive ou CameraTarget. Vale ao reiniciar o efeito.",
                    null, advanced));
            ConfigConcussionApplyPoint = ConcussionInternalConfig.File.Bind("14. Concussão (Protótipo)", "Apply Point", ECapturePoint.AfterImageEffects,
                new ConfigDescription("Em que ponto da renderização o efeito é aplicado. \"Depois\" é o que funciona no jogo (o \"Antes\" é descartado pelo pipeline do EFT). Vale na próxima vez que o efeito for ligado.",
                    null, advanced));
            ConfigConcussionPauseOnRenderChange = ConcussionInternalConfig.File.Bind("14. Concussão (Protótipo)", "Pause On Render Change", true,
                new ConfigDescription("Guarda de segurança: suspende por 0,4 s a camada visual ao entrar/sair da mira com LUNETA (óptica) ou quando a resolução/alvo de renderização muda (ex.: mods de resolução dinâmica com DLSS/FSR), para evitar piscadas pretas. Mira de ponto vermelho e de ferro não interrompem o efeito. O balanço de câmera continua.",
                    null, advanced));
            ConfigConcussionDisableWithUpscaler = ConcussionInternalConfig.File.Bind("14. Concussão (Protótipo)", "Disable With Upscaler", false,
                new ConfigDescription("Desliga só a camada visual (o balanço de câmera continua) quando DLSS ou FSR estão ligados. Use se notar piscadas ou rastros com upscaler.",
                    null, advanced));
            ConfigBlinkEnabled = ConcussionInternalConfig.File.Bind("14. Concussão (Protótipo)", "Blink Enabled", true,
                "Piscada bem rápida (as pálpebras do jogo, as mesmas do desmaio) no início da concussão por impacto: explosão, pancada na cabeça e queda. Nunca na flashbang. Desligado = sem piscada.");
            ConfigBlinkCloseSeconds = ConcussionInternalConfig.File.Bind("14. Concussão (Protótipo)", "Blink Close Seconds", 0.07f,
                new ConfigDescription("Quanto tempo as pálpebras levam para fechar na piscada (segundos).", new AcceptableValueRange<float>(0.03f, 0.3f)));
            ConfigBlinkOpenSeconds = ConcussionInternalConfig.File.Bind("14. Concussão (Protótipo)", "Blink Open Seconds", 0.2f,
                new ConfigDescription("Quanto tempo as pálpebras levam para abrir na piscada (segundos); ao abrir a visão já está com o efeito de concussão.", new AcceptableValueRange<float>(0.05f, 0.6f)));
            ConfigBlinkMinStrength = ConcussionInternalConfig.File.Bind("14. Concussão (Protótipo)", "Blink Min Strength", 0.3f,
                new ConfigDescription("Força mínima da concussão (0 a 1) para piscar. Concussões mais fracas não piscam. Pausa fixa de 3 s entre piscadas.", new AcceptableValueRange<float>(0f, 1f)));
            ConfigConcussionFullViewport = ConcussionInternalConfig.File.Bind("14. Concussão (Protótipo)", "Full Viewport", true,
                new ConfigDescription("Ferramenta de teste: desenha o efeito na tela inteira em vez de no retângulo real da câmera. Com FSR/DLSS o padrão (desligado) segue o retângulo da câmera; ligue só se a imagem ficar menor que a tela. Vale ao reiniciar o efeito.",
                    null, advanced));
            ConfigConcussionFlipVertical = ConcussionInternalConfig.File.Bind("14. Concussão (Protótipo)", "Flip Vertical", true,
                new ConfigDescription("Ferramenta de teste: inverte verticalmente o efeito se a imagem aparecer de cabeça para baixo. Vale ao vivo.",
                    null, advanced));
            ConcussionVisualCfg.Init(ConcussionInternalConfig.File); // cache dos valores visuais + inscrição ÚNICA no SettingChanged do ConfigFile
            ConcussionTriggerCfg.Init(ConcussionInternalConfig.File); // item 033 — seção 17 (gatilhos) + cache
            ConcussionMoveCfg.Init(Config); // v1.21.1: o cambaleio (seção 16) volta ao F12 para o usuário achar a frequência boa e depois fixar // item 032 — seção 16 (movimento da concussão) + cache
            ConcussionLids.Init(Config); // v1.23.0 — seção 20 (meia pálpebra na concussão) no F12
            ImpactReactionCfg.Init(Config); // item 035 — seção 19 (reação direcional ao impacto) no F12 + cache
            ConcussionEffortCfg.Init(ConcussionInternalConfig.File); // item 034 — seção 18 (esforço, sub-concussão, acúmulo) + cache
            ConcussionAudioCfg.Init(ConcussionInternalConfig.File); // item 031 — seção 15 (áudio) + cache (HeadsetReduction é lido pelo medidor)
            ConcussionPrototype.Init(); // resolve o campo da cabeça (try/catch)

            // Configs Debug (F12)
            ConfigDebugMedicLogs =Config.Bind("12. Debug (Dev)", "Debug Medic Logs", false, "Ativa logs detalhados de ações médicas, pacotes de cura e redirecionamentos no console.");
            ConfigDebugPhysicsLogs = Config.Bind("12. Debug (Dev)", "Debug Physics Logs", false, "Ativa logs detalhados de física, recálculo de limites de velocidade e sprint no console.");

            // ref: CR-02 — o reparo de encoding (CR-01-06) corrigiu a KEY
            // 'Sistema de Braços' (era mojibake); BepInEx casa por bytes, então o
            // valor salvo do usuário virou órfão. Migração one-time do valor antigo.
            MigrateOrphanedConfigKeys();

            // Feature de debug: invisibilidade para bots (host-only) + ferramentas de sangramento (solo)
            DebugBotInvisibility.Init(Config);
            DebugBleedingTools.Init(Config);

            // Carregador de imagens (Band-Aid)
            string pluginPath = System.IO.Path.GetDirectoryName(Info.Location);
            PluginDir = pluginPath; // item 030: pasta onde fica icm_concussion.bundle
            ImageLoader.Init(pluginPath);

            // Componentes no GameObject do PRÓPRIO plugin (BepInEx manager): o boot do EFT destrói
            // GameObjects órfãos criados durante o chainloader (achado da Sessão 2, diagnóstico do
            // prompt F) — o manager do BepInEx sobrevive à sessão inteira. DontDestroyOnLoad NÃO
            // protege de destruição explícita.
            gameObject.AddComponent<BandAidUI>();
            gameObject.AddComponent<BandAidController>();
            gameObject.AddComponent<TraumaEngine>(); // motor Trauma 2.0 (spec 002) — inerte até OnRaidStarted()
            gameObject.AddComponent<TraumaLegsConsumer>(); // consumidor de pernas (spec 003) — efeitos gateados pelo toggle
            gameObject.AddComponent<TraumaFallCycleConsumer>(); // ciclo de queda (spec 004) — DEPOIS do TraumaEngine (ordem do 003)
            gameObject.AddComponent<TraumaArmsConsumer>(); // consumidor de braços (spec 005) — DEPOIS do TraumaEngine (replay vazio inofensivo — padrão 003)
            gameObject.AddComponent<TraumaStomachConsumer>(); // consumidor de estômago (spec 006) — DEPOIS do TraumaEngine (ordem do 003; replay vazio inofensivo)
            // ref: item 019 — falas de dor: assinante puro do barramento, sem componente próprio (não tem
            // estado por frame nem lifecycle de raid — o único dict é o anti-spam, já limpo por
            // TraumaVoice.Clear() no sweep de raid-end do 004). DEPOIS dos consumidores: a ordem de
            // assinatura não importa aqui porque a fala não interage com efeito de gameplay.
            TraumaPainVoice.Subscribe();
            TraumaBotFall.RegisterLayer(); // camada BigBrain do hold de bot — gateada por Chainloader ("xyz.drakia.bigbrain")

            // Setup reflection para TrueTrauma
            TraumaState.PlayerField = typeof(EFT.MovementContext).GetField("_player", BindingFlags.NonPublic | BindingFlags.Instance);
            try { TraumaState.PlayerRef = AccessTools.FieldRefAccess<EFT.MovementContext, EFT.Player>("_player"); }
            catch (Exception ex) { TraumaState.PlayerRef = null; ModLogger.LogWarning($"FieldRef _player indisponível, usando reflexão: {ex.Message}"); }

            // ref: CR-01-14 — PatchAll único aborta TODAS as classes ainda não
            // processadas se um TargetMethod falhar (ordem de GetTypes() é
            // não-determinística). Processar POR CLASSE isola falhas e loga qual
            // patch quebrou, sem derrubar o resto do Awake.
            _harmony = new Harmony("com.trl.immersivecombatmedicine");
            // ref: CR-02 — GetTypesFromAssembly tolera ReflectionTypeLoadException
            // (tipos não-carregáveis, ex.: Fika ausente) devolvendo os que carregaram.
            foreach (var patchType in AccessTools.GetTypesFromAssembly(Assembly.GetExecutingAssembly()))
            {
                try
                {
                    var patched = _harmony.CreateClassProcessor(patchType).Patch(); // no-op sem [HarmonyPatch]
                    ConcussionPresentation.Register(patchType.Name, patched != null ? patched.Count : 0); // item 033: "flag de sanidade" da supressão nativa
                }
                catch (Exception ex)
                {
                    ModLogger.LogError($"[Patch] Falha ao aplicar {patchType.Name}: {ex.Message}");
                }
            }

            // Patch manual de limpeza de raid
            try
            {
                var onGameStarted = typeof(EFT.GameWorld).GetMethod(nameof(EFT.GameWorld.OnGameStarted));
                if (onGameStarted != null)
                {
                    _harmony.Patch(onGameStarted, prefix: new HarmonyMethod(typeof(TRLImmersiveCombatMedicinePlugin), nameof(OnRaidStartCleanup)));
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Erro ao registrar patch OnGameStarted: {ex.Message}");
            }

            // Fika packet registration
            try
            {
                if (BepInEx.Bootstrap.Chainloader.PluginInfos.ContainsKey("com.fika.core"))
                {
                    BandAidNetworkHandler.InitFikaEvents();
                    BandAidNetworkHandler.CheckInit();
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"TrueTrauma Fika Integration Error: {ex.Message}");
            }

            // ref: item 010 (PA-01-04) — o handler morto/duplicado OnHealCheckResponseHandler(...) e
            // seu subscribe (BandAidNetworkHandler.OnHealCheckResponse += ...) foram removidos por
            // inteiro: corpo sempre vazio, nunca preenchido; o tratamento real já existe em
            // BandAidController.OnHealCheckResponseHandler (subscrito separadamente no Awake() do
            // controller). O OnDestroy() deste plugin só existia para desinscrever esse handler morto
            // — removido junto (sem substituto: este plugin não segura mais nenhuma inscrição própria).
        }

        /// <summary>
        /// Migrações one-time de keys órfãs (renomeações/remoções ao longo dos itens 003-008).
        /// OrphanedEntries é internal no BepInEx → reflection. A migração do mojibake "Sistema de
        /// Braços" (CR-02, 2026-07-12) foi removida no item 010 junto com o campo ConfigArmsEnabled —
        /// já tinha cumprido seu papel one-time em toda instalação real.
        /// </summary>
        private void MigrateOrphanedConfigKeys()
        {
            try
            {
                var orphansProp = AccessTools.Property(typeof(ConfigFile), "OrphanedEntries");
                if (!(orphansProp?.GetValue(Config) is System.Collections.IDictionary orphans)) return;

                // ref: item 008 — MIGRAÇÃO POR CÓPIA (não descarte, diferente do padrão rename-at-delivery
                // dos placeholders 003-007): "Duracao do Desmaio" era um valor ATIVO e real (ajustado ao
                // vivo por lição de UX documentada — P-2.13/P-2.15), não um placeholder inerte. Copiar o
                // valor antigo para OS DOIS campos novos reproduz o comportamento fixo anterior
                // exatamente (min==max==valorAntigo) — usuário não percebe mudança até abrir o F12.
                // PA-01-01 (review técnica 01): parse com CultureInfo.InvariantCulture — BepInEx
                // (TomlTypeConverter) sempre grava/lê floats em cultura invariante; sem isso, num
                // processo com cultura pt-BR/de-DE (ponto decimal → separador de milhar), um valor
                // legado como "47.5" seria lido como 475 → clampado a 120 pelo AcceptableValueRange,
                // migrando Min=Max=120 (o OPOSTO do objetivo). Confirmado por decompile do
                // BepInEx.dll real que nenhuma migração existente no mod hoje faz parse de float
                // (só bool, insensível a isso) — risco genuinamente novo deste item.
                object legacyDurationDef = null;
                float legacyDurationValue = 20f;
                foreach (System.Collections.DictionaryEntry entry in orphans)
                {
                    var def = entry.Key;
                    string section = AccessTools.Property(def.GetType(), "Section")?.GetValue(def) as string;
                    string key = AccessTools.Property(def.GetType(), "Key")?.GetValue(def) as string;
                    if (section == "3. Balanceamento (Trauma)" && key == "Duracao do Desmaio" &&
                        float.TryParse(entry.Value as string, System.Globalization.NumberStyles.Float,
                            System.Globalization.CultureInfo.InvariantCulture, out legacyDurationValue))
                    {
                        legacyDurationDef = def;
                        break;
                    }
                }
                if (legacyDurationDef != null)
                {
                    ConfigBlackoutDurationMin.Value = legacyDurationValue;
                    ConfigBlackoutDurationMax.Value = legacyDurationValue;
                    orphans.Remove(legacyDurationDef);
                    Config.Save();
                    ModLogger.LogWarning($"[Config] 'Duracao do Desmaio' (valor real do usuário) migrado por CÓPIA para Min E Max = {legacyDurationValue:F0}s; key antiga removida do .cfg.");
                }

                // ref: code-review 1 do 003 — RENAME-AT-DELIVERY: deletar a key órfã do placeholder
                // "Legs Effects (item 003)" SEM copiar o valor (o false de placeholder não é escolha do
                // usuário — a key nova "Legs Effects" nasce ON). Lição CR-03-01: sem o delete + Save, o
                // BepInEx re-persiste a key morta a cada boot. Repetir o padrão nos placeholders
                // 004/005/006/007 quando cada item entregar.
                object legacyLegsDef = null;
                foreach (System.Collections.DictionaryEntry entry in orphans)
                {
                    var def = entry.Key;
                    string section = AccessTools.Property(def.GetType(), "Section")?.GetValue(def) as string;
                    string key = AccessTools.Property(def.GetType(), "Key")?.GetValue(def) as string;
                    if (section == "6. Trauma 2.0 (Consumidores)" && key == "Legs Effects (item 003)")
                    {
                        legacyLegsDef = def;
                        break;
                    }
                }
                if (legacyLegsDef != null)
                {
                    orphans.Remove(legacyLegsDef);
                    Config.Save();
                    ModLogger.LogWarning("[Config] Key placeholder órfã DELETADA (rename-at-delivery, sem copiar valor): 'Legs Effects (item 003)' → 'Legs Effects'.");
                }

                // ref: spec 004 §3 — RENAME-AT-DELIVERY do placeholder do ciclo de queda: deletar a key órfã
                // "Fall Cycle (item 004)" SEM copiar o valor (a key nova "Fall Cycle" nasce ON). Mesmo padrão
                // do 003 (lição CR-03-01: sem o delete + Save, o BepInEx re-persiste a key morta a cada boot).
                object legacyFallDef = null;
                foreach (System.Collections.DictionaryEntry entry in orphans)
                {
                    var def = entry.Key;
                    string section = AccessTools.Property(def.GetType(), "Section")?.GetValue(def) as string;
                    string key = AccessTools.Property(def.GetType(), "Key")?.GetValue(def) as string;
                    if (section == "6. Trauma 2.0 (Consumidores)" && key == "Fall Cycle (item 004)")
                    {
                        legacyFallDef = def;
                        break;
                    }
                }
                if (legacyFallDef != null)
                {
                    orphans.Remove(legacyFallDef);
                    Config.Save();
                    ModLogger.LogWarning("[Config] Key placeholder órfã DELETADA (rename-at-delivery, sem copiar valor): 'Fall Cycle (item 004)' → 'Fall Cycle'.");
                }

                // ref: spec 005 §3 — RENAME-AT-DELIVERY do placeholder de braços: deletar a key órfã
                // "Arms Effects (item 005)" SEM copiar o valor (a key nova "Arms Effects" nasce ON — o false de
                // placeholder não é escolha do usuário). Mesmo padrão do 003/004 (lição CR-03-01: sem o
                // delete + Save, o BepInEx re-persiste a key morta a cada boot).
                object legacyArmsDef = null;
                foreach (System.Collections.DictionaryEntry entry in orphans)
                {
                    var def = entry.Key;
                    string section = AccessTools.Property(def.GetType(), "Section")?.GetValue(def) as string;
                    string key = AccessTools.Property(def.GetType(), "Key")?.GetValue(def) as string;
                    if (section == "6. Trauma 2.0 (Consumidores)" && key == "Arms Effects (item 005)")
                    {
                        legacyArmsDef = def;
                        break;
                    }
                }
                if (legacyArmsDef != null)
                {
                    orphans.Remove(legacyArmsDef);
                    Config.Save();
                    ModLogger.LogWarning("[Config] Key placeholder órfã DELETADA (rename-at-delivery, sem copiar valor): 'Arms Effects (item 005)' → 'Arms Effects'.");
                }

                // ref: spec 006 §3 — RENAME-AT-DELIVERY do placeholder de estômago: deletar a key órfã
                // "Stomach Effects (item 006)" SEM copiar o valor (a key nova "Stomach Effects" nasce ON — o
                // false de placeholder não é escolha do usuário). Mesmo padrão do 003/004/005 (lição CR-03-01:
                // sem o delete + Save, o BepInEx re-persiste a key morta a cada boot).
                object legacyStomachDef = null;
                foreach (System.Collections.DictionaryEntry entry in orphans)
                {
                    var def = entry.Key;
                    string section = AccessTools.Property(def.GetType(), "Section")?.GetValue(def) as string;
                    string key = AccessTools.Property(def.GetType(), "Key")?.GetValue(def) as string;
                    if (section == "6. Trauma 2.0 (Consumidores)" && key == "Stomach Effects (item 006)")
                    {
                        legacyStomachDef = def;
                        break;
                    }
                }
                if (legacyStomachDef != null)
                {
                    orphans.Remove(legacyStomachDef);
                    Config.Save();
                    ModLogger.LogWarning("[Config] Key placeholder órfã DELETADA (rename-at-delivery, sem copiar valor): 'Stomach Effects (item 006)' → 'Stomach Effects'.");
                }

                // ref: spec 007 §3 — RENAME-AT-DELIVERY do placeholder de desmaio: deletar a key órfã
                // "Blackout 2.0 (item 007)" SEM copiar o valor (a key nova "Blackout 2.0" nasce ON — o
                // false de placeholder não é escolha do usuário). Mesmo padrão do 003/004/005/006 (lição
                // CR-03-01: sem o delete + Save, o BepInEx re-persiste a key morta a cada boot).
                object legacyBlackoutDef = null;
                foreach (System.Collections.DictionaryEntry entry in orphans)
                {
                    var def = entry.Key;
                    string section = AccessTools.Property(def.GetType(), "Section")?.GetValue(def) as string;
                    string key = AccessTools.Property(def.GetType(), "Key")?.GetValue(def) as string;
                    if (section == "6. Trauma 2.0 (Consumidores)" && key == "Blackout 2.0 (item 007)")
                    {
                        legacyBlackoutDef = def;
                        break;
                    }
                }
                if (legacyBlackoutDef != null)
                {
                    orphans.Remove(legacyBlackoutDef);
                    Config.Save();
                    ModLogger.LogWarning("[Config] Key placeholder órfã DELETADA (rename-at-delivery, sem copiar valor): 'Blackout 2.0 (item 007)' → 'Blackout 2.0'.");
                }
            }
            catch (Exception ex)
            {
                ModLogger.LogWarning($"MigrateOrphanedConfigKeys: {ex.Message}");
            }
        }

        public static void OnRaidStartCleanup()
        {
            // ref: item 020 — mede ANTES de limpar: qualquer coisa viva aqui é resíduo da raid
            // anterior, e é o único ponto onde a contagem é confiável (a limpeza de fim de raid é
            // uma cascata assíncrona por consumidor, medir no meio dela daria falso positivo).
            // Sem esta linha, o teste do S1b só podia SUPOR que nada vazou.
            TraumaPurge.Audit(TraumaPurge.PhaseBefore);

            // ref: CR-01-09 — ResetAll cobre TODOS os campos (a lista manual antiga
            // esquecia IsFainted e LegPenaltyTimers → prone/wake fantasma na raid seguinte)
            TraumaState.ResetAll();
            FaintedLootGuard.Clear();
            TourniquetManager.ClearAll();
            RealisticBleedingInput.Reset();
            SurgeryImmersionDriver.Reset();
            HemostaticImmersionDriver.Reset();
            MedkitSemanticVariantDriver.Reset();
            HemostaticImmersionDriver.EnsureRaidPoolsPrewarmed();
            ConcussionShaderBundle.EnsureLoaded(); // ref: item 030 — pré-carga do bundle do shader (1× por sessão; o carregamento não cai no meio do efeito)
            ConcussionAudio.SetFaintFactor(1f); // ref: CR-01-13 — cinto-e-suspensório no início (item 031: dono único do volume; o ResetAll do áudio já rodou no TraumaState.ResetAll)
            // ref: spec 002 §2 — motor Trauma 2.0: reset idempotente + subscribe + avaliação
            // inicial estabelecedora; dispara de novo na chegada de transit (novo GameWorld)
            TraumaEngine.OnRaidStarted();
            if (IsFikaInstalled)
            {
                // ref: item 026 — ativação de tracking de novos jogadores no mecanismo de desmaio Fika
                Fika.FikaBridge.OnRaidStarted(Comfort.Common.Singleton<EFT.GameWorld>.Instance);
            }
            TraumaState.Logger.LogInfo("TRL-ImmersiveCombatMedicine: Estado limpo para nova raid.");

            // ref: item 020 — confirma que a limpeza desta entrada zerou o estado TRANSITÓRIO
            // (desmaio, cooldowns, voz, áudio). Resíduo aqui é falha do mecanismo, não da raid
            // anterior: loga como erro. O sweep estabelecedor do OnRaidStarted acima repovoa
            // records/caps/tremor de propósito quando o spawn é ferido — estado legítimo, excluído
            // desta medição (ver a nota de design 2 em TraumaPurge).
            TraumaPurge.Audit(TraumaPurge.PhaseAfter);
        }

        private static bool? _isFikaInstalled;
        private static bool IsFikaInstalled => _isFikaInstalled ??= BepInEx.Bootstrap.Chainloader.PluginInfos.ContainsKey("com.fika.core");

        private void Update()
        {
            // ref: item 029 — concussão própria: ANTES de qualquer early-return (limpeza garantida; lição PA-01-04 do 027)
            // ref: item 033 — medidor de choque ANTES de quem o lê (visual 030; esforço 034, movimento 032 e áudio 031 entram entre os dois)
            var meLocal = Comfort.Common.Singleton<EFT.GameWorld>.Instance?.MainPlayer;
            FractureBreachHistory.EnsureInitialScan(meLocal); // item 044 (PA-01-02): captura fratura de spawn mesmo se Trauma 2.0 estiver OFF
            ConcussionTriggers.Bind(meLocal); // queda: liga/relê o ApplyDamageEvent do jogador local (barato)
            ConcussionBlink.Tick(Time.time); // piscada no início da concussão (pálpebras do jogo)
            TraumaPose.TickDive(Time.time); // ref: CR-01-01 — conferência do mergulho (0,3 s depois)
            TraumaWakeConcussion.Tick(Time.time); // item 027: confirma/reaplica a concussão do despertar (antes do medidor)
            ConcussionShockMeter.Tick(Time.time, meLocal);
            ConcussionLids.Tick(Time.time, meLocal); // v1.23.0: meia pálpebra oscilante (lê o VisualLevel já atualizado)
            ConcussionEffort.Tick(Time.time, meLocal); // item 034: esforço/agravante/sub-concussão (escreve Extra no medidor; lido pelo protótipo)
            ImpactPlayerDriver.Tick(Time.time, meLocal); // item 035: reação ao impacto do jogador local (antes do cambaleio)
            ImpactBotLayer.Sweep(Time.time); // item 035: limpa reações de bots vencidas/mortas
            ConcussionMove.Tick(Time.time, meLocal); // item 032: cambaleio, sprint, tropeção, mãos e atraso da arma (também solta os bots retidos)
            ConcussionAudio.Tick(Time.time, meLocal); // item 031: zunido, abafamento, volume do mundo, distorção e eco (+ contrato do SFT)
            ConcussionPrototype.Tick(Time.time);
            TourniquetManager.Tick(Time.time, meLocal); // item 036: janela segura, isquemia e necrose
            RealisticBleedingInput.Tick(meLocal);       // item 036: segurar atalho 4-0 para remover torniquete
            SurgeryImmersionDriver.Tick(Time.time, meLocal); // item 036 Fase B: gritos de agonia e ping-pong na cirurgia
            HemostaticImmersionDriver.Tick(Time.time, meLocal); // item 036 Fase C: grito de dor no hemostático
            MedkitSemanticVariantDriver.Tick(Time.time, meLocal); // workaround bug vanilla Salewa USE TO OUT S NextLimb
            DebugBleedingTools.Tick(); // ferramentas de teste de sangramento (atalhos opcionais)

            if (IsFikaInstalled)
            {
                BandAidNetworkHandler.EnsurePacketsRegistered();
                var gw = Comfort.Common.Singleton<EFT.GameWorld>.Instance;
                if (gw != null)
                {
                    // ref: item 026 — garante subscrição ao OnPersonAdd mesmo se GameWorld surgir tardiamente (defesa N1)
                    Fika.FikaBridge.EnsureTrackingActive(gw);
                }
            }

            // Lógica unificada de Update aqui
            if (!ConfigMasterEnabled.Value || !ConfigBlackoutEnabled.Value)
            {
                TraumaState.EffectIntensity = 0f;
                ConcussionAudio.SetFaintFactor(1f); // item 031: idempotente e NÃO destrói o áudio da concussão (este ramo roda todo quadro com o desmaio desligado)

                // ref: CR-04-11 — desligar o desmaio no F12 DURANTE um desmaio deixava
                // o jogador preso em Downed (o MainLoopPatch limpa os timers sem
                // acordar, e este early-return impedia o WakeLocalPlayer de rodar).
                if (TraumaState.IsFainted)
                {
                    var gwOff = Comfort.Common.Singleton<EFT.GameWorld>.Instance;
                    if (gwOff?.MainPlayer != null)
                    {
                        // item 027: desmaio desligado no F12 = acorda NORMAL (sem concussão, decisão do usuário)
                        TraumaWakeConcussion.SuppressNext = true;
                        WakeLocalPlayer(gwOff, gwOff.MainPlayer.ProfileId, forced: true);
                        TraumaWakeConcussion.SuppressNext = false;
                    }
                }
                return;
            }

            var gameWorld = Comfort.Common.Singleton<EFT.GameWorld>.Instance;
            if (gameWorld == null || gameWorld.MainPlayer == null) return;

            string localId = gameWorld.MainPlayer.ProfileId;
            float targetIntensity = 0f;

            // ref: CR-04 (auditoria do desmaio) — RELÓGIO ÚNICO: o wake é dirigido pelo deadline
            // ABSOLUTO gravado na entrada (BlackoutTimers); StartTimes serve só à rampa visual.
            // ref: item 008 — fallback (ramo só alcançado se BlackoutStartTimes não tiver entrada
            // para localId, o que não ocorre em operação normal — HealthPatches.cs e
            // BandAidNetworkHandler.cs sempre gravam os dois dicts juntos) usa o MÍNIMO configurado
            // em vez do extinto ConfigBlackoutDuration — mesmo raciocínio conservador do
            // FikaBridge: errar para uma duração mais curta é mais seguro.
            if (TraumaState.BlackoutTimers.TryGetValue(localId, out float wakeDeadline))
            {
                float duration = ConfigBlackoutDurationMin.Value;
                if (TraumaState.BlackoutStartTimes.TryGetValue(localId, out float startTime))
                    duration = Mathf.Max(0.1f, wakeDeadline - startTime);
                else
                    startTime = wakeDeadline - duration;
                float timeElapsed = Time.time - startTime;

                if (Time.time < wakeDeadline)
                {
                    if (!TraumaState.IsFainted)
                    {
                        TraumaState.IsFainted = true;
                        if (TraumaState.Logger != null) TraumaState.Logger.LogInfo($"TRL-ICM: Jogador entrou em Coma/Desmaio (Fika Ragdoll)! dur={duration:F0}s");
                        var fikaPlayer = gameWorld.MainPlayer as global::Fika.Core.Main.Players.FikaPlayer;
                        if (fikaPlayer != null)
                        {
                            // item 027: o escurecimento do FIKA (ToggleDowned) espera o "lead" de concussão visual (capturado na entrada; 0 = na hora)
                            float lead = TraumaState.BlackoutBlurLead >= 0f ? TraumaState.BlackoutBlurLead : 0f;
                            float started = TraumaState.BlackoutStartTimes.TryGetValue(localId, out float st0) ? st0 : Time.time;
                            if (lead > 0.01f) TraumaState.DownedPendingAt = started + lead;
                            else EnterDowned(fikaPlayer);
                        }
                    }

                    // item 027 (PA-01-05): ToggleDowned adiado — só dispara se ainda vivo e não caído (morreu/foi derrubado no intervalo: não chama de novo)
                    if (TraumaState.DownedPendingAt >= 0f && Time.time >= TraumaState.DownedPendingAt)
                    {
                        TraumaState.DownedPendingAt = -1f;
                        var fpPending = gameWorld.MainPlayer as global::Fika.Core.Main.Players.FikaPlayer;
                        if (fpPending != null && fpPending.HealthController != null && fpPending.HealthController.IsAlive && !PlayerGate.IsDowned(fpPending))
                            EnterDowned(fpPending);
                    }

                    // item 027: o áudio só começa a abaixar depois do atraso (capturado na entrada do desmaio; 0 = curva de antes).
                    // alvo = min(subida, descida): igual à curva antiga com atraso 0, sem salto com atraso grande, e atraso >= duração vira "nunca abaixa".
                    float audioDelay = TraumaState.BlackoutAudioDelay >= 0f ? TraumaState.BlackoutAudioDelay : ConfigBlackoutAudioDelay.Value;
                    float rise = Mathf.Clamp01((timeElapsed - audioDelay) / 1f);
                    float fall = Mathf.Clamp01((duration - timeElapsed) / 2f);
                    targetIntensity = Mathf.Min(rise, fall);
                }
                else
                {
                    WakeLocalPlayer(gameWorld, localId);
                }
            }
            else if (TraumaState.IsFainted)
            {
                // Deadline sumiu por outro caminho (ex.: revive/reset) — acordar limpo
                WakeLocalPlayer(gameWorld, localId);
            }

            TraumaState.EffectIntensity = Mathf.Lerp(TraumaState.EffectIntensity, targetIntensity, Time.deltaTime * 5f);
            ConcussionAudio.SetFaintFactor(Mathf.Lerp(1f, 0.05f, TraumaState.EffectIntensity)); // item 031: só o fator do DESMAIO vai ao volume global
        }

        /// <summary>Item 027: o "caiu" do FIKA (escurecimento da tela, estado de caído); sem a contagem de sangramento do FIKA (Bleedout removido).</summary>
        private static void EnterDowned(global::Fika.Core.Main.Players.FikaPlayer fikaPlayer)
        {
            fikaPlayer.ToggleDowned(true);
            var bleedout = fikaPlayer.gameObject.GetComponent("Bleedout");
            if (bleedout != null) UnityEngine.Object.Destroy(bleedout);
        }

        /// <summary>
        /// ref: CR-04 — WAKE COMPLETO: ao acordar o jogador vê e controla (sem prone
        /// forçado pós-wake, requisito do usuário) e o grace anti-IA de 5s começa
        /// AGORA (não na entrada do desmaio). FaintedPlayerIds mantém o escudo até o
        /// fim do grace (o MainLoopPatch remove + envia False + RestoreAggro).
        /// </summary>
        private void WakeLocalPlayer(EFT.GameWorld gameWorld, string localId, bool forced = false)
        {
            if (!TraumaState.IsFainted) return;
            TraumaState.IsFainted = false;
            if (TraumaState.Logger != null) TraumaState.Logger.LogInfo("TRL-ICM: Jogador acordou do Desmaio (grace de 5s iniciando AGORA).");

            var fikaPlayer = gameWorld.MainPlayer as global::Fika.Core.Main.Players.FikaPlayer;
            if (fikaPlayer != null)
            {
                fikaPlayer.ToggleDowned(false);
                // ref: CR-04 — NÃO re-forçar IsInPronePose: acordar = controlar
            }

            TraumaState.BlackoutStartTimes.Remove(localId);
            TraumaState.BlackoutTimers.Remove(localId);
            TraumaState.BlackoutAudioDelay = -1f; // item 027: o próximo desmaio captura de novo
            TraumaState.BlackoutBlurLead = -1f;
            TraumaState.DownedPendingAt = -1f;     // item 027: acordou antes do escurecimento adiado: não derruba depois
            ConcussionShockMeter.CancelFaintLead();
            // Grace ancorado no WAKE (requisito): 5s de proteção com o jogador consciente
            TraumaState.GraceTimers[localId] = Time.time + 5f;
            if (!forced) TraumaWakeConcussion.Begin(gameWorld.MainPlayer); // item 027: acorda com a concussão (depois de limpar o estado de desmaio); forçado pelo F12 = normal
        }
    }
}

