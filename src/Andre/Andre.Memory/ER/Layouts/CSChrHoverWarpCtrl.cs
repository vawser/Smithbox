using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrHoverWarpCtrl. Moves a character to a given place and rotation over a short time, for example when it mounts or is thrown</summary>
[GameClass("CS::CSChrHoverWarpCtrl", Vtable = 0x2A31688, Size = 0xE0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE0)]
public unsafe struct CSChrHoverWarpCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Control the warp belongs to.</summary>
    [FieldOffset(0x10)]
    [Source("3C4D60 passes itself to the constructor 3E254E; 3E2B90 reads the start position through it")]
    public ChrCtrl* ChrCtrl;

    /// <summary>How the position gets to the target, for example at once or eased.</summary>
    [FieldOffset(0x18)]
    [Source("3E2B90 takes it from the warp's settings; the step 3E37D0 switches on it (1 to 7)")]
    public int MoveType;

    /// <summary>How the rotation gets to the target.</summary>
    [FieldOffset(0x1C)]
    [Source("3E2B90 takes it from the warp's settings; the step 3E3370 switches on it (1 to 4)")]
    public int TurnType;

    /// <summary>Position when the warp started.</summary>
    [FieldOffset(0x20)]
    [Source("3E2B90 stores the character's position; 3E3030 clears it at the end")]
    public Vector4 StartPosition;

    /// <summary>Rotation when the warp started.</summary>
    [FieldOffset(0x30)]
    [Source("3E2B90 turns the character's angles into it")]
    public Quaternion StartRotation;

    /// <summary>Position the character ends at.</summary>
    [FieldOffset(0x40)]
    [Source("3E2B90 takes it from the warp's settings; 3E37D0 moves the character towards it")]
    public Vector4 TargetPosition;

    /// <summary>Rotation the character ends with.</summary>
    [FieldOffset(0x50)]
    [Source("3E2B90 takes it from the warp's settings; 3E3370 turns the character towards it")]
    public Quaternion TargetRotation;

    /// <summary>Seconds until the warp ends.</summary>
    [FieldOffset(0x60)]
    [Source("3E2B90 starts it with the duration, 3E3030 lowers it by the frame time; state machine 324 ObjAct残り補間時間取得")]
    public float TimeLeft;

    /// <summary>Length of the warp in seconds.</summary>
    [FieldOffset(0x64)]
    [Source("3E2B90 takes it from the warp's settings; 3E37D0 computes the progress from it and TimeLeft")]
    public float Duration;

    /// <summary>The character is being moved to the target.</summary>
    [FieldOffset(0x68)]
    [Source("3E3030 sets it while TimeLeft is above 0; state machine 322 ObjActによる移動補間中か")]
    public bool IsWarping;

    /// <summary>Ends the warp at the next update.</summary>
    [FieldOffset(0x69)]
    [Source("3E3030 then clears the time, start and target and this byte")]
    public bool IsStopRequested;

    /// <summary>The next update is the first one of this warp.</summary>
    [FieldOffset(0x6A)]
    [Source("3E2B90 sets it, 3E3030 clears it after the first step")]
    public bool IsFirstUpdate;

    /// <summary>Metres between the start and the target.</summary>
    [FieldOffset(0x6C)]
    [Source("3E37D0 measures it at the first update of the types that follow Progress")]
    public float StartDistance;

    /// <summary>Angle in radians between the start and the target rotation.</summary>
    [FieldOffset(0x70)]
    [Source("3E3370 measures it at the first update of the turn type 4")]
    public float StartAngle;

    /// <summary>Share of the way that is done, 0 to 1, for the types that are driven from outside.</summary>
    [FieldOffset(0x74)]
    [Source("3E37D0 leaves 1 minus this of StartDistance to go, 3E3370 the same of StartAngle; 3E2B90 clears it")]
    public float Progress;

    /// <summary>How much the move slows down towards the target, 0 even to 1 full. Only for one MoveType.</summary>
    [FieldOffset(0xA8)]
    [Source("3E2B90 takes it from the settings of the warp; 3E37D0 hands it to 3E3E60, which uses it as the part of a quarter sine wave that the way follows")]
    public float EaseOutStrength;
}
