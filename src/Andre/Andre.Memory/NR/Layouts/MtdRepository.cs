using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::MtdRepositoryImp. Its size isn't known: the struct ends at the last field found. Holds the loaded material definitions (MTD)</summary>
[GameClass("CS::MtdRepositoryImp", Vtable = 0x2C935A8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct MtdRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The loaded material definitions by name</summary>
    [FieldOffset(0x78)]
    [Source("constructor CB8DE0 has it set up as a resource table by 27D3820")]
    public FD4ResCapHashHolder ResCaps;

    [FieldOffset(0xA0)]
    public ulong Unk_A0;
}
