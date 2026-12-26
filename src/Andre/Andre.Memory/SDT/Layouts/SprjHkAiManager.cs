using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjHkAiManagerImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::SprjHkAiManagerImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct SprjHkAiManager
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>The Havok AI world: navmesh, path search and silhouettes</summary>
    [FieldOffset(0x8)]
    [Source("FD4E60 creates it")]
    public SprjHkAiWorld* World;

    /// <summary>Number of path searches the AI world has room for</summary>
    [FieldOffset(0x10)]
    [Source("constructor FD4CE0 copies it from its setup, where 1199740 puts 80h; FD4E60 passes it to the AI world")]
    public int PathRequestCapacity;

    /// <summary>Draws the navmesh and paths for debugging</summary>
    [FieldOffset(0x18)]
    [Source("asserted as pDebugDisp in FD9C90 and FD58D0")]
    public nint DebugDisplay;
}
