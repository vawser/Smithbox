using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::FrpgNetDb. Base of the online lists: each keeps the players it still has to send its state to</summary>
[GameClass("NS_SPRJ::FrpgNetDb", Vtable = 0x29B2DF0, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct FrpgNetDb
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("first member of the list at 10, constructor 777680")]
    public nint TargetsAllocator;

    /// <summary>List with one entry for each player the state is shared with; each holds the packets that arrived and the ones to send.</summary>
    [FieldOffset(0x10)]
    [Source("777A10 reads the packets that arrived from each entry (777A60), 76F750 queues an idol's change on each entry")]
    public nint TargetsHead;

    /// <summary>Number of entries in the list.</summary>
    [FieldOffset(0x18)]
    [Source("constructor 777680 sets 0 with the list")]
    public long TargetCount;
}
