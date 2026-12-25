using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::MapIns. One map piece of a map block</summary>
[GameClass("CS::MapIns", Vtable = 0x2C367E0, Size = 0x2B0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2B0)]
public unsafe struct MapIns
{
    [FieldOffset(0x0)]
    public FieldInsBase Base;

    /// <summary>The map block's list that owns the piece.</summary>
    [FieldOffset(0x10)]
    [Source("constructor 75CA00 is given it, 75EA10 reports finished pieces to it (76D760)")]
    public WorldBlockMap* Block;

    /// <summary>The same block again, kept by the piece's info.</summary>
    [FieldOffset(0x18)]
    [Source("the info part starts with the same block pointer")]
    public WorldBlockMap* InfoBlock;

    /// <summary>The part in the map file: name, entity ID and entity groups are read from it.</summary>
    [FieldOffset(0x20)]
    [Source("vtable of an embedded CS::CSMsbPartsMap, whose own fields aren't traced")]
    public nint MsbPart;

    /// <summary>Not named yet. Seen: compared with the result of 75C370.</summary>
    [FieldOffset(0x93)]
    public byte Unk_93;

    /// <summary>Environment map the piece asks for by number; negative for none.</summary>
    [FieldOffset(0x94)]
    [Source("75CA00 registers the piece with it at the environment map manager, 75CC50 takes it off again")]
    public short EnvMapId;

    /// <summary>Distance in metres at which a distant view model and the real pieces swap places.</summary>
    [FieldOffset(0xA8)]
    [Source("7335EF2 compares the squared camera distance with it plus and minus DistantModelPlayDist")]
    public float DistantModelBorderDist;

    /// <summary>Play in metres around DistantModelBorderDist, so that the swap does not flicker.</summary>
    [FieldOffset(0xAC)]
    [Source("7335EF2 adds and subtracts it")]
    public float DistantModelPlayDist;

    /// <summary>The piece's files and its model.</summary>
    [FieldOffset(0x198)]
    [Source("destroyed in place by 75CC50")]
    public MapRes Resource;

    /// <summary>Load step: 0 nothing, 1 and 3 on the way, 2 files loaded, 4 model shown, 5 being unloaded.</summary>
    [FieldOffset(0x220)]
    [Source("75EA10 switches on it and moves it towards the wanted step")]
    public byte LoadStep;

    /// <summary>Load step the piece is going to.</summary>
    [FieldOffset(0x221)]
    [Source("75CEC0 sets 0, 2 or 4, 75EA10 moves LoadStep to it")]
    public byte WantedLoadStep;

    /// <summary>Load request that has to wait: 1 files only, 2 with the model, 3 unload; 0 for none.</summary>
    [FieldOffset(0x222)]
    [Source("75EA10 passes it on once the running change and fade are done, then clears it; 75DFD0 counts the piece as unfinished while it is set")]
    public byte PendingLoadRequest;

    /// <summary>Seconds until the piece is fully faded in or out.</summary>
    [FieldOffset(0x228)]
    [Source("75F0B0 starts it when the model appears, 75EA10 takes the frame time off and sets FadeAlpha from it")]
    public float FadeTimeLeft;

    /// <summary>Handle of the environment map region the model is lit with; -1 for none.</summary>
    [FieldOffset(0x22C)]
    [Source("75D430 stores the region found for EnvMapId and hands it to the model instance (AE5BE0)")]
    public int EnvMapRegion;

    /// <summary>The distant view model that stands for this piece from afar; null for none.</summary>
    [FieldOffset(0x238)]
    [Source("75CEC0 asks for load step 0 while the distant view model it points to has a DistantSwapState of 1")]
    public FieldInsBase* DistantViewModel;

    /// <summary>For a distant view model: the real assets and map pieces it stands for.</summary>
    [FieldOffset(0x240)]
    [Source("75E550 loads or unloads every entry when the distant view model swaps")]
    public CSGrowableNodePool_FieldInsBase NearInstances;

    [FieldOffset(0x26C)]
    public uint Unk_26C;

    /// <summary>
    /// Bit 0-1: FadeDirection. Fade that runs: 0 none, 1 in, 2 out (75EA10 works the fade out with it)<br/>
    /// Bit 2: IsInDisplayGroup. One of the piece's display groups is on (75CEC0 sets it when the shared bits of the piece's and the block's groups are not all 0)<br/>
    /// Bit 4: HasGrass. The grass manager has made grass for the piece (75F010 stores what the grass manager answers when the piece asks for grass (CD8DC0); 75EF50 then passes the grass the same visibility (CD92A0))<br/>
    /// </summary>
    [FieldOffset(0x271)]
    public byte Flags_271;
    public readonly int FadeDirection => (int)(Flags_271 >> 0 & 0x3);
    public readonly bool IsInDisplayGroup => (Flags_271 >> 2 & 1) != 0;
    public readonly bool HasGrass => (Flags_271 >> 4 & 1) != 0;

    /// <summary>For a distant view model: 0 hidden and the real pieces shown, 1 shown, 2 waiting for the real pieces, 3 being loaded.</summary>
    [FieldOffset(0x272)]
    [Source("75E550 goes through the values with DistantModelBorderDist")]
    public byte DistantSwapState;

    /// <summary>Squared distance to the camera used for the swap with the distant view model.</summary>
    [FieldOffset(0x274)]
    [Source("7335EF2 stores the squared camera distance here")]
    public float DistantSwapDistanceSq;

    /// <summary>Visibility the model was last given, 0 to 1.</summary>
    [FieldOffset(0x278)]
    [Source("75EF50 stores the value it last gave to the model")]
    public float ModelAlpha;

    /// <summary>How visible the piece is during a fade, 0 to 1.</summary>
    [FieldOffset(0x27C)]
    [Source("75EA10 works it out from FadeTimeLeft, 1 without a fade")]
    public float FadeAlpha;

    /// <summary>Bit 2: IsBeingRemoved. The piece is being unloaded for good (75EA10 wants load step 0 and drops the waiting request while it is set)</summary>
    [FieldOffset(0x284)]
    public byte Flags_284;
    public readonly bool IsBeingRemoved => (Flags_284 >> 2 & 1) != 0;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x2A0)]
    public ulong Unk_2A0;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x2A8)]
    public ulong Unk_2A8;
}
