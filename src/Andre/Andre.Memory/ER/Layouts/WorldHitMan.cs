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

    [FieldOffset(0x150E0)]
    public ulong Unk_150E0;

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

    [FieldOffset(0x15250)]
    public ulong Unk_15250;

    [FieldOffset(0x15258)]
    public ulong Unk_15258;

    [FieldOffset(0x152C0)]
    public ulong Unk_152C0;

    [FieldOffset(0x152C8)]
    public ulong Unk_152C8;

    [FieldOffset(0x152E0)]
    public ulong Unk_152E0;

    [FieldOffset(0x152E8)]
    public ulong Unk_152E8;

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
