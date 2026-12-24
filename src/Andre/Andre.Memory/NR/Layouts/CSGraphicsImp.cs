using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSGraphicsImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSGraphicsImp", Vtable = 0x2C8C848)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xFC)]
public unsafe struct CSGraphicsImp
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x40)] public ulong Unk_40;
    [FieldOffset(0x50)] public ulong Unk_50;
    [FieldOffset(0x58)] public ulong Unk_58;
    [FieldOffset(0x60)] public ulong Unk_60;
    [FieldOffset(0x68)] public ulong Unk_68;
    [FieldOffset(0x80)] public ulong Unk_80;
    [FieldOffset(0x98)] public ulong Unk_98;
    [FieldOffset(0xA0)] public ulong Unk_A0;
    [FieldOffset(0xB8)] public byte Unk_B8;
    [FieldOffset(0xE4)] public byte Unk_E4;
    [FieldOffset(0xE5)] public byte Unk_E5;
    [FieldOffset(0xE6)] public byte Unk_E6;
    [FieldOffset(0xE8)] public byte Unk_E8;
    [FieldOffset(0xEC)] public uint Unk_EC;
    [FieldOffset(0xF1)] public byte Unk_F1;
    [FieldOffset(0xF8)] public byte Unk_F8;
    [FieldOffset(0xFB)] public byte Unk_FB;
}
