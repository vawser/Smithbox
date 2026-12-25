using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>hkaiPhysicsBridgeBase</summary>
[GameClass("hkaiPhysicsBridgeBase", Vtable = 0x3C9BEC0, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct hkaiPhysicsBridgeBase
{
    [FieldOffset(0x0)]
    public hkReferencedObject Base;

    /// <summary>Bits of the body types that make no obstacle</summary>
    [FieldOffset(0x30)]
    [Source("1C58CC0 refuses a body when one of its type bits is in it; 1CED720 sets 1Ch")]
    public byte IgnoredBodyTypes;

    /// <summary>Offset from physics to navigation positions</summary>
    [FieldOffset(0x40)]
    [Source("1C5A310 adds it to a position; 1CED720 sets it")]
    public Vector4 PhysicsOffset;
}
