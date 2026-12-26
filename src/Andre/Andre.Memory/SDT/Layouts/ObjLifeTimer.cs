using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::ObjIns points to at 0x308. It has no vtable, so the game doesn't tell its name. Removes an object after a time</summary>
[GameClass("NS_SPRJ::ObjIns+308")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x14)]
public unsafe struct ObjLifeTimer
{
    /// <summary>The object it belongs to.</summary>
    [FieldOffset(0x0)]
    [Source("882C30 fades and removes this object")]
    public ObjIns* Object;

    /// <summary>Seconds until the object is removed.</summary>
    [FieldOffset(0x10)]
    [Source("882C30 takes the frame time off")]
    public float RemainingTime;
}
