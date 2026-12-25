using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::HkxRepositoryImp. Holds the loaded Havok files (HKX)</summary>
[GameClass("CS::HkxRepositoryImp", Vtable = 0x2B9A610, Size = 0xB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct HkxRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The loaded files by name</summary>
    [FieldOffset(0x78)]
    [Source("C890E0 looks a file up in it with 2654F50 and adds a new one with 1237E0")]
    public FD4ResCapHashHolder ResCaps;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0xA8)]
    public ulong Unk_A8;
}
