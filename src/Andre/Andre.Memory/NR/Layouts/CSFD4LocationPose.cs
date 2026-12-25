using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSFD4LocationPose. Its size isn't known: the struct ends at the last field found. One set of bone positions that other objects can follow</summary>
[GameClass("CS::CSFD4LocationPose", Vtable = 0x2C90E50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct CSFD4LocationPose
{
    [FieldOffset(0x0)]
    public DLReferenceCountObject Base;

    /// <summary>Bit 0: IsEnabled. The pose takes part in updates (constructor C92920 sets it, C93240 clears it when the pose is taken out, C92C10 does not update without it)</summary>
    [FieldOffset(0x10)]
    public byte Flags_10;
    public readonly bool IsEnabled => (Flags_10 >> 0 & 1) != 0;

    /// <summary>1 waits for an update, 2 is being updated.</summary>
    [FieldOffset(0x14)]
    [Source("C92C10 changes it from 1 to 2 before it updates, so that only one thread does it, then back to 0; C93120 asks for an update with 1")]
    public int UpdateState;

    /// <summary>First member of the link that ties poses together: the pose it belongs to.</summary>
    [FieldOffset(0x18)]
    [Source("constructor C92920 stores the pose itself here (C92500), C92760 returns it for a follower's link")]
    public nint Owner;

    /// <summary>Link of the pose this one follows; its own link for a leader.</summary>
    [FieldOffset(0x20)]
    [Source("C92690 copies it to a new follower, C92500 sets it to the pose's own link")]
    public nint Leader;

    /// <summary>Next link of the group.</summary>
    [FieldOffset(0x28)]
    [Source("C93540 walks the followers with it")]
    public nint NextFollower;

    /// <summary>Link before this one in the group.</summary>
    [FieldOffset(0x30)]
    [Source("C92690 adds a new follower behind it")]
    public nint PreviousFollower;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x38)]
    public nint DLNonCopyable;
}
