using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrModelPosEasingWallEdgeLanding. Lets the shown model glide when the character lands on the edge of a wall</summary>
[GameClass("CS::CSChrModelPosEasingWallEdgeLanding", Vtable = 0x2C0B270, Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct CSChrModelPosEasingWallEdgeLanding
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Character whose model is moved.</summary>
    [FieldOffset(0x10)]
    [Source("3C39F0 asks the character for its pose to find the bone")]
    public ChrIns* Owner;

    /// <summary>World position of the bone when the easing started.</summary>
    [FieldOffset(0x20)]
    [Source("3C3900 stores the bone's position")]
    public Vector4 StartPosition;

    /// <summary>Bone whose position is kept steady; -1 for none.</summary>
    [FieldOffset(0x30)]
    [Source("3C39F0 looks up this bone in the pose; 3C3690 sets it to -1 when the model is loaded")]
    public int BoneIndex;

    /// <summary>The easing is running or has just ended.</summary>
    [FieldOffset(0x34)]
    [Source("3C3900 sets it; 39FF90 uses this easing instead of the normal one while it is set")]
    public bool IsActive;

    /// <summary>Blend from StartPosition to the present position.</summary>
    [FieldOffset(0x50)]
    [Source("constructed in place; 3C3900 starts it and 3C36A0 stops at a progress of 1")]
    public CSEasingValue Easing;
}
