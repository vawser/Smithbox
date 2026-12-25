using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSGaitemImp</summary>
[GameClass("CS::CSGaitemImp", Vtable = 0x2A835A0, Size = 0x19038)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x19038)]
public unsafe struct CSGaitemImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Addresses of the item instances, by their index.</summary>
    [FieldOffset(0x8)]
    [Source("constructor 671F70 and the lookup by handle; index is the low part of the handle")]
    public fixed ulong Items[5120];

    /// <summary>One entry for each index: the handle given to the last item there.</summary>
    [FieldOffset(0xA008)]
    [Source("constructor 671F70; the handle of a slot's next item is made from the first half")]
    public fixed ulong ItemSlots[5120];

    /// <summary>Free indices for new item instances.</summary>
    [FieldOffset(0x14008)]
    [Source("ring that FreeIndexRead and FreeIndexWrite go through; constructor 671F70")]
    public fixed int FreeIndices[5120];

    /// <summary>Position of the next free index to hand out.</summary>
    [FieldOffset(0x19008)]
    [Source("next position in the ring of 5120 free indices when an item instance is created")]
    public int FreeIndexRead;

    /// <summary>Position where the next freed index is stored.</summary>
    [FieldOffset(0x1900C)]
    [Source("position in the same ring where the index of a deleted instance is put")]
    public int FreeIndexWrite;

    [FieldOffset(0x19010)]
    public CSRand_forDLRandomGenerator_DLRandomGeneratorXorshift Rand_forDLRandomGenerator_DLRandomGeneratorXorshift;

    /// <summary>Temporary table of item handles used while saving or loading, null otherwise.</summary>
    [FieldOffset(0x19028)]
    [Source("5120 ints allocated at the start of the save or load and set to -1")]
    public nint SaveHandleTable;

    /// <summary>True while item instances are being written to a save.</summary>
    [FieldOffset(0x19030)]
    [Source("asserted off, then set at the start of the player save write and cleared at its end")]
    public bool IsSaving;

    /// <summary>True while item instances are being read from a save.</summary>
    [FieldOffset(0x19031)]
    [Source("asserted off, then set at the start of the player save read and cleared at its end")]
    public bool IsLoading;
}
