using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjFD4LocationMtx44Entity. Place in the world given by a matrix</summary>
[GameClass("NS_SPRJ::SprjFD4LocationMtx44Entity", Vtable = 0x2B4F4F8, Size = 0xB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct SprjFD4LocationMtx44Entity
{
    [FieldOffset(0x0)]
    public SprjFD4LocationMtxEntity Base;

    /// <summary>Position, rotation and scale of the place.</summary>
    [FieldOffset(0x70)]
    [Source("constructor F2D490 clears it")]
    public Matrix4x4 Matrix;
}
