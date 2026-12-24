using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSEmevdRepositoryImp. Holds the loaded event scripts (EMEVD)</summary>
[GameClass("CS::CSEmevdRepositoryImp", Vtable = 0x2CA6D10, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct CSEmevdRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The loaded event scripts by name</summary>
    [FieldOffset(0x78)]
    [Source("constructor E2A640 has it set up as a resource table by 27D3820")]
    public FD4ResCapHashHolder ResCaps;
}
