using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSScaleform. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSScaleform")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x11)]
public unsafe struct CSScaleform
{
    [FieldOffset(0x0)]
    public uint Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public byte Unk_10;
}
