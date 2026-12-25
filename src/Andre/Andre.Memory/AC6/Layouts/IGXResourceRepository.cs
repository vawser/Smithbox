using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXBS::IGXResourceRepository</summary>
[GameClass("GXBS::IGXResourceRepository", Vtable = 0x3A812B8, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct IGXResourceRepository
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>vtable of an embedded GXBS::IGXShaderRepository, whose own fields aren't traced</summary>
    [FieldOffset(0x8)]
    public nint IGXShaderRepository;
}
