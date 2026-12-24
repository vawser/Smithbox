using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::StageRend points to at 0x388. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::StageRend+388")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2A)]
public unsafe struct StageRend_388
{
    [FieldOffset(0x0)]
    public Vector4 Unk_0;

    [FieldOffset(0x10)]
    public Vector4 Unk_10;

    [FieldOffset(0x24)]
    public uint Unk_24;

    [FieldOffset(0x28)]
    public ushort Unk_28;
}
