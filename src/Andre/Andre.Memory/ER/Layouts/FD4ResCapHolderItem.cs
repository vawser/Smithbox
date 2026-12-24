using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>FD4::FD4ResCapHolderItem. Entry of a resource table: the name and the link to the next entry</summary>
[GameClass("FD4::FD4ResCapHolderItem", Size = 0x58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct FD4ResCapHolderItem
{
    /// <summary>Name of the resource</summary>
    [FieldOffset(0x8)]
    [Source("constructed here from the name in the seed; look-ups compare it")]
    public FD4ResNameHashString Name;

    /// <summary>The table that holds the resource; null if none</summary>
    [FieldOffset(0x48)]
    [Source("cleared when the resource leaves its table; asked for the repository")]
    public nint Holder;

    /// <summary>Next resource in the same bucket of the table</summary>
    [FieldOffset(0x50)]
    [Source("look-ups and removal walk along it")]
    public nint NextInBucket;
}
