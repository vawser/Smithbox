using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXUT::GXShaderContainer</summary>
[GameClass("GXUT::GXShaderContainer", Vtable = 0x3E5E328, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct GXShaderContainer
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("first member of the shader list; constructor 23D2DD0 stores its argument")]
    public nint Allocator;

    /// <summary>Shaders in the container.</summary>
    [FieldOffset(0x10)]
    [Source("functions 23D3010 to 23D3660 look for an entry of 40h bytes with the same hash and the name \"%s_%s\"")]
    public nint ShadersBegin;

    [FieldOffset(0x18)]
    [Source("end of the same list (function 23D3010)")]
    public nint ShadersEnd;

    [FieldOffset(0x20)]
    [Source("third pointer of the same list, cleared by the constructor 23D2DD0")]
    public nint ShadersCapacityEnd;

    /// <summary>Not named yet. Seen: returned by 135FDD0 virtual GXUT::GXShaderContainer[8]; add 0; set to 0.</summary>
    [FieldOffset(0x28)]
    public uint Unk_28;
}
