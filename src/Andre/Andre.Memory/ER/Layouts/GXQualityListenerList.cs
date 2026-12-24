using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What GXSR::GXRenderingSystem points to at 0xD430. It has no vtable, so the game doesn't tell its name. List of the objects told when the quality settings change.</summary>
[GameClass("GXSR::GXRenderingSystem+D430", Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct GXQualityListenerList
{
    [FieldOffset(0x0)]
    [Source("used when the list grows")]
    public nint Allocator;

    [FieldOffset(0x8)]
    [Source("first listener")]
    public nint Begin;

    [FieldOffset(0x10)]
    [Source("listeners are added here")]
    public nint End;

    [FieldOffset(0x18)]
    [Source("the list grows when the end reaches it")]
    public nint CapacityEnd;
}
