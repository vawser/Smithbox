using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjSessionManagerImp</summary>
[GameClass("NS_SPRJ::SprjSessionManagerImp", Vtable = 0x2B8ADB8, Size = 0x388)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x388)]
public unsafe struct SprjSessionManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public FrpgSessionManager* SessionManager;

    [FieldOffset(0x160)]
    public ulong Unk_160;

    [FieldOffset(0x168)]
    public ulong Unk_168;

    [FieldOffset(0x17C)]
    public float Unk_17C;

    [FieldOffset(0x180)]
    public uint Unk_180;

    [FieldOffset(0x184)]
    public uint Unk_184;

    [FieldOffset(0x188)]
    public byte Unk_188;

    [FieldOffset(0x189)]
    public byte Unk_189;

    [FieldOffset(0x190)]
    public ulong Unk_190;

    [FieldOffset(0x198)]
    public ulong Unk_198;

    [FieldOffset(0x1A8)]
    public ulong Unk_1A8;

    [FieldOffset(0x1B0)]
    public ulong Unk_1B0;

    [FieldOffset(0x1C0)]
    public SprjSessionManager_1C0* Unk_1C0;

    [FieldOffset(0x1C8)]
    public SprjSessionManager_1C8* Unk_1C8;

    [FieldOffset(0x1D0)]
    public ulong Unk_1D0;

    [FieldOffset(0x1D8)]
    public ulong Unk_1D8;

    [FieldOffset(0x1E8)]
    public ulong Unk_1E8;

    [FieldOffset(0x1F0)]
    public ulong Unk_1F0;

    [FieldOffset(0x200)]
    public ulong Unk_200;

    [FieldOffset(0x208)]
    public ulong Unk_208;

    /// <summary>vtable of an embedded DLKR::DLPlainLightMutex, whose own fields aren't traced</summary>
    [FieldOffset(0x218)]
    public nint DLPlainLightMutex;

    [FieldOffset(0x248)]
    public ulong Unk_248;

    [FieldOffset(0x250)]
    public ulong Unk_250;

    [FieldOffset(0x268)]
    public ulong Unk_268;

    [FieldOffset(0x270)]
    public ulong Unk_270;

    [FieldOffset(0x278)]
    public ulong Unk_278;

    [FieldOffset(0x288)]
    public ulong Unk_288;

    [FieldOffset(0x290)]
    public ulong Unk_290;

    [FieldOffset(0x298)]
    public ulong Unk_298;

    [FieldOffset(0x2A8)]
    public uint Unk_2A8;

    [FieldOffset(0x2B0)]
    public byte Unk_2B0;

    [FieldOffset(0x2B2)]
    public byte Unk_2B2;

    [FieldOffset(0x2B4)]
    public float Unk_2B4;

    [FieldOffset(0x2B8)]
    public ulong Unk_2B8;

    [FieldOffset(0x2C0)]
    public ulong Unk_2C0;

    [FieldOffset(0x2C8)]
    public ulong Unk_2C8;

    [FieldOffset(0x2D0)]
    public ulong Unk_2D0;

    /// <summary>vtable of an embedded DLKR::DLPlainLightMutex, whose own fields aren't traced</summary>
    [FieldOffset(0x2E0)]
    public nint DLPlainLightMutex_2E0;

    [FieldOffset(0x310)]
    public ulong Unk_310;

    [FieldOffset(0x318)]
    public ulong Unk_318;

    [FieldOffset(0x320)]
    public ulong Unk_320;

    [FieldOffset(0x35C)]
    public uint Unk_35C;

    [FieldOffset(0x360)]
    public FD4TimeTemplate_float FD4TimeTemplate_float;
}
