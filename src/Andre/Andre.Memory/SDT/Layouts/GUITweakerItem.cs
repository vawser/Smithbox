using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GuiFramework::GUITweakerItem</summary>
[GameClass("GuiFramework::GUITweakerItem", Vtable = 0x3275E28, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct GUITweakerItem
{
    [FieldOffset(0x0)]
    public GUIMsgReceiver Base;
}
