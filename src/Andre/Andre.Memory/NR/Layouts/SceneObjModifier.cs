using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::SceneObjModifier. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::SceneObjModifier", Vtable = 0x2C38070)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct SceneObjModifier
{
    [FieldOffset(0x0)]
    public DLReferenceCountObject Base;
}
