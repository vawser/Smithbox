using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::WorldSoundManImp</summary>
[GameClass("CS::WorldSoundManImp", Vtable = 0x2B5E850, Size = 0x5FA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x5FA0)]
public unsafe struct WorldSoundMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>World layout the sound areas are made from</summary>
    [FieldOffset(0x10)]
    [Source("constructor argument; its area, block and grid area counts size the arrays below")]
    public nint WorldInfo;

    [FieldOffset(0x18)]
    public byte Unk_18;

    /// <summary>Number of legacy map areas</summary>
    [FieldOffset(0x1C)]
    [Source("from the world info; loop count over +20")]
    public int AreaCount;

    /// <summary>Array of the legacy areas' sound data</summary>
    [FieldOffset(0x20)]
    [Source("points to +50; entries of 30h bytes built by the WorldAreaSound constructor")]
    public nint Areas;

    /// <summary>Number of map blocks</summary>
    [FieldOffset(0x28)]
    [Source("from the world info; loop count over +30")]
    public int BlockCount;

    /// <summary>Array of the map blocks' sound data</summary>
    [FieldOffset(0x30)]
    [Source("points to +590; entries of 70h bytes built by the WorldBlockSound constructor")]
    public nint Blocks;

    /// <summary>Number of open field areas</summary>
    [FieldOffset(0x38)]
    [Source("from the world info; loop count over +40")]
    public int GridAreaCount;

    /// <summary>Array of the open field areas' sound data</summary>
    [FieldOffset(0x40)]
    [Source("points to +5990; entries of 40h bytes built by the WorldGridAreaSound constructor")]
    public nint GridAreas;

    [FieldOffset(0x48)]
    public WorldBlockSound* WorldBlockSound;

    [FieldOffset(0x5B10)]
    public ulong Unk_5B10;

    /// <summary>Number of areas of both kinds</summary>
    [FieldOffset(0x5C20)]
    [Source("incremented for each area and grid area added to the pointer array at +5B10")]
    public int AllAreaCount;

    /// <summary>Finds the sound regions the player is in</summary>
    [FieldOffset(0x5C28)]
    [Source("adds regions of MSB type 30 and keeps the lists the player is tested against")]
    public SoundRegionMan* SoundRegionMan;

    /// <summary>Works out how rooms and portals muffle sounds</summary>
    [FieldOffset(0x5C30)]
    [Source("holds CSSoundOcclusionBox, Portal and Route objects")]
    public SoundOcclusionMan* SoundOcclusionMan;

    [FieldOffset(0x5C38)]
    public WorldSoundMan_5C38* Unk_5C38;

    [FieldOffset(0x5CA8)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;

    [FieldOffset(0x5EE0)]
    public ulong Unk_5EE0;

    [FieldOffset(0x5EE8)]
    public ulong Unk_5EE8;

    [FieldOffset(0x5F80)]
    public ulong Unk_5F80;

    [FieldOffset(0x5F88)]
    public ulong Unk_5F88;
}
