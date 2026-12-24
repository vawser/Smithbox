using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::WorldHitManImp. Holds the collision parts of every loaded map block</summary>
[GameClass("CS::WorldHitManImp", Vtable = 0x2C36420, Size = 0xE050)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE050)]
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
    [Source("7511B0 looks it up in MapDefaultInfoParam for the collision switch distances, constructor sets -1")]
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
    [Source("WorldBlockHit entries of 0x1B0 bytes, functions 750E80 and 751880")]
    public nint Blocks;

    /// <summary>Number of open world areas.</summary>
    [FieldOffset(0x38)]
    [Source("constructor 6E50705 copies it from the open world area count of WorldRes")]
    public int GridAreaCount;

    /// <summary>Array of open world areas.</summary>
    [FieldOffset(0x40)]
    [Source("751D80 walks it in steps of 0x38 bytes")]
    public nint GridAreas;

    [FieldOffset(0x3EA0)]
    public ulong Unk_3EA0;

    [FieldOffset(0x3F90)]
    public int Unk_3F90;

    [FieldOffset(0xDE40)]
    public ulong Unk_DE40;

    /// <summary>Number of areas of both kinds.</summary>
    [FieldOffset(0xDF30)]
    [Source("counts the pointer array before it")]
    public int AllAreaCount;

    /// <summary>The open world area in use. Maps m20 to m53 and m89 are looked up in it because they have no area of their own.</summary>
    [FieldOffset(0xDF38)]
    [Source("752E30 stores the open world area it was last called for; 751880 and 7517E0 use it for maps m20 to m53 and m89 instead of searching the area list")]
    public nint LastGridArea;

    /// <summary>Lower corner of the box around the player that uses detailed collision.</summary>
    [FieldOffset(0xDF40)]
    [Source("7511B0 writes player position less (half the border distance of MapDefaultInfoParam minus MapLoHiChangePlayDist), read by 74EE20")]
    public Vector4 HighDetailBoxMin;

    /// <summary>Upper corner of the box around the player that uses detailed collision.</summary>
    [FieldOffset(0xDF50)]
    [Source("7511B0 writes player position plus (half the border distance minus MapLoHiChangePlayDist)")]
    public Vector4 HighDetailBoxMax;

    /// <summary>Lower corner of the wider box used to switch back.</summary>
    [FieldOffset(0xDF60)]
    [Source("7511B0 writes player position less (half the border distance plus MapLoHiChangePlayDist)")]
    public Vector4 OverlapBoxMin;

    /// <summary>Upper corner of the wider box used to switch back.</summary>
    [FieldOffset(0xDF70)]
    [Source("7511B0 writes player position plus (half the border distance plus MapLoHiChangePlayDist)")]
    public Vector4 OverlapBoxMax;

    [FieldOffset(0xE008)]
    public ulong Unk_E008;

    [FieldOffset(0xE020)]
    public ulong Unk_E020;

    /// <summary>Linked list of collision files waiting to be reloaded.</summary>
    [FieldOffset(0xE030)]
    [Source("the collision resource code adds files, update reloads them")]
    public nint ReloadList;

    /// <summary>Number of collision files waiting to be reloaded.</summary>
    [FieldOffset(0xE038)]
    [Source("751D80 returns at 0 and lowers it for each file reloaded")]
    public long ReloadCount;

    /// <summary>Seconds until the waiting files are reloaded.</summary>
    [FieldOffset(0xE040)]
    [Source("752430 subtracts delta time and stops at 0")]
    public float ReloadTimer;
}
