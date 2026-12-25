using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::ShaderbdleRepositoryImp. Holds the loaded shader bundles</summary>
[GameClass("CS::ShaderbdleRepositoryImp", Vtable = 0x3A895D0, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct ShaderbdleRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The bundles by name</summary>
    [FieldOffset(0x78)]
    [Source("constructor 1346AD0 has it set up as a resource table by 323A870")]
    public FD4ResCapHashHolder ResCaps;
}
