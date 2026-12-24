using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSGaitemImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSGaitemImp", Vtable = 0x2C32260)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x19032)]
public unsafe struct CSGaitemImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Position of the next free index to hand out.</summary>
    [FieldOffset(0x19008)]
    [Source("69FCE0 and 69FED0 take the next free index here when an item instance is created")]
    public int FreeIndexRead;

    /// <summary>Position where the next freed index is stored.</summary>
    [FieldOffset(0x1900C)]
    [Source("69FCE0 compares it with FreeIndexRead; 6A0340")]
    public int FreeIndexWrite;

    [FieldOffset(0x19010)]
    public CSRand_forDLRandomGenerator_DLRandomGeneratorXorshift Rand_forDLRandomGenerator_DLRandomGeneratorXorshift;

    /// <summary>Temporary table of item handles used while saving or loading, null otherwise.</summary>
    [FieldOffset(0x19028)]
    [Source("69F080 and 69F560 (CSGaitem.cpp) allocate it")]
    public nint SaveHandleTable;

    /// <summary>True while item instances are being written to a save.</summary>
    [FieldOffset(0x19030)]
    [Source("69F560 (CSGaitem.cpp) checks both flags, then sets it")]
    public bool IsSaving;

    /// <summary>True while item instances are being read from a save.</summary>
    [FieldOffset(0x19031)]
    [Source("69F080 (CSGaitem.cpp) checks both flags, then sets it")]
    public bool IsLoading;
}
