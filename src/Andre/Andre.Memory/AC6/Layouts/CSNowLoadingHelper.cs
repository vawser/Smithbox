using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSNowLoadingHelper. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSNowLoadingHelper")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x73)]
public unsafe struct CSNowLoadingHelper
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x5C)]
    public uint Unk_5C;

    [FieldOffset(0x60)]
    public Vector4 Unk_60;

    [FieldOffset(0x72)]
    public byte Unk_72;
}
