using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::SceneObjModifier</summary>
[GameClass("CS::SceneObjModifier", Vtable = 0x38E1B68, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct SceneObjModifier
{
    [FieldOffset(0x0)]
    public DLReferenceCountObject Base;
}
