using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSSgEzDraw</summary>
[GameClass("NS_SPRJ::CSSgEzDraw", Vtable = 0x2B69720, Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct CSSgEzDraw
{
    [FieldOffset(0x0)]
    public GXSgEntity Base;

    [FieldOffset(0x78)]
    public SprjEzDraw* EzDraw;
}
