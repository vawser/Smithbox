using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXFlverResourceFactory</summary>
[GameClass("GXSR::GXFlverResourceFactory", Vtable = 0x3243DF0, Size = 0xC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0)]
public unsafe struct GXFlverResourceFactory
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("1CDB50 makes a material with it, 1CDBA0 a shader group")]
    public nint Allocator;

    [FieldOffset(0x18)]
    [Source("1CC930 makes a buffer on it")]
    public nint GraphicsDevice;

    [FieldOffset(0x20)]
    [Source("constructor 1CC6B0 stores the allocator as the head of the vector at +28; 1CDBA0 grows the vector with it")]
    public nint NamedShaderGroupsAllocator;

    /// <summary>Shader groups asked for by name only.</summary>
    [FieldOffset(0x28)]
    [Source("1CDBA0 looks a GXFlverShaderGroup up by name and makes one without a shader file when missing")]
    public nint NamedShaderGroupsBegin;

    [FieldOffset(0x30)]
    [Source("end of the vector at +28 (1CDBA0)")]
    public nint NamedShaderGroupsEnd;

    [FieldOffset(0x38)]
    [Source("1CDBA0 grows the vector when the end reaches it")]
    public nint NamedShaderGroupsCapacityEnd;

    [FieldOffset(0x40)]
    [Source("constructor 1CC6B0 stores the allocator as the head of the vector at +48; 1CDD30 grows the vector with it")]
    public nint ShaderGroupsAllocator;

    /// <summary>Shader groups already loaded.</summary>
    [FieldOffset(0x48)]
    [Source("1CDD30 looks a GXFlverShaderGroup up by name and loads its shaders when missing")]
    public nint ShaderGroupsBegin;

    [FieldOffset(0x50)]
    [Source("end of the vector at +48 (1CDD30)")]
    public nint ShaderGroupsEnd;

    [FieldOffset(0x58)]
    [Source("1CDD30 grows the vector when the end reaches it")]
    public nint ShaderGroupsCapacityEnd;

    /// <summary>Not named yet. Seen: set to a pointer to GXBS::Tasks::IGXTask+0 (on GXSR::GXInputLayoutReleaseTask); returned by 1CE8A0 virtual GXSR::GXFlverResourceFactory[48]; set to 0.</summary>
    [FieldOffset(0x98)]
    public ulong Unk_98;

    [FieldOffset(0xA0)]
    [Source("constructor 1CC6B0 stores the allocator as the head of the vector at +A8")]
    public nint ShaderRepositoriesAllocator;

    /// <summary>Shader repositories searched for a shader.</summary>
    [FieldOffset(0xA8)]
    [Source("1CDA40 asks them from last to first for a shader by name")]
    public nint ShaderRepositoriesBegin;

    [FieldOffset(0xB0)]
    [Source("1CDA40 starts here and goes back")]
    public nint ShaderRepositoriesEnd;

    [FieldOffset(0xB8)]
    [Source("third pointer of the vector at +A8, cleared by 1CC6B0")]
    public nint ShaderRepositoriesCapacityEnd;
}
