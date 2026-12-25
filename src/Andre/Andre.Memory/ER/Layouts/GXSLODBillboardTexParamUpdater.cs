using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXSLODBillboardTexParamUpdater</summary>
[GameClass("GXSR::GXSLODBillboardTexParamUpdater", Vtable = 0x305BE10, Size = 0xF0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF0)]
public unsafe struct GXSLODBillboardTexParamUpdater
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("1C6C8F0 sets it at the end; 1C6CAC0 draws nothing without it")]
    public bool IsReady;

    [FieldOffset(0x10)]
    [Source("1C6C8F0 stores it; every buffer is created from it")]
    public nint Allocator;

    /// <summary>Whether debug or normal shaders are used.</summary>
    [FieldOffset(0x1C)]
    [Source("1C6CB80 sets it from the panel's choice; 1C6DEC0 stores it in the texture")]
    public int ShaderMode;

    /// <summary>Constant buffer for the shaders, slot 0.</summary>
    [FieldOffset(0x30)]
    [Source("1C6CE00 creates it with C0h bytes; 1C6D9B0 binds it to slot 0 of the vertex and pixel shader")]
    public nint ViewConstants;

    /// <summary>Constant buffer for the shaders, slot 1.</summary>
    [FieldOffset(0x38)]
    [Source("1C6CE00 creates it with 20h bytes; 1C6D9B0 binds it to slot 1")]
    public nint ScaleConstants;

    /// <summary>Constant buffer for the shaders, slot 4.</summary>
    [FieldOffset(0x40)]
    [Source("1C6CE00 creates it with 80h bytes; 1C6D9B0 binds it to slot 4")]
    public nint ItemConstants;

    [FieldOffset(0x48)]
    [Source("1C6C8F0 loads \"BillboardModelShader\"; 1C6CB90 loads the one named by its argument")]
    public nint ModelShader;

    [FieldOffset(0x50)]
    [Source("1C6C8F0 loads \"BillboardDeferrerdUpdateTextureShader\"; 1C6CB40 loads another by name")]
    public nint UpdateTextureShader;

    /// <summary>How the vertices are read by the shader.</summary>
    [FieldOffset(0x58)]
    [Source("1C6C8F0 creates it for the vertex shader from a list of two elements")]
    public nint InputLayout;

    [FieldOffset(0x60)]
    [Source("list allocator")]
    public nint ItemVertexBuffersAllocator;

    /// <summary>List of one vertex buffer per item.</summary>
    [FieldOffset(0x68)]
    [Source("1C6E380 clears the list and creates one buffer from each item's corner points")]
    public nint ItemVertexBuffersBegin;

    [FieldOffset(0x70)]
    [Source("1C6E380 adds at the end")]
    public nint ItemVertexBuffersEnd;

    [FieldOffset(0x78)]
    [Source("1C6E380 grows the list when it is reached")]
    public nint ItemVertexBuffersCapacityEnd;

    [FieldOffset(0x80)]
    [Source("1C6CF20 creates it; 1C6D9B0 binds it as vertex buffer")]
    public nint VertexBuffer;

    [FieldOffset(0x88)]
    [Source("1C6CF20 creates it; 1C6D9B0 binds it with 16-bit indices")]
    public nint IndexBuffer;

    /// <summary>Array of the textures drawn into.</summary>
    [FieldOffset(0x90)]
    [Source("1C6D220 creates an array of GXRenderTarget2D, one per texture format")]
    public nint RenderTargets;

    /// <summary>Array of the views used to draw into RenderTargets.</summary>
    [FieldOffset(0x98)]
    [Source("1C6D220 creates them from RenderTargets; 1C6F140 binds them")]
    public nint RenderTargetViews;

    [FieldOffset(0xA0)]
    public GXDepthStencilBuffer* GXDepthStencilBuffer;

    /// <summary>Array of the textures read while drawing the stand-in shape.</summary>
    [FieldOffset(0xA8)]
    [Source("1C6E380 binds element n, 70h bytes each, as shader texture and clears it; freed with a destructor per element")]
    public nint ItemTextures;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 1B59660.</summary>
    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    /// <summary>Not named yet. Seen: copied to GXSR::GXSLODBillboardTexParamUpdater+D0; used in sub with GXSR::GXSLODBillboardTexParamUpdater+D0; tested for 0.</summary>
    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    /// <summary>Not named yet. Seen: sub GXSR::GXSLODBillboardTexParamUpdater+C8; set to GXSR::GXSLODBillboardTexParamUpdater+C8; set to 0.</summary>
    [FieldOffset(0xD0)]
    public ulong Unk_D0;

    /// <summary>Not named yet. Seen: points to an object: reads its +6F (UInt8); points to an object: reads its +8 (UInt32); passed as rcx to 13B4E0.</summary>
    [FieldOffset(0xE0)]
    public ulong Unk_E0;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0xEC)]
    public byte Unk_EC;
}
