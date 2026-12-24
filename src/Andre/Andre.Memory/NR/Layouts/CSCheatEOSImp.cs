using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSCheatEOSImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSCheatEOSImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF0)]
public unsafe struct CSCheatEOSImp
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x40)] public ulong Unk_40;
    [FieldOffset(0x48)] public ulong Unk_48;
    [FieldOffset(0x50)] public ulong Unk_50;
    [FieldOffset(0x58)] public ulong Unk_58;
    [FieldOffset(0x60)] public ulong Unk_60;
    [FieldOffset(0x70)] public byte Unk_70;
    [FieldOffset(0x74)] public uint Unk_74;
    [FieldOffset(0x78)] public uint Unk_78;
    [FieldOffset(0x80)] public ulong Unk_80;
    [FieldOffset(0x88)] public ulong Unk_88;
    [FieldOffset(0x90)] public ulong Unk_90;
    [FieldOffset(0x98)] public byte Unk_98;
    [FieldOffset(0x9C)] public float Unk_9C;
    [FieldOffset(0xA0)] public uint Unk_A0;
    [FieldOffset(0xA4)] public byte Unk_A4;
    [FieldOffset(0xA8)] public ulong Unk_A8;
    [FieldOffset(0xE8)] public ulong Unk_E8;
}
