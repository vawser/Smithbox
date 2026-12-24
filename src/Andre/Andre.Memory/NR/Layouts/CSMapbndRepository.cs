using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSMapbndRepositoryImp. Its size isn't known: the struct ends at the last field found. Holds the loaded map binders</summary>
[GameClass("CS::CSMapbndRepositoryImp", Vtable = 0x2CA7B60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct CSMapbndRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The loaded map binders by name</summary>
    [FieldOffset(0x78)]
    [Source("constructor E31380 has it set up as a resource table by 27D3820")]
    public FD4ResCapHashHolder ResCaps;
}
