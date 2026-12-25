using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::RendManImp points to at 0x188. It has no vtable, so the game doesn't tell its name. Draws effects over the whole screen: picture writing, zoom blur, depth lines, color shift and noise.</summary>
[GameClass("CS::RendManImp+188")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct RendMan_188
{
    [FieldOffset(0x0)]
    [Source("13139E0 frees the list after it with it")]
    public nint InputLayoutsAllocator;

    /// <summary>How the vertices are read, one per effect.</summary>
    [FieldOffset(0x8)]
    [Source("1313AA0 adds one per effect, made from its vertex shader (24189D0)")]
    public nint InputLayoutsBegin;

    [FieldOffset(0x10)]
    [Source("1313C30 goes through the list up to it")]
    public nint InputLayoutsEnd;

    [FieldOffset(0x18)]
    [Source("13139E0 clears it with the list")]
    public nint InputLayoutsCapacityEnd;

    [FieldOffset(0x20)]
    [Source("list allocator, 13139E0 frees the list after it with it")]
    public nint VertexShaderAllocator;

    /// <summary>Vertex shaders, one per effect.</summary>
    [FieldOffset(0x28)]
    [Source("1313D30 returns the entry of an effect")]
    public nint VertexShadersBegin;

    [FieldOffset(0x30)]
    [Source("13139E0 clears it with the list")]
    public nint VertexShadersEnd;

    [FieldOffset(0x38)]
    [Source("13139E0 clears it with the list")]
    public nint VertexShadersCapacityEnd;

    [FieldOffset(0x40)]
    [Source("list allocator, 13139E0 frees the list after it with it")]
    public nint PixelShaderAllocator;

    /// <summary>Pixel shaders, one per effect.</summary>
    [FieldOffset(0x48)]
    [Source("13139E0 frees the list; 1313AA0 fills it with the pixel shader of each effect")]
    public nint PixelShadersBegin;

    [FieldOffset(0x50)]
    [Source("13139E0 clears it with the list")]
    public nint PixelShadersEnd;

    [FieldOffset(0x58)]
    [Source("13139E0 clears it with the list")]
    public nint PixelShadersCapacityEnd;

    [FieldOffset(0x60)]
    [Source("1313AA0 adds 1 per effect; 1312F30 adds 15 and checks that number")]
    public int EffectCount;

    [FieldOffset(0x68)]
    [Source("1313D50 makes it with the size 1312F30 gives, 4 bytes")]
    public nint VertexConstantBuffer;

    [FieldOffset(0x78)]
    [Source("1313D50 makes it with the size 1312F30 gives, C0h bytes")]
    public nint PixelConstantBuffer;
}
