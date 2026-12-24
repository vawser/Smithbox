using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSMouseManImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::CSMouseManImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x25)]
public unsafe struct CSMouseMan
{
    [FieldOffset(0x0)]
    public byte Unk_0;

    [FieldOffset(0x2)]
    public byte Unk_2;

    [FieldOffset(0x3)]
    public byte Unk_3;

    [FieldOffset(0x4)]
    public float Unk_4;

    [FieldOffset(0x8)]
    public uint Unk_8;

    [FieldOffset(0xC)]
    public float Unk_C;

    [FieldOffset(0x10)]
    public float Unk_10;

    [FieldOffset(0x14)]
    public float Unk_14;

    [FieldOffset(0x18)]
    public float Unk_18;

    [FieldOffset(0x1C)]
    public uint Unk_1C;

    [FieldOffset(0x20)]
    public uint Unk_20;

    [FieldOffset(0x24)]
    public byte Unk_24;
}
