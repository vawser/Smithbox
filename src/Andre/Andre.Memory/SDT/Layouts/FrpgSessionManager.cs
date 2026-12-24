using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::FrpgSessionManagerImp</summary>
[GameClass("NS_SPRJ::FrpgSessionManagerImp", Vtable = 0x29F9E88, Size = 0x1B8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1B8)]
public unsafe struct FrpgSessionManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public byte Unk_8;

    [FieldOffset(0xA)]
    public byte Unk_A;

    [FieldOffset(0xC)]
    public uint Unk_C;

    [FieldOffset(0x10)]
    public DsPlayerDataMan* DsPlayerDataMan;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x78)]
    public ulong Unk_78;

    [FieldOffset(0x80)]
    public ulong Unk_80;

    [FieldOffset(0x90)]
    public ulong Unk_90;

    [FieldOffset(0x98)]
    public ulong Unk_98;

    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    [FieldOffset(0xDC)]
    public uint Unk_DC;

    [FieldOffset(0xE0)]
    public uint Unk_E0;

    [FieldOffset(0xE4)]
    public uint Unk_E4;

    [FieldOffset(0xF0)]
    public float Unk_F0;

    [FieldOffset(0x100)]
    public nint Unk_100;

    [FieldOffset(0x108)]
    public FrpgBlockPlayerList* BlockPlayerList;

    [FieldOffset(0x110)]
    public float Unk_110;

    [FieldOffset(0x114)]
    public byte Unk_114;

    [FieldOffset(0x115)]
    public byte Unk_115;

    [FieldOffset(0x118)]
    public byte Unk_118;

    [FieldOffset(0x11C)]
    public byte Unk_11C;

    [FieldOffset(0x11D)]
    public byte Unk_11D;

    [FieldOffset(0x11F)]
    public byte Unk_11F;

    [FieldOffset(0x120)]
    public ulong Unk_120;

    [FieldOffset(0x128)]
    public ulong Unk_128;

    [FieldOffset(0x130)]
    public ulong Unk_130;

    [FieldOffset(0x138)]
    public uint Unk_138;

    [FieldOffset(0x148)]
    public FD4Time FD4Time;

    [FieldOffset(0x158)]
    public FD4Time FD4Time_158;

    [FieldOffset(0x168)]
    public uint Unk_168;

    [FieldOffset(0x16C)]
    public byte Unk_16C;

    [FieldOffset(0x16D)]
    public byte Unk_16D;

    [FieldOffset(0x178)]
    public CSVoiceChatManager* VoiceChatManager;

    [FieldOffset(0x180)]
    public byte Unk_180;

    [FieldOffset(0x181)]
    public byte Unk_181;

    /// <summary>vtable of an embedded DLKR::DLPlainLightMutex, whose own fields aren't traced</summary>
    [FieldOffset(0x188)]
    public nint DLPlainLightMutex;
}
