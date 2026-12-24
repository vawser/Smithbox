using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSNetManImp points to at 0x60. It has no vtable, so the game doesn't tell its name. Result data from the server and a cache of the last ones</summary>
[GameClass("CS::CSNetManImp+60")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x14EE8)]
public unsafe struct CSServerResultDataManager
{
    /// <summary>Jobs waiting.</summary>
    [FieldOffset(0x28)]
    [Source("update B6CE70 starts the next one when it isn't 0")]
    public long QueuedJobs;

    /// <summary>Job that runs now, or null.</summary>
    [FieldOffset(0x38)]
    [Source("update B6CE70 moves the next job of the queue here")]
    public nint RunningJob;

    [FieldOffset(0x1454C)]
    public uint Unk_1454C;

    [FieldOffset(0x14880)]
    public ulong Unk_14880;

    [FieldOffset(0x14EE0)]
    public ulong Unk_14EE0;
}
