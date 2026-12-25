using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSNetManImp. Owns everything online that is shown in the world: signs, messages, bloodstains, ghosts, invasions, colosseum and visitor matching</summary>
[GameClass("CS::CSNetManImp", Vtable = 0x29CFEB8, Size = 0x100)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x100)]
public unsafe struct CSNetMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: set to the result of CC53A0; copied to another object.</summary>
    [FieldOffset(0x8)]
    public uint Unk_8;

    /// <summary>Largest platform network number in the session, 0 when a player has none.</summary>
    [FieldOffset(0xC)]
    [Source("CB2800 works it out from PlatformNetworkNumber of all players of the session; starts from CC53A0")]
    public int SessionPlatformNetworkNumber;

    /// <summary>Not named yet. Seen: compared with 0; tested for 0; set to 0.</summary>
    [FieldOffset(0x10)]
    public byte Unk_10;

    /// <summary>The multiplayer privilege of the account should be checked.</summary>
    [FieldOffset(0x11)]
    [Source("InGameStep runs CSMultiplayPrivilegeCheckStep while it is set, then clears it")]
    public bool IsPrivilegeCheckRequested;

    /// <summary>The multiplayer session is being wrapped up.</summary>
    [FieldOffset(0x12)]
    [Source("boss clear, death restart and colosseum end set it, starting to host (CB5910) and MoveMapStep clear it, TestNetStep STEP_Update reads it")]
    public bool IsSessionEnding;

    /// <summary>The session has been closed.</summary>
    [FieldOffset(0x13)]
    [Source("inferred: set when CB69B0 clears the session, makes JoinSessionWaitJob fail")]
    public bool HasSessionClosed;

    /// <summary>Not named yet. Seen: copied to CS::CSServerInterfaceImpl+10C; compared with 0; tested for 0.</summary>
    [FieldOffset(0x14)]
    public byte Unk_14;

    /// <summary>The connection was lost because the system was suspended.</summary>
    [FieldOffset(0x15)]
    [Source("online mode step raises OnSuspendResumeLanDisconnect")]
    public bool HasResumedFromSuspend;

    /// <summary>Not named yet. Seen: compared with 0; used in or with a calculation with CSCheatEOS&lt;CS::CSCheatEOSImp&gt;+78 HasFailed.</summary>
    [FieldOffset(0x16)]
    public byte Unk_16;

    /// <summary>The account isn't allowed to play online.</summary>
    [FieldOffset(0x17)]
    [Source("CSMultiplayPrivilegeCheckStep STEP_ApplyResult sets it on failure, NetworkCheckJob shows GR_System_Message 4132 for it")]
    public bool HasPrivilegeError;

    /// <summary>Online play is blocked because the frame rate check failed.</summary>
    [FieldOffset(0x18)]
    [Source("CSNetFpsCheckStep STEP_ApplyResult sets it on failure, NetworkCheckJob shows GR_System_Message 4161 for it")]
    public bool HasFrameRateError;

    /// <summary>The connection to the game server was lost.</summary>
    [FieldOffset(0x19)]
    [Source("online mode step raises OnDisconnectGameServer")]
    public bool HasGameServerDisconnected;

    /// <summary>Not named yet. Seen: used in or with CSCheatEOS&lt;CS::CSCheatEOSImp&gt;+78 HasFailed; set to 0.</summary>
    [FieldOffset(0x1A)]
    public byte Unk_1A;

    /// <summary>Map the player is in, as used for matching.</summary>
    [FieldOffset(0x1C)]
    [Source("update copies it from the pending value, B01640 fills that from the player's current block")]
    public int MapId;

    /// <summary>PlayRegionParam ID the player is in, as used for matching.</summary>
    [FieldOffset(0x24)]
    [Source("update copies it from the pending value taken from FieldArea, 1D7D30 looks it up as a play region")]
    public int PlayRegionId;

    /// <summary>Player position used for distances to signs, messages and ghosts.</summary>
    [FieldOffset(0x28)]
    [Source("update copies it from the pending value, B01640 reads it from the main player")]
    public Vector3 PlayerPosition;

    /// <summary>Radians.</summary>
    [FieldOffset(0x34)]
    [Source("update copies it from the pending value, B01640 takes the Y part of the player's rotation")]
    public float PlayerYaw;

    [FieldOffset(0x3C)]
    [Source("update copies it from the pending value, B01640 reads PlayerGameData's level, 1D7D30 compares it with a sign's level")]
    public int PlayerLevel;

    /// <summary>Becomes MapId at the next update.</summary>
    [FieldOffset(0x40)]
    [Source("B01640 writes it from the player's current block")]
    public int PendingMapId;

    /// <summary>Becomes PlayRegionId at the next update.</summary>
    [FieldOffset(0x48)]
    [Source("B01640 writes it from FieldArea")]
    public int PendingPlayRegionId;

    /// <summary>Becomes PlayerPosition at the next update.</summary>
    [FieldOffset(0x4C)]
    [Source("B01640 writes the main player's position")]
    public Vector3 PendingPlayerPosition;

    /// <summary>Becomes PlayerYaw at the next update.</summary>
    [FieldOffset(0x58)]
    [Source("B01640 writes the main player's rotation Y")]
    public float PendingPlayerYaw;

    /// <summary>Becomes PlayerLevel at the next update.</summary>
    [FieldOffset(0x60)]
    [Source("B01640 writes PlayerGameData's level")]
    public int PendingPlayerLevel;

    /// <summary>Summon signs.</summary>
    [FieldOffset(0x68)]
    [Source("created by 1CD9C0")]
    public CSNetSosDb* SosDb;

    /// <summary>Ghosts of other players that walk by.</summary>
    [FieldOffset(0x70)]
    [Source("created by 1CD9C0")]
    public CSNetWanderingGhostDb* WanderingGhostDb;

    /// <summary>Player messages.</summary>
    [FieldOffset(0x78)]
    [Source("created by 1CD9C0")]
    public CSNetBloodMessageDb* BloodMessageDb;

    /// <summary>Bloodstains and their death replays.</summary>
    [FieldOffset(0x80)]
    [Source("created by 1CD9C0")]
    public CSNetBloodStainDb* BloodStainDb;

    /// <summary>State of the graces.</summary>
    [FieldOffset(0x88)]
    [Source("created by 1CD9C0")]
    public CSNetBonfireDb* BonfireDb;

    /// <summary>Spirit statues of other players.</summary>
    [FieldOffset(0x90)]
    [Source("created by 1CD9C0")]
    public CSNetSpiritualStatueDb* SpiritualStatueDb;

    [FieldOffset(0xA8)]
    [Source("created by 1CD9C0, runs the break-in jobs")]
    public InvasionCtrl* InvasionCtrl;

    [FieldOffset(0xB0)]
    [Source("created by 1CD9C0, holds CSQuickMatchingCtrl and CSBattleRoyalContext")]
    public QuickMatchMan* QuickMatchMan;

    [FieldOffset(0xB8)]
    [Source("created by 1CD9C0, both halves update as CSVisitorMatchingCtrl")]
    public VisitorMatching* VisitorMatching;

    /// <summary>Penalty for leaving sessions early.</summary>
    [FieldOffset(0xC0)]
    [Source("allocated by 1CD9C0")]
    public CSNetPenaltyManager* PenaltyManager;

    /// <summary>Not named yet. Seen: set through 1CB480 to the result of 1EBD430, by DF3270 step "CSSystemStep::STEP_Init_forBootPhase4"; set to argument rcx.</summary>
    [FieldOffset(0xE0)]
    public CSNetMan* Unk_E0;

    [FieldOffset(0xE8)]
    [Source("constructor 1CB480 stores the member function the task calls")]
    public nint TaskFunction;

    /// <summary>When set, everything online counts as coming from the player's own password group. Nothing was found that sets it.</summary>
    [FieldOffset(0xF3)]
    [Source("inferred: only the constructor writes it (0) and the update skips it, A13A50 and A13EF0 then answer \"own group\" without comparing the player's group passwords, 60BB00 picks sosSignSfxId by it")]
    public bool ForceGroupPassword;

    /// <summary>Not named yet. Seen: set to a new object of 30h bytes; passed as rcx to A55980; passed as rcx to A55940.</summary>
    [FieldOffset(0xF8)]
    public CSNetMan_F8* Unk_F8;
}
