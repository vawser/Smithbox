using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSMenuManImp</summary>
[GameClass("CS::CSMenuManImp", Vtable = 0x2C3AD00, Size = 0x8D0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8D0)]
public unsafe struct CSMenuMan
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x38)] public ulong Unk_38;
    [FieldOffset(0x40)] public byte Unk_40;
    [FieldOffset(0x41)] public byte Unk_41;
    [FieldOffset(0x42)] public byte Unk_42;
    [FieldOffset(0x48)] public uint Unk_48;
    [FieldOffset(0x4D)] public byte Unk_4D;
    [FieldOffset(0xA0)] public ulong Unk_A0;
    [FieldOffset(0x144)] public uint Unk_144;
    [FieldOffset(0x14C)] public uint Unk_14C;
    [FieldOffset(0x1AC)] public uint Unk_1AC;
    [FieldOffset(0x33C)] public uint Unk_33C;
    [FieldOffset(0x340)] public uint Unk_340;
    [FieldOffset(0x348)] public uint Unk_348;
    [FieldOffset(0x39C)] public uint Unk_39C;
    [FieldOffset(0x3A0)] public uint Unk_3A0;
    [FieldOffset(0x4A8)] public uint Unk_4A8;
    [FieldOffset(0x4AC)] public uint Unk_4AC;
    [FieldOffset(0x66E)] public byte Unk_66E;
    [FieldOffset(0x670)] public CSPlayerMenuCtrl PlayerMenuCtrl;
    [FieldOffset(0x7A8)] public ulong Unk_7A8;
    [FieldOffset(0x7B0)] public ulong Unk_7B0;
    [FieldOffset(0x870)] public byte Unk_870;
    [FieldOffset(0x871)] public byte Unk_871;
    [FieldOffset(0x872)] public byte Unk_872;
    [FieldOffset(0x878)] public ulong Unk_878;
    [FieldOffset(0x880)] public ulong Unk_880;
    [FieldOffset(0x888)] public ulong Unk_888;
    [FieldOffset(0x8B8)] public byte Unk_8B8;
    [FieldOffset(0x8BB)] public byte Unk_8BB;
    [FieldOffset(0x8BC)] public byte Unk_8BC;
    [FieldOffset(0x8BD)] public byte Unk_8BD;
    [FieldOffset(0x8BE)] public byte Unk_8BE;
    [FieldOffset(0x8BF)] public byte Unk_8BF;
    [FieldOffset(0x8C1)] public byte Unk_8C1;
    [FieldOffset(0x8C4)] public byte Unk_8C4;
    [FieldOffset(0x8C5)] public byte Unk_8C5;
    [FieldOffset(0x8C6)] public byte Unk_8C6;
}
