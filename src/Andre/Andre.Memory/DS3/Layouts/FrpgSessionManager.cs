using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::FrpgSessionManagerImp</summary>
[GameClass("NS_SPRJ::FrpgSessionManagerImp", Vtable = 0x2820390, Size = 0x208)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x208)]
public unsafe struct FrpgSessionManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public byte Unk_8;

    [FieldOffset(0xC)]
    public uint Unk_C;

    [FieldOffset(0x10)]
    public DsPlayerDataMan* DsPlayerDataMan;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x78)]
    public ulong Unk_78;

    [FieldOffset(0x88)]
    public ulong Unk_88;

    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    [FieldOffset(0xD0)]
    public ulong Unk_D0;

    [FieldOffset(0xDC)]
    public uint Unk_DC;

    [FieldOffset(0x100)]
    public nint Unk_100;

    [FieldOffset(0x108)]
    public FrpgBlockPlayerList* BlockPlayerList;

    [FieldOffset(0x118)]
    public byte Unk_118;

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

    [FieldOffset(0x170)]
    public ulong Unk_170;

    [FieldOffset(0x178)]
    public CSVoiceChatManager* VoiceChatManager;

    [FieldOffset(0x1B0)]
    public ulong Unk_1B0;

    [FieldOffset(0x1D0)]
    public DLPlainLightMutex DLPlainLightMutex;
}
