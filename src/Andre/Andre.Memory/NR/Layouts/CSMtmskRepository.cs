using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSMtmskRepositoryImp. Holds the loaded MTMSK files</summary>
[GameClass("CS::CSMtmskRepositoryImp", Vtable = 0x2C43120, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct CSMtmskRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The loaded files by name</summary>
    [FieldOffset(0x78)]
    [Source("constructor 86F550 has it set up as a resource table by 27D3820")]
    public FD4ResCapHashHolder ResCaps;
}
