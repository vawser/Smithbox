using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSGraphicsImp</summary>
[GameClass("CS::CSGraphicsImp", Vtable = 0x2B6A638, Size = 0x130)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x130)]
public unsafe struct CSGraphicsImp
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public CSGxResourceRepository* GxResourceRepository;
    [FieldOffset(0x10)] public CSGxResourceRepository_forPostProcess* GxResourceRepository_forPostProcess;
    [FieldOffset(0x18)] public CSGxResourceRepository_forDecal* GxResourceRepository_forDecal;
    [FieldOffset(0x20)] public CSGxResourceRepository_forEnvmap* GxResourceRepository_forEnvmap;
    [FieldOffset(0x28)] public CSGxResourceRepository_forLightmap* GxResourceRepository_forLightmap;
    [FieldOffset(0x30)] public CSGxResourceRepository_forGparam* GxResourceRepository_forGparam;
    [FieldOffset(0x38)] public CSGxResourceRepository_forGui* GxResourceRepository_forGui;

    /// <summary>Points to a CS::CSGxShaderBundlerRepository</summary>
    [FieldOffset(0x40)] public nint GxShaderBundlerRepository;

    /// <summary>Points to a CS::CSGxShaderBundlerDebugRepository</summary>
    [FieldOffset(0x48)] public nint GxShaderBundlerDebugRepository;
    [FieldOffset(0x50)] public CSFlverResourceFactory* FlverResourceFactory;
    [FieldOffset(0x58)] public CSFlverDrawSystem* FlverDrawSystem;
    [FieldOffset(0x60)] public CSPostProcessManager* PostProcessManager;
    [FieldOffset(0x68)] public CSScreenCapture* ScreenCapture;
    [FieldOffset(0x70)] public CsEnvMapCapture* CsEnvMapCapture;

    /// <summary>Points to a CS::CSFD4GxSystemMessageListener</summary>
    [FieldOffset(0x78)] public nint CSFD4GxSystemMessageListener;
    [FieldOffset(0x80)] public GXVisbTestSystem* GXVisbTestSystem;

    /// <summary>Points to a GXBS::IGXWorkerThreadCallback</summary>
    [FieldOffset(0x88)] public nint IGXWorkerThreadCallback;
    [FieldOffset(0x90)] public GXShaderContainer* GXShaderContainer;
    [FieldOffset(0x98)] public CSGraphicsImp_98* Unk_98;
    [FieldOffset(0xA8)] public byte Unk_A8;
    [FieldOffset(0xA9)] public byte Unk_A9;
    [FieldOffset(0xB0)] public CSRand_forDLRandomGenerator_DLRandomGeneratorXorshift Rand_forDLRandomGenerator_DLRandomGeneratorXorshift;
    [FieldOffset(0xD4)] public byte Unk_D4;
    [FieldOffset(0xD5)] public byte Unk_D5;
    [FieldOffset(0xD6)] public byte Unk_D6;
    [FieldOffset(0xD7)] public byte Unk_D7;
    [FieldOffset(0xD8)] public byte Unk_D8;
    [FieldOffset(0xDC)] public uint Unk_DC;
    [FieldOffset(0xE1)] public byte Unk_E1;
    [FieldOffset(0xE8)] public byte Unk_E8;
    [FieldOffset(0xEB)] public byte Unk_EB;
    [FieldOffset(0x128)] public ulong Unk_128;
}
