using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>GXBS::IGXResourceRepository. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXBS::IGXResourceRepository", Vtable = 0x2954FD0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct IGXResourceRepository
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>vtable of an embedded GXBS::IGXShaderRepository, whose own fields aren't traced</summary>
    [FieldOffset(0x8)]
    public nint IGXShaderRepository;
}
