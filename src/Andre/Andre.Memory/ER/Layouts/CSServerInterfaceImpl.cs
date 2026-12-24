using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSServerInterfaceImpl. Its size isn't known: the struct ends at the last field found. Connection to the game server: login, the jobs that talk to it and the play log</summary>
[GameClass("CS::CSServerInterfaceImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1A8)]
public unsafe struct CSServerInterfaceImpl
{
    [FieldOffset(0x0)] public ulong Unk_0;

    /// <summary>1 logged in, 3 logging out.</summary>
    [FieldOffset(0x8)] [Source("every request is refused unless it is 1, the logout A1DF40 sets 3")] public int LoginState;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x28)] public ulong Unk_28;

    /// <summary>Reference that owns the running login; null when there is none.</summary>
    [FieldOffset(0x30)] [Source("A188A0 stores the new login here and starts only one at a time")] public nint LoginJobRef;

    /// <summary>State of the last login: 1 running, 2 finished.</summary>
    [FieldOffset(0x38)] [Source("A188A0 sets 1 when the login starts, A22790 stores the job's result here each update, A209B0 hands it to the menu as MenuJobResult")] public int LoginResult;

    /// <summary>Logout that runs now, or null.</summary>
    [FieldOffset(0x40)] [Source("A1DF40 stores the logout here, a new login cancels it")] public nint LogoutJob;
    [FieldOffset(0x48)] public ulong Unk_48;
    [FieldOffset(0x50)] public ulong Unk_50;

    /// <summary>Jobs waiting in the first queue.</summary>
    [FieldOffset(0x70)] [Source("update starts the next one when it isn't 0, A1E030 queues CSMultiplayGetMatchDensityJob")] public long QueuedMatchDensityJobs;

    /// <summary>Job that runs now from the first queue, or null.</summary>
    [FieldOffset(0x80)] [Source("update moves the next job from the first queue here")] public nint MatchDensityJob;
    [FieldOffset(0x88)] public ulong Unk_88;
    [FieldOffset(0x90)] public ulong Unk_90;

    /// <summary>Jobs waiting in the second queue.</summary>
    [FieldOffset(0xB0)] [Source("update starts the next one when it isn't 0, A1E820 queues CSPlayerUpdatePlayerStatusJob")] public long QueuedPlayerStatusJobs;

    /// <summary>Player status update that runs now, or null.</summary>
    [FieldOffset(0xC0)] [Source("update moves the next job from the second queue here")] public nint PlayerStatusJob;
    [FieldOffset(0xC8)] public ulong Unk_C8;
    [FieldOffset(0xD0)] public ulong Unk_D0;
    [FieldOffset(0xF0)] public ulong Unk_F0;
    [FieldOffset(0x100)] public ulong Unk_100;

    /// <summary>Result of the last use of a summon sign, -70 for none.</summary>
    [FieldOffset(0x108)] [Source("CSSosSignSummonJob stores its result, A160D0 reports it and sets -70 again")] public int LastSummonResult;
    [FieldOffset(0x10C)] public byte Unk_10C;

    /// <summary>vtable of an embedded Asterids::ASAllocator, whose own fields aren't traced</summary>
    [FieldOffset(0x110)] public nint ASAllocator;
    [FieldOffset(0x130)] public uint Unk_130;
    [FieldOffset(0x138)] public ulong Unk_138;
    [FieldOffset(0x144)] public byte Unk_144;
    [FieldOffset(0x148)] public ulong Unk_148;
    [FieldOffset(0x150)] public ulong Unk_150;
    [FieldOffset(0x168)] public ulong Unk_168;
    [FieldOffset(0x178)] public ulong Unk_178;
    [FieldOffset(0x180)] public ulong Unk_180;
    [FieldOffset(0x188)] public ulong Unk_188;
    [FieldOffset(0x1A0)] public float Unk_1A0;
    [FieldOffset(0x1A4)] public uint Unk_1A4;
}
