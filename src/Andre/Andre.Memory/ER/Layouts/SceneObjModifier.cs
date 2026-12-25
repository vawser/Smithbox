using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::SceneObjModifier. Base of the menu classes that change an object of a Scaleform scene; only holds the reference count</summary>
[GameClass("CS::SceneObjModifier", Vtable = 0x2A963F8, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct SceneObjModifier
{
    [FieldOffset(0x0)]
    public DLReferenceCountObject Base;
}
