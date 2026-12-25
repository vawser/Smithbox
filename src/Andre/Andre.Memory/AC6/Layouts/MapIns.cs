using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::MapIns. Its size isn't known: the struct ends at the last field found. One map piece of a map block</summary>
[GameClass("CS::MapIns")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x34A)]
public unsafe struct MapIns
{
    /// <summary>Block the piece belongs to.</summary>
    [FieldOffset(0x0)]
    [Source("C414B0 and C46430 read the map information (+8) through it")]
    public WorldBlockMap* Block;

    /// <summary>Access to the piece's entry in the map file.</summary>
    [FieldOffset(0x8)]
    [Source("vtable of an embedded CS::CSMsbPartsMap, whose own fields aren't traced")]
    public nint MsbPart;

    /// <summary>Number of a special piece named m00000N.</summary>
    [FieldOffset(0x21C)]
    [Source("C420C0 takes the last digit of models named m00000N when a param of the map allows it; negative for all others, which can have grass (C463D0)")]
    public sbyte SpecialPieceNumber;

    /// <summary>Environment map the piece asks for by number; negative for none.</summary>
    [FieldOffset(0x21E)]
    [Source("C42700 and C45FB1 ask the environment map manager with it when it is not negative")]
    public short EnvMapId;

    /// <summary>The piece's files.</summary>
    [FieldOffset(0x270)]
    [Source("constructor C48520, C42700 destroys it with C485E0")]
    public MapRes Resource;

    /// <summary>Physics body that belongs to the piece; null for none.</summary>
    [FieldOffset(0x2F8)]
    [Source("C45EF0 makes it from the piece's file (149DC20), C46360 and C42700 free it (149F630)")]
    public CSPhysSysIns* Collision;

    /// <summary>Load step of the piece.</summary>
    [FieldOffset(0x304)]
    [Source("C44350 goes through it: 1 loading, 2 loaded, 3 loading to be shown, 4 shown, 5 going away")]
    public sbyte LoadStep;

    /// <summary>Load step wanted: 0 nothing, 2 loaded, 4 shown.</summary>
    [FieldOffset(0x305)]
    [Source("C42820 picks it: 0, 2 or 4")]
    public sbyte WantedLoadStep;

    /// <summary>Load request that waits for the end of the fade.</summary>
    [FieldOffset(0x306)]
    [Source("C42820 keeps its request here while a fade runs, C44350 applies it after")]
    public byte WaitingLoadRequest;

    /// <summary>Seconds left of the fade.</summary>
    [FieldOffset(0x310)]
    [Source("C42820 sets it to the fade time, C44350 runs it down")]
    public float FadeTimeLeft;

    /// <summary>Handle of the environment map region the model is lit with; -1 for none.</summary>
    [FieldOffset(0x314)]
    [Source("C45FB1 stores the handle it finds and hands it to the model instance (10F6290)")]
    public int EnvMapRegion;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x320)]
    public ulong Unk_320;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x328)]
    public ulong Unk_328;

    /// <summary>Effect that belongs to the piece; null for none.</summary>
    [FieldOffset(0x340)]
    [Source("C45B60 stops the effect in it and frees it")]
    public nint Sfx;

    /// <summary>Bit 0: IsShown. The piece is in the world and shown (C45EF0 sets it when the piece is brought into the world, C46360 clears it; C43630 gives it out while no fade runs)</summary>
    [FieldOffset(0x348)]
    public byte Flags_348;
    public readonly bool IsShown => (Flags_348 >> 0 & 1) != 0;

    /// <summary>
    /// Bit 0-1: FadeDirection. Fade that runs: 0 none, 1 in, 2 out (C42820 starts the fade with it, C44350 works the fade out)<br/>
    /// Bit 2: IsInDisplayGroup. One of the piece's display groups is on (C42820 sets it from the shared bits of the piece's and the block's groups (732500, 741450))<br/>
    /// Bit 3: WasInDisplayGroup. Display group state of the update before (C42820 copies the value before into it)<br/>
    /// Bit 4: HasGrass. The grass manager has made grass for the piece (C45E50 stores the answer of the grass manager (1373240), C463D0 clears it when the grass goes (1373E50))<br/>
    /// </summary>
    [FieldOffset(0x349)]
    public byte Flags_349;
    public readonly int FadeDirection => (int)(Flags_349 >> 0 & 0x3);
    public readonly bool IsInDisplayGroup => (Flags_349 >> 2 & 1) != 0;
    public readonly bool WasInDisplayGroup => (Flags_349 >> 3 & 1) != 0;
    public readonly bool HasGrass => (Flags_349 >> 4 & 1) != 0;
}
