using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSPT::GXSpeedTreeVertexStreamPatch</summary>
[GameClass("GXSPT::GXSpeedTreeVertexStreamPatch", Vtable = 0x307FFC0, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct GXSpeedTreeVertexStreamPatch
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: set to a pointer to GXSpeedTreeRenderer&lt;CS::CSGraphicsImp+98&gt;+0 VertexStreamPatch; points to an object: reads its +68 (UInt64).</summary>
    [FieldOffset(0x8)]
    public GXSpeedTreeRenderer* Unk_8;

    /// <summary>Buffer with the placement of each tree.</summary>
    [FieldOffset(0x10)]
    [Source("1DBDAB0 copies it from the member InstanceBuffer of the renderer; 1DBDF60 sets it as a vertex buffer")]
    public nint InstanceBuffer;

    /// <summary>View used to read the buffer in shaders.</summary>
    [FieldOffset(0x18)]
    [Source("1DBDAB0 copies it from the member InstanceBufferView of the renderer")]
    public nint InstanceBufferView;
}
