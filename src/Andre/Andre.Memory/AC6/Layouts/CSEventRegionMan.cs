using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSEventRegionManImplement. The regions of the loaded maps that events can test.</summary>
[GameClass("CS::CSEventRegionManImplement", Vtable = 0x3892010, Size = 0x278)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x278)]
public unsafe struct CSEventRegionMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("map allocator")]
    public nint Allocator;

    /// <summary>Head of the map of CSEventRegion.</summary>
    [FieldOffset(0x10)]
    [Source("AECBF0 makes the empty map, AED4C0 looks a region up, AEE470 removes it")]
    public nint RegionsHead;

    [FieldOffset(0x18)]
    [Source("map size beside its head")]
    public long RegionCount;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to AF00C0.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Not named yet. Seen: set to the result of AEEC70; compared with ; is an index into a table.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x38)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;
}
