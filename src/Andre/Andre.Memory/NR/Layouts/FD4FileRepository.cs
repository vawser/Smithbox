using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>FD4::FD4FileRepository. Holds the open files and brings their loading forward</summary>
[GameClass("FD4::FD4FileRepository", Size = 0x210)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x210)]
public unsafe struct FD4FileRepository
{
    /// <summary>Allocator of the list at FileListHead</summary>
    [FieldOffset(0xC8)]
    [Source("constructor 27D5710 stores it and makes the empty list with it")]
    public nint FileListAllocator;

    /// <summary>Pointers to the five queues of files that are not finished yet</summary>
    [FieldOffset(0xE0)]
    [Source("constructor 27D5710 makes five queues of 50h bytes; the update 27D4A00 goes through them")]
    public fixed ulong WorkQueues[5];

    /// <summary>Number of updates so far</summary>
    [FieldOffset(0x130)]
    [Source("the update 27D4A00 raises it at its start; constructor 27D5710 clears it")]
    public uint UpdateCount;
}
