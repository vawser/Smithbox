using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>hkbDockingSceneModifier. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("hkbDockingSceneModifier", Vtable = 0x2B70FE0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct hkbDockingSceneModifier
{
    [FieldOffset(0x0)]
    public hkbSceneModifier Base;
}
