using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSBulletManagerImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSBulletManagerImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x258)]
public unsafe struct CSBulletManager
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x8)] public CSBulletIns* BulletIns;
    [FieldOffset(0x10)] public CSBulletIns* BulletIns_10;
    [FieldOffset(0x18)] public uint Unk_18;
    [FieldOffset(0x1C)] public uint Unk_1C;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x28)] public CSBulletManager_28* Unk_28;
    [FieldOffset(0x30)] public CSBulletManager_28* Unk_30;
    [FieldOffset(0x38)] public uint Unk_38;
    [FieldOffset(0x3C)] public uint Unk_3C;
    [FieldOffset(0x40)] public ulong Unk_40;
    [FieldOffset(0x48)] public CSBulletManager_48* Unk_48;
    [FieldOffset(0x50)] public CSBulletManager_48* Unk_50;
    [FieldOffset(0x58)] public uint Unk_58;
    [FieldOffset(0x60)] public ulong Unk_60;
    [FieldOffset(0x68)] public byte Unk_68;
    [FieldOffset(0x70)] public CSBulletManager_70* Unk_70;
    [FieldOffset(0x78)] public ulong Unk_78;
    [FieldOffset(0x80)] public ulong Unk_80;
    [FieldOffset(0x88)] public ulong Unk_88;
    [FieldOffset(0x90)] public ulong Unk_90;
    [FieldOffset(0x98)] public ulong Unk_98;
    [FieldOffset(0xA0)] public ulong Unk_A0;
    [FieldOffset(0xA8)] public ulong Unk_A8;
    [FieldOffset(0xB0)] public ulong Unk_B0;
    [FieldOffset(0xB8)] public ulong Unk_B8;
    [FieldOffset(0xC0)] public ulong Unk_C0;
    [FieldOffset(0xC8)] public ulong Unk_C8;
    [FieldOffset(0xD8)] public ulong Unk_D8;
    [FieldOffset(0xE0)] public ulong Unk_E0;
    [FieldOffset(0xE8)] public ulong Unk_E8;
    [FieldOffset(0x100)] public ulong Unk_100;
    [FieldOffset(0x108)] public ulong Unk_108;
    [FieldOffset(0x118)] public ulong Unk_118;
    [FieldOffset(0x120)] public ulong Unk_120;
    [FieldOffset(0x128)] public ulong Unk_128;
    [FieldOffset(0x130)] public ulong Unk_130;
    [FieldOffset(0x138)] public ulong Unk_138;
    [FieldOffset(0x158)] public ulong Unk_158;
    [FieldOffset(0x160)] public ulong Unk_160;
    [FieldOffset(0x168)] public ulong Unk_168;
    [FieldOffset(0x170)] public ulong Unk_170;
    [FieldOffset(0x178)] public byte Unk_178;
    [FieldOffset(0x180)] public ulong Unk_180;
    [FieldOffset(0x188)] public ulong Unk_188;
    [FieldOffset(0x190)] public ulong Unk_190;
    [FieldOffset(0x198)] public byte Unk_198;
    [FieldOffset(0x19C)] public float Unk_19C;
    [FieldOffset(0x1A0)] public float Unk_1A0;
    [FieldOffset(0x1A4)] public uint Unk_1A4;
    [FieldOffset(0x1A8)] public uint Unk_1A8;
    [FieldOffset(0x1AC)] public uint Unk_1AC;
    [FieldOffset(0x1B4)] public uint Unk_1B4;
    [FieldOffset(0x1B8)] public uint Unk_1B8;
    [FieldOffset(0x1BC)] public uint Unk_1BC;
    [FieldOffset(0x1C0)] public byte Unk_1C0;
    [FieldOffset(0x1C1)] public byte Unk_1C1;
    [FieldOffset(0x1C2)] public byte Unk_1C2;
    [FieldOffset(0x1C3)] public byte Unk_1C3;
    [FieldOffset(0x1C4)] public byte Unk_1C4;
    [FieldOffset(0x1C5)] public byte Unk_1C5;
    [FieldOffset(0x1C6)] public byte Unk_1C6;
    [FieldOffset(0x1C7)] public byte Unk_1C7;
    [FieldOffset(0x1C8)] public byte Unk_1C8;
    [FieldOffset(0x1CC)] public float Unk_1CC;
    [FieldOffset(0x1D0)] public float Unk_1D0;
    [FieldOffset(0x1E0)] public Vector4 Unk_1E0;
    [FieldOffset(0x1F0)] public Vector4 Unk_1F0;
    [FieldOffset(0x200)] public Vector4 Unk_200;
    [FieldOffset(0x210)] public Vector4 Unk_210;
    [FieldOffset(0x220)] public Vector4 Unk_220;
    [FieldOffset(0x230)] public ulong Unk_230;
    [FieldOffset(0x238)] public ulong Unk_238;
    [FieldOffset(0x240)] public ulong Unk_240;
    [FieldOffset(0x248)] public ulong Unk_248;
    [FieldOffset(0x250)] public byte Unk_250;
    [FieldOffset(0x254)] public float Unk_254;
}
