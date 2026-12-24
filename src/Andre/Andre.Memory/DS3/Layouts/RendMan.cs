using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::RendManImp</summary>
[GameClass("NS_SPRJ::RendManImp", Vtable = 0x29797A0, Size = 0xE0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE0)]
public unsafe struct RendMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public RendMan_8* Unk_8;

    [FieldOffset(0x10)]
    public StageRend* StageRend;

    [FieldOffset(0x18)]
    public CSOffscreenRend* OffscreenRend;

    [FieldOffset(0x20)]
    public GXSgLayerFlat* GXSgLayerFlat;

    [FieldOffset(0x28)]
    public CSSgEzDraw* SgEzDraw;

    [FieldOffset(0x30)]
    public SprjEzDraw* EzDraw;

    [FieldOffset(0x38)]
    public SprjEzDraw* EzDraw_38;

    [FieldOffset(0x40)]
    public SprjEzDraw* EzDraw_40;

    [FieldOffset(0x48)]
    public SprjEzDraw* EzDraw_48;

    [FieldOffset(0x50)]
    public SprjEzDraw* EzDraw_50;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x78)]
    public SprjEzDraw* EzDraw_78;

    [FieldOffset(0x80)]
    public RendMan_80* Unk_80;

    [FieldOffset(0x88)]
    public MenuRend* MenuRend;

    [FieldOffset(0x90)]
    public byte Unk_90;

    [FieldOffset(0x94)]
    public float Unk_94;

    [FieldOffset(0x98)]
    public float Unk_98;

    /// <summary>vtable of an embedded NS_SPRJ::CSGraphicsConfig, whose own fields aren't traced</summary>
    [FieldOffset(0xA0)]
    public nint GraphicsConfig;
}
