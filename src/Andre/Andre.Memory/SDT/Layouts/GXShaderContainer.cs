using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXUT::GXShaderContainer</summary>
[GameClass("GXUT::GXShaderContainer", Vtable = 0x3246740, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct GXShaderContainer
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("1DF4E0 grows the vector at +10 with it (1E07E0)")]
    public nint ShadersAllocator;

    /// <summary>Shaders in the container.</summary>
    [FieldOffset(0x10)]
    [Source("1DF4E0 adds an entry of 40h bytes with the shader, its kind and its name; 1DFF90 searches it by a \"%s_%s\" name")]
    public nint ShadersBegin;

    [FieldOffset(0x18)]
    [Source("1DF4E0 adds at the end")]
    public nint ShadersEnd;

    [FieldOffset(0x20)]
    [Source("1DF4E0 grows the vector when the end reaches it")]
    public nint ShadersCapacityEnd;

    /// <summary>Size of all shaders loaded.</summary>
    [FieldOffset(0x28)]
    [Source("1DF4E0 adds the size of every shader file it takes in; 1DF2D0 returns it")]
    public uint LoadedSize;
}
