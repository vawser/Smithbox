using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::NvvaRepositoryImp. Holds the loaded NVVA files</summary>
[GameClass("CS::NvvaRepositoryImp", Vtable = 0x3AD2500, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct NvvaRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The files by name</summary>
    [FieldOffset(0x78)]
    [Source("constructor 14D62B0 has it set up as a resource table by 323A870")]
    public FD4ResCapHashHolder ResCaps;
}
