using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjWorldNvmManagerImp points to at 0x1CE8. It has no vtable, so the game doesn't tell its name. Keeps track of the navmesh face below a position.</summary>
[GameClass("NS_SPRJ::SprjWorldNvmManagerImp+1CE8", Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct StandingNavimeshFace
{
    /// <summary>The navmesh part below the position, null for none.</summary>
    [FieldOffset(0x0)]
    [Source("5B9460 finds it by the runtime ID of the face, 5B9270 returns it")]
    public nint Navimesh;

    [FieldOffset(0x8)]
    [Source("5B9460 moves Navimesh here first")]
    public nint PreviousNavimesh;

    /// <summary>Number of the loaded navmesh part, -1 for none.</summary>
    [FieldOffset(0x10)]
    [Source("5B9460 stores the first half of the face search 1039D00, 1039FD0 finds the part by it")]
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
}
