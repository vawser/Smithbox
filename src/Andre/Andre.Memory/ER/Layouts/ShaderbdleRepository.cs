using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::ShaderbdleRepositoryImp. Holds the loaded shader bundles</summary>
[GameClass("CS::ShaderbdleRepositoryImp", Vtable = 0x2B78F40, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct ShaderbdleRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The loaded shader bundles by name</summary>
    [FieldOffset(0x78)]
    [Source("constructor B76FB0 has it set up as a resource table by 26550C0")]
    public FD4ResCapHashHolder ResCaps;
}
