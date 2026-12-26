using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSHkBehDockingSceneModifier. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::CSHkBehDockingSceneModifier", Vtable = 0x2B71008)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSHkBehDockingSceneModifier
{
    [FieldOffset(0x0)]
    public hkbDockingSceneModifier Base;
}
