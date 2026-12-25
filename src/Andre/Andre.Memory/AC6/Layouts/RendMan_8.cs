using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::RendManImp points to at 0x8. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::RendManImp+8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct RendMan_8
{
    [FieldOffset(0x0)]
    [Source("2466CB0 makes the memory for the scenes' threads with it; 2466DD0 grows the list through it (2466B00)")]
    public nint Allocator;

    /// <summary>Scenes that are drawn.</summary>
    [FieldOffset(0x8)]
    [Source("2466CB0 and 2466DD0 walk and grow the list")]
    public nint ScenesBegin;

    [FieldOffset(0x10)]
    [Source("2466DD0 adds at the end")]
    public nint ScenesEnd;

    [FieldOffset(0x18)]
    [Source("2466DD0 compares the end with it before it adds")]
    public nint ScenesCapacityEnd;
}
