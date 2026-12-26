using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::WorldHitManImp. Holds the collision parts of every loaded map block</summary>
[GameClass("NS_SPRJ::WorldHitManImp", Vtable = 0x2A1CAA8, Size = 0x1410)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1410)]
public unsafe struct WorldHitMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The loaded maps' area and block information.</summary>
    [FieldOffset(0x10)]
    [Source("constructor 9C0510 stores its argument")]
    public WorldRes* WorldRes;

    /// <summary>Number of the map block whose collisions all stay loaded, the one the player last stood in; -1 for none.</summary>
    [FieldOffset(0x18)]
    [Source("9C0510 sets -1, AFFB20 stores FieldArea's BlockIndex, 9BDF00 keeps every collision of this block loaded")]
    public int BlockIndex;

    /// <summary>Number of map areas.</summary>
    [FieldOffset(0x1C)]
    [Source("9C0510 counts the array after it")]
    public int AreaCount;

    /// <summary>Array of map areas.</summary>
    [FieldOffset(0x20)]
    [Source("9C0510 makes entries of 20h bytes")]
    public nint Areas;

    /// <summary>Number of map blocks.</summary>
    [FieldOffset(0x28)]
    [Source("9C0510 counts the array after it")]
    public int BlockCount;

    /// <summary>Array of map blocks.</summary>
    [FieldOffset(0x30)]
    [Source("9C0510 makes WorldBlockHit entries of 88h bytes")]
    public nint Blocks;

    /// <summary>Number of collisions in all map blocks.</summary>
    [FieldOffset(0x13C0)]
    [Source("9C0A40 sets 0 and 9BDF00 adds the collisions of each block")]
    public int CollisionCount;

    /// <summary>Number of collisions that shall use their detailed (high) version.</summary>
    [FieldOffset(0x13C4)]
    [Source("9BDF00 counts the collisions it asks the detailed version for")]
    public int HighCollisionCount;

    /// <summary>Number of collisions that shall use only their simple (low) version.</summary>
    [FieldOffset(0x13C8)]
    [Source("9BDF00 counts the collisions it asks the simple version for, without those of HighCollisionCount")]
    public int LowCollisionCount;

    /// <summary>Collision that was marked last in the debug view; null for none.</summary>
    [FieldOffset(0x13D0)]
    [Source("9C2140 stores its argument here and moves the old one to the member after it; 9C21A0 sets two mark bits of both before the debug drawing")]
    public HitIns* MarkedHit;

    /// <summary>Collision that was marked before MarkedHit; null for none.</summary>
    [FieldOffset(0x13D8)]
    [Source("9C2140 moves MarkedHit here when it marks another collision; 9C21A0 draws both")]
    public HitIns* SecondMarkedHit;

    /// <summary>Allocator of the reload list.</summary>
    [FieldOffset(0x13E8)]
    [Source("9C0830 frees the list after it with it")]
    public nint ReloadListAllocator;

    /// <summary>Linked list of collision files waiting to be reloaded.</summary>
    [FieldOffset(0x13F0)]
    [Source("9C1D30 adds files, 9C18D0 and 9C1450 reload them")]
    public nint ReloadList;

    /// <summary>Number of collision files waiting to be reloaded.</summary>
    [FieldOffset(0x13F8)]
    [Source("9C1D30 raises it, 9C1450 lowers it with every file it takes out")]
    public long ReloadCount;

    /// <summary>Seconds until the waiting files are reloaded.</summary>
    [FieldOffset(0x1400)]
    [Source("9C1D30 sets it to 10 when a file is added, 9C18D0 counts it down")]
    public float ReloadTimer;
}
