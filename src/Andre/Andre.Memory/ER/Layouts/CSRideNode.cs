using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSRideNode. Riding state of a rider or a mount</summary>
[GameClass("CS::CSRideNode", Vtable = 0x2A3F458, Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct CSRideNode
{
    [FieldOffset(0x0)]
    public CSPairAnimNode Base;

    /// <summary>Step of the ride; 0 when not riding</summary>
    [FieldOffset(0x50)]
    [Source("478A50 sets it to 1 in the rider and 2 in the mount when a ride starts; 478550 sets 0; state machine 500 騎乗中か")]
    public int RideState;

    /// <summary>Largest height difference in metres at which the character counts as in place</summary>
    [FieldOffset(0x54)]
    [Source("477E30 compares it with the height left to TargetPosition from 479AF0; the constructor sets 0.5")]
    public float AlignHeightLimit;

    /// <summary>Largest distance in metres, height left out, at which the character counts as in place</summary>
    [FieldOffset(0x58)]
    [Source("477E30 compares it with the level distance left to TargetPosition; the constructor sets 0.05")]
    public float AlignDistanceLimit;

    /// <summary>Largest angle in radians at which the character counts as in place</summary>
    [FieldOffset(0x5C)]
    [Source("477E30 compares it with the angle left to TargetRotation; the constructor sets 0.05")]
    public float AlignAngleLimit;

    /// <summary>RideParam row that joins the rider and the mount</summary>
    [FieldOffset(0x60)]
    [Source("function 478A50 looks up RideParam with it and stores it in both halves")]
    public int RideParamId;

    /// <summary>Dummy poly of the rider that is placed on the mount</summary>
    [FieldOffset(0x64)]
    [Source("47A6B0 lines this dummy poly of the rider up with MountDummyPolyId of the mount; always 500 (D4B4E0)")]
    public int RiderDummyPolyId;

    /// <summary>Dummy poly of the mount the rider is placed on; -1 when unset</summary>
    [FieldOffset(0x68)]
    [Source("function 478A50 copies RideParam.defAdjustDmyId")]
    public int MountDummyPolyId;

    /// <summary>Animation played when getting on; -1 when unset</summary>
    [FieldOffset(0x6C)]
    [Source("function 478A50 copies RideParam.atkChrAnimId for the rider and defChrAnimId for the mount")]
    public int MountingAnimId;

    /// <summary>The rider is held to the mount</summary>
    [FieldOffset(0x70)]
    [Source("479280 ties the rider's body to the mount and sets it, or lets go and clears it; 477140 picks SpEffect 5410 or 5411 by it")]
    public bool IsAttached;

    /// <summary>Not named yet. Seen: compared with 0; compared with argument rdx; set through 479540 to 1, by 475990.</summary>
    [FieldOffset(0x71)]
    public byte Unk_71;

    /// <summary>The behaviour script lets the character mount</summary>
    [FieldOffset(0x72)]
    [Source("HKS act 3006 AllowMounting sets it through 4756F0; 4783D0 refuses a ride without it")]
    public bool IsMountingAllowed;

    /// <summary>Every condition for starting a ride is taken as met</summary>
    [FieldOffset(0x74)]
    [Source("477FB0 returns true at once when it is set")]
    public bool AreRideChecksSkipped;
}
