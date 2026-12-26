using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::NetAIManipulator. Moves a character that another player's game controls, from the states it sends</summary>
[GameClass("NS_SPRJ::NetAIManipulator", Vtable = 0x29D3EB8, Size = 0x450)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x450)]
public unsafe struct NetAIManipulator
{
    [FieldOffset(0x0)]
    public ChrManipulator Base;

    /// <summary>Handle of the character's entry in the network state list; FFFF for none.</summary>
    [FieldOffset(0x340)]
    [Source("7EA4C0 sets it and warns about an invalid NetChrSyncHandle, 7EA5C0 asks NetChrSync for the state with it")]
    public int StateHandle;

    /// <summary>Position the character should be at.</summary>
    [FieldOffset(0x350)]
    [Source("7EB2A0 takes it from the received state (m_vPosDest)")]
    public Vector4 TargetPosition;

    /// <summary>Rotation the character should have, in radians.</summary>
    [FieldOffset(0x360)]
    [Source("7EB2A0 takes it from the received state (m_vAngleDest)")]
    public Vector4 TargetRotation;

    /// <summary>Movement per second towards the target position.</summary>
    [FieldOffset(0x370)]
    [Source("7EB2A0 divides the way left by the time between states (m_vPosDelta), 7EA5C0 multiplies it by the frame time")]
    public Vector4 MoveVelocity;

    /// <summary>Turn per second towards the target rotation.</summary>
    [FieldOffset(0x380)]
    [Source("7EB2A0 sets it (m_vAngleDelta), 7EA5C0 multiplies it by the frame time")]
    public Vector4 TurnVelocity;

    [FieldOffset(0x390)]
    [Source("7EB2A0 sets it when the needed speed is too high, 7EA5C0 then moves the whole way at once")]
    public bool SnapToPosition;

    [FieldOffset(0x391)]
    [Source("7EB2A0 sets it when the turn is above 90 degrees, 7EA5C0 then turns the whole way at once")]
    public bool SnapToRotation;

    /// <summary>Seconds since the last received state.</summary>
    [FieldOffset(0x394)]
    [Source("7EA5C0 adds the frame time and sets 0 when a state arrives")]
    public float TimeSinceState;

    [FieldOffset(0x398)]
    [Source("7EA5C0 sets it for each received state, 7EA350 clears it")]
    public bool HasNewState;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x399)]
    public byte Unk_399;

    /// <summary>What the character is aiming at: 0 nothing, 1 a character, 2 a position.</summary>
    [FieldOffset(0x420)]
    [Source("7EA5C0 copies it from the received state, 7EA1F0 uses TargetChrId for 1 and AimPosition for 2")]
    public int TargetType;

    /// <summary>Position it aims at when TargetType is 2.</summary>
    [FieldOffset(0x430)]
    [Source("7EA5C0 writes it when TargetType isn't 1")]
    public Vector4 AimPosition;

    /// <summary>Network ID of the character it aims at when TargetType is 1.</summary>
    [FieldOffset(0x440)]
    [Source("7EA1F0 finds the character with it through A4CD80")]
    public ushort TargetChrId;
}
