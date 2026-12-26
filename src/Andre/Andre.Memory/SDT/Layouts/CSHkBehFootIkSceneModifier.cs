using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSHkBehFootIkSceneModifier. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::CSHkBehFootIkSceneModifier", Vtable = 0x2B71198)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x21C)]
public unsafe struct CSHkBehFootIkSceneModifier
{
    [FieldOffset(0x0)]
    public hkbSceneModifier Base;

    [FieldOffset(0x18)]
    public hkTaskGraph hkTaskGraph;
}
