using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXFXCG::GXFXCGGraphicsResourceManager</summary>
[GameClass("GXFXCG::GXFXCGGraphicsResourceManager", Vtable = 0x3071118, Size = 0x150)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x150)]
public unsafe struct GXFXCGGraphicsResourceManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("1CDCD60 passes the graphics device; 1D40A00 creates a buffer with it")]
    public nint Device;

    /// <summary>Vertices of the simple shapes that effects draw.</summary>
    [FieldOffset(0x130)]
    [Source("1D40A00 creates one buffer with a square, a box and a sphere made of 20 divided triangles; 1D407F0 stores it")]
    public nint MeshVertexBuffer;

    /// <summary>Where the square starts in MeshVertexBuffer, in bytes.</summary>
    [FieldOffset(0x138)]
    [Source("1D40A00 gives back 0, the square comes first")]
    public uint QuadVertexOffset;

    [FieldOffset(0x13C)]
    [Source("1D40A00 gives back 6")]
    public uint QuadVertexCount;

    /// <summary>Where the box starts in MeshVertexBuffer, in bytes.</summary>
    [FieldOffset(0x140)]
    [Source("1D40A00 gives back the place after the square and the sphere")]
    public uint BoxVertexOffset;

    /// <summary>Number of vertices of the box.</summary>
    [FieldOffset(0x144)]
    [Source("1D40A00 gives back 36 times the square of the detail")]
    public uint BoxVertexCount;

    /// <summary>Where the sphere starts in MeshVertexBuffer, in bytes.</summary>
    [FieldOffset(0x148)]
    [Source("1D40A00 gives back 78h, the size of the square")]
    public uint SphereVertexOffset;

    /// <summary>Number of vertices of the sphere.</summary>
    [FieldOffset(0x14C)]
    [Source("1D40A00 gives back 60 times the square of the detail")]
    public uint SphereVertexCount;
}
