namespace Fika.Core.Networking.Packets.Generic;

/// <summary>
/// Represents generic game-level packet events unrelated to specific systems.
/// </summary>
public enum EGenericSubPacketType : byte
{
    /// <summary>
    /// Client extraction event.
    /// </summary>
    ClientExtract,

    /// <summary>
    /// Client connected to the server.
    /// </summary>
    ClientConnected,

    /// <summary>
    /// Client disconnected from the server.
    /// </summary>
    ClientDisconnected,

    /// <summary>
    /// Exfiltration countdown event.
    /// </summary>
    ExfilCountdown,

    /// <summary>
    /// Update backend data.
    /// </summary>
    UpdateBackendData,

    /// <summary>
    /// Secret exfiltration found event.
    /// </summary>
    SecretExfilFound,

    /// <summary>
    /// Border zone event.
    /// </summary>
    BorderZone,

    /// <summary>
    /// Mine triggered.
    /// </summary>
    Mine,

    /// <summary>
    /// Disarm a tripwire event.
    /// </summary>
    DisarmTripwire,

    /// <summary>
    /// Player muffled state changed.
    /// </summary>
    MuffledState,

    /// <summary>
    /// Spawns the BTR vehicle.
    /// </summary>
    SpawnBTR,

    /// <summary>
    /// Sync characters with server
    /// </summary>
    CharacterSync,

    /// <summary>
    /// Inventory operation
    /// </summary>
    InventoryOperation,

    /// <summary>
    /// Callback status for operation
    /// </summary>
    OperationCallback,

    /// <summary>
    /// Pinging
    /// </summary>
    Ping,

    /// <summary>
    /// Sending character data
    /// </summary>
    SendCharacter,

    /// <summary>
    /// Syncable item, e.g. window or lamp
    /// </summary>
    SyncableItem,

    /// <summary>
    /// AI loaded by all clients
    /// </summary>
    SpawnAI,

    /// <summary>
    /// Advisory broadcast — item 023 Fix 01: notifies peers that a shared (ex.: corpse) item is
    /// being used, so a second player doesn't try to act on it at the same time. Best-effort, not
    /// authoritative — ver 023-item-travado-permanente-corpo-compartilhado-06-fix-01.md.
    /// </summary>
    ItemLockNotify

    /// <summary>
    /// Train synchronization event (commented out).
    /// </summary>
    // TrainSync,

    /// <summary>
    /// Trader service notification event (commented out).
    /// </summary>
    // TraderServiceNotification,
}
