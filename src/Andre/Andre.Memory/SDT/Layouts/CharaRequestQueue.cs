using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::CSHkBehCharaCreaterThread points to at 0x8. It has no vtable, so the game doesn't tell its name. Characters waiting to have their behavior set up</summary>
[GameClass("NS_SPRJ::CSHkBehCharaCreaterThread+8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3008)]
public unsafe struct CharaRequestQueue
{
    /// <summary>Indexes into Requests that are in use</summary>
    [FieldOffset(0x0)]
    [Source("FEA6E0 appends the entry it took from FreeEntries; FEA760 takes the first")]
    public fixed int UsedEntries[1024];

    /// <summary>Indexes into Requests that are free</summary>
    [FieldOffset(0x1000)]
    [Source("FEA6E0 takes the last one, FEA760 gives it back")]
    public fixed int FreeEntries[1024];

    /// <summary>Slot numbers of the characters to set up</summary>
    [FieldOffset(0x2000)]
    [Source("FEA6E0 stores the number it was given, FEA760 reads it")]
    public fixed int Requests[1024];

    /// <summary>Number of entries in use</summary>
    [FieldOffset(0x3000)]
    [Source("FEA6E0 raises it, FEA760 lowers it")]
    public int UsedCount;

    /// <summary>Number of free entries</summary>
    [FieldOffset(0x3004)]
    [Source("FEA010 starts it at 400h; FEA6E0 lowers it, FEA760 raises it")]
    public int FreeCount;
}
