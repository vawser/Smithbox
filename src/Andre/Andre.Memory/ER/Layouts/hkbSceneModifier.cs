using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>hkbSceneModifier. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("hkbSceneModifier", Vtable = 0x2B8B050)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct hkbSceneModifier
{
    [FieldOffset(0x0)]
    public hkReferencedObject Base;
}
