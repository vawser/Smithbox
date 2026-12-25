using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::RendManImp points to at 0x8. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::RendManImp+8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct RendMan_8
{
    [FieldOffset(0x0)]
    [Source("allocator of the list after it")]
    public nint Allocator;

    /// <summary>Scenes that are drawn.</summary>
    [FieldOffset(0x8)]
    [Source("1ADC760 and 1ADC880 walk and grow the list")]
    public nint ScenesBegin;

    [FieldOffset(0x10)]
    [Source("1ADC880 adds at the end")]
    public nint ScenesEnd;

    [FieldOffset(0x18)]
    [Source("1ADC880 compares the end with it before it adds")]
    public nint ScenesCapacityEnd;
}
