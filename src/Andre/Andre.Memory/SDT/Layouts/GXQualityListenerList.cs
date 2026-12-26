using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What GXSR::GXRenderingSystem points to at 0x12080. It has no vtable, so the game doesn't tell its name. List of the objects told when the quality settings change.</summary>
[GameClass("GXSR::GXRenderingSystem+12080")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct GXQualityListenerList
{
    [FieldOffset(0x0)]
    [Source("15FB10 allocates the bigger list with it")]
    public nint Allocator;

    [FieldOffset(0x8)]
    [Source("141F00 looks through the list for the scene context that is going away; 15F7E0 adds to it")]
    public nint ListenersBegin;

    [FieldOffset(0x10)]
    [Source("end of the list at +8, 15F7E0")]
    public nint ListenersEnd;

    [FieldOffset(0x18)]
    [Source("15F7E0 grows the list when the end reaches it")]
    public nint CapacityEnd;
}
