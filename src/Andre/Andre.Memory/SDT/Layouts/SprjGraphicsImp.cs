using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjGraphicsImp</summary>
[GameClass("NS_SPRJ::SprjGraphicsImp", Vtable = 0x2B5F398, Size = 0xE8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE8)]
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

    [FieldOffset(0x38)]
    public SprjGxResourceRepository_forGui* GxResourceRepository_forGui;

    /// <summary>Points to a NS_SPRJ::FdpGxShaderBundlerRepository</summary>
    [FieldOffset(0x40)]
    public nint GxShaderBundlerRepository;

    /// <summary>Points to a NS_SPRJ::FdpGxShaderBundlerDebugRepository</summary>
    [FieldOffset(0x48)]
    public nint GxShaderBundlerDebugRepository;

    [FieldOffset(0x50)]
    public SprjFlverResourceFactory* FlverResourceFactory;

    [FieldOffset(0x58)]
    public SprjFlverDrawSystem* FlverDrawSystem;

    [FieldOffset(0x60)]
    public SprjPostProcessManager* PostProcessManager;

    [FieldOffset(0x68)]
    public SprjScreenCapture* ScreenCapture;

    [FieldOffset(0x70)]
    public CsEnvMapCapture* CsEnvMapCapture;

    /// <summary>Points to a NS_SPRJ::SprjFD4GxSystemMessageListener</summary>
    [FieldOffset(0x78)]
    public nint GxSystemMessageListener;

    [FieldOffset(0x80)]
    public GXVisbTestSystem* GXVisbTestSystem;

    /// <summary>Points to a NS_SPRJ::CSFD4FlverModelDataInitializeHelper</summary>
    [FieldOffset(0x88)]
    public nint CSFD4FlverModelDataInitializeHelper;

    /// <summary>Points to a GXBS::IGXWorkerThreadCallback</summary>
    [FieldOffset(0x90)]
    public nint IGXWorkerThreadCallback;

    [FieldOffset(0x98)]
    public GXShaderContainer* GXShaderContainer;

    [FieldOffset(0xA0)]
    public byte Unk_A0;

    [FieldOffset(0xA8)]
    public SprjRand_forDLRandomGenerator_DLRandomGeneratorXorshift Rand_forDLRandomGenerator_DLRandomGeneratorXorshift;

    [FieldOffset(0xC0)]
    public uint Unk_C0;

    [FieldOffset(0xC4)]
    public uint Unk_C4;

    [FieldOffset(0xD0)]
    public byte Unk_D0;

    [FieldOffset(0xD1)]
    public byte Unk_D1;

    [FieldOffset(0xD2)]
    public byte Unk_D2;

    [FieldOffset(0xD4)]
    public byte Unk_D4;

    [FieldOffset(0xD8)]
    public uint Unk_D8;

    [FieldOffset(0xDF)]
    public byte Unk_DF;

    [FieldOffset(0xE0)]
    public byte Unk_E0;
}
