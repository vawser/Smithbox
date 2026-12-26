using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What GXBS::GXDrawSceneManager points to at 0x1B8. It has no vtable, so the game doesn't tell its name. Keeps copies of a render pass so that it can be used again.</summary>
[GameClass("GXBS::GXDrawSceneManager+1B8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct GXRenderPassCopies
{
    [FieldOffset(0x0)]
    [Source("2E7180 frees the list CopiesBegin with it")]
    public nint CopiesAllocator;

    /// <summary>List of the copies.</summary>
    [FieldOffset(0x8)]
    [Source("379A20 has the pass copy itself and adds the copy; 379B10 deletes them all")]
    public nint CopiesBegin;

    [FieldOffset(0x10)]
    [Source("379A20 adds at the end")]
    public nint CopiesEnd;

    [FieldOffset(0x18)]
    [Source("379A20 grows the list when CopiesEnd reaches it")]
    public nint CopiesCapacityEnd;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x24)]
    public byte Unk_24;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x28)]
    public nint DLNonCopyable;

    [FieldOffset(0x38)]
    [Source("1FB280 stores the allocator the copies were made with; 379B10 frees them through it")]
    public nint PassAllocator;

    /// <summary>Copy that is kept apart from the list.</summary>
    [FieldOffset(0x40)]
    [Source("1FB280 stores one more copy here; 379B10 deletes it apart from the list")]
    public nint FirstCopy;
}
