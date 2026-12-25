using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSWorldSceneDrawParamManagerImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSWorldSceneDrawParamManagerImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x65C)]
public unsafe struct CSWorldSceneDrawParamManager
{
    [FieldOffset(0x10)]
    [Source("list allocator, 1209C00 passes it to the function that makes a list entry (12092A0)")]
    public nint Allocator;

    /// <summary>List of the loaded maps' scene settings.</summary>
    [FieldOffset(0x18)]
    [Source("1209C00 adds an entry per loaded map; the updates walk it")]
    public nint MapList;

    [FieldOffset(0x20)]
    [Source("size of the list at MapList; 1209C00 raises it")]
    public ulong MapCount;

    /// <summary>Scene settings in use, after blending.</summary>
    [FieldOffset(0x28)]
    [Source("vtable of an embedded CS::CSFD4SceneDrawParam, whose own fields aren't traced")]
    public nint SceneDrawParam;

    /// <summary>Scene settings used while the player's nerve load effect is on. New in Armored Core VI.</summary>
    [FieldOffset(0x328)]
    [Source("vtable of an embedded CS::CSFD4SceneDrawParam, whose own fields aren't traced")]
    public nint NerveLoadSceneDrawParam;

    /// <summary>Id of the loaded map's scene settings.</summary>
    [FieldOffset(0x628)]
    [Source("1209C00 stores the id of the first loaded map (12098D0); 120A050 starts the blends of SceneDrawParam with it")]
    public int MapGparamId;

    /// <summary>Scene settings of the nerve load effect, with the blend between two of them.</summary>
    [FieldOffset(0x630)]
    [Source("120A0E0 copies the ids and times of a CSGparamIdLerper; 85EB90 passes the one it steers with GameSystemParam.NerveLoad_GParamChangeTime")]
    public CSGparamIdLerper NerveLoadGparam;

    /// <summary>How strongly the nerve load settings show, 0 for not at all.</summary>
    [FieldOffset(0x658)]
    [Source("120A0E0 stores its third argument, which 85EB90 takes from 85E980 (GameSystemParam.NerveLoad_FadeOutTime); 120A2C0 tests it and 120A4E0 passes it to each map")]
    public float NerveLoadStrength;
}
