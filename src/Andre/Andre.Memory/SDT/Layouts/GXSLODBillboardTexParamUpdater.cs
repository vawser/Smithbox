using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXSLODBillboardTexParamUpdater</summary>
[GameClass("GXSR::GXSLODBillboardTexParamUpdater", Vtable = 0x3266330, Size = 0xD8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD8)]
public unsafe struct GXSLODBillboardTexParamUpdater
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("3BD020 sets it")]
    public bool IsReady;

    [FieldOffset(0x10)]
    [Source("3BD020 stores it; every buffer is created from it")]
    public nint Allocator;

    /// <summary>Not named yet. Seen: copied to another object; set to 2; set to 1.</summary>
    [FieldOffset(0x1C)]
    public uint Unk_1C;

    /// <summary>Constant buffer for the shaders.</summary>
    [FieldOffset(0x30)]
    [Source("3BE930 makes it with C0h bytes; 3BF470 fills it")]
    public nint ViewConstants;

    /// <summary>Constant buffer for the shaders.</summary>
    [FieldOffset(0x38)]
    [Source("3BE930 makes it with 10h bytes")]
    public nint ScaleConstants;

    /// <summary>Constant buffer for the shaders.</summary>
    [FieldOffset(0x40)]
    [Source("3BE930 makes it with 80h bytes")]
    public nint ItemConstants;

    [FieldOffset(0x48)]
    [Source("3BDE70 loads \"BillboardModelShader\"")]
    public nint ModelShader;

    [FieldOffset(0x50)]
    [Source("3BD020 loads \"BillboardDeferrerdUpdateTextureShader\"; 3BF470 binds it")]
    public nint UpdateTextureShader;

    /// <summary>How the vertices are read by the shader.</summary>
    [FieldOffset(0x58)]
    [Source("3BDE70 creates it, 3BF470 binds it")]
    public nint InputLayout;

    [FieldOffset(0x60)]
    [Source("3BED70 makes it, 3BD3A0 releases it")]
    public nint VertexBuffer;

    [FieldOffset(0x68)]
    [Source("3BED70 makes it, 3BD3A0 releases it; 3BF890 draws with it")]
    public nint IndexBuffer;

    [FieldOffset(0x70)]
    [Source("3BE470 stores it and makes as many entries in RenderTargets")]
    public int RenderTargetCount;

    /// <summary>Array of the textures drawn into.</summary>
    [FieldOffset(0x78)]
    [Source("3BE470 creates an array of GXRenderTarget2D, one per texture format")]
    public nint RenderTargets;

    /// <summary>Array of the views used to draw into RenderTargets.</summary>
    [FieldOffset(0x80)]
    [Source("3BE470 creates one per entry of RenderTargets")]
    public nint RenderTargetViews;

    [FieldOffset(0x88)]
    [Source("3BE470 makes it")]
    public GXDepthStencilBuffer* DepthBuffer;

    /// <summary>Array of the textures the shader reads, one for each render target.</summary>
    [FieldOffset(0x90)]
    [Source("3BD020 makes an array of textures of 70h bytes; 3BDB90 and 3BD830 fill them and bind them to the pixel shader")]
    public nint ItemTextures;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as r9 to 3BE470.</summary>
    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    /// <summary>Not named yet. Seen: points to an object: reads its +6F (UInt8); points to an object: reads its +8 (UInt32); passed as rcx to 482EB0.</summary>
    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0xD0)]
    public byte Unk_D0;
}
