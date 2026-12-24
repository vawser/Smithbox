using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>hkaiPhysicsBridgeBase. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("hkaiPhysicsBridgeBase", Vtable = 0x2D0F300)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x6B)]
public unsafe struct hkaiPhysicsBridgeBase
{
    [FieldOffset(0x0)]
    public hkReferencedObject Base;
}
