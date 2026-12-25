using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSSgEzDraw</summary>
[GameClass("CS::CSSgEzDraw", Vtable = 0x2B83650, Size = 0x90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct CSSgEzDraw
{
    [FieldOffset(0x0)]
    public GXSgEntity Base;

    /// <summary>vtable of an embedded GXBS::GXDrawItem, whose own fields aren't traced</summary>
    [FieldOffset(0x80)]
    public nint GXDrawItem;

    [FieldOffset(0x88)]
    public CSEzDraw* EzDraw;
}
