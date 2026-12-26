using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GuiFramework::GUISystem</summary>
[GameClass("GuiFramework::GUISystem", Vtable = 0x3275430, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct GUISystem
{
    [FieldOffset(0x0)]
    public GUIMsgReceiver Base;
}
