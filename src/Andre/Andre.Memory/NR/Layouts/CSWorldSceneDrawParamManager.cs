using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSWorldSceneDrawParamManagerImp</summary>
[GameClass("CS::CSWorldSceneDrawParamManagerImp", Vtable = 0x2C81B88, Size = 0x340)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x340)]
public unsafe struct CSWorldSceneDrawParamManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    [Source("the constructor BEEF50 builds the map list with it")]
    public nint Allocator;

    /// <summary>List of the loaded maps' scene settings.</summary>
    [FieldOffset(0x18)]
    [Source("BEFBF0 adds an entry per loaded map; BEFDD0 removes it")]
    public nint MapList;

    [FieldOffset(0x20)]
    [Source("size of the list at MapList; BEFBF0 raises it")]
    public ulong MapCount;

    /// <summary>Scene settings in use, after blending.</summary>
    [FieldOffset(0x28)]
    [Source("BF00E0 blends the map settings into it and hands it to the renderer")]
    public CSFD4SceneDrawParam SceneDrawParam;

    [FieldOffset(0x308)]
    public ulong Unk_308;

    /// <summary>Marks the maps' GPARAM settings, so that they follow a cutscene's time of day.</summary>
    [FieldOffset(0x310)]
    [Source("inferred: BF00E0 passes it with the cutscene's time to 1BF0730, like Elden Ring's ABB970")]
    public int MapGparamId;

    /// <summary>Marks a cutscene's own GPARAM settings.</summary>
    [FieldOffset(0x314)]
    [Source("inferred: BEFEA0 copies C0 of the cutscene's resources; BF00E0 gives the settings with this id the cutscene's time")]
    public int CutsceneGparamId0;

    [FieldOffset(0x318)]
    [Source("inferred: BEFEA0 copies C8 of the cutscene's resources; BF00E0 uses it like CutsceneGparamId0")]
    public int CutsceneGparamId1;

    /// <summary>The cutscene's time of day is used in place of the map's.</summary>
    [FieldOffset(0x31C)]
    [Source("BEFEA0 sets it when a cutscene gives its time; BEFF80 clears it when the cutscene ends")]
    public bool IsCutsceneTimeActive;

    /// <summary>The cutscene's time still has to be passed on.</summary>
    [FieldOffset(0x31D)]
    [Source("BEFEA0 sets it; BF00E0 passes the time on once and clears it")]
    public bool HasNewCutsceneTime;

    /// <summary>A weather change waits to be handed to the maps.</summary>
    [FieldOffset(0x31E)]
    [Source("BEFAA0 sets it (from the weather change 6628F0); BF00E0 passes the new weather to every map and clears it")]
    public bool HasWeatherChange;

    /// <summary>ID of the weather GPARAM (from WeatherParam) to change to.</summary>
    [FieldOffset(0x320)]
    [Source("BEFAA0 stores it for 6628F0; BF00E0 passes it to BED570 of every map, BEE7B0 loads the GPARAM file \"_WeatherOutdoor\" with it")]
    public int NextWeatherGparamId;

    /// <summary>Seconds over which the maps change to the new weather. -1 = none waiting.</summary>
    [FieldOffset(0x324)]
    [Source("BEFAA0 stores it; BF00E0 passes it with NextWeatherGparamId and sets it back to -1")]
    public float WeatherBlendTime;

    /// <summary>ID of the GPARAM the maps use for the weather of the current expedition.</summary>
    [FieldOffset(0x328)]
    [Source("BF00E0 stores WorldPlayAreaManager+4C4 here and passes it to every map (BED780, 3 seconds) when it changed; BEE600 loads the GPARAM file \"_SessionPattern\" with it; BEFAC0 resets it")]
    public int SessionPatternGparamId;
}
