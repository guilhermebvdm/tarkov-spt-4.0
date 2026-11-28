using System.Text.Json.Serialization;
using System.Collections.Generic;
using SPTarkov.Server.Core.Models.Utils;

namespace TRLDynamicSpawnServer.Models;

public record TRLConfig : IRequestData
{
    [JsonPropertyName("factionDistribution")]
    public string FactionDistribution { get; set; } = "Balanced"; // "Balanced", "PMC War", "Scav Infestation", "Quiet Raid", "Warzone", "Random"

    // ref: 031 — chave global: false (padrão) = grupos de PMC mistos (BEAR+USEC); true = grupos de uma facção só
    [JsonPropertyName("pmcGroupsSingleFaction")]
    public bool PmcGroupsSingleFaction { get; set; } = false;

    [JsonPropertyName("activePreset")] 
    public string ActivePreset { get; set; } = "balanced"; // "high_end", "balanced", "performance"

    [JsonPropertyName("presets")]
    public PresetContainer Presets { get; set; } = new();

    [JsonPropertyName("pmcDifficulty")] 
    public Dictionary<string, double> PmcDifficulty { get; set; } = new()
    {
        { "easy", 10 },
        { "normal", 50 },
        { "hard", 30 },
        { "impossible", 10 }
    };

    [JsonPropertyName("scavDifficulty")] 
    public Dictionary<string, double> ScavDifficulty { get; set; } = new()
    {
        { "easy", 10 },
        { "normal", 50 },
        { "hard", 30 },
        { "impossible", 10 }
    };

    [JsonPropertyName("bossDifficulty")] 
    public Dictionary<string, double> BossDifficulty { get; set; } = new()
    {
        { "easy", 0 },
        { "normal", 60 },
        { "hard", 30 },
        { "impossible", 10 }
    };

    [JsonPropertyName("mapTimers")] 
    public Dictionary<string, WaveTimerConfig> MapTimers { get; set; } = new()
    {
        { "bigmap", new WaveTimerConfig() },
        { "factory4_day", new WaveTimerConfig() },
        { "factory4_night", new WaveTimerConfig() },
        { "interchange", new WaveTimerConfig() },
        { "laboratory", new WaveTimerConfig() },
        { "lighthouse", new WaveTimerConfig() },
        { "rezervbase", new WaveTimerConfig() },
        { "shoreline", new WaveTimerConfig() },
        { "tarkovstreets", new WaveTimerConfig() },
        { "sandbox", new WaveTimerConfig() },
        { "sandbox_high", new WaveTimerConfig() },
        { "woods", new WaveTimerConfig() },
        { "labyrinth", new WaveTimerConfig() }
    };

    [JsonPropertyName("eliteConfig")] 
    public EliteConfig EliteConfig { get; set; } = new();

    [JsonPropertyName("customSpawnsConfig")]
    public CustomSpawnsConfig CustomSpawnsConfig { get; set; } = new();

    [JsonPropertyName("mapConfigs")]
    public Dictionary<string, MapSettings> MapConfigs { get; set; } = new()
    {
        { "bigmap", new MapSettings() },
        { "factory4_day", new MapSettings() },
        { "factory4_night", new MapSettings() },
        { "interchange", new MapSettings() },
        { "laboratory", new MapSettings() },
        { "lighthouse", new MapSettings() },
        { "rezervbase", new MapSettings() },
        { "shoreline", new MapSettings() },
        { "tarkovstreets", new MapSettings() },
        { "sandbox", new MapSettings() },
        { "sandbox_high", new MapSettings() },
        { "woods", new MapSettings() },
        { "labyrinth", new MapSettings() }
    };
}

public record PresetContainer
{
    [JsonPropertyName("high_end")] public PresetProfile HighEnd { get; set; } = new() { Name = "Full Map / Open World (High-End)", EnableSpawnBubble = false, EnableTeleport = false };
    [JsonPropertyName("balanced")] public PresetProfile Balanced { get; set; } = new() { Name = "Dynamic Bubble (Balanced)", EnableSpawnBubble = true, EnableTeleport = true };
    [JsonPropertyName("performance")] public PresetProfile Performance { get; set; } = new() { Name = "Performance / FPS Boost (Low-End)", EnableSpawnBubble = true, EnableTeleport = true };
}

public record PresetProfile
{
    [JsonPropertyName("name")] public string Name { get; set; } = "Dynamic Bubble (Balanced)";
    [JsonPropertyName("enableSpawnBubble")] public bool EnableSpawnBubble { get; set; } = true;
    [JsonPropertyName("enableTeleport")] public bool EnableTeleport { get; set; } = true;
    [JsonPropertyName("mapConfigs")] public Dictionary<string, MapSettings> MapConfigs { get; set; } = new();
}

public record CustomSpawnsConfig
{
    [JsonPropertyName("enableCustomPmcSpawns")] public bool EnableCustomPmcSpawns { get; set; } = false;
    [JsonPropertyName("enableCustomScavSpawns")] public bool EnableCustomScavSpawns { get; set; } = false;
    [JsonPropertyName("enableCustomSniperSpawns")] public bool EnableCustomSniperSpawns { get; set; } = false;
    [JsonPropertyName("enableCustomPlayerSpawns")] public bool EnableCustomPlayerSpawns { get; set; } = false;
}

public record WaveTimerConfig
{
    // ref: 025 — não é mais lido (a espera inicial vem de MapSettings.DelayBeforeFirstWave); fica para não quebrar arquivos
    // já salvos, com padrão 30 para nunca trazer de volta os 60 s que o modelo recriava por mapa.
    [System.Obsolete("Item 025: a espera inicial vem de MapSettings.DelayBeforeFirstWave.")]
    [JsonPropertyName("delayBeforeFirstWave")] public int DelayBeforeFirstWave { get; set; } = 30;
    [JsonPropertyName("secondsBetweenWaves")] public int SecondsBetweenWaves { get; set; } = 360;
}

public record EliteConfig
{
    [JsonPropertyName("disableBosses")] public bool DisableBosses { get; set; } = false;
    [JsonPropertyName("bossOpenZones")] public bool BossOpenZones { get; set; } = false;
    [JsonPropertyName("bossInvasion")] public BossInvasionConfig BossInvasion { get; set; } = new();
    [JsonPropertyName("randomRaiderGroup")] public bool RandomRaiderGroup { get; set; } = false;
    [JsonPropertyName("randomRaiderGroupChance")] public int RandomRaiderGroupChance { get; set; } = 10;
    [JsonPropertyName("randomRogueGroup")] public bool RandomRogueGroup { get; set; } = false;
    [JsonPropertyName("randomRogueGroupChance")] public int RandomRogueGroupChance { get; set; } = 10;
    [JsonPropertyName("disableVanillaRogues")] public bool DisableVanillaRogues { get; set; } = false;
    [JsonPropertyName("disableVanillaRaiders")] public bool DisableVanillaRaiders { get; set; } = false;
    [JsonPropertyName("lighthouseRogueZoneFilter")] public bool LighthouseRogueZoneFilter { get; set; } = true;
    [JsonPropertyName("lighthouseRogueMaxCount")] public int LighthouseRogueMaxCount { get; set; } = -1;

    [JsonPropertyName("bossKnight")] public EliteLocationInfo BossKnight { get; set; } = new()
    {
        SpawnChance = new ValidLocationInt { Customs = 30, Lighthouse = 30, Shoreline = 30, Woods = 30 },
        BossZone = new ValidLocationString { Customs = "ZoneScavBase", Lighthouse = "Zone_TreatmentContainers,Zone_Chalet", Shoreline = "ZoneMeteoStation", Woods = "ZoneScavBase2" }
    };
    [JsonPropertyName("bossTagilla")] public EliteLocationInfo BossTagilla { get; set; } = new()
    {
        SpawnChance = new ValidLocationInt { Factory4Day = 30, Factory4Night = 30 },
        BossZone = new ValidLocationString { Factory4Day = "BotZone", Factory4Night = "BotZone" }
    };
    [JsonPropertyName("bossKilla")] public EliteLocationInfo BossKilla { get; set; } = new()
    {
        SpawnChance = new ValidLocationInt { Interchange = 30 },
        BossZone = new ValidLocationString { Interchange = "ZoneCenterBot,ZoneCenter,ZoneOLI,ZoneIDEA,ZoneGoshan" }
    };
    [JsonPropertyName("bossZryachiy")] public EliteLocationInfo BossZryachiy { get; set; } = new()
    {
        SpawnChance = new ValidLocationInt { Lighthouse = 100 },
        BossZone = new ValidLocationString { Lighthouse = "Zone_Island" }
    };
    [JsonPropertyName("bossGluhar")] public EliteLocationInfo BossGluhar { get; set; } = new()
    {
        SpawnChance = new ValidLocationInt { Reserve = 30 },
        BossZone = new ValidLocationString { Reserve = "ZoneRailStrorage,ZonePTOR2,ZoneBarrack,ZoneSubStorage" }
    };
    [JsonPropertyName("bossSanitar")] public EliteLocationInfo BossSanitar { get; set; } = new()
    {
        SpawnChance = new ValidLocationInt { Shoreline = 30 },
        BossZone = new ValidLocationString { Shoreline = "ZoneGreenHouses,ZoneSanatorium1,ZoneSanatorium2,ZonePort" }
    };
    [JsonPropertyName("bossKolontay")] public EliteLocationInfo BossKolontay { get; set; } = new()
    {
        SpawnChance = new ValidLocationInt { GroundZero = 30, TarkovStreets = 30 },
        BossZone = new ValidLocationString { GroundZero = "ZoneSandbox", TarkovStreets = "ZoneClimova,ZoneMvd" }
    };
    [JsonPropertyName("bossReshala")] public EliteLocationInfo BossReshala { get; set; } = new()
    {
        SpawnChance = new ValidLocationInt { Customs = 30 },
        BossZone = new ValidLocationString { Customs = "ZoneDormitory,ZoneGasStation,ZoneScavBase" }
    };
    [JsonPropertyName("bossKaban")] public EliteLocationInfo BossKaban { get; set; } = new()
    {
        SpawnChance = new ValidLocationInt { TarkovStreets = 30 },
        BossZone = new ValidLocationString { TarkovStreets = "ZoneCarShowroom" }
    };
    [JsonPropertyName("bossShturman")] public EliteLocationInfo BossShturman { get; set; } = new()
    {
        SpawnChance = new ValidLocationInt { Woods = 30 },
        BossZone = new ValidLocationString { Woods = "ZoneWoodCutter" }
    };
    [JsonPropertyName("bossPartisan")] public EliteLocationInfo BossPartisan { get; set; } = new()
    {
        SpawnChance = new ValidLocationInt { Customs = 30, Lighthouse = 30, Shoreline = 30, Woods = 30 }
    };
    [JsonPropertyName("pmcBot")] public EliteLocationInfo Raiders { get; set; } = new() { SpawnChance = new ValidLocationInt { Laboratory = 40 }, BossZone = new ValidLocationString { Laboratory = "BotZoneBasement,BotZoneFloor1,BotZoneFloor2" } }; // Raiders
    [JsonPropertyName("exUsec")] public EliteLocationInfo Rogues { get; set; } = new(); // Rogues
    [JsonPropertyName("arenaFighterEvent")] public EliteLocationInfo Bloodhounds { get; set; } = new()
    {
        SpawnChance = new ValidLocationInt { Customs = 5, Woods = 5 },
        BossZone = new ValidLocationString { Customs = "ZoneFactoryCenter,ZoneScavBase", Woods = "ZoneMiniHouse,ZoneClearVill,ZoneRoad,ZoneBrokenVill,ZoneScavBase2" },
        // ref: CR-016-01 — espelha o default do Client/Models/TRLConfig.cs (Bloodhounds vira esquadrão
        // genérico de tamanho fixo 4). Mantido em sincronia manualmente — os dois arquivos não compartilham
        // fonte (client usa Newtonsoft, server usa System.Text.Json).
        MaxGroupSize = 4,
        MaxGroupSizeByMap = new ValidLocationInt
        {
            Customs = 4, Factory4Day = 4, Factory4Night = 4, Interchange = 4, Laboratory = 4,
            Lighthouse = 4, Reserve = 4, GroundZero = 4, GroundZeroHigh = 4, Shoreline = 4,
            TarkovStreets = 4, Woods = 4
        }
    }; // Bloodhounds
    [JsonPropertyName("sectantPriest")] public EliteLocationInfo Cultists { get; set; } = new() { SpawnChance = new ValidLocationInt { Customs = 15, Factory4Night = 20, Shoreline = 15, Woods = 15, GroundZero = 44 }, BossZone = new ValidLocationString { Customs = "ZoneScavBase", Factory4Night = "BotZone", Shoreline = "ZoneSanatorium1,ZoneSanatorium2,ZoneForestSpawn", Woods = "ZoneMiniHouse,ZoneBrokenVill", GroundZero = "ZoneSandbox" } }; // Cultists
    [JsonPropertyName("gifter")] public EliteLocationInfo BossGifter { get; set; } = new(); // Santa

    // Regular Bots (For Hotzone configuration)
    [JsonPropertyName("sptBear")] public EliteLocationInfo Bear { get; set; } = new();
    [JsonPropertyName("sptUsec")] public EliteLocationInfo Usec { get; set; } = new();
    [JsonPropertyName("assault")] public EliteLocationInfo Scav { get; set; } = new();
}

public record BossInvasionConfig
{
    [JsonPropertyName("enable")] public bool Enable { get; set; } = false;
    [JsonPropertyName("bossChance")] public int BossChance { get; set; } = 15;
    [JsonPropertyName("mapChance")] public int MapChance { get; set; } = 15;
    [JsonPropertyName("selectedBosses")] public List<string> SelectedBosses { get; set; } = new() { "Random" };
    [JsonPropertyName("selectedMaps")] public List<string> SelectedMaps { get; set; } = new() { "Random" };
}

public record EliteLocationInfo
{
    [JsonPropertyName("enable")] public bool Enable { get; set; } = true;
    [JsonPropertyName("disableFollowers")] public bool DisableFollowers { get; set; } = false;
    [JsonPropertyName("groupChance")] public int GroupChance { get; set; } = 30;
    [JsonPropertyName("maxGroupSize")] public int MaxGroupSize { get; set; } = 3;
    [JsonPropertyName("spawnChance")] public ValidLocationInt SpawnChance { get; set; } = new();
    [JsonPropertyName("bossZone")] public ValidLocationString BossZone { get; set; } = new();
    [JsonPropertyName("maxGroupSizeByMap")] public ValidLocationInt MaxGroupSizeByMap { get; set; } = new()
    {
        Customs = 3, Factory4Day = 3, Factory4Night = 3, Interchange = 3, Laboratory = 3, 
        Lighthouse = 3, Reserve = 3, GroundZero = 3, GroundZeroHigh = 3, Shoreline = 3, 
        TarkovStreets = 3, Woods = 3
    };
}

public record ValidLocationInt
{
    [JsonPropertyName("customs")] public int Customs { get; set; } = 0;
    [JsonPropertyName("factory4_day")] public int Factory4Day { get; set; } = 0;
    [JsonPropertyName("factory4_night")] public int Factory4Night { get; set; } = 0;
    [JsonPropertyName("interchange")] public int Interchange { get; set; } = 0;
    [JsonPropertyName("laboratory")] public int Laboratory { get; set; } = 0;
    [JsonPropertyName("lighthouse")] public int Lighthouse { get; set; } = 0;
    [JsonPropertyName("rezervbase")] public int Reserve { get; set; } = 0;
    [JsonPropertyName("sandbox")] public int GroundZero { get; set; } = 0;
    [JsonPropertyName("sandbox_high")] public int GroundZeroHigh { get; set; } = 0;
    [JsonPropertyName("shoreline")] public int Shoreline { get; set; } = 0;
    [JsonPropertyName("tarkovstreets")] public int TarkovStreets { get; set; } = 0;
    [JsonPropertyName("woods")] public int Woods { get; set; } = 0;
    [JsonPropertyName("labyrinth")] public int Labyrinth { get; set; } = 0;
}

public record ValidLocationString
{
    [JsonPropertyName("customs")] public string Customs { get; set; } = "";
    [JsonPropertyName("factory4_day")] public string Factory4Day { get; set; } = "";
    [JsonPropertyName("factory4_night")] public string Factory4Night { get; set; } = "";
    [JsonPropertyName("interchange")] public string Interchange { get; set; } = "";
    [JsonPropertyName("laboratory")] public string Laboratory { get; set; } = "";
    [JsonPropertyName("lighthouse")] public string Lighthouse { get; set; } = "";
    [JsonPropertyName("rezervbase")] public string Reserve { get; set; } = "";
    [JsonPropertyName("sandbox")] public string GroundZero { get; set; } = "";
    [JsonPropertyName("sandbox_high")] public string GroundZeroHigh { get; set; } = "";
    [JsonPropertyName("shoreline")] public string Shoreline { get; set; } = "";
    [JsonPropertyName("tarkovstreets")] public string TarkovStreets { get; set; } = "";
    [JsonPropertyName("woods")] public string Woods { get; set; } = "";
    [JsonPropertyName("labyrinth")] public string Labyrinth { get; set; } = "";
}

public record MapSettings
{
    // ref: 025 — espera inicial da primeira onda, por mapa e por perfil (0 a 120 s; padrão 30)
    [JsonPropertyName("delayBeforeFirstWave")] public int DelayBeforeFirstWave { get; set; } = 30;
    // ref: 026 — mínimo de bots comuns (PMC/Scav) vivos; abaixo disso o mod repõe sem esperar o cooldown (0 a 10; 0 = desligado)
    [JsonPropertyName("minAliveBots")] public int MinAliveBots { get; set; } = 3;
    [JsonPropertyName("secondsBetweenWaves")] public int SecondsBetweenWaves { get; set; } = 360;
    [JsonPropertyName("sniperChance")] public int SniperChance { get; set; } = 30;
    [JsonPropertyName("safeZoneDistance")] public double SafeZoneDistance { get; set; } = 30.0;
    
    [JsonPropertyName("enableDespawn")] public bool EnableDespawn { get; set; } = false;
    [JsonPropertyName("despawnPMCs")] public bool DespawnPMCs { get; set; } = false;
    [JsonPropertyName("despawnDistance")] public float DespawnDistance { get; set; } = 300f;
    [JsonPropertyName("despawnInterval")] public float DespawnInterval { get; set; } = 20f;
    [JsonPropertyName("spawnBubbleDistance")] public float SpawnBubbleDistance { get; set; } = 300f;
    [JsonPropertyName("enableSpawnBubble")] public bool EnableSpawnBubble { get; set; } = true;
    [JsonPropertyName("teleportMinDistance")] public float TeleportMinDistance { get; set; } = 100f;
}








