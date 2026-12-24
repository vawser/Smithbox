using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSSessionManagerImp. The multiplayer session: creating, joining and leaving it, and the players in it</summary>
[GameClass("CS::CSSessionManagerImp", Vtable = 0x2B9F460, Size = 0x358)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x358)]
public unsafe struct CSSessionManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Platform library's handle of the session, 0 for none.</summary>
    [FieldOffset(0x8)]
    [Source("update stores it when the session has been created or joined, every session call passes it")]
    public int SessionHandle;

    /// <summary>1 creating, 3 hosting, 4 joining, 6 in someone else's session, 7 leaving. The game treats 0, 2 and 5 as no session.</summary>
    [FieldOffset(0xC)]
    [Source("CB4DA0 sets 1, CB5910 sets 3, CB52A0 sets 4, CB5DB0 sets 6, CB1560 sets 7, CB69B0 sets 0")]
    public int SessionState;

    /// <summary>How far the player is into the shared world: 1 joined, 3 summoning started, 4 travel started, 5 loading, 6 playing, 7 leaving for a new map together. A host starts at 6.</summary>
    [FieldOffset(0x10)]
    [Source("CB5DB0 sets 1, CB29F0 sets 3, 5F83A0 sets 4, MoveMapStep sets 5 while loading and 6 when done, CB2A60 sets 7")]
    public int WorldEntryState;

    /// <summary>Seconds an empty session is kept open; -1 for no limit.</summary>
    [FieldOffset(0x14)]
    [Source("update counts it down while hosting alone and calls the event OnRoomTimeOut at 0")]
    public float RoomTimeRemaining;

    [FieldOffset(0x1A)]
    [Source("CB16A9 sets it, update CB2B40 leaves the session right after joining when it is set, MoveMapStep clears it, joining (CB52A0) is refused while set")]
    public bool IsLeaveAfterJoin;

    /// <summary>Leaving and kicking wait until it is cleared.</summary>
    [FieldOffset(0x1E)]
    [Source("MoveMapStep sets it when created and clears it when play starts")]
    public bool IsMapMoving;

    [FieldOffset(0x1F)]
    public byte Unk_1F;

    /// <summary>Leave as soon as creating or joining has finished.</summary>
    [FieldOffset(0x20)]
    [Source("CB1560 sets it when it can't leave because the session is still being made, update leaves once that is over")]
    public bool IsLeaveRequested;

    /// <summary>Handle of the running "create session" request, 0 for none.</summary>
    [FieldOffset(0x24)]
    [Source("CB4DA0 stores the platform request, update polls it and then starts hosting")]
    public int CreateRequest;

    /// <summary>Handle of the running "join session" request, 0 for none.</summary>
    [FieldOffset(0x28)]
    [Source("CB52A0 stores the platform request, update polls it and then enters as a guest")]
    public int JoinRequest;

    /// <summary>Handle of the running "leave session" request, 0 for none.</summary>
    [FieldOffset(0x2C)]
    [Source("CB1560 stores the platform request, update polls it and then clears the session")]
    public int LeaveRequest;

    [FieldOffset(0x30)]
    public CSSessionManager_30* Unk_30;

    [FieldOffset(0x38)]
    [Source("created by the constructor")]
    public CSMapActivateSynchronizer* MapActivateSynchronizer;

    [FieldOffset(0x40)]
    [Source("created by the constructor")]
    public CSVoiceChatManager* VoiceChatManager;

    /// <summary>1 starting, 2 ready, 3 and up failed.</summary>
    [FieldOffset(0x58)]
    [Source("online check CADF80 needs 2 here, CADC40 waits while it is 0 or 1, CADA70 turns 3 and up into an error code")]
    public int SessionServiceState;

    /// <summary>Players in the session including the own one, 0x100 bytes each.</summary>
    [FieldOffset(0x78)]
    [Source("CB5FE0 adds a player who joined, update removes the ones who left")]
    public nint PlayersBegin;

    [FieldOffset(0x80)]
    [Source("end of the same vector")]
    public nint PlayersEnd;

    [FieldOffset(0x88)]
    [Source("CB4F00 reserves MaxPlayers entries")]
    public nint PlayersCapacityEnd;

    /// <summary>vtable of an embedded DLTX::DLInplaceStr&lt;1,64,DLTX::DLCodedStr&lt;1&gt; &gt;, whose own fields aren't traced</summary>
    [FieldOffset(0xA8)]
    public nint DLInplaceStr_1_64_DLCodedStr_1;

    [FieldOffset(0x160)]
    public byte Unk_160;

    [FieldOffset(0x168)]
    public CSSessionManager_168* Unk_168;

    /// <summary>Most players in the session, 6 unless the session was made with another number.</summary>
    [FieldOffset(0x170)]
    [Source("CB4F00 sizes the session by it, sign checks refuse at this number")]
    public int MaxPlayers;

    /// <summary>Player count for the multiplayer scaling of such rows, instead of the current count.</summary>
    [FieldOffset(0x174)]
    [Source("3FAF60 uses it as the player count where MultiPlayCorrectionParam.bOverrideSpEffect is 0, CB5FE0 sends it to each player who joins")]
    public int OtherPlayerCountOverride;

    [FieldOffset(0x180)]
    [Source("created by the constructor")]
    public CSPlayerDataMan* PlayerDataMan;

    [FieldOffset(0x188)]
    public CSSessionManager_188* Unk_188;

    [FieldOffset(0x190)]
    public ulong Unk_190;

    [FieldOffset(0x198)]
    public FD4Time FD4Time;

    [FieldOffset(0x1A8)]
    public FD4Time FD4Time_1A8;

    [FieldOffset(0x1B8)]
    [Source("created by the constructor")]
    public CSSessionQos* SessionQos;

    [FieldOffset(0x1C1)]
    public byte Unk_1C1;

    /// <summary>Seconds until the player is sent home; negative when not running.</summary>
    [FieldOffset(0x1C4)]
    [Source("update sets it to 0 on a session event with code 81040007, counts it down and calls the event OnBeKickOut below 0")]
    public float KickOutRemaining;

    [FieldOffset(0x1CC)]
    public float Unk_1CC;

    [FieldOffset(0x1D4)]
    public float Unk_1D4;

    [FieldOffset(0x1D8)]
    public float Unk_1D8;

    [FieldOffset(0x1F8)]
    [Source("constructor stores this object with the task's function")]
    public CSSessionManager* Task1Owner;

    [FieldOffset(0x200)]
    [Source("constructor stores the member function the task calls")]
    public nint Task1Function;

    [FieldOffset(0x220)]
    [Source("constructor stores this object with the task's function")]
    public CSSessionManager* Task2Owner;

    [FieldOffset(0x228)]
    [Source("constructor stores the member function the task calls")]
    public nint Task2Function;

    [FieldOffset(0x230)]
    public byte Unk_230;

    [FieldOffset(0x238)]
    public ulong Unk_238;

    [FieldOffset(0x240)]
    public ulong Unk_240;

    [FieldOffset(0x248)]
    public ulong Unk_248;

    [FieldOffset(0x253)]
    public byte Unk_253;

    [FieldOffset(0x254)]
    public byte Unk_254;

    [FieldOffset(0x255)]
    public byte Unk_255;

    [FieldOffset(0x256)]
    public byte Unk_256;

    [FieldOffset(0x257)]
    public byte Unk_257;

    [FieldOffset(0x25C)]
    public uint Unk_25C;

    [FieldOffset(0x260)]
    public ulong Unk_260;

    [FieldOffset(0x268)]
    public ulong Unk_268;

    [FieldOffset(0x270)]
    public ulong Unk_270;

    [FieldOffset(0x2A0)]
    public DLPlainLightMutex DLPlainLightMutex;

    [FieldOffset(0x2D0)]
    public float Unk_2D0;

    [FieldOffset(0x2D4)]
    public float Unk_2D4;

    [FieldOffset(0x2D8)]
    public ulong Unk_2D8;

    [FieldOffset(0x2EC)]
    public ushort Unk_2EC;

    /// <summary>List of recent session errors, newest first.</summary>
    [FieldOffset(0x2F8)]
    [Source("update CB2B40 puts the code of each lost connection event in front, hosting (CB5910) and joining (CB52A0) empty the list")]
    public nint RecentErrorsHead;

    /// <summary>Number of entries in the list, 12 at most.</summary>
    [FieldOffset(0x300)]
    [Source("update CB2B40 drops the oldest at 12")]
    public long RecentErrorCount;

    [FieldOffset(0x330)]
    public ulong Unk_330;

    [FieldOffset(0x338)]
    public ulong Unk_338;
}
