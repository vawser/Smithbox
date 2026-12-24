using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjDbgEventImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::SprjDbgEventImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct SprjDbgEventImp
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x14)]
    public uint Unk_14;

    [FieldOffset(0x18)]
    public byte Unk_18;

    [FieldOffset(0x28)]
    public uint Unk_28;

    [FieldOffset(0x38)]
    public uint Unk_38;

    [FieldOffset(0x44)]
    public byte Unk_44;

    [FieldOffset(0x45)]
    public byte Unk_45;

    [FieldOffset(0x46)]
    public byte Unk_46;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x78)]
    public ulong Unk_78;

    [FieldOffset(0x88)]
    public ushort Unk_88;

    [FieldOffset(0x8C)]
    public Vector4 Unk_8C;

    [FieldOffset(0x9C)]
    public uint Unk_9C;
}
