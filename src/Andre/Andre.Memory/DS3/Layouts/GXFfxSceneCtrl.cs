using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>GXFFX::GXFfxSceneCtrl</summary>
[GameClass("GXFFX::GXFfxSceneCtrl", Vtable = 0x3D64008, Size = 0x6C0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x6C0)]
public unsafe struct GXFfxSceneCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public GXSgEntity* GXSgEntity;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public GXFfxManager* GXFfxManager;

    [FieldOffset(0x20)]
    public byte Unk_20;

    [FieldOffset(0x28)]
    public GXFfxGraphicsResourceManager* GXFfxGraphicsResourceManager;

    [FieldOffset(0x30)]
    public uint Unk_30;

    [FieldOffset(0x34)]
    public uint Unk_34;

    [FieldOffset(0x38)]
    public uint Unk_38;

    [FieldOffset(0x3C)]
    public uint Unk_3C;

    [FieldOffset(0x40)]
    public uint Unk_40;

    [FieldOffset(0x44)]
    public byte Unk_44;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x50)]
    public Vector4 Unk_50;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x70)]
    public GXFfxSceneCtrl* Unk_70;

    [FieldOffset(0x90)]
    public ulong Unk_90;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    /// <summary>Points to a NS_SPRJ::SprjFfxSoundManager</summary>
    [FieldOffset(0xB0)]
    public nint FfxSoundManager;

    [FieldOffset(0xB8)]
    public uint Unk_B8;

    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    [FieldOffset(0xD0)]
    public ulong Unk_D0;

    [FieldOffset(0xD8)]
    public uint Unk_D8;

    [FieldOffset(0xE0)]
    public ulong Unk_E0;

    [FieldOffset(0xE8)]
    public ulong Unk_E8;

    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    [FieldOffset(0xF8)]
    public ulong Unk_F8;

    [FieldOffset(0x100)]
    public ulong Unk_100;

    [FieldOffset(0x108)]
    public ulong Unk_108;

    [FieldOffset(0x14C)]
    public uint Unk_14C;

    [FieldOffset(0x150)]
    public GXRenderToTexture GXRenderToTexture;

    [FieldOffset(0x1B0)]
    public GXRenderToTexture GXRenderToTexture_1B0;

    [FieldOffset(0x210)]
    public uint Unk_210;

    [FieldOffset(0x218)]
    public ulong Unk_218;

    [FieldOffset(0x220)]
    public ulong Unk_220;

    [FieldOffset(0x228)]
    public ulong Unk_228;

    [FieldOffset(0x230)]
    public ulong Unk_230;

    [FieldOffset(0x238)]
    public GXTextureBase* GXTextureBase;

    [FieldOffset(0x240)]
    public GXTextureBase* GXTextureBase_240;

    [FieldOffset(0x248)]
    public SprjSfx_D8* Unk_248;

    /// <summary>vtable of an embedded GXBS::GXTestVolume, whose own fields aren't traced</summary>
    [FieldOffset(0x2A0)]
    public nint GXTestVolume;

    [FieldOffset(0x588)]
    public ulong Unk_588;

    [FieldOffset(0x590)]
    public byte Unk_590;

    [FieldOffset(0x598)]
    public ulong Unk_598;

    [FieldOffset(0x5A0)]
    public ulong Unk_5A0;

    [FieldOffset(0x5B0)]
    public ulong Unk_5B0;

    [FieldOffset(0x5BE)]
    public byte Unk_5BE;

    [FieldOffset(0x5D8)]
    public ulong Unk_5D8;

    [FieldOffset(0x638)]
    public ulong Unk_638;

    [FieldOffset(0x648)]
    public ulong Unk_648;

    [FieldOffset(0x658)]
    public byte Unk_658;

    [FieldOffset(0x660)]
    public ulong Unk_660;

    [FieldOffset(0x678)]
    public ulong Unk_678;

    [FieldOffset(0x680)]
    public ulong Unk_680;

    [FieldOffset(0x690)]
    public ulong Unk_690;

    [FieldOffset(0x698)]
    public ulong Unk_698;

    [FieldOffset(0x6A0)]
    public ulong Unk_6A0;
}
