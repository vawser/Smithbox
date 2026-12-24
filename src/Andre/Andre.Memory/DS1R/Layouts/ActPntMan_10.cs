using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>What NS_FRPG::ActPntManImp points to at 0x10. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_FRPG::ActPntManImp+10")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct ActPntMan_10
{
    [FieldOffset(0x0)]
    public Vector4 Unk_0;

    [FieldOffset(0x10)]
    public byte Unk_10;

    [FieldOffset(0x11)]
    public byte Unk_11;

    [FieldOffset(0x12)]
    public ushort Unk_12;

    [FieldOffset(0x14)]
    public uint Unk_14;

    [FieldOffset(0x18)]
    public ActPntMan_10* Unk_18;
}
