using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXFXCG::GXFXCGGraphicsResourceManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXFXCG::GXFXCGGraphicsResourceManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct GXFXCGGraphicsResourceManager
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Vertices of the simple shapes that effects draw.</summary>
    [FieldOffset(0x30)]
    [Source("function 26D97C0 gives it to a distortion effect together with the start and number of vertices of its shape; 2753470 releases it")]
    public nint MeshVertexBuffer;

    /// <summary>Where the square starts in MeshVertexBuffer, in bytes.</summary>
    [FieldOffset(0x38)]
    [Source("function 26D97C0 takes it for shape 0 as the start in MeshVertexBuffer; 27536D0 sets it to 0")]
    public uint QuadVertexOffset;

    /// <summary>Number of vertices of the square.</summary>
    [FieldOffset(0x3C)]
    [Source("function 26D97C0 takes it for shape 0 as the number of vertices; 27536D0 sets it to 6, two triangles")]
    public uint QuadVertexCount;

    /// <summary>Where the box starts in MeshVertexBuffer, in bytes.</summary>
    [FieldOffset(0x40)]
    [Source("function 26D97C0 takes it for shape 1 as the start in MeshVertexBuffer; 27536D0 puts it behind the sphere")]
    public uint BoxVertexOffset;

    /// <summary>Number of vertices of the box.</summary>
    [FieldOffset(0x44)]
    [Source("function 26D97C0 takes it for shape 1 as the number of vertices; 27536D0 works it out from the 12 triangles of a box")]
    public uint BoxVertexCount;

    /// <summary>Where the sphere starts in MeshVertexBuffer, in bytes.</summary>
    [FieldOffset(0x48)]
    [Source("function 26D97C0 takes it for shape 2 as the start in MeshVertexBuffer; 27536D0 puts it behind the 78h bytes of the square")]
    public uint SphereVertexOffset;

    /// <summary>Number of vertices of the sphere.</summary>
    [FieldOffset(0x4C)]
    [Source("function 26D97C0 takes it for shape 2 as the number of vertices; 27536D0 works it out from the 20 triangles the sphere is divided from")]
    public uint SphereVertexCount;
}
