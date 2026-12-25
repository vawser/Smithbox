using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSBehRaycastInterface. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSBehRaycastInterface", Vtable = 0x2B93C40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSBehRaycastInterface
{
    [FieldOffset(0x0)]
    public hkReferencedObject Base;

    /// <summary>vtable of an embedded hkaRaycastInterface, whose own fields aren't traced</summary>
    [FieldOffset(0x18)]
    public nint hkaRaycastInterface;
}
