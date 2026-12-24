using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSG::GXSgDrawable. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSG::GXSgDrawable", Vtable = 0x32419A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct GXSgDrawable
{
    [FieldOffset(0x0)]
    public GXSgObject Base;
}
