using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrSfxModule. Effects of items and other effects on the character</summary>
[GameClass("CS::CSChrSfxModule", Vtable = 0x3825A68, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSChrSfxModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Effect variation of the item in use; -1 is none.</summary>
    [FieldOffset(0x10)]
    [Source("8ECE90 copies EquipParamGoods.sfxVariationId of the item in use")]
    public int GoodsSfxVariationId;

    /// <summary>Effect variation of the Magic row in use; -1 is none.</summary>
    [FieldOffset(0x14)]
    [Source("8ECE90 copies Magic.sfxVariationId")]
    public int MagicSfxVariationId;

    /// <summary>Effect to put on the character; -1 is none.</summary>
    [FieldOffset(0x18)]
    [Source("8ECDF0 stores it; update 8ECF40 puts it on the character and sets it to -1")]
    public int RequestedSfxId;

    /// <summary>Effect to put on random points of the character; -1 is none.</summary>
    [FieldOffset(0x1C)]
    [Source("8ECDF0 stores it; update 8ECF40 puts it on a random number of random dummy polygons and sets it to -1")]
    public int RequestedScatterSfxId;

    /// <summary>The requested effects start one update later.</summary>
    [FieldOffset(0x20)]
    [Source("8ECDF0 sets it; update 8ECF40 only clears it and does nothing else")]
    public bool WaitsOneUpdate;
}
