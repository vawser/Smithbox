using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::StageRend points to at 0x768. It has no vtable, so the game doesn't tell its name. Places and draws the grass of the map.</summary>
[GameClass("CS::StageRend+768", Size = 0x820)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x820)]
public unsafe struct GrassManager
{
    /// <summary>Allocator for everything of the manager.</summary>
    [FieldOffset(0x0)]
    [Source("CD6D80 makes it at the start of the object (7624A26) and stores its address at 18h")]
    public CSGrassAllocator Allocator;

    /// <summary>The grass is started anew on the next update.</summary>
    [FieldOffset(0x6E2)]
    [Source("inferred: CD80F0 and CD8550 set it with ReadyWaitFrames; CD9AB0 handles two parts of the manager and clears it")]
    public bool IsResetRequested;

    /// <summary>Frames to wait before the grass counts as ready.</summary>
    [FieldOffset(0x6E4)]
    [Source("CD80F0 and CD8550 set 10; CD80D0 lowers it and answers true only at 0")]
    public uint ReadyWaitFrames;

    /// <summary>End of the list of grass that was added.</summary>
    [FieldOffset(0x7E8)]
    [Source("CD97A0 and CD9880 add the grass of a new asset or map piece at it")]
    public nint NewGrassEnd;

    [FieldOffset(0x7F0)]
    [Source("CD97A0 and CD9880 make the list larger when NewGrassEnd reaches it")]
    public nint NewGrassCapacityEnd;

    /// <summary>Head node of the set of simple grass models.</summary>
    [FieldOffset(0x800)]
    [Source("CDB090 empties it and adds simpleModelName of every GrassTypeParam row")]
    public nint SimpleModelNamesHead;

    /// <summary>Hides the grass near the camera for one update.</summary>
    [FieldOffset(0x810)]
    [Source("the cutscene action CSRemoHideNearbyGrassAct sets it (BB91A0); CDA160 reads and clears it")]
    public bool IsNearbyGrassHidden;
}
