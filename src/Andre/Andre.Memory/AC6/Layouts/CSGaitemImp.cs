using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSGaitemImp</summary>
[GameClass("CS::CSGaitemImp", Vtable = 0x38AD0B8, Size = 0x14038)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x14038)]
public unsafe struct CSGaitemImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Addresses of the item instances, by their index.</summary>
    [FieldOffset(0x8)]
    [Source("constructor B85250 and the destructor B853A0")]
    public fixed ulong Items[4096];

    /// <summary>One entry for each index: the lower half is the handle of the item there, the upper half how many places use that item.</summary>
    [FieldOffset(0x8008)]
    [Source("constructor B85250 makes both halves; B860C0 adds one to the upper half, B86150 takes one off and returns the item through B86A70 when none is left")]
    public fixed ulong ItemSlots[4096];

    /// <summary>Ring of free indices for new item instances.</summary>
    [FieldOffset(0x10008)]
    [Source("constructor B85250 fills it; FreeIndexRead and FreeIndexWrite go through it")]
    public fixed int FreeIndices[4096];

    /// <summary>Position of the next free index to hand out.</summary>
    [FieldOffset(0x14008)]
    [Source("B86930 takes the index at this position and compares it with FreeIndexWrite")]
    public int FreeIndexRead;

    /// <summary>Position the next returned index is written to.</summary>
    [FieldOffset(0x1400C)]
    [Source("B86A70 puts an index back at this position")]
    public int FreeIndexWrite;

    /// <summary>Random number generator of the item instances.</summary>
    [FieldOffset(0x14010)]
    [Source("vtable of an embedded CS::CSRandXorshift, whose own fields aren't traced")]
    public nint Random;

    /// <summary>Used only while loading: for each index in the save file, the index the item has now, -1 for none. Null otherwise.</summary>
    [FieldOffset(0x14028)]
    [Source("B85760 allocates 4096 numbers and stores the new index of every loaded item, B85DC0 looks a handle up in it, B85C30 frees it")]
    public nint SaveHandleTable;

    /// <summary>True while item instances are being written to a save.</summary>
    [FieldOffset(0x14030)]
    [Source("B85A40 sets it before it writes the items, B85D40 clears it")]
    public bool IsSaving;

    /// <summary>True while item instances are being read from a save.</summary>
    [FieldOffset(0x14031)]
    [Source("B85760 sets it before it reads the items, B85C30 clears it")]
    public bool IsLoading;
}
