using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjSfxImp</summary>
[GameClass("NS_SPRJ::SprjSfxImp", Vtable = 0x2BA6728, Size = 0x100)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x100)]
public unsafe struct SprjSfx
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
    public SprjFfxShaderContainer* FfxShaderContainer;

    /// <summary>Points to a NS_SPRJ::SprjFfxGxTextureRepository</summary>
    [FieldOffset(0x48)]
    public nint FfxGxTextureRepository;

    [FieldOffset(0x50)]
    public SprjFfxFlverContainer* FfxFlverContainer;

    /// <summary>Points to a NS_SPRJ::SprjFfxSoundManager</summary>
    [FieldOffset(0x58)]
    public nint FfxSoundManager;

    [FieldOffset(0x60)]
    public SprjSfx_60* Unk_60;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x78)]
    public uint Unk_78;

    [FieldOffset(0x7D)]
    public byte Unk_7D;

    [FieldOffset(0x7E)]
    public byte Unk_7E;

    [FieldOffset(0x80)]
    public ulong Unk_80;

    [FieldOffset(0x88)]
    public float Unk_88;

    [FieldOffset(0xD0)]
    public uint Unk_D0;

    [FieldOffset(0xD8)]
    public uint Unk_D8;

    [FieldOffset(0xE0)]
    public uint Unk_E0;

    [FieldOffset(0xE8)]
    public SprjFfxDebugDrawer* FfxDebugDrawer;

    [FieldOffset(0xF0)]
    public SprjSfx_F0* Unk_F0;

    [FieldOffset(0xF8)]
    public ulong Unk_F8;
}
