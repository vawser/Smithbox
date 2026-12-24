using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSPcKeyConfigImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::CSPcKeyConfigImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x718)]
public unsafe struct CSPcKeyConfigImp
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public uint Unk_10;

    [FieldOffset(0x1F4)]
    public uint Unk_1F4;

    [FieldOffset(0x294)]
    public uint Unk_294;

    [FieldOffset(0x2A8)]
    public uint Unk_2A8;

    [FieldOffset(0x370)]
    public Vector4 Unk_370;

    [FieldOffset(0x380)]
    public uint Unk_380;

    [FieldOffset(0x384)]
    public uint Unk_384;

    [FieldOffset(0x388)]
    public uint Unk_388;

    [FieldOffset(0x38C)]
    public uint Unk_38C;

    [FieldOffset(0x390)]
    public uint Unk_390;

    [FieldOffset(0x394)]
    public uint Unk_394;

    [FieldOffset(0x710)]
    public float Unk_710;

    [FieldOffset(0x714)]
    public byte Unk_714;

    [FieldOffset(0x715)]
    public byte Unk_715;

    [FieldOffset(0x716)]
    public byte Unk_716;

    [FieldOffset(0x717)]
    public byte Unk_717;
}
