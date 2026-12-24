using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>FD4::FD4ResCapHolderItem. Entry of a resource table: the name and the link to the next entry</summary>
[GameClass("FD4::FD4ResCapHolderItem", Size = 0x58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct FD4ResCapHolderItem
{
    /// <summary>Name of the resource</summary>
    [FieldOffset(0x8)]
    [Source("constructor 27F1DC0 makes it from the name in the seed; 10A3D0 sets it")]
    public FD4ResNameHashString Name;

    /// <summary>The table that holds the resource; null if none</summary>
    [FieldOffset(0x48)]
    [Source("10A3D0 stores the table it adds the resource to; constructor 27F1DC0 clears it")]
    public nint Holder;

    /// <summary>Next resource in the same bucket of the table</summary>
    [FieldOffset(0x50)]
    [Source("10A3D0 stores the resource that was first in the bucket until then")]
    public nint NextInBucket;
}
