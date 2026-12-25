using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::WorldHitManImp. Holds the collision parts of every loaded map block</summary>
[GameClass("CS::WorldHitManImp", Vtable = 0x38D4540, Size = 0x3100)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3100)]
public unsafe struct WorldHitMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: address passed as rdx to 6032964; address passed as rcx to 599A087; address passed as rcx to C25A30.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>The loaded maps' area and block information.</summary>
    [FieldOffset(0x10)]
    [Source("constructor C25230 stores its argument and takes the area and block counts from it")]
    public WorldInfo* WorldRes;

    /// <summary>Map the collision switch settings were taken from; -1 for none.</summary>
    [FieldOffset(0x18)]
    [Source("constructor C25230 sets -1; C25B90 hands it to the update of each area")]
    public int MapId;

    /// <summary>Number of map areas.</summary>
    [FieldOffset(0x1C)]
    [Source("C25230 stores it with the array after it")]
    public int AreaCount;

    /// <summary>Array of map areas.</summary>
    [FieldOffset(0x20)]
    [Source("C25230 makes WorldAreaHit entries of 0x30 bytes")]
    public nint Areas;

    /// <summary>Number of map blocks.</summary>
    [FieldOffset(0x28)]
    [Source("C25230 stores it with the array after it")]
    public int BlockCount;

    /// <summary>Array of map blocks.</summary>
    [FieldOffset(0x30)]
    [Source("C25230 makes entries of 0x98 bytes")]
    public WorldBlockHit* Blocks;

    /// <summary>Number of map areas made of tiles.</summary>
    [FieldOffset(0x38)]
    [Source("C25230 stores it with the array after it")]
    public int GridAreaCount;

    /// <summary>Array of map areas made of tiles, which come and go.</summary>
    [FieldOffset(0x40)]
    [Source("C25230 makes entries of 0x38 bytes")]
    public nint GridAreas;

    /// <summary>Not named yet. Seen: set to a new object of 30h bytes; points to an object: reads its +0 (UInt64); passed as rcx to virtual 0 of CS::WorldHitManImp+48.</summary>
    [FieldOffset(0x48)]
    public WorldHitMan_48* Unk_48;

    /// <summary>First of the pointers to the areas of both kinds; the others follow it.</summary>
    [FieldOffset(0x2E80)]
    [Source("first of the pointers that C264A0 and C27B30 walk, AllAreaCount of them")]
    public nint AllAreas;

    /// <summary>Number of areas of both kinds.</summary>
    [FieldOffset(0x2FD0)]
    [Source("C264A0 and C27B30 end their loops with it")]
    public int AllAreaCount;

    /// <summary>Lower corner of the box in which the player's collision is loaded.</summary>
    [FieldOffset(0x3020)]
    [Source("C26A20, called for the player, tests the position against it")]
    public Vector4 LoadCheckBoxMin;

    /// <summary>Upper corner of the box in which the player's collision is loaded.</summary>
    [FieldOffset(0x3030)]
    [Source("C26A20, called for the player, tests the position against it")]
    public Vector4 LoadCheckBoxMax;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x3040)]
    public ushort Unk_3040;

    /// <summary>Collision that is marked in the debug view; null for none.</summary>
    [FieldOffset(0x3060)]
    [Source("C27B30 copies two debug switches into bits 5 and 6 of +393 of the collision; only the constructor sets it, to 0")]
    public nint MarkedHit;

    /// <summary>Second marked collision; null for none.</summary>
    [FieldOffset(0x3068)]
    [Source("C27B30 goes through it and the member before it and sets the same two bits")]
    public nint SecondMarkedHit;

    /// <summary>Not named yet. Seen: compared with 0; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 40.</summary>
    [FieldOffset(0x30D0)]
    public ulong Unk_30D0;

    /// <summary>Allocator of the reload list.</summary>
    [FieldOffset(0x30D8)]
    [Source("C25820 frees the list after it with it")]
    public nint ReloadListAllocator;

    /// <summary>Linked list of collision files waiting to be reloaded.</summary>
    [FieldOffset(0x30E0)]
    [Source("C25820 frees it, C27000 reloads the files in it")]
    public nint ReloadList;

    /// <summary>Number of collision files waiting to be reloaded.</summary>
    [FieldOffset(0x30E8)]
    [Source("C25820 sets it to 0 with the list")]
    public long ReloadCount;

    /// <summary>Seconds until the waiting files are reloaded.</summary>
    [FieldOffset(0x30F0)]
    [Source("C27000 counts it down before the reload")]
    public float ReloadTimer;
}
