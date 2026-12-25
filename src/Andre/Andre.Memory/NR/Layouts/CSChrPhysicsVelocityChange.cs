using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrPhysicsVelocityChange. Jumps and falls: speed changes from the animation, fall control, steering with the stick and jumps aimed at a target</summary>
[GameClass("CS::CSChrPhysicsVelocityChange", Vtable = 0x2C13840, Size = 0xE0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE0)]
public unsafe struct CSChrPhysicsVelocityChange
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>ChrPhysicsVelocityChangeParam row of the jump in progress; -1 is none.</summary>
    [FieldOffset(0x10)]
    [Source("4739F0 takes RequestedVelocityChangeParamId over; 4728B0 looks up ChrPhysicsVelocityChangeParam with it (E73840); 475AC0 clears it on the ground")]
    public int VelocityChangeParamId;

    /// <summary>ChrPhysicsVelocityChangeParam row asked for by the animation in this frame; -1 is none.</summary>
    [FieldOffset(0x14)]
    [Source("time act event 530 stores its row through 475920; 4739F0 looks up ChrPhysicsVelocityChangeParam with it, changes the speed and moves it into VelocityChangeParamId; 475AC0 sets it back to -1")]
    public int RequestedVelocityChangeParamId;

    /// <summary>FallControlParam row that steers the character in the air; -1 is none.</summary>
    [FieldOffset(0x18)]
    [Source("4728B0 copies the FallControlParam ID (18) of the ChrPhysicsVelocityChangeParam row here and looks up FallControlParam with it (E76A70)")]
    public int FallControlParamId;

    /// <summary>The character.</summary>
    [FieldOffset(0x20)]
    [Source("475810 reads the character's modules through it; 4758C0 calls a virtual of the character")]
    public ChrIns* Owner;

    /// <summary>Gravity of the world in metres per second squared; the height part is negative.</summary>
    [FieldOffset(0x30)]
    [Source("46F8B0 stores the gravity of the world here each update; 4728B0 adds its height part to the FallControlParam's vertical acceleration when it works out the flight time")]
    public Vector4 Gravity;

    /// <summary>Seconds left after a take-off in which touching the ground does not end the jump.</summary>
    [FieldOffset(0x40)]
    [Source("4739F0 sets 0.251 when the character jumps off the ground; 475AC0 counts it down and does not end the jump on ground contact while it is above 0")]
    public float TakeoffTimer;

    /// <summary>Character a jump with Aim at Target is to land at.</summary>
    [FieldOffset(0x50)]
    [Source("475930 stores the character that 7551A0 finds for the point locked on to, or null")]
    public ChrIns* AimTarget;

    /// <summary>The behaviour script holds on to the jump target in this frame.</summary>
    [FieldOffset(0x58)]
    [Source("behaviour script act 2070, which locks the jump target, sets it for the main player (475910); 475930 clears it each update")]
    public bool IsAimRequested;

    /// <summary>IsAimRequested of the last update.</summary>
    [FieldOffset(0x59)]
    [Source("475930 copies IsAimRequested into it at the end")]
    public bool WasAimRequested;

    /// <summary>A jump can aim at the target.</summary>
    [FieldOffset(0x5A)]
    [Source("475930 sets it when the request begins while locked on to a target, and clears it when the request or the lock-on ends or another target is chosen; 4760A0 gives a landing point only with it")]
    public bool HasAimTarget;

    /// <summary>Dummy poly of the character that is to reach the target.</summary>
    [FieldOffset(0x5C)]
    [Source("4760A0 measures from this dummy poly of the character when the model has it, otherwise from the character's position")]
    public int AimDummyPolyId;

    /// <summary>Metres added to the height of the point the jump aims at.</summary>
    [FieldOffset(0x60)]
    [Source("4760A0 adds it to the height of the locked point")]
    public float AimHeightOffset;

    /// <summary>Metres in front of the target the jump aims at.</summary>
    [FieldOffset(0x64)]
    [Source("4760A0 moves the locked point towards the character by it")]
    public float AimDistanceOffset;

    /// <summary>Debug switch: show the last speed changes in the world.</summary>
    [FieldOffset(0x70)]
    [Source("debug display 474270 goes through the VelocityChanges list only with it; 475930 makes room for 16 entries then")]
    public bool DrawsVelocityChanges;

    /// <summary>Allocator of the VelocityChanges list.</summary>
    [FieldOffset(0x78)]
    [Source("DLVector: allocator at the start")]
    public nint VelocityChangesAllocator;

    /// <summary>First speed change of the current jump, for the debug display.</summary>
    [FieldOffset(0x80)]
    [Source("DLVector of 48-byte entries: 4739F0 adds the ChrPhysicsVelocityChangeParam row, whether it could aim, the character's position (10) and the new speed (20)")]
    public nint VelocityChangesBegin;

    /// <summary>Address after the last entry in VelocityChanges.</summary>
    [FieldOffset(0x88)]
    [Source("DLVector: end of the used entries; 4739F0 empties the list when a new jump begins")]
    public nint VelocityChangesEnd;

    /// <summary>Address after the last entry there is room for in VelocityChanges.</summary>
    [FieldOffset(0x90)]
    [Source("DLVector: end of the buffer; 4739F0 adds nothing more when the list is full")]
    public nint VelocityChangesCapacityEnd;

    /// <summary>Debug switch: show the path of the jump.</summary>
    [FieldOffset(0x98)]
    [Source("debug display 474270 joins the points of Trajectory with lines only with it; 475930 makes room for 512 points then")]
    public bool DrawsTrajectory;

    /// <summary>Allocator of the Trajectory list.</summary>
    [FieldOffset(0xA0)]
    [Source("DLVector: allocator at the start")]
    public nint TrajectoryAllocator;

    /// <summary>First recorded position.</summary>
    [FieldOffset(0xA8)]
    [Source("DLVector of 16-byte positions: 475AC0 adds the character's position while VelocityChangeParamId is set")]
    public nint TrajectoryBegin;

    /// <summary>Address after the last position in Trajectory.</summary>
    [FieldOffset(0xB0)]
    [Source("DLVector: end of the used entries")]
    public nint TrajectoryEnd;

    /// <summary>Address after the last position there is room for in Trajectory.</summary>
    [FieldOffset(0xB8)]
    [Source("DLVector: end of the buffer; 475AC0 stops recording when the list is full")]
    public nint TrajectoryCapacityEnd;

    /// <summary>Debug switch: show the acceleration the stick gives in the air.</summary>
    [FieldOffset(0xC0)]
    [Source("debug display 474270 draws StickAcceleration and its value only with it")]
    public bool DrawsStickAcceleration;

    /// <summary>Acceleration the stick gives the character in the air, in metres per second squared.</summary>
    [FieldOffset(0xD0)]
    [Source("4728B0 stores it; label in 474270, stick input acceleration in m/s^2 with xz and y")]
    public Vector4 StickAcceleration;
}
