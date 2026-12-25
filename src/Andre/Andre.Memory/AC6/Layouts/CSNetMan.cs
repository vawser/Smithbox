using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSNetManImp. Online state of the game: errors that block online play and where the player is</summary>
[GameClass("CS::CSNetManImp", Vtable = 0x371F8C8, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct CSNetMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: set to the result of 1511940; copied to another object.</summary>
    [FieldOffset(0x8)]
    public uint Unk_8;

    /// <summary>Largest platform network number in the session, 0 when a player has none.</summary>
    [FieldOffset(0xC)]
    [Source("14F7F80 stores the largest PlatformNetworkNumber of the local player and all players of the session, 0 when one of them has 0")]
    public int SessionPlatformNetworkNumber;

    /// <summary>Not named yet. Seen: compared with 0; tested for 0.</summary>
    [FieldOffset(0x10)]
    public byte Unk_10;

    /// <summary>The multiplayer privilege of the account should be checked.</summary>
    [FieldOffset(0x11)]
    [Source("DE7F70, DEBF00 and 14EA410 write it, 1262510 reads it")]
    public bool IsPrivilegeCheckRequested;

    /// <summary>The online session is being wrapped up.</summary>
    [FieldOffset(0x12)]
    [Source("114BB70 (arena step _STEP_End) and the online event code AAA770 set it, the room 1140460 sets and clears it, the update of the test network step 127D390 reads it")]
    public bool IsSessionEnding;

    /// <summary>The session has been closed.</summary>
    [FieldOffset(0x13)]
    [Source("inferred: 14FD1B0 sets it when it clears the session, 1171290 reads it for the join job")]
    public bool HasSessionClosed;

    /// <summary>True after the system came back from standby, which ends the online session.</summary>
    [FieldOffset(0x15)]
    [Source("inferred: 14EA410 raises the event OnSuspendResumeLanDisconnect when it is set; 3C2270 clears it")]
    public bool HasResumedFromStandby;

    /// <summary>Not named yet. Seen: used in or with CS::CSCheatEOS+78 HasFailed; tested for 0.</summary>
    [FieldOffset(0x16)]
    public byte Unk_16;

    /// <summary>Not named yet. Seen: compared with 0; used in or with a calculation with CS::CSCheatEOS+78 HasFailed.</summary>
    [FieldOffset(0x17)]
    public byte Unk_17;

    /// <summary>The account isn't allowed to play online.</summary>
    [FieldOffset(0x18)]
    [Source("CSMultiplayPrivilegeCheckStep STEP_ApplyResult sets it on failure, NetworkCheckJob shows GR_System_Message 4132 for it")]
    public bool HasPrivilegeError;

    /// <summary>Online play is blocked because the frame rate check failed.</summary>
    [FieldOffset(0x19)]
    [Source("150FD20, the result of the frame rate check, sets it")]
    public bool HasFrameRateError;

    /// <summary>The connection to the game server was lost.</summary>
    [FieldOffset(0x1A)]
    [Source("1517060 sets it; the online mode step 14EA410 and the network check DD0FE0 react to it")]
    public bool HasGameServerDisconnected;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Map block the player is in. Written every frame; no code was found that reads it.</summary>
    [FieldOffset(0x44)]
    [Source("1274B50 writes it from the player's current block")]
    public int MapId;

    /// <summary>Play region the player is in. Written every frame; no code was found that reads it.</summary>
    [FieldOffset(0x4C)]
    [Source("1274B50 writes it from PlayRegionId of the main player")]
    public int PlayRegionId;

    /// <summary>Written every frame; no code was found that reads it.</summary>
    [FieldOffset(0x50)]
    [Source("1274B50 writes the main player's position")]
    public Vector3 PlayerPosition;

    /// <summary>Radians. Written every frame; no code was found that reads it.</summary>
    [FieldOffset(0x5C)]
    [Source("1274B50 writes the main player's rotation Y")]
    public float PlayerYaw;

    /// <summary>Character type of the player. No code was found that reads it.</summary>
    [FieldOffset(0x60)]
    [Source("1274B50 writes the value 73A4D0 returns for the main player, its ChrType")]
    public int PlayerChrType;

    /// <summary>Left over from older games. No code was found that reads it.</summary>
    [FieldOffset(0x64)]
    [Source("1274B50 writes the result of virtual 778 of the player, B68720, which returns the byte Covenant of PlayerGameData")]
    public int PlayerCovenant;

    /// <summary>No code was found that reads it.</summary>
    [FieldOffset(0x68)]
    [Source("1274B50 writes Level of PlayerGameData")]
    public int PlayerLevel;

    /// <summary>Penalty for leaving sessions early.</summary>
    [FieldOffset(0x70)]
    [Source("3C2490 updates it every frame, DE0890 asks it whether a penalty runs")]
    public CSNetPenaltyManager* PenaltyManager;

    [FieldOffset(0x78)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask;
}
