using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::ActPntManImp points to at 0x10. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::ActPntManImp+10")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x88)]
public unsafe struct ActPntMan_10
{
    [FieldOffset(0x0)]
    public Vector4 Unk_0;

    [FieldOffset(0x70)]
    public byte Unk_70;

    [FieldOffset(0x72)]
    public byte Unk_72;

    [FieldOffset(0x74)]
    public ushort Unk_74;

    [FieldOffset(0x78)]
    public uint Unk_78;

    [FieldOffset(0x80)]
    public ActPntMan_10* Unk_80;
}
