using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSTutorialData. Saved list of the tutorials the player has seen</summary>
[GameClass("CS::CSTutorialData", Vtable = 0x29E7018, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSTutorialData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of SeenTutorials</summary>
    [FieldOffset(0x10)]
    [Source("2441A0 passes it as the head of the set; destructor 244320 frees the nodes through it")]
    public nint SeenTutorialsAllocator;

    /// <summary>Head node of the ordered set of TutorialParam IDs</summary>
    [FieldOffset(0x18)]
    [Source("the save 244730 writes each number in it; the load 244620 looks each one up in TutorialParam")]
    public nint SeenTutorials;

    /// <summary>Number of entries in SeenTutorials</summary>
    [FieldOffset(0x20)]
    [Source("the save 244730 writes it before the numbers")]
    public ulong SeenTutorialCount;
}
