using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSBehRaycastInterface. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSBehRaycastInterface", Vtable = 0x2C9D170)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSBehRaycastInterface
{
    [FieldOffset(0x0)]
    public hkReferencedObject Base;

    /// <summary>vtable of an embedded hkbSpatialQueryInterface, whose own fields aren't traced</summary>
    [FieldOffset(0x18)]
    public nint hkbSpatialQueryInterface;
}
