using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::StageRend points to at 0x730. It has no vtable, so the game doesn't tell its name. Places and draws the grass of the map. It starts with its own memory allocator, a CSGrassAllocator.</summary>
[GameClass("CS::StageRend+730", Size = 0x810)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x810)]
public unsafe struct GrassManager
{
    /// <summary>The grass is started anew on the next update.</summary>
    [FieldOffset(0x6A1)]
    [Source("inferred: functions B98550 and B989F0 set it with ReadyWaitFrames; function B995D0 handles two parts of the manager and clears it")]
    public bool IsResetRequested;

    /// <summary>Frames to wait before the grass counts as ready.</summary>
    [FieldOffset(0x6B0)]
    [Source("function B989F0 sets 10; function B98530 lowers it and answers true only at 0")]
    public uint ReadyWaitFrames;

    /// <summary>List of grass that was added.</summary>
    [FieldOffset(0x7D0)]
    [Source("first pointer of the list that B991E0 and B99330 add to")]
    public nint NewGrassBegin;

    /// <summary>End of the list of grass that was added.</summary>
    [FieldOffset(0x7D8)]
    [Source("functions B991E0 and B99330 add the grass of a new asset or map piece at it")]
    public nint NewGrassEnd;

    [FieldOffset(0x7E0)]
    [Source("functions B991E0 and B99330 make the list larger when NewGrassEnd reaches it")]
    public nint NewGrassCapacityEnd;

    /// <summary>Head node of the set of simple grass models.</summary>
    [FieldOffset(0x7F0)]
    [Source("function B9A560 empties it and adds simpleModelName of every GrassTypeParam row")]
    public nint SimpleModelNamesHead;

    /// <summary>Hides the grass near the camera for one update.</summary>
    [FieldOffset(0x800)]
    [Source("the cutscene action CSRemoHideNearbyGrassAct sets it (A90270); function B99740 reads and clears it")]
    public bool IsNearbyGrassHidden;
}
