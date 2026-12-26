using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::ChrIns points to at 0x1A28. It has no vtable, so the game doesn't tell its name. Keeps track of the navmesh face the character stands on</summary>
[GameClass("NS_SPRJ::ChrIns+1A28")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x39)]
public unsafe struct ChrNavimeshFace
{
    /// <summary>The navmesh part below the character; null for none.</summary>
    [FieldOffset(0x0)]
    [Source("5B9460 finds it by the face; A06860 asks whether it can be used")]
    public nint Navimesh;

    [FieldOffset(0x8)]
    [Source("5B9460 moves Navimesh here first")]
    public nint PreviousNavimesh;

    /// <summary>Number of the loaded navmesh part, -1 for none.</summary>
    [FieldOffset(0x10)]
    [Source("5B9460 stores the first half of the face search")]
    public int NavimeshId;

    /// <summary>Face in that part, -1 for none.</summary>
    [FieldOffset(0x14)]
    [Source("5B9460 stores the second half of the face search")]
    public int FaceIndex;

    [FieldOffset(0x18)]
    [Source("5B9460 moves NavimeshId here first")]
    public int PreviousNavimeshId;

    [FieldOffset(0x1C)]
    [Source("5B9460 moves FaceIndex here first")]
    public int PreviousFaceIndex;

    [FieldOffset(0x28)]
    [Source("A067E0 takes the position from it")]
    public ChrIns* Owner;

    /// <summary>The face is searched anew in the next update.</summary>
    [FieldOffset(0x38)]
    [Source("A067E0 passes it to 5B9460, which then searches even when nothing moved, and clears it")]
    public bool IsSearchForced;
}
