using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSSfxImp</summary>
[GameClass("CS::CSSfxImp", Vtable = 0x2BC5450, Size = 0x2B0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2B0)]
public unsafe struct CSSfx
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x28)] public ulong Unk_28;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x38)] public ulong Unk_38;
    [FieldOffset(0x40)] public CSFfxShaderContainer* FfxShaderContainer;

    /// <summary>Points to a CS::CSFfxGxTextureRepository</summary>
    [FieldOffset(0x48)] public nint FfxGxTextureRepository;
    [FieldOffset(0x50)] public CSFfxFlverContainer* FfxFlverContainer;

    /// <summary>Points to a CS::CSFfxSoundManager</summary>
    [FieldOffset(0x58)] public nint FfxSoundManager;
    [FieldOffset(0x60)] public GXFfxSceneCtrl* GXFfxSceneCtrl;
    [FieldOffset(0x68)] public ulong Unk_68;
    [FieldOffset(0x70)] public ulong Unk_70;
    [FieldOffset(0x78)] public ulong Unk_78;
    [FieldOffset(0x80)] public ulong Unk_80;
    [FieldOffset(0x8A)] public byte Unk_8A;
    [FieldOffset(0x8C)] public uint Unk_8C;
    [FieldOffset(0xB0)] public ulong Unk_B0;
    [FieldOffset(0xB8)] public ulong Unk_B8;
    [FieldOffset(0xD0)] public ulong Unk_D0;
    [FieldOffset(0xD8)] public ulong Unk_D8;
    [FieldOffset(0xF0)] public ulong Unk_F0;
    [FieldOffset(0xF8)] public ulong Unk_F8;
    [FieldOffset(0x100)] public ulong Unk_100;
    [FieldOffset(0x110)] public CSExtparamResolver_forSfx* ExtparamResolver_forSfx;
    [FieldOffset(0x118)] public nint Unk_118;
    [FieldOffset(0x1A0)] public CSSfx_1A0* Unk_1A0;
    [FieldOffset(0x1A8)] public nint Unk_1A8;
    [FieldOffset(0x1B0)] public ulong Unk_1B0;
    [FieldOffset(0x1E0)] public ulong Unk_1E0;
    [FieldOffset(0x1E8)] public ulong Unk_1E8;
    [FieldOffset(0x200)] public ulong Unk_200;
    [FieldOffset(0x210)] public ulong Unk_210;
    [FieldOffset(0x218)] public ulong Unk_218;
    [FieldOffset(0x230)] public ulong Unk_230;
    [FieldOffset(0x238)] public ulong Unk_238;
    [FieldOffset(0x240)] public ulong Unk_240;
    [FieldOffset(0x250)] public ulong Unk_250;
    [FieldOffset(0x258)] public ulong Unk_258;
    [FieldOffset(0x260)] public ulong Unk_260;
    [FieldOffset(0x270)] public TCSDebugSfxReloadListenerProxy_CSSfx TCSDebugSfxReloadListenerProxy_CSSfx;
    [FieldOffset(0x288)] public ulong Unk_288;
    [FieldOffset(0x290)] public ulong Unk_290;
}
