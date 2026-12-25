using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::WorldSoundManImp. Holds the sounds, sound regions and rooms that the maps place in the world</summary>
[GameClass("CS::WorldSoundManImp", Vtable = 0x3A50A48, Size = 0x2BD0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2BD0)]
public unsafe struct WorldSoundMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +2B08 (UInt32); copied to another object; jmp.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>World layout the sound areas are made from</summary>
    [FieldOffset(0x10)]
    [Source("argument of the constructor 1254500; its area, block and grid area counts size the arrays below")]
    public nint WorldInfo;

    /// <summary>Whether the map runs, so that its sounds may play</summary>
    [FieldOffset(0x18)]
    [Source("126E930 sets it while MoveMapStep::STEP_MoveMap runs; 12570F0 hands it to the update of every area")]
    public bool HasMapStarted;

    /// <summary>Number of normal map areas</summary>
    [FieldOffset(0x1C)]
    [Source("from the world info in 1254500; loop count over +20")]
    public int AreaCount;

    /// <summary>Array of the normal areas' sound data</summary>
    [FieldOffset(0x20)]
    [Source("1254500 points it to +60 and builds a WorldAreaSound per entry")]
    public nint Areas;

    /// <summary>Number of map blocks</summary>
    [FieldOffset(0x28)]
    [Source("from the world info in 1254500; loop count over +30")]
    public int BlockCount;

    /// <summary>Array of the map blocks' sound data</summary>
    [FieldOffset(0x30)]
    [Source("1254500 points it to +420 and builds a WorldBlockSound of 78h bytes per entry")]
    public nint Blocks;

    /// <summary>Number of open field areas</summary>
    [FieldOffset(0x38)]
    [Source("from the world info in 1254500; loop count over +40")]
    public int GridAreaCount;

    /// <summary>Array of the open field areas' sound data</summary>
    [FieldOffset(0x40)]
    [Source("1254500 points it to +2220 and builds a WorldGridAreaSound per entry")]
    public nint GridAreas;

    /// <summary>Sound data of a block that is loaded outside of the normal areas; 0 = none</summary>
    [FieldOffset(0x48)]
    [Source("1256760 makes it for a single block and 1256950 frees it; 1256620 searches it before the areas")]
    public WorldBlockSound* ExtraBlock;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; passed as rcx to 2921E60.</summary>
    [FieldOffset(0x50)]
    public ulong Unk_50;

    /// <summary>Not named yet. Seen: returned by 1256720 virtual CS::WorldSoundManImp[10]; set to argument rdx.</summary>
    [FieldOffset(0x130)]
    public uint Unk_130;

    /// <summary>Not named yet. Seen: returned by 1256610 virtual CS::WorldSoundManImp[20].</summary>
    [FieldOffset(0x134)]
    public uint Unk_134;

    /// <summary>Pointers to all areas, dungeon and open field</summary>
    [FieldOffset(0x2720)]
    [Source("1256620 searches it up to AllAreaCount")]
    public fixed ulong AllAreas[42];

    /// <summary>Number of areas of both kinds</summary>
    [FieldOffset(0x2870)]
    [Source("1254500 raises it for each area and grid area it adds to +2720")]
    public int AllAreaCount;

    /// <summary>Finds the sound regions the player is in</summary>
    [FieldOffset(0x2878)]
    [Source("made in 1254500 (123C700), updated by 12570F0")]
    public SoundRegionMan* SoundRegionMan;

    /// <summary>Not named yet. Seen: passed as rcx to 121EA80; tested for 0; set to 0.</summary>
    [FieldOffset(0x2880)]
    public ulong Unk_2880;

    /// <summary>Finds the room a sound is in, so that Wwise can muffle it behind walls</summary>
    [FieldOffset(0x2888)]
    [Source("made in 1254500 (1240AB0), updated by 12570F0")]
    public SoundRoomMan* SoundRoomMan;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x28B8)]
    public ulong Unk_28B8;

    [FieldOffset(0x28D0)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;

    /// <summary>Not named yet. Seen: set to the result of 1A457B6; points to an object: reads its +8 (UInt64); set to 0.</summary>
    [FieldOffset(0x2B20)]
    public ulong Unk_2B20;

    /// <summary>Not named yet. Seen: tested for 0.</summary>
    [FieldOffset(0x2BA4)]
    public uint Unk_2BA4;
}
