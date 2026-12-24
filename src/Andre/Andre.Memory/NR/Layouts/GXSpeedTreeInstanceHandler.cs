using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXSPT::GXSpeedTreeInstanceHandler. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSPT::GXSpeedTreeInstanceHandler")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct GXSpeedTreeInstanceHandler
{
    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x49)]
    public byte Unk_49;

    [FieldOffset(0x4C)]
    public Vector4 Unk_4C;

    [FieldOffset(0x5C)]
    public float Unk_5C;
}
