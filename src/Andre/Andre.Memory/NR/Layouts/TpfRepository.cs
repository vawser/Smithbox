using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::TpfRepositoryImp. Holds the loaded texture files (TPF)</summary>
[GameClass("CS::TpfRepositoryImp", Vtable = 0x2C95850, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct TpfRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The loaded texture files by name</summary>
    [FieldOffset(0x78)]
    [Source("constructor CC6430 has it set up as a resource table by 27D3820")]
    public FD4ResCapHashHolder ResCaps;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0xA0)]
    public ulong Unk_A0;
}
