using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXFlverResourceFactory. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXFlverResourceFactory", Vtable = 0x2F1A808)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct GXFlverResourceFactory
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("passed to every allocation the factory makes")]
    public nint Allocator;

    [FieldOffset(0x18)]
    [Source("first argument of the call that creates a buffer")]
    public nint GraphicsDevice;

    /// <summary>Shader groups asked for by name only.</summary>
    [FieldOffset(0x28)]
    [Source("inferred: groups found by name and made without a shader file when missing")]
    public nint NamedShaderGroupsBegin;

    [FieldOffset(0x30)]
    [Source("end of the same list")]
    public nint NamedShaderGroupsEnd;

    [FieldOffset(0x38)]
    [Source("the list grows when the end reaches it")]
    public nint NamedShaderGroupsCapacityEnd;

    /// <summary>Shader groups already loaded.</summary>
    [FieldOffset(0x48)]
    [Source("GXFlverShaderGroup objects found by name, made when missing")]
    public nint ShaderGroupsBegin;

    [FieldOffset(0x50)]
    [Source("end of the same list")]
    public nint ShaderGroupsEnd;

    [FieldOffset(0x58)]
    [Source("the list grows when the end reaches it")]
    public nint ShaderGroupsCapacityEnd;

    /// <summary>Shader repositories searched for a shader.</summary>
    [FieldOffset(0xA8)]
    [Source("asked from last to first for a shader by name")]
    public nint ShaderRepositoriesBegin;

    [FieldOffset(0xB0)]
    [Source("the search starts here and goes back")]
    public nint ShaderRepositoriesEnd;
}
