using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::WorldInfo. Areas and blocks of the maps the game knows about</summary>
[GameClass("NS_SPRJ::WorldInfo", Vtable = 0x29DCAA0, Size = 0x1A90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1A90)]
public unsafe struct WorldInfo
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Number of map areas.</summary>
    [FieldOffset(0x8)]
    [Source("82BDF0 counts the areas; the loops over the array after it stop at this count")]
    public int AreaCount;

    /// <summary>Array of map areas.</summary>
    [FieldOffset(0x10)]
    [Source("82BDF0 makes WorldAreaInfo entries of 38h bytes")]
    public nint Areas;

    /// <summary>Number of map blocks.</summary>
    [FieldOffset(0x18)]
    [Source("82BDF0 counts the blocks")]
    public int BlockCount;

    /// <summary>Array of map blocks.</summary>
    [FieldOffset(0x20)]
    [Source("82BDF0 makes WorldBlockInfo entries of B0h bytes")]
    public nint Blocks;

    /// <summary>The list of areas and blocks is set up and no longer changes.</summary>
    [FieldOffset(0x28)]
    [Source("82BD50 sets it, 82C870 clears it; assertion m_isLock in 82BDF0 and 82C6A0, which change the list only while it is off")]
    public bool IsLocked;
}
