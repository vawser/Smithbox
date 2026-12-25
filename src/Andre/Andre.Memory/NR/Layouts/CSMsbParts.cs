using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSMsbParts. One part of a map (MSB), or a part made up by the game with its own copy of the data</summary>
[GameClass("CS::CSMsbParts", Vtable = 0x2CA80D8, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct CSMsbParts
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The map file the part comes from.</summary>
    [FieldOffset(0x8)]
    [Source("constructor E338A0 reads the part table (+98) and the model table (+80) from it")]
    public MsbResCap* Msb;

    /// <summary>The part's entry in the map file, or the own data block.</summary>
    [FieldOffset(0x18)]
    [Source("E338A0 takes it from the part table with the part's index")]
    public nint PartData;

    /// <summary>Pose entry that belongs to the part; null for most.</summary>
    [FieldOffset(0x20)]
    [Source("inferred: E3D7B0 looks for the entry whose first value is the part's index")]
    public nint PartPose;

    /// <summary>The model's entry in the map file.</summary>
    [FieldOffset(0x28)]
    [Source("E338A0 takes it from the model table with the part's model index")]
    public nint ModelData;

    /// <summary>Data block of a part that is not in a map file; null for a part of the map.</summary>
    [FieldOffset(0x30)]
    [Source("E35370 frees it with the blocks it points to, E37E10 checks it to use the own model")]
    public nint OwnPartData;

    /// <summary>Model entry of such a part, starts with the model name.</summary>
    [FieldOffset(0x38)]
    [Source("E35370 frees it, E37E10 reads the model name from it")]
    public nint OwnModelData;

    /// <summary>Layer value of the part from the map file.</summary>
    [FieldOffset(0x40)]
    [Source("E338A0 fills it from the part's layer value (+48 of the MSB part)")]
    public uint MapStudioLayer;
}
