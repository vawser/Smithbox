using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjFD4LocationPose. One set of bone positions that other objects can follow</summary>
[GameClass("NS_SPRJ::SprjFD4LocationPose", Vtable = 0x2B50EE8, Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct SprjFD4LocationPose
{
    [FieldOffset(0x0)]
    public DLReferenceCountObject Base;

    /// <summary>Bit 0: IsEnabled. The pose takes part in updates (F361E0 sets it, F36AD0 clears it when the pose is taken out, F36420 does not update without it)</summary>
    [FieldOffset(0x10)]
    public byte Flags_10;
    public readonly bool IsEnabled => (Flags_10 >> 0 & 1) != 0;

    /// <summary>0 at rest, 1 update asked for, 2 being updated.</summary>
    [FieldOffset(0x14)]
    [Source("F36A20 asks for the update, F36420 runs it")]
    public int UpdateState;

    /// <summary>Pose this entry of a follower list belongs to, which is the pose itself.</summary>
    [FieldOffset(0x18)]
    [Source("F361E0 stores the pose itself with F35ED0, F36150 returns it")]
    public SprjFD4LocationPose* Owner;

    /// <summary>Next entry in the ring of poses that follow the same one; its own entry when there is none.</summary>
    [FieldOffset(0x28)]
    [Source("F36160 goes from entry to entry with it until it is back at the start")]
    public nint NextFollower;

    [FieldOffset(0x38)]
    public DLPlainConditionSignal DLPlainConditionSignal;
}
