using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSCam</summary>
[GameClass("CS::CSCam", Vtable = 0x38D7030, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct CSCam
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Position and orientation of the camera.</summary>
    [FieldOffset(0x10)]
    [Source("function 128D640 (virtual) copies its four rows into the matrix of the renderer camera")]
    public Matrix4x4 WorldMatrix;
}
