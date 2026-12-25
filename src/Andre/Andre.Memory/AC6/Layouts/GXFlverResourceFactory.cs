using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXSR::GXFlverResourceFactory</summary>
[GameClass("GXSR::GXFlverResourceFactory", Vtable = 0x3E5B810, Size = 0xE0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE0)]
public unsafe struct GXFlverResourceFactory
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("functions 23BBB90 and 23BB920 make every shader group with it")]
    public nint Allocator;

    [FieldOffset(0x18)]
    [Source("constructor 23BA5C0 stores its argument; 23BA920 and 23BAA90 make a buffer with it")]
    public nint GraphicsDevice;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 23BC010.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Shader groups asked for by name only.</summary>
    [FieldOffset(0x28)]
    [Source("function 23BBB90 looks for a group by name and makes an empty one when there is none")]
    public nint NamedShaderGroupsBegin;

    [FieldOffset(0x30)]
    [Source("end of the same list (function 23BBB90)")]
    public nint NamedShaderGroupsEnd;

    [FieldOffset(0x38)]
    [Source("function 23BBB90 grows the list when the end reaches it")]
    public nint NamedShaderGroupsCapacityEnd;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 23BC010.</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Shader groups already loaded.</summary>
    [FieldOffset(0x48)]
    [Source("function 23BB920 looks for a group by name and makes and loads one when there is none")]
    public nint ShaderGroupsBegin;

    [FieldOffset(0x50)]
    [Source("end of the same list (function 23BB920)")]
    public nint ShaderGroupsEnd;

    [FieldOffset(0x58)]
    [Source("function 23BB920 grows the list when the end reaches it")]
    public nint ShaderGroupsCapacityEnd;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; set to argument r8.</summary>
    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    /// <summary>Shader repositories searched for a shader.</summary>
    [FieldOffset(0xC8)]
    [Source("function 23BBD30 asks each entry for a shader by name, from last to first")]
    public nint ShaderRepositoriesBegin;

    [FieldOffset(0xD0)]
    [Source("function 23BBD30 starts here and goes back")]
    public nint ShaderRepositoriesEnd;
}
