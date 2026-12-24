using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::MoWwiseManImp</summary>
[GameClass("CS::MoWwiseManImp", Vtable = 0x2CB8F18, Size = 0xBB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xBB0)]
public unsafe struct MoWwiseMan
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public byte Unk_10;
    [FieldOffset(0x70)] public Vector4 Unk_70;
    [FieldOffset(0xA0)] public uint Unk_A0;
    [FieldOffset(0xA4)] public float Unk_A4;
    [FieldOffset(0xA8)] public float Unk_A8;
    [FieldOffset(0xAC)] public float Unk_AC;
    [FieldOffset(0xB0)] public float Unk_B0;
    [FieldOffset(0xB4)] public float Unk_B4;
    [FieldOffset(0xB8)] public uint Unk_B8;
    [FieldOffset(0xC0)] public ulong Unk_C0;
    [FieldOffset(0xC8)] public ulong Unk_C8;
    [FieldOffset(0xD0)] public byte Unk_D0;
    [FieldOffset(0xD4)] public uint Unk_D4;
    [FieldOffset(0xD8)] public uint Unk_D8;
    [FieldOffset(0x3E0)] public uint Unk_3E0;
    [FieldOffset(0x3E4)] public uint Unk_3E4;
    [FieldOffset(0x3E8)] public DLNonCopyable DLNonCopyable;
    [FieldOffset(0x954)] public uint Unk_954;
    [FieldOffset(0x964)] public uint Unk_964;
    [FieldOffset(0x96C)] public uint Unk_96C;
    [FieldOffset(0x970)] public uint Unk_970;
    [FieldOffset(0x974)] public uint Unk_974;
    [FieldOffset(0x978)] public uint Unk_978;
    [FieldOffset(0x984)] public uint Unk_984;
    [FieldOffset(0x988)] public uint Unk_988;
    [FieldOffset(0x9A0)] public ulong Unk_9A0;
    [FieldOffset(0x9A8)] public ulong Unk_9A8;
    [FieldOffset(0x9C8)] public ulong Unk_9C8;
    [FieldOffset(0xB88)] public ulong Unk_B88;
    [FieldOffset(0xB90)] public ulong Unk_B90;
}
