using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSServerInterfaceImpl. Its size isn't known: the struct ends at the last field found. Connection to the game server: login, the jobs that talk to it and the play log</summary>
[GameClass("CS::CSServerInterfaceImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1A8)]
public unsafe struct CSServerInterfaceImpl
{
    /// <summary>Client of the game server.</summary>
    [FieldOffset(0x0)]
    [Source("every request and the update go through it")]
    public nint ServerClient;

    /// <summary>0 while the login runs, 1 logged in, 3 not logged in, also after a failed login.</summary>
    [FieldOffset(0x8)]
    [Source("every request is refused unless it is 1, the constructor A14E80, a failed login A257E0 and the logout A1DF40 set 3")]
    public int LoginState;

    /// <summary>Collects and sends the play log.</summary>
    [FieldOffset(0x10)]
    [Source("A299A0 reads sendPlayLogIntervalTime and sendGlobalEventLogIntervalTime")]
    public nint PlayLogSender;

    /// <summary>Reports the player's status to the server from time to time.</summary>
    [FieldOffset(0x18)]
    [Source("constructor part A20FF0 makes it, update A1E2B0 runs it (A3A0D0) and A3A860 fills in the player's status")]
    public nint PlayerStatusSender;

    /// <summary>Tells the server what happened in an area and keeps the notices of others that came back, 99 at most.</summary>
    [FieldOffset(0x20)]
    [Source("A26880 makes it, A26F50 updates it, A26B50 queues CSNotifyAreaEventJob in it")]
    public nint AreaEventNotifier;

    /// <summary>Downloads the copied character data of other players.</summary>
    [FieldOffset(0x28)]
    [Source("A38AF0 queues CSNetPcCopyInfoDownloadJob on it")]
    public nint CopyInfoDownloader;

    /// <summary>Reference that owns the running login; null when there is none.</summary>
    [FieldOffset(0x30)]
    [Source("A188A0 stores the new login here and starts only one at a time")]
    public nint LoginJobRef;

    /// <summary>State of the last login: 1 running, 2 finished.</summary>
    [FieldOffset(0x38)]
    [Source("A188A0 sets 1 when the login starts, A22790 stores the job's result here each update, A209B0 hands it to the menu as MenuJobResult")]
    public int LoginResult;

    /// <summary>Logout that runs now, or null.</summary>
    [FieldOffset(0x40)]
    [Source("A1DF40 stores the logout here, a new login cancels it")]
    public nint LogoutJob;

    [FieldOffset(0x48)]
    [Source("first member of the job queue counted at 70")]
    public nint MatchDensityQueueAllocator;

    [FieldOffset(0x50)]
    [Source("second member of the same queue (7A9A00)")]
    public nint MatchDensityQueueProxy;

    /// <summary>Table of the blocks that hold the waiting jobs.</summary>
    [FieldOffset(0x58)]
    [Source("7A9AB0 finds the first job through it")]
    public nint MatchDensityQueueBlocks;

    /// <summary>Size of the block table.</summary>
    [FieldOffset(0x60)]
    [Source("7A9AB0 wraps the position with it")]
    public ulong MatchDensityQueueBlockCount;

    /// <summary>Position of the first waiting job.</summary>
    [FieldOffset(0x68)]
    [Source("7A9AB0 reads the first job at it")]
    public ulong MatchDensityQueueStart;

    /// <summary>Jobs waiting in the first queue.</summary>
    [FieldOffset(0x70)]
    [Source("update starts the next one when it isn't 0, A1E030 queues CSMultiplayGetMatchDensityJob")]
    public long QueuedMatchDensityJobs;

    /// <summary>Job that runs now from the first queue, or null.</summary>
    [FieldOffset(0x80)]
    [Source("update moves the next job from the first queue here")]
    public nint MatchDensityJob;

    [FieldOffset(0x88)]
    [Source("first member of the job queue counted at B0")]
    public nint PlayerStatusQueueAllocator;

    [FieldOffset(0x90)]
    [Source("second member of the same queue (7A9A00)")]
    public nint PlayerStatusQueueProxy;

    /// <summary>Table of the blocks that hold the waiting jobs.</summary>
    [FieldOffset(0x98)]
    [Source("7A9AB0 finds the first job through it")]
    public nint PlayerStatusQueueBlocks;

    /// <summary>Size of the block table.</summary>
    [FieldOffset(0xA0)]
    [Source("7A9AB0 wraps the position with it")]
    public ulong PlayerStatusQueueBlockCount;

    /// <summary>Position of the first waiting job.</summary>
    [FieldOffset(0xA8)]
    [Source("7A9AB0 reads the first job at it")]
    public ulong PlayerStatusQueueStart;

    /// <summary>Jobs waiting in the second queue.</summary>
    [FieldOffset(0xB0)]
    [Source("update starts the next one when it isn't 0, A1E820 queues CSPlayerUpdatePlayerStatusJob")]
    public long QueuedPlayerStatusJobs;

    /// <summary>Player status update that runs now, or null.</summary>
    [FieldOffset(0xC0)]
    [Source("update moves the next job from the second queue here")]
    public nint PlayerStatusJob;

    [FieldOffset(0xC8)]
    [Source("A1E740 adds CSCheatStatusJob to this queue")]
    public nint CheatStatusQueueAllocator;

    [FieldOffset(0xD0)]
    [Source("second member of the same queue (7A9A00)")]
    public nint CheatStatusQueueProxy;

    /// <summary>Table of the blocks that hold the waiting jobs.</summary>
    [FieldOffset(0xD8)]
    [Source("7A9AB0 finds the first job through it")]
    public nint CheatStatusQueueBlocks;

    /// <summary>Size of the block table.</summary>
    [FieldOffset(0xE0)]
    [Source("7A9AB0 wraps the position with it")]
    public ulong CheatStatusQueueBlockCount;

    /// <summary>Position of the first waiting job.</summary>
    [FieldOffset(0xE8)]
    [Source("7A9AB0 reads the first job at it")]
    public ulong CheatStatusQueueStart;

    /// <summary>Anti-cheat status messages waiting.</summary>
    [FieldOffset(0xF0)]
    [Source("update A1E2B0 starts the next one when it isn't 0")]
    public long QueuedCheatStatusJobs;

    /// <summary>Anti-cheat status message that runs now, or null.</summary>
    [FieldOffset(0x100)]
    [Source("update A1E2B0 moves the next job from that queue here")]
    public nint CheatStatusJob;

    /// <summary>Result of the last use of a summon sign, -70 for none.</summary>
    [FieldOffset(0x108)]
    [Source("CSSosSignSummonJob stores its result, A160D0 reports it and sets -70 again")]
    public int LastSummonResult;

    /// <summary>Not named yet. Seen: compared with 0; set to CSNetMan&lt;CS::CSNetManImp&gt;+14.</summary>
    [FieldOffset(0x10C)]
    public byte Unk_10C;

    /// <summary>Allocator given to the server client.</summary>
    [FieldOffset(0x110)]
    [Source("A132C0 builds it in the constructor")]
    public FNAllocator Allocator;

    /// <summary>Frames since the last look at the elapsed time.</summary>
    [FieldOffset(0x130)]
    [Source("the update A1E2B0 adds 1 and starts again at 30")]
    public int CheckFrameCount;

    /// <summary>Time of the last look at the elapsed time, in units of 100 ns since 1970.</summary>
    [FieldOffset(0x138)]
    [Source("A1E2B0 compares it with the time from A13570 every 30 frames")]
    public long LastCheckTime;

    /// <summary>Network channel used for the login.</summary>
    [FieldOffset(0x140)]
    [Source("A257E0 copies DefaultChannelId into it at login")]
    public int ChannelId;

    /// <summary>The game logs in to the server.</summary>
    [FieldOffset(0x144)]
    [Source("option Game.Network.Server.Login, tested by LoginJob")]
    public bool IsLoginEnabled;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x148)]
    public ulong Unk_148;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x150)]
    public ulong Unk_150;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x168)]
    public ulong Unk_168;

    [FieldOffset(0x178)]
    [Source("first member of the vector A20FF0 fills")]
    public nint ServerAddressesAllocator;

    /// <summary>Addresses of the game server the login can use, 30h bytes each.</summary>
    [FieldOffset(0x180)]
    [Source("A20FF0 fills it from the game's numbered settings, up to 10")]
    public nint ServerAddressesBegin;

    [FieldOffset(0x188)]
    [Source("end of the same vector")]
    public nint ServerAddressesEnd;

    [FieldOffset(0x190)]
    [Source("vector end of storage")]
    public nint ServerAddressesCapacityEnd;

    /// <summary>Error of the last login; 0 = none.</summary>
    [FieldOffset(0x19C)]
    [Source("LoginJob stores 0 or the error's code through its pointer")]
    public int LoginError;

    /// <summary>Seconds since the Steam interface last reported an event of type 1.</summary>
    [FieldOffset(0x1A0)]
    [Source("A1E2B0 adds the frame time, the Steam interface's event callback A17060 sets it to 0")]
    public float TimeSinceCallback;

    /// <summary>Network channel from the options.</summary>
    [FieldOffset(0x1A4)]
    [Source("option Game.Network.ChannelId, read by A55210")]
    public int DefaultChannelId;
}
