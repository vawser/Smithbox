using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXSG::GXVisbTestSystem. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSG::GXVisbTestSystem")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC8)]
public unsafe struct GXVisbTestSystem
{
    [FieldOffset(0x8)]
    [Source("constructor argument")]
    public nint Allocator;

    [FieldOffset(0x10)]
    [Source("constructed in place")]
    public GXVisbTestQueryHandleManager QueryManager;

    /// <summary>Vertices of the box drawn for a visibility test.</summary>
    [FieldOffset(0xB8)]
    [Source("static vertices, bound with a stride of 20h when boxes are tested")]
    public nint BoxVertexBuffer;

    /// <summary>Indices of the box drawn for a visibility test.</summary>
    [FieldOffset(0xC0)]
    [Source("static 16-bit indices, bound together with the vertices")]
    public nint BoxIndexBuffer;
}
