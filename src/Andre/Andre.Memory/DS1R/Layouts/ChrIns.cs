using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::ChrIns. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_FRPG::ChrIns", Vtable = 0x131E008)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x525)]
public unsafe struct ChrIns
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public uint Unk_8;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x58)]
    public uint Unk_58;

    [FieldOffset(0x5C)]
    public uint Unk_5C;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    [FieldOffset(0xBC)]
    public uint Unk_BC;

    [FieldOffset(0xD4)]
    public uint Unk_D4;

    [FieldOffset(0xD8)]
    public uint Unk_D8;

    [FieldOffset(0xDC)]
    public uint Unk_DC;

    [FieldOffset(0x140)]
    public Vector4 Unk_140;

    [FieldOffset(0x164)]
    public uint Unk_164;

    [FieldOffset(0x168)]
    public uint Unk_168;

    [FieldOffset(0x16C)]
    public uint Unk_16C;

    [FieldOffset(0x170)]
    public uint Unk_170;

    [FieldOffset(0x17C)]
    public uint Unk_17C;

    [FieldOffset(0x180)]
    public uint Unk_180;

    [FieldOffset(0x18C)]
    public uint Unk_18C;

    [FieldOffset(0x190)]
    public uint Unk_190;

    [FieldOffset(0x1C8)]
    public ulong Unk_1C8;

    [FieldOffset(0x1D8)]
    public ulong Unk_1D8;

    [FieldOffset(0x1E0)]
    public float Unk_1E0;

    [FieldOffset(0x1E4)]
    public float Unk_1E4;

    [FieldOffset(0x1F0)]
    public float Unk_1F0;

    [FieldOffset(0x1F4)]
    public float Unk_1F4;

    [FieldOffset(0x254)]
    public float Unk_254;

    [FieldOffset(0x25C)]
    public float Unk_25C;

    [FieldOffset(0x260)]
    public byte Unk_260;

    [FieldOffset(0x261)]
    public byte Unk_261;

    [FieldOffset(0x278)]
    public ulong Unk_278;

    [FieldOffset(0x280)]
    public ulong Unk_280;

    [FieldOffset(0x2A5)]
    public byte Unk_2A5;

    [FieldOffset(0x2A6)]
    public byte Unk_2A6;

    [FieldOffset(0x2A7)]
    public byte Unk_2A7;

    [FieldOffset(0x2A8)]
    public byte Unk_2A8;

    [FieldOffset(0x2A9)]
    public byte Unk_2A9;

    [FieldOffset(0x2AA)]
    public byte Unk_2AA;

    [FieldOffset(0x2B0)]
    public uint Unk_2B0;

    [FieldOffset(0x2D0)]
    public ulong Unk_2D0;

    [FieldOffset(0x2E0)]
    public uint Unk_2E0;

    [FieldOffset(0x2E4)]
    public byte Unk_2E4;

    [FieldOffset(0x324)]
    public float Unk_324;

    [FieldOffset(0x328)]
    public float Unk_328;

    [FieldOffset(0x32C)]
    public float Unk_32C;

    [FieldOffset(0x330)]
    public float Unk_330;

    [FieldOffset(0x334)]
    public Vector4 Unk_334;

    [FieldOffset(0x344)]
    public Vector4 Unk_344;

    [FieldOffset(0x354)]
    public uint Unk_354;

    [FieldOffset(0x35C)]
    public ushort Unk_35C;

    [FieldOffset(0x370)]
    public ulong Unk_370;

    [FieldOffset(0x378)]
    public ulong Unk_378;

    [FieldOffset(0x380)]
    public float Unk_380;

    [FieldOffset(0x384)]
    public byte Unk_384;

    [FieldOffset(0x3E8)]
    public uint Unk_3E8;

    [FieldOffset(0x3EC)]
    public uint Unk_3EC;

    [FieldOffset(0x3F8)]
    public uint Unk_3F8;

    [FieldOffset(0x418)]
    public uint Unk_418;

    [FieldOffset(0x41C)]
    public uint Unk_41C;

    [FieldOffset(0x420)]
    public uint Unk_420;

    [FieldOffset(0x424)]
    public uint Unk_424;

    [FieldOffset(0x428)]
    public uint Unk_428;

    [FieldOffset(0x42C)]
    public uint Unk_42C;

    [FieldOffset(0x430)]
    public uint Unk_430;

    [FieldOffset(0x434)]
    public uint Unk_434;

    [FieldOffset(0x438)]
    public float Unk_438;

    [FieldOffset(0x43C)]
    public float Unk_43C;

    [FieldOffset(0x440)]
    public float Unk_440;

    [FieldOffset(0x444)]
    public float Unk_444;

    [FieldOffset(0x448)]
    public ulong Unk_448;

    [FieldOffset(0x450)]
    public float Unk_450;

    [FieldOffset(0x454)]
    public float Unk_454;

    [FieldOffset(0x458)]
    public float Unk_458;

    [FieldOffset(0x460)]
    public byte Unk_460;

    [FieldOffset(0x464)]
    public uint Unk_464;

    [FieldOffset(0x478)]
    public float Unk_478;

    [FieldOffset(0x47C)]
    public byte Unk_47C;

    [FieldOffset(0x4B0)]
    public byte Unk_4B0;

    [FieldOffset(0x4B1)]
    public byte Unk_4B1;

    [FieldOffset(0x4B8)]
    public uint Unk_4B8;

    [FieldOffset(0x4BC)]
    public uint Unk_4BC;

    [FieldOffset(0x4E0)]
    public ulong Unk_4E0;

    [FieldOffset(0x524)]
    public byte Unk_524;
}
