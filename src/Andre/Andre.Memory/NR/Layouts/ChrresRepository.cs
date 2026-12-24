using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::ChrresRepositoryImp. Holds the loaded character resources</summary>
[GameClass("CS::ChrresRepositoryImp", Vtable = 0x2C15BA8, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct ChrresRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The loaded character resources by name</summary>
    [FieldOffset(0x78)]
    [Source("constructor 4A8A50 has it set up as a resource table by 27D3820")]
    public FD4ResCapHashHolder ResCaps;
}
