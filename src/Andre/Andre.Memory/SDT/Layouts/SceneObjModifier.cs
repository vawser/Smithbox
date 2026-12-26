using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>AppMenu::SceneObjModifier</summary>
[GameClass("AppMenu::SceneObjModifier", Vtable = 0x2AA4700, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct SceneObjModifier
{
    [FieldOffset(0x0)]
    public DLReferenceCountObject Base;
}
