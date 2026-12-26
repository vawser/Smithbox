using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::FrpgSessionManagerImp. The multiplayer session as the game sees it: members, their packets and how far a joining player is. Sekiro never starts one by itself</summary>
[GameClass("NS_SPRJ::FrpgSessionManagerImp", Vtable = 0x29F9E88, Size = 0x1B8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1B8)]
public unsafe struct SessionMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The manager has been set up.</summary>
    [FieldOffset(0x8)]
    [Source("8E43A0 sets it, 8E3DB0 clears it")]
    public bool IsInitialized;

    /// <summary>Errors of the matching service count.</summary>
    [FieldOffset(0xA)]
    [Source("DFF200 sets it, 8E6E50 clears it, 8E4820 reports an error of the matching service only while it is set")]
    public bool IsServiceErrorWatched;

    /// <summary>Most players in a session.</summary>
    [FieldOffset(0xC)]
    [Source("constructor 8E0C00 sets 6, creating a session 1072030 gets it, 9B0C80 compares the party with it")]
    public int MaxPlayers;

    /// <summary>Player data of the session's members.</summary>
    [FieldOffset(0x10)]
    [Source("constructor 8E0C00 creates it")]
    public DsPlayerDataMan* PlayerDataMan;

    /// <summary>Next number for a new member.</summary>
    [FieldOffset(0x18)]
    [Source("BF4D90 hands it out and raises it, starts again after 7FFFh")]
    public int NextMemberNumber;

    [FieldOffset(0x48)]
    [Source("first member of the list 8E1C60 adds to")]
    public nint MemberPacketsAllocator;

    /// <summary>List of the stored packets of each member.</summary>
    [FieldOffset(0x50)]
    [Source("8E1C60 adds a packet store for each member, 8E1DB0 empties it")]
    public nint MemberPacketsHead;

    [FieldOffset(0x58)]
    [Source("8E1DB0 empties the list until it is 0")]
    public long MemberPacketsCount;

    [FieldOffset(0x60)]
    [Source("first member of the list 8E6840 adds to")]
    public nint UnsentMembersAllocator;

    /// <summary>List of members with packets that still have to be sent.</summary>
    [FieldOffset(0x68)]
    [Source("8E6840 adds a member whose packet couldn't be sent, 8E69D0 sends it again")]
    public nint UnsentMembersHead;

    [FieldOffset(0x70)]
    [Source("8E6840 raises it, 8E69D0 lowers it")]
    public long UnsentMemberCount;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 8E1410.</summary>
    [FieldOffset(0x78)]
    public ulong Unk_78;

    /// <summary>Not named yet. Seen: set to the result of 8E8820; compared with ; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x80)]
    public ulong Unk_80;

    [FieldOffset(0x90)]
    [Source("first member of the list 8E5230 fills")]
    public nint AwaitedMembersAllocator;

    /// <summary>List of members the player still has to connect to.</summary>
    [FieldOffset(0x98)]
    [Source("8E5230 fills it after joining, update 8E77E0 takes out the ones that are connected")]
    public nint AwaitedMembersHead;

    [FieldOffset(0xA0)]
    [Source("update 8E77E0 sets WorldEntryState 2 once it is 0")]
    public long AwaitedMemberCount;

    [FieldOffset(0xA8)]
    [Source("first member of the list 8E65E0 adds to")]
    public nint JoiningMembersAllocator;

    /// <summary>List of members the host hasn't let into the world yet.</summary>
    [FieldOffset(0xB0)]
    [Source("8E65E0 adds a member who joined, 8E64C0 takes one out")]
    public nint JoiningMembersHead;

    [FieldOffset(0xB8)]
    [Source("9A8A10 adds it to the number of players")]
    public long JoiningMemberCount;

    [FieldOffset(0xC0)]
    [Source("first member of the list at C8, constructor 8E0C00")]
    public nint ConnectedMembersAllocator;

    /// <summary>List of the connected members.</summary>
    [FieldOffset(0xC8)]
    [Source("update 8E77E0 goes through it")]
    public nint ConnectedMembersHead;

    [FieldOffset(0xD0)]
    [Source("constructor 8E0C00 sets 0 with the list")]
    public long ConnectedMemberCount;

    /// <summary>How far the player is into the shared world: 0 none, 1 joined and connecting, 2 waiting for the host, 3 joining started, 4 travelling, 5 in the world or hosting.</summary>
    [FieldOffset(0xDC)]
    [Source("8E5230 sets 1, update 8E77E0 sets 2, 8E77C0 sets 3, 8E77B0 sets 4, 8E4DE0 and 8E7750 set 5")]
    public int WorldEntryState;

    /// <summary>Bytes sent in the running second.</summary>
    [FieldOffset(0xE0)]
    [Source("8E6FA0 adds the size of each packet, update 8E77E0 starts again each second")]
    public int SentBytes;

    /// <summary>Bytes received in the running second.</summary>
    [FieldOffset(0xE4)]
    [Source("8E60C0 adds the size of each packet, update 8E77E0 starts again each second")]
    public int ReceivedBytes;

    /// <summary>Bytes sent in the last full second.</summary>
    [FieldOffset(0xE8)]
    [Source("update 8E77E0 copies SentBytes to it each second")]
    public int SentBytesPerSecond;

    /// <summary>Bytes received in the last full second.</summary>
    [FieldOffset(0xEC)]
    [Source("update 8E77E0 copies ReceivedBytes to it each second")]
    public int ReceivedBytesPerSecond;

    /// <summary>Seconds of the running second.</summary>
    [FieldOffset(0xF0)]
    [Source("update 8E77E0 adds the frame time and starts again at 1")]
    public float TrafficTimer;

    /// <summary>Not named yet. Seen: set to a new object of 6Ch bytes; compared with 0; passed as rcx to 8D2890.</summary>
    [FieldOffset(0x100)]
    public nint Unk_100;

    /// <summary>Players the user has blocked on the platform.</summary>
    [FieldOffset(0x108)]
    [Source("constructor 8E0C00 creates it")]
    public FrpgBlockPlayerList* BlockPlayerList;

    /// <summary>Seconds an empty session is kept open; -1 for no limit.</summary>
    [FieldOffset(0x110)]
    [Source("update 8E77E0 counts it down while hosting alone and calls the event OnRoomTimeOut at 0, 8E76A0 raises it")]
    public float RoomTimeRemaining;

    /// <summary>The connection can't be used for a session now.</summary>
    [FieldOffset(0x114)]
    [Source("8E47F0 answers \"can't play online\" while it is set")]
    public bool IsConnectionUnavailable;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x115)]
    public byte Unk_115;

    /// <summary>The system was suspended a moment ago.</summary>
    [FieldOffset(0x118)]
    [Source("update 8E77E0 stores the answer of CSPlatformNetworkMan (106A360), 77C8D0 reads it")]
    public bool IsSuspended;

    /// <summary>Clearing up after a session still has to be done.</summary>
    [FieldOffset(0x11C)]
    [Source("8E5B70 sets it when the leftovers of a session can't be cleared yet")]
    public bool IsCleanupPending;

    /// <summary>The game is moving to another map.</summary>
    [FieldOffset(0x11D)]
    [Source("MoveMapStep A6F060 sets it when created, A6D490 and A6F8A0 clear it, 666810 tests it")]
    public bool IsMapMoving;

    /// <summary>The other side has told that the session ends.</summary>
    [FieldOffset(0x11F)]
    [Source("update 8E77E0 sets it when the packet arrives (8D82F0), 69DF90 tests and clears it")]
    public bool HasSessionEndNotice;

    [FieldOffset(0x120)]
    [Source("first member of the list 8E6650 adds to")]
    public nint LastMemberIdsAllocator;

    /// <summary>List of the user IDs of the last session members, 16 bytes each.</summary>
    [FieldOffset(0x128)]
    [Source("8E6650 adds the user ID of a member who left and keeps 2, 8E1D40 empties it")]
    public nint LastMemberIdsHead;

    [FieldOffset(0x130)]
    [Source("8E6650 drops the oldest above 2")]
    public long LastMemberIdCount;

    /// <summary>Character type the player had when leaving the session, 14 for none.</summary>
    [FieldOffset(0x138)]
    [Source("8E4C80 and 8E3D40 store the player's CharacterType when a session is left, 8E5B70 clears up with it instead of the current one, 8E4DE0 and 8E5230 reset it to 14")]
    public int CharacterTypeAtLeave;

    /// <summary>Seconds until the player is told that the session is gone.</summary>
    [FieldOffset(0x13C)]
    [Source("8E75F0 starts it at 1, 8E5F70 counts it down for update 8E77E0 and calls the event OnRoomDisappeared at 0")]
    public float RoomDisappearedRemaining;

    /// <summary>Leave the session when the time above is over.</summary>
    [FieldOffset(0x140)]
    [Source("8E75F0 sets it when it starts the time above, 8E5F70 then leaves the session at the end")]
    public bool IsLeaveAfterDisappeared;

    /// <summary>Seconds left to connect to all members after joining.</summary>
    [FieldOffset(0x148)]
    [Source("vtable of an embedded FD4::FD4Time, whose own fields aren't traced")]
    public nint ConnectTimeRemaining;

    /// <summary>Seconds left for the host to let the player in.</summary>
    [FieldOffset(0x158)]
    [Source("vtable of an embedded FD4::FD4Time, whose own fields aren't traced")]
    public nint HostWaitTimeRemaining;

    /// <summary>Failed tries to read the list of blocked players.</summary>
    [FieldOffset(0x168)]
    [Source("8E4370 and 8E4890 count it, at 3 the event OnFailedGetBlockNum is called")]
    public int BlockListFailures;

    /// <summary>The list of blocked players is kept up to date.</summary>
    [FieldOffset(0x16C)]
    [Source("update 8E77E0 runs the update of BlockPlayerList (8D3500) only while it is set, constructor and 8E7740 clear it")]
    public bool IsBlockListUpdateOn;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x16D)]
    public byte Unk_16D;

    /// <summary>Voice chat.</summary>
    [FieldOffset(0x178)]
    [Source("constructor 8E0C00 creates it")]
    public CSVoiceChatManager* VoiceChatManager;

    /// <summary>Test switch: act as if the matching service failed.</summary>
    [FieldOffset(0x180)]
    [Source("debug menu 8E30A0 \"MatchingServiceError\", 8E4820 then reports an error")]
    public bool DebugServiceError;

    /// <summary>Test switch: look for a session by itself.</summary>
    [FieldOffset(0x181)]
    [Source("debug menu 8E30A0 \"AutoMatching\"")]
    public bool DebugAutoMatching;

    [FieldOffset(0x188)]
    public DLPlainLightMutex DLPlainLightMutex;
}
