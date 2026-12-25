using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::NetworkManipulator. Moves another player's character by the states that their game sends</summary>
[GameClass("CS::NetworkManipulator", Vtable = 0x2C0A380, Size = 0x210)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x210)]
public unsafe struct NetworkManipulator
{
    [FieldOffset(0x0)]
    public ChrManipulator Base;

    /// <summary>Not named yet. Seen: set to a new object of 190h bytes; passed as rcx to 4F5130; passed as rcx to 4F5A40.</summary>
    [FieldOffset(0xC0)]
    public NetworkManipulator_C0* Unk_C0;

    /// <summary>Not named yet. Seen: set to a new object of 10h bytes; passed as rcx to 4F5C00; passed as rcx to 4F5DC0.</summary>
    [FieldOffset(0xC8)]
    public NetworkManipulator_C8* Unk_C8;

    [FieldOffset(0xD0)]
    public NetPackingVector_BehaviorStateSyncInfo_unsigned_char* NetPackingVector_BehaviorStateSyncInfo_unsigned_char;

    /// <summary>Not named yet. Seen: set to the result of 4F6D30; passed as rcx to 4F7710; set to 0.</summary>
    [FieldOffset(0xD8)]
    public ulong Unk_D8;

    /// <summary>Position the character should be at.</summary>
    [FieldOffset(0xE0)]
    [Source("3B2D10 takes it from the received state")]
    public Vector4 TargetPosition;

    /// <summary>Rotation the character should have (radians).</summary>
    [FieldOffset(0xF0)]
    [Source("3B2D10 takes it from the received state")]
    public Vector4 TargetRotation;

    /// <summary>Movement per second towards the target position.</summary>
    [FieldOffset(0x100)]
    [Source("3B2D10: way left divided by the time between states; 3B3C10 multiplies it by the frame time")]
    public Vector4 MoveVelocity;

    /// <summary>Turn per second towards the target rotation.</summary>
    [FieldOffset(0x110)]
    [Source("3B2D10: turn left divided by the time between states; 3B2B40 multiplies it by the frame time")]
    public Vector4 TurnVelocity;

    /// <summary>Not named yet. Seen: set to CS::NetworkManipulator+100 MoveVelocity; address passed as rdx to virtual 108 of CS::NetworkManipulator; mulps a calculation with argument xmm1.</summary>
    [FieldOffset(0x120)]
    public Vector4 Unk_120;

    /// <summary>Move the whole way to the target at once.</summary>
    [FieldOffset(0x130)]
    [Source("3B2D10 sets it when more than 200 m/s would be needed or the last state is over 2 s old")]
    public bool SnapToPosition;

    /// <summary>Turn the whole way to the target at once.</summary>
    [FieldOffset(0x131)]
    [Source("3B2D10 sets it; 3B2940 and 3B2B40 then turn the whole way at once")]
    public bool SnapToRotation;

    /// <summary>Not named yet. Seen: compared with 0; returned by 3B2690 virtual CS::NetworkManipulator[D8]; set to 0.</summary>
    [FieldOffset(0x132)]
    public byte Unk_132;

    /// <summary>Position the character aims at.</summary>
    [FieldOffset(0x140)]
    [Source("3B4050 takes it from the received state; virtual 1B0 returns it")]
    public Vector4 AimPosition;

    /// <summary>The player is locked on to a target.</summary>
    [FieldOffset(0x150)]
    [Source("3B4050 takes it from the received state; virtual 1A8 returns it")]
    public bool IsLockedOn;

    /// <summary>A state of the player was received.</summary>
    [FieldOffset(0x151)]
    [Source("3B4050 sets it with each received state")]
    public bool HasReceivedState;

    /// <summary>HasReceivedState before this update.</summary>
    [FieldOffset(0x152)]
    [Source("3B26B0 copies HasReceivedState before it reads new states")]
    public bool HadReceivedState;

    /// <summary>A state arrived that wasn't looked at yet.</summary>
    [FieldOffset(0x153)]
    [Source("3B4050 sets it for each received state, virtual 148 returns and clears it")]
    public bool HasNewState;

    /// <summary>Behaviour states were received and are waiting to be used.</summary>
    [FieldOffset(0x154)]
    [Source("3B4050 sets it when it unpacked received behaviour states")]
    public bool HasBehaviorStates;

    /// <summary>Seconds since the last received state.</summary>
    [FieldOffset(0x158)]
    [Source("counted up by the frame time, 0 when a state arrives (3B4050)")]
    public float TimeSinceState;

    /// <summary>Average time between two states (seconds).</summary>
    [FieldOffset(0x15C)]
    [Source("3B4050 takes the average of StateIntervals; 3B2D10 divides by it")]
    public float AverageStateInterval;

    /// <summary>Times between the last 32 states (seconds).</summary>
    [FieldOffset(0x160)]
    [Source("3B4050 stores TimeSinceState at StateIntervalIndex and adds up all 32")]
    public fixed float StateIntervals[32];

    /// <summary>Next entry of StateIntervals.</summary>
    [FieldOffset(0x1E0)]
    [Source("3B4050 moves it on with each state")]
    public int StateIntervalIndex;

    /// <summary>The character moves on by guess until the next state arrives.</summary>
    [FieldOffset(0x1E4)]
    [Source("3B3C10 sets it when the target is reached before the next state and then moves by ExtrapolateVelocity")]
    public bool IsExtrapolating;

    /// <summary>Seconds the character has moved by guess.</summary>
    [FieldOffset(0x1E8)]
    [Source("3B3C10 adds the frame time and stops at a limit with a snap to the target")]
    public float ExtrapolateTime;

    /// <summary>Movement per second while the character moves by guess.</summary>
    [FieldOffset(0x1F0)]
    [Source("3B2D10 makes it from the distance to the target; 3B3C10 moves by it while IsExtrapolating is set")]
    public Vector4 ExtrapolateVelocity;

    /// <summary>Time on the sender's clock of the last state (seconds).</summary>
    [FieldOffset(0x200)]
    [Source("3B2D10 stores the time in the received state (4F5480)")]
    public float LastStateTime;

    /// <summary>Time on the sender's clock between the last two states (seconds).</summary>
    [FieldOffset(0x204)]
    [Source("3B2D10: time in the new state minus LastStateTime, -1 when unknown; the velocity is worked out with it")]
    public float StateInterval;
}
