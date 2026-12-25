using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSSightRateRegionManImpl. Its size isn't known: the struct ends at the last field found. Map regions that change how far enemies see a character standing in them</summary>
[GameClass("CS::CSSightRateRegionManImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x260)]
public unsafe struct CSSightRateRegionMan
{
    /// <summary>Memory source of RegionMap</summary>
    [FieldOffset(0x0)]
    [Source("constructor 346760 stores it, 346AA0 frees the map head with it")]
    public nint RegionMapAllocator;

    /// <summary>Head node of the map from map block ID to its loaded sight regions</summary>
    [FieldOffset(0x8)]
    [Source("function 346B90 walks it for a CS::CSSightRateRegionIns that holds the character; 3FFA50 uses the result for ChrIns.AiSightRate")]
    public nint RegionMap;

    /// <summary>Number of loaded sight regions</summary>
    [FieldOffset(0x10)]
    [Source("tree insert 346400 adds one")]
    public long RegionCount;

    [FieldOffset(0x20)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 5A67280.</summary>
    [FieldOffset(0x250)]
    public ulong Unk_250;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); passed as r9 to 5A67280.</summary>
    [FieldOffset(0x258)]
    public ulong Unk_258;
}
