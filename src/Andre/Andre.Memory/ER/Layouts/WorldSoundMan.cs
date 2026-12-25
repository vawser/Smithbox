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

    /// <summary>Not named yet. Seen: passed as r8 to AE0F50; set to 0; set to 1.</summary>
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

    /// <summary>Pointers to all areas, dungeon and open field</summary>
    [FieldOffset(0x5B10)]
    [Source("AE2AD0 searches it up to AllAreaCount")]
    public fixed ulong AllAreas[34];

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

    /// <summary>Tells Wwise how near the closest source of each kind is</summary>
    [FieldOffset(0x5C38)]
    [Source("AE1BE0 frees it and AE3190 updates it each frame")]
    public NearestSourceTracker* NearestSourceTracker;

    /// <summary>Number of frames in which all sounds are updated rather than in turns</summary>
    [FieldOffset(0x5C40)]
    [Source("AC0D70 raises it to at least 1, AC0D90 lowers it by one after each update (AE3190); AC0D10 updates every sound while it is above 0")]
    public int FullUpdateFrames;

    /// <summary>Counts updates, to spread the sounds over several frames</summary>
    [FieldOffset(0x5C58)]
    [Source("AC0BB0 raises it")]
    public int FrameCounter;

    /// <summary>Which quarter of the sounds this frame updates</summary>
    [FieldOffset(0x5C60)]
    [Source("AC0AF0 works it out from the frame counter; AC0D10 updates each fourth sound with it")]
    public int UpdatePhase;

    [FieldOffset(0x5CA8)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 58B6B0.</summary>
    [FieldOffset(0x5EE0)]
    public ulong Unk_5EE0;

    /// <summary>Not named yet. Seen: set to the result of 588C10; points to an object: reads its +8 (UInt64); copied to another object.</summary>
    [FieldOffset(0x5EE8)]
    public ulong Unk_5EE8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 59676B2.</summary>
    [FieldOffset(0x5F80)]
    public ulong Unk_5F80;

    /// <summary>Not named yet. Seen: set to the result of 2027169; points to an object: reads its +0 (UInt64); passed as r9 to 59676B2.</summary>
    [FieldOffset(0x5F88)]
    public ulong Unk_5F88;
}
