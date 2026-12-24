using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSMapPlaceNameOverrideRegionManImpl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSMapPlaceNameOverrideRegionManImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct CSMapPlaceNameOverrideRegionMan
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;
}
