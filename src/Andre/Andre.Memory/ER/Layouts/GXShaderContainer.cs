using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXUT::GXShaderContainer</summary>
[GameClass("GXUT::GXShaderContainer", Vtable = 0x2F1BF88, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct GXShaderContainer
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("constructor argument, used for the shader list")]
    public nint Allocator;

    /// <summary>Shaders in the container.</summary>
    [FieldOffset(0x10)]
    [Source("entries of a shader, its kind and its name, searched by \"%s_%s\" name")]
    public nint ShadersBegin;

    [FieldOffset(0x18)]
    [Source("end of the same list")]
    public nint ShadersEnd;

    [FieldOffset(0x20)]
    [Source("the list grows when the end reaches it")]
    public nint ShadersCapacityEnd;
}
