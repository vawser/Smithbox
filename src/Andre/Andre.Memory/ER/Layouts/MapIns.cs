using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::MapIns. One map piece of a map block</summary>
[GameClass("CS::MapIns", Vtable = 0x2A92848, Size = 0x2B0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2B0)]
public unsafe struct MapIns
{
    [FieldOffset(0x0)]
    public FieldInsBase Base;

    /// <summary>The map block's list that owns the piece.</summary>
    [FieldOffset(0x10)]
    [Source("constructor 71B210 stores its argument; 71BB40 reads the block's display and load masks through it")]
    public WorldBlockMap* Block;

    /// <summary>The same block again, kept by the piece's info.</summary>
    [FieldOffset(0x18)]
    [Source("the info part keeps the same block pointer; 71D9A0 and 71ACB0 read its BlockInfo")]
    public WorldBlockMap* InfoBlock;

    /// <summary>The part in the map file: name, entity ID and entity groups are read from it.</summary>
    [FieldOffset(0x20)]
    [Source("vtable of an embedded CS::CSMsbPartsMap, whose own fields aren't traced")]
    public nint MsbPart;

    /// <summary>Not named yet. Seen: compared with the result of 71ACB0.</summary>
    [FieldOffset(0x93)]
    public byte Unk_93;

    /// <summary>Environment map the piece asks for by number; negative for none.</summary>
    [FieldOffset(0x94)]
    [Source("71D590 registers the piece with it at the environment map manager (B34450)")]
    public short EnvMapId;

    /// <summary>Distance in metres at which a distant view model and the real pieces swap places.</summary>
    [FieldOffset(0xA8)]
    [Source("71CA40 compares the camera distance with it")]
    public float DistantModelBorderDist;

    /// <summary>Play in metres around DistantModelBorderDist, so that the swap does not flicker.</summary>
    [FieldOffset(0xAC)]
    [Source("71CA40 adds and subtracts it")]
    public float DistantModelPlayDist;

    /// <summary>The piece's files and its model.</summary>
    [FieldOffset(0x198)]
    [Source("constructor 71F410")]
    public MapRes Resource;

    /// <summary>Load step: 0 nothing, 1 and 3 on the way, 2 files loaded, 4 model shown, 5 being unloaded.</summary>
    [FieldOffset(0x220)]
    [Source("71CEF0 switches on it and moves it towards the wanted step")]
    public byte LoadStep;

    /// <summary>Load step the piece is going to.</summary>
    [FieldOffset(0x221)]
    [Source("71B5C0 sets 0, 2 or 4, 71CEF0 moves LoadStep to it")]
    public byte WantedLoadStep;

    /// <summary>Load request that has to wait: 1 files only, 2 with the model, 3 unload; 0 for none.</summary>
    [FieldOffset(0x222)]
    [Source("71CEF0 gives it to 71B5C0 once the running change and fade are done, then clears it; 71C4F0 counts the piece as unfinished while it is set")]
    public byte PendingLoadRequest;

    /// <summary>Seconds until the piece is fully faded in or out.</summary>
    [FieldOffset(0x228)]
    [Source("71D7A0 starts it when the model appears, 71CEF0 takes the frame time off and sets FadeAlpha from it")]
    public float FadeTimeLeft;

    /// <summary>Handle of the environment map region the model is lit with; -1 for none.</summary>
    [FieldOffset(0x22C)]
    [Source("71BAE0 stores the region found for EnvMapId and hands it to the model instance (9F3250)")]
    public int EnvMapRegion;

    /// <summary>The distant view model that stands for this piece from afar; null for none.</summary>
    [FieldOffset(0x238)]
    [Source("71D470 asks for load step 0 while the distant view model it points to has a DistantSwapState of 1")]
    public FieldInsBase* DistantViewModel;

    /// <summary>For a distant view model: the real assets and map pieces it stands for.</summary>
    [FieldOffset(0x240)]
    [Source("71CA40 loads or unloads every entry when the distant view model swaps")]
    public CSGrowableNodePool_FieldInsBase NearInstances;

    /// <summary>
    /// Bit 0-1: FadeDirection. Fade that runs: 0 none, 1 in, 2 out (71CEF0 works the fade out with it)<br/>
    /// Bit 2: IsInDisplayGroup. One of the piece's display groups is on (71B5C0 sets it from the shared bits of the piece's and the block's groups (1DBC70, 1DBF70))<br/>
    /// Bit 4: HasGrass. The grass manager has made grass for the piece (71D700 stores what the grass manager answers when the piece asks for grass (B98A90), 71D9A0 clears it after B99330)<br/>
    /// </summary>
    [FieldOffset(0x271)]
    public byte Flags_271;
    public readonly int FadeDirection => (int)(Flags_271 >> 0 & 0x3);
    public readonly bool IsInDisplayGroup => (Flags_271 >> 2 & 1) != 0;
    public readonly bool HasGrass => (Flags_271 >> 4 & 1) != 0;

    /// <summary>For a distant view model: 0 hidden and the real pieces shown, 1 shown, 2 waiting for the real pieces, 3 being loaded.</summary>
    [FieldOffset(0x272)]
    [Source("71CA40 goes through the values with DistantModelBorderDist")]
    public byte DistantSwapState;

    /// <summary>Squared distance to the camera used for the swap with the distant view model.</summary>
    [FieldOffset(0x274)]
    [Source("71CA40 stores the squared camera distance here")]
    public float DistantSwapDistanceSq;

    /// <summary>Visibility the model was last given, 0 to 1.</summary>
    [FieldOffset(0x278)]
    [Source("71D640 stores the value it last gave to the model (9F2AA0)")]
    public float ModelAlpha;

    /// <summary>How visible the piece is during a fade, 0 to 1.</summary>
    [FieldOffset(0x27C)]
    [Source("71CEF0 works it out from FadeTimeLeft, 1 without a fade")]
    public float FadeAlpha;

    /// <summary>Bit 2: IsBeingRemoved. The piece is being unloaded for good (72BF60 sets it for a piece by name; 71CEF0 then wants load step 0)</summary>
    [FieldOffset(0x284)]
    public byte Flags_284;
    public readonly bool IsBeingRemoved => (Flags_284 >> 2 & 1) != 0;

    /// <summary>Not named yet. Seen: compared with 0; set to 3F800000h.</summary>
    [FieldOffset(0x290)]
    public ulong Unk_290;
}
