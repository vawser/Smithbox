using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::FrpgSessionManagerImp</summary>
[GameClass("NS_FRPG::FrpgSessionManagerImp", Vtable = 0x136E640, Size = 0x3F8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3F8)]
public unsafe struct FrpgSessionManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0xF0)]
    public byte Unk_F0;

    [FieldOffset(0xF4)]
    public uint Unk_F4;

    [FieldOffset(0xF8)]
    public uint Unk_F8;

    [FieldOffset(0x100)]
    public DsPlayerDataMan* DsPlayerDataMan;

    [FieldOffset(0x110)]
    public ulong Unk_110;

    [FieldOffset(0x118)]
    public ulong Unk_118;

    [FieldOffset(0x128)]
    public ulong Unk_128;

    [FieldOffset(0x130)]
    public ulong Unk_130;

    [FieldOffset(0x158)]
    public ulong Unk_158;

    [FieldOffset(0x160)]
    public ulong Unk_160;

    [FieldOffset(0x170)]
    public ulong Unk_170;

    [FieldOffset(0x228)]
    public ulong Unk_228;

    [FieldOffset(0x230)]
    public ulong Unk_230;

    [FieldOffset(0x240)]
    public ulong Unk_240;

    [FieldOffset(0x248)]
    public ulong Unk_248;

    [FieldOffset(0x258)]
    public ulong Unk_258;

    [FieldOffset(0x260)]
    public ulong Unk_260;

    [FieldOffset(0x270)]
    public DLPlainLightMutex DLPlainLightMutex;

    [FieldOffset(0x318)]
    public nint Unk_318;

    [FieldOffset(0x320)]
    public FrpgBlockPlayerList* BlockPlayerList;

    [FieldOffset(0x32F)]
    public byte Unk_32F;

    [FieldOffset(0x334)]
    public float Unk_334;

    [FieldOffset(0x339)]
    public byte Unk_339;

    [FieldOffset(0x340)]
    public ulong Unk_340;

    [FieldOffset(0x348)]
    public ulong Unk_348;

    [FieldOffset(0x370)]
    public ulong Unk_370;

    [FieldOffset(0x378)]
    public ulong Unk_378;

    [FieldOffset(0x3D8)]
    public ulong Unk_3D8;
}
