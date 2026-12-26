using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::WorldRes. Loads and keeps the files of the maps</summary>
[GameClass("NS_SPRJ::WorldRes", Vtable = 0x29DD190, Size = 0xBA80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xBA80)]
public unsafe struct WorldRes
{
    [FieldOffset(0x0)]
    public WorldInfo Base;

    /// <summary>Number of map areas with files.</summary>
    [FieldOffset(0x1A90)]
    [Source("82DA00 sets 0, 82BDF0 counts the areas it makes")]
    public int AreaResCount;

    /// <summary>Array of the files of the map areas.</summary>
    [FieldOffset(0x1A98)]
    [Source("82DA00 points it at its own memory; WorldAreaRes entries of 108h bytes")]
    public nint AreaRes;

    /// <summary>Seconds until blocks that are not loaded may be asked for.</summary>
    [FieldOffset(0x1AA0)]
    [Source("82E460 takes the frame time off, and another thirtieth of a second in a cutscene; it sets ActivationDelay again when a block is no longer wanted, and while the state at 1AD0 is not 2; 8254F0 does not ask for a block in LoadState 0 before it is 0")]
    public float ActivationDelayLeft;

    /// <summary>Seconds that ActivationDelayLeft starts from.</summary>
    [FieldOffset(0x1AA4)]
    [Source("82DA00 sets 0.1; 82E460 copies it to ActivationDelayLeft")]
    public float ActivationDelay;

    /// <summary>Number of map blocks with files.</summary>
    [FieldOffset(0x1AA8)]
    [Source("82C6A0 goes through this many entries of the array after it to remove them")]
    public int BlockResCount;

    /// <summary>Array of the files of the map blocks.</summary>
    [FieldOffset(0x1AB0)]
    [Source("82BDF0 makes the WorldBlockRes entries of 458h bytes here")]
    public nint BlockRes;

    /// <summary>Map that is always kept loaded: the one whose collision the player last stood on; -1 for none.</summary>
    [FieldOffset(0x1AB8)]
    [Source("810BB0 stores the map of the collision at FieldArea 68 here each update with 82E3B0; 82E460 sets IsForced of the WorldBlockRes of this map")]
    public int MapId;

    /// <summary>Map that was MapId before, until none of its groups is on; -1 for none.</summary>
    [FieldOffset(0x1ABC)]
    [Source("82E3B0 stores the old MapId here; 82E460 keeps this map loaded too while one of its display or backread groups is on, then sets -1")]
    public int PreviousMapId;

    /// <summary>Map whose .msb file is loaded; -1 for the block's own.</summary>
    [FieldOffset(0x1AC4)]
    [Source("80FA10 returns it, 826640 takes the map file of this map in place of the block's own")]
    public int MsbSourceMapId;
}
