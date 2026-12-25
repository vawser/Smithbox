using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXSPT::GXSpeedTreeVertexStreamPatch. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSPT::GXSpeedTreeVertexStreamPatch")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x24)]
public unsafe struct GXSpeedTreeVertexStreamPatch
{
    /// <summary>The renderer it belongs to.</summary>
    [FieldOffset(0x8)]
    [Source("1FBEF30 stores the SpeedTree renderer that makes it; 1FBF820 reads the renderer's slots through it")]
    public GXSpeedTreeRenderer* Renderer;

    /// <summary>Buffer with the placement of each tree.</summary>
    [FieldOffset(0x10)]
    [Source("1FBEF30 copies it from the member InstanceBuffer of the renderer; 1FBF820 sets it as a vertex buffer")]
    public nint InstanceBuffer;

    [FieldOffset(0x18)]
    [Source("1FBEF30 copies it from the member InstanceBufferView of the renderer")]
    public nint InstanceBufferView;

    /// <summary>Size of one instance in bytes.</summary>
    [FieldOffset(0x20)]
    [Source("1FBEF30 sets 30h; 1FBF820 multiplies it by the first instance to get the offset")]
    public uint InstanceStride;
}
