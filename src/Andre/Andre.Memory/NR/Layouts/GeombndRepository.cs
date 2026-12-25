using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::GeombndRepositoryImp. Holds the loaded asset binders (GEOMBND)</summary>
[GameClass("CS::GeombndRepositoryImp", Vtable = 0x2CA5430, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct GeombndRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The loaded binders by name</summary>
    [FieldOffset(0x78)]
    [Source("constructor E1D350 has it set up as a resource table by 27D3820")]
    public FD4ResCapHashHolder ResCaps;
}
