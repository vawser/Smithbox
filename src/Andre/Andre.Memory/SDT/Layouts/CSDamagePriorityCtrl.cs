using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSDamagePriorityCtrl. Lets only one of several attacks of a character count when they touch the same target; part of the attacker</summary>
[GameClass("NS_SPRJ::CSDamagePriorityCtrl", Vtable = 0x2A7C4E0, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSDamagePriorityCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Memory source of Entries</summary>
    [FieldOffset(0x8)]
    [Source("constructor B629D0 stores the allocator in front of the vector")]
    public nint EntriesAllocator;

    /// <summary>First entry: the target, the lowest priority number of the attacks that touched it so far and whether it was hit</summary>
    [FieldOffset(0x10)]
    [Source("constructor B629D0 makes room for 8 entries of 10h bytes; B62C70 keeps the lowest DmgAttack.Priority for each target, B62D70 marks the target as hit")]
    public nint EntriesBegin;

    /// <summary>End of the entries in use</summary>
    [FieldOffset(0x18)]
    [Source("B62E20 looks the target up between begin and end; once it was hit, it refuses an attack whose number isn't below the lowest one kept")]
    public nint EntriesEnd;

    /// <summary>End of the memory reserved for the entries</summary>
    [FieldOffset(0x20)]
    [Source("set with the vector by constructor B629D0")]
    public nint EntriesCapacityEnd;
}
