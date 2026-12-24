using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>hkaiPhysicsWorldListener. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("hkaiPhysicsWorldListener", Vtable = 0x2CE1B28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x6B)]
public unsafe struct hkaiPhysicsWorldListener
{
    [FieldOffset(0x0)]
    public hkaiPhysicsBridgeBase Base;
}
