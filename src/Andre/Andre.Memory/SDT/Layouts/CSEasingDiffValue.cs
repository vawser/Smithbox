using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSEasingDiffValue. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::CSEasingDiffValue", Vtable = 0x2BCCF60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSEasingDiffValue
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>vtable of an embedded NS_SPRJ::CSEasingValue, whose own fields aren't traced</summary>
    [FieldOffset(0x10)]
    public nint EasingValue;
}
