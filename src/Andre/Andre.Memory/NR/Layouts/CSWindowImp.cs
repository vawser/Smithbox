using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSWindowImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSWindowImp", Vtable = 0x2CDCFA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x19B)]
public unsafe struct CSWindowImp
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x20)] public uint Unk_20;
    [FieldOffset(0x24)] public uint Unk_24;
    [FieldOffset(0x28)] public uint Unk_28;
    [FieldOffset(0x2C)] public uint Unk_2C;
    [FieldOffset(0x38)] public CSScreenModeCtrl* ScreenModeCtrl;
    [FieldOffset(0x40)] public ulong Unk_40;
    [FieldOffset(0x48)] public byte Unk_48;
    [FieldOffset(0x49)] public byte Unk_49;
    [FieldOffset(0x4C)] public ulong Unk_4C;
    [FieldOffset(0x54)] public uint Unk_54;
    [FieldOffset(0x58)] public uint Unk_58;
    [FieldOffset(0x5C)] public byte Unk_5C;
    [FieldOffset(0x5D)] public byte Unk_5D;
    [FieldOffset(0x5F)] public byte Unk_5F;
    [FieldOffset(0x60)] public byte Unk_60;
    [FieldOffset(0x61)] public byte Unk_61;
    [FieldOffset(0x64)] public uint Unk_64;
    [FieldOffset(0x68)] public ushort Unk_68;
    [FieldOffset(0x6C)] public ulong Unk_6C;
    [FieldOffset(0x74)] public ulong Unk_74;
    [FieldOffset(0x7C)] public ulong Unk_7C;
    [FieldOffset(0x84)] public uint Unk_84;
    [FieldOffset(0x8C)] public uint Unk_8C;
    [FieldOffset(0xD4)] public ulong Unk_D4;
    [FieldOffset(0xDC)] public ulong Unk_DC;
    [FieldOffset(0xE4)] public ulong Unk_E4;
    [FieldOffset(0xEC)] public uint Unk_EC;
    [FieldOffset(0xF0)] public uint Unk_F0;
    [FieldOffset(0x134)] public uint Unk_134;
    [FieldOffset(0x138)] public uint Unk_138;
    [FieldOffset(0x140)] public CSWindowImp_140* Unk_140;
    [FieldOffset(0x148)] public CSWindowImp_148* Unk_148;
    [FieldOffset(0x150)] public CSWindowImp_150* Unk_150;
    [FieldOffset(0x190)] public ulong Unk_190;
    [FieldOffset(0x199)] public byte Unk_199;
    [FieldOffset(0x19A)] public byte Unk_19A;
}
