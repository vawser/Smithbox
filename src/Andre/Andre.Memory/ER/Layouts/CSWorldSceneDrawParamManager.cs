using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSWorldSceneDrawParamManagerImp</summary>
[GameClass("CS::CSWorldSceneDrawParamManagerImp", Vtable = 0x2B5A4A0, Size = 0x2F8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2F8)]
public unsafe struct CSWorldSceneDrawParamManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("61FB00 passes it; the constructor ABABB0 reads one number from it and keeps it")]
    public nint MapListOwner;

    [FieldOffset(0x28)]
    [Source("ABAB30 takes the default allocator; the map list uses it")]
    public nint Allocator;

    /// <summary>List of the loaded maps' scene settings.</summary>
    [FieldOffset(0x30)]
    [Source("ABB300 adds an entry per loaded map; the updates walk it")]
    public nint MapList;

    [FieldOffset(0x38)]
    [Source("size of the list at MapList; ABB300 raises it")]
    public ulong MapCount;

    /// <summary>Scene settings in use, after blending.</summary>
    [FieldOffset(0x40)]
    [Source("ABABB0 makes it in place; ABB820 starts its blends")]
    public CSFD4SceneDrawParam SceneDrawParam;

    /// <summary>Not named yet. Seen: address passed as rdx to B86030.</summary>
    [FieldOffset(0x2C8)]
    public uint Unk_2C8;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x2CC)]
    public uint Unk_2CC;

    /// <summary>Not named yet. Seen: set to -1.</summary>
    [FieldOffset(0x2D0)]
    public ulong Unk_2D0;

    /// <summary>Marks the maps' GPARAM settings, so that they follow a cutscene's time of day.</summary>
    [FieldOffset(0x2D8)]
    [Source("inferred: ABABB0 takes entry 8 of the id table at 2B75C20; ABB970 passes it with the cutscene's time to the renderer's GPARAM manager")]
    public int MapGparamId;

    /// <summary>Marks a cutscene's own GPARAM settings.</summary>
    [FieldOffset(0x2DC)]
    [Source("inferred: ABB720 copies CSRemoRes+C0; ABB970 gives the settings with this id the cutscene's time")]
    public int CutsceneGparamId0;

    [FieldOffset(0x2E0)]
    [Source("inferred: ABB720 copies CSRemoRes+C8, which starts as entry 7 of the id table; ABB970 uses it like CutsceneGparamId0")]
    public int CutsceneGparamId1;

    /// <summary>The cutscene's time of day is used in place of the world's.</summary>
    [FieldOffset(0x2E4)]
    [Source("ABB720 sets it when a cutscene gives its time; ABB970 then leaves the world's time out")]
    public bool IsCutsceneTimeActive;

    /// <summary>The cutscene's time still has to be passed on.</summary>
    [FieldOffset(0x2E5)]
    [Source("ABB720 sets it; ABB970 passes the time to the maps and the renderer once and clears it")]
    public bool HasNewCutsceneTime;

    /// <summary>A weather change waits to be passed to the maps.</summary>
    [FieldOffset(0x2E6)]
    [Source("ABB970 passes the new weather to every map and clears it")]
    public bool HasWeatherChange;

    /// <summary>ID of the weather the maps change to.</summary>
    [FieldOffset(0x2E8)]
    [Source("ABB970 passes it to AB8ED0 of every map together with WeatherBlendTime")]
    public int NextWeatherGparamId;

    /// <summary>Seconds over which the maps change to the new weather.</summary>
    [FieldOffset(0x2EC)]
    [Source("ABB970 passes it with NextWeatherGparamId and sets it back to -1")]
    public float WeatherBlendTime;
}
