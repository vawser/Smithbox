using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::MsbRepositoryImp. Its size isn't known: the struct ends at the last field found. Holds the loaded map files (MSB)</summary>
[GameClass("CS::MsbRepositoryImp", Vtable = 0x2CA8610)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct MsbRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The loaded map files by name</summary>
    [FieldOffset(0x78)]
    [Source("constructor E3BA60 has it set up as a resource table by 27D3820")]
    public FD4ResCapHashHolder ResCaps;
}
