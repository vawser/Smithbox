using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSEasingDiffValue</summary>
[GameClass("NS_SPRJ::CSEasingDiffValue", Vtable = 0x2BCCF60, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct CSEasingDiffValue
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public CSEasingValue EasingValue;
}
