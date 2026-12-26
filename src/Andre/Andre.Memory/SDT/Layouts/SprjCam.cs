using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjCam</summary>
[GameClass("NS_SPRJ::SprjCam", Vtable = 0x29DF280, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct SprjCam
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Position and orientation of the camera.</summary>
    [FieldOffset(0x10)]
    [Source("B228E0 and 107B640 copy it from camera to camera; 107B640 takes the last row as the position")]
    public Matrix4x4 WorldMatrix;
}
