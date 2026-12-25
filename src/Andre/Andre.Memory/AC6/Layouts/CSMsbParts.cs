using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSMsbParts. One part of a map (MSB), or a part made up by the game with its own copy of the data</summary>
[GameClass("CS::CSMsbParts", Vtable = 0x3AEA1F0, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct CSMsbParts
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The map file the part comes from.</summary>
    [FieldOffset(0x8)]
    [Source("1547C00 takes the model table from it (+80), 1545740 the map ID")]
    public MsbResCap* Msb;

    /// <summary>The part's entry in the map file, or the own data block.</summary>
    [FieldOffset(0x18)]
    [Source("1545890 reads the entity data of the MSB part from it at +60, 1547C00 the model index at +10")]
    public nint PartData;

    /// <summary>Data block of a part that is not in a map file; null for a part of the map.</summary>
    [FieldOffset(0x30)]
    [Source("1546270 frees it with the blocks it points to, 1546080 checks it to tell such parts apart")]
    public nint OwnPartData;

    /// <summary>Model entry of such a part, starts with the model name.</summary>
    [FieldOffset(0x38)]
    [Source("1546270 frees it, 1547C00 reads the model name from it")]
    public nint OwnModelData;

    /// <summary>Map layers the part belongs to.</summary>
    [FieldOffset(0x40)]
    [Source("the constructor turns the layer value of the MSB part (+48) into it with C3F150 (code at 154443B)")]
    public uint MapStudioLayer;
}
