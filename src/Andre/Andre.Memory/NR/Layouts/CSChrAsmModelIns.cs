using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrAsmModelIns. Model of a player-like character, put together from separate models of armour, weapons, hair and body</summary>
[GameClass("CS::CSChrAsmModelIns", Vtable = 0x2C70540, Size = 0x3F0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3F0)]
public unsafe struct CSChrAsmModelIns
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Skeleton model that the parts are attached to.</summary>
    [FieldOffset(0x8)]
    [Source("constructor ADC1B0; ADF5C0 copies its state to every part")]
    public CSModelIns* BodyModel;

    /// <summary>Holder that the parts are drawn with; null while they aren't drawn.</summary>
    [FieldOffset(0x10)]
    [Source("ADCA70 stores it and hands it to every part, ADD330 clears it")]
    public nint DrawHolder;

    /// <summary>Face made from the face settings.</summary>
    [FieldOffset(0x18)]
    [Source("ADEB20, called with PlayerIns FaceModel")]
    public FgModel* FaceModel;

    /// <summary>
    /// Bit 0: IsMainPlayer. The model of the player of this PC (667650 calls ADEBB0 with whether it is the main player)<br/>
    /// Bit 1: IsNpcPlayer. The model of an NPC that is built like a player (inferred: 667650 calls ADEBD0 with the answer of virtual 130 of the character)<br/>
    /// </summary>
    [FieldOffset(0x20)]
    public byte Flags_20;
    public readonly bool IsMainPlayer => (Flags_20 >> 0 & 1) != 0;
    public readonly bool IsNpcPlayer => (Flags_20 >> 1 & 1) != 0;

    /// <summary>Models of the parts, one for each slot of AsmModelRes; null when empty (pointers).</summary>
    [FieldOffset(0x28)]
    [Source("ADCA70 and others go through all 31")]
    public fixed ulong PartModels[31];

    /// <summary>Finds the dummy points of the part in the same slot (pointers).</summary>
    [FieldOffset(0x120)]
    [Source("ADC1B0 makes a CSFD4LocationChrAsmMdlDmypolyProxy for each slot")]
    public fixed ulong PartDmypolyProxies[31];

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; address passed as rcx to 2690A5C.</summary>
    [FieldOffset(0x218)]
    public ulong Unk_218;

    /// <summary>Model parts that the current animation shows, one bit for each model mask.</summary>
    [FieldOffset(0x330)]
    [Source("6768E0 copies it from the action flag module (3E7D80) through ADF440")]
    public fixed int ShownModelMask[4];

    /// <summary>Face settings of the character.</summary>
    [FieldOffset(0x390)]
    [Source("ADEAF0, called with the FaceData in PlayerGameData; ADCDF0 picks a face part for each slot from it")]
    public FaceData* FaceData;

    /// <summary>ChangeCount of the face settings when they were last used.</summary>
    [FieldOffset(0x398)]
    [Source("ADEAF0 copies ChangeCount of the FaceData (1F8A80)")]
    public int FaceChangeCount;

    /// <summary>Not named yet. Seen: points to an object: reads its +78 (UInt64); tested for 0; set to 0.</summary>
    [FieldOffset(0x3A0)]
    public ulong Unk_3A0;

    /// <summary>Not named yet. Seen: set to a new object of 18h bytes; points to an object: reads its +0 (UInt64); passed as rcx to virtual 0 of CS::CSChrAsmModelIns+3A8.</summary>
    [FieldOffset(0x3A8)]
    public CSChrAsmModelIns_3A8* Unk_3A8;

    /// <summary>Which model masks of the parts are shown, one bit for each.</summary>
    [FieldOffset(0x3BC)]
    [Source("ADF390 gives a new mask to every part when it differs from this one and stores it")]
    public fixed int ModelMask[4];

    /// <summary>Offset for drawing the parts in order.</summary>
    [FieldOffset(0x3CC)]
    [Source("inferred: ADF4A0 sets it and hands it to each part (AE5C20) with a small step of its own added")]
    public float DrawSortOffset;
}
