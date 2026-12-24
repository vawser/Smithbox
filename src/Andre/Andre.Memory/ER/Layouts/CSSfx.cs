using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSSfxImp</summary>
[GameClass("CS::CSSfxImp", Vtable = 0x2BC5450, Size = 0x2B0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2B0)]
public unsafe struct CSSfx
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public CSFfxShaderContainer* FfxShaderContainer;

    /// <summary>Points to a CS::CSFfxGxTextureRepository</summary>
    [FieldOffset(0x48)]
    public nint FfxGxTextureRepository;

    [FieldOffset(0x50)]
    public CSFfxFlverContainer* FfxFlverContainer;

    /// <summary>Points to a CS::CSFfxSoundManager</summary>
    [FieldOffset(0x58)]
    public nint FfxSoundManager;

    [FieldOffset(0x60)]
    public GXFfxSceneCtrl* GXFfxSceneCtrl;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x78)]
    public ulong Unk_78;

    [FieldOffset(0x80)]
    public ulong Unk_80;

    /// <summary>Whether the effect manager is ready</summary>
    [FieldOffset(0x88)]
    [Source("set to 1 at the end of the constructor D90460")]
    public bool IsInitialized;

    /// <summary>Whether effects should pause</summary>
    [FieldOffset(0x89)]
    [Source("set by CSPauseMan (5556F0) and the cutscene code (BD4320, BD45A0)")]
    public bool IsPauseRequested;

    [FieldOffset(0x8A)]
    public byte Unk_8A;

    [FieldOffset(0x8B)]
    public byte Unk_8B;

    /// <summary>Row of MapMimicryEstablishmentParam with the disguises for the current place; -1 or a missing row = row 0</summary>
    [FieldOffset(0x8C)]
    [Source("400090 looks it up as a row of MapMimicryEstablishmentParam (D41880) and falls back to row 0")]
    public int MapMimicryParamId;

    [FieldOffset(0x90)]
    public float Unk_90;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    [FieldOffset(0xC8)]
    public byte Unk_C8;

    [FieldOffset(0xD0)]
    public ulong Unk_D0;

    [FieldOffset(0xD8)]
    public ulong Unk_D8;

    [FieldOffset(0xE0)]
    public ulong Unk_E0;

    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    [FieldOffset(0xF8)]
    public ulong Unk_F8;

    [FieldOffset(0x100)]
    public ulong Unk_100;

    [FieldOffset(0x110)]
    public CSExtparamResolver_forSfx* ExtparamResolver_forSfx;

    [FieldOffset(0x118)]
    public CSSfx_118* Unk_118;

    [FieldOffset(0x120)]
    public float Unk_120;

    [FieldOffset(0x124)]
    public float Unk_124;

    [FieldOffset(0x128)]
    public byte Unk_128;

    [FieldOffset(0x129)]
    public byte Unk_129;

    [FieldOffset(0x12B)]
    public byte Unk_12B;

    [FieldOffset(0x12D)]
    public byte Unk_12D;

    [FieldOffset(0x134)]
    public float Unk_134;

    [FieldOffset(0x180)]
    public uint Unk_180;

    [FieldOffset(0x184)]
    public uint Unk_184;

    [FieldOffset(0x188)]
    public uint Unk_188;

    [FieldOffset(0x18C)]
    public uint Unk_18C;

    /// <summary>Draws the effect IDs and boxes for debugging</summary>
    [FieldOffset(0x1A0)]
    [Source("the scene control switches its drawing")]
    public SfxDebugDrawer* DebugDrawer;

    [FieldOffset(0x1A8)]
    public nint Unk_1A8;

    [FieldOffset(0x1B0)]
    public ulong Unk_1B0;

    [FieldOffset(0x1C0)]
    public uint Unk_1C0;

    [FieldOffset(0x1C4)]
    public float Unk_1C4;

    [FieldOffset(0x1C8)]
    public float Unk_1C8;

    [FieldOffset(0x1CC)]
    public uint Unk_1CC;

    [FieldOffset(0x1D0)]
    public uint Unk_1D0;

    [FieldOffset(0x1D4)]
    public uint Unk_1D4;

    [FieldOffset(0x1DC)]
    public uint Unk_1DC;

    [FieldOffset(0x1E0)]
    public ulong Unk_1E0;

    [FieldOffset(0x1E8)]
    public ulong Unk_1E8;

    [FieldOffset(0x200)]
    public ulong Unk_200;

    [FieldOffset(0x210)]
    public ulong Unk_210;

    [FieldOffset(0x218)]
    public ulong Unk_218;

    [FieldOffset(0x230)]
    public ulong Unk_230;

    [FieldOffset(0x238)]
    public ulong Unk_238;

    [FieldOffset(0x240)]
    public ulong Unk_240;

    [FieldOffset(0x250)]
    public ulong Unk_250;

    [FieldOffset(0x258)]
    public ulong Unk_258;

    [FieldOffset(0x260)]
    public ulong Unk_260;

    [FieldOffset(0x270)]
    public TCSDebugSfxReloadListenerProxy_CSSfx TCSDebugSfxReloadListenerProxy_CSSfx;

    [FieldOffset(0x280)]
    public byte Unk_280;

    [FieldOffset(0x281)]
    public byte Unk_281;

    [FieldOffset(0x284)]
    public float Unk_284;

    [FieldOffset(0x288)]
    public ulong Unk_288;

    [FieldOffset(0x290)]
    public ulong Unk_290;

    [FieldOffset(0x2A4)]
    public uint Unk_2A4;

    [FieldOffset(0x2A8)]
    public byte Unk_2A8;
}
