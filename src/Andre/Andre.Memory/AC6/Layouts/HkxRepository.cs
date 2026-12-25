using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::HkxRepositoryImp. Holds the loaded Havok files (HKX)</summary>
[GameClass("CS::HkxRepositoryImp", Vtable = 0x3AD2010, Size = 0xB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct HkxRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The files by name</summary>
    [FieldOffset(0x78)]
    [Source("14D3350 looks a name up in it with 323A720 and adds a new one")]
    public FD4ResCapHashHolder ResCaps;
}
