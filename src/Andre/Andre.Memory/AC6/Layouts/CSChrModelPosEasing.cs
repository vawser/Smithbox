using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrModelPosEasing. Lets the shown model glide to the character's real position after a sudden shift</summary>
[GameClass("CS::CSChrModelPosEasing", Vtable = 0x37E1D30, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct CSChrModelPosEasing
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Character whose model is moved.</summary>
    [FieldOffset(0x10)]
    [Source("72BBA0 asks the character for its pose to find the bone")]
    public ChrIns* Owner;

    /// <summary>World position of the bone when the easing started.</summary>
    [FieldOffset(0x20)]
    [Source("72BAE0 stores the bone's position; 72B9C0 blends from it to the present one")]
    public Vector4 StartPosition;

    /// <summary>Bone whose position is kept steady; -1 for none.</summary>
    [FieldOffset(0x30)]
    [Source("72BBA0 looks the bone up with it and does nothing below 0")]
    public int BoneIndex;

    /// <summary>Blend from StartPosition to the present position.</summary>
    [FieldOffset(0x38)]
    [Source("72B9C0 asks it for the blend (1750AD0) and stops at a progress of 1")]
    public CSEasingValue Easing;
}
