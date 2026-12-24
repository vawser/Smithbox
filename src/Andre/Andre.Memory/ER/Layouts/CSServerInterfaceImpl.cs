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

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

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
    public ulong Unk_48;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    /// <summary>Jobs waiting in the first queue.</summary>
    [FieldOffset(0x70)]
    [Source("update starts the next one when it isn't 0, A1E030 queues CSMultiplayGetMatchDensityJob")]
    public long QueuedMatchDensityJobs;

    /// <summary>Job that runs now from the first queue, or null.</summary>
    [FieldOffset(0x80)]
    [Source("update moves the next job from the first queue here")]
    public nint MatchDensityJob;

    [FieldOffset(0x88)]
    public ulong Unk_88;

    [FieldOffset(0x90)]
    public ulong Unk_90;

    /// <summary>Jobs waiting in the second queue.</summary>
    [FieldOffset(0xB0)]
    [Source("update starts the next one when it isn't 0, A1E820 queues CSPlayerUpdatePlayerStatusJob")]
    public long QueuedPlayerStatusJobs;

    /// <summary>Player status update that runs now, or null.</summary>
    [FieldOffset(0xC0)]
    [Source("update moves the next job from the second queue here")]
    public nint PlayerStatusJob;

    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    [FieldOffset(0xD0)]
    public ulong Unk_D0;

    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    [FieldOffset(0x100)]
    public ulong Unk_100;

    /// <summary>Result of the last use of a summon sign, -70 for none.</summary>
    [FieldOffset(0x108)]
    [Source("CSSosSignSummonJob stores its result, A160D0 reports it and sets -70 again")]
    public int LastSummonResult;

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

    [FieldOffset(0x148)]
    public ulong Unk_148;

    [FieldOffset(0x150)]
    public ulong Unk_150;

    [FieldOffset(0x168)]
    public ulong Unk_168;

    [FieldOffset(0x178)]
    public ulong Unk_178;

    [FieldOffset(0x180)]
    public ulong Unk_180;

    [FieldOffset(0x188)]
    public ulong Unk_188;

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
