using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GuiFramework::GUIAutoVLayoutScroll</summary>
[GameClass("GuiFramework::GUIAutoVLayoutScroll", Vtable = 0x3278420, Size = 0x130)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x130)]
public unsafe struct GUIAutoVLayoutScroll
{
    [FieldOffset(0x0)]
    public GUIWidget Base;

    /// <summary>Points to a GuiFramework::GUIAutoVLayout</summary>
    [FieldOffset(0x118)]
    public nint GUIAutoVLayout;
}
