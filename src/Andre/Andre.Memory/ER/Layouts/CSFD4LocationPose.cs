using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSFD4LocationPose. One set of bone positions that other objects can follow</summary>
[GameClass("CS::CSFD4LocationPose", Vtable = 0x2B731F0, Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct CSFD4LocationPose
{
    [FieldOffset(0x0)]
    public DLReferenceCountObject Base;

    /// <summary>Bit 0: IsEnabled. The pose takes part in updates (B51520 sets it, B51CC0 clears it when the pose is taken out, B51830 does not update without it)</summary>
    [FieldOffset(0x10)]
    public byte Flags_10;
    public readonly bool IsEnabled => (Flags_10 >> 0 & 1) != 0;

    /// <summary>0 is up to date, 1 waits for an update, 2 is being updated.</summary>
    [FieldOffset(0x14)]
    [Source("B51B90 changes it from 0 to 1 and puts the pose on the update list, B51830 changes 1 to 2 before it updates, so that only one thread does it, and sets 0 after")]
    public int UpdateState;

    /// <summary>First member of the link that ties poses together: the pose it belongs to.</summary>
    [FieldOffset(0x18)]
    [Source("B511D0 stores the pose itself here, B51450 returns it for a follower's link")]
    public nint Owner;

    /// <summary>Link of the pose this one follows; its own link for a leader.</summary>
    [FieldOffset(0x20)]
    [Source("B51370 copies it to a new follower, B511D0 sets it to the pose's own link")]
    public nint Leader;

    /// <summary>Next link of the group.</summary>
    [FieldOffset(0x28)]
    [Source("B51460 walks the followers with it")]
    public nint NextFollower;

    /// <summary>Link before this one in the group.</summary>
    [FieldOffset(0x30)]
    [Source("B51370 adds a new follower behind it")]
    public nint PreviousFollower;

    [FieldOffset(0x38)]
    public DLPlainConditionSignal DLPlainConditionSignal;
}
