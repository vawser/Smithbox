using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSServerInterfaceImpl. Its size isn't known: the struct ends at the last field found. Connection to the game server: login, the jobs that talk to it and the play log</summary>
[GameClass("CS::CSServerInterfaceImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x264)]
public unsafe struct CSServerInterfaceImpl
{
    /// <summary>Client of the server library that carries all requests.</summary>
    [FieldOffset(0x0)]
    [Source("update AFF630 calls its virtual 20 every frame and tests the connection with virtual 28")]
    public nint ServerClient;

    /// <summary>0 while the login runs, 1 logged in, 3 not logged in, also after a failed login.</summary>
    [FieldOffset(0x8)]
    [Source("every request is refused unless it is 1, the constructor AF5B20, a failed login B1BED0 and the logout B016E0 set 3")]
    public int LoginState;

    /// <summary>Collects what happens in the game and sends it to the server as a log.</summary>
    [FieldOffset(0x10)]
    [Source("update B37700 sends it every GameSystemCommonParam.sendPlayLogIntervalTime")]
    public nint PlayLog;

    /// <summary>Reports the player's status to the server from time to time.</summary>
    [FieldOffset(0x18)]
    [Source("update B40510 runs its timer of 60 seconds, B42BC0 queues CSPlayerUpdatePlayerStatusJob")]
    public nint PlayerStatusSender;

    /// <summary>Not named yet. Seen: passed as rcx to B1E670; passed as rcx to 7180E14; passed as rcx to B1E650.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Tells the server about joining, keeping and leaving multiplayer, and holds the penalty check.</summary>
    [FieldOffset(0x28)]
    [Source("created in B02840; B1C950 hands it the answer of CSMultiplayNotifyJoinJob, B1E300 queues CSMultiplayNotifyKeepJob, B1D2D0 starts CSMultiplayCheckPenaltyJob")]
    public nint MultiplayNotifier;

    [FieldOffset(0x30)]
    [Source("allocator of the vector AFF040 replaces")]
    public nint OfferedBossesAllocator;

    /// <summary>Night bosses the server offers besides the regular ones, one byte per boss from 0 to 9.</summary>
    [FieldOffset(0x38)]
    [Source("AFF040 replaces it with the answer of CSGetIngameAnnounceJob; the boss list 9E9330 adds 10 to each byte and looks up the row in NightBossMenuParam; B5DA90 ends the matching when AFE2F0 finds it empty")]
    public nint OfferedBossesBegin;

    [FieldOffset(0x40)]
    [Source("end of the same vector")]
    public nint OfferedBossesEnd;

    [FieldOffset(0x48)]
    [Source("end of the memory of the same vector")]
    public nint OfferedBossesCapacityEnd;

    /// <summary>Reference that owns the running login; null when there is none.</summary>
    [FieldOffset(0x58)]
    [Source("update AFF630 runs it, stores its result and lets go of it when it has finished")]
    public nint LoginJobRef;

    /// <summary>State of the last login.</summary>
    [FieldOffset(0x60)]
    [Source("update AFF630 stores the job's result pair here, B01E70 hands it to the menu as MenuJobResult")]
    public int LoginResult;

    /// <summary>Code that belongs to the state of the last login.</summary>
    [FieldOffset(0x64)]
    [Source("second half of the same pair; AF17C0 compares it with error codes in the same kind of pair")]
    public int LoginResultCode;

    /// <summary>Request that keeps the login session alive, or null.</summary>
    [FieldOffset(0x68)]
    [Source("B03420 stores CSUpdateSessionJob here")]
    public nint SessionUpdateJob;

    /// <summary>Logout that runs now, or null.</summary>
    [FieldOffset(0x70)]
    [Source("AFED60 stores the logout here, update AFF630 runs it")]
    public nint LogoutJob;

    /// <summary>Request for new matching messages that runs now, or null.</summary>
    [FieldOffset(0x78)]
    [Source("update AFF630 stores CSGetQuickMatchPushMessageJob here while matching")]
    public nint PushMessageJob;

    /// <summary>Request for announcements shown in the game that runs now, or null.</summary>
    [FieldOffset(0x80)]
    [Source("update AFF630 stores CSGetIngameAnnounceJob here")]
    public nint AnnouncementJob;

    [FieldOffset(0x88)]
    [Source("first member of the job queue counted at B0")]
    public nint PlayerStatusQueueAllocator;

    [FieldOffset(0x90)]
    [Source("second member of the same queue (80CAD0)")]
    public nint PlayerStatusQueueProxy;

    /// <summary>Table of the blocks that hold the waiting jobs.</summary>
    [FieldOffset(0x98)]
    [Source("80C9D0 finds the first job through it")]
    public nint PlayerStatusQueueBlocks;

    /// <summary>Size of the block table.</summary>
    [FieldOffset(0xA0)]
    [Source("80C9D0 wraps the position with it")]
    public ulong PlayerStatusQueueBlockCount;

    /// <summary>Position of the first waiting job.</summary>
    [FieldOffset(0xA8)]
    [Source("80C9D0 reads the first job at it")]
    public ulong PlayerStatusQueueStart;

    /// <summary>Player status updates and pings waiting.</summary>
    [FieldOffset(0xB0)]
    [Source("update AFF630 starts the next one when it isn't 0, AFFFC0 queues CSPlayerUpdatePlayerStatusJob and B032C0 CSServerPingJob")]
    public long QueuedPlayerStatusJobs;

    /// <summary>Player status update or ping that runs now, or null.</summary>
    [FieldOffset(0xC0)]
    [Source("update AFF630 moves the next job from that queue here")]
    public nint PlayerStatusJob;

    [FieldOffset(0xC8)]
    [Source("AFFEE0 adds CSCheatStatusJob to this queue")]
    public nint CheatStatusQueueAllocator;

    [FieldOffset(0xD0)]
    [Source("second member of the same queue (80CAD0)")]
    public nint CheatStatusQueueProxy;

    /// <summary>Table of the blocks that hold the waiting jobs.</summary>
    [FieldOffset(0xD8)]
    [Source("80C9D0 finds the first job through it")]
    public nint CheatStatusQueueBlocks;

    /// <summary>Size of the block table.</summary>
    [FieldOffset(0xE0)]
    [Source("80C9D0 wraps the position with it")]
    public ulong CheatStatusQueueBlockCount;

    /// <summary>Position of the first waiting job.</summary>
    [FieldOffset(0xE8)]
    [Source("80C9D0 reads the first job at it")]
    public ulong CheatStatusQueueStart;

    /// <summary>Anti-cheat status reports that wait for their turn.</summary>
    [FieldOffset(0xF0)]
    [Source("update AFF630 starts the next one when it isn't 0, AFFEE0 queues CSCheatStatusJob")]
    public long QueuedCheatStatusJobs;

    /// <summary>Anti-cheat status report that runs now, or null.</summary>
    [FieldOffset(0x100)]
    [Source("update AFF630 moves the next job from that queue here, AFE3D0 tests it")]
    public nint CheatStatusJob;

    [FieldOffset(0x108)]
    [Source("allocator of the list AFD6B0 takes from")]
    public nint MatchMessagesAllocator;

    /// <summary>List of matching messages from the server that wait to be handled.</summary>
    [FieldOffset(0x110)]
    [Source("AFD6B0 and AFDA80 take messages from it and hand them to the matching B502B0")]
    public nint MatchMessagesHead;

    [FieldOffset(0x118)]
    [Source("AFD6B0 lowers it")]
    public long MatchMessageCount;

    [FieldOffset(0x120)]
    [Source("first member of the list at 128")]
    public nint InvitationsAllocator;

    /// <summary>List of invitations and matching messages from the server.</summary>
    [FieldOffset(0x128)]
    [Source("inferred: AFE4F0 looks a message up in it for the matching step B539F0, AFD840 empties it")]
    public nint InvitationsHead;

    [FieldOffset(0x130)]
    [Source("AFD840 lowers it with each entry it frees")]
    public long InvitationCount;

    [FieldOffset(0x138)]
    [Source("first member of the list at 140")]
    public nint RestartMessagesAllocator;

    /// <summary>List of matching messages for a search that starts again.</summary>
    [FieldOffset(0x140)]
    [Source("inferred: AFE4F0 looks a message up in it, B02F40 uses it when the search starts again, AFD840 empties it")]
    public nint RestartMessagesHead;

    [FieldOffset(0x148)]
    [Source("AFD840 lowers it with each entry it frees")]
    public long RestartMessageCount;

    [FieldOffset(0x150)]
    [Source("allocator of the list AFF0B0 fills")]
    public nint AnnouncementsAllocator;

    /// <summary>List of announcements that wait to be shown.</summary>
    [FieldOffset(0x158)]
    [Source("AFF0B0 fills it, AFE460 hands the entries over and empties it")]
    public nint AnnouncementsHead;

    [FieldOffset(0x160)]
    [Source("count of the same list")]
    public long AnnouncementCount;

    /// <summary>Number of the newest announcement received so far.</summary>
    [FieldOffset(0x168)]
    [Source("AFF0B0 keeps the highest number received, update AFF630 passes it to CSGetIngameAnnounceJob")]
    public long LastAnnouncementNumber;

    /// <summary>Not named yet. Seen: compared with 0; set to CSNetMan&lt;CS::CSNetManImp&gt;+C.</summary>
    [FieldOffset(0x170)]
    public byte Unk_170;

    /// <summary>The last request to the server failed with one of two error codes, 13 or 14. Other errors do not set it.</summary>
    [FieldOffset(0x171)]
    [Source("B19E50 calls AFF090 when a request fails with code 13 or 14 and leaves it alone at 10000 and 10005; all other results clear it through AFE3F0; AFE300 reads it")]
    public bool HasRequestFailed;

    /// <summary>The server has an announcement for the game.</summary>
    [FieldOffset(0x172)]
    [Source("CSGetIngameAnnounceJob AEFD00 stores its answer through AFF0A0, the title flow 88AE90 sets an event flag to it")]
    public bool HasAnnouncement;

    /// <summary>Seconds until the next ping to the server.</summary>
    [FieldOffset(0x180)]
    [Source("B032C0 queues CSServerPingJob at 0 and sets it to 30")]
    public float PingRemaining;

    /// <summary>Seconds the server still counts as reachable without a new answer.</summary>
    [FieldOffset(0x190)]
    [Source("AFE3F0 sets 90 after every answer from the server, update AFF630 counts it down, AFE320 takes the server as reachable while it is above 0")]
    public float ServerContactRemaining;

    /// <summary>Seconds until the login session is renewed.</summary>
    [FieldOffset(0x1A0)]
    [Source("B03420 starts CSUpdateSessionJob at 0 and sets it to 30")]
    public float SessionUpdateRemaining;

    /// <summary>Memory for the server library.</summary>
    [FieldOffset(0x1A8)]
    [Source("the constructor AF5B20 sets it up")]
    public FNAllocator Allocator;

    /// <summary>Frames since the clock was last checked.</summary>
    [FieldOffset(0x1C8)]
    [Source("update AFF630 counts it up to 30")]
    public int CheckFrameCount;

    /// <summary>Clock at the last check.</summary>
    [FieldOffset(0x1D0)]
    [Source("update AFF630 compares it with the clock after 30 frames and calls 1FC9350 when it is 700000000 or more behind")]
    public long LastCheckTime;

    /// <summary>Network channel used for the login.</summary>
    [FieldOffset(0x1D8)]
    [Source("the login B1BF30 copies DefaultChannelId into it")]
    public int ChannelId;

    /// <summary>Setting that says whether the game logs in to its server.</summary>
    [FieldOffset(0x1DC)]
    [Source("B02840 reads the property \"Game.Network.Server.Login\" with it as the default, the login B1BF30 tests it")]
    public bool IsLoginEnabled;

    /// <summary>Setting that says whether the developers' server is used.</summary>
    [FieldOffset(0x1DD)]
    [Source("B02840 fills it from the property \"Game.Network.Server.UseDevServer\", the login B1BA00 tests it")]
    public bool UsesDevServer;

    [FieldOffset(0x1E0)]
    [Source("first member of the string at 1E8")]
    public nint ServerAddressAllocator;

    /// <summary>Text of the address the login uses.</summary>
    [FieldOffset(0x1E8)]
    [Source("LoginJob B1BF30 fills it through B1B780, destructor AF7700 frees it")]
    public nint ServerAddress;

    /// <summary>Characters in the server address used by the login.</summary>
    [FieldOffset(0x1F8)]
    [Source("length of the wide string at 1E0 that the login B1BF30 fills")]
    public long ServerAddressLength;

    /// <summary>Characters the memory of the server address can hold.</summary>
    [FieldOffset(0x200)]
    [Source("AF7700 compares it with 8 before it frees the text")]
    public long ServerAddressCapacity;

    [FieldOffset(0x210)]
    [Source("first member of the vector at 218")]
    public nint ServerAddressesAllocator;

    /// <summary>Addresses of the game server the login can use.</summary>
    [FieldOffset(0x218)]
    [Source("inferred: destructor AF7700 frees strings in it, behind the address the login uses")]
    public nint ServerAddressesBegin;

    [FieldOffset(0x220)]
    [Source("end of the same vector")]
    public nint ServerAddressesEnd;

    [FieldOffset(0x228)]
    [Source("vector end of storage")]
    public nint ServerAddressesCapacityEnd;

    /// <summary>Error of the last login; 0 = none.</summary>
    [FieldOffset(0x234)]
    [Source("LoginJob stores 0 or the code of the error through its pointer")]
    public int LoginError;

    /// <summary>Seconds since the last Steam event of type 1.</summary>
    [FieldOffset(0x238)]
    [Source("update AFF630 counts it up, the Steam event handler AF9BF0 sets 0 at an event of type 1")]
    public float TimeSinceCallback;

    /// <summary>Seconds since the last request for matching messages.</summary>
    [FieldOffset(0x23C)]
    [Source("update AFF630 counts it up and clears it when it asks for matching messages")]
    public float PushMessageElapsed;

    /// <summary>Seconds since the last request for announcements.</summary>
    [FieldOffset(0x240)]
    [Source("update AFF630 counts it up and clears it when it asks for announcements")]
    public float AnnouncementElapsed;

    /// <summary>Not named yet. Seen: passed as rcx to AF7CD0; passed as rcx to F61390; tested for 0.</summary>
    [FieldOffset(0x248)]
    public ulong Unk_248;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x250)]
    public byte Unk_250;

    /// <summary>Not named yet. Seen: copied to another object.</summary>
    [FieldOffset(0x254)]
    public uint Unk_254;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x258)]
    public byte Unk_258;

    /// <summary>Not named yet. Seen: copied to another object.</summary>
    [FieldOffset(0x25C)]
    public uint Unk_25C;

    /// <summary>Network channel from the options.</summary>
    [FieldOffset(0x260)]
    [Source("B02840 fills it from the property \"Game.Network.ChannelId\", limited to 0 to 63")]
    public int DefaultChannelId;
}
