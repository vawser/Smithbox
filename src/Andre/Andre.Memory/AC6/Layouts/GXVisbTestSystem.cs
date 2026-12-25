using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXSG::GXVisbTestSystem</summary>
[GameClass("GXSG::GXVisbTestSystem", Vtable = 0x3E5AA40, Size = 0xC8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC8)]
public unsafe struct GXVisbTestSystem
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("constructor 23B5700 stores its argument")]
    public nint Allocator;

    [FieldOffset(0x10)]
    [Source("constructor 23B5700 builds it in place")]
    public GXVisbTestQueryHandleManager QueryManager;

    /// <summary>Vertices of the box drawn for a visibility test.</summary>
    [FieldOffset(0xB8)]
    [Source("function 23B5A00 makes it from fixed vertices; 23B5BB0 binds it when boxes are tested")]
    public nint BoxVertexBuffer;

    /// <summary>Indices of the box drawn for a visibility test.</summary>
    [FieldOffset(0xC0)]
    [Source("function 23B5A00 makes it from fixed 16-bit numbers; 23B5BB0 binds it with the vertices")]
    public nint BoxIndexBuffer;
}
