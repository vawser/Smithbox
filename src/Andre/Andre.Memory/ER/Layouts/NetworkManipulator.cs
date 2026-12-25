using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::NetworkManipulator. Moves another player's character by the states that their game sends</summary>
[GameClass("CS::NetworkManipulator", Vtable = 0x2A301C8, Size = 0x150)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x150)]
public unsafe struct NetworkManipulator
{
    [FieldOffset(0x0)]
    public ChrManipulator Base;

    /// <summary>Not named yet. Seen: set to a new object of 250h bytes; passed as rcx to 4E9F40; passed as rcx to 4E9A10.</summary>
    [FieldOffset(0xC0)]
    public NetworkManipulator_C0* Unk_C0;

    /// <summary>Not named yet. Seen: set to a new object of 10h bytes; passed as rcx to 4EA080; passed as rcx to 4EA260.</summary>
    [FieldOffset(0xC8)]
    public NetworkManipulator_C8* Unk_C8;

    [FieldOffset(0xD0)]
    public NetPackingVector_BehaviorStateSyncInfo_unsigned_char* NetPackingVector_BehaviorStateSyncInfo_unsigned_char;

    /// <summary>Not named yet. Seen: set to the result of 4EB0F0; passed as rcx to 4EB770; tested for 0.</summary>
    [FieldOffset(0xD8)]
    public ulong Unk_D8;

    /// <summary>Position the character should be at.</summary>
    [FieldOffset(0xE0)]
    [Source("3D62B0 takes it from the received state")]
    public Vector4 TargetPosition;

    /// <summary>Rotation the character should have (radians).</summary>
    [FieldOffset(0xF0)]
    [Source("3D62B0 takes it from the received state")]
    public Vector4 TargetRotation;

    /// <summary>Movement per second towards the target position.</summary>
    [FieldOffset(0x100)]
    [Source("3D62B0: way left divided by 1.05 times TimeSinceState; 3D6720 multiplies it by the frame time")]
    public Vector4 MoveVelocity;

    /// <summary>Turn per second towards the target rotation.</summary>
    [FieldOffset(0x110)]
    [Source("3D62B0: turn left divided by TimeSinceState; 3D6150 multiplies it by the frame time")]
    public Vector4 TurnVelocity;

    /// <summary>Move the whole way to the target at once.</summary>
    [FieldOffset(0x120)]
    [Source("3D62B0 sets it when more than 20 m/s would be needed or the last state is over 2 s old; 3D6720 then moves the whole way at once")]
    public bool SnapToPosition;

    /// <summary>Turn the whole way to the target at once.</summary>
    [FieldOffset(0x121)]
    [Source("3D62B0 sets it; 3D6150 then turns the whole way at once")]
    public bool SnapToRotation;

    /// <summary>Position the character aims at.</summary>
    [FieldOffset(0x130)]
    [Source("3D6940 takes it from the received state; virtual 198 returns it")]
    public Vector4 AimPosition;

    /// <summary>The player is locked on to a target.</summary>
    [FieldOffset(0x140)]
    [Source("3D6940 takes it from the received state; virtual 190 returns it, which for the own player tells whether LockTargetPosition counts")]
    public bool IsLockedOn;

    /// <summary>A state of the player was received.</summary>
    [FieldOffset(0x141)]
    [Source("3D6940 sets it with each received state")]
    public bool HasReceivedState;

    /// <summary>HasReceivedState before this update.</summary>
    [FieldOffset(0x142)]
    [Source("3D5AA0 copies HasReceivedState before it reads new states")]
    public bool HadReceivedState;

    /// <summary>Behaviour states were received and are waiting to be used.</summary>
    [FieldOffset(0x144)]
    [Source("3D6940 sets it when it unpacked received behaviour states")]
    public bool HasBehaviorStates;

    /// <summary>Seconds since the last received state.</summary>
    [FieldOffset(0x148)]
    [Source("counted up by the frame time, 0 when a state arrives (3D6940)")]
    public float TimeSinceState;
}
