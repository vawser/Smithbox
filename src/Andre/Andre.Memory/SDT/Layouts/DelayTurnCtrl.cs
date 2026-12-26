using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::DelayTurnCtrl. Lets the turns of a character start and end slowly instead of at full speed</summary>
[GameClass("NS_SPRJ::DelayTurnCtrl", Vtable = 0x29D3458, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct DelayTurnCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Control of the character that turns.</summary>
    [FieldOffset(0x10)]
    [Source("BehaviorTurn 7D97E0 gives it to the constructor 7E6F50")]
    public ChrCtrl* ChrCtrl;

    /// <summary>Rotation the delayed turn has reached (radians).</summary>
    [FieldOffset(0x20)]
    [Source("7E7900 sets it to the character's angles; 7E7DA0 turns it on by CurrentTurnSpeed")]
    public Vector4 CurrentAngles;

    /// <summary>Speed of the delayed turn now (radians per second).</summary>
    [FieldOffset(0x30)]
    [Source("7E7DA0 raises it by AccelerationRate up to MaxSpeedRate and multiplies it by the frame time")]
    public float CurrentTurnSpeed;

    /// <summary>Angle that was left to turn in the last update (radians).</summary>
    [FieldOffset(0x34)]
    [Source("7E7DA0 stores the size of the angle to the wanted direction")]
    public float AngleLeft;

    /// <summary>Not named yet. Seen: set to the result of 7E7000; compared with 0; points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x40)]
    public DelayTurnCtrl_40* Unk_40;

    /// <summary>Share of the turn speed that the turn gains with each update.</summary>
    [FieldOffset(0x4C)]
    [Source("debug menu 7E76E0, delayed turn acceleration rate; 7E7DA0")]
    public float AccelerationRate;

    /// <summary>Highest speed of the turn as a share of the normal turn speed.</summary>
    [FieldOffset(0x50)]
    [Source("debug menu 7E76E0, highest speed ratio of the delayed turn")]
    public float MaxSpeedRate;

    /// <summary>The turn stops when the angle left grows but is below this share of the turn speed.</summary>
    [FieldOffset(0x54)]
    [Source("debug menu 7E76E0, turn speed rate for no delayed turn; 7E7DA0")]
    public float DisableTurnSpeedRate;

    /// <summary>Turns are delayed.</summary>
    [FieldOffset(0x58)]
    [Source("debug menu 7E76E0, item for the delayed turn; 7E7970 tests it")]
    public bool IsEnabled;

    /// <summary>Debug: the values set in the menu stay in use.</summary>
    [FieldOffset(0x90)]
    [Source("debug menu 7E76E0, item for changing the params; 7E7970 then doesn't read new values")]
    public bool DebugIsParamOverridden;

    [FieldOffset(0x91)]
    [Source("debug menu 7E76E0, drawing of the delayed turn angle")]
    public bool DebugDrawAngle;

    [FieldOffset(0x94)]
    [Source("debug menu 7E76E0, offset of that drawing")]
    public float DebugDrawAngleOffset;
}
