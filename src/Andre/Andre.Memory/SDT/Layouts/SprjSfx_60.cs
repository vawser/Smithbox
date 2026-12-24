using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjSfxImp points to at 0x60. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::SprjSfxImp+60")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x4D0)]
public unsafe struct SprjSfx_60
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public GXSgEntity* GXSgEntity;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Points to a GXFFX::GXFfxManager</summary>
    [FieldOffset(0x18)]
    public nint GXFfxManager;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Points to a NS_SPRJ::SprjFfxSoundManager</summary>
    [FieldOffset(0x48)]
    public nint FfxSoundManager;

    [FieldOffset(0x50)]
    public uint Unk_50;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x68)]
    public uint Unk_68;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0xE0)]
    public ulong Unk_E0;

    [FieldOffset(0x100)]
    public GXRenderTarget2D* GXRenderTarget2D;

    [FieldOffset(0x108)]
    public GXRenderTarget2D* GXRenderTarget2D_108;

    [FieldOffset(0x110)]
    public SprjFfxDebugDrawer* FfxDebugDrawer;

    [FieldOffset(0x4B0)]
    public byte Unk_4B0;

    [FieldOffset(0x4C8)]
    public ulong Unk_4C8;
}
