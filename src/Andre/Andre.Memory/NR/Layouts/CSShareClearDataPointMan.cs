using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSShareClearDataPointManImp. Its size isn't known: the struct ends at the last field found. Points in the maps where data of other players' victories is shown.</summary>
[GameClass("CS::CSShareClearDataPointManImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x260)]
public unsafe struct CSShareClearDataPointMan
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Head of a tree map from the packed map ID to a point.</summary>
    [FieldOffset(0x8)]
    [Source("BFA190 goes through the MSB points of region type 56 in it; BF9C70 removes those of a map")]
    public nint PointMap;

    [FieldOffset(0x10)]
    [Source("element count of the tree at PointMap")]
    public ulong PointCount;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;

    [FieldOffset(0x248)]
    public ulong Unk_248;

    [FieldOffset(0x250)]
    public ulong Unk_250;

    [FieldOffset(0x258)]
    public ulong Unk_258;
}
