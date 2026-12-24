using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSG::GXSgEntity</summary>
[GameClass("GXSG::GXSgEntity", Vtable = 0x2B4A8E0, Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct GXSgEntity
{
    [FieldOffset(0x0)]
    public GXSgDrawable Base;

    [FieldOffset(0x70)]
    public SprjSfx_60* Unk_70;
}
