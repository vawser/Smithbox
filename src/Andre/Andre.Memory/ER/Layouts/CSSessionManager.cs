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

    /// <summary>The host takes no more players.</summary>
    [FieldOffset(0x18)]
    [Source("CB16C0 sets it and removes the guests, CB5FE0 tests it when someone joins, creating CB4DA0 and joining CB52A0 clear it")]
    public bool IsClosedToJoins;

    [FieldOffset(0x1A)]
    [Source("CB16A9 sets it, update CB2B40 leaves the session right after joining when it is set, MoveMapStep clears it, joining (CB52A0) is refused while set")]
    public bool IsLeaveAfterJoin;

    /// <summary>The session was just made and nobody has joined yet.</summary>
    [FieldOffset(0x1B)]
    [Source("CB4DA0 sets it when a session is created, update CB2B40 clears it once more than one member is there or the player no longer hosts")]
    public bool IsNewRoom;

    /// <summary>Clearing up after a session waits for a cutscene or a map change to end.</summary>
    [FieldOffset(0x1C)]
    [Source("CB6B00 sets it when the leftovers of a session can't be cleared yet, update CB2B40 tries again until it is done")]
    public bool IsCleanupPending;

    /// <summary>Leaving and kicking wait until it is cleared.</summary>
    [FieldOffset(0x1E)]
    [Source("MoveMapStep sets it when created and clears it when play starts")]
    public bool IsMapMoving;

    /// <summary>The other side has told that the session ends.</summary>
    [FieldOffset(0x1F)]
    [Source("update CB2B40 sets it when packet 1D arrives (C9D240), 5A0FF0 tests and clears it and ends the session with result 104")]
    public bool HasSessionEndNotice;

    /// <summary>Leave as soon as creating or joining has finished.</summary>
    [FieldOffset(0x20)]
    [Source("CB1560 sets it when it can't leave because the session is still being made, update leaves once that is over")]
    public bool IsLeaveRequested;

    /// <summary>Updates left until the session is dropped after a service error; 0 for none.</summary>
    [FieldOffset(0x21)]
    [Source("CB18F0 sets 2 when the session service fails, update CB2B40 counts it down and then drops the session")]
    public byte ServiceErrorDelay;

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

    /// <summary>Which player looks after which map block.</summary>
    [FieldOffset(0x30)]
    [Source("constructor stores it, CB1810 and CB1880 add and remove a map block through it")]
    public MapOwnerTable* MapOwners;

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

    [FieldOffset(0x70)]
    [Source("first member of the vector of players at 78")]
    public nint PlayersAllocator;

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

    /// <summary>The host as the platform library knows them, while in someone else's session.</summary>
    [FieldOffset(0x90)]
    [Source("a new guest reads the data packet 7 of the host from it in C9E4C0, CB24D0 sends to it, clean-up CB69B0 lets go of it through 23F5D30")]
    public nint HostPlayer;

    /// <summary>User ID of the host while in someone else's session.</summary>
    [FieldOffset(0xA0)]
    [Source("25F8E0 returns this place as the user ID of a player entry, clean-up 23F5D30 empties it")]
    public ulong HostUserId;

    /// <summary>vtable of an embedded DLTX::DLInplaceStr&lt;1,64,DLTX::DLCodedStr&lt;1&gt; &gt;, whose own fields aren't traced</summary>
    [FieldOffset(0xA8)]
    public nint DLInplaceStr_1_64_DLCodedStr_1;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x160)]
    public byte Unk_160;

    /// <summary>Numbers of players by user ID.</summary>
    [FieldOffset(0x168)]
    [Source("4C8A80 empties it when hosting starts and in the clean-up CB6B00")]
    public PlayerNumberTable* PlayerNumbers;

    /// <summary>Most players in the session, 6 unless the session was made with another number.</summary>
    [FieldOffset(0x170)]
    [Source("CB4F00 sizes the session by it, sign checks refuse at this number")]
    public int MaxPlayers;

    /// <summary>Player count for the multiplayer scaling of such rows, instead of the current count.</summary>
    [FieldOffset(0x174)]
    [Source("3FAF60 uses it as the player count where MultiPlayCorrectionParam.bOverrideSpEffect is 0, CB5FE0 sends it to each player who joins")]
    public int OtherPlayerCountOverride;

    /// <summary>OtherPlayerCountOverride follows the number of players; off during a boss fight, so that the number stays.</summary>
    [FieldOffset(0x178)]
    [Source("update CB2B40 counts OtherPlayerCountOverride anew only while it is set; 255AB0 clears it at the start of a boss fight, 257C90 sets it at the end")]
    public bool IsPlayerCountUpdated;

    [FieldOffset(0x180)]
    [Source("created by the constructor")]
    public CSPlayerDataMan* PlayerDataMan;

    /// <summary>Brings the player back into the area of the shared session.</summary>
    [FieldOffset(0x188)]
    [Source("constructor stores it, clean-up CB6B00 resets it")]
    public StayInAreaWarp* StayInAreaWarp;

    /// <summary>Watches the start and the end of the host mode and takes its item.</summary>
    [FieldOffset(0x190)]
    [Source("constructor stores what C98BE0 makes, update runs C98EE0 with it, which takes GameSystemCommonParam.hostModeCostItemId")]
    public nint HostModeWatcher;

    [FieldOffset(0x198)]
    public FD4Time FD4Time;

    [FieldOffset(0x1A8)]
    public FD4Time FD4Time_1A8;

    [FieldOffset(0x1B8)]
    [Source("created by the constructor")]
    public CSSessionQos* SessionQos;

    /// <summary>Updates left after waiting for a session to be joined; 0 when none.</summary>
    [FieldOffset(0x1C0)]
    [Source("JoinSessionWaitJob A24480 sets 10, update CB2B40 lowers it by one while a session runs")]
    public byte JoinWaitUpdates;

    /// <summary>How the players leave for the new map: true in all cases but the one from 5F3950.</summary>
    [FieldOffset(0x1C1)]
    [Source("argument of CB2A60, which starts leaving for a new map with WorldEntryState 7, MoveMapStep AF82E0 reads it")]
    public bool IsMovingTogether;

    /// <summary>Seconds until the player is sent home; negative when not running.</summary>
    [FieldOffset(0x1C4)]
    [Source("update sets it to 0 on a session event with code 81040007, counts it down and calls the event OnBeKickOut below 0")]
    public float KickOutRemaining;

    /// <summary>Seconds towards the next of the 15 network sends a second.</summary>
    [FieldOffset(0x1CC)]
    [Source("CB7EB0 adds the frame time and starts again at 0.067, the send checks CB1300, CB1360 and CB1380 all need it")]
    public float SendTimerFifteenth;

    /// <summary>Seconds since the last send of data sent once a second.</summary>
    [FieldOffset(0x1D0)]
    [Source("CB7EB0 counts it up and starts again at 1")]
    public float SendTimerOneSecond;

    /// <summary>Seconds since the last send of data sent every 3 seconds.</summary>
    [FieldOffset(0x1D4)]
    [Source("CB7EB0 counts it up and starts again at 3, CB1300 tests it")]
    public float SendTimerThreeSeconds;

    /// <summary>Seconds since the last send of data sent every 5 seconds.</summary>
    [FieldOffset(0x1D8)]
    [Source("CB7EB0 counts it up and starts again at 5, CB1380 tests it")]
    public float SendTimerFiveSeconds;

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

    /// <summary>Which set of enemies in the spirit ash table is used for the player's own; FFh for none.</summary>
    [FieldOffset(0x230)]
    [Source("inferred: C9E4C0 stores it through CB2610 from the host's data, CB0870 gives it to the spirit ash code 4BAF80, which takes only 0 to 5")]
    public byte HostSpiritAshNumber;

    /// <summary>Object with the key for the ciphers of a session.</summary>
    [FieldOffset(0x238)]
    [Source("CB4D60 makes it")]
    public nint CipherKey;

    /// <summary>First of the two ciphers of the session's messages.</summary>
    [FieldOffset(0x240)]
    [Source("CB7980 makes it with the key at 238, CB4F00 hands it to the session settings, clean-up CB69B0 deletes it")]
    public nint FirstCipher;

    /// <summary>Second of the two ciphers of the session's messages.</summary>
    [FieldOffset(0x248)]
    [Source("CB7980 makes it with the key at 238, CB4F00 hands it to the session settings, clean-up CB69B0 deletes it")]
    public nint SecondCipher;

    /// <summary>Test switch: every player counts as blocked.</summary>
    [FieldOffset(0x253)]
    [Source("C9F440 gives the same answer when it is set as for a player on the block list; nothing sets it")]
    public bool IsBlockTest;

    /// <summary>Test switch: goes on hosting by itself.</summary>
    [FieldOffset(0x254)]
    [Source("B01E60 starts the host mode (CB20D0) every 10 seconds while it is set; nothing sets it")]
    public bool IsHostModeTest;

    /// <summary>Test switch: goes on joining and leaving sessions by itself.</summary>
    [FieldOffset(0x255)]
    [Source("B01E60 places or uses signs in turn every 15 seconds while it is set and leaves a session after 15 seconds; nothing sets it")]
    public bool IsSessionTest;

    /// <summary>Test switch: leaves each session soon after joining.</summary>
    [FieldOffset(0x256)]
    [Source("B01E60 leaves someone else's session after 3 seconds while it is set; nothing sets it")]
    public bool IsLeaveTest;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x257)]
    public byte Unk_257;

    /// <summary>Most players in a new session, in place of the usual number; 1 or less for no change.</summary>
    [FieldOffset(0x25C)]
    [Source("CB4F00 uses it in place of the wanted number when it is above 1")]
    public int MaxPlayersOverride;

    [FieldOffset(0x260)]
    [Source("first member of the vector at 268")]
    public nint DelayedPacketsAllocator;

    /// <summary>Packets held back to act like a slow connection, 28h bytes each: receiver, data, size, packet ID, kind and when to send.</summary>
    [FieldOffset(0x268)]
    [Source("CB2130 adds a packet here in place of sending it while MaxSendDelaySetting is above 0, update CB2B40 sends the ones that are due")]
    public nint DelayedPacketsBegin;

    [FieldOffset(0x270)]
    [Source("end of the same vector")]
    public nint DelayedPacketsEnd;

    [FieldOffset(0x278)]
    [Source("vector end of storage")]
    public nint DelayedPacketsCapacityEnd;

    /// <summary>Random numbers for the delays.</summary>
    [FieldOffset(0x290)]
    [Source("CB2130 draws the delay between MinSendDelay and MaxSendDelay with it")]
    public nint SendDelayRandom;

    /// <summary>Shortest delay of a held back packet, in seconds.</summary>
    [FieldOffset(0x298)]
    [Source("CB2130 copies it from MinSendDelaySetting when it holds a packet back")]
    public float MinSendDelay;

    /// <summary>Longest delay of a held back packet, in seconds.</summary>
    [FieldOffset(0x29C)]
    [Source("CB2130 copies it from MaxSendDelaySetting and keeps it above the shortest")]
    public float MaxSendDelay;

    [FieldOffset(0x2A0)]
    public DLPlainLightMutex DLPlainLightMutex;

    /// <summary>Shortest delay asked for, in seconds.</summary>
    [FieldOffset(0x2D0)]
    [Source("CB2130 reads it; nothing sets it but the constructor")]
    public float MinSendDelaySetting;

    /// <summary>Longest delay asked for, in seconds; 0 sends at once.</summary>
    [FieldOffset(0x2D4)]
    [Source("CB2130 holds packets back only while it is above 0; nothing sets it but the constructor")]
    public float MaxSendDelaySetting;

    /// <summary>Packets waiting to be read, for debugging: 12 bytes per packet ID with their number, their bytes and the most bytes. Null unless switched on.</summary>
    [FieldOffset(0x2D8)]
    [Source("5527A0A makes it when a session starts with IsReceiveStatsOn, CB1760 (4CE678F) adds each packet that arrives")]
    public nint ReceiveStats;

    /// <summary>Bytes received and not read yet. Only counted while the statistics are on.</summary>
    [FieldOffset(0x2E4)]
    [Source("CB1760 (5333C9E) adds the size of each packet that arrives")]
    public int WaitingReceiveBytes;

    /// <summary>Most bytes that waited at once.</summary>
    [FieldOffset(0x2E8)]
    [Source("CB1760 (312C34) keeps the highest value of the waiting bytes in it")]
    public int PeakReceiveBytes;

    /// <summary>Collect receive statistics from the next session on.</summary>
    [FieldOffset(0x2EC)]
    [Source("55E2EC1 copies it to the next byte when a session is made or joined")]
    public bool IsReceiveStatsWanted;

    /// <summary>Receive statistics are collected in this session.</summary>
    [FieldOffset(0x2ED)]
    [Source("CB1760 counts a packet only while it is set (595D9E5)")]
    public bool IsReceiveStatsOn;

    [FieldOffset(0x2F0)]
    [Source("first member of the list at 2F8")]
    public nint RecentErrorsAllocator;

    /// <summary>List of recent session errors, newest first.</summary>
    [FieldOffset(0x2F8)]
    [Source("update CB2B40 puts the code of each lost connection event in front, hosting (CB5910) and joining (CB52A0) empty the list")]
    public nint RecentErrorsHead;

    /// <summary>Number of entries in the list, 12 at most.</summary>
    [FieldOffset(0x300)]
    [Source("update CB2B40 drops the oldest at 12")]
    public long RecentErrorCount;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; tested for 0.</summary>
    [FieldOffset(0x330)]
    public ulong Unk_330;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x338)]
    public ulong Unk_338;
}
