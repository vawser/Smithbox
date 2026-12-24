using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSEventObjActExecInfo</summary>
[GameClass("CS::CSEventObjActExecInfo", Vtable = 0x2C2D268, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSEventObjActExecInfo
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("list allocator")]
    public nint Allocator;

    /// <summary>Head of the list of object actions that were run since the last update.</summary>
    [FieldOffset(0x10)]
    [Source("616740 adds a pair of IDs, 6166C0 empties the list at each update of the event system")]
    public nint ExecutionsHead;

    [FieldOffset(0x18)]
    [Source("list size beside its head")]
    public long ExecutionCount;
}
