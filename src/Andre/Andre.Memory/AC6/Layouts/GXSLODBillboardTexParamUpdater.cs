using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXSR::GXSLODBillboardTexParamUpdater. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXSLODBillboardTexParamUpdater")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x288)]
public unsafe struct GXSLODBillboardTexParamUpdater
{
    [FieldOffset(0x8)]
    [Source("25486D0 sets it at the end; 254A4B0 draws nothing without it")]
    public bool IsReady;

    [FieldOffset(0x10)]
    [Source("25486D0 stores it; every buffer is created from it")]
    public nint Allocator;

    /// <summary>0 debug shaders, 1 normal shaders, 2 not chosen yet.</summary>
    [FieldOffset(0x1C)]
    [Source("2548900 stores it; the billboard editor passes its own ShaderMode; constructor 2547270 starts it at 2")]
    public int ShaderMode;

    /// <summary>Constant buffer for the shaders, slot 0.</summary>
    [FieldOffset(0x30)]
    [Source("2549340 creates it with C0h bytes; 2549FA0 binds it to slot 0 of the vertex and pixel shader")]
    public nint ViewConstants;

    /// <summary>Constant buffer for the shaders, slot 1.</summary>
    [FieldOffset(0x38)]
    [Source("2549340 creates it with 20h bytes; 2549FA0 binds it to slot 1")]
    public nint ScaleConstants;

    /// <summary>Constant buffer for the shaders, slot 4.</summary>
    [FieldOffset(0x40)]
    [Source("2549340 creates it with 80h bytes; 2549FA0 binds it to slot 4")]
    public nint ItemConstants;

    [FieldOffset(0x48)]
    [Source("25486D0 loads \"BillboardModelShader\"; 25490B0 loads the one named by its argument")]
    public nint ModelShader;

    [FieldOffset(0x50)]
    [Source("25486D0 loads \"BillboardDeferrerdUpdateTextureShader\"; 25488C0 loads another by name")]
    public nint UpdateTextureShader;

    [FieldOffset(0x80)]
    [Source("2549460 creates it; 2549FA0 binds it as vertex buffer")]
    public nint VertexBuffer;

    [FieldOffset(0x88)]
    [Source("2549460 creates it; 2549FA0 binds it with 16-bit indices")]
    public nint IndexBuffer;

    /// <summary>Array of the textures drawn into.</summary>
    [FieldOffset(0x90)]
    [Source("2549760 creates an array of GXRenderTarget2D, one per texture format")]
    public nint RenderTargets;

    /// <summary>Array of the views used to draw into RenderTargets.</summary>
    [FieldOffset(0x98)]
    [Source("2549760 creates them from RenderTargets; 254AD90 binds them")]
    public nint RenderTargetViews;

    [FieldOffset(0xA0)]
    public GXDepthStencilBuffer* GXDepthStencilBuffer;

    /// <summary>Array of the textures read while drawing the stand-in shape.</summary>
    [FieldOffset(0xA8)]
    [Source("2548910 makes one GXTexture2D of 70h bytes for each texture it is given and frees the former ones; 254A4B0 binds them")]
    public nint ItemTextures;

    /// <summary>Not named yet. Seen: points to an object: reads its +6F (UInt8); points to an object: reads its +8 (UInt32); passed as rcx to 2799050.</summary>
    [FieldOffset(0xE8)]
    public ulong Unk_E8;

    /// <summary>Not named yet. Seen: address passed as rcx to 2369540; passed as rcx to 27A5250; sub GXSR::GXSLODBillboardTexParamUpdater+E8.</summary>
    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x169)]
    public byte Unk_169;

    /// <summary>Not named yet. Seen: passed as rdx to 2791E20.</summary>
    [FieldOffset(0x1F0)]
    public ulong Unk_1F0;

    /// <summary>Not named yet. Seen: passed as rcx to 22F2680; address passed as r8 to 241458.</summary>
    [FieldOffset(0x270)]
    public uint Unk_270;

    /// <summary>Not named yet. Seen: points to an object: reads its +6F (UInt8); points to an object: reads its +8 (UInt32); passed as rcx to 2799050.</summary>
    [FieldOffset(0x278)]
    public ulong Unk_278;

    /// <summary>Not named yet. Seen: address passed as rcx to 2369540; passed as rcx to 27A5250.</summary>
    [FieldOffset(0x280)]
    public ulong Unk_280;
}
