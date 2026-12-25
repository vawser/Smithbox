using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrAsmModelIns. Model of a player-like character, put together from separate models of armour, weapons, hair and body</summary>
[GameClass("CS::CSChrAsmModelIns", Vtable = 0x2B37A70, Size = 0x370)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x370)]
public unsafe struct CSChrAsmModelIns
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Skeleton model that the parts are attached to.</summary>
    [FieldOffset(0x8)]
    [Source("651EF0 hands in ChrIns ModelIns; 9ED800 copies its state to every part")]
    public CSModelIns* BodyModel;

    /// <summary>Holder that the parts are drawn with; null while they aren't drawn.</summary>
    [FieldOffset(0x10)]
    [Source("9EAF00 stores it and hands it to every part, 9EB6F0 clears it")]
    public nint DrawHolder;

    /// <summary>Face made from the face settings.</summary>
    [FieldOffset(0x18)]
    [Source("9ECE10, called with PlayerIns FaceModel")]
    public FgModel* FaceModel;

    /// <summary>
    /// Bit 0: IsMainPlayer. The model of the player of this PC (9ECEB0, called with whether it is the main player)<br/>
    /// Bit 1: IsNpcPlayer. The model of an NPC that is built like a player (9ECEE0, called with the answer of virtual 130 of the character)<br/>
    /// </summary>
    [FieldOffset(0x20)]
    public byte Flags_20;
    public readonly bool IsMainPlayer => (Flags_20 >> 0 & 1) != 0;
    public readonly bool IsNpcPlayer => (Flags_20 >> 1 & 1) != 0;

    /// <summary>Models of the parts, one for each slot of AsmModelRes; null when empty (pointers).</summary>
    [FieldOffset(0x28)]
    [Source("9EFC90 fills a slot with a CSPartsModelIns; 9EAF00 and others go through all 27")]
    public fixed ulong PartModels[27];

    /// <summary>Finds the dummy points of the part in the same slot (pointers).</summary>
    [FieldOffset(0x100)]
    [Source("9EA640 makes a CSFD4LocationChrAsmMdlDmypolyProxy for each slot")]
    public fixed ulong PartDmypolyProxies[27];

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; address passed as rcx to 24FEE64.</summary>
    [FieldOffset(0x1D8)]
    public ulong Unk_1D8;

    /// <summary>Model parts that the current animation shows, one bit for each model mask.</summary>
    [FieldOffset(0x2D0)]
    [Source("661C10 copies it from the action flag module (4067B0) through 9ED6C0")]
    public fixed int ShownModelMask[4];

    /// <summary>Face settings of the character.</summary>
    [FieldOffset(0x300)]
    [Source("9ECDE0, called with the FaceData in PlayerGameData; 9EB1F0 picks a face part for each slot from it")]
    public FaceData* FaceData;

    /// <summary>ChangeCount of the face settings when they were last used.</summary>
    [FieldOffset(0x308)]
    [Source("9ECDE0 copies ChangeCount of the FaceData (2524B0)")]
    public int FaceChangeCount;

    /// <summary>Not named yet. Seen: points to an object: reads its +78 (UInt64); tested for 0; set to 0.</summary>
    [FieldOffset(0x310)]
    public ulong Unk_310;

    /// <summary>Not named yet. Seen: set to a new object of 20h bytes; points to an object: reads its +0 (UInt64); passed as rcx to virtual 0 of CS::CSChrAsmModelIns+318.</summary>
    [FieldOffset(0x318)]
    public CSChrAsmModelIns_318* Unk_318;

    /// <summary>Not named yet. Seen: passed as rdx to B67570; set to 0.</summary>
    [FieldOffset(0x328)]
    public uint Unk_328;

    /// <summary>Which model masks of the parts are shown, one bit for each.</summary>
    [FieldOffset(0x32C)]
    [Source("9ED5C0 gives a new mask to every part when it differs from this one and stores it")]
    public fixed int ModelMask[4];

    /// <summary>Model masks that are never shown, one bit for each.</summary>
    [FieldOffset(0x33C)]
    [Source("9ED5C0 takes these bits (inverted by 9EAEA0) out of every new mask; 9EDC50 clears it")]
    public fixed int HiddenModelMask[4];

    /// <summary>Offset for drawing the parts in order.</summary>
    [FieldOffset(0x34C)]
    [Source("inferred: 9ED740 sets it and hands it to each part (9F3290) with a small step of its own added")]
    public float DrawSortOffset;
}
