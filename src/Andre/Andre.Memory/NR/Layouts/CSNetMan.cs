using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSNetManImp. Owns what is shared online in Nightreign: ghosts, death boxes, shared events, shared clear data, result data and the matchmaking of expeditions</summary>
[GameClass("CS::CSNetManImp", Vtable = 0x2BDA5D8, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct CSNetMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x8)]
    public byte Unk_8;

    /// <summary>The check whether the account may play online has to run again.</summary>
    [FieldOffset(0x9)]
    [Source("InGameStep C26EE0 runs CSMultiplayPrivilegeCheckStep while it is set and clears it when that has finished")]
    public bool IsPrivilegeCheckRequested;

    /// <summary>The multiplayer session is being wrapped up.</summary>
    [FieldOffset(0xA)]
    [Source("boss clear 5C2460, death restart 5C2770 and other endings set it, starting to host DF5500 and 605140 clear it")]
    public bool IsSessionEnding;

    /// <summary>The session was dropped a moment ago. Only set until the end of the next update.</summary>
    [FieldOffset(0xB)]
    [Source("the session's cleanup DF61E0 sets it, update 187710 clears it at its end, joining B1A790 gives up when it is set")]
    public bool HasSessionJustEnded;

    /// <summary>Not named yet. Seen: copied to CS::CSServerInterfaceImpl+170; tested for 0; set to 0.</summary>
    [FieldOffset(0xC)]
    public byte Unk_C;

    /// <summary>inferred: the connection was lost because the system was suspended.</summary>
    [FieldOffset(0xD)]
    [Source("update 187710 sets it when E090E0 and DECB10 are both true, the same two tests as in Elden Ring")]
    public bool HasResumedFromSuspend;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xE)]
    public byte Unk_E;

    /// <summary>The account isn't allowed to play online.</summary>
    [FieldOffset(0xF)]
    [Source("E066D0, the result of the privilege check, sets it")]
    public bool HasPrivilegeError;

    /// <summary>Online play is blocked because the frame rate check failed.</summary>
    [FieldOffset(0x10)]
    [Source("E08020, the result of the frame rate check, sets it")]
    public bool HasFrameRateError;

    /// <summary>The connection to the game server was lost.</summary>
    [FieldOffset(0x11)]
    [Source("update 187710 sets it when AFE320 says the server cannot be reached while the player is logged in; 87CE90 shows GR_System_Message 1006 for it")]
    public bool HasGameServerDisconnected;

    [FieldOffset(0x12)]
    public byte Unk_12;

    /// <summary>The matching ended without a usable session.</summary>
    [FieldOffset(0x13)]
    [Source("B5DA90 sets it when the matching finds the session handle 0")]
    public bool HasNoMatchSession;

    /// <summary>The host left while the expedition was being started. Which of this and HasHostLeftOnEntry is set depends on how far the player was.</summary>
    [FieldOffset(0x14)]
    [Source("DF6890 sets it when the host leaves before the first synchronisation is over")]
    public bool HasHostLeftEarly;

    /// <summary>The host left while the player was entering the world.</summary>
    [FieldOffset(0x15)]
    [Source("DF6890 sets it when the host leaves while WorldEntryState is 6")]
    public bool HasHostLeftOnEntry;

    /// <summary>Map block the player is in.</summary>
    [FieldOffset(0x18)]
    [Source("update 187710 copies it from the pending value")]
    public int MapId;

    /// <summary>Player position used for distances to other players' ghosts.</summary>
    [FieldOffset(0x1C)]
    [Source("update 187710 copies it from the pending value; 744D60 compares it with NetworkParam.replayGhostRangeOnView, B80880 with GameSystemCommonParam.playRegionCollectDist")]
    public Vector3 PlayerPosition;

    /// <summary>Becomes MapId at the next update.</summary>
    [FieldOffset(0x28)]
    [Source("C3A900 writes the main player's block, update 187710 copies it and sets it to -1")]
    public int PendingMapId;

    /// <summary>Becomes PlayerPosition at the next update.</summary>
    [FieldOffset(0x2C)]
    [Source("C3A900 writes the main player's position, update 187710 copies it")]
    public Vector3 PendingPlayerPosition;

    /// <summary>Ghosts of other players that walk by.</summary>
    [FieldOffset(0x38)]
    [Source("created by 1883C0")]
    public CSNetWanderingGhostDb* WanderingGhostDb;

    /// <summary>State of the graces.</summary>
    [FieldOffset(0x40)]
    [Source("created by 1883C0")]
    public CSNetBonfireDb* BonfireDb;

    /// <summary>Boxes left behind by players who died.</summary>
    [FieldOffset(0x48)]
    [Source("created by 1883C0, its jobs are named CSDeathBoxManager")]
    public CSDeathBoxManager* DeathBoxManager;

    /// <summary>Events shared between players.</summary>
    [FieldOffset(0x50)]
    [Source("created by 1883C0, its update is named CSShareEventManager::_UpdateIngame")]
    public CSShareEventManager* ShareEventManager;

    /// <summary>Clear data shared between players.</summary>
    [FieldOffset(0x58)]
    [Source("created by 1883C0, its functions are named CSShareClearDataManager")]
    public CSShareClearDataManager* ShareClearDataManager;

    /// <summary>Result data from the server.</summary>
    [FieldOffset(0x60)]
    [Source("created by 1883C0, holds a list of CSServerResultDataManager::RESULT_DATA_CACHE")]
    public CSServerResultDataManager* ServerResultDataManager;

    /// <summary>Matchmaking of expeditions.</summary>
    [FieldOffset(0x68)]
    [Source("created by 1883C0, holds CSQuickMatchingCtrl")]
    public QuickMatchMan* QuickMatchMan;

    /// <summary>Network penalty points.</summary>
    [FieldOffset(0x70)]
    [Source("created by 1883C0")]
    public CSNetPenaltyManager* PenaltyManager;

    [FieldOffset(0x78)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask;

    /// <summary>Request to report lost server contact at the next update.</summary>
    [FieldOffset(0xA0)]
    [Source("update 187710 clears it and then treats the server as unreachable once; nothing found that sets it")]
    public bool IsContactLossRequested;

    /// <summary>Request to report a privilege error at the next update.</summary>
    [FieldOffset(0xA2)]
    [Source("update 187710 clears it and sets F; nothing found that sets it")]
    public bool IsPrivilegeErrorRequested;

    /// <summary>When set, everything online counts as coming from the player's own password group. Nothing was found that sets it.</summary>
    [FieldOffset(0xA3)]
    [Source("AF3400, the test for the own password group, returns true at once when it is set; 745ED0 hands it to a ghost recording")]
    public bool ForceGroupPassword;
}
