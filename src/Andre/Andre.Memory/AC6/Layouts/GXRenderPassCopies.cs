using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What GXBS::GXDrawSceneManager points to at 0x2B0. It has no vtable, so the game doesn't tell its name. Keeps copies of a render pass so that it can be used again.</summary>
[GameClass("GXBS::GXDrawSceneManager+2B0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x68)]
public unsafe struct GXRenderPassCopies
{
    [FieldOffset(0x0)]
    [Source("function 23E2700 stores its argument at the start of the list CopiesBegin")]
    public nint CopiesAllocator;

    /// <summary>List of the copies.</summary>
    [FieldOffset(0x8)]
    [Source("25258A0 has the pass copy itself and adds the copy; 2525990 deletes them all")]
    public nint CopiesBegin;

    [FieldOffset(0x10)]
    [Source("25258A0 adds at the end")]
    public nint CopiesEnd;

    [FieldOffset(0x18)]
    [Source("25258A0 grows the list when CopiesEnd reaches it")]
    public nint CopiesCapacityEnd;

    [FieldOffset(0x58)]
    [Source("2525830 stores its first argument; 2525990 frees every copy with it")]
    public nint PassAllocator;

    /// <summary>Copy that is kept apart from the list.</summary>
    [FieldOffset(0x60)]
    [Source("2525830 stores the pass's own copy here before the list is filled; 2525990 deletes it")]
    public nint FirstCopy;
}
