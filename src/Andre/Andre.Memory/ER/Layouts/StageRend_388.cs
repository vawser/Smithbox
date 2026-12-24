using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::StageRend points to at 0x388. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::StageRend+388")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x31)]
public unsafe struct StageRend_388
{
    [FieldOffset(0x0)]
    public Vector4 Unk_0;

    [FieldOffset(0x10)]
    public Vector4 Unk_10;

    [FieldOffset(0x20)]
    public float Unk_20;

    [FieldOffset(0x24)]
    public uint Unk_24;

    [FieldOffset(0x28)]
    public byte Unk_28;

    [FieldOffset(0x29)]
    public byte Unk_29;

    [FieldOffset(0x2C)]
    public float Unk_2C;

    [FieldOffset(0x30)]
    public byte Unk_30;
}
