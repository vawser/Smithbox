using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::WorldHitManImp. Holds the collision parts of every loaded map block</summary>
[GameClass("CS::WorldHitManImp", Vtable = 0x2A91AF0, Size = 0x15310)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x15310)]
public unsafe struct WorldHitMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The loaded maps' area and block information.</summary>
    [FieldOffset(0x10)]
    [Source("constructor argument, block and area info is taken from it")]
    public nint WorldRes;

    /// <summary>Map the collision switch settings were taken from; -1 for none.</summary>
    [FieldOffset(0x18)]
    [Source("looked up in MapDefaultInfoParam for the collision switch distances")]
    public int MapId;

    /// <summary>Number of legacy map areas.</summary>
    [FieldOffset(0x1C)]
    [Source("counts the array after it")]
    public int AreaCount;

    /// <summary>Array of legacy map areas.</summary>
    [FieldOffset(0x20)]
    [Source("WorldAreaHit entries of 0x30 bytes")]
    public nint Areas;

    /// <summary>Number of map blocks.</summary>
    [FieldOffset(0x28)]
    [Source("counts the array after it")]
    public int BlockCount;

    /// <summary>Array of map blocks.</summary>
    [FieldOffset(0x30)]
    [Source("WorldBlockHit entries of 0x1B8 bytes")]
    public nint Blocks;

    /// <summary>Number of open world areas.</summary>
    [FieldOffset(0x38)]
    [Source("counts the array after it")]
    public int GridAreaCount;

    /// <summary>Array of open world areas.</summary>
    [FieldOffset(0x40)]
    [Source("WorldGridAreaHit entries of 0x38 bytes")]
    public nint GridAreas;

    /// <summary>First of the pointers to the areas of both kinds; the others follow it.</summary>
    [FieldOffset(0x150E0)]
    [Source("first of the pointers that 711270, 711940 and 712B20 walk, AllAreaCount of them")]
    public nint AllAreas;

    /// <summary>Number of areas of both kinds.</summary>
    [FieldOffset(0x151F0)]
    [Source("counts the pointer array before it")]
    public int AllAreaCount;

    /// <summary>Lower corner of the box around the player that uses detailed collision. The border distances are full widths, so half of them counts to each side.</summary>
    [FieldOffset(0x15200)]
    [Source("player position less (half of MapDefaultInfoParam.MapLoHiChangeBorderDist_XZ/_Y minus MapLoHiChangePlayDist), read by WorldBlockHit")]
    public Vector4 HighDetailBoxMin;

    /// <summary>Upper corner of the box around the player that uses detailed collision.</summary>
    [FieldOffset(0x15210)]
    [Source("player position plus (half of MapDefaultInfoParam.MapLoHiChangeBorderDist_XZ/_Y minus MapLoHiChangePlayDist)")]
    public Vector4 HighDetailBoxMax;

    /// <summary>Lower corner of the wider box used to switch back.</summary>
    [FieldOffset(0x15220)]
    [Source("player position less (half of the border distance plus MapLoHiChangePlayDist)")]
    public Vector4 OverlapBoxMin;

    /// <summary>Upper corner of the wider box used to switch back.</summary>
    [FieldOffset(0x15230)]
    [Source("player position plus (half of the border distance plus MapLoHiChangePlayDist)")]
    public Vector4 OverlapBoxMax;

    /// <summary>Number of collisions in the blocks that were updated.</summary>
    [FieldOffset(0x15240)]
    [Source("70EAF0 adds the number of collisions of each block to it")]
    public int CollisionCount;

    /// <summary>Collision that is marked in the debug view; null for none.</summary>
    [FieldOffset(0x15250)]
    [Source("inferred: 712B20 sets the two debug draw bits (+313) of this and the next collision, 712A90 is given the player's ground collision for it")]
    public nint MarkedHit;

    /// <summary>Second marked collision; null for none.</summary>
    [FieldOffset(0x15258)]
    [Source("inferred: 712B20 handles it like the one before")]
    public nint SecondMarkedHit;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 710B20.</summary>
    [FieldOffset(0x152C0)]
    public ulong Unk_152C0;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x152C8)]
    public ulong Unk_152C8;

    /// <summary>Not named yet. Seen: compared with 0; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 30.</summary>
    [FieldOffset(0x152E0)]
    public ulong Unk_152E0;

    /// <summary>Allocator of the reload list.</summary>
    [FieldOffset(0x152E8)]
    [Source("711090 frees the list after it with it")]
    public nint ReloadListAllocator;

    /// <summary>Linked list of collision files waiting to be reloaded.</summary>
    [FieldOffset(0x152F0)]
    [Source("the collision resource code adds files, update reloads them")]
    public nint ReloadList;

    /// <summary>Number of collision files waiting to be reloaded.</summary>
    [FieldOffset(0x152F8)]
    [Source("grows and shrinks with the reload list")]
    public long ReloadCount;

    /// <summary>Seconds until the waiting files are reloaded.</summary>
    [FieldOffset(0x15300)]
    [Source("update counts it down before the reload")]
    public float ReloadTimer;
}
