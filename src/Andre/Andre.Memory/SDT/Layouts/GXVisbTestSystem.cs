using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSG::GXVisbTestSystem</summary>
[GameClass("GXSG::GXVisbTestSystem", Vtable = 0x32475F0, Size = 0x70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct GXVisbTestSystem
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("constructor 1E6AD0 stores its argument; 1E7130 makes a GXVisbTester with it")]
    public nint Allocator;

    [FieldOffset(0x10)]
    [Source("constructor 1E6AD0 sets it up in place through 3713B0")]
    public GXVisbTestQueryHandleManager QueryManager;

    /// <summary>Vertices of the box drawn for a visibility test.</summary>
    [FieldOffset(0x60)]
    [Source("1E6B70 makes it, 1E6EB0 binds it to draw boxes, 1E6CA0 releases it")]
    public nint BoxVertexBuffer;

    /// <summary>Indices of the box drawn for a visibility test.</summary>
    [FieldOffset(0x68)]
    [Source("1E6B70 makes it, 1E6EB0 binds it as 16-bit indices, 1E6CA0 releases it")]
    public nint BoxIndexBuffer;
}
