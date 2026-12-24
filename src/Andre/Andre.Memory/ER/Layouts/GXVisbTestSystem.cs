using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSG::GXVisbTestSystem</summary>
[GameClass("GXSG::GXVisbTestSystem", Vtable = 0x2F1A408, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct GXVisbTestSystem
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("constructor argument")]
    public nint Allocator;

    [FieldOffset(0x10)]
    [Source("constructed in place")]
    public GXVisbTestQueryHandleManager QueryManager;

    /// <summary>Vertices of the box drawn for a visibility test.</summary>
    [FieldOffset(0x98)]
    [Source("static vertices, bound with a stride of 20h when boxes are tested")]
    public nint BoxVertexBuffer;

    /// <summary>Indices of the box drawn for a visibility test.</summary>
    [FieldOffset(0xA0)]
    [Source("static 16-bit indices, bound together with the vertices")]
    public nint BoxIndexBuffer;
}
