using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::RendManImp points to at 0xE0. It has no vtable, so the game doesn't tell its name. Draws effects over the whole screen: picture writing, zoom blur, depth lines, color shift and noise.</summary>
[GameClass("CS::RendManImp+E0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct RendMan_E0
{
    [FieldOffset(0x0)]
    [Source("list allocator of the list after it")]
    public nint InputLayoutAllocator;

    /// <summary>How the vertices are read, one per effect.</summary>
    [FieldOffset(0x8)]
    [Source("C99220 adds one per pixel shader of the 13 names at 39B0190")]
    public nint InputLayoutsBegin;

    [FieldOffset(0x10)]
    [Source("C99220 adds at the end")]
    public nint InputLayoutsEnd;

    [FieldOffset(0x18)]
    [Source("C99220 grows the list when the end reaches it")]
    public nint InputLayoutsCapacityEnd;

    [FieldOffset(0x20)]
    [Source("list allocator of the list after it")]
    public nint VertexShaderAllocator;

    [FieldOffset(0x30)]
    [Source("C99220 adds the shader \"TitleTex\" for every effect")]
    public nint VertexShadersEnd;

    [FieldOffset(0x38)]
    [Source("C99220 grows the list when the end reaches it")]
    public nint VertexShadersCapacityEnd;

    [FieldOffset(0x40)]
    [Source("list allocator of the list after it")]
    public nint PixelShaderAllocator;

    [FieldOffset(0x50)]
    [Source("C99220 adds the pixel shader of the effect (WriteColor, ZoomBlur, DepthLineMoveFront and others)")]
    public nint PixelShadersEnd;

    [FieldOffset(0x58)]
    [Source("C99220 grows the list when the end reaches it")]
    public nint PixelShadersCapacityEnd;

    [FieldOffset(0x60)]
    [Source("C99220 adds 1 per effect; C98370 wants 13")]
    public int EffectCount;

    [FieldOffset(0x68)]
    [Source("C994D0 makes it with 4 bytes")]
    public nint VertexConstantBuffer;

    [FieldOffset(0x78)]
    [Source("C994D0 makes it with C0h bytes")]
    public nint PixelConstantBuffer;
}
