using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::HkxRepositoryImp. Holds the loaded Havok files (HKX)</summary>
[GameClass("CS::HkxRepositoryImp", Vtable = 0x2C9FB48, Size = 0xB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct HkxRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The loaded files by name</summary>
    [FieldOffset(0x78)]
    [Source("constructor DC1B30 has it set up as a resource table by 27D3820")]
    public FD4ResCapHashHolder ResCaps;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0xA8)]
    public ulong Unk_A8;
}
