using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXSR::GXFlverResourceFactory. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXFlverResourceFactory")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x98)]
public unsafe struct GXFlverResourceFactory
{
    [FieldOffset(0x8)]
    [Source("passed to every allocation the factory makes")]
    public nint Allocator;

    [FieldOffset(0x18)]
    [Source("first argument of the call that creates a buffer")]
    public nint GraphicsDevice;

    /// <summary>Shader repositories searched for a shader.</summary>
    [FieldOffset(0x88)]
    [Source("asked from last to first for a shader by name")]
    public nint ShaderRepositoriesBegin;

    [FieldOffset(0x90)]
    [Source("the search starts here and goes back")]
    public nint ShaderRepositoriesEnd;
}
