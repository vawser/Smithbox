using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::ShaderbdleRepositoryImp. Its size isn't known: the struct ends at the last field found. Holds the loaded shader bundles</summary>
[GameClass("CS::ShaderbdleRepositoryImp", Vtable = 0x2C93948)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct ShaderbdleRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The loaded shader bundles by name</summary>
    [FieldOffset(0x78)]
    [Source("constructor CBA230 has it set up as a resource table by 27D3820")]
    public FD4ResCapHashHolder ResCaps;
}
