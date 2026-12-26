using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjGaitemImp</summary>
[GameClass("NS_SPRJ::SprjGaitemImp", Vtable = 0x2A9EB28, Size = 0x1E068)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1E068)]
public unsafe struct SprjGaitemImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public DLPlainLightMutex DLPlainLightMutex;

    /// <summary>Addresses of the item instances, by their index.</summary>
    [FieldOffset(0x38)]
    [Source("constructor C352C0 clears C000h bytes; C379B0 finds the instance by the low 16 bits of the handle and destroys it")]
    public fixed ulong Items[6144];

    /// <summary>One entry for each index: the item handle in the first half, then how often it is in use.</summary>
    [FieldOffset(0xC038)]
    [Source("constructor C352C0 fills 1800h entries; C378C0 puts the item type into the handle; C36B30 and C36BD0 count uses up and down")]
    public fixed ulong HandleInfos[6144];

    /// <summary>Free indices for new item instances, used as a ring.</summary>
    [FieldOffset(0x18038)]
    [Source("constructor C352C0 fills it with 0 to 6143; C37AE0 takes from it")]
    public fixed int FreeIndices[6144];

    /// <summary>Position of the next free index to hand out.</summary>
    [FieldOffset(0x1E038)]
    [Source("C37AE0 takes the index there and moves on, \"m_freeTableIdxQueueHeadIdx\"")]
    public int FreeIndexRead;

    /// <summary>Position where the next freed index is stored.</summary>
    [FieldOffset(0x1E03C)]
    [Source("C37AE0 compares it with the read position, \"m_freeTableIdxQueueTailIdx\"")]
    public int FreeIndexWrite;

    [FieldOffset(0x1E040)]
    public SprjRand_forDLRandomGenerator_DLRandomGeneratorXorshift Rand_forDLRandomGenerator_DLRandomGeneratorXorshift;

    /// <summary>Table from the index an item had in the save to its new index. Null when nothing is being loaded.</summary>
    [FieldOffset(0x1E058)]
    [Source("C358D0 allocates 6144 ints for it, \"m_newTableIdxTable_onLoad\"; C366B0 frees it at the end of the load")]
    public nint NewIndicesOnLoad;

    /// <summary>True while item instances are being written to a save.</summary>
    [FieldOffset(0x1E060)]
    [Source("C362F0 and C364D0 set it at the start of a save, C367D0 clears it at the end")]
    public bool IsSaving;

    /// <summary>True while item instances are being read from a save.</summary>
    [FieldOffset(0x1E061)]
    [Source("C358D0 sets it at the start of a load, C366B0 clears it at the end")]
    public bool IsLoading;
}
