using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::WorldAreaResBase. The files that all blocks of a map area share</summary>
[GameClass("CS::WorldAreaResBase", Vtable = 0x2A7C020, Size = 0xCD0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xCD0)]
public unsafe struct WorldAreaResBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>World information of the map area.</summary>
    [FieldOffset(0x8)]
    [Source("constructor 611D20 stores its argument; 384600 reads the area through it")]
    public nint AreaInfo;

    /// <summary>Textures shared by the area.</summary>
    [FieldOffset(0x78)]
    [Source("613740 loads maptpf:/%s/Common/%s_9999.tpf")]
    public nint CommonTextureFile;

    /// <summary>Colour grading textures of the area.</summary>
    [FieldOffset(0xC0)]
    [Source("613740 loads maptpf:/%s/Common/%s_CGrading.tpf")]
    public nint ColorGradingTextureFile;

    /// <summary>Effect files of the area from a development patch.</summary>
    [FieldOffset(0xC8)]
    [Source("613740 loads patch_sfxbnd:/SfxBnd_%s.ffxbnd.devpatch")]
    public nint PatchSfxFile;

    /// <summary>Effect files of the area.</summary>
    [FieldOffset(0xD0)]
    [Source("613740 loads sfxbnd:/SfxBnd_%s.ffxbnd")]
    public nint SfxFile;

    /// <summary>Not named yet. Seen: set to a new object of 50h bytes; passed as rcx to B30F20; passed as rcx to B30CE0.</summary>
    [FieldOffset(0xF0)]
    public WorldAreaResBase_F0* Unk_F0;

    /// <summary>The sound bank of the area was asked for.</summary>
    [FieldOffset(0xF8)]
    [Source("613740 sets it when it asks for the area's sound bank (DA7830), 612CF0 releases the bank")]
    public bool IsSoundBankLoaded;

    /// <summary>Start of the list of weather gparam files.</summary>
    [FieldOffset(0x430)]
    [Source("613740 adds one gparam file for each WeatherParam.GparamId of the area")]
    public nint WeatherGparamFiles;

    /// <summary>End of the list of weather gparam files.</summary>
    [FieldOffset(0x438)]
    [Source("613740 adds at it")]
    public nint WeatherGparamFilesEnd;

    /// <summary>End of the memory of that list.</summary>
    [FieldOffset(0x440)]
    [Source("613740 grows the list when the end reaches it")]
    public nint WeatherGparamFilesCapacityEnd;

    /// <summary>Map file (MSB) of the area.</summary>
    [FieldOffset(0x470)]
    [Source("613740 loads it with 1F3560 (MsbFileCap)")]
    public nint MsbFile;

    /// <summary>Not named yet. Seen: points to an object: reads its +90 (UInt64); tested for 0; set to 0.</summary>
    [FieldOffset(0x478)]
    public ulong Unk_478;

    /// <summary>The area's .fvb file.</summary>
    [FieldOffset(0x480)]
    [Source("613740 loads it with 1F1F70 (FvbFileCap)")]
    public nint FvbFile;

    /// <summary>Not named yet. Seen: compared with 0; points to an object: reads its +90 (UInt64); passed as rdx to virtual 30 of CS::CSFileImp.</summary>
    [FieldOffset(0xCA0)]
    public ulong Unk_CA0;

    /// <summary>Not named yet. Seen: compared with 0; points to an object: reads its +90 (UInt64); passed as rdx to virtual 30 of CS::CSFileImp.</summary>
    [FieldOffset(0xCA8)]
    public ulong Unk_CA8;

    [FieldOffset(0xCC0)]
    public TCSDebugSfxReloadListenerProxy_WorldAreaResBase TCSDebugSfxReloadListenerProxy_WorldAreaResBase;
}
