using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSSightRateRegionManImpl. Its size isn't known: the struct ends at the last field found. Map regions that change how far enemies see a character standing in them</summary>
[GameClass("CS::CSSightRateRegionManImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct CSSightRateRegionMan
{
    /// <summary>Allocator of RegionMap</summary>
    [FieldOffset(0x0)]
    [Source("3011F0 frees the nodes of RegionMap through it")]
    public nint RegionMapAllocator;

    /// <summary>Head node of the map from map block to its sight regions</summary>
    [FieldOffset(0x8)]
    [Source("300200 adds the regions of a map block, 3003D0 takes them out; 300000, called for each character, searches it")]
    public nint RegionMap;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;
}
