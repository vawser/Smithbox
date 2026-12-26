using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::WorldBlockInfo. One map block</summary>
[GameClass("NS_SPRJ::WorldBlockInfo", Vtable = 0x29DB9D0, Size = 0xB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct WorldBlockInfo
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Map ID of the block, one byte for each part of the name.</summary>
    [FieldOffset(0x8)]
    [Source("constructor 820170 stores it")]
    public int MapId;

    /// <summary>Owner of all blocks.</summary>
    [FieldOffset(0x10)]
    [Source("constructor 820170 stores it")]
    public WorldInfo* World;

    /// <summary>Map area the block is in.</summary>
    [FieldOffset(0x18)]
    [Source("constructor 820170 stores it")]
    public WorldAreaInfo* Area;

    /// <summary>Number of the block among all blocks.</summary>
    [FieldOffset(0x20)]
    [Source("constructor 820170 stores it; debug text WorldBlockIdx")]
    public int Index;

    /// <summary>Number of the block among the blocks of its area.</summary>
    [FieldOffset(0x28)]
    [Source("constructor 820170 stores it; debug text AreaBlockIdx in 820E00")]
    public int AreaBlockIndex;

    /// <summary>The block's map file (.msb); null when not loaded.</summary>
    [FieldOffset(0x30)]
    [Source("821060 stores the loaded map file here")]
    public MsbResCap* Msb;

    /// <summary>Light files of the block's other states.</summary>
    [FieldOffset(0x48)]
    [Source("821250 copies them from WorldBlockRes")]
    public fixed ulong CeremonyLightFiles[6];

    /// <summary>The block's data is set and in use.</summary>
    [FieldOffset(0x90)]
    [Source("821060 sets it after it has stored the files of the block; assertion m_isLock there")]
    public bool IsLocked;

    /// <summary>CeremonyParam row of the block: area, block number and individual ID as decimal digits.</summary>
    [FieldOffset(0x94)]
    [Source("constructor 820170 makes it from the map number and the individual ID with B24050; 820870 and 826640 look the CeremonyParam row up with it; debug text CeremonyId in 820E00")]
    public int CeremonyId;

    /// <summary>Time of day the block shows, 0 to 5; -1 for none.</summary>
    [FieldOffset(0x98)]
    [Source("6DFA50 sets it for all blocks when the time of day changes; 826640 puts it into the name of the _Envmap_ files; debug text of 820FF0 prints it as the present time of day")]
    public int TimeZoneId;

    /// <summary>Last four digits of CeremonyId. The debug menu can change them.</summary>
    [FieldOffset(0x9C)]
    [Source("constructor 820170 stores its last argument; debug menu 8203B0 names it the individual ceremony ID, 820C40 makes CeremonyId anew with it")]
    public int CeremonyIndividualId;

    /// <summary>Debug input: time of day to change to, 0 to 5.</summary>
    [FieldOffset(0xA0)]
    [Source("debug menu 8203B0, time of day to change to by a debug action; 820D30 carries it out with 6DFA50")]
    public int WantedTimeZoneId;

    /// <summary>Debug input: pattern of the irradiance volumes to change to, counted from 1.</summary>
    [FieldOffset(0xA4)]
    [Source("debug menu 8203B0, irradiance volume pattern to change to by a debug action; 820CB0 hands it less 1 to the EnvMapManager")]
    public int WantedIrradiancePatternId;

    /// <summary>Debug input: seconds the change of the irradiance volumes takes.</summary>
    [FieldOffset(0xA8)]
    [Source("debug menu 8203B0, fade time of that change in seconds")]
    public float WantedIrradianceFadeTime;
}
