using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSAiJumpMoveCtrl. Moves an AI character from the start to the end of a jump.</summary>
[GameClass("CS::CSAiJumpMoveCtrl", Vtable = 0x2BF95F0, Size = 0x90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct CSAiJumpMoveCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    [Source("constructor argument")]
    public ChrCtrl* Owner;

    /// <summary>0 no jump, 2 waiting for the jump to leave the ground, 3 in the air.</summary>
    [FieldOffset(0x18)]
    [Source("2805B0 goes from 2 to 3 when the animation event starts the jump; 2814E0 resets it")]
    public int State;

    /// <summary>Seconds left in the air, -1 while there is no jump.</summary>
    [FieldOffset(0x20)]
    [Source("set with Duration at the jump, 280EB0 ends the jump at 0")]
    public float RemainingTime;

    /// <summary>Seconds in the air, -1 while there is no jump.</summary>
    [FieldOffset(0x24)]
    [Source("the length of the animation event")]
    public float Duration;

    [FieldOffset(0x28)]
    [Source("GameSystemCommonParam.aIJump_DecelerateParam")]
    public float DecelerateParam;

    [FieldOffset(0x2C)]
    [Source("GameSystemCommonParam.aIJump_AnimYMoveCorrectRate_onJumpOff")]
    public float JumpOffHeightRate;

    [FieldOffset(0x30)]
    [Source("same use as in ER, function 27FF10")]
    public Vector4 StartPosition;

    [FieldOffset(0x40)]
    [Source("2805B0 takes the character's rotation")]
    public Quaternion StartRotation;

    /// <summary>Where the jump lands.</summary>
    [FieldOffset(0x50)]
    [Source("same use as in ER, function 27FF10")]
    public Vector4 TargetPosition;
}
