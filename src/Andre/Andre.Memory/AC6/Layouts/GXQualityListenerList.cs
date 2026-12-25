using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What GXSR::GXRenderingSystem points to at 0xD620. It has no vtable, so the game doesn't tell its name. List of the objects told when the quality settings change.</summary>
[GameClass("GXSR::GXRenderingSystem+D620")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct GXQualityListenerList
{
    [FieldOffset(0x0)]
    [Source("function 22EED00 gets the memory for a longer list from it")]
    public nint Allocator;

    [FieldOffset(0x8)]
    [Source("function 22E9930 tells every listener from here on about the quality settings; 22EAD30 searches from here to remove one")]
    public nint Begin;

    [FieldOffset(0x10)]
    [Source("function 22EDC20 adds a listener here")]
    public nint End;

    [FieldOffset(0x18)]
    [Source("function 22EDC20 makes the list longer when End reaches it")]
    public nint CapacityEnd;
}
