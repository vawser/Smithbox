using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSWorldAreaBlockSceneDrawParam. Scene settings (GPARAM) of one loaded map block: which file is active for each layer and how strongly.</summary>
[GameClass("CS::CSWorldAreaBlockSceneDrawParam", Vtable = 0x3A43F40, Size = 0x148)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x148)]
public unsafe struct CSWorldAreaBlockSceneDrawParam
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("1209190 sets it after the loading function 1208630; 1208990 clears it and takes the settings out of use")]
    public bool IsLoaded;

    [FieldOffset(0x9)]
    [Source("1209190 sets it after loading; 1208CC0 then switches to the first settings without a blend and clears it")]
    public bool SkipsNextFade;

    /// <summary>Id under which the renderer knows this map's settings.</summary>
    [FieldOffset(0xC)]
    [Source("12072F0 makes it from the map block (1324470); 1208630 writes it to the settings it puts to use")]
    public int GparamId;

    /// <summary>Map block mAA_BB_CC_DD, one byte per number with AA highest.</summary>
    [FieldOffset(0x10)]
    [Source("12072F0 stores its argument; 1207B10 makes the names of the .gparam files from its bytes")]
    public int BlockId;

    [FieldOffset(0x14)]
    [Source("12072F0 sets it with C4C410, which tests that the area number is below 90")]
    public bool IsNormalMap;

    [FieldOffset(0x15)]
    [Source("1208430 sets it when a wanted slot differs from the active one; 1208CC0 then starts the blends")]
    public bool HasSlotChange;

    [FieldOffset(0x16)]
    [Source("1208630 sets it; 1208CC0 looks up the ten files each frame while it is set")]
    public bool WaitsForGparams;

    /// <summary>The ten scene settings files a map can switch between.</summary>
    [FieldOffset(0x20)]
    [Source("1208CC0 looks up the file for each slot in the GPARAM repository")]
    public fixed ulong Gparams[10];

    /// <summary>Index into Gparams for each of five layers, -1 for none.</summary>
    [FieldOffset(0x70)]
    [Source("1208CC0 copies WantedSlots here and blends the old file out and the new one in")]
    public fixed int ActiveSlots[5];

    [FieldOffset(0x84)]
    [Source("1208430 stores the slots it was asked for; the first starts at 0, the others at -1")]
    public fixed int WantedSlots[5];

    /// <summary>Seconds a change of the scene settings takes.</summary>
    [FieldOffset(0x98)]
    [Source("1208430 stores the time it was given; 1208CC0 blends with it, 3 by default")]
    public float SlotBlendTime;

    [FieldOffset(0x9C)]
    [Source("1208CC0 hands Strengths to the renderer (239E470) one frame after it is set and then clears it")]
    public bool HasStrengthChange;

    [FieldOffset(0xA0)]
    [Source("1208CC0 stores the frame of the change and waits until it has passed")]
    public uint StrengthChangeFrame;

    /// <summary>How strongly each kind of scene settings counts, 0 to 1.</summary>
    [FieldOffset(0xA4)]
    [Source("1208350 sets all to 1, the one of the load effect to 0 and the one of the wet settings to WorldAreaWeather's Wetness")]
    public fixed float Strengths[21];

    [FieldOffset(0x100)]
    [Source("1208CC0 then blends the common event settings and clears it")]
    public bool HasCommonEventChange;

    /// <summary>Number of the m00_00_XXXX_CommonEvent settings to change to.</summary>
    [FieldOffset(0x104)]
    [Source("1207520 stores it; 1208CC0 moves it to CommonEventGparam")]
    public int NextCommonEventGparam;

    /// <summary>Number of the common event settings in use, -1 for none.</summary>
    [FieldOffset(0x108)]
    [Source("1208CC0 blends it out before the next one comes in")]
    public int CommonEventGparam;

    /// <summary>Seconds the change takes.</summary>
    [FieldOffset(0x10C)]
    [Source("1207520 stores it; 12077B0 blends with it, 3 by default")]
    public float CommonEventBlendTime;

    [FieldOffset(0x114)]
    [Source("1208CC0 then blends the event settings of this map and clears it")]
    public bool HasMapEventChange;

    /// <summary>Number of the mAA_BB_XXXX_CommonEventMapUnique settings to change to.</summary>
    [FieldOffset(0x118)]
    [Source("1208CC0 moves it to MapEventGparam")]
    public int NextMapEventGparam;

    /// <summary>Number of the map's own event settings in use, -1 for none.</summary>
    [FieldOffset(0x11C)]
    [Source("1208CC0 blends it out (1207B10) before the next one comes in")]
    public int MapEventGparam;

    /// <summary>Seconds the change takes.</summary>
    [FieldOffset(0x120)]
    [Source("1208CC0 blends with it, 3 by default")]
    public float MapEventBlendTime;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x128)]
    public ulong Unk_128;

    /// <summary>Debug: scene settings to use in place of the usual ones.</summary>
    [FieldOffset(0x134)]
    [Source("1208430 puts it into WantedSlots at OverrideLayer while it is above 0")]
    public int OverrideSlot;

    [FieldOffset(0x138)]
    [Source("1208430 uses it as the index of the layer that OverrideSlot replaces, 1 by default")]
    public int OverrideLayer;

    [FieldOffset(0x13C)]
    [Source("1208430 and 1208CC0 use it in place of SlotBlendTime while it is above 0; -1 by default")]
    public float SlotBlendTimeOverride;
}
