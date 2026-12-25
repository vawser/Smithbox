using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSTutorialData. Saved list of the tutorials the player has seen</summary>
[GameClass("CS::CSTutorialData", Vtable = 0x2BE4938, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct CSTutorialData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of SeenTutorialsBegin</summary>
    [FieldOffset(0x10)]
    [Source("destructor 1EEB90 frees the list through it")]
    public nint SeenTutorialsAllocator;

    /// <summary>Entries of the tutorials that were seen, 8 bytes each</summary>
    [FieldOffset(0x18)]
    [Source("the save 1EF190 writes each entry in it")]
    public nint SeenTutorialsBegin;

    /// <summary>End of the entries in SeenTutorialsBegin</summary>
    [FieldOffset(0x20)]
    [Source("the save 1EF190 computes the count from it, which it writes before the entries")]
    public nint SeenTutorialsEnd;

    /// <summary>End of the memory of SeenTutorialsBegin</summary>
    [FieldOffset(0x28)]
    [Source("destructor 1EEB90 clears it with the list")]
    public nint SeenTutorialsCapacityEnd;
}
