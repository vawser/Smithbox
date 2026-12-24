using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SprjGraphicsImp</summary>
[GameClass("NS_SPRJ::SprjGraphicsImp", Vtable = 0x2957F98, Size = 0xD8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD8)]
public unsafe struct SprjGraphicsImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public SprjGxResourceRepository* GxResourceRepository;

    [FieldOffset(0x10)]
    public SprjGxResourceRepository_forPostProcess* GxResourceRepository_forPostProcess;

    [FieldOffset(0x18)]
    public SprjGxResourceRepository_forDecal* GxResourceRepository_forDecal;

    [FieldOffset(0x20)]
    public SprjGxResourceRepository_forEnvmap* GxResourceRepository_forEnvmap;

    [FieldOffset(0x28)]
    public SprjGxResourceRepository_forLightmap* GxResourceRepository_forLightmap;

    [FieldOffset(0x30)]
    public SprjGxResourceRepository_forGparam* GxResourceRepository_forGparam;

    /// <summary>Points to a NS_SPRJ::FdpGxShaderBundlerRepository</summary>
    [FieldOffset(0x38)]
    public nint GxShaderBundlerRepository;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x48)]
    public SprjFlverResourceFactory* FlverResourceFactory;

    [FieldOffset(0x50)]
    public SprjFlverDrawSystem* FlverDrawSystem;

    [FieldOffset(0x58)]
    public SprjPostProcessManager* PostProcessManager;

    [FieldOffset(0x60)]
    public SprjScreenCapture* ScreenCapture;

    [FieldOffset(0x68)]
    public CsEnvMapCapture* CsEnvMapCapture;

    /// <summary>Points to a NS_SPRJ::SprjFD4GxSystemMessageListener</summary>
    [FieldOffset(0x70)]
    public nint GxSystemMessageListener;

    [FieldOffset(0x78)]
    public GXVisbTestSystem* GXVisbTestSystem;

    [FieldOffset(0x80)]
    public ulong Unk_80;

    [FieldOffset(0x88)]
    public CSGxWorkerThreadCallback* GxWorkerThreadCallback;

    [FieldOffset(0x90)]
    public GXShaderContainer* GXShaderContainer;

    [FieldOffset(0x98)]
    public byte Unk_98;

    [FieldOffset(0x99)]
    public byte Unk_99;

    [FieldOffset(0xA0)]
    public SprjRand_forDLRandomGenerator_DLRandomGeneratorXorshift Rand_forDLRandomGenerator_DLRandomGeneratorXorshift;

    [FieldOffset(0xB8)]
    public uint Unk_B8;

    [FieldOffset(0xBC)]
    public uint Unk_BC;

    [FieldOffset(0xC0)]
    public uint Unk_C0;

    [FieldOffset(0xC4)]
    public uint Unk_C4;

    [FieldOffset(0xC8)]
    public byte Unk_C8;

    [FieldOffset(0xC9)]
    public byte Unk_C9;

    [FieldOffset(0xCA)]
    public byte Unk_CA;

    [FieldOffset(0xCC)]
    public byte Unk_CC;

    [FieldOffset(0xD0)]
    public uint Unk_D0;

    [FieldOffset(0xD6)]
    public byte Unk_D6;
}
