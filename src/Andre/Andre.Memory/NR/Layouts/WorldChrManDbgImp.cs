using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::WorldChrManDbgImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::WorldChrManDbgImp", Vtable = 0x2C1BB30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10C)]
public unsafe struct WorldChrManDbgImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public byte Unk_8;

    [FieldOffset(0x9)]
    public byte Unk_9;

    [FieldOffset(0xA)]
    public byte Unk_A;

    [FieldOffset(0xB)]
    public byte Unk_B;

    [FieldOffset(0x1C)]
    public uint Unk_1C;

    [FieldOffset(0x20)]
    public uint Unk_20;

    [FieldOffset(0x3C)]
    public float Unk_3C;

    [FieldOffset(0x40)]
    public float Unk_40;

    [FieldOffset(0x44)]
    public float Unk_44;

    [FieldOffset(0x48)]
    public float Unk_48;

    [FieldOffset(0x4C)]
    public float Unk_4C;

    [FieldOffset(0x50)]
    public float Unk_50;

    [FieldOffset(0x54)]
    public float Unk_54;

    [FieldOffset(0x58)]
    public float Unk_58;

    [FieldOffset(0x5C)]
    public float Unk_5C;

    [FieldOffset(0x60)]
    public byte Unk_60;

    [FieldOffset(0x61)]
    public byte Unk_61;

    [FieldOffset(0x63)]
    public byte Unk_63;

    [FieldOffset(0x65)]
    public byte Unk_65;

    [FieldOffset(0x66)]
    public byte Unk_66;

    [FieldOffset(0x67)]
    public byte Unk_67;

    [FieldOffset(0x68)]
    public byte Unk_68;

    [FieldOffset(0x69)]
    public byte Unk_69;

    [FieldOffset(0x6C)]
    public float Unk_6C;

    [FieldOffset(0x70)]
    public float Unk_70;

    [FieldOffset(0x74)]
    public float Unk_74;

    [FieldOffset(0x78)]
    public uint Unk_78;

    [FieldOffset(0x7C)]
    public uint Unk_7C;

    [FieldOffset(0x80)]
    public uint Unk_80;

    [FieldOffset(0x84)]
    public uint Unk_84;

    [FieldOffset(0x88)]
    public uint Unk_88;

    [FieldOffset(0x8C)]
    public float Unk_8C;

    [FieldOffset(0x90)]
    public byte Unk_90;

    [FieldOffset(0x94)]
    public float Unk_94;

    [FieldOffset(0x98)]
    public float Unk_98;

    [FieldOffset(0x9C)]
    public float Unk_9C;

    [FieldOffset(0xA0)]
    public float Unk_A0;

    [FieldOffset(0xA8)]
    public PlayerPadManipulator* PlayerPadManipulator;

    /// <summary>Points to a CS::PlayerSessionHolder</summary>
    [FieldOffset(0xB0)]
    public nint PlayerSessionHolder;

    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    [FieldOffset(0xC0)]
    public byte Unk_C0;

    [FieldOffset(0xC1)]
    public byte Unk_C1;

    [FieldOffset(0xC2)]
    public byte Unk_C2;

    [FieldOffset(0xC4)]
    public float Unk_C4;

    [FieldOffset(0xC8)]
    public float Unk_C8;

    [FieldOffset(0xCC)]
    public float Unk_CC;

    [FieldOffset(0xD4)]
    public uint Unk_D4;

    [FieldOffset(0xD8)]
    public uint Unk_D8;

    [FieldOffset(0xDC)]
    public uint Unk_DC;

    [FieldOffset(0xE0)]
    public byte Unk_E0;

    [FieldOffset(0xE4)]
    public uint Unk_E4;

    [FieldOffset(0xE8)]
    public uint Unk_E8;

    [FieldOffset(0xEC)]
    public byte Unk_EC;

    [FieldOffset(0xF0)]
    public uint Unk_F0;

    [FieldOffset(0xF4)]
    public uint Unk_F4;

    [FieldOffset(0xF8)]
    public byte Unk_F8;

    [FieldOffset(0xFC)]
    public float Unk_FC;

    [FieldOffset(0x100)]
    public float Unk_100;

    [FieldOffset(0x108)]
    public float Unk_108;
}
