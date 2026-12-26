using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What GXSR::GXFlverDrawSystem points to at 0xE10. It has no vtable, so the game doesn't tell its name. Shaders that belong to the FLVER draw system.</summary>
[GameClass("GXSR::GXFlverDrawSystem+E10")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct GXFlverShaderStore
{
    [FieldOffset(0x0)]
    [Source("1BD9A0 stores the allocator as the head of the vector at +8")]
    public nint ShadersAllocator;

    /// <summary>Shaders loaded for the draw system.</summary>
    [FieldOffset(0x8)]
    [Source("1BDA20 frees every entry")]
    public nint ShadersBegin;

    [FieldOffset(0x10)]
    [Source("end of the vector at +8 (1BDA20)")]
    public nint ShadersEnd;

    [FieldOffset(0x18)]
    [Source("third pointer of the vector at +8, cleared by 1BD9A0")]
    public nint ShadersCapacityEnd;

    [FieldOffset(0x20)]
    [Source("1BD9A0 sets it up in place through 1BC700; 1C02D0 gets a shader from it")]
    public GXFlverShaderContainer ShaderContainer;
}
