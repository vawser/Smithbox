using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SprjSessionManagerImp</summary>
[GameClass("NS_SPRJ::SprjSessionManagerImp", Vtable = 0x2979258, Size = 0x398)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x398)]
public unsafe struct SprjSessionManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public FrpgSessionManager* SessionManager;

    [FieldOffset(0x140)]
    public ulong Unk_140;

    [FieldOffset(0x148)]
    public ulong Unk_148;

    [FieldOffset(0x158)]
    public ulong Unk_158;

    [FieldOffset(0x164)]
    public float Unk_164;

    [FieldOffset(0x168)]
    public uint Unk_168;

    [FieldOffset(0x16C)]
    public uint Unk_16C;

    [FieldOffset(0x170)]
    public byte Unk_170;

    [FieldOffset(0x171)]
    public byte Unk_171;

    [FieldOffset(0x178)]
    public ulong Unk_178;

    [FieldOffset(0x188)]
    public ulong Unk_188;

    [FieldOffset(0x190)]
    public ulong Unk_190;

    [FieldOffset(0x1A0)]
    public ulong Unk_1A0;

    [FieldOffset(0x1A8)]
    public SprjSessionManager_1A8* Unk_1A8;

    [FieldOffset(0x1B0)]
    public SprjSessionManager_1B0* Unk_1B0;

    [FieldOffset(0x1B8)]
    public ulong Unk_1B8;

    [FieldOffset(0x1C8)]
    public ulong Unk_1C8;

    [FieldOffset(0x1D0)]
    public ulong Unk_1D0;

    [FieldOffset(0x1E0)]
    public ulong Unk_1E0;

    [FieldOffset(0x1E8)]
    public ulong Unk_1E8;

    [FieldOffset(0x1F8)]
    public ulong Unk_1F8;

    [FieldOffset(0x200)]
    public DLPlainLightMutex DLPlainLightMutex;

    [FieldOffset(0x238)]
    public ulong Unk_238;

    [FieldOffset(0x250)]
    public ulong Unk_250;

    [FieldOffset(0x258)]
    public ulong Unk_258;

    [FieldOffset(0x260)]
    public ulong Unk_260;

    [FieldOffset(0x270)]
    public ulong Unk_270;

    [FieldOffset(0x278)]
    public ulong Unk_278;

    [FieldOffset(0x280)]
    public ulong Unk_280;

    [FieldOffset(0x290)]
    public ulong Unk_290;

    [FieldOffset(0x298)]
    public uint Unk_298;

    [FieldOffset(0x2A0)]
    public byte Unk_2A0;

    [FieldOffset(0x2A2)]
    public byte Unk_2A2;

    [FieldOffset(0x2A4)]
    public float Unk_2A4;

    [FieldOffset(0x2A8)]
    public ulong Unk_2A8;

    [FieldOffset(0x2B0)]
    public ulong Unk_2B0;

    [FieldOffset(0x2B8)]
    public ulong Unk_2B8;

    [FieldOffset(0x2C8)]
    public ulong Unk_2C8;

    [FieldOffset(0x2D0)]
    public DLPlainLightMutex DLPlainLightMutex_2D0;

    [FieldOffset(0x308)]
    public ulong Unk_308;

    [FieldOffset(0x310)]
    public ulong Unk_310;

    [FieldOffset(0x320)]
    public ulong Unk_320;

    [FieldOffset(0x354)]
    public uint Unk_354;

    [FieldOffset(0x358)]
    public FD4TimeTemplate_float FD4TimeTemplate_float;

    [FieldOffset(0x380)]
    public ulong Unk_380;

    [FieldOffset(0x388)]
    public ulong Unk_388;

    [FieldOffset(0x390)]
    public ulong Unk_390;
}
