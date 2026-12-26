using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXUT::GXGUISystem</summary>
[GameClass("GXUT::GXGUISystem", Vtable = 0x3288C70, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct GXGUISystem
{
    [FieldOffset(0x0)]
    public GUISystem Base;
}
