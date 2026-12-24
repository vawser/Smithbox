using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXBS::GXAntiAliasingFilter. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXBS::GXAntiAliasingFilter", Vtable = 0x324D6C8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x210)]
public unsafe struct GXAntiAliasingFilter
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x9)]
    public byte Unk_9;

    [FieldOffset(0x4C)]
    public float Unk_4C;

    [FieldOffset(0x50)]
    public float Unk_50;

    [FieldOffset(0x5C)]
    public float Unk_5C;

    [FieldOffset(0x60)]
    public float Unk_60;

    [FieldOffset(0x64)]
    public float Unk_64;

    [FieldOffset(0x68)]
    public float Unk_68;

    [FieldOffset(0x74)]
    public float Unk_74;

    [FieldOffset(0x78)]
    public float Unk_78;

    [FieldOffset(0x88)]
    public float Unk_88;

    [FieldOffset(0x98)]
    public float Unk_98;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    [FieldOffset(0xD0)]
    public ulong Unk_D0;

    [FieldOffset(0xD8)]
    public ulong Unk_D8;

    [FieldOffset(0xE8)]
    public ulong Unk_E8;

    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    [FieldOffset(0xF8)]
    public ulong Unk_F8;

    [FieldOffset(0x100)]
    public ulong Unk_100;

    [FieldOffset(0x108)]
    public uint Unk_108;

    [FieldOffset(0x1B0)]
    public ulong Unk_1B0;

    [FieldOffset(0x1E0)]
    public ulong Unk_1E0;

    [FieldOffset(0x1E8)]
    public ulong Unk_1E8;

    [FieldOffset(0x1F8)]
    public ulong Unk_1F8;

    [FieldOffset(0x200)]
    public ulong Unk_200;

    [FieldOffset(0x208)]
    public ulong Unk_208;
}
