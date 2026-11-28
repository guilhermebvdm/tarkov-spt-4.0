using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using Comfort.Common;
using EFT;
using EFT.UI;
using Fika.Core.Main.Utils;
using Fika.Core.Modding;
using Fika.Core.Modding.Events;
using Fika.Core.Networking;
using Fika.Core.Networking.LiteNetLib;
using Newtonsoft.Json;
using SPT.Reflection.Patching;
using UnityEngine;
using VisceralCombat.Combat.Patches;
using VisceralCombat.Combined.Patches;
using VisceralCombat.Dismemberment.Classes;
using VisceralCombat.Dismemberment.Classes.Packets;
using VisceralCombat.Dismemberment.Patches;
using VisceralCombat.Ragdolls.Classes;
using VisceralCombat.Ragdolls.Classes.Packets;
using VisceralCombat.Ragdolls.Patches;

namespace VisceralCombat;

[BepInPlugin("com.servph.VisceralCombat", "Visceral Combat", "3.13.10")]
/// <remarks>
/// GUID used for FIKA mod-presence checks. Must match BepInPlugin first arg.
/// </remarks>
public class VisceralEntry : BaseUnityPlugin
{
	public List<string> SoundsList = new List<string> { "ThroatGargle1", "ThroatGargle2", "ThroatGargle3", "ThroatGargle4" };

	public List<string> BloodFXList = new List<string>
	{
		"Blood1", "Blood2", "Blood2_Left", "Blood2_Right", "Blood3", "Blood4", "Blood5", "Blood6", "Blood7", "Blood8",
		"Blood9", "Blood10", "Blood11", "Blood12", "Blood13", "Blood15"
	};

	public EffectContainer effectContainer = null;

	private string filePath = "";

	public float lerpTest = 1f;

	internal static readonly string[] WorldLayers = new string[4] { "Water", "Terrain", "HighPolyCollider", "TransparentCollider" };

	internal static readonly string[] DeadBodyLayers = new string[2] { "Deadbody", "TransparentFX" };

	internal static readonly string[] HitColliderLayers = new string[1] { "HitCollider" };

	internal static readonly string[] AuraLayers = new string[1] { "PlayerSpiritAura" };

	internal List<Player> dismemberedPlayers = new List<Player>();

	internal Dictionary<Player, int> deadPlayers = new Dictionary<Player, int>();

	internal int deadBodyTimer = 0;

	public GameWorld gameWorld;

	public GameObject weapGameObject;

	public BoxCollider boxCollider;

	public Rigidbody weapRigid;

	public Joint attachJoint;

	public CollisionDetectionMode collisionDetectionMode_0;

	public static VisceralEntry Instance { get; private set; }
	public static ManualLogSource LogSource { get; private set; }

	/// <summary>
	/// True only when ALL human players in the current FIKA raid have VisceralCombat.
	/// Always true in solo SPT (no FIKA). Feature-gating flag for living-leg dismemberment.
	/// </summary>
	public static bool AllPlayersHaveVisceralCombat { get; private set; } = false;

	// Handshake internals
	private readonly HashSet<int> _handshakeAcks = new();
	private Coroutine _handshakeLoopCoroutine; // ref: item 010 — permite parar o loop da raid anterior
	private const string VisceralGuid = "com.servph.VisceralCombat";
	private const float HandshakeEvaluationDelay = 5f; // ref: item 010 — mesmo valor já usado antes
	private const float HandshakeRetryInterval = 10f; // ref: item 010 — novo, entre tentativas enquanto não confirmado

	public AssetBundle goreBundle { get; set; }

	public AssetBundle bloodfxBundle { get; set; }

	public AssetBundle bloodsfxBundle { get; set; }

	public List<GameObject> goreCaps { get; set; }

	public List<GameObject> BloodFX { get; set; }

	public List<GameObject> BloodSFX { get; set; }

	// ref: item 005 (toggle mestre) — desliga as 6 categorias visuais/gameplay pesadas de uma vez.
	// Lido em tempo real (nunca cacheado) via IsCategoryActive(...) por ~19 patches da Camada 1 —
	// NÃO afeta a queda de arma/capacete/óculos (Camada 2, toggle próprio) nem o núcleo
	// anti-fantasma (Camada 3, sempre ativo) — ver 005-toggle-mestre-compat-coop-02-spec-tech.md §1.
	public ConfigEntry<bool> VisceralCombatEnabled { get; set; }

	/// <summary>
	/// Composição "toggle mestre E categoria específica" — reduz "VisceralCombatEnabled.Value &&
	/// Xxx.Value" repetido em ~19 patches pra uma única chamada. Lê .Value fresco a cada chamada
	/// (nunca cacheado), pra alternar no F12 valer imediatamente no próximo evento.
	/// </summary>
	public bool IsCategoryActive(ConfigEntry<bool> categoryToggle)
	{
		return VisceralCombatEnabled != null && VisceralCombatEnabled.Value
			&& categoryToggle != null && categoryToggle.Value;
	}

	public ConfigEntry<bool> EnableDismemberment { get; set; }

	public ConfigEntry<bool> DropHeadEquipmentOnDismemberment { get; set; }

	public ConfigEntry<bool> EnableBloodEffects { get; set; }

	public ConfigEntry<float> BloodSplatterSize { get; set; }

	public ConfigEntry<float> ArterySprayMin { get; set; }

	public ConfigEntry<float> ArterySprayMax { get; set; }

	public ConfigEntry<float> HitSprayMax { get; set; }

	public ConfigEntry<int> MaxDecals { get; set; }

	public ConfigEntry<bool> ArterySpray { get; set; }

	public ConfigEntry<bool> UseOldBloodDecal { get; set; }

	public ConfigEntry<bool> EnableImpactBloodCloud { get; set; }

	public ConfigEntry<int> ImpactBloodCloudParticleCount { get; set; }

	public ConfigEntry<float> ImpactBloodCloudScale { get; set; }

	public ConfigEntry<bool> EnableArmorSparks { get; set; }

	public ConfigEntry<bool> BodyCollision { get; set; }

	public ConfigEntry<bool> ItemForce { get; set; }

	public ConfigEntry<bool> ShootHelmetOff { get; set; }

	public ConfigEntry<bool> DropWeaponOnDeath { get; set; }

	public ConfigEntry<bool> IsSlingingEnabled { get; set; }

	public ConfigEntry<bool> UseActiveRagdolls { get; set; }

	public ConfigEntry<bool> DisableRagdollsAfterTime { get; set; }

	public ConfigEntry<float> RagdollDisableTime { get; set; }

	public ConfigEntry<float> ShotIntensity { get; set; }

	public ConfigEntry<float> HelmetShootOffChance { get; set; }

	public ConfigEntry<float> AnimSwapDuration { get; set; }

	public ConfigEntry<float> MappingWeightDuration { get; set; }

	public ConfigEntry<float> GrenadeExplIntensity { get; set; }

	public ConfigEntry<float> objectIntensity { get; set; }

	public ConfigEntry<float> headForceIntensity { get; set; }

	public ConfigEntry<float> TorsoForceIntensity { get; set; }

	public ConfigEntry<float> ArmsForceIntensity { get; set; }

	public ConfigEntry<float> LegsForceIntensity { get; set; }

	public ConfigEntry<float> CorpseKickIntensity { get; set; } // ref: item 008 — atropelar corpo

	public ConfigEntry<float> ItemKickIntensity { get; set; } // ref: item 008 — atropelar item

	// ref: fix 06 (performance, 2026-10-23) — renomeado de OnlyPlayersCanActiveRagdollEnemies.
	// O nome antigo e o rótulo F12 ("Allow AI to Activate Ragdolls") descreviam efeitos opostos
	// da mesma chave; a chave salva no .cfg (abaixo) não muda, só o identificador C#.
	public ConfigEntry<bool> AllowAIActivateRagdolls { get; set; }

	public ConfigEntry<int> RagdollMaxDistance { get; set; }

	public ConfigEntry<int> RagdollSleepTime { get; set; }

	// ref: fix 06 (performance, 2026-10-23) — raio de relevância pro processamento pesado de cada
	// tiro (impulso físico + loop de interrupção de agonia no PuppetMaster, VisceralShotProcessor).
	// NÃO afeta desmembramento (vivo ou pós-morte), que continua sem limite de distância.
	public ConfigEntry<int> ShotProcessingMaxDistance { get; set; }

	public GameObject ragdollAnimMaster { get; set; }

	public ConfigEntry<bool> NeverDeleteShells { get; set; }

	public void Awake()
	{
		Instance = this;
		LogSource = Logger;

		// ref: item 005 — bind ANTES de qualquer outra Config.Bind, pra ficar semanticamente
		// "primeiro" mesmo que o F12 ordene por Order (ver PROPRIEDADES.md, seção General).
		VisceralCombatEnabled = ((BaseUnityPlugin)this).Config.Bind<bool>(
			"General",
			"Visceral Combat Enabled",
			true,
			"Liga/desliga todas as features visuais e de gameplay pesadas do mod (desmembramento, sangue, ragdoll customizado, efeitos de item fisico) de uma vez. A queda de arma e a queda de capacete/oculos continuam funcionando mesmo desligado, pra sincronizar corretamente com outros jogadores do raid que estejam com o mod ativo.");

		EnableDismemberment = ((BaseUnityPlugin)this).Config.Bind<bool>("Dismemberment", "Dismemberment Enabled", true, new ConfigDescription("Disables literally EVERYTHING for dismemberment.", (AcceptableValueBase)null, new object[1]
		{
			new ConfigurationManagerAttributes
			{
				IsAdvanced = true,
				Order = 3
			}
		}));
		DropHeadEquipmentOnDismemberment = ((BaseUnityPlugin)this).Config.Bind<bool>("Dismemberment", "Drop Headwear/Eyewear On Head Dismemberment", true, "Derruba capacete, oculos, mascara e fone com 100% de chance quando a cabeca e efetivamente desmembrada (nome da opcao mantido por compatibilidade com o valor ja salvo, mas agora cobre os 4 itens presos na cabeca). Gatilho distinto da chance configuravel de 'Helmet Knock Off Chance' (que continua funcionando como antes).");
		EnableBloodEffects = ((BaseUnityPlugin)this).Config.Bind<bool>("Blood", "Blood Effects Enabled", true, new ConfigDescription("Disables literally EVERYTHING for blood.", (AcceptableValueBase)null, new object[1]
		{
			new ConfigurationManagerAttributes
			{
				IsAdvanced = true,
				Order = 3
			}
		}));
		BloodSplatterSize = ((BaseUnityPlugin)this).Config.Bind<float>("Blood | Splatters", "Blood Splatter Size", 1f, (ConfigDescription)null);
		UseOldBloodDecal = ((BaseUnityPlugin)this).Config.Bind<bool>("Blood | Splatters", "Use Old Blood Decals", false, "Hides the old blood decals that stain the floor. Keeps the actual effect though.");
		ArterySpray = ((BaseUnityPlugin)this).Config.Bind<bool>("Blood | Trails & Flows", "Arterial Spraying", true, (ConfigDescription)null);
		ArterySprayMin = ((BaseUnityPlugin)this).Config.Bind<float>("Blood | Trails & Flows", "Arterial Spray Minimum Time (Seconds)", 8f, new ConfigDescription("", (AcceptableValueBase)null, new object[1]
		{
			new ConfigurationManagerAttributes
			{
				IsAdvanced = true,
				Order = 3
			}
		}));
		ArterySprayMax = ((BaseUnityPlugin)this).Config.Bind<float>("Blood | Trails & Flows", "Arterial Spray Maxmimum Time (Seconds)", 2f, new ConfigDescription("", (AcceptableValueBase)null, new object[1]
		{
			new ConfigurationManagerAttributes
			{
				IsAdvanced = true,
				Order = 3
			}
		}));
		HitSprayMax = ((BaseUnityPlugin)this).Config.Bind<float>("Blood | Spurts", "Bleed Maxmimum Time (Seconds)", 2f, new ConfigDescription("", (AcceptableValueBase)null, new object[1]
		{
			new ConfigurationManagerAttributes
			{
				IsAdvanced = true,
				Order = 3
			}
		}));
		MaxDecals = ((BaseUnityPlugin)this).Config.Bind<int>("Blood | Performance", "Maximum Ground Decals", 2048, new ConfigDescription("Maximum of BSG's Blood Decals that can be placed on the floor. Changes upon next Raid. Be careful with this value!!", (AcceptableValueBase)null, new object[1]
		{
			new ConfigurationManagerAttributes
			{
				IsAdvanced = true,
				Order = 3
			}
		}));

		string cloudCat = "Blood | Impact Cloud";
		EnableImpactBloodCloud = ((BaseUnityPlugin)this).Config.Bind<bool>(cloudCat, "Enable Impact Blood Cloud", true, "Ativa/desativa a nuvem vermelha instantanea de impacto de bala (vanilla).");
		ImpactBloodCloudParticleCount = ((BaseUnityPlugin)this).Config.Bind<int>(cloudCat, "Blood Cloud Particle Count", 10, new ConfigDescription("Quantidade de particulas na nuvem de sangue de impacto.", new AcceptableValueRange<int>(0, 50)));
		ImpactBloodCloudScale = ((BaseUnityPlugin)this).Config.Bind<float>(cloudCat, "Blood Cloud Scale", 1.0f, new ConfigDescription("Escala/tamanho da nuvem de sangue de impacto.", new AcceptableValueRange<float>(0.1f, 5.0f)));
		EnableArmorSparks = ((BaseUnityPlugin)this).Config.Bind<bool>(cloudCat, "Enable Armor Plate Metal Sparks", true, "Substitui o sangue por faiscas metalicas ao acertar placas de colete e capacetes.");

		EventHandler cloudSettingChanged = (sender, args) =>
		{
			VisceralCombat.Ragdolls.Classes.RagdollHelperClass.ApplyBloodCloudSettings();
		};
		EnableImpactBloodCloud.SettingChanged += cloudSettingChanged;
		ImpactBloodCloudParticleCount.SettingChanged += cloudSettingChanged;
		ImpactBloodCloudScale.SettingChanged += cloudSettingChanged;

		((ModulePatch)new VisceralCombat.Dismemberment.Patches.GameStartedPatch()).Enable();
		((ModulePatch)new KillPatch()).Enable();
		((ModulePatch)new BleedPatch()).Enable();
		((ModulePatch)new VisceralCombat.Dismemberment.Patches.ProneLockPatch()).Enable();
		((ModulePatch)new VisceralCombat.Dismemberment.Patches.ProneMoverDoPronePatch()).Enable();
		((ModulePatch)new VisceralCombat.Combined.Patches.PlaySoundBankPatch()).Enable();
		((ModulePatch)new VisceralCombat.Combined.Patches.PlayStepSoundPatch()).Enable();
		((ModulePatch)new VisceralCombat.Combined.Patches.DefaultPlayPatch()).Enable();

		try
		{
			ConsoleScreen.Processor.RegisterCommand("UpdateCalibers", (Action)delegate
			{
				ParseDismembermentJson();
			}, (string)null);
			ConsoleScreen.Processor.RegisterCommand("LayerCheck", (Action)delegate
			{
				LayerMaskRun();
			}, (string)null);
		}
		catch { }

		FikaEventDispatcher.SubscribeEvent<FikaNetworkManagerCreatedEvent>((Action<FikaNetworkManagerCreatedEvent>)onFikaNetworkManagerCreatedEvent);
		ShotIntensity = ((BaseUnityPlugin)this).Config.Bind<float>("Ragdolls | Ragdoll Phsyical Properties", "Bullet Intensity", 85f, "How much force is applied to a shot. This is also dependent on caliber. Default is 85");
		GrenadeExplIntensity = ((BaseUnityPlugin)this).Config.Bind<float>("Ragdolls | Ragdoll Phsyical Properties", "Grenade Intensity", 40f, "How much force is applied to a grenade explosion. This is also dependent on caliber. Default is 190");
		BodyCollision = ((BaseUnityPlugin)this).Config.Bind<bool>("Ragdolls | Ragdoll Phsyical Properties", "Player Body Collision", true, "Allows you to step on bodies. You can potentially get stuck on them once in awhile for brief moments. Turn this off if you do not like it. Também controla se atropelar um corpo já acomodado o empurra (proporcional à sua velocidade).");
		ShootHelmetOff = ((BaseUnityPlugin)this).Config.Bind<bool>("Ragdolls | Character Properties", "Shoot off Helmets", true, (ConfigDescription)null);
		DropWeaponOnDeath = ((BaseUnityPlugin)this).Config.Bind<bool>("Ragdolls | Character Properties", "Drop Weapon On Death", true, "Solta a arma em maos (exceto faca) como item avulso ao morrer, em vez de deixa-la presa ao cadaver.");
		HelmetShootOffChance = ((BaseUnityPlugin)this).Config.Bind<float>("Ragdolls | Character Properties", "Helmet Knock Off Chance", 15f, (ConfigDescription)null);
		AnimSwapDuration = ((BaseUnityPlugin)this).Config.Bind<float>("Ragdolls | Character Properties", "Duration for anim swap", 1f, (ConfigDescription)null);
		MappingWeightDuration = ((BaseUnityPlugin)this).Config.Bind<float>("Ragdolls | Character Properties", "Duration for Mapping Weight swap", 1f, (ConfigDescription)null);
		UseActiveRagdolls = ((BaseUnityPlugin)this).Config.Bind<bool>("Ragdolls | Character Properties", "Use Active Ragdolls", true, (ConfigDescription)null);
		DisableRagdollsAfterTime = ((BaseUnityPlugin)this).Config.Bind<bool>("Ragdolls | Performance", "Disable Active Ragdolls After Animation", true, (ConfigDescription)null);
		AllowAIActivateRagdolls = ((BaseUnityPlugin)this).Config.Bind<bool>("Ragdolls | Performance", "Allow AI to Activate Ragdolls", false, "Se desligado (padrão), só mortes causadas por você acionam a pipeline de ragdoll ativo/agonia num bot. Se ligado, mortes bot-vs-bot também acionam — custa mais numa troca de tiro com muitos bots.");
		RagdollMaxDistance = ((BaseUnityPlugin)this).Config.Bind<int>("Ragdolls | Performance", "Max Distance the Ragdolls can Activate at", 50, (ConfigDescription)null);
		RagdollSleepTime = ((BaseUnityPlugin)this).Config.Bind<int>("Ragdolls | Performance", "Ragdoll Sleep Time", 15, new ConfigDescription("Time before an inactive ragdoll enters physics sleep (1-15s). Wakes back up on bullet/grenade impact.", new AcceptableValueRange<int>(1, 15)));
		ShotProcessingMaxDistance = ((BaseUnityPlugin)this).Config.Bind<int>("Ragdolls | Performance", "Shot Processing Max Distance", 100, "Distância máxima (de você) pra processar impulso físico e interrupção de agonia por tiro em bot. Não afeta desmembramento, que continua sem limite. Numa troca de tiro longe de você entre bots, reduz custo.");
		NeverDeleteShells = ((BaseUnityPlugin)this).Config.Bind<bool>("Combat | Visuals", "Infinite Shell Casing Lifetime", false, "Keeps active shell casings on floor longer (capped to 50)");
		((ModulePatch)new ShellCasingPatch()).Enable();
		((ModulePatch)new BodiesImpulsePatch()).Enable();
		((ModulePatch)new CreateCorpsePatch()).Enable();
		// ref: 002 fix-07 - fisica de explosao de granada desativada (custo alto: OverlapSphere com HitMask + WakeCorpse por raiz).
		// Classes mantidas; para reativar, descomentar as duas linhas abaixo.
		// ((ModulePatch)new GrenadeDeadBodiesPatch()).Enable();
		// ((ModulePatch)new GrenadeItemsPatch()).Enable();
		((ModulePatch)new VisceralCombat.Ragdolls.Patches.GameStartedPatch()).Enable();
		((ModulePatch)new PhysicalItemsPatch()).Enable();
		((ModulePatch)new LootItemStopPhysicsPatch()).Enable();
		((ModulePatch)new LootItemKillCleanupPatch()).Enable();
		((ModulePatch)new ShootOffHelmetPatch()).Enable();
		((ModulePatch)new DeathInventoryDropPatch()).Enable();
		((ModulePatch)new FastForwardReentryGuardPatch()).Enable(); // ref: 002-...-06-fix-05
		((ModulePatch)new WeaponDropOnDeathSkipVanillaFlingPatch()).Enable();
		((ModulePatch)new AttachWeaponPatch()).Enable();
		((ModulePatch)new PlayerInitPatch()).Enable();
		((ModulePatch)new LimbKillPatch()).Enable();
		((ModulePatch)new CreateBSGRagdollPatch()).Enable();
		((ModulePatch)new RagdollClassPatch()).Enable();
		ItemForce = ((BaseUnityPlugin)this).Config.Bind<bool>("Physics | Item Physical Properties", "Item Physics", true, "If you are getting too much lag turn this off. But most capable PC's should run this fine. (Besides on SoT) Também controla se atropelar um item largado o empurra (proporcional à sua velocidade).");
		objectIntensity = ((BaseUnityPlugin)this).Config.Bind<float>("Physics | Item Physical Properties", "Item Force Intensity", 10f, "Multiplier that determines the amount of force applied to physics objects.");
		ItemKickIntensity = ((BaseUnityPlugin)this).Config.Bind<float>("Physics | Item Physical Properties", "Item Kick Intensity", 1.5f, "Multiplicador de força ao atropelar/chutar um item largado (contato físico do personagem, sem precisar de tiro). Independente de 'Item Force Intensity', que é só pra impacto de bala.");
		headForceIntensity = ((BaseUnityPlugin)this).Config.Bind<float>("Ragdolls | Ragdoll Physical Properties", "Head Impulse Intensity", 1.0f, "Multiplier for head shot force.");
		TorsoForceIntensity = ((BaseUnityPlugin)this).Config.Bind<float>("Ragdolls | Ragdoll Physical Properties", "Torso Impulse Intensity", 1.0f, "Multiplier for torso shot force.");
		ArmsForceIntensity = ((BaseUnityPlugin)this).Config.Bind<float>("Ragdolls | Ragdoll Physical Properties", "Arms Impulse Intensity", 1.0f, "Multiplier for arms shot force.");
		LegsForceIntensity = ((BaseUnityPlugin)this).Config.Bind<float>("Ragdolls | Ragdoll Physical Properties", "Legs Impulse Intensity", 1.0f, "Multiplier for legs shot force.");
		CorpseKickIntensity = ((BaseUnityPlugin)this).Config.Bind<float>("Ragdolls | Ragdoll Physical Properties", "Corpse Kick Intensity", 0.5f, "Multiplicador de força ao atropelar/chutar um corpo (contato físico do personagem, sem precisar de tiro). Independente dos multiplicadores de impacto de bala por parte do corpo.");
	}

	private void onFikaNetworkManagerCreatedEvent(FikaNetworkManagerCreatedEvent @event)
	{
		if (FikaBackendUtils.IsClient)
		{
			@event.Manager.RegisterPacket<DismembermentPacket>((Action<DismembermentPacket>)OnDismembermentPacketClient);
			@event.Manager.RegisterPacket<RagdollSyncPacket>((Action<RagdollSyncPacket>)OnRagdollSyncPacketClient);
			@event.Manager.RegisterPacket<LivingDismembermentPacket>((Action<LivingDismembermentPacket>)OnLivingDismembermentPacketClient);
			// Client-side: receive handshake ping from host and reply with ACK
			@event.Manager.RegisterPacket<VisceralHandshakePacket>((Action<VisceralHandshakePacket>)OnVisceralHandshakePacketClient);
		}
		if (FikaBackendUtils.IsServer || FikaBackendUtils.IsHeadless)
		{
			@event.Manager.RegisterPacket<DismembermentPacket>((Action<DismembermentPacket>)OnDismembermentPacketServer);
			@event.Manager.RegisterPacket<RagdollSyncPacket>((Action<RagdollSyncPacket>)OnRagdollSyncPacketServer);
			@event.Manager.RegisterPacket<LivingDismembermentPacket>((Action<LivingDismembermentPacket>)OnLivingDismembermentPacketServer);
			// Host-side: receive ACK responses from clients
			@event.Manager.RegisterPacket<VisceralHandshakePacket>((Action<VisceralHandshakePacket>)OnVisceralHandshakePacketServer);
		}
	}

	/// <summary>Called on clients when the host broadcasts a handshake ping.</summary>
	private void OnVisceralHandshakePacketClient(VisceralHandshakePacket packet)
	{
		if (!packet.IsRequest) return; // ignore stray ACKs
		// Reply ACK to host: we have the mod
		if (!Singleton<FikaClient>.Instantiated || Singleton<FikaClient>.Instance == null) return;
		var myPlayer = Singleton<FikaClient>.Instance.CoopHandler?.MyPlayer;
		if (myPlayer == null) return;

		VisceralHandshakePacket ack = new()
		{
			IsRequest = false,
			ResponderNetId = myPlayer.NetId
		};
		Singleton<FikaClient>.Instance.SendData<VisceralHandshakePacket>(ref ack, (DeliveryMethod)0, false);
	}

	/// <summary>Called on the host when a client sends an ACK.</summary>
	private void OnVisceralHandshakePacketServer(VisceralHandshakePacket packet)
	{
		if (packet.IsRequest) return; // ignore stray pings
		_handshakeAcks.Add(packet.ResponderNetId);
	}

	/// <summary>
	/// Called by GameStartedPatch to begin the handshake.
	/// In solo SPT (no FIKA server running) the flag is enabled immediately.
	/// In FIKA, the host broadcasts a ping and re-evaluates periodically (ref: item 010 — antes
	/// avaliava só uma vez aos 5s e travava o resultado; agora continua tentando até confirmar,
	/// pra cobrir jogadores que entram depois da checagem inicial — invasão de raid em andamento).
	/// </summary>
	public void StartVisceralHandshake()
	{
		_handshakeAcks.Clear();
		AllPlayersHaveVisceralCombat = false;

		// ref: item 010 — para o loop da raid anterior antes de iniciar um novo (mesmo padrão de
		// PlayerContactPushPatch.StartPeriodicCheck, item 008 fix 02 — evita 2 loops rodando juntos).
		if (_handshakeLoopCoroutine != null)
		{
			StopCoroutine(_handshakeLoopCoroutine);
			_handshakeLoopCoroutine = null;
		}

		bool fikaServerUp = Singleton<FikaServer>.Instantiated && Singleton<FikaServer>.Instance != null;
		if (!fikaServerUp)
		{
			// Solo SPT: always enable
			AllPlayersHaveVisceralCombat = true;
			QuickLogger.Log(ELogType.Log, "[VisceralCombat] Solo raid — LivingDismemberment enabled.");
			return;
		}

		_handshakeLoopCoroutine = StartCoroutine(HandshakeLoop());
	}

	private void BroadcastHandshakePing()
	{
		VisceralHandshakePacket ping = new() { IsRequest = true, ResponderNetId = 0 };
		Singleton<FikaServer>.Instance.SendData<VisceralHandshakePacket>(ref ping, (DeliveryMethod)0, false);
	}

	private IEnumerator HandshakeLoop()
	{
		while (!AllPlayersHaveVisceralCombat)
		{
			BroadcastHandshakePing();
			QuickLogger.Log(ELogType.Log, "[VisceralCombat] FIKA handshake (re)sent.");
			yield return new WaitForSeconds(HandshakeEvaluationDelay);

			// ref: item 010 — relê CoopHandler AO VIVO a cada rodada, em vez de usar um valor
			// capturado uma vez no início da raid (CoopHandler.cs:54-60 confirma que AmountOfHumans
			// é uma propriedade viva do lado do FIKA — o bug era só do nosso lado, não reler).
			var serverCoopHandler = Singleton<FikaServer>.Instantiated ? Singleton<FikaServer>.Instance?.CoopHandler : null;

			// ref: item 010, PA-01-01 — comparação por CONJUNTO (quem confirmou) em vez de
			// CONTAGEM. Contagem sozinha tem um falso-positivo: se um jogador que ainda não
			// confirmou sai e OUTRO jogador (sem confirmar nada) entra no lugar, a contagem total
			// bate igual mesmo sem o jogador atual ter confirmado nada. Checar presença de cada
			// NetId atual em _handshakeAcks elimina esse caso — HumanPlayers (CoopHandler.cs:50)
			// já reflete quem está presente AGORA.
			// ref: item 010, PA-01-01 / ref: item 014 — comparacao por CONJUNTO com suporte a Headless (MyPlayer == null).
			// Em Headless, todos os jogadores em HumanPlayers sao clientes remotos.
			bool allConfirmed = false;
			int presentHumanCount = 0;
			if (serverCoopHandler != null && serverCoopHandler.HumanPlayers != null)
			{
				int? hostNetId = serverCoopHandler.MyPlayer?.NetId;
				bool isHeadless = FikaBackendUtils.IsHeadless || !hostNetId.HasValue;
				var humansSnapshot = serverCoopHandler.HumanPlayers.ToArray();

				allConfirmed = true;
				foreach (var human in humansSnapshot)
				{
					if (human == null) continue;
					if (hostNetId.HasValue && human.NetId == hostNetId.Value) continue; // host conta como ja confirmado

					presentHumanCount++;
					if (!_handshakeAcks.Contains(human.NetId))
					{
						allConfirmed = false;
					}
				}

				// No Headless, so valida confirmacao se houver pelo menos 1 jogador conectado
				if (isHeadless && presentHumanCount == 0)
				{
					allConfirmed = false;
				}
			}

			if (allConfirmed)
			{
				// ref: item 010 — monotônico: só escrevemos true aqui, nunca de volta pra false
				// dentro do loop. Um invasor sem o mod que chegue DEPOIS disso nunca reabre esse
				// bloco (o `while` já saiu), então não desliga a mecânica retroativamente.
				AllPlayersHaveVisceralCombat = true;
				QuickLogger.Log(ELogType.Log, $"[VisceralCombat] All {presentHumanCount} present players confirmed mod — LivingDismemberment ENABLED.");
				break;
			}

			QuickLogger.Log(ELogType.Log, $"[VisceralCombat] Not all {presentHumanCount} present players confirmed mod yet ({_handshakeAcks.Count} ACKs total) — retrying in {HandshakeRetryInterval}s (invasão de raid em andamento?).");
			yield return new WaitForSeconds(HandshakeRetryInterval);
		}

		_handshakeLoopCoroutine = null;
	}

	private void OnDismembermentPacketClient(DismembermentPacket packet)
	{
		Player targetPlayer = RagdollHelperClass.FindPlayerByNetId(packet.playerID);
		if (targetPlayer != null && !RagdollHelperClass.IsPlayerDowned(targetPlayer))
		{
			// ref: CR-HEAD-DUP-01 — "estourar" e "arranca" usam o mesmo DismemberLimb (só o
			// capAssetName do pacote muda entre Head_1/2/3), então não precisa de despacho
			// especial aqui — o replay padrão já cobre os dois casos.
			Transform[] affectedLimbs = null;
			KillPatch.DismemberLimb(targetPlayer, packet.Direction, packet.bodyPartType, packet.bone, packet.capAssetName, packet.assetNames, out affectedLimbs, isFromNetwork: true);
		}
	}

	private void OnLivingDismembermentPacketClient(LivingDismembermentPacket packet)
	{
		Player targetPlayer = RagdollHelperClass.FindPlayerByNetId(packet.PlayerID);
		if (targetPlayer != null && !RagdollHelperClass.IsPlayerDowned(targetPlayer))
		{
			Transform[] affectedLimbs = null;
			KillPatch.DismemberLimb(targetPlayer, packet.Direction, packet.Leg, packet.Bone, packet.CapAssetName, packet.AssetNames, out affectedLimbs, isFromNetwork: true);
			LivingDismembermentController.Attach(targetPlayer, packet.Leg);
		}
	}

	private void OnRagdollSyncPacketClient(RagdollSyncPacket packet)
	{
		// ref: item 013 - se o mod estiver desligado no F12, não processa PuppetMaster remoto;
		// o ragdoll vanilla local assume a morte naturalmente.
		if (VisceralCombatEnabled != null && !VisceralCombatEnabled.Value) return;

		Player targetPlayer = RagdollHelperClass.FindPlayerByNetId(packet.PlayerID);
		if (targetPlayer != null && !RagdollHelperClass.IsPlayerDowned(targetPlayer))
		{
			// ref: fix 06 (coerência ragdoll+agonia) — mesmo fallback dos outros 2 call sites: a
			// réplica local do PuppetMaster desse peer pode falhar independente do peer autoritativo
			// que originou o pacote, então precisa da mesma rede de segurança.
			if (!KillPatch.DeathSetup(targetPlayer, packet.BodyPart, packet.RandomChance, isFromNetwork: true))
			{
				KillPatch.ApplyDeathSetupFallback(targetPlayer);
			}
		}
	}

	private void OnDismembermentPacketServer(DismembermentPacket packet)
	{
		OnDismembermentPacketClient(packet);
		if (Singleton<FikaServer>.Instantiated && Singleton<FikaServer>.Instance != null)
		{
			Singleton<FikaServer>.Instance.SendData<DismembermentPacket>(ref packet, DeliveryMethod.ReliableOrdered, false);
		}
	}

	private void OnLivingDismembermentPacketServer(LivingDismembermentPacket packet)
	{
		OnLivingDismembermentPacketClient(packet);
		if (Singleton<FikaServer>.Instantiated && Singleton<FikaServer>.Instance != null)
		{
			Singleton<FikaServer>.Instance.SendData<LivingDismembermentPacket>(ref packet, DeliveryMethod.ReliableOrdered, false);
		}
	}

	private void OnRagdollSyncPacketServer(RagdollSyncPacket packet)
	{
		OnRagdollSyncPacketClient(packet);
		if (Singleton<FikaServer>.Instantiated && Singleton<FikaServer>.Instance != null)
		{
			Singleton<FikaServer>.Instance.SendData<RagdollSyncPacket>(ref packet, DeliveryMethod.ReliableOrdered, false);
		}
	}

	private void Start()
	{
		string pluginRoot = BepInEx.Paths.PluginPath;
		string moddedPath1 = Path.Combine(pluginRoot, "VisceralCombat", "ssh", "VD_Calibers.json");
		string moddedPath2 = Path.Combine(pluginRoot, "VisceralCombat", "VD_Calibers.json");
		string legacyPath  = Path.Combine(pluginRoot, "ssh", "VD_Calibers.json");

		if (File.Exists(moddedPath1))      filePath = moddedPath1;
		else if (File.Exists(moddedPath2)) filePath = moddedPath2;
		else if (File.Exists(legacyPath))  filePath = legacyPath;

		if (!string.IsNullOrEmpty(filePath) && File.Exists(filePath))
		{
			ParseDismembermentJson();
			QuickLogger.Log(ELogType.Log, $"[VisceralCombat] Loaded {KillPatch.calibers.Count} dismember calibers from: {filePath}");
		}
		else
		{
			QuickLogger.Log(ELogType.Error, $"[VisceralCombat] VD_Calibers.json NOT FOUND!");
		}
	}

	internal LayerMask LayerMaskConstructor(string[] layers)
	{
		int num = 0;
		foreach (string text in layers)
		{
			num |= 1 << LayerMask.NameToLayer(text);
		}
		return (LayerMask)num;
	}

	internal void LayerMaskRun()
	{
		LayerMask val = LayerMaskConstructor(WorldLayers.Concat(DeadBodyLayers.Concat(HitColliderLayers)).ToArray());
		QuickLogger.Log(ELogType.Log, val.ToString());
	}

	public void ParseDismembermentJson()
	{
		string text = File.ReadAllText(filePath);
		List<Dictionary<string, object>> list = JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(text);
		foreach (Dictionary<string, object> item in list)
		{
			if (item.ContainsKey("dismember_calibers"))
			{
				// ref: backlog 004 — schema aninhado (4 valores por parte do corpo em vez de
				// 1 valor por calibre). Chave normalizada (sem prefixo "Caliber") pra bater com
				// KillPatch.NormalizeCaliber, chamado pelos dois pontos de consumo (KillPatch.cs
				// usa AmmoTemplate.Caliber com prefixo; LimbKillPatch.cs usa AmmoItemClass.Caliber
				// sem prefixo).
				Dictionary<string, Dictionary<string, float>> dictionary = JsonConvert.DeserializeObject<Dictionary<string, Dictionary<string, float>>>(item["dismember_calibers"].ToString());
				foreach (KeyValuePair<string, Dictionary<string, float>> item2 in dictionary)
				{
					KillPatch.calibers[KillPatch.NormalizeCaliber(item2.Key)] = ParseDismemberChances(item2.Value);
				}
			}
			if (item.ContainsKey("dismember_exceptions"))
			{
				// Mecanismo (C) — exceção por munição individual, chave = nome interno do
				// template (AmmoTemplate.Name / AmmoItemClass.AmmoTemplate.Name).
				Dictionary<string, Dictionary<string, float>> dictionary = JsonConvert.DeserializeObject<Dictionary<string, Dictionary<string, float>>>(item["dismember_exceptions"].ToString());
				foreach (KeyValuePair<string, Dictionary<string, float>> item2 in dictionary)
				{
					KillPatch.caliberExceptions[item2.Key] = ParseDismemberChances(item2.Value);
				}
			}
			if (item.ContainsKey("dismember_multiprojectile_curve"))
			{
				// Mecanismo (A) — limiares de momento (N.s) e multiplicador de "estourar".
				Dictionary<string, float> curve = JsonConvert.DeserializeObject<Dictionary<string, float>>(item["dismember_multiprojectile_curve"].ToString());
				if (curve.TryGetValue("momentum_min_ns", out float momentumMin)) KillPatch.MultiProjectileMomentumMin = momentumMin;
				if (curve.TryGetValue("momentum_max_ns", out float momentumMax)) KillPatch.MultiProjectileMomentumMax = momentumMax;
				if (curve.TryGetValue("head_burst_multiplier", out float burstMult)) KillPatch.HeadBurstMultiplier = burstMult;
			}
			if (item.ContainsKey("bleed_calibers"))
			{
				Dictionary<string, float> dictionary2 = JsonConvert.DeserializeObject<Dictionary<string, float>>(item["bleed_calibers"].ToString());
				foreach (KeyValuePair<string, float> item3 in dictionary2)
				{
					BleedPatch.calibers[item3.Key] = item3.Value;
				}
			}
			if (item.ContainsKey("ragdoll_limb_chances"))
			{
				Dictionary<string, float> dictionary3 = JsonConvert.DeserializeObject<Dictionary<string, float>>(item["ragdoll_limb_chances"].ToString());
				foreach (KeyValuePair<string, float> item4 in dictionary3)
				{
					RagdollHelperClass.limb_chances[item4.Key] = item4.Value;
				}
			}
			if (item.ContainsKey("light_bleed_calibers"))
			{
				List<string> collection = JsonConvert.DeserializeObject<List<string>>(item["light_bleed_calibers"].ToString());
				BleedPatch.light_calibers.AddRange(collection);
			}
			if (item.ContainsKey("heavy_bleed_calibers"))
			{
				List<string> collection2 = JsonConvert.DeserializeObject<List<string>>(item["heavy_bleed_calibers"].ToString());
				BleedPatch.heavy_calibers.AddRange(collection2);
			}
		}
		if (KillPatch.calibers.ContainsKey("12g"))
		{
			QuickLogger.Log(ELogType.Log, "Calibers Found & Added.");
		}
	}

	private static KillPatch.DismemberChances ParseDismemberChances(Dictionary<string, float> raw)
	{
		KillPatch.DismemberChances chances = default;
		if (raw == null) return chances;
		if (raw.TryGetValue("arm", out float arm)) chances.Arm = arm;
		if (raw.TryGetValue("leg", out float leg)) chances.Leg = leg;
		if (raw.TryGetValue("head_off", out float headOff)) chances.HeadOff = headOff;
		if (raw.TryGetValue("head_burst", out float headBurst)) chances.HeadBurst = headBurst;
		return chances;
	}
}
