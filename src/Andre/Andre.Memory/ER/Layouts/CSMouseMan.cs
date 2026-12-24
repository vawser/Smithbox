using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSMouseManImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSMouseManImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x32)]
public unsafe struct CSMouseMan
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public uint Unk_8;

    [FieldOffset(0xC)]
    public byte Unk_C;

    [FieldOffset(0x10)]
    public float Unk_10;

    [FieldOffset(0x14)]
    public float Unk_14;

    [FieldOffset(0x18)]
    public float Unk_18;

    [FieldOffset(0x1C)]
    public float Unk_1C;

    [FieldOffset(0x20)]
    public float Unk_20;

    [FieldOffset(0x24)]
    public float Unk_24;

    [FieldOffset(0x28)]
    public uint Unk_28;

    [FieldOffset(0x2C)]
    public uint Unk_2C;

    [FieldOffset(0x30)]
    public byte Unk_30;

    [FieldOffset(0x31)]
    public byte Unk_31;
}
