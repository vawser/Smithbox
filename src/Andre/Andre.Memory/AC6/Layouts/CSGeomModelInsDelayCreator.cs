using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSGeomModelInsDelayCreator. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSGeomModelInsDelayCreator")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSGeomModelInsDelayCreator
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;
}
