using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSFD4LocationPose. Its size isn't known: the struct ends at the last field found. One set of bone positions that other objects can follow</summary>
[GameClass("CS::CSFD4LocationPose")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct CSFD4LocationPose
{
    /// <summary>Bit 0: IsEnabled. The pose takes part in updates (13055C0 sets it, 13062D0 clears it when the pose is taken out, 1305930 does not update without it)</summary>
    [FieldOffset(0x10)]
    public byte Flags_10;
    public readonly bool IsEnabled => (Flags_10 >> 0 & 1) != 0;

    /// <summary>0 is up to date, 1 waits for an update, 2 is being updated.</summary>
    [FieldOffset(0x14)]
    [Source("1306190 changes it from 0 to 1 and puts the pose on the update list, 1305930 changes 1 to 2 before it updates, so that only one thread does it, and sets 0 after")]
    public int UpdateState;

    /// <summary>First member of the link that ties poses together: the pose it belongs to.</summary>
    [FieldOffset(0x18)]
    [Source("constructor 13055C0 starts the link here with 1305020, which stores the pose itself")]
    public nint Owner;

    /// <summary>Link of the pose this one follows; its own link for a leader.</summary>
    [FieldOffset(0x20)]
    [Source("1305260 copies it to a new follower, 1305020 sets it to the pose's own link")]
    public nint Leader;

    /// <summary>Next link of the group.</summary>
    [FieldOffset(0x28)]
    [Source("1305260 sets it in the link before the new follower")]
    public nint NextFollower;

    /// <summary>Link before this one in the group.</summary>
    [FieldOffset(0x30)]
    [Source("1305260 adds a new follower behind it")]
    public nint PreviousFollower;

    [FieldOffset(0x38)]
    public DLPlainConditionSignal DLPlainConditionSignal;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x50)]
    public ulong Unk_50;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;
}
