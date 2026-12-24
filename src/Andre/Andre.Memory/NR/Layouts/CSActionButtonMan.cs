using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSActionButtonManImp</summary>
[GameClass("CS::CSActionButtonManImp", Vtable = 0x2C79518, Size = 0xE8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE8)]
public unsafe struct CSActionButtonMan
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x28)] public uint Unk_28;
    [FieldOffset(0x2C)] public byte Unk_2C;
    [FieldOffset(0x30)] public uint Unk_30;
    [FieldOffset(0x34)] public uint Unk_34;
    [FieldOffset(0x38)] public Vector4 Unk_38;
    [FieldOffset(0x48)] public Vector4 Unk_48;
    [FieldOffset(0x58)] public Vector4 Unk_58;
    [FieldOffset(0x68)] public uint Unk_68;
    [FieldOffset(0x70)] public ulong Unk_70;
    [FieldOffset(0x78)] public byte Unk_78;
    [FieldOffset(0x84)] public uint Unk_84;
    [FieldOffset(0x88)] public FD4Time FD4Time;
    [FieldOffset(0x98)] public FD4Time FD4Time_98;
    [FieldOffset(0xA9)] public byte Unk_A9;
    [FieldOffset(0xAA)] public byte Unk_AA;
    [FieldOffset(0xAB)] public byte Unk_AB;
    [FieldOffset(0xAC)] public byte Unk_AC;
    [FieldOffset(0xAE)] public byte Unk_AE;
}
