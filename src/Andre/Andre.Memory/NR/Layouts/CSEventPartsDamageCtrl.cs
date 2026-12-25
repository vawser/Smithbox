using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSEventPartsDamageCtrl. Damageable body parts that events made with EMEVD 2004[22].</summary>
[GameClass("CS::CSEventPartsDamageCtrl", Vtable = 0x2C2D2B8, Size = 0x168)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x168)]
public unsafe struct CSEventPartsDamageCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Pointers to the part damage objects, 0 for free entries.</summary>
    [FieldOffset(0x8)]
    [Source("EMEVD 2004[22] fills a free entry")]
    public fixed long PartDamages[40];

    /// <summary>Number of part damage objects made so far.</summary>
    [FieldOffset(0x148)]
    [Source("617CD0 adds 1 for each part damage it makes and spreads their work over a second by the count modulo 30")]
    public int CreatedCount;

    [FieldOffset(0x150)]
    [Source("list allocator beside ListHead, constructor 6175E0")]
    public nint ListAllocator;

    [FieldOffset(0x158)]
    [Source("list head next to its allocator and count")]
    public nint ListHead;

    [FieldOffset(0x160)]
    [Source("list size beside its head")]
    public long ListCount;
}
