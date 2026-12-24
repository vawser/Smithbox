using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::AnibndRepositoryImp. Its size isn't known: the struct ends at the last field found. Holds the loaded animation binders</summary>
[GameClass("CS::AnibndRepositoryImp", Vtable = 0x2CA4FE8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct AnibndRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The loaded animation binders by name</summary>
    [FieldOffset(0x78)]
    [Source("constructor E19860 has it set up as a resource table by 27D3820")]
    public FD4ResCapHashHolder ResCaps;

    [FieldOffset(0xA4)]
    public uint Unk_A4;
}
