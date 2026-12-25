using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrWallJumpModule. Jump off a wall</summary>
[GameClass("CS::CSChrWallJumpModule", Vtable = 0x3812B78, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct CSChrWallJumpModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>A wall jump starts in the next update.</summary>
    [FieldOffset(0x10)]
    [Source("inferred: update 867470 uses it up and clears it")]
    public bool IsJumpRequested;

    /// <summary>Direction the character is asked to jump in, seen from the character.</summary>
    [FieldOffset(0x20)]
    [Source("update 867470 stores the result of 866F60, which turns the movement input into the character's own axes")]
    public Vector4 JumpDirection;

    /// <summary>Time in seconds until the next wall jump is possible.</summary>
    [FieldOffset(0x38)]
    [Source("update 867470 counts it down after a jump")]
    public float CooldownTimer;
}
