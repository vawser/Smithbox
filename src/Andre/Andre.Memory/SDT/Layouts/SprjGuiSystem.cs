using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjGuiSystem</summary>
[GameClass("NS_SPRJ::SprjGuiSystem", Vtable = 0x2B4EAC0, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct SprjGuiSystem
{
    [FieldOffset(0x0)]
    public GXGUISystem Base;
}
