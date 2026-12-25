using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What GXBS::GXDrawSceneManager points to at 0x1D8. It has no vtable, so the game doesn't tell its name. Keeps copies of a render pass so that it can be used again.</summary>
[GameClass("GXBS::GXDrawSceneManager+1D8", Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct GXRenderPassCopies
{
    [FieldOffset(0x0)]
    [Source("list allocator, freed by 1B68B00")]
    public nint CopiesAllocator;

    /// <summary>List of the copies.</summary>
    [FieldOffset(0x8)]
    [Source("1B68C90 has the pass copy itself and adds the copy; 1B68D80 deletes them all")]
    public nint CopiesBegin;

    [FieldOffset(0x10)]
    [Source("1B68C90 adds at the end")]
    public nint CopiesEnd;

    [FieldOffset(0x18)]
    [Source("1B68C90 grows the list when CopiesEnd reaches it")]
    public nint CopiesCapacityEnd;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x24)]
    public byte Unk_24;

    [FieldOffset(0x38)]
    [Source("1B68C20 stores its first argument; 1B68D80 frees every copy with it")]
    public nint PassAllocator;

    /// <summary>Copy that is kept apart from the list.</summary>
    [FieldOffset(0x40)]
    [Source("1B68C20 stores the pass's own copy here before the list is filled; 1B68D80 deletes it")]
    public nint FirstCopy;
}
