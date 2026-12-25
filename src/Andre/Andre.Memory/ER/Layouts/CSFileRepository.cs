using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSFileRepository</summary>
[GameClass("CS::CSFileRepository", Vtable = 0x29D69E0, Size = 0x258)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x258)]
public unsafe struct CSFileRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>Not named yet. Seen: passed as rcx to 1EBD580; tested for 0; set to 0.</summary>
    [FieldOffset(0x98)]
    public ulong Unk_98;

    /// <summary>Not named yet. Seen: passed as rcx to 1EBD580; tested for 0; set to 0.</summary>
    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    /// <summary>Not named yet. Seen: set to the result of virtual 50 of CS::CSFileRepositorySeed; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    /// <summary>Not named yet. Seen: set to the result of 1249B0; points to an object: reads its +0 (UInt64); copied to another object.</summary>
    [FieldOffset(0xD0)]
    public ulong Unk_D0;

    /// <summary>Pointers to the five queues of files that are not finished</summary>
    [FieldOffset(0xE0)]
    [Source("constructor 2656C40 makes five queues of 50h bytes; the update 2655F90 goes through them")]
    public fixed ulong WorkQueues[5];

    [FieldOffset(0x108)]
    public RSResourceFileLoadEventQueue* RSResourceFileLoadEventQueue;

    /// <summary>Number of updates so far</summary>
    [FieldOffset(0x130)]
    [Source("the update 2655F90 raises it at its start; constructor 2656C40 clears it")]
    public uint UpdateCount;

    /// <summary>Not named yet. Seen: passed as rcx to 1EBD580; tested for 0; set to 0.</summary>
    [FieldOffset(0x1B8)]
    public ulong Unk_1B8;

    /// <summary>Not named yet. Seen: set to a new object of 8h bytes; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0.</summary>
    [FieldOffset(0x1C0)]
    public ulong Unk_1C0;

    /// <summary>Not named yet. Seen: set to the result of virtual 80 of CS::CSFileRepositorySeed; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x1D0)]
    public ulong Unk_1D0;

    /// <summary>Not named yet. Seen: set to the result of 124970; points to an object: reads its +0 (UInt64); copied to another object.</summary>
    [FieldOffset(0x1D8)]
    public ulong Unk_1D8;
}
