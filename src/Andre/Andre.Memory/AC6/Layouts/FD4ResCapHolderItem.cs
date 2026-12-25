using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>FD4::FD4ResCapHolderItem. Entry of a resource table: the name and the link to the next entry</summary>
[GameClass("FD4::FD4ResCapHolderItem", Size = 0x58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct FD4ResCapHolderItem
{
    /// <summary>Name of the resource</summary>
    [FieldOffset(0x8)]
    [Source("constructor 327FD90 makes it from the name in the seed; 323A720 compares it, without regard to case and the kind of slash")]
    public FD4ResNameHashString Name;

    /// <summary>The table that holds the resource; null if none</summary>
    [FieldOffset(0x48)]
    [Source("constructor 327FD90 clears it")]
    public nint Holder;

    /// <summary>Next resource in the same bucket of the table</summary>
    [FieldOffset(0x50)]
    [Source("323A720 walks along it")]
    public nint NextInBucket;
}
