using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSCam. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSCam", Vtable = 0x2AA2B08)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct CSCam
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Position and orientation of the camera.</summary>
    [FieldOffset(0x10)]
    [Source("last row is the camera position; copied to the renderer camera")]
    public Matrix4x4 WorldMatrix;
}
