using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSFD4LocationMtx44Entity. Place in the world given by a matrix</summary>
[GameClass("CS::CSFD4LocationMtx44Entity", Vtable = 0x2C8FA80, Size = 0xB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct CSFD4LocationMtx44Entity
{
    [FieldOffset(0x0)]
    public CSFD4LocationMtxEntity Base;

    /// <summary>Position, rotation and scale of the place.</summary>
    [FieldOffset(0x70)]
    [Source("39FF90 copies the character's model matrix here")]
    public Matrix4x4 Matrix;
}
