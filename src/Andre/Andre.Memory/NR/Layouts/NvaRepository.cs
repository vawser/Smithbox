using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::NvaRepositoryImp. Its size isn't known: the struct ends at the last field found. Holds the loaded navmesh lists (NVA)</summary>
[GameClass("CS::NvaRepositoryImp", Vtable = 0x2C9FE68)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct NvaRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The loaded files by name</summary>
    [FieldOffset(0x78)]
    [Source("constructor DC4A50 has it set up as a resource table by 27D3820")]
    public FD4ResCapHashHolder ResCaps;
}
