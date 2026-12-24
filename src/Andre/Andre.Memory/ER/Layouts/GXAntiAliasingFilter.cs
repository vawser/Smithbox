using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXBS::GXAntiAliasingFilter. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXBS::GXAntiAliasingFilter", Vtable = 0x2F26558)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x228)]
public unsafe struct GXAntiAliasingFilter
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x9)] public byte Unk_9;
    [FieldOffset(0x5C)] public float Unk_5C;
    [FieldOffset(0x60)] public float Unk_60;
    [FieldOffset(0x6C)] public float Unk_6C;
    [FieldOffset(0x70)] public float Unk_70;
    [FieldOffset(0x74)] public float Unk_74;
    [FieldOffset(0x78)] public float Unk_78;
    [FieldOffset(0x84)] public float Unk_84;
    [FieldOffset(0x88)] public float Unk_88;
    [FieldOffset(0x98)] public float Unk_98;
    [FieldOffset(0xA8)] public float Unk_A8;
    [FieldOffset(0xB8)] public ulong Unk_B8;
    [FieldOffset(0xD8)] public ulong Unk_D8;
    [FieldOffset(0xE0)] public ulong Unk_E0;
    [FieldOffset(0xF0)] public ulong Unk_F0;
    [FieldOffset(0x100)] public ulong Unk_100;
    [FieldOffset(0x108)] public ulong Unk_108;
    [FieldOffset(0x110)] public ulong Unk_110;
    [FieldOffset(0x118)] public ulong Unk_118;
    [FieldOffset(0x120)] public uint Unk_120;
    [FieldOffset(0x1C0)] public ulong Unk_1C0;
    [FieldOffset(0x1C8)] public ulong Unk_1C8;
    [FieldOffset(0x1F8)] public ulong Unk_1F8;
    [FieldOffset(0x200)] public ulong Unk_200;
    [FieldOffset(0x210)] public ulong Unk_210;
    [FieldOffset(0x218)] public ulong Unk_218;
    [FieldOffset(0x220)] public ulong Unk_220;
}
