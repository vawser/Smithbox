using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXUT::GXShaderContainer. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXUT::GXShaderContainer")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct GXShaderContainer
{
    /// <summary>Not named yet. Seen: is an index into a table; passed as r8 to virtual 0 of CS::CSFfxShaderContainer; tested for 0.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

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
