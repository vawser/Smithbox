using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::WavbndRepositoryImp. Its size isn't known: the struct ends at the last field found. Holds the files of the repository for WAVBND binders</summary>
[GameClass("CS::WavbndRepositoryImp", Vtable = 0x2CB2F90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct WavbndRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The loaded files by name</summary>
    [FieldOffset(0x78)]
    [Source("constructor EB6550 has it set up as a resource table by 27D3820")]
    public FD4ResCapHashHolder ResCaps;
}
