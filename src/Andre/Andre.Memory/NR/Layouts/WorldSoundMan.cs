using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::WorldSoundManImp</summary>
[GameClass("CS::WorldSoundManImp", Vtable = 0x2C83848, Size = 0x4300)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x4300)]
public unsafe struct WorldSoundMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>World layout the sound areas are made from</summary>
    [FieldOffset(0x10)]
    [Source("constructor argument; its area, block and grid area counts size the arrays below")]
    public nint WorldInfo;

    /// <summary>Number of legacy map areas</summary>
    [FieldOffset(0x1C)]
    [Source("from the world info; loop count over +20")]
    public int AreaCount;

    /// <summary>Array of the legacy areas' sound data</summary>
    [FieldOffset(0x20)]
    [Source("constructor 7320EEF points it to +50, entries of 30h bytes")]
    public nint Areas;

    /// <summary>Number of map blocks</summary>
    [FieldOffset(0x28)]
    [Source("from the world info; loop count over +30")]
    public int BlockCount;

    /// <summary>Array of the map blocks' sound data</summary>
    [FieldOffset(0x30)]
    [Source("constructor 7320EEF points it to +410, entries of 70h bytes")]
    public nint Blocks;

    /// <summary>Number of open field areas</summary>
    [FieldOffset(0x38)]
    [Source("from the world info; loop count over +40")]
    public int GridAreaCount;

    /// <summary>Array of the open field areas' sound data</summary>
    [FieldOffset(0x40)]
    [Source("constructor 7320EEF points it to +3C10, entries of 40h bytes")]
    public nint GridAreas;

    [FieldOffset(0x48)]
    public WorldBlockSound* WorldBlockSound;

    /// <summary>Pointers to all areas, dungeon and open field</summary>
    [FieldOffset(0x3E90)]
    [Source("C1B840 fills it, up to AllAreaCount at +3F80")]
    public fixed ulong AllAreas[30];

    /// <summary>Number of areas of both kinds</summary>
    [FieldOffset(0x3F80)]
    [Source("incremented for each area and grid area added to the pointer array at +3E90")]
    public int AllAreaCount;

    /// <summary>Finds the sound regions the player is in</summary>
    [FieldOffset(0x3F88)]
    [Source("adds regions of MSB type 30 and keeps the lists the player is tested against")]
    public SoundRegionMan* SoundRegionMan;

    /// <summary>Works out how rooms and portals muffle sounds</summary>
    [FieldOffset(0x3F90)]
    [Source("holds CSSoundOcclusionBox, Portal and Route objects")]
    public SoundOcclusionMan* SoundOcclusionMan;

    /// <summary>Tells Wwise how near the closest source of each kind is</summary>
    [FieldOffset(0x3F98)]
    [Source("C1BE20 frees it; C1D220 gives it the points of each new map")]
    public NearestSourceTracker* NearestSourceTracker;

    [FieldOffset(0x4008)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 1DB080.</summary>
    [FieldOffset(0x4240)]
    public ulong Unk_4240;

    /// <summary>Not named yet. Seen: points to an object: reads its +8 (UInt64); address passed as rcx to 5B0BD0.</summary>
    [FieldOffset(0x4248)]
    public ulong Unk_4248;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rdx to 127CCE6.</summary>
    [FieldOffset(0x42E0)]
    public ulong Unk_42E0;

    /// <summary>Not named yet. Seen: points to an object: reads its +8 (UInt64); address passed as rcx to 127CCE6.</summary>
    [FieldOffset(0x42E8)]
    public ulong Unk_42E8;
}
