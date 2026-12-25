using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSHkBehCharaCreaterThread points to at 0x8. It has no vtable, so the game doesn't tell its name. Characters waiting to have their behavior set up</summary>
[GameClass("CS::CSHkBehCharaCreaterThread+8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3008)]
public unsafe struct CharaRequestQueue
{
    /// <summary>Indexes into Requests that are in use</summary>
    [FieldOffset(0x0)]
    [Source("C14FA0 appends the entry it took from FreeEntries")]
    public fixed int UsedEntries[1024];

    /// <summary>Indexes into Requests that are free</summary>
    [FieldOffset(0x1000)]
    [Source("C14FA0 takes the last one")]
    public fixed int FreeEntries[1024];

    /// <summary>Handles of the characters to set up</summary>
    [FieldOffset(0x2000)]
    [Source("C14FA0 stores its argument at the free index")]
    public fixed int Requests[1024];

    /// <summary>Number of entries in use</summary>
    [FieldOffset(0x3000)]
    [Source("C14FA0 raises it")]
    public int UsedCount;

    /// <summary>Number of free entries</summary>
    [FieldOffset(0x3004)]
    [Source("C14920 starts it at 400h; C14FA0 lowers it")]
    public int FreeCount;
}
