using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSBulletManagerImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSBulletManagerImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x278)]
public unsafe struct CSBulletManager
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x8)] public CSBulletIns* BulletIns;
    [FieldOffset(0x10)] public CSBulletIns* BulletIns_10;
    [FieldOffset(0x18)] public uint Unk_18;
    [FieldOffset(0x1C)] public uint Unk_1C;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x28)] public ulong Unk_28;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x38)] public uint Unk_38;
    [FieldOffset(0x40)] public ulong Unk_40;
    [FieldOffset(0x48)] public CSBulletManager_48* Unk_48;
    [FieldOffset(0x50)] public CSBulletManager_48* Unk_50;
    [FieldOffset(0x58)] public uint Unk_58;
    [FieldOffset(0x60)] public ulong Unk_60;
    [FieldOffset(0x68)] public byte Unk_68;
    [FieldOffset(0x70)] public CSBulletManager_70* Unk_70;
    [FieldOffset(0x78)] public uint Unk_78;
    [FieldOffset(0x88)] public ulong Unk_88;
    [FieldOffset(0x90)] public ulong Unk_90;
    [FieldOffset(0xA0)] public ulong Unk_A0;
    [FieldOffset(0xA8)] public ulong Unk_A8;
    [FieldOffset(0xB0)] public ulong Unk_B0;
    [FieldOffset(0xB8)] public ulong Unk_B8;
    [FieldOffset(0xC0)] public ulong Unk_C0;
    [FieldOffset(0xC8)] public ulong Unk_C8;
    [FieldOffset(0xD0)] public ulong Unk_D0;
    [FieldOffset(0xD8)] public ulong Unk_D8;
    [FieldOffset(0xE0)] public ulong Unk_E0;
    [FieldOffset(0xF0)] public uint Unk_F0;
    [FieldOffset(0xF8)] public ulong Unk_F8;
    [FieldOffset(0x100)] public ulong Unk_100;
    [FieldOffset(0x108)] public ulong Unk_108;
    [FieldOffset(0x120)] public ulong Unk_120;
    [FieldOffset(0x128)] public ulong Unk_128;
    [FieldOffset(0x130)] public ulong Unk_130;
    [FieldOffset(0x140)] public ulong Unk_140;
    [FieldOffset(0x148)] public ulong Unk_148;
    [FieldOffset(0x150)] public ulong Unk_150;
    [FieldOffset(0x158)] public ulong Unk_158;
    [FieldOffset(0x180)] public ulong Unk_180;
    [FieldOffset(0x188)] public ulong Unk_188;
    [FieldOffset(0x190)] public ulong Unk_190;
    [FieldOffset(0x1A0)] public byte Unk_1A0;
    [FieldOffset(0x1A8)] public ulong Unk_1A8;
    [FieldOffset(0x1B8)] public ulong Unk_1B8;
    [FieldOffset(0x1C0)] public byte Unk_1C0;
    [FieldOffset(0x1C4)] public float Unk_1C4;
    [FieldOffset(0x1C8)] public float Unk_1C8;
    [FieldOffset(0x1CC)] public uint Unk_1CC;
    [FieldOffset(0x1D0)] public uint Unk_1D0;
    [FieldOffset(0x1D4)] public uint Unk_1D4;
    [FieldOffset(0x1DC)] public uint Unk_1DC;
    [FieldOffset(0x1E0)] public uint Unk_1E0;
    [FieldOffset(0x1E4)] public uint Unk_1E4;
    [FieldOffset(0x1E8)] public byte Unk_1E8;
    [FieldOffset(0x1E9)] public byte Unk_1E9;
    [FieldOffset(0x1EA)] public byte Unk_1EA;
    [FieldOffset(0x1EB)] public byte Unk_1EB;
    [FieldOffset(0x1EC)] public byte Unk_1EC;
    [FieldOffset(0x1ED)] public byte Unk_1ED;
    [FieldOffset(0x1EE)] public byte Unk_1EE;
    [FieldOffset(0x1EF)] public byte Unk_1EF;
    [FieldOffset(0x1F0)] public byte Unk_1F0;
    [FieldOffset(0x1F4)] public float Unk_1F4;
    [FieldOffset(0x1F8)] public float Unk_1F8;
    [FieldOffset(0x200)] public Vector4 Unk_200;
    [FieldOffset(0x210)] public Vector4 Unk_210;
    [FieldOffset(0x220)] public Vector4 Unk_220;
    [FieldOffset(0x230)] public Vector4 Unk_230;
    [FieldOffset(0x240)] public Vector4 Unk_240;
    [FieldOffset(0x250)] public ulong Unk_250;
    [FieldOffset(0x258)] public ulong Unk_258;
    [FieldOffset(0x260)] public ulong Unk_260;
    [FieldOffset(0x270)] public byte Unk_270;
    [FieldOffset(0x274)] public float Unk_274;
}
