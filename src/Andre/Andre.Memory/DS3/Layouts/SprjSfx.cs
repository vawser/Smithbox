using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SprjSfxImp</summary>
[GameClass("NS_SPRJ::SprjSfxImp", Vtable = 0x2992EF8, Size = 0xF0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF0)]
public unsafe struct SprjSfx
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Points to a global4929E28</summary>
    [FieldOffset(0x27)]
    public nint Global_4929E28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x38)]
    public SprjFfxShaderContainer* FfxShaderContainer;

    /// <summary>Points to a NS_SPRJ::SprjFfxGxTextureRepository</summary>
    [FieldOffset(0x40)]
    public nint FfxGxTextureRepository;

    [FieldOffset(0x48)]
    public SprjFfxFlverContainer* FfxFlverContainer;

    /// <summary>Points to a NS_SPRJ::SprjFfxSoundManager</summary>
    [FieldOffset(0x50)]
    public nint FfxSoundManager;

    [FieldOffset(0x58)]
    public GXFfxSceneCtrl* GXFfxSceneCtrl;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x71)]
    public byte Unk_71;

    [FieldOffset(0x72)]
    public byte Unk_72;

    [FieldOffset(0x74)]
    public ulong Unk_74;

    [FieldOffset(0x7C)]
    public float Unk_7C;

    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    [FieldOffset(0xD8)]
    public SprjSfx_D8* Unk_D8;

    [FieldOffset(0xE0)]
    public nint Unk_E0;

    [FieldOffset(0xE8)]
    public ulong Unk_E8;
}
