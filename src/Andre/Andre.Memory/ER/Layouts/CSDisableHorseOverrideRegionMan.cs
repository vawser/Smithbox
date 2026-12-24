using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSDisableHorseOverrideRegionManImpl. Its size isn't known: the struct ends at the last field found. Map regions that allow or forbid riding Torrent</summary>
[GameClass("CS::CSDisableHorseOverrideRegionManImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct CSDisableHorseOverrideRegionMan
{
    /// <summary>Memory source of RegionMap</summary>
    [FieldOffset(0x0)]
    [Source("destructor A6C6A0 frees the map head with it")]
    public nint RegionMapAllocator;

    /// <summary>Head node of the map of loaded riding regions</summary>
    [FieldOffset(0x8)]
    [Source("function A6C7E0 walks it for a region that holds the character")]
    public nint RegionMap;

    /// <summary>Number of loaded riding regions</summary>
    [FieldOffset(0x10)]
    [Source("tree insert A6C1D0 and removal A6D860 keep it up to date")]
    public long RegionCount;

    [FieldOffset(0x18)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;
}
