using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSMsbParts. One part of a map (MSB), or a part made up by the game with its own copy of the data</summary>
[GameClass("CS::CSMsbParts", Vtable = 0x2BAB7B8, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct CSMsbParts
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The map file the part comes from.</summary>
    [FieldOffset(0x8)]
    [Source("same constructor as in NR (E338A0), where the model and part tables of it are read")]
    public MsbResCap* Msb;

    /// <summary>The part's entry in the map file, or the own data block.</summary>
    [FieldOffset(0x18)]
    [Source("CF0B10 reads the entity data of the MSB part from it at +60, CF26D0 the model index at +14")]
    public nint PartData;

    /// <summary>Pose entry that belongs to the part; null for most.</summary>
    [FieldOffset(0x20)]
    [Source("inferred: copied beside the part data; NR's constructor looks for the entry whose first value is the part's index")]
    public nint PartPose;

    /// <summary>The model's entry in the map file.</summary>
    [FieldOffset(0x28)]
    [Source("copied beside the part data; NR's constructor takes it from the model table with the part's model index")]
    public nint ModelData;

    /// <summary>Data block of a part that is not in a map file; null for a part of the map.</summary>
    [FieldOffset(0x30)]
    [Source("CF12F0 frees it with the blocks it points to, CF26D0 checks it to use the own model")]
    public nint OwnPartData;

    /// <summary>Model entry of such a part, starts with the model name.</summary>
    [FieldOffset(0x38)]
    [Source("CF12F0 frees it, CF26D0 reads the model name from it")]
    public nint OwnModelData;

    /// <summary>Layer value of the part from the map file.</summary>
    [FieldOffset(0x40)]
    [Source("NR's constructor fills it from the part's layer value (+48 of the MSB part), copied with the part")]
    public uint MapStudioLayer;
}
