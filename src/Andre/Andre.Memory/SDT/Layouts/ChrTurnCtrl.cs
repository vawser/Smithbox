using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::BehaviorTurn. Turns the character towards a direction</summary>
[GameClass("NS_SPRJ::BehaviorTurn", Vtable = 0x29D1B98, Size = 0x90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct ChrTurnCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Control of the character that turns.</summary>
    [FieldOffset(0x20)]
    [Source("constructor 7D97E0; 7DA550 reads the character's angles through it")]
    public ChrCtrl* ChrCtrl;

    /// <summary>Turn speed (degrees per second).</summary>
    [FieldOffset(0x28)]
    [Source("debug menu 7D9E90, Rotation Vellocity in degrees per second; 7DA6C0 sets it")]
    public float TurnSpeed;

    /// <summary>Scale of the turn in a turn animation so that it ends at the wanted direction; -1 for none.</summary>
    [FieldOffset(0x2C)]
    [Source("debug menu 7D9E90, correction rate for the movement of turn animations; 7DA550 sets -1")]
    public float MotionTurnScale;

    /// <summary>Lets turns start and end slowly.</summary>
    [FieldOffset(0x50)]
    [Source("constructor 7D97E0 creates it (7E6F50)")]
    public DelayTurnCtrl* DelayTurn;

    [FieldOffset(0x60)]
    public Vector4 Unk_60;

    /// <summary>Not named yet. Seen: bits 1 tested; bits 2 tested; or 2.</summary>
    [FieldOffset(0x70)]
    public byte Unk_70;

    /// <summary>The character turns freely. Clear while it has to face its lock-on target.</summary>
    [FieldOffset(0x74)]
    [Source("7DA6B0 stores ChrCtrl.IsTurnFree; 7DA6D0 turns freely (7DAC80) with it and as while locked on (7DAF30) without it")]
    public bool IsTurnFree;

    /// <summary>Debug: turns the character to one stored direction for one update, whatever was asked for.</summary>
    [FieldOffset(0x75)]
    [Source("debug menu 7D9E90 Request Force Turn; 7DAB40 then turns to the angles at 60; 7DA6D0 clears it")]
    public bool DebugIsForceTurnRequested;

    /// <summary>While locked on, the character isn't turned until the direction is further to the left than this (radians).</summary>
    [FieldOffset(0x78)]
    [Source("debug menu 7D9E90, limit angle to the left while locked on; 7DAF30")]
    public float LockOnTurnLimitLeft;

    /// <summary>While locked on, the character isn't turned until the direction is further to the right than this (radians).</summary>
    [FieldOffset(0x7C)]
    [Source("debug menu 7D9E90, limit angle to the right while locked on; 7DAF30")]
    public float LockOnTurnLimitRight;

    [FieldOffset(0x80)]
    [Source("debug menu 7D9E90 Draw Direction")]
    public bool DebugDrawDirection;
}
