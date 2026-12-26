using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjSessionManagerImp. The session at the platform's side: creating, joining and leaving it, its members and the packets</summary>
[GameClass("NS_SPRJ::SprjSessionManagerImp", Vtable = 0x2B8ADB8, Size = 0x388)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x388)]
public unsafe struct SprjSessionMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Manager that is told about everything that happens.</summary>
    [FieldOffset(0x10)]
    [Source("constructor 10709F0 stores it, update 1073CE0 tells it about session events")]
    public SessionMan* Listener;

    [FieldOffset(0x158)]
    [Source("first member of the vector at 160, constructor 10709F0")]
    public nint MembersAllocator;

    /// <summary>Members of the session, 0x38 bytes each.</summary>
    [FieldOffset(0x160)]
    [Source("1075540 fills it, voice chat 1062EB0 goes through it")]
    public nint MembersBegin;

    [FieldOffset(0x168)]
    [Source("end of the same vector")]
    public nint MembersEnd;

    [FieldOffset(0x170)]
    [Source("vector end of storage")]
    public nint MembersCapacityEnd;

    /// <summary>The host takes no more players.</summary>
    [FieldOffset(0x178)]
    [Source("1073290 sets it for 8E4CF0, 10748B0 turns new members away while it is set")]
    public bool IsClosedToJoins;

    /// <summary>Not named yet. Seen: compared with argument xmm1; set to argument xmm1; set through 1072030 to argument xmm1, by 8E2080.</summary>
    [FieldOffset(0x17C)]
    public float Unk_17C;

    /// <summary>Not named yet. Seen: compared with 3; set to 4.</summary>
    [FieldOffset(0x180)]
    public uint Unk_180;

    /// <summary>0 none, 1 creating, 2 creating failed, 3 hosting, 4 joining, 5 joining failed, 6 in someone else's session, 7 leaving.</summary>
    [FieldOffset(0x184)]
    [Source("1072030 sets 1, 10744E0 sets 3, 1073050 sets 4, 10731F0 sets 7, 1072F80 tests for 3 and 1072F00 for 6, 10757E0 moves it on by the platform's events")]
    public int SessionState;

    /// <summary>The session was just made and nobody has joined yet.</summary>
    [FieldOffset(0x188)]
    [Source("1072030 sets it when a session is created, update 1073CE0 clears it once more than one member is there or the player no longer hosts")]
    public bool IsNewRoom;

    /// <summary>The platform's network part has been started.</summary>
    [FieldOffset(0x189)]
    [Source("1072980 sets it, 1072700 clears it")]
    public bool IsNetworkStarted;

    [FieldOffset(0x190)]
    [Source("first member of the list at 198, constructor 10709F0")]
    public nint MemberIdsAllocator;

    /// <summary>List of the online IDs of the other members.</summary>
    [FieldOffset(0x198)]
    [Source("1074B70 takes out a member who left")]
    public nint MemberIdsHead;

    [FieldOffset(0x1A0)]
    [Source("1074B70 lowers it")]
    public long MemberIdCount;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 50.</summary>
    [FieldOffset(0x1A8)]
    public ulong Unk_1A8;

    /// <summary>Not named yet. Seen: set to the result of 1074080; is an index into a table; points to a table of 1-byte steps (UInt32).</summary>
    [FieldOffset(0x1B0)]
    public ulong Unk_1B0;

    /// <summary>Sends the packets to the members.</summary>
    [FieldOffset(0x1C0)]
    [Source("debug name m_sender in 1073B50, 106E350 adds a member to it, 106E550 sends through it")]
    public nint PacketSender;

    /// <summary>Keeps the packets received from each member.</summary>
    [FieldOffset(0x1C8)]
    [Source("106D840 adds a member to it, 106DA40 removes one, 106D930 reads a packet from it")]
    public nint PacketReceiver;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 50.</summary>
    [FieldOffset(0x1D0)]
    public ulong Unk_1D0;

    /// <summary>Not named yet. Seen: set to the result of 1074020; is an index into a table; points to a table of 1-byte steps (UInt32).</summary>
    [FieldOffset(0x1D8)]
    public ulong Unk_1D8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 50.</summary>
    [FieldOffset(0x1E8)]
    public ulong Unk_1E8;

    /// <summary>Not named yet. Seen: set to the result of 1073FC0; is an index into a table; points to a table of 1-byte steps (UInt32).</summary>
    [FieldOffset(0x1F0)]
    public ulong Unk_1F0;

    [FieldOffset(0x200)]
    [Source("first member of the list at 208, constructor 10709F0")]
    public nint SessionEventsAllocator;

    /// <summary>List of session events that wait to be handled.</summary>
    [FieldOffset(0x208)]
    [Source("10757E0 handles each entry and empties it")]
    public nint SessionEventsHead;

    [FieldOffset(0x210)]
    [Source("10757E0 empties the list until it is 0")]
    public long SessionEventCount;

    [FieldOffset(0x218)]
    public DLPlainLightMutex DLPlainLightMutex;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x248)]
    public ulong Unk_248;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x250)]
    public ulong Unk_250;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 1BE15D0.</summary>
    [FieldOffset(0x268)]
    public ulong Unk_268;

    /// <summary>Not named yet. Seen: compared with SprjSessionMan&lt;NS_SPRJ::SprjSessionManagerImp&gt;+278; points to an object: calls its virtual 0; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x270)]
    public ulong Unk_270;

    /// <summary>Not named yet. Seen: compared with SprjSessionMan&lt;NS_SPRJ::SprjSessionManagerImp&gt;+270; compared with a calculation with SprjSessionMan&lt;NS_SPRJ::SprjSessionManagerImp&gt;+270; sub SprjSessionMan&lt;NS_SPRJ::SprjSessionManagerImp&gt;+270.</summary>
    [FieldOffset(0x278)]
    public ulong Unk_278;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 1BE1750.</summary>
    [FieldOffset(0x288)]
    public ulong Unk_288;

    /// <summary>Not named yet. Seen: compared with SprjSessionMan&lt;NS_SPRJ::SprjSessionManagerImp&gt;+298; passed as rcx to 1BE17C0; add Ch.</summary>
    [FieldOffset(0x290)]
    public ulong Unk_290;

    /// <summary>Not named yet. Seen: compared with SprjSessionMan&lt;NS_SPRJ::SprjSessionManagerImp&gt;+290; compared with a calculation with SprjSessionMan&lt;NS_SPRJ::SprjSessionManagerImp&gt;+290; sub SprjSessionMan&lt;NS_SPRJ::SprjSessionManagerImp&gt;+290.</summary>
    [FieldOffset(0x298)]
    public ulong Unk_298;

    /// <summary>State of the matching service: 0 ready, 5 failed, 6 not known yet.</summary>
    [FieldOffset(0x2A8)]
    [Source("1075610 polls the platform for it in each update and sets 5 on failure, 10736C0 starts the check again")]
    public int MatchingServiceState;

    /// <summary>Not named yet. Seen: compared with 0; set to 1; set to 0.</summary>
    [FieldOffset(0x2B0)]
    public byte Unk_2B0;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x2B2)]
    public byte Unk_2B2;

    /// <summary>Seconds the check of the matching service has taken.</summary>
    [FieldOffset(0x2B4)]
    [Source("1075610 counts it up and reports a failure after 20, -1 when no check runs")]
    public float MatchingServiceCheckTime;

    /// <summary>Network part of the platform library.</summary>
    [FieldOffset(0x2B8)]
    [Source("1072980 creates it with the network start, 1072700 frees it")]
    public WinServiceImpl* NetworkService;

    [FieldOffset(0x2C0)]
    [Source("first member of the vector at 2C8, constructor 10709F0")]
    public nint ReceivedPacketsAllocator;

    /// <summary>Packets received and not read yet.</summary>
    [FieldOffset(0x2C8)]
    [Source("1075A60 gives each packet to the listener and empties the vector")]
    public nint ReceivedPacketsBegin;

    [FieldOffset(0x2D0)]
    [Source("end of the same vector")]
    public nint ReceivedPacketsEnd;

    [FieldOffset(0x2D8)]
    [Source("vector end of storage")]
    public nint ReceivedPacketsCapacityEnd;

    [FieldOffset(0x2E0)]
    public DLPlainLightMutex DLPlainLightMutex_2E0;

    [FieldOffset(0x310)]
    [Source("first member of the vector at 318, constructor 10709F0")]
    public nint DelayedPacketsAllocator;

    /// <summary>Packets held back to act like a slow connection, 0x60 bytes each.</summary>
    [FieldOffset(0x318)]
    [Source("1075A60 moves an entry to the received packets when its delay is over")]
    public nint DelayedPacketsBegin;

    [FieldOffset(0x320)]
    [Source("end of the same vector")]
    public nint DelayedPacketsEnd;

    [FieldOffset(0x328)]
    [Source("vector end of storage")]
    public nint DelayedPacketsCapacityEnd;

    /// <summary>Shortest delay of the packet now being held back, in seconds.</summary>
    [FieldOffset(0x348)]
    [Source("1074D00 copies it from MinReceiveDelaySetting when a packet arrives")]
    public float MinReceiveDelay;

    /// <summary>Longest delay of the packet now being held back, in seconds.</summary>
    [FieldOffset(0x34C)]
    [Source("1074D00 sets it from MaxReceiveDelaySetting and keeps it above the shortest")]
    public float MaxReceiveDelay;

    /// <summary>Test value: shortest delay of a received packet, in seconds.</summary>
    [FieldOffset(0x350)]
    [Source("debug menu 1072410 changes it, 1074D00 reads it for each packet that arrives")]
    public float MinReceiveDelaySetting;

    /// <summary>Test value: longest delay of a received packet, in seconds; 0 for none.</summary>
    [FieldOffset(0x354)]
    [Source("debug menu 1072410 changes it, 1074D00 reads it for each packet that arrives")]
    public float MaxReceiveDelaySetting;

    /// <summary>Test switch: the host sends everyone away who joins.</summary>
    [FieldOffset(0x358)]
    [Source("debug menu 1072410 changes it, 10748B0 turns new members away while it is set")]
    public bool DebugKickNewMembers;

    /// <summary>Bytes that may wait before the session counts as overloaded.</summary>
    [FieldOffset(0x35C)]
    [Source("constructor 10709F0 sets 1024000, 1075A60 compares the received bytes with it")]
    public uint ReceiveBufferLimit;

    /// <summary>Seconds the limit has been passed.</summary>
    [FieldOffset(0x368)]
    [Source("1075A60 adds the frame time while the limit is passed and sets 0 otherwise, 8E77E0 compares it with the next")]
    public float ReceiveBufferOverTime;

    /// <summary>Seconds the limit may be passed before the session is left.</summary>
    [FieldOffset(0x378)]
    [Source("constructor 10709F0 sets 180, 8E77E0 calls the event OnIrregularLeaveSession above it")]
    public float MaxReceiveBufferOverTime;

    /// <summary>Bytes that wait in the receive buffer.</summary>
    [FieldOffset(0x380)]
    [Source("1075A60 stores the size of what waits, debug menu 1072410 shows it")]
    public uint ReceiveBufferBytes;

    /// <summary>Test switch meant to let the creation of a session fail.</summary>
    [FieldOffset(0x384)]
    [Source("debug menu 1072410 shows it as the switch for failed session creation, nothing was seen reading it")]
    public bool DebugCreateFails;
}
