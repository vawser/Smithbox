using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::EsdRepositoryImp. Its size isn't known: the struct ends at the last field found. Holds the loaded state machine files (ESD)</summary>
[GameClass("CS::EsdRepositoryImp", Vtable = 0x2CA64E0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct EsdRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The loaded files by name</summary>
    [FieldOffset(0x78)]
    [Source("constructor E23C30 has it set up as a resource table by 27D3820")]
    public FD4ResCapHashHolder ResCaps;
}
