using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::TexRepositoryImp. Its size isn't known: the struct ends at the last field found. Holds the loaded textures</summary>
[GameClass("CS::TexRepositoryImp", Vtable = 0x2C95478)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct TexRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The loaded textures by name</summary>
    [FieldOffset(0x78)]
    [Source("constructor CC2DD0 has it set up as a resource table by 27D3820")]
    public FD4ResCapHashHolder ResCaps;

    /// <summary>Lock of ResCaps</summary>
    [FieldOffset(0xA0)]
    [Source("vtable of an embedded DLKR::DLPlainLightMutex, whose own fields aren't traced")]
    public nint ResCapsLock;
}
