using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjBulletManagerImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::SprjBulletManagerImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1C6)]
public unsafe struct SprjBulletManager
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public SprjBulletIns* BulletIns;

    [FieldOffset(0x10)]
    public SprjBulletIns* BulletIns_10;

    [FieldOffset(0x18)]
    public uint Unk_18;

    [FieldOffset(0x1C)]
    public uint Unk_1C;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public SprjBulletManager_28* Unk_28;

    [FieldOffset(0x30)]
    public SprjBulletManager_28* Unk_30;

    [FieldOffset(0x38)]
    public uint Unk_38;

    [FieldOffset(0x3C)]
    public uint Unk_3C;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x48)]
    public SprjBulletManager_48* Unk_48;

    [FieldOffset(0x50)]
    public SprjBulletManager_48* Unk_50;

    [FieldOffset(0x58)]
    public uint Unk_58;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x68)]
    public byte Unk_68;

    [FieldOffset(0x70)]
    public SprjBulletManager_70* Unk_70;

    [FieldOffset(0x78)]
    public uint Unk_78;

    [FieldOffset(0x80)]
    public ulong Unk_80;

    [FieldOffset(0x88)]
    public ulong Unk_88;

    [FieldOffset(0x90)]
    public ulong Unk_90;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    [FieldOffset(0xD0)]
    public ulong Unk_D0;

    [FieldOffset(0xD8)]
    public ulong Unk_D8;

    [FieldOffset(0xE0)]
    public ulong Unk_E0;

    [FieldOffset(0xF8)]
    public ulong Unk_F8;

    [FieldOffset(0x100)]
    public ulong Unk_100;

    [FieldOffset(0x108)]
    public ulong Unk_108;

    [FieldOffset(0x118)]
    public ulong Unk_118;

    [FieldOffset(0x120)]
    public ulong Unk_120;

    [FieldOffset(0x128)]
    public ulong Unk_128;

    [FieldOffset(0x130)]
    public ulong Unk_130;

    [FieldOffset(0x140)]
    public ulong Unk_140;

    [FieldOffset(0x148)]
    public ulong Unk_148;

    [FieldOffset(0x150)]
    public ulong Unk_150;

    [FieldOffset(0x158)]
    public ulong Unk_158;

    [FieldOffset(0x160)]
    public ulong Unk_160;

    [FieldOffset(0x180)]
    public ulong Unk_180;

    [FieldOffset(0x188)]
    public ulong Unk_188;

    [FieldOffset(0x190)]
    public ulong Unk_190;

    [FieldOffset(0x1A0)]
    public byte Unk_1A0;

    [FieldOffset(0x1A1)]
    public byte Unk_1A1;

    [FieldOffset(0x1A4)]
    public float Unk_1A4;

    [FieldOffset(0x1B0)]
    public uint Unk_1B0;

    [FieldOffset(0x1B4)]
    public uint Unk_1B4;

    [FieldOffset(0x1B8)]
    public uint Unk_1B8;

    [FieldOffset(0x1C0)]
    public uint Unk_1C0;

    [FieldOffset(0x1C5)]
    public byte Unk_1C5;
}
