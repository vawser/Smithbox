using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSSessionManagerImp. The multiplayer session of an expedition: creating, joining and leaving it, and the players in it</summary>
[GameClass("CS::CSSessionManagerImp", Vtable = 0x2CA1FD0, Size = 0x860)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x860)]
public unsafe struct CSSessionManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Platform library's handle of the session, 0 for none.</summary>
    [FieldOffset(0x8)]
    [Source("update DF2A20 stores it when the session has been created or joined, every session call passes it")]
    public int SessionHandle;

    /// <summary>1 creating, 3 hosting, 4 joining, 6 in someone else's session, 7 leaving. The game treats 0, 2 and 5 as no session.</summary>
    [FieldOffset(0xC)]
    [Source("joining DF0F70 sets 4 or on failure 5, leaving DF1180 sets 7, cleanup DF61E0 sets 0")]
    public int SessionState;

    /// <summary>How far the player is into the shared world: 1 joined, 2 waiting for the host's data, 3 first synchronization outside the matching, 4 synchronized and waiting for the settings of the expedition, 5 settings known, 6 playing, 7 leaving for a new map together, 8 being sent home. A host starts at 4.</summary>
    [FieldOffset(0x10)]
    [Source("joining sets 1 (DF5930), hosting 4 (DF5500), update DF2A20 goes through 2, 3, 4 and 5, 6 is set by DF2A20 and DF2900, 7 by DF28E0, 8 by DF2910, the cleanup DF6350 sets 0")]
    public int WorldEntryState;

    /// <summary>Seconds an empty session is kept open; -1 for no limit.</summary>
    [FieldOffset(0x14)]
    [Source("update DF2A20 counts it down while hosting alone with the byte at 1F set and leaves the session at 0")]
    public float RoomTimeRemaining;

    /// <summary>The host takes no more players.</summary>
    [FieldOffset(0x18)]
    [Source("DF14E0 sets it and removes the guests, DF5AE0 then turns away everyone who joins; joining and the cleanup clear it")]
    public bool IsClosedToJoins;

    /// <summary>A session that is still being joined is left at once.</summary>
    [FieldOffset(0x19)]
    [Source("MoveMapStep C37850 sets it and C347D0 clears it, update DF2A20 leaves the session right after joining when it is set, joining DF0F70 is refused while set")]
    public bool IsLeaveAfterJoin;

    /// <summary>Clearing up after a session waits for a cutscene or a map change to end.</summary>
    [FieldOffset(0x1A)]
    [Source("DF6350 sets it when the leftovers of a session can't be cleared yet, update DF2A20 tries again until it is done")]
    public bool IsCleanupPending;

    /// <summary>The event for being removed from a session still has to be called.</summary>
    [FieldOffset(0x1B)]
    [Source("update DF2A20 sets it when KickOutRemaining runs out while the player is still in the shared world and calls the event once that is over")]
    public bool IsKickOutEventPending;

    /// <summary>Clearing up after a session waits until it is cleared.</summary>
    [FieldOffset(0x1C)]
    [Source("MoveMapStep C30295 sets it when created, C3154F and C35950 clear it")]
    public bool IsMapMoving;

    /// <summary>Leave as soon as creating or joining has finished.</summary>
    [FieldOffset(0x1D)]
    [Source("DF1180 sets it when it can't leave because the session is still being made, update DF2A20 leaves once that is over")]
    public bool IsLeaveRequested;

    /// <summary>True when data for everyone is sent to each player on his own.</summary>
    [FieldOffset(0x1E)]
    [Source("DF4830 sets it with a flag of the session's settings; DF1F20 then sends to every player in turn instead of once to the group")]
    public bool SendsToEachPlayer;

    [FieldOffset(0x1F)]
    public byte Unk_1F;

    /// <summary>Updates left until the session is dropped after a service error; 0 for none.</summary>
    [FieldOffset(0x20)]
    [Source("DF18F0 sets 2 when the session service fails, update DF2A20 counts it down and then drops the session")]
    public byte ServiceErrorDelay;

    /// <summary>Handle of the running "create session" request, 0 for none.</summary>
    [FieldOffset(0x24)]
    [Source("update DF2A20 polls it, then starts hosting DF5500")]
    public int CreateRequest;

    /// <summary>Handle of the running "join session" request, 0 for none.</summary>
    [FieldOffset(0x28)]
    [Source("DF0F70 stores the platform request, update DF2A20 polls it and then enters as a guest DF5930")]
    public int JoinRequest;

    /// <summary>Handle of the running "leave session" request, 0 for none.</summary>
    [FieldOffset(0x2C)]
    [Source("DF1180 stores the platform request, update DF2A20 polls it and then clears the session")]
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
    [Source("index into the table of result codes in DEC690: 0 and 1 are 2001 and 2000, 2 is 1000, the rest are errors of 3000 and up")]
    public int SessionServiceState;

    /// <summary>Players in the session including the own one, 0xF0 bytes each.</summary>
    [FieldOffset(0x78)]
    [Source("DF5AE0 adds a player who joined, update DF2A20 removes the ones who left")]
    public nint PlayersBegin;

    [FieldOffset(0x80)]
    [Source("end of the same vector")]
    public nint PlayersEnd;

    [FieldOffset(0x88)]
    [Source("DF4830 reserves MaxPlayers entries")]
    public nint PlayersCapacityEnd;

    /// <summary>User ID of the host while in someone else's session.</summary>
    [FieldOffset(0xA0)]
    [Source("item code 57D640 compares it with the owner of an item, DF1F20 reads the messages that came from it, the cleanup DF61E0 empties it")]
    public ulong HostUserId;

    /// <summary>vtable of an embedded DLTX::DLInplaceStr&lt;1,64,DLTX::DLCodedStr&lt;1&gt; &gt;, whose own fields aren't traced</summary>
    [FieldOffset(0xA8)]
    public nint DLInplaceStr_1_64_DLCodedStr_1;

    [FieldOffset(0x160)]
    public byte Unk_160;

    /// <summary>Numbers of up to three players by user ID, so that a player who comes back keeps the number.</summary>
    [FieldOffset(0x168)]
    [Source("DF1460 fills it with the user ID and number of each player, DF5AE0 looks a new player up in it")]
    public CSSessionManager_168* PlayerNumbers;

    /// <summary>Most players in the session, 3.</summary>
    [FieldOffset(0x170)]
    [Source("DF4830 sizes the session by it, constructor sets 3")]
    public int MaxPlayers;

    [FieldOffset(0x178)]
    [Source("created by the constructor DEE0F0")]
    public CSPlayerDataMan* PlayerDataMan;

    /// <summary>vtable of an embedded FD4::FD4Time, whose own fields aren't traced</summary>
    [FieldOffset(0x180)]
    public nint FD4Time;

    /// <summary>vtable of an embedded FD4::FD4Time, whose own fields aren't traced</summary>
    [FieldOffset(0x190)]
    public nint FD4Time_190;

    [FieldOffset(0x1A0)]
    [Source("created by the constructor")]
    public CSSessionQos* SessionQos;

    [FieldOffset(0x1A8)]
    public byte Unk_1A8;

    /// <summary>Seconds until the player is sent home; negative when not running.</summary>
    [FieldOffset(0x1AC)]
    [Source("update DF2A20 sets it to 0 on a session event with code 81040007, counts it down and calls the kick out event below 0")]
    public float KickOutRemaining;

    [FieldOffset(0x1B4)]
    public uint Unk_1B4;

    /// <summary>Brings the state of players who join in line with the host's.</summary>
    [FieldOffset(0x1B8)]
    [Source("created by the constructor DEE0F0, update DF2A20 runs it")]
    public CSInitSyncStep* InitSyncStep;

    /// <summary>State of the platform service that failed last, 0 for none.</summary>
    [FieldOffset(0x1C0)]
    [Source("DF18F0 stores the state of the failed service, update DF2A20 passes it to the log of players who left DF71A0")]
    public int ServiceErrorState;

    /// <summary>vtable of an embedded CS::CSFixedList&lt;CS::CSSessionManagerImp::MEMBER_LEAVE_INFO_FOR_SERVER_LOG,30&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x1C8)]
    public nint FixedList_MEMBER_LEAVE_INFO_FOR_SERVER_LOG_30;

    [FieldOffset(0x1F0)]
    public byte Unk_1F0;

    [FieldOffset(0x218)]
    public byte Unk_218;

    [FieldOffset(0x240)]
    public byte Unk_240;

    [FieldOffset(0x268)]
    public byte Unk_268;

    [FieldOffset(0x290)]
    public byte Unk_290;

    [FieldOffset(0x2B8)]
    public byte Unk_2B8;

    [FieldOffset(0x684)]
    public uint Unk_684;

    [FieldOffset(0x688)]
    public ulong Unk_688;

    [FieldOffset(0x6A0)]
    public ulong Unk_6A0;

    [FieldOffset(0x6B8)]
    public ulong Unk_6B8;

    /// <summary>Seconds towards the next of the 15 network sends a second.</summary>
    [FieldOffset(0x6C0)]
    [Source("DF4A30 adds the frame time and takes off 1/15 when it is reached")]
    public float SendTimerFifteenth;

    /// <summary>Seconds since the last send of data sent three times a second.</summary>
    [FieldOffset(0x6C4)]
    [Source("DF4A30 counts it up and starts again at 1/3, DF0DA0 tests it")]
    public float SendTimerThird;

    /// <summary>Seconds since the last send of data sent once a second.</summary>
    [FieldOffset(0x6C8)]
    [Source("DF4A30 counts it up and starts again at 1, DF0D70 tests it")]
    public float SendTimerOneSecond;

    /// <summary>Seconds since the last send of data sent every 3 seconds.</summary>
    [FieldOffset(0x6CC)]
    [Source("DF4A30 counts it up and starts again at 3, DF0D40 tests it")]
    public float SendTimerThreeSeconds;

    /// <summary>Seconds since the last send of data sent every 5 seconds.</summary>
    [FieldOffset(0x6D0)]
    [Source("DF4A30 counts it up and starts again at 5, DF0DD0 tests it")]
    public float SendTimerFiveSeconds;

    [FieldOffset(0x6F0)]
    [Source("constructor stores this object with the task's function")]
    public CSSessionManager* Task1Owner;

    [FieldOffset(0x6F8)]
    [Source("constructor stores the member function the task calls")]
    public nint Task1Function;

    [FieldOffset(0x718)]
    [Source("constructor stores this object with the task's function")]
    public CSSessionManager* Task2Owner;

    [FieldOffset(0x720)]
    [Source("constructor stores the member function the task calls")]
    public nint Task2Function;

    /// <summary>Key object for the encryption of the session's network data.</summary>
    [FieldOffset(0x728)]
    [Source("DF47F0 creates it, DF6E70 builds both ciphers from it")]
    public nint CipherKey;

    /// <summary>One of the two cipher objects of the network session. The other one is SecondCipher; which of them encrypts isn't settled.</summary>
    [FieldOffset(0x730)]
    [Source("DF6E70 creates it as \"AES/CTRNW/Null/Null\", DF4830 hands it to the network session, DF61E0 deletes it")]
    public nint FirstCipher;

    /// <summary>The other cipher object of the network session.</summary>
    [FieldOffset(0x738)]
    [Source("DF6E70 creates it as \"AES/CTRNW/Null/Null\", DF4830 hands it to the network session, DF61E0 deletes it")]
    public nint SecondCipher;

    [FieldOffset(0x743)]
    public byte Unk_743;

    [FieldOffset(0x744)]
    public ushort Unk_744;

    [FieldOffset(0x750)]
    public ulong Unk_750;

    [FieldOffset(0x758)]
    public ulong Unk_758;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x790)]
    public nint DLNonCopyable;

    /// <summary>Packets waiting to be read, for debugging: 12 bytes per message type with the count, the bytes and the most bytes. Null unless switched on.</summary>
    [FieldOffset(0x7C8)]
    [Source("DF1A80 makes it, DF1560 adds each packet that arrives and DF6DA0 takes off each one that is read")]
    public nint ReceiveStats;

    /// <summary>Bytes received and not read yet. Only counted while the statistics are on.</summary>
    [FieldOffset(0x7D4)]
    [Source("DF1560 raises it when a packet arrives, DF6DA0 lowers it when one is read")]
    public int WaitingReceiveBytes;

    /// <summary>Most bytes that waited at once.</summary>
    [FieldOffset(0x7D8)]
    [Source("DF1560 keeps the highest value of the waiting bytes")]
    public int PeakReceiveBytes;

    /// <summary>Collect receive statistics from the next session on.</summary>
    [FieldOffset(0x7DC)]
    [Source("DF1A80 copies it at the start of a session")]
    public bool IsReceiveStatsWanted;

    /// <summary>Receive statistics are collected in this session.</summary>
    [FieldOffset(0x7DD)]
    [Source("DF1560 and DF6DA0 count only while it is set")]
    public bool IsReceiveStatsOn;

    [FieldOffset(0x7E0)]
    public ulong Unk_7E0;

    /// <summary>List of recent session errors, newest first.</summary>
    [FieldOffset(0x7E8)]
    [Source("DF4580 puts the code of each failed request and lost connection in front, joining DF0F70 empties the list")]
    public nint RecentErrorsHead;

    /// <summary>Number of entries in the list, 6 at most.</summary>
    [FieldOffset(0x7F0)]
    [Source("DF4580 drops the oldest at 6")]
    public long RecentErrorCount;

    [FieldOffset(0x820)]
    public ulong Unk_820;

    [FieldOffset(0x828)]
    public ulong Unk_828;
}
