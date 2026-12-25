using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXAOFieldsRenderer</summary>
[GameClass("GXSR::GXAOFieldsRenderer", Vtable = 0x2F21180, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct GXAOFieldsRenderer
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Vertices of the box drawn for each field.</summary>
    [FieldOffset(0x18)]
    [Source("1AA8E50 creates it from the eight corners of a box")]
    public nint BoxVertexBuffer;

    /// <summary>Triangles of the box.</summary>
    [FieldOffset(0x20)]
    [Source("1AA8E50 creates it from the triangles of the same box")]
    public nint BoxIndexBuffer;

    [FieldOffset(0x34)]
    [Source("1AA90C0 creates the constant buffer at 28 through 1C26190, which stores the size of one entry (240h) here")]
    public uint ConstantBufferEntrySize;

    [FieldOffset(0x58)]
    [Source("1AA7E70 creates it through 19F24D0")]
    public nint DepthStencilState;

    /// <summary>Not named yet. Seen: passed as rcx to 13B4E0; tested for 0; set to 0.</summary>
    [FieldOffset(0x80)]
    public ulong Unk_80;
}
