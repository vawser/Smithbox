using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrModelPosEasing. Lets the shown model glide to the character's real position after a sudden shift</summary>
[GameClass("CS::CSChrModelPosEasing", Vtable = 0x2A316F8, Size = 0x70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct CSChrModelPosEasing
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Character whose model is moved.</summary>
    [FieldOffset(0x10)]
    [Source("3E43D0 asks the character for its pose to find the bone")]
    public ChrIns* Owner;

    /// <summary>World position of the bone when the easing started.</summary>
    [FieldOffset(0x20)]
    [Source("3E4310 stores the bone's position; 3E41E0 blends from it to the present one")]
    public Vector4 StartPosition;

    /// <summary>Bone whose position is kept steady; -1 for none.</summary>
    [FieldOffset(0x30)]
    [Source("3E43D0 looks up this bone in the pose; 3E41D0 sets it to -1 when the model is loaded")]
    public int BoneIndex;

    /// <summary>Blend from StartPosition to the present position.</summary>
    [FieldOffset(0x38)]
    [Source("constructed in place; 3E41E0 asks it for the blend and stops at a progress of 1")]
    public CSEasingValue Easing;

    /// <summary>Only the height is eased.</summary>
    [FieldOffset(0x60)]
    [Source("3E41E0 then keeps the X and Z of the present position")]
    public bool IsHeightOnly;
}
