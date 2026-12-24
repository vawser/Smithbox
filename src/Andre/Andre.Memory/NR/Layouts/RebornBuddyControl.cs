using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSRebornBuddyManImpl points to at 0x8. It has no vtable, so the game doesn't tell its name. The enemies one player raised from the dead, six at most.</summary>
[GameClass("CS::CSRebornBuddyManImpl+8", Size = 0x240)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x240)]
public unsafe struct RebornBuddyControl
{
    /// <summary>Handle of the player who raised them.</summary>
    [FieldOffset(0x0)]
    [Source("38FCE0 stores it; 3912D0 looks up the player with it")]
    public ulong OwnerHandle;

    /// <summary>Handles of the dead enemies that are to be raised, 8 bytes each.</summary>
    [FieldOffset(0x38)]
    [Source("3912D0 raises every enemy in it with 391DC0, then empties it")]
    public nint RaiseQueueBegin;

    [FieldOffset(0x40)]
    [Source("end of the vector that starts at RaiseQueueBegin")]
    public nint RaiseQueueEnd;

    /// <summary>First of six risen enemies; the others follow, 80 bytes each.</summary>
    [FieldOffset(0x50)]
    [Source("38FCE0 fills six records of 50h bytes from here, 3922F0 goes through them")]
    public RebornBuddySlot FirstRisen;

    /// <summary>Access to the owner as a target.</summary>
    [FieldOffset(0x230)]
    [Source("38FCE0 and 391680 make it for the owner")]
    public CSChrInsHandleTargetAccessor* OwnerTarget;
}
